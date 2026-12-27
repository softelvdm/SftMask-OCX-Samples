/****************************************************************************/
/* SftMask/OCX 8.0 - ActiveX Masked Edit Control                            */
/* Copyright (C) 1998, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include "resource.h"

enum { FIELDS = IDC_FILE - IDC_NAME + 1 };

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
    BOOL m_fInitialized;
    int m_Current;                      // the field with the input focus
    HICON m_hWarning;

    ISftMaskPtr Field(int id) { return m_Fields[id - IDC_NAME]; }
    void InitFields();
    void InitOptions();
    void FillCombo(int id, LPCTSTR* lpszItems, int count, int sel);
    void ApplyOption(UINT id);
    void LoadPicture();
    void ShowPictures();
    void SetInvalidColors();
    void SetCaptionColors();
    void ShowField();

    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnOption(UINT id);
    afx_msg void OnDestroy();
    afx_msg LRESULT OnAppPicture(WPARAM wParam, LPARAM lParam);
    DECLARE_MESSAGE_MAP()

    BOOL OnFieldFocusIn(UINT id);
    BOOL OnFieldChange(UINT id);
    BOOL OnFieldInputModeUpdate(UINT id, BOOL InsertMode);
    void OnAmountUpDownPress(BOOL Up, long FieldStart, long FieldEnd, long Counter, BSTR* Field);
    void OnFileEllipseClicked();
    void OnColorsChange(BOOL Active);
    void OnDPIChanged(long DPI);
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
