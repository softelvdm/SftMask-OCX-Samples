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

#define WM_APP_PICTURES             (WM_APP + 1)

/////////////////////////////////////////////////////////////////////////////
// Data

static const struct {
    LPCTSTR lpszValues[FIELDS];
    int year, month, day;
} g_customers[] = {
    { { _T("Anna Berg"), _T("4075550142"), _T("anna.berg@contoso.com"), _T("Orlando"), _T("FL"), _T("32801"), _T(""), _T("25000"), _T("5") }, 2014, 3, 17 },
    { { _T("Joan Keller"), _T("3125550177"), _T("joan.keller@contoso.com"), _T("Chicago"), _T("IL"), _T("606111203"), _T(""), _T("40000"), _T("10") }, 2009, 10, 1 },
    { { _T("Li Wei"), _T("4155550109"), _T("li.wei@fabrikam.com"), _T("San Francisco"), _T("CA"), _T("94105"), _T(""), _T("15000"), _T("0") }, 2021, 6, 8 },
    { { _T("Marco Silva"), _T("3055550166"), _T("marco.silva@fabrikam.com"), _T("Miami"), _T("FL"), _T("33130"), _T(""), _T("8000"), _T("0") }, 2023, 1, 23 },
    { { _T("Maria Rossi"), _T("6175550121"), _T("maria.rossi@northwind.com"), _T("Boston"), _T("MA"), _T("021103007"), _T(""), _T("60000"), _T("12") }, 2006, 5, 30 },
    { { _T("Omar Haddad"), _T("3135550188"), _T("omar.haddad@northwind.com"), _T("Detroit"), _T("MI"), _T("48226"), _T(""), _T("12000"), _T("3") }, 2018, 11, 12 },
    { { _T("Priya Nair"), _T("2065550134"), _T("priya.nair@contoso.com"), _T("Seattle"), _T("WA"), _T("98101"), _T(""), _T("30000"), _T("8") }, 2016, 8, 4 },
    { { _T("Tom Becker"), _T("5125550155"), _T("tom.becker@contoso.com"), _T("Austin"), _T("TX"), _T("78701"), _T(""), _T("5000"), _T("0") }, 2025, 2, 14 },
};

// the messages for fields that are empty and for fields with wrong input, in the order of the fields
static const struct {
    LPCTSTR lpszEmpty, lpszInvalid;
} g_messages[FIELDS] = {
    { _T("Enter the name of the customer."), _T("") },
    { _T("Enter a phone number."), _T("A phone number has ten digits.") },
    { _T("Enter an e-mail address."), _T("An e-mail address looks like name@example.com.") },
    { _T(""), _T("") },
    { _T(""), _T("Enter the two letters of a state, such as FL.") },
    { _T(""), _T("A ZIP code has five or nine digits.") },
    { _T("Enter the date of the first order."), _T("Enter a date that isn't in the future.") },
    { _T("Enter a credit limit."), _T("The credit limit can be up to 100,000.") },
    { _T("Enter a discount, or 0 for none."), _T("The discount can be up to 25 percent.") },
};

static LPCTSTR g_cities[] = {
    _T("Atlanta"), _T("Austin"), _T("Baltimore"), _T("Boston"), _T("Charlotte"), _T("Chicago"), _T("Cleveland"), _T("Columbus"), _T("Dallas"),
    _T("Denver"), _T("Detroit"), _T("El Paso"), _T("Fort Worth"), _T("Houston"), _T("Jacksonville"), _T("Las Vegas"), _T("Los Angeles"),
    _T("Miami"), _T("Milwaukee"), _T("Minneapolis"), _T("Nashville"), _T("New Orleans"), _T("New York"), _T("Oklahoma City"), _T("Orlando"),
    _T("Philadelphia"), _T("Phoenix"), _T("Pittsburgh"), _T("Portland"), _T("Sacramento"), _T("Salt Lake City"), _T("San Antonio"),
    _T("San Diego"), _T("San Francisco"), _T("San Jose"), _T("Seattle"), _T("St. Louis"), _T("Tampa"), _T("Washington"),
};

