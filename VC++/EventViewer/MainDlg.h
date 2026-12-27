/****************************************************************************/
/* SftMask/OCX 8.0 - ActiveX Masked Edit Control                            */
/* Copyright (C) 1998, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include "resource.h"
#include "DialogLayout.h"
#include "EventList.h"

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

class CMainDlg : public CDialog
{
public:
    CMainDlg(CWnd* pParent = NULL);

    enum { IDD = IDD_MAIN };
    ISftMaskPtr m_Amount, m_Date, m_Part;
    CEventList m_Events;

protected:
    HICON m_hIcon;
    CDialogLayout m_Layout;
    int m_NewPart;

    ISftMaskPtr GetField(UINT id);
    CString FieldText(UINT id);
    void NextAmount(BSTR* Field, BOOL Up, long Counter);
    void SetNewPartNumber();
    void LogEvent(UINT id, LPCTSTR lpszEvent, const CString& strData = CString(), const CString& strText = CString(), LPCTSTR lpszNote = _T(""));

    virtual void DoDataExchange(CDataExchange* pDX);
    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnClear();
    afx_msg void OnDestroy();
    afx_msg void OnSize(UINT type, int cx, int cy);
    afx_msg void OnGetMinMaxInfo(MINMAXINFO* lpInfo);
    afx_msg LRESULT OnDpiChanged(WPARAM wParam, LPARAM lParam);
    afx_msg LRESULT OnAppLayout(WPARAM wParam, LPARAM lParam);
    DECLARE_MESSAGE_MAP()

    BOOL OnFocusIn(UINT id);
    BOOL OnFocusOut(UINT id);
    BOOL OnChange(UINT id);
    BOOL OnValidationError(UINT id, LPCTSTR Text, long Failure, short KeyAscii, long InvalidPos);
    BOOL OnCustomValidation(UINT id, VARIANT_BOOL* Cancel);
    BOOL OnUpDownPress(UINT id, VARIANT_BOOL Up, long FieldStart, long FieldEnd, long Counter, BSTR* Field);
    BOOL OnUpDownHandled(UINT id, VARIANT_BOOL Up);
    BOOL OnInvokingCalculator(UINT id, short* KeyAscii);
    BOOL OnDropDown(UINT id, long Status);
    BOOL OnUpdateMonth(UINT id, DATE Dt);
    BOOL OnCalendarKeyDown(UINT id, short* KeyCode, short Shift);
    BOOL OnCalendarKeyPress(UINT id, short* KeyAscii);
    BOOL OnCalendarKeyUp(UINT id, short* KeyCode, short Shift);
    BOOL OnCalculatorKeyDown(UINT id, short* KeyCode, short Shift);
    BOOL OnCalculatorKeyPress(UINT id, short* KeyAscii);
    BOOL OnCalculatorKeyUp(UINT id, short* KeyCode, short Shift);
    BOOL OnMatching(UINT id, LPCTSTR Text, BSTR* EntryText, VARIANT_BOOL* Accept);
    BOOL OnMatchAddCustomItems(UINT id, long Count);
    BOOL OnMatchAccept(UINT id, LPCTSTR Text, BSTR* EntryText, VARIANT_BOOL* Accept);
    BOOL OnMatchCustom(UINT id, LPCTSTR Text, LPCTSTR EntryText, short EntryType);
    BOOL OnEllipseClicked(UINT id);
    BOOL OnPrePaste(UINT id, BSTR* Text);
    BOOL OnInputModeUpdate(UINT id, VARIANT_BOOL InsertMode);
    BOOL OnKeyDown(UINT id, short* KeyCode, short Shift);
    BOOL OnKeyPress(UINT id, short* KeyAscii);
    BOOL OnKeyUp(UINT id, short* KeyCode, short Shift);
    BOOL OnMouseDown(UINT id, short Button, short Shift, long xPos, long yPos);
    BOOL OnMouseUp(UINT id, short Button, short Shift, long xPos, long yPos);
    BOOL OnMouseDblClk(UINT id, short Button, short Shift, long xPos, long yPos);
    BOOL OnMouseMove(UINT id, short Button, short Shift, long xPos, long yPos);
    BOOL OnSizeChange(UINT id);
    BOOL OnDarkModeChange(UINT id, VARIANT_BOOL Active);
    BOOL OnHighContrastChange(UINT id, VARIANT_BOOL Active);
    BOOL OnDPIChanged(UINT id, long DPI);
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
