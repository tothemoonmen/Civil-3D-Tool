// AdvancedSurfaceProperties.cpp : implementation file
//

#include "stdafx.h"
#include "AdvancedSurfaceProperties.h"


// CAdvancedSurfaceProperties dialog

IMPLEMENT_DYNAMIC(CAdvancedSurfaceProperties, CDialog)

CAdvancedSurfaceProperties::CAdvancedSurfaceProperties(CWnd* pParent /*=NULL*/)
	: CDialog(CAdvancedSurfaceProperties::IDD, pParent)
{

}

CAdvancedSurfaceProperties::~CAdvancedSurfaceProperties()
{
}

void CAdvancedSurfaceProperties::DoDataExchange(CDataExchange* pDX)
{
    CDialog::DoDataExchange(pDX);
    DDX_Control(pDX, IDC_MAXTRILEN, m_edtMaxTriLen);
}

BOOL CAdvancedSurfaceProperties::OnInitDialog() 
{
    __super::OnInitDialog();

    m_edtMaxTriLen.SetWindowText( m_strMaxTriLen );
    
    return TRUE;
}

void CAdvancedSurfaceProperties::OnOK()
{
    m_edtMaxTriLen.GetWindowText( m_strMaxTriLen );

    __super::OnOK();
}



BEGIN_MESSAGE_MAP(CAdvancedSurfaceProperties, CDialog)
END_MESSAGE_MAP()


// CAdvancedSurfaceProperties message handlers

