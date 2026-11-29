//
// $Id$
//
//(C) Copyright 2008 by Autodesk, Inc.
//
//
//By using this code, you are agreeing to the terms
//and conditions of the License Agreement that appeared
//and was accepted upon download or installation
//(or in connection with the download or installation)
//of the Autodesk software in which this code is included.
//All permissions on use of this code are as set forth
//in such License Agreement provided that the above copyright
//notice appears in all authorized copies and that both that
//copyright notice and the limited warranty and
//restricted rights notice below appear in all supporting 
//documentation.
//
//AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
//AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
//MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
//DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
//UNINTERRUPTED OR ERROR FREE.
//
//Use, duplication, or disclosure by the U.S. Government is subject to 
//restrictions set forth in FAR 52.227-19 (Commercial Computer
//Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
//(Rights in Technical Data and Computer Software), as applicable.
//
// DESCRIPTION:  This is the class decleration for the CProjectStatsDlg
//				
// 

#pragma once

// Include files
#include "resource.h"
#include "afxwin.h"

#import "acax26enu.tlb" raw_interfaces_only no_namespace named_guids rename("GetObject", "acaxGetObject")
#import "AecXBase89.tlb"  raw_interfaces_only named_guids no_namespace
#import "AecXUIBase89.tlb"  raw_interfaces_only named_guids no_namespace
#import "AeccXLand.tlb"  raw_interfaces_only named_guids no_namespace exclude("tagDOMNodeType", "IXMLDOMImplementation", "IXMLDOMParseError", "IXMLDOMNode", "IXMLDOMNodeList", "IXMLDOMNamedNodeMap", "IXMLDOMDocumentType", "IXMLDOMDocumentFragment", "IXMLDOMCharacterData", "IXMLDOMText", "IXMLDOMComment", "IXMLDOMCDATASection", "IXMLDOMProcessingInstruction", "IXMLDOMAttribute", "IXMLDOMElement", "IXMLDOMEntityReference", "IXMLDOMDocument")
#import "AeccXUiLand.tlb"  raw_interfaces_only named_guids no_namespace exclude("UINT_PTR")

// Forward class declarations.

// Enums

//-----------------------------------------------------------------------------
//----- ProjectStatsDlg.h : header file
//-----------------------------------------------------------------------------
// CProjectStatsDlg dialog

class CProjectStatsDlg : public CAcUiDialog
{
	DECLARE_DYNAMIC(CProjectStatsDlg)

public:
	explicit CProjectStatsDlg(CWnd* pParent = NULL);   // standard constructor
	virtual ~CProjectStatsDlg();
	afx_msg BOOL OnInitDialog();

private: 

	// Dialog Data
	//{{AFX_DATA(AsdkAcUiDialogSample)
	enum { IDD = IDD_DIALOG1 };
	CAcUiStringEdit m_ctrlStatsEdit;
	//}}AFX_DATA

protected:
	//{{AFX_VIRTUAL(AsdkAcUiDialogSample)
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedOk();
	afx_msg void OnBnClickedStats();

	CString m_strStats;

private:
	IAcadApplicationPtr m_pAcadApp;
	CComPtr<IAeccApplication> m_pAeccApp;
	CComPtr<IAeccDocument> m_pAeccDoc;
	CComPtr<IAeccDatabase> m_pAeccDb;


};
