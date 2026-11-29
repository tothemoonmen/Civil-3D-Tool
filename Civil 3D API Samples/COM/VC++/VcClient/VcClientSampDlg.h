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
// VcClientSampDlg.h : header file
//

#pragma once

#import "acax26enu.tlb" raw_interfaces_only no_namespace named_guids rename("GetObject", "acaxGetObject")
#import "AecXBase89.tlb"  raw_interfaces_only named_guids no_namespace
#import "AecXUIBase89.tlb"  raw_interfaces_only named_guids no_namespace
#import "AeccXLand.tlb"  raw_interfaces_only named_guids no_namespace exclude("tagDOMNodeType", "IXMLDOMImplementation", "IXMLDOMParseError", "IXMLDOMNode", "IXMLDOMNodeList", "IXMLDOMNamedNodeMap", "IXMLDOMDocumentType", "IXMLDOMDocumentFragment", "IXMLDOMCharacterData", "IXMLDOMText", "IXMLDOMComment", "IXMLDOMCDATASection", "IXMLDOMProcessingInstruction", "IXMLDOMAttribute", "IXMLDOMElement", "IXMLDOMEntityReference", "IXMLDOMDocument")
#import "AeccXUiLand.tlb"  raw_interfaces_only named_guids no_namespace  exclude("UINT_PTR")

// CVcClientSampDlg dialog
class CVcClientSampDlg : public CDialog
{
// Construction
public:
    explicit CVcClientSampDlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	enum { IDD = IDD_VCCLIENTSAMP_DIALOG };

	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support

private:
	//IAcadApplication m_oAcadApp;
	IAcadApplicationPtr m_pAcadApp;
	CComPtr<IAeccApplication> m_pAeccApp;
	CComPtr<IAeccDocument> m_pAeccDoc;
	CComPtr<IAeccDatabase> m_pAeccDb;
// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedStartVine();
};