static LPCTSTR g_states = _T(" AL AK AZ AR CA CO CT DE DC FL GA HI ID IL IN IA KS KY LA ME MD MA MI MN MS MO MT NE NV NH NJ NM NY NC ND OH OK OR PA RI SC SD TN TX UT VT VA WA WV WI WY ");

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

BEGIN_MESSAGE_MAP(CMainDlg, CDialog)
    ON_NOTIFY(LVN_ITEMCHANGED, IDC_CUSTOMERS, OnCustomerChanged)
    ON_BN_CLICKED(IDC_NEW, OnNew)
    ON_BN_CLICKED(IDC_DELETE, OnDelete)
    ON_BN_CLICKED(IDC_SAVE, OnSave)
    ON_BN_CLICKED(IDC_UNDO, OnUndo)
    ON_WM_DESTROY()
    ON_MESSAGE(WM_APP_PICTURES, OnAppPictures)
END_MESSAGE_MAP()

BEGIN_EVENTSINK_MAP(CMainDlg, CDialog)
    ON_EVENT_RANGE(CMainDlg, IDC_NAME, IDC_DISCOUNT, 8 /* Change */, OnFieldChange, VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_NAME, IDC_DISCOUNT, 12 /* FocusOut */, OnFieldFocusOut, VTS_I4)
    ON_EVENT_RANGE(CMainDlg, IDC_NAME, IDC_DISCOUNT, 9 /* CustomValidation */, OnFieldCustomValidation, VTS_I4 VTS_PBOOL)
    ON_EVENT(CMainDlg, IDC_PHONE, 27 /* PrePaste */, OnPhonePrePaste, VTS_PBSTR)
    ON_EVENT(CMainDlg, IDC_DISCOUNT, 42 /* DPIChanged */, OnDPIChanged, VTS_I4)
END_EVENTSINK_MAP()

