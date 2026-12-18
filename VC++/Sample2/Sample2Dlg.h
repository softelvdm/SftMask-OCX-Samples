// Sample2Dlg.h : header file
//
//{{AFX_INCLUDES()
#include "sftmask.h"
//}}AFX_INCLUDES

#if !defined(AFX_SAMPLE2DLG_H__5D8E3B21_20AF_417F_951C_5C6A3F1E6166__INCLUDED_)
#define AFX_SAMPLE2DLG_H__5D8E3B21_20AF_417F_951C_5C6A3F1E6166__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CSample2Dlg dialog

class CSample2Dlg : public CDialog
{
// Construction
public:
	CSample2Dlg(CWnd* pParent = NULL);	// standard constructor

    ISftMaskPtr m_vMask1, m_vMask2, m_vMask3, m_vMaskFiles1, m_vMaskFiles2;
    void SeedCities(ISftMaskPtr pMask, LPCWSTR lpszFile);

// Dialog Data
	//{{AFX_DATA(CSample2Dlg)
	enum { IDD = IDD_SAMPLE2_DIALOG };
	CSftMask	m_SftMaskDate;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSample2Dlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL
	virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CSample2Dlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnEllipseClickedSftMaskFiles1();
	DECLARE_EVENTSINK_MAP()
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SAMPLE2DLG_H__5D8E3B21_20AF_417F_951C_5C6A3F1E6166__INCLUDED_)
