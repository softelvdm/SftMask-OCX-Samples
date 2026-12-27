/****************************************************************************/
/* SftMask/OCX 8.0 - ActiveX Masked Edit Control                            */
/* Copyright (C) 1998, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/
/* SftMask/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0-reference.txt - see AGENTS.md. */

#include "stdafx.h"
#include "MainDlg.h"

#ifdef _DEBUG
#undef THIS_FILE
static char BASED_CODE THIS_FILE[] = __FILE__;
#endif

#define WM_APP_PICTURE              (WM_APP + 1)

/////////////////////////////////////////////////////////////////////////////
// Data

// what is special about each field, in the order of the fields
static LPCTSTR g_hints[FIELDS] = {
    _T("Without a mask, the control is a text box with a built-in caption. The name can have up to 40 characters."),
    _T("The mask has places for the digits. The area code can't start with 0 or 1."),
    _T("The last four digits are optional."),
    _T("Alt+Down or the button opens the calendar. The Tab key moves from the date to the time."),
    _T("Type +, -, * or / to open the calculator. The up and down arrow keys and buttons change the amount, and faster the longer they are held."),
    _T("A number from 0 to 100. The control itself keeps the up and down buttons within these limits."),
    _T("A number from 1 to 5,000 with the group separator of the Windows settings."),
    _T("Four numbers from 0 to 255. Type a period or press the Tab key to go to the next one."),
    _T("Letters are turned into capital letters as you type."),
    _T("Four digits that are not shown."),
    _T("Type the first letters of a city. The control suggests what was entered before, also in earlier runs of this sample."),
    _T("Type a folder, such as C:\\, to choose from its files and folders, or click the button."),
};

static LPCTSTR g_cities[] = {
    _T("Amsterdam"), _T("Athens"), _T("Barcelona"), _T("Berlin"), _T("Boston"), _T("Chicago"), _T("Copenhagen"), _T("Dublin"), _T("Hamburg"),
    _T("Lisbon"), _T("London"), _T("Madrid"), _T("Melbourne"), _T("Miami"), _T("Milan"), _T("Montreal"), _T("Munich"), _T("New Orleans"),
    _T("New York"), _T("Oslo"), _T("Paris"), _T("Prague"), _T("Rome"), _T("San Diego"), _T("San Francisco"), _T("Seattle"), _T("Stockholm"),
    _T("Sydney"), _T("Tokyo"), _T("Toronto"), _T("Vancouver"), _T("Vienna"), _T("Zurich"),
};

/////////////////////////////////////////////////////////////////////////////
// Options

static LPCTSTR g_inputModes[] = { _T("Insert only"), _T("Insert"), _T("Overtype"), _T("Insert on entry"), _T("Overtype on entry"), _T("Insert, all fields") };
static LPCTSTR g_entries[] = { _T("Unchanged"), _T("Everything"), _T("Input, caret first"), _T("Input, caret last"), _T("None, caret first"), _T("None, caret last") };
static LPCTSTR g_prompts[] = { _T("(space)"), _T("_"), _T("#"), _T("*") };
static LPCTSTR g_alignments[] = { _T("Left"), _T("Center"), _T("Right") };
static LPCTSTR g_modes[] = { _T("Off"), _T("On"), _T("Auto") };

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

BEGIN_MESSAGE_MAP(CMainDlg, CDialog)
    ON_CONTROL_RANGE(CBN_SELCHANGE, IDC_INPUTMODE, IDC_HIGHCONTRAST, OnOption)
    ON_CONTROL_RANGE(BN_CLICKED, IDC_UNDERLINE, IDC_THEMES, OnOption)
    ON_WM_DESTROY()
    ON_MESSAGE(WM_APP_PICTURE, OnAppPicture)
END_MESSAGE_MAP()

BEGIN_EVENTSINK_MAP(CMainDlg, CDialog)
    ON_EVENT_RANGE(CMainDlg, IDC_NAME, IDC_FILE, 11 /* FocusIn */, OnFieldFocusIn, VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_NAME, IDC_FILE, 8 /* Change */, OnFieldChange, VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_NAME, IDC_FILE, 31 /* InputModeUpdate */, OnFieldInputModeUpdate, VTS_I4 VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_AMOUNT, 29 /* UpDownPress */, OnAmountUpDownPress, VTS_BOOL VTS_I4 VTS_I4 VTS_I4 VTS_PBSTR)
    ON_EVENT(CMainDlg, IDC_FILE, 39 /* EllipseClicked */, OnFileEllipseClicked, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_FILE, 40 /* DarkModeChange */, OnColorsChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_FILE, 41 /* HighContrastChange */, OnColorsChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_FILE, 42 /* DPIChanged */, OnDPIChanged, VTS_I4)
