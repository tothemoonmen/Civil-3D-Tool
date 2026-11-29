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

// Include files.
#include "stdafx.h"
#include "ProjectStatsDlg.h"

// ProjectStatsDlg.cpp : implementation file
//
IMPLEMENT_DYNAMIC(CProjectStatsDlg, CAcUiDialog)
CProjectStatsDlg::CProjectStatsDlg(CWnd* pParent /*=NULL*/)
: CAcUiDialog(CProjectStatsDlg::IDD, pParent)
{
}

CProjectStatsDlg::~CProjectStatsDlg()
{
}

void CProjectStatsDlg::DoDataExchange(CDataExchange* pDX)
{
	CAcUiDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_EDIT_STATS, m_ctrlStatsEdit);
}


BEGIN_MESSAGE_MAP(CProjectStatsDlg, CAcUiDialog)
	ON_BN_CLICKED(IDOK, OnBnClickedOk)	
	ON_BN_CLICKED(IDSTATS, OnBnClickedStats)
END_MESSAGE_MAP()

BOOL CProjectStatsDlg::OnInitDialog()
{
	// Do initialization here
	CAcUiDialog::OnInitDialog();

	//place the dialog centered
	CenterWindow();
	if(FAILED(m_pAcadApp.GetActiveObject(L"AutoCAD.Application")))
	{
		if(FAILED(m_pAcadApp.CreateInstance(L"AutoCAD.Application")))
		{
			AfxMessageBox(_T("Failed to get or start Acad."), MB_ICONEXCLAMATION);
			return FALSE;
		}
	}
	if(m_pAcadApp.GetInterfacePtr() == NULL)
		return FALSE;

	m_pAcadApp->put_Visible(VARIANT_TRUE);
	m_pAcadApp->AddRef();
	CComPtr<IDispatch> pDisp;
	if(FAILED(m_pAcadApp->GetInterfaceObject(_bstr_t("AeccXUiLand.AeccApplication.13.9"), &pDisp)))
	{
		AfxMessageBox(_T("Failed to get AeccXUiLand.AeccApplication."), MB_ICONEXCLAMATION);
		return FALSE;
	}
	VERIFY(SUCCEEDED(pDisp->QueryInterface(__uuidof(IAeccApplication), (void**)&m_pAeccApp)));
	CComPtr<IAcadDocument> pDoc;
	m_pAeccApp->get_ActiveDocument(&pDoc);
	VERIFY(SUCCEEDED(pDoc->QueryInterface(__uuidof(IAeccDocument), (void**)&m_pAeccDoc)));
	CComPtr<IAcadDatabase> pDb;
	VERIFY(SUCCEEDED(pDoc->get_Database(&pDb)));
	VERIFY(SUCCEEDED(pDb->QueryInterface(__uuidof(IAeccDatabase), (void**)&m_pAeccDb)));

	UpdateData(TRUE);
	return TRUE;
}

