#pragma once
#include "afxwin.h"
#include "Resource.h"


// CAdvancedSurfaceProperties dialog

class CAdvancedSurfaceProperties : public CDialog
{
	DECLARE_DYNAMIC(CAdvancedSurfaceProperties)

public:
	explicit CAdvancedSurfaceProperties(CWnd* pParent = NULL);   // standard constructor
	virtual ~CAdvancedSurfaceProperties();

// Dialog Data
	enum { IDD = IDD_ADVANCEDSURFACEPROPERTIES };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    virtual BOOL OnInitDialog();
    virtual void OnOK();

	DECLARE_MESSAGE_MAP()
public:
    CEdit m_edtMaxTriLen;
    CString m_strMaxTriLen;
};