END_EVENTSINK_MAP()

CMainDlg::CMainDlg(CWnd* pParent) : CDialog(CMainDlg::IDD, pParent), m_fInitialized(FALSE), m_Current(0), m_hWarning(NULL)
{
    m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

BOOL CMainDlg::OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
    // Route through SftDarkMode first so it can handle WM_CTLCOLOR*, WM_ERASEBKGND, etc.
    INT_PTR dmResult;
    if (SftDarkMode_HandleDialogMessage(m_hWnd, message, wParam, lParam, &dmResult)) {
        if (pResult) *pResult = dmResult;
        return TRUE;
    }
    return CDialog::OnWndMsg(message, wParam, lParam, pResult);
}

BOOL CMainDlg::OnInitDialog()
{
    CDialog::OnInitDialog();
    SetIcon(m_hIcon, TRUE);
    SetIcon(m_hIcon, FALSE);

    InitFields();
    LoadPicture();
    InitOptions();
    m_fInitialized = TRUE;
    ShowField();

    SftDarkMode_ApplyToDialog(m_hWnd);
    SetCaptionColors();
    CenterWindow();
    return TRUE;
}

void CMainDlg::OnOK()
{
    // the Enter key doesn't close the dialog
}

void CMainDlg::OnDestroy()
{
    m_fInitialized = FALSE;
    for (int i = 0; i < FIELDS; ++i)
        m_Fields[i] = NULL;
    CDialog::OnDestroy();
    if (m_hWarning)
        DestroyIcon(m_hWarning);
}

/////////////////////////////////////////////////////////////////////////////
// Fields

// The masks and captions are defined in the dialog resource, on the property pages of the controls.
void CMainDlg::InitFields()
{
    for (int i = 0; i < FIELDS; ++i) {
        m_Fields[i] = GetDlgItem(IDC_NAME + i)->GetControlUnknown();
        ASSERT(m_Fields[i] != NULL);
        m_Fields[i]->DarkMode = darkSftMaskAuto;
        m_Fields[i]->HighContrastMode = highContrastSftMaskAuto;
        m_Fields[i]->ErrorHandling = errorHandlingSftMaskImmediate;
        m_Fields[i]->MessageInvalid = _T("The input is not complete.");
    }

    Field(IDC_NAME)->Text = _T("Anna Berg");
    Field(IDC_PHONE)->Text = _T("4075550142");
    Field(IDC_ZIP)->Text = _T("32801");
    COleDateTime today = COleDateTime::GetCurrentTime();
    Field(IDC_DATE)->Contents->DateTime = COleDateTime(today.GetYear(), today.GetMonth(), today.GetDay(), 9, 0, 0) + COleDateTimeSpan(1, 0, 0, 0);
    Field(IDC_AMOUNT)->Text = _bstr_t(_variant_t(1234.5));
    Field(IDC_PERCENT)->Text = _T("25");
    Field(IDC_QUANTITY)->Text = _T("10");
    Field(IDC_ADDRESS)->Text = _T("192168001010");
    Field(IDC_SERIAL)->Text = _T("7K2M9");

    // The entries are saved in a file in the user's application data folder.
    COleSafeArray cities;
    cities.CreateOneDim(VT_BSTR, _countof(g_cities));
    for (long i = 0; i < _countof(g_cities); ++i)
        cities.PutElement(&i, _bstr_t(g_cities[i]).GetBSTR());
    Field(IDC_CITY)->AutoComplete->File = _T("-\\Softelvdm\\Samples\\SftMask OCX\\Cities");
    Field(IDC_CITY)->AutoComplete->Seed(cities);
}

void CMainDlg::ShowField()
{
    ISftMaskPtr pField = m_Fields[m_Current];
    CString values;

    if (m_Current == IDC_PIN - IDC_NAME)
        values = _T("Text: (not shown)");
    else
        values.Format(_T("Text: \"%s\"    without literals: \"%s\""), (LPCTSTR) pField->TextDisplay, (LPCTSTR) pField->TextDisplayNoLiterals);
    values += pField->Contents->Valid ? _T("\nThe input is valid. ") : _T("\nThe input is not valid. ");
    values += pField->Insert ? _T("Insert mode.") : _T("Overtype mode.");
    SetDlgItemText(IDC_HINT, g_hints[m_Current]);
    SetDlgItemText(IDC_VALUES, values);
}

