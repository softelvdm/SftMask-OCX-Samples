// Sample4Dlg.cpp : implementation file
//

#include "stdafx.h"
#include "Sample4.h"
#include "Sample4Dlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSample4Dlg dialog

CSample4Dlg::CSample4Dlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSample4Dlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSample4Dlg)
	//}}AFX_DATA_INIT
	// Note that LoadIcon does not require a subsequent DestroyIcon in Win32
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CSample4Dlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSample4Dlg)
	DDX_Control(pDX, IDOK, m_CtlOK);
	DDX_Control(pDX, IDCANCEL, m_CtlCancel);
	DDX_Control(pDX, IDC_TITLE, m_CtlTitle);
	DDX_Control(pDX, IDC_SFTMASKAMOUNT, m_CtlAmount);
	DDX_Control(pDX, IDC_SFTMASKCOMPANY, m_CtlCompany);
	DDX_Control(pDX, IDC_SFTMASKDATE, m_CtlDate);
	DDX_Control(pDX, IDC_SFTMASKNAME, m_CtlName);
	DDX_Control(pDX, IDC_SFTMASKTELEPHONE, m_CtlTelephone);
	DDX_Control(pDX, IDC_SFTMASKZIP, m_CtlZIP);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CSample4Dlg, CDialog)
	//{{AFX_MSG_MAP(CSample4Dlg)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSample4Dlg message handlers

BOOL CSample4Dlg::OnInitDialog()
{
	CDialog::OnInitDialog();

    SftDarkMode_ApplyToDialog(m_hWnd);
    for (CWnd* pWnd = GetWindow(GW_CHILD); pWnd != NULL; pWnd = pWnd->GetWindow(GW_HWNDNEXT)) {
        ISftMaskPtr pMask(pWnd->GetControlUnknown());
        if (pMask != NULL) {
            pMask->DarkMode = darkSftMaskAuto;                      // follow the Windows dark mode setting
            pMask->HighContrastMode = highContrastSftMaskAuto;     // follow the Windows High Contrast setting
        }
    }

	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon

    // set up variables for all SftMask/OCX controls
    m_vSftMaskName = m_CtlName.GetControlUnknown();
    _ASSERT(m_vSftMaskName != NULL);
    m_vSftMaskCompany = m_CtlCompany.GetControlUnknown();
    _ASSERT(m_vSftMaskCompany != NULL);
    m_vSftMaskZIP = m_CtlZIP.GetControlUnknown();
    _ASSERT(m_vSftMaskZIP != NULL);
    m_vSftMaskDate = m_CtlDate.GetControlUnknown();
    _ASSERT(m_vSftMaskDate != NULL);
    m_vSftMaskTelephone = m_CtlTelephone.GetControlUnknown();
    _ASSERT(m_vSftMaskTelephone != NULL);
    m_vSftMaskAmount = m_CtlAmount.GetControlUnknown();
    _ASSERT(m_vSftMaskAmount != NULL);

	return TRUE;  // return TRUE  unless you set the focus to a control
}

// If you add a minimize button to your dialog, you will need the code below
//  to draw the icon.  For MFC applications using the document/view model,
//  this is automatically done for you by the framework.

void CSample4Dlg::OnPaint() 
{
	if (IsIconic())
	{
		CPaintDC dc(this); // device context for painting

		SendMessage(WM_ICONERASEBKGND, (WPARAM) dc.GetSafeHdc(), 0);

		// Center icon in client rectangle
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		// Draw the icon
		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CDialog::OnPaint();
	}
}

// The system calls this to obtain the cursor to display while the user drags
//  the minimized window.
HCURSOR CSample4Dlg::OnQueryDragIcon()
{
	return (HCURSOR) m_hIcon;
}

BEGIN_EVENTSINK_MAP(CSample4Dlg, CDialog)
    //{{AFX_EVENTSINK_MAP(CSample4Dlg)
	ON_EVENT(CSample4Dlg, IDC_SFTMASKZIP, 9 /* CustomValidation */, OnCustomValidationSftMaskZip, VTS_PBOOL)
	//}}AFX_EVENTSINK_MAP
END_EVENTSINK_MAP()

void CSample4Dlg::OnCustomValidationSftMaskZip(BOOL FAR* Cancel) 
{
    if (m_vSftMaskZIP->Text != _bstr_t("11111")) {
        *Cancel = TRUE;
    }
}

void CSample4Dlg::OnOK() 
{
    if ((m_vSftMaskName->Contents->GetValid() == VARIANT_TRUE) &
            (m_vSftMaskCompany->Contents->GetValid() == VARIANT_TRUE) &
            (m_vSftMaskZIP->Contents->GetValid() == VARIANT_TRUE) &
            (m_vSftMaskDate->Contents->GetValid() == VARIANT_TRUE) &
            (m_vSftMaskTelephone->Contents->GetValid() == VARIANT_TRUE) &
            (m_vSftMaskAmount->Contents->GetValid() == VARIANT_TRUE)) {
    	CDialog::OnOK();
    } else {
        ::MessageBox(NULL, _T("There are validation errors - Please correct the data entered."), _T("Form Errors & Warnings"), MB_OK|MB_TASKMODAL);
    }
}

BOOL CSample4Dlg::OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
    INT_PTR dmResult;
    if (SftDarkMode_HandleDialogMessage(m_hWnd, message, wParam, lParam, &dmResult)) {
        if (pResult) *pResult = dmResult;
        return TRUE;
    }
    return CDialog::OnWndMsg(message, wParam, lParam, pResult);
}
