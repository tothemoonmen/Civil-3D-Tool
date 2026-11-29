#pragma once
#include "afxwin.h"
#include "Resource.h"


// CAdvancedAlignmentProperties dialog

class CAdvancedAlignmentProperties : public CDialog
{
	DECLARE_DYNAMIC(CAdvancedAlignmentProperties)

public:
	explicit CAdvancedAlignmentProperties(CWnd* pParent = NULL);   // standard constructor
	virtual ~CAdvancedAlignmentProperties();

// Dialog Data
	enum { IDD = IDD_ADVANCEDALIGNMENTPROPERTIES };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    virtual BOOL OnInitDialog();
    virtual void OnOK();

	DECLARE_MESSAGE_MAP()
public:
    CEdit m_edtStation;
    CString m_strStation;
};