/////////////////////////////////////////////////////////////////////////////
// Options

void CMainDlg::FillCombo(int id, LPCTSTR* lpszItems, int count, int sel)
{
    CComboBox* pCombo = (CComboBox*) GetDlgItem(id);
    for (int i = 0; i < count; ++i)
        pCombo->AddString(lpszItems[i]);
    pCombo->SetCurSel(sel);
}

void CMainDlg::InitOptions()
{
    FillCombo(IDC_INPUTMODE, g_inputModes, _countof(g_inputModes), m_Fields[0]->InputMode);
    FillCombo(IDC_ENTRY, g_entries, _countof(g_entries), entrySftMaskSelectHomeEnd);
    FillCombo(IDC_PROMPT, g_prompts, _countof(g_prompts), 1);
    FillCombo(IDC_ALIGN, g_alignments, _countof(g_alignments), alignSftMaskLeft);
    FillCombo(IDC_DARKMODE, g_modes, _countof(g_modes), m_Fields[0]->DarkMode);
    FillCombo(IDC_HIGHCONTRAST, g_modes, _countof(g_modes), m_Fields[0]->HighContrastMode);
    CheckDlgButton(IDC_UNDERLINE, m_Fields[0]->PromptUnderline ? BST_CHECKED : BST_UNCHECKED);
    CheckDlgButton(IDC_PICTURES, BST_CHECKED);
    CheckDlgButton(IDC_TABPARTS, BST_CHECKED);
    CheckDlgButton(IDC_THEMES, BST_CHECKED);

    for (int id = IDC_INPUTMODE; id <= IDC_HIGHCONTRAST; ++id)
        ApplyOption(id);
    for (int id = IDC_UNDERLINE; id <= IDC_THEMES; ++id)
        ApplyOption(id);
}

void CMainDlg::OnOption(UINT id)
{
    ApplyOption(id);
}

void CMainDlg::ApplyOption(UINT id)
{
    int sel = id >= IDC_INPUTMODE && id <= IDC_HIGHCONTRAST ? max(0, ((CComboBox*) GetDlgItem(id))->GetCurSel()) : 0;
    VARIANT_BOOL vbChecked = IsDlgButtonChecked(id) ? VARIANT_TRUE : VARIANT_FALSE;

    for (int i = 0; i < FIELDS; ++i) {
        ISftMaskPtr pField = m_Fields[i];
        switch (id) {
        case IDC_INPUTMODE:
            pField->InputMode = (SftMaskInputModeConstants) sel;
            break;
        case IDC_ENTRY:
            pField->EntrySelect = (SftMaskEntrySelectConstants) sel;
            break;
        case IDC_PROMPT:
            pField->PromptChar = sel == 0 ? _T(" ") : g_prompts[sel];
            break;
        case IDC_ALIGN:
            pField->Caption->Alignment = (SftMaskAlignConstants) sel;
            break;
        case IDC_DARKMODE:
            pField->DarkMode = (SftMaskDarkModeConstants) sel;
            break;
        case IDC_HIGHCONTRAST:
            pField->HighContrastMode = (SftMaskHighContrastConstants) sel;
            break;
        case IDC_UNDERLINE:
            pField->PromptUnderline = vbChecked;
            break;
        case IDC_AUTOTAB:
            pField->AutoTab = vbChecked;
            break;
        case IDC_LOCKED:
            pField->Locked = vbChecked;
            break;
        case IDC_THEMES:
            pField->UseThemes = vbChecked;
            break;
        }
    }

    switch (id) {
    case IDC_PICTURES:
        ShowPictures();
        break;
    case IDC_TABPARTS:
        Field(IDC_DATE)->TabAdvance = vbChecked;
        Field(IDC_ADDRESS)->TabAdvance = vbChecked;
        break;
    case IDC_INVALIDCOLOR:
    case IDC_DARKMODE:
    case IDC_HIGHCONTRAST:
        SetInvalidColors();
        break;
    }
}

