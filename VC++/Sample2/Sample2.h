// Sample2.h : main header file for the SAMPLE2 application
//

#if !defined(AFX_Sample2_H__C015C608_5361_4A72_A39F_75AFCF76C60E__INCLUDED_)
#define AFX_Sample2_H__C015C608_5361_4A72_A39F_75AFCF76C60E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols

/////////////////////////////////////////////////////////////////////////////
// CSample2App:
// See Sample2.cpp for the implementation of this class
//

class CSample2App : public CWinApp
{
public:
	CSample2App();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSample2App)
	public:
	virtual BOOL InitInstance();
	//}}AFX_VIRTUAL

// Implementation

	//{{AFX_MSG(CSample2App)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_Sample2_H__C015C608_5361_4A72_A39F_75AFCF76C60E__INCLUDED_)
