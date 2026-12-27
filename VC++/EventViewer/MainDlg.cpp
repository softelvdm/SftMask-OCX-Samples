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

#define WM_APP_LAYOUT               (WM_APP + 1)

#ifndef WM_DPICHANGED
#define WM_DPICHANGED               0x02E0
#endif

static LPCTSTR g_partNumbers[] = { _T("AB-1001"), _T("AB-1002"), _T("AC-2040"), _T("BX-0815"), _T("BX-0900"), _T("CD-3141") };

/////////////////////////////////////////////////////////////////////////////
// Layout

// How far the edges of the controls move when the dialog grows, in percent of its additional width and height
static const CDialogLayout::ANCHOR g_anchors[] = {
    { IDC_HELPTEXT, 0, 0, 100, 0 },
    { IDC_EVENTS, 0, 0, 100, 100 },
    { IDC_MOUSEMOVE, 100, 0, 100, 0 },
    { IDC_CALCULATOR, 100, 0, 100, 0 },
    { IDC_CLEAR, 100, 0, 100, 0 },
    { 0, 0, 0, 0, 0 },                  // all others
};

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

BEGIN_MESSAGE_MAP(CMainDlg, CDialog)
    ON_BN_CLICKED(IDC_CLEAR, OnClear)
    ON_WM_DESTROY()
    ON_WM_SIZE()
    ON_WM_GETMINMAXINFO()
    ON_MESSAGE(WM_DPICHANGED, OnDpiChanged)
    ON_MESSAGE(WM_APP_LAYOUT, OnAppLayout)
END_MESSAGE_MAP()

// The events left out here are for OLE drag & drop.
BEGIN_EVENTSINK_MAP(CMainDlg, CDialog)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 11 /* FocusIn */, OnFocusIn, VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 12 /* FocusOut */, OnFocusOut, VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 8 /* Change */, OnChange, VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 30 /* ValidationError */, OnValidationError, VTS_I4 VTS_BSTR VTS_I4 VTS_I2 VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 9 /* CustomValidation */, OnCustomValidation, VTS_I4 VTS_PBOOL)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 29 /* UpDownPress */, OnUpDownPress, VTS_I4 VTS_BOOL VTS_I4 VTS_I4 VTS_I4 VTS_PBSTR)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 36 /* UpDownHandled */, OnUpDownHandled, VTS_I4 VTS_BOOL)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 13 /* InvokingCalculator */, OnInvokingCalculator, VTS_I4 VTS_PI2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 37 /* DropDown */, OnDropDown, VTS_I4 VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 28 /* UpdateMonth */, OnUpdateMonth, VTS_I4 VTS_DATE)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 2 /* CalendarKeyDown */, OnCalendarKeyDown, VTS_I4 VTS_PI2 VTS_I2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 3 /* CalendarKeyPress */, OnCalendarKeyPress, VTS_I4 VTS_PI2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 4 /* CalendarKeyUp */, OnCalendarKeyUp, VTS_I4 VTS_PI2 VTS_I2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 5 /* CalculatorKeyDown */, OnCalculatorKeyDown, VTS_I4 VTS_PI2 VTS_I2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 6 /* CalculatorKeyPress */, OnCalculatorKeyPress, VTS_I4 VTS_PI2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 7 /* CalculatorKeyUp */, OnCalculatorKeyUp, VTS_I4 VTS_PI2 VTS_I2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 35 /* Matching */, OnMatching, VTS_I4 VTS_BSTR VTS_PBSTR VTS_PBOOL)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 33 /* MatchAddCustomItems */, OnMatchAddCustomItems, VTS_I4 VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 32 /* MatchAccept */, OnMatchAccept, VTS_I4 VTS_BSTR VTS_PBSTR VTS_PBOOL)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 34 /* MatchCustom */, OnMatchCustom, VTS_I4 VTS_BSTR VTS_BSTR VTS_I2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 39 /* EllipseClicked */, OnEllipseClicked, VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 27 /* PrePaste */, OnPrePaste, VTS_I4 VTS_PBSTR)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 31 /* InputModeUpdate */, OnInputModeUpdate, VTS_I4 VTS_BOOL)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 14 /* KeyDown */, OnKeyDown, VTS_I4 VTS_PI2 VTS_I2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 15 /* KeyPress */, OnKeyPress, VTS_I4 VTS_PI2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 16 /* KeyUp */, OnKeyUp, VTS_I4 VTS_PI2 VTS_I2)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 18 /* MouseDown */, OnMouseDown, VTS_I4 VTS_I2 VTS_I2 VTS_I4 VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 20 /* MouseUp */, OnMouseUp, VTS_I4 VTS_I2 VTS_I2 VTS_I4 VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 17 /* MouseDblClk */, OnMouseDblClk, VTS_I4 VTS_I2 VTS_I2 VTS_I4 VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 19 /* MouseMove */, OnMouseMove, VTS_I4 VTS_I2 VTS_I2 VTS_I4 VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 38 /* SizeChange */, OnSizeChange, VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 40 /* DarkModeChange */, OnDarkModeChange, VTS_I4 VTS_BOOL)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 41 /* HighContrastChange */, OnHighContrastChange, VTS_I4 VTS_BOOL)
    ON_EVENT_RANGE(CMainDlg, IDC_AMOUNT, IDC_PART, 42 /* DPIChanged */, OnDPIChanged, VTS_I4 VTS_I4)