// Windows' own icons are available in every size, so they are sharp at any DPI.
void CMainDlg::LoadPicture()
{
    SHSTOCKICONINFO info;
    HICON hIcon = NULL;

    memset(&info, 0, sizeof(info));
    info.cbSize = sizeof(info);
    if (SUCCEEDED(SHGetStockIconInfo(SIID_WARNING, SHGSI_ICONLOCATION, &info)))
        SHDefExtractIconW(info.szPath, info.iIcon, 0, &hIcon, NULL, (UINT) MulDiv(16, m_Fields[0]->DPI, 96));
    for (int i = 0; i < FIELDS; ++i)
        m_Fields[i]->ImageInvalid->Clear();
    if (m_hWarning)
        DestroyIcon(m_hWarning);
    m_hWarning = hIcon;
}

// The controls show the picture while their contents don't fit the mask.
void CMainDlg::ShowPictures()
{
    for (int i = 0; i < FIELDS; ++i) {
        m_Fields[i]->ImageInvalid->Clear();
        if (IsDlgButtonChecked(IDC_PICTURES))
            m_Fields[i]->ImageInvalid->IconHandle = (LONG_PTR) m_hWarning;
    }
}

// Colors set by the application are used as given in dark mode too, so there are two for each mode.
void CMainDlg::SetInvalidColors()
{
    BOOL fDark = m_Fields[0]->DarkModeActive;

    for (int i = 0; i < FIELDS; ++i) {
        if (IsDlgButtonChecked(IDC_INVALIDCOLOR)) {
            m_Fields[i]->BackColorInvalid = fDark ? RGB(84, 32, 32) : RGB(255, 228, 225);
            m_Fields[i]->ForeColorInvalid = fDark ? RGB(255, 200, 200) : RGB(139, 0, 0);
        } else {
            m_Fields[i]->BackColorInvalid = m_Fields[i]->BackColor;
            m_Fields[i]->ForeColorInvalid = m_Fields[i]->ForeColor;
        }
    }
}

// The captions are transparent, so they need the text color of the dialog, whatever mode the fields are in.
void CMainDlg::SetCaptionColors()
{
    CClientDC dc(this);
    SendMessage(WM_CTLCOLORSTATIC, (WPARAM) dc.m_hDC, (LPARAM) GetDlgItem(IDC_HINT)->m_hWnd);
    for (int i = 0; i < FIELDS; ++i)
        m_Fields[i]->Caption->ForeColor = dc.GetTextColor();
}

/////////////////////////////////////////////////////////////////////////////
// Field Events

BOOL CMainDlg::OnFieldFocusIn(UINT id)
{
    m_Current = id - IDC_NAME;
    if (m_fInitialized)
        ShowField();
    return TRUE;
}

BOOL CMainDlg::OnFieldChange(UINT id)
{
    if (m_fInitialized && m_Current == (int) id - IDC_NAME)
        ShowField();
    return TRUE;
}

BOOL CMainDlg::OnFieldInputModeUpdate(UINT id, BOOL InsertMode)
{
    return OnFieldChange(id);
}

// The event is needed only for numbers whose mask has no limits. The counter grows while the button or key is held.
void CMainDlg::OnAmountUpDownPress(BOOL Up, long FieldStart, long FieldEnd, long Counter, BSTR* Field)
{
    double amount = 0, increment = Counter > 40 ? 100 : Counter > 20 ? 10 : 1;

    if (Counter > 0 && Counter < 5)
        return;
    if (FAILED(VarR8FromStr(*Field, LOCALE_USER_DEFAULT, 0, &amount)))
        amount = 0;
    _variant_t value(Up ? amount + increment : amount - increment);
    BSTR bstrValue;
    if (SUCCEEDED(VarFormatNumber(&value, 2, -1, 0, 0, 0, &bstrValue))) {
        SysFreeString(*Field);
        *Field = bstrValue;
    }
}

void CMainDlg::OnFileEllipseClicked()
{
    CFileDialog dlg(TRUE, NULL, NULL, OFN_FILEMUSTEXIST | OFN_HIDEREADONLY, _T("All Files (*.*)|*.*||"), this);
    if (dlg.DoModal() == IDOK)
        Field(IDC_FILE)->Text = (LPCTSTR) dlg.GetPathName();
}

// The events of the last field, after which all fields have changed.
void CMainDlg::OnColorsChange(BOOL Active)
{
    if (m_fInitialized)
        PostMessage(WM_APP_PICTURE);
}

void CMainDlg::OnDPIChanged(long DPI)
{
    if (m_fInitialized)
        PostMessage(WM_APP_PICTURE);
}

LRESULT CMainDlg::OnAppPicture(WPARAM wParam, LPARAM lParam)
{
    LoadPicture();
    ShowPictures();
    SetInvalidColors();
    SetCaptionColors();
    return 0;
}