CMainDlg::CMainDlg(CWnd* pParent) : CDialog(CMainDlg::IDD, pParent), m_Current(-1), m_fChanged(FALSE), m_fLoading(TRUE),
    m_hRequired(NULL), m_hMissing(NULL), m_hWrong(NULL)
{
    m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CMainDlg::DoDataExchange(CDataExchange* pDX)
{
    CDialog::DoDataExchange(pDX);
    DDX_Control(pDX, IDC_CUSTOMERS, m_List);
}

BOOL CMainDlg::OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
    // Route through SftDarkMode first so it can handle WM_CTLCOLOR*, WM_ERASEBKGND, etc.
    INT_PTR dmResult;
    BOOL fHandled = SftDarkMode_HandleDialogMessage(m_hWnd, message, wParam, lParam, &dmResult);
    if (message == WM_SETTINGCHANGE && m_List.m_hWnd)
        m_List.ApplyColors();           // dark mode may have changed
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

    InitFields();
    LoadPictures();
    InitCustomers();
    m_fLoading = FALSE;

    SftDarkMode_ApplyToDialog(m_hWnd);
    m_List.ApplyColors();
    CenterWindow();
    m_List.SetItemState(0, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
    m_List.SetFocus();
    return FALSE;
}

void CMainDlg::OnOK()
{
    // the Enter key doesn't close the dialog
}

void CMainDlg::OnCancel()
{
    // the Escape key undoes the changes first
    if (m_fChanged && GetKeyState(VK_ESCAPE) < 0)
        OnUndo();
    else
        CDialog::OnCancel();
}

void CMainDlg::OnDestroy()
{
    m_fLoading = TRUE;
    for (int i = 0; i < FIELDS; ++i)
        m_Fields[i] = NULL;
    CDialog::OnDestroy();
    HICON icons[] = { m_hRequired, m_hMissing, m_hWrong };
    for (int i = 0; i < _countof(icons); ++i)
        if (icons[i])
            DestroyIcon(icons[i]);
}

/////////////////////////////////////////////////////////////////////////////
// Fields

// The masks and captions are defined in the dialog resource, on the property pages of the controls.
void CMainDlg::InitFields()
{
    for (int i = 0; i < FIELDS; ++i) {
        ISftMaskPtr pField = m_Fields[i] = GetDlgItem(IDC_NAME + i)->GetControlUnknown();
        ASSERT(pField != NULL);
        pField->DarkMode = darkSftMaskAuto;
        pField->HighContrastMode = highContrastSftMaskAuto;
        pField->MessageRequired = g_messages[i].lpszEmpty;
        pField->MessageEmpty = g_messages[i].lpszEmpty;
        pField->MessageInvalid = g_messages[i].lpszInvalid;
    }
    COleDateTime today = COleDateTime::GetCurrentTime();
    Field(IDC_SINCE)->Calendar->FirstDate = COleDateTime(1990, 1, 1, 0, 0, 0);
    Field(IDC_SINCE)->Calendar->LastDate = COleDateTime(today.GetYear(), today.GetMonth(), today.GetDay(), 0, 0, 0);

    // The entries are saved in a file in the user's application data folder.
    COleSafeArray cities;
    cities.CreateOneDim(VT_BSTR, _countof(g_cities));
    for (long i = 0; i < _countof(g_cities); ++i)
        cities.PutElement(&i, _bstr_t(g_cities[i]).GetBSTR());
    Field(IDC_CITY)->AutoComplete->File = _T("-\\Softelvdm\\Samples\\SftMask OCX\\Customer Cities");
    Field(IDC_CITY)->AutoComplete->Seed(cities);
}

// Windows' own icons are available in every size, so they are sharp at any DPI.
static HICON LoadStockIcon(SHSTOCKICONID id, int size)
{
    SHSTOCKICONINFO info;
    HICON hIcon = NULL;

    memset(&info, 0, sizeof(info));
    info.cbSize = sizeof(info);
    if (SUCCEEDED(SHGetStockIconInfo(id, SHGSI_ICONLOCATION, &info)))
        SHDefExtractIconW(info.szPath, info.iIcon, 0, &hIcon, NULL, (UINT) size);
    return hIcon;
}

// A control shows one of these pictures while something is wrong, and its message as a tooltip.
void CMainDlg::LoadPictures()
{
    HICON oldIcons[] = { m_hRequired, m_hMissing, m_hWrong };
    int size = MulDiv(16, m_Fields[0]->DPI, 96);

    m_hRequired = LoadStockIcon(SIID_INFO, size);
    m_hMissing = LoadStockIcon(SIID_WARNING, size);
    m_hWrong = LoadStockIcon(SIID_ERROR, size);
    for (int i = 0; i < FIELDS; ++i) {
        m_Fields[i]->ImageRequired->IconHandle = (LONG_PTR) m_hRequired;
        m_Fields[i]->ImageEmpty->IconHandle = (LONG_PTR) m_hMissing;
        m_Fields[i]->ImageInvalid->IconHandle = (LONG_PTR) m_hWrong;
    }
    for (int i = 0; i < _countof(oldIcons); ++i)
        if (oldIcons[i])
            DestroyIcon(oldIcons[i]);
}

// While the date doesn't have the input focus, it is shown in the long format.
void CMainDlg::ShowDate()
{
    ISftMaskPtr pSince = Field(IDC_SINCE);
    TCHAR szDate[100] = _T("");
    SYSTEMTIME st;

    if (pSince->Contents->Valid && COleDateTime(pSince->Contents->DateTime).GetAsSystemTime(st))
        GetDateFormat(LOCALE_USER_DEFAULT, DATE_LONGDATE, &st, NULL, szDate, _countof(szDate));
    pSince->FormattedText = szDate;
}

CString CMainDlg::GetProblem(int field)
{
    return m_Fields[field]->Contents->Empty ? g_messages[field].lpszEmpty : g_messages[field].lpszInvalid;
}

/////////////////////////////////////////////////////////////////////////////
// Customers

void CMainDlg::InitCustomers()
{
    m_List.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_DOUBLEBUFFER);
    m_List.InsertColumn(0, _T("Name"));
    m_List.InsertColumn(1, _T("City"));
    m_List.InsertColumn(2, _T("Credit Limit"), LVCFMT_RIGHT);
    SizeColumns();
    for (int i = 0; i < _countof(g_customers); ++i) {
        CUSTOMER customer;
        for (int col = 0; col < FIELDS; ++col)
            customer.values[col] = g_customers[i].lpszValues[col];
        customer.since = COleDateTime(g_customers[i].year, g_customers[i].month, g_customers[i].day, 0, 0, 0);
        m_Customers.Add(customer);
        m_List.InsertItem(i, _T(""));
        ShowInList(i);
    }
}