void CProjectStatsDlg::OnBnClickedOk()
{
	CComPtr<IAeccSites> pSites;
	m_pAeccDb->get_Sites(&pSites);
	long lCount;
	pSites->get_Count(&lCount);
	if (lCount == 0) {
		AfxMessageBox(_T("There are no Site objects. Make sure you have at least one Site to start with"));
		return;
	}
	CComPtr<IAeccGroupPlotStyles> pGrpPlotStyles;
	m_pAeccDb->get_GroupPlotStyles(&pGrpPlotStyles); 
	CComPtr<IAeccGroupPlotStyle> pGrpPlotStyle;
	pGrpPlotStyles->get_Item(_variant_t(0),&pGrpPlotStyle);

	CComPtr<IAeccSampleLineStyles> pSampLineStyles;
	m_pAeccDb->get_SampleLineStyles(&pSampLineStyles);
	CComPtr<IAeccSampleLineStyle> pSampLineStyle;
	pSampLineStyles->get_Item(_variant_t(0), &pSampLineStyle);

	CComPtr<IAeccLabelStyles> pLabelStyles;
	m_pAeccDb->get_SampleLineLabelStyles(&pLabelStyles);
	CComPtr<IAeccLabelStyle> pLabelStyle;
	pLabelStyles->get_Item(_variant_t(0), &pLabelStyle);

	long lSiteCount;
	pSites->get_Count(&lSiteCount);
	for (int i = 0; i < lSiteCount; i++) {
	    CComPtr<IAeccSite> pSite;
		pSites->Item(_variant_t(i), &pSite);

		CComPtr<IAeccAlignments> pAligns;
		pSite->get_Alignments(&pAligns);
		long lAlignCount;
		pAligns->get_Count(&lAlignCount);

		for (int j = 0; j < lAlignCount; j++) {
            CComPtr<IAeccAlignment> pAlign;
			pAligns->Item(_variant_t(j), &pAlign);

			double startingStation;
			pAlign->get_StartingStation(&startingStation);

			double endingStation;
			pAlign->get_EndingStation(&endingStation);

			CComBSTR sSampLineGrpsName;
			pAlign->get_Name(&sSampLineGrpsName);
			CComBSTR sIndexA;
			char bufferA[20];
			_itoa(j, bufferA, 10);
			sIndexA = bufferA;
			sSampLineGrpsName += "SGL";
			sSampLineGrpsName += sIndexA;

			CComPtr<IAeccAlignmentStations> pAlignStations;
			pAlign->GetStations(aeccAll, 100, 50, &pAlignStations);
			CComPtr<IAeccSampleLineGroups> pSampleLineGroups;
			pAlign->get_SampleLineGroups(&pSampleLineGroups);
			CComPtr<IAeccSampleLineGroup> pSampleLineGroup;

			pSampleLineGroups->Add(sSampLineGrpsName, _bstr_t("SampleLines"), pGrpPlotStyle, pSampLineStyle, pLabelStyle, &pSampleLineGroup);

			long lStationCount;
			pAlignStations->get_Count(&lStationCount);
			CComBSTR sIndex = "";
			for (int k = 0; k < lStationCount; k++) {
                CComPtr<IAeccAlignmentStation> pStation;
				pAlignStations->Item(_variant_t(k), &pStation);

				double dStation;
				pStation->get_Station(&dStation);

				char buffer[20];
				_itoa(k, buffer, 10);
				sIndex = buffer;

				CComPtr<IAeccSampleLines> pSampleLines;
				CComPtr<IAeccSampleLine> pSampleLine;
				pSampleLineGroup->get_SampleLines(&pSampleLines);
				CComBSTR key = "Test";
				key += sIndex;
				pSampleLines->AddByStation(key, dStation, 60, 60, &pSampleLine);
			}
		}
	}
	OnOK();
}

void CProjectStatsDlg::OnBnClickedStats()
{
	CComPtr<IAeccPointGroups> pPointGroups;
	VERIFY(SUCCEEDED(m_pAeccDoc->get_PointGroups(&pPointGroups)));
	long lCount = 0;
	pPointGroups->get_Count(&lCount);
	CString strCount;
	strCount.Format(_T("%i"), (int)lCount);
	m_strStats += _T("Number of Point Groups: ");
	m_strStats += strCount;
	m_strStats += _T("\r\n");

	// format and display lCount;
	//
	CComPtr<IAeccSurfaces> pSurfaces;
	VERIFY(SUCCEEDED(m_pAeccDoc->get_Surfaces(&pSurfaces)));
	pSurfaces->get_Count(&lCount);
	strCount.Format(_T("%i"), (int)lCount);
	m_strStats += _T("Number of Surfaces: ");
	m_strStats += strCount;
	m_strStats += _T("\r\n");

	CComPtr<IAeccSites> pSites;
	VERIFY(SUCCEEDED(m_pAeccDoc->get_Sites(&pSites)));
	long lSiteCount = 0;
	pSites->get_Count(&lSiteCount);
	strCount.Format(_T("%i"), (int)lSiteCount);
	m_strStats += _T("Number of Sites: ");
	m_strStats += strCount;
	m_strStats += _T("\r\n");

	for (int i = 0; i < lSiteCount; i++) {
		CComPtr<IAeccSite> pSite;
		pSites->Item(_variant_t(i), &pSite);
		CComBSTR sName;
		pSite->get_Name(&sName);
	}
	m_ctrlStatsEdit.SetWindowText (m_strStats);
}
