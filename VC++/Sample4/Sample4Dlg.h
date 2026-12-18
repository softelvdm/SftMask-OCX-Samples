// Sample4Dlg.h : header file
//
//{{AFX_INCLUDES()
#include "sftmask.h"
//}}AFX_INCLUDES

#if !defined(AFX_SAMPLE4DLG_H__5D8E3B21_20AF_417F_951C_5C6A3F1E6166__INCLUDED_)
#define AFX_SAMPLE4DLG_H__5D8E3B21_20AF_417F_951C_5C6A3F1E6166__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CSample4Dlg dialog

class CSample4Dlg : public CDialog
{
// Construction
public:
	CSample4Dlg(CWnd* pParent = NULL);	// standard constructor

    ISftMaskPtr m_vSftMaskName, m_vSftMaskCompany, m_vSftMaskZIP, m_vSftMaskDate, m_vSftMaskTelephone, m_vSftMaskAmount;

    // Dialog Data
	//{{AFX_DATA(CSample4Dlg)
	enum { IDD = IDD_SAMPLE4_DIALOG };
	CButton	m_CtlOK;
	CButton	m_CtlCancel;
	CStatic	m_CtlTitle;
	CSftMask	m_SftMaskDate;
	CSftMask	m_CtlAmount;
	CSftMask	m_CtlCompany;
	CSftMask	m_CtlDate;
	CSftMask	m_CtlName;
	CSftMask	m_CtlTelephone;
	CSftMask	m_CtlZIP;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSample4Dlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL
	virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CSample4Dlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnCustomValidationSftMaskZip(BOOL FAR* Cancel);
	virtual void OnOK();
	DECLARE_EVENTSINK_MAP()
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SAMPLE4DLG_H__5D8E3B21_20AF_417F_951C_5C6A3F1E6166__INCLUDED_)