void CMainDlg::SizeColumns()
{
    CRect rect;
    m_List.GetWindowRect(&rect);
    int width = rect.Width() - 3 * GetSystemMetrics(SM_CXVSCROLL) / 2;
    m_List.SetColumnWidth(0, width * 38 / 100);
    m_List.SetColumnWidth(1, width * 34 / 100);
    m_List.SetColumnWidth(2, width - width * 38 / 100 - width * 34 / 100);
}

void CMainDlg::ShowInList(int index)
{
    const CUSTOMER& customer = m_Customers[index];
    _variant_t credit(customer.values[IDC_CREDIT - IDC_NAME]);
    BSTR bstrCredit = NULL;

    VarFormatCurrency(&credit, 0, -2, -2, -2, 0, &bstrCredit);
    m_List.SetItemText(index, 0, customer.values[0]);
    m_List.SetItemText(index, 1, customer.values[IDC_CITY - IDC_NAME]);
    m_List.SetItemText(index, 2, bstrCredit ? bstrCredit : _T(""));
    SysFreeString(bstrCredit);
}

// Shows a customer, or empty fields for a new one.
void CMainDlg::ShowCustomer(int index)
{
    m_fLoading = TRUE;
    m_Current = index;
    for (int id = IDC_NAME; id <= IDC_DISCOUNT; ++id) {
        if (id == IDC_SINCE)
            continue;
        if (index >= 0)
            Field(id)->Text = (LPCTSTR) m_Customers[index].values[id - IDC_NAME];
        else
            Field(id)->Text = id == IDC_CREDIT || id == IDC_DISCOUNT ? _T("0") : _T("");
    }
    if (index >= 0)
        Field(IDC_SINCE)->Contents->DateTime = m_Customers[index].since;
    else
        Field(IDC_SINCE)->Text = _T("");
    ShowDate();
    m_fLoading = FALSE;
    SetChanged(FALSE);
}

// The customer that is changed has to be saved before another one can be chosen.
void CMainDlg::SetChanged(BOOL fChanged)
{
    m_fChanged = fChanged;
    GetDlgItem(IDC_SAVE)->EnableWindow(m_fChanged);
    GetDlgItem(IDC_UNDO)->EnableWindow(m_fChanged);
    m_List.EnableWindow(!m_fChanged);
    GetDlgItem(IDC_NEW)->EnableWindow(!m_fChanged);
    GetDlgItem(IDC_DELETE)->EnableWindow(!m_fChanged && m_Current >= 0);
    SetDlgItemText(IDC_MESSAGE, m_fChanged ? _T("Save or undo the changes to choose another customer.") : _T(""));
}

void CMainDlg::OnCustomerChanged(NMHDR* pNMHDR, LRESULT* pResult)
{
    NMLISTVIEW* pItem = (NMLISTVIEW*) pNMHDR;

    if (!m_fLoading && (pItem->uNewState & LVIS_SELECTED) && !(pItem->uOldState & LVIS_SELECTED))
        ShowCustomer(pItem->iItem);
    *pResult = 0;
}

void CMainDlg::OnNew()
{
    m_fLoading = TRUE;
    m_List.SetItemState(-1, 0, LVIS_SELECTED);
    ShowCustomer(-1);
    SetDlgItemText(IDC_MESSAGE, _T("Enter the new customer. Fields with the blue picture are required."));
    GetDlgItem(IDC_NAME)->SetFocus();
}

