//
// (C) Copyright 2008 by Autodesk, Inc.
//
// Permission to use, copy, modify, and distribute this software in
// object code form for any purpose and without fee is hereby granted,
// provided that the above copyright notice appears in all copies and
// that both that copyright notice and the limited warranty and
// restricted rights notice below appear in all supporting
// documentation.
//
// AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
// AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
// MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
// DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
// UNINTERRUPTED OR ERROR FREE.
//
// Use, duplication, or disclosure by the U.S. Government is subject to
// restrictions set forth in FAR 52.227-19 (Commercial Computer
// Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
// (Rights in Technical Data and Computer Software), as applicable.
//
///////////////////////////////////////////////////////////////////////////////
// VcClientSampDlg.cpp : implementation file
//
//
#include "stdafx.h"
#include "VcClientSamp.h"
#include "VcClientSampDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CVcClientSampDlg dialog



CVcClientSampDlg::CVcClientSampDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CVcClientSampDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CVcClientSampDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
}

BEGIN_MESSAGE_MAP(CVcClientSampDlg, CDialog)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	//}}AFX_MSG_MAP
	ON_BN_CLICKED(ID_START_VINE, OnBnClickedStartVine)
END_MESSAGE_MAP()


// CVcClientSampDlg message handlers

BOOL CVcClientSampDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon

	// TODO: Add extra initialization here

	return TRUE;  // return TRUE  unless you set the focus to a control
}

// If you add a minimize button to your dialog, you will need the code below
//  to draw the icon.  For MFC applications using the document/view model,
//  this is automatically done for you by the framework.

void CVcClientSampDlg::OnPaint()
{
	if (IsIconic())
	{
		CPaintDC dc(this); // device context for painting

		SendMessage(WM_ICONERASEBKGND, reinterpret_cast<WPARAM>(dc.GetSafeHdc()), 0);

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

// The system calls this function to obtain the cursor to display while the user drags
//  the minimized window.
HCURSOR CVcClientSampDlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}


void CVcClientSampDlg::OnBnClickedStartVine()
{
	BeginWaitCursor();

	if(FAILED(m_pAcadApp.GetActiveObject(L"AutoCAD.Application")))
	{
		if(FAILED(m_pAcadApp.CreateInstance(L"AutoCAD.Application")))
		{
			AfxMessageBox(_T("Failed to get or start Acad."), MB_ICONEXCLAMATION);
			return;
		}
	}
	if(m_pAcadApp.GetInterfacePtr() == NULL)
		return;

	m_pAcadApp->put_Visible(VARIANT_TRUE);
	m_pAcadApp->AddRef();
	CComPtr<IDispatch> pDisp;
	if(FAILED(m_pAcadApp->GetInterfaceObject(_bstr_t("AeccXUiLand.AeccApplication.13.9"), &pDisp)))
	{
		AfxMessageBox(_T("Failed to get AeccXUiLand.AeccApplication."), MB_ICONEXCLAMATION);
		return;
	}
	VERIFY(SUCCEEDED(pDisp->QueryInterface(__uuidof(IAeccApplication), (void**)&m_pAeccApp)));
	CComPtr<IAcadDocument> pDoc;
	m_pAeccApp->get_ActiveDocument(&pDoc);
	VERIFY(SUCCEEDED(pDoc->QueryInterface(__uuidof(IAeccDocument), (void**)&m_pAeccDoc)));
	CComPtr<IAcadDatabase> pDb;
	VERIFY(SUCCEEDED(pDoc->get_Database(&pDb)));
	VERIFY(SUCCEEDED(pDb->QueryInterface(__uuidof(IAeccDatabase), (void**)&m_pAeccDb)));

	// for demonstration purposes only
	CComPtr<IAeccSurfaceStyles> pSurfStyles;
	VERIFY(SUCCEEDED(m_pAeccDoc->get_SurfaceStyles(&pSurfStyles)));
	CComPtr<IAeccSurfaceStyle> pSurfStyle;
	VERIFY(SUCCEEDED(pSurfStyles->Add(_bstr_t("My Surface Style"), &pSurfStyle)));
	long n = 0;
	pSurfStyles->get_Count(&n); // Just to check
	VERIFY(SUCCEEDED(pSurfStyles->get_Item(_variant_t(0), &pSurfStyle)));

	// for demonstration purposes only
	//CComPtr<IAeccSurfaces> pSurfs;
	//CComPtr<IAeccSurface> pSurf;
	//VERIFY(SUCCEEDED(m_pAeccDoc->get_Surfaces(&pSurfs)));
	//long x = 0;
	//pSurfs->get_Count(&x);
	//VERIFY(SUCCEEDED(pSurfs->get_Item(_variant_t(0), &pSurf)));
	//VERIFY(SUCCEEDED(m_pAeccApp->Update()));
}