END_EVENTSINK_MAP()

CMainDlg::CMainDlg(CWnd* pParent) : CDialog(CMainDlg::IDD, pParent), m_NewPart(9000)
{
    m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CMainDlg::DoDataExchange(CDataExchange* pDX)
{
    CDialog::DoDataExchange(pDX);
    DDX_Control(pDX, IDC_EVENTS, m_Events);
}

BOOL CMainDlg::OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
    // Route through SftDarkMode first so it can handle WM_CTLCOLOR*, WM_ERASEBKGND, etc.
    INT_PTR dmResult;
    BOOL fHandled = SftDarkMode_HandleDialogMessage(m_hWnd, message, wParam, lParam, &dmResult);
    if (message == WM_SETTINGCHANGE && m_Events.m_hWnd)
        m_Events.ApplyColors();         // dark mode may have changed
    if (fHandled) {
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

    m_Events.Init();
    m_Amount = GetDlgItem(IDC_AMOUNT)->GetControlUnknown();
    m_Date = GetDlgItem(IDC_DATE)->GetControlUnknown();
    m_Part = GetDlgItem(IDC_PART)->GetControlUnknown();
    ASSERT(m_Amount != NULL && m_Date != NULL && m_Part != NULL);
    for (UINT id = IDC_AMOUNT; id <= IDC_PART; ++id) {
        ISftMaskPtr pField = GetField(id);
        pField->DarkMode = darkSftMaskAuto;
        pField->HighContrastMode = highContrastSftMaskAuto;
        pField->PromptUnderline = VARIANT_TRUE;
    }
    m_Amount->Text = _bstr_t(_variant_t(125.5));
    COleDateTime now = COleDateTime::GetCurrentTime();
    m_Date->Contents->DateTime = COleDateTime(now.GetYear(), now.GetMonth(), now.GetDay(), 0, 0, 0);
    m_Part->Text = _T("BX-0815");

    // The entries are saved in a file in the user's application data folder.
    COleSafeArray entries;
    entries.CreateOneDim(VT_BSTR, _countof(g_partNumbers));
    for (long i = 0; i < _countof(g_partNumbers); ++i)
        entries.PutElement(&i, _bstr_t(g_partNumbers[i]).GetBSTR());
    m_Part->AutoComplete->File = _T("-\\Softelvdm\\Samples\\SftMask OCX\\Parts");
    m_Part->AutoComplete->Seed(entries);

    SetDlgItemText(IDC_HELPTEXT, _T("The events of the three fields are listed below with their arguments.\n")
        _T("- Type +, -, * or / in the amount to open the calculator. Amounts over 10,000 are refused.\n")
        _T("- Press Alt+Down in the date to open the calendar, and go to other months.\n")
        _T("- Type a letter in the part number for suggestions. The last one and the button enter a new number.\n")
        _T("- Type characters that a field doesn't accept, and paste text."));

    SftDarkMode_ApplyToDialog(m_hWnd);
    m_Events.ApplyColors();
    m_Layout.Init(this, g_anchors, m_Amount->DPI);
    m_Events.SizeColumns();
    CenterWindow();
    m_Events.Clear();
    return TRUE;
}

void CMainDlg::OnOK()
{
    // the Enter key doesn't close the dialog
}

void CMainDlg::OnDestroy()
{
    m_Amount = NULL;
    m_Date = NULL;
    m_Part = NULL;
    CDialog::OnDestroy();
}

void CMainDlg::OnSize(UINT type, int cx, int cy)
{
    CDialog::OnSize(type, cx, cy);
    if (m_Amount)
        OnAppLayout(0, 0);
}

void CMainDlg::OnGetMinMaxInfo(MINMAXINFO* lpInfo)
{
    CDialog::OnGetMinMaxInfo(lpInfo);
    if (m_Amount)
        m_Layout.GetMinSize(m_Amount->DPI, lpInfo->ptMinTrackSize);
}

LRESULT CMainDlg::OnDpiChanged(WPARAM wParam, LPARAM lParam)
{
    PostMessage(WM_APP_LAYOUT);         // after Windows has moved the controls
    return Default();
}

LRESULT CMainDlg::OnAppLayout(WPARAM wParam, LPARAM lParam)
{
    m_Layout.Apply(m_Amount->DPI);
    m_Events.SizeColumns();
    return 0;
}

/////////////////////////////////////////////////////////////////////////////
// Fields

ISftMaskPtr CMainDlg::GetField(UINT id)
{
    return id == IDC_AMOUNT ? m_Amount : id == IDC_DATE ? m_Date : m_Part;
}

CString CMainDlg::FieldText(UINT id)
{
    return GetField(id) ? (LPCTSTR) GetField(id)->Text : _T("");
}

// The control asks for the next amount because its mask has no limits. The counter grows while the button or key is held.
void CMainDlg::NextAmount(BSTR* Field, BOOL Up, long Counter)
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

void CMainDlg::SetNewPartNumber()
{
    CString strPart;
    strPart.Format(_T("ZZ-%d"), ++m_NewPart);
    m_Part->Text = (LPCTSTR) strPart;
}

/////////////////////////////////////////////////////////////////////////////
// Event Log

static CString Format(LPCTSTR lpszFormat, ...)
{
    CString text;
    va_list args;
    va_start(args, lpszFormat);
    text.FormatV(lpszFormat, args);
    va_end(args);
    return text;
}

static LPCTSTR Bool(VARIANT_BOOL value)
{
    return value != VARIANT_FALSE ? _T("True") : _T("False");
}

static LPCTSTR BstrText(BSTR bstr)
{
    return bstr ? bstr : _T("");
}

static LPCTSTR FailureName(long Failure)
{
    static const LPCTSTR names[] = {
        _T("None"), _T("Custom"), _T("Delayed"), _T("ValidProp"), _T("Input"), _T("Delete"), _T("DateInvalid"), _T("DateTimeRange"),
    };
    return Failure >= 0 && Failure < _countof(names) ? names[Failure] : _T("");
}

static LPCTSTR DropDownName(long Status)
{
    static const LPCTSTR names[] = {
        _T("HideCalendar"), _T("ShowCalendar"), _T("HideCalculator"), _T("ShowCalculator"), _T("HideAutoComplete"), _T("ShowAutoComplete"),
    };
    return Status >= 0 && Status < _countof(names) ? names[Status] : _T("");
}

// Lists an event of a field with its arguments, the text of the field and what this sample does about it.
void CMainDlg::LogEvent(UINT id, LPCTSTR lpszEvent, const CString& strData, const CString& strText, LPCTSTR lpszNote)
{
    if (!m_Events.m_hWnd)
        return;                         // while the dialog is created
    CString strTitle = CString(id == IDC_AMOUNT ? _T("Amount.") : id == IDC_DATE ? _T("Date.") : _T("Part Number.")) + lpszEvent;
    if (!strText.IsEmpty())
        strTitle += _T(" (") + strText + _T(")");
    if (*lpszNote)
        strTitle = strTitle + _T(" - ") + lpszNote;
    m_Events.AddEvent(strTitle, strData);
}

void CMainDlg::OnClear()
{
    m_Events.Clear();
}

/////////////////////////////////////////////////////////////////////////////
// Events

BOOL CMainDlg::OnFocusIn(UINT id)
{
    LogEvent(id, _T("FocusIn"));
    return TRUE;
}

BOOL CMainDlg::OnFocusOut(UINT id)
{
    LogEvent(id, _T("FocusOut"));
    return TRUE;
}

BOOL CMainDlg::OnChange(UINT id)
{
    LogEvent(id, _T("Change"), CString(), FieldText(id));
    return TRUE;
}

BOOL CMainDlg::OnValidationError(UINT id, LPCTSTR Text, long Failure, short KeyAscii, long InvalidPos)
{
    LogEvent(id, _T("ValidationError"), Format(_T("Text=%s Failure=%s KeyAscii=%d InvalidPos=%d"), Text, FailureName(Failure), KeyAscii, InvalidPos));
    return TRUE;
}

BOOL CMainDlg::OnCustomValidation(UINT id, VARIANT_BOOL* Cancel)
{
    double amount = 0;
    if (id == IDC_AMOUNT && SUCCEEDED(VarR8FromStr(m_Amount->Text, LOCALE_USER_DEFAULT, 0, &amount)) && amount > 10000)
        *Cancel = VARIANT_TRUE;
    LogEvent(id, _T("CustomValidation"), Format(_T("Cancel=%s"), Bool(*Cancel)), CString(), *Cancel ? _T("over 10,000, refused") : _T(""));
    return TRUE;
}

BOOL CMainDlg::OnUpDownPress(UINT id, VARIANT_BOOL Up, long FieldStart, long FieldEnd, long Counter, BSTR* Field)
{
    LogEvent(id, _T("UpDownPress"), Format(_T("Up=%s FieldStart=%d FieldEnd=%d Counter=%d Field=%s"), Bool(Up), FieldStart, FieldEnd, Counter, BstrText(*Field)));
    NextAmount(Field, Up, Counter);
    return TRUE;
}

BOOL CMainDlg::OnUpDownHandled(UINT id, VARIANT_BOOL Up)
{
    LogEvent(id, _T("UpDownHandled"), Format(_T("Up=%s"), Bool(Up)));
    return TRUE;
}

BOOL CMainDlg::OnInvokingCalculator(UINT id, short* KeyAscii)
{
    LogEvent(id, _T("InvokingCalculator"), Format(_T("KeyAscii=%d"), *KeyAscii), CString(), IsDlgButtonChecked(IDC_CALCULATOR) ? _T("refused") : _T(""));
    if (IsDlgButtonChecked(IDC_CALCULATOR))
        *KeyAscii = 0;
    return TRUE;
}

BOOL CMainDlg::OnDropDown(UINT id, long Status)
{
    LogEvent(id, _T("DropDown"), Format(_T("Status=%s"), DropDownName(Status)));
    return TRUE;
}

BOOL CMainDlg::OnUpdateMonth(UINT id, DATE Dt)
{
    LogEvent(id, _T("UpdateMonth"), Format(_T("Dt=%s"), (LPCTSTR) COleDateTime(Dt).Format(VAR_DATEVALUEONLY)));
    // the last days of the months are bold
    COleDateTime month(Dt);
    for (int i = 1; i <= 3; ++i) {
        int next = month.GetYear() * 12 + month.GetMonth() - 1 + i;
        m_Date->Calendar->BoldDate = COleDateTime(next / 12, next % 12 + 1, 1, 0, 0, 0) - COleDateTimeSpan(1, 0, 0, 0);
    }
    return TRUE;
}

BOOL CMainDlg::OnCalendarKeyDown(UINT id, short* KeyCode, short Shift)
{
    LogEvent(id, _T("CalendarKeyDown"), Format(_T("KeyCode=0x%02X Shift=%d"), *KeyCode, Shift));
    return TRUE;
}

BOOL CMainDlg::OnCalendarKeyPress(UINT id, short* KeyAscii)
{
    LogEvent(id, _T("CalendarKeyPress"), Format(_T("KeyAscii=%d"), *KeyAscii));
    return TRUE;
}

BOOL CMainDlg::OnCalendarKeyUp(UINT id, short* KeyCode, short Shift)
{
    LogEvent(id, _T("CalendarKeyUp"), Format(_T("KeyCode=0x%02X Shift=%d"), *KeyCode, Shift));
    return TRUE;
}

BOOL CMainDlg::OnCalculatorKeyDown(UINT id, short* KeyCode, short Shift)
{
    LogEvent(id, _T("CalculatorKeyDown"), Format(_T("KeyCode=0x%02X Shift=%d"), *KeyCode, Shift));
    return TRUE;
}

BOOL CMainDlg::OnCalculatorKeyPress(UINT id, short* KeyAscii)
{
    LogEvent(id, _T("CalculatorKeyPress"), Format(_T("KeyAscii=%d"), *KeyAscii));
    return TRUE;
}

BOOL CMainDlg::OnCalculatorKeyUp(UINT id, short* KeyCode, short Shift)
{
    LogEvent(id, _T("CalculatorKeyUp"), Format(_T("KeyCode=0x%02X Shift=%d"), *KeyCode, Shift));
    return TRUE;
}

BOOL CMainDlg::OnMatching(UINT id, LPCTSTR Text, BSTR* EntryText, VARIANT_BOOL* Accept)
{
    LogEvent(id, _T("Matching"), Format(_T("Text=%s EntryText=%s Accept=%s"), Text, BstrText(*EntryText), Bool(*Accept)));
    return TRUE;
}

BOOL CMainDlg::OnMatchAddCustomItems(UINT id, long Count)
{
    LogEvent(id, _T("MatchAddCustomItems"), Format(_T("Count=%d"), Count));
    if (id == IDC_PART)
        m_Part->AutoComplete->AddBottom(_T("New part number"), 1);
    return TRUE;
}

BOOL CMainDlg::OnMatchAccept(UINT id, LPCTSTR Text, BSTR* EntryText, VARIANT_BOOL* Accept)
{
    LogEvent(id, _T("MatchAccept"), Format(_T("Text=%s EntryText=%s Accept=%s"), Text, BstrText(*EntryText), Bool(*Accept)));
    return TRUE;
}

BOOL CMainDlg::OnMatchCustom(UINT id, LPCTSTR Text, LPCTSTR EntryText, short EntryType)
{
    LogEvent(id, _T("MatchCustom"), Format(_T("Text=%s EntryText=%s EntryType=%d"), Text, EntryText, EntryType));
    SetNewPartNumber();
    return TRUE;
}

BOOL CMainDlg::OnEllipseClicked(UINT id)
{
    LogEvent(id, _T("EllipseClicked"));
    SetNewPartNumber();
    return TRUE;
}

BOOL CMainDlg::OnPrePaste(UINT id, BSTR* Text)
{
    LogEvent(id, _T("PrePaste"), Format(_T("Text=%s"), BstrText(*Text)));
    return TRUE;
}

BOOL CMainDlg::OnInputModeUpdate(UINT id, VARIANT_BOOL InsertMode)
{
    LogEvent(id, _T("InputModeUpdate"), Format(_T("InsertMode=%s"), Bool(InsertMode)));
    return TRUE;
}

BOOL CMainDlg::OnKeyDown(UINT id, short* KeyCode, short Shift)
{
    LogEvent(id, _T("KeyDown"), Format(_T("KeyCode=0x%02X Shift=%d"), *KeyCode, Shift));
    return TRUE;
}

BOOL CMainDlg::OnKeyPress(UINT id, short* KeyAscii)
{
    LogEvent(id, _T("KeyPress"), Format(_T("KeyAscii=%d"), *KeyAscii));
    return TRUE;
}

BOOL CMainDlg::OnKeyUp(UINT id, short* KeyCode, short Shift)
{
    LogEvent(id, _T("KeyUp"), Format(_T("KeyCode=0x%02X Shift=%d"), *KeyCode, Shift));
    return TRUE;
}

BOOL CMainDlg::OnMouseDown(UINT id, short Button, short Shift, long xPos, long yPos)
{
    LogEvent(id, _T("MouseDown"), Format(_T("Button=%d Shift=%d xPos=%d yPos=%d"), Button, Shift, xPos, yPos));
    return TRUE;
}

BOOL CMainDlg::OnMouseUp(UINT id, short Button, short Shift, long xPos, long yPos)
{
    LogEvent(id, _T("MouseUp"), Format(_T("Button=%d Shift=%d xPos=%d yPos=%d"), Button, Shift, xPos, yPos));
    return TRUE;
}

BOOL CMainDlg::OnMouseDblClk(UINT id, short Button, short Shift, long xPos, long yPos)
{
    LogEvent(id, _T("MouseDblClk"), Format(_T("Button=%d Shift=%d xPos=%d yPos=%d"), Button, Shift, xPos, yPos));
    return TRUE;
}

BOOL CMainDlg::OnMouseMove(UINT id, short Button, short Shift, long xPos, long yPos)
{
    if (!IsDlgButtonChecked(IDC_MOUSEMOVE))
        return TRUE;
    LogEvent(id, _T("MouseMove"), Format(_T("Button=%d Shift=%d xPos=%d yPos=%d"), Button, Shift, xPos, yPos));
    return TRUE;
}

BOOL CMainDlg::OnSizeChange(UINT id)
{
    LogEvent(id, _T("SizeChange"));
    return TRUE;
}

BOOL CMainDlg::OnDarkModeChange(UINT id, VARIANT_BOOL Active)
{
    LogEvent(id, _T("DarkModeChange"), Format(_T("Active=%s"), Bool(Active)));
    return TRUE;
}

BOOL CMainDlg::OnHighContrastChange(UINT id, VARIANT_BOOL Active)
{
    LogEvent(id, _T("HighContrastChange"), Format(_T("Active=%s"), Bool(Active)));
    return TRUE;
}

BOOL CMainDlg::OnDPIChanged(UINT id, long DPI)
{
    LogEvent(id, _T("DPIChanged"), Format(_T("DPI=%d"), DPI));
    return TRUE;
}
