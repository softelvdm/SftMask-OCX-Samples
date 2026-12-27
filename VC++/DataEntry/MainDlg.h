/****************************************************************************/
/* SftMask/OCX 8.0 - ActiveX Masked Edit Control                            */
/* Copyright (C) 1998, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include "resource.h"
#include "DarkList.h"

enum { FIELDS = IDC_DISCOUNT - IDC_NAME + 1 };

struct CUSTOMER {
    CString values[FIELDS];             // the text of each field, except the date
    COleDateTime since;
};

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

class CMainDlg : public CDialog
{
public:
    CMainDlg(CWnd* pParent = NULL);

    enum { IDD = IDD_MAIN };

protected:
    HICON m_hIcon;
    ISftMaskPtr m_Fields[FIELDS];       // in the order of the controls' IDs
    CDarkList m_List;
    CArray<CUSTOMER, const CUSTOMER&> m_Customers;
    int m_Current;                      // the customer shown, or -1 for a new one
    BOOL m_fChanged;
    BOOL m_fLoading;                    // TRUE while the sample fills the fields
    HICON m_hRequired, m_hMissing, m_hWrong;

    ISftMaskPtr Field(int id) { return m_Fields[id - IDC_NAME]; }
    void InitFields();
    void InitCustomers();
    void LoadPictures();
    void SizeColumns();
    void ShowInList(int index);
    void ShowCustomer(int index);
    void ShowDate();
    void SetChanged(BOOL fChanged);
    CString GetProblem(int field);

    virtual void DoDataExchange(CDataExchange* pDX);
    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual void OnCancel();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnCustomerChanged(NMHDR* pNMHDR, LRESULT* pResult);
    afx_msg void OnNew();
    afx_msg void OnDelete();
    afx_msg void OnSave();
    afx_msg void OnUndo();
    afx_msg void OnDestroy();
    afx_msg LRESULT OnAppPictures(WPARAM wParam, LPARAM lParam);
    DECLARE_MESSAGE_MAP()

    BOOL OnFieldChange(UINT id);
    BOOL OnFieldFocusOut(UINT id);
    BOOL OnFieldCustomValidation(UINT id, VARIANT_BOOL* Cancel);
    void OnPhonePrePaste(BSTR* Text);
    void OnDPIChanged(long DPI);
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