void CMainDlg::OnDelete()
{
    int index = m_Current;

    if (AfxMessageBox(_T("Delete ") + m_Customers[index].values[0] + _T("?"), MB_YESNO | MB_ICONQUESTION) != IDYES)
        return;
    m_Customers.RemoveAt(index);
    m_List.DeleteItem(index);
    if (m_Customers.GetCount() > 0) {
        index = min(index, (int) m_Customers.GetCount() - 1);
        m_List.SetItemState(index, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
        m_List.SetFocus();
    } else {
        ShowCustomer(-1);
        GetDlgItem(IDC_NAME)->SetFocus();
    }
}

void CMainDlg::OnSave()
{
    // go to the first field that isn't right
    for (int i = 0; i < FIELDS; ++i) {
        if (!m_Fields[i]->Contents->Valid) {
            GetDlgItem(IDC_NAME + i)->SetFocus();
            SetDlgItemText(IDC_MESSAGE, GetProblem(i));
            return;
        }
    }

    CUSTOMER customer;
    for (int i = 0; i < FIELDS; ++i)
        customer.values[i] = (LPCTSTR) m_Fields[i]->Text;
    customer.since = Field(IDC_SINCE)->Contents->DateTime;
    m_fLoading = TRUE;
    if (m_Current < 0) {
        m_Current = (int) m_Customers.Add(customer);
        m_List.InsertItem(m_Current, _T(""));
    } else
        m_Customers[m_Current] = customer;
    ShowInList(m_Current);
    m_List.SetItemState(m_Current, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
    m_List.EnsureVisible(m_Current, FALSE);
    m_fLoading = FALSE;
    SetChanged(FALSE);
    SetDlgItemText(IDC_MESSAGE, customer.values[0] + _T(" was saved."));
    m_List.SetFocus();
}

void CMainDlg::OnUndo()
{
    ShowCustomer(m_Current);
    if (m_Current >= 0)
        m_List.SetFocus();
    else
        GetDlgItem(IDC_NAME)->SetFocus();
}

/////////////////////////////////////////////////////////////////////////////
// Field Events

BOOL CMainDlg::OnFieldChange(UINT id)
{
    if (!m_fLoading && !m_fChanged)
        SetChanged(TRUE);
    return TRUE;
}

// With delayed error handling, the control shows a picture for wrong input as soon as the application asks whether it is valid.
BOOL CMainDlg::OnFieldFocusOut(UINT id)
{
    if (m_fLoading || !m_fChanged)
        return TRUE;
    SetDlgItemText(IDC_MESSAGE, Field(id)->Contents->Valid ? _T("") : GetProblem(id - IDC_NAME));
    if (id == IDC_SINCE)
        ShowDate();
    return TRUE;
}

static BOOL IsEmail(const CString& strText)
{
    int at = strText.Find(_T('@'));
    return at > 0 && strText.Find(_T('.'), at) > at + 1 && strText.Right(1) != _T(".") && strText.Find(_T(' ')) < 0 && strText.Find(_T('@'), at + 1) < 0;
}

// What the masks can't check
BOOL CMainDlg::OnFieldCustomValidation(UINT id, VARIANT_BOOL* Cancel)
{
    if (!Field(id))
        return TRUE;                    // while the dialog is created
    CString strText = (LPCTSTR) Field(id)->Text;
    if (id == IDC_EMAIL && !IsEmail(strText))
        *Cancel = VARIANT_TRUE;
    else if (id == IDC_STATE && !Field(id)->Contents->Empty && !_tcsstr(g_states, _T(" ") + strText + _T(" ")))
        *Cancel = VARIANT_TRUE;
    return TRUE;
}

// Phone numbers can be pasted in any format, such as +1 407-555-0142.
void CMainDlg::OnPhonePrePaste(BSTR* Text)
{
    CString strDigits;

    for (LPCTSTR lpsz = *Text; lpsz && *lpsz; ++lpsz)
        if (*lpsz >= _T('0') && *lpsz <= _T('9'))
            strDigits += *lpsz;
    if (strDigits.GetLength() == 11 && strDigits[0] == _T('1'))
        strDigits.Delete(0);
    SysFreeString(*Text);
    *Text = strDigits.AllocSysString();
}

void CMainDlg::OnDPIChanged(long DPI)
{
    if (!m_fLoading)
        PostMessage(WM_APP_PICTURES);   // after Windows has moved the controls
}

LRESULT CMainDlg::OnAppPictures(WPARAM wParam, LPARAM lParam)
{
    LoadPictures();
    SizeColumns();
    return 0;
}
