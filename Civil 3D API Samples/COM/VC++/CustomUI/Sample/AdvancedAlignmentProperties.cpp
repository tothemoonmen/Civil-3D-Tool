// AdvancedAlignmentProperties.cpp : implementation file
//

#include "stdafx.h"
#include "AdvancedAlignmentProperties.h"


// CAdvancedAlignmentProperties dialog

IMPLEMENT_DYNAMIC(CAdvancedAlignmentProperties, CDialog)

CAdvancedAlignmentProperties::CAdvancedAlignmentProperties(CWnd* pParent /*=NULL*/)
	: CDialog(CAdvancedAlignmentProperties::IDD, pParent)
{

}

CAdvancedAlignmentProperties::~CAdvancedAlignmentProperties()
{
}

void CAdvancedAlignmentProperties::DoDataExchange(CDataExchange* pDX)
{
    CDialog::DoDataExchange(pDX);
    DDX_Control(pDX, IDC_STATION, m_edtStation);
}

BOOL CAdvancedAlignmentProperties::OnInitDialog() 
{
    __super::OnInitDialog();

    m_edtStation.SetWindowText( m_strStation );
    
    return TRUE;
}

void CAdvancedAlignmentProperties::OnOK()
{
    m_edtStation.GetWindowText( m_strStation );

    __super::OnOK();
}



BEGIN_MESSAGE_MAP(CAdvancedAlignmentProperties, CDialog)
END_MESSAGE_MAP()


// CAdvancedAlignmentProperties message handlers

