// Sample1Dlg.h : header file
//
//{{AFX_INCLUDES()
#include "sftmask.h"
//}}AFX_INCLUDES

#if !defined(AFX_SAMPLE1DLG_H__AB3E6185_37B9_4C1E_85AB_D762AC0315B9__INCLUDED_)
#define AFX_SAMPLE1DLG_H__AB3E6185_37B9_4C1E_85AB_D762AC0315B9__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CSample1Dlg dialog

class CSample1Dlg : public CDialog
{
// Construction
public:
	CSample1Dlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	//{{AFX_DATA(CSample1Dlg)
	enum { IDD = IDD_SAMPLE1_DIALOG };
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSample1Dlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL
	virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
	HICON m_hIcon;

	ISftMaskPtr m_vSftMaskPhone, m_vSftMaskSSN, m_vSftMaskTodaysDate, m_vSftMaskTime, m_vSftMaskPercent, m_vSftMaskAmount, m_vSftMaskIPAddr, m_vSftMaskPswd;

	// Generated message map functions
	//{{AFX_MSG(CSample1Dlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnUpDownPressSftMaskAmount(BOOL Up, long FieldStart, long FieldEnd, long Counter, BSTR FAR* Field);
	DECLARE_EVENTSINK_MAP()
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SAMPLE1DLG_H__AB3E6185_37B9_4C1E_85AB_D762AC0315B9__INCLUDED_)
