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

// C3DManagedExample.cpp : Initialization functions
#include "StdAfx.h"
#include "resource.h"
#include "C3DManagedExample.h"


//#using <Autodesk.AutoCAD.Interop.dll>
//#using <Autodesk.AutoCAD.Interop.Common.dll>
//#using <Autodesk.AEC.Interop.Base.dll>
//#using <Autodesk.AEC.Interop.UIBase.dll>
//#using <Autodesk.AECC.Interop.Base.dll>
//#using <Autodesk.AECC.Interop.UiBase.dll>

// Define a custom Form class with a button added.
// Notice VC++ 7 can't do this visually yet.
//
Form2::Form2(void)
: m_pBtnStatistics(nullptr),
m_pBtnCreate(nullptr),
m_pLabelText(nullptr),
m_pComponents(nullptr)
{
	m_sAcadProdID = "AutoCAD.Application";
	m_sAeccAppProgId = "AeccXUiLand.AeccApplication.13.9";

	InitializeComponent();
}

Form2::~Form2(void)
{
	//Dispose(true);
	m_oAeccDb = nullptr;
	m_oAeccApp = nullptr;
	m_oAcadApp = nullptr;
//
//	//if (disposing)
//	{
		//if (m_pComponents != nullptr)
		//{
		//	delete m_pComponents;
		//}
//	}
//	Form::Dispose(true);
}

void
Form2::InitializeComponent()
{
	this->StartPosition = FormStartPosition::CenterScreen;
	this->Size = Drawing::Size(250,250);
	this->Name = "Form2";
	this->Text = "Managed C++ Sample";
	//this->FormBorderStyle = FormBorderStyle:: ;

	m_pBtnStatistics = gcnew Button();
	m_pBtnCreate = gcnew Button();
	m_pLabelText = gcnew Label();
	SuspendLayout();
	//
	// m_pBtnStatistics
	//
	m_pBtnStatistics->Location = Point(48, 16);
	m_pBtnStatistics->Name = "Project_Statistics_Btn";
	m_pBtnStatistics->Size = Drawing::Size(208, 32);
	m_pBtnStatistics->TabIndex = 0;
	m_pBtnStatistics->Text = "Project Details";
	m_pBtnStatistics->Click += gcnew EventHandler(this, &Form2::m_pBtnStatistics_Click);
		//->add_Click(gcnew EventHandler(this, &Form2::m_pBtnStatistics_Click));
	//
	// button1
	//
	m_pBtnCreate->Location = Point(48, 64);
	m_pBtnCreate->Name = "Project_Statistics_Btn";
	m_pBtnCreate->Size = Drawing::Size(208, 32);
	m_pBtnCreate->TabIndex = 1;
	m_pBtnCreate->Text = "Create Sample Lines (Automatic)";
	m_pBtnCreate->Click += gcnew EventHandler(this, &Form2::m_pBtnCreate_Click);
	//
	// Label1
	//
	m_pLabelText->Location = Point(48, 112);
	m_pLabelText->Name = "Label1";
	m_pLabelText->Size = Drawing::Size(218, 250);
	m_pLabelText->TabIndex = 2;
	//
	// Form2
	//
	this->AutoScaleBaseSize = Drawing::Size(5, 13);
	this->ClientSize = Drawing::Size(292, 366);
	this->Controls->Add(m_pBtnStatistics);
	this->Controls->Add(m_pBtnCreate);
	this->Controls->Add(m_pLabelText);
	this->ResumeLayout(false);
}

[DllImport("ole32.dll")]
extern "C" int GetActiveObjectExt(Guid % rclsid, IntPtr reserved, [MarshalAs(UnmanagedType::Interface)][Out] Object ^ %ppunk);

void
Form2::m_pBtnStatistics_Click(Object^ pSender, System::EventArgs^ pEA)
{
	Object^ obj;
	Guid guid = Type::GetTypeFromProgID(m_sAcadProdID)->GUID;
	GetActiveObjectExt(guid, IntPtr::Zero, obj);
	m_oAcadApp = static_cast<Autodesk::AutoCAD::Interop::AcadApplication^>(obj);
	m_oAeccApp = static_cast<Autodesk::AECC::Interop::UiLand::AeccApplication^>(m_oAcadApp->GetInterfaceObject(m_sAeccAppProgId));
	//m_oAeccDb = dynamic_cast<Autodesk::AECC::Interop::Land::IAeccDatabase^>(m_oAeccApp->ActiveDocument->Database);
	m_oAeccDb = dynamic_cast<Autodesk::AECC::Interop::Land::AeccDatabase^>(m_oAeccApp->ActiveDocument->Database);
	//m_oAcadApp->ActiveDocument->Database
	String^ sResult;
	long lCount = m_oAeccDb->PointGroups->Count;
	sResult = String::Concat("Number of PointGroups: ", lCount.ToString(), "\n");
	lCount = m_oAeccDb->Surfaces->Count;
	sResult = String::Concat(sResult, "Number of Surfaces: ", lCount.ToString(), "\n");
	lCount = m_oAeccDb->Sites->Count;
	sResult = String::Concat(sResult, "Number of Sites: ", lCount.ToString(), "\n");

	Autodesk::AECC::Interop::Land::AeccSites^ oSites = static_cast<Autodesk::AECC::Interop::Land::AeccSites^>(m_oAeccDb->Sites);
	Autodesk::AECC::Interop::Land::AeccAlignment^ oAlign;
	Autodesk::AECC::Interop::Land::AeccSite^ oSite;
	IEnumerator^ siteEnum = oSites->GetEnumerator();

	while (siteEnum->MoveNext() == true) {
		oSite = static_cast<Autodesk::AECC::Interop::Land::AeccSite^>(siteEnum->Current);
		//oSite = static_cast<Autodesk::AECC::Interop::Land::AeccSite^>(siteEnum->Current);
		Autodesk::AECC::Interop::Land::AeccAlignments^ oAligns = static_cast<Autodesk::AECC::Interop::Land::AeccAlignments^>(oSite->Alignments);
		sResult = String::Concat(sResult, "    Site Name: ", oSite->Name, "\n");
		IEnumerator^ alignEnum = oAligns->GetEnumerator();
		while (alignEnum->MoveNext() == true) {
			oAlign = static_cast<Autodesk::AECC::Interop::Land::AeccAlignment^>(alignEnum->Current);
			sResult = String::Concat(sResult, "        Alignment Name: ", oAlign->Name, "\n");
			lCount = oAlign->SampleLineGroups->Count;
			sResult = String::Concat(sResult, "            Number of Sample Line Groups: ", lCount.ToString());
		}
		lCount = oSite->Parcels->Count;
		sResult = String::Concat(sResult, "    Number of Parcels: ", lCount.ToString());
	}
	m_pLabelText->Text = sResult;
	m_pLabelText->Update();
}

void
Form2::m_pBtnCreate_Click(Object^ pSender, System::EventArgs^ pEA)
{
	Object^ obj;
	Guid guid = Type::GetTypeFromProgID(m_sAcadProdID)->GUID;
	GetActiveObjectExt(guid, IntPtr::Zero, obj);
	m_oAcadApp = static_cast<Autodesk::AutoCAD::Interop::AcadApplication^>(obj);
	m_oAeccApp = static_cast<Autodesk::AECC::Interop::UiLand::AeccApplication^>(m_oAcadApp->GetInterfaceObject(m_sAeccAppProgId));
	m_oAeccDb = dynamic_cast<Autodesk::AECC::Interop::Land::AeccDatabase^>(m_oAeccApp->ActiveDocument->Database);
	//m_oAeccDb = dynamic_cast<Autodesk::AECC::Interop::Land::IAeccDatabase^>(m_oAcadApp->ActiveDocument->Database);
	int m_nSLGIndex = 0;

	Autodesk::AECC::Interop::Land::AeccSites^ oSites = static_cast<Autodesk::AECC::Interop::Land::AeccSites^>(m_oAeccDb->Sites);
	long lCount = m_oAeccDb->Sites->Count;
	if (lCount == 0)
	{
		::MessageBox(nullptr, L"There are no Site objects. Make sure you have at least one Site to start with", L"Error", MB_OK);
		return;
	}
	Autodesk::AECC::Interop::Land::AeccGroupPlotStyles^ oGrpPlotStyles = static_cast<Autodesk::AECC::Interop::Land::AeccGroupPlotStyles^>(m_oAeccDb->GroupPlotStyles);
	IEnumerator^ plotEnum = oGrpPlotStyles->GetEnumerator();
	plotEnum->MoveNext();
	Autodesk::AECC::Interop::Land::AeccGroupPlotStyle^ oGrpPlotStyle = static_cast<Autodesk::AECC::Interop::Land::AeccGroupPlotStyle^>(plotEnum->Current);

	Autodesk::AECC::Interop::Land::AeccSampleLineStyles^ oSampLineStyles = static_cast<Autodesk::AECC::Interop::Land::AeccSampleLineStyles^>(m_oAeccDb->SampleLineStyles);
	IEnumerator^ lineEnum = oSampLineStyles->GetEnumerator();
	lineEnum->MoveNext();
	Autodesk::AECC::Interop::Land::AeccSampleLineStyle^ oSampLineStyle =  static_cast<Autodesk::AECC::Interop::Land::AeccSampleLineStyle^>(lineEnum->Current);

	Autodesk::AECC::Interop::Land::AeccLabelStyles^ oLabelStyles = static_cast<Autodesk::AECC::Interop::Land::AeccLabelStyles^>(m_oAeccDb->SampleLineLabelStyles);
	IEnumerator^ labelEnum = oLabelStyles->GetEnumerator();
	labelEnum->MoveNext();
	Autodesk::AECC::Interop::Land::AeccLabelStyle^ oLabelStyle = static_cast<Autodesk::AECC::Interop::Land::AeccLabelStyle^>(labelEnum->Current);

	Autodesk::AECC::Interop::Land::AeccAlignment^ oAlign;
	Autodesk::AECC::Interop::Land::AeccSite^ oSite;
	IEnumerator^ siteEnum = oSites->GetEnumerator();

	int nIndex = 0;
	while (siteEnum->MoveNext() == true) {
		oSite = static_cast<Autodesk::AECC::Interop::Land::AeccSite^>(siteEnum->Current);
		Autodesk::AECC::Interop::Land::AeccAlignments^ oAligns = static_cast<Autodesk::AECC::Interop::Land::AeccAlignments^>(oSite->Alignments);
		IEnumerator^ alignEnum = oAligns->GetEnumerator();
		while (alignEnum->MoveNext() == true) {
			oAlign = static_cast<Autodesk::AECC::Interop::Land::AeccAlignment^>(alignEnum->Current);
			//double startingStation = oAlign->StartingStation;
			//double endingStation = oAlign->EndingStation;
			String^ sSampLineGrpsName = String::Concat(oAlign->Name, String::Concat("SGL", m_nSLGIndex.ToString()));
			Autodesk::AECC::Interop::Land::AeccAlignmentStations^ oStations = oAlign->GetStations(Autodesk::AECC::Interop::Land::AeccStationType::aeccAll, 100, 50);
			Autodesk::AECC::Interop::Land::AeccSampleLineGroup^ oSampleLineGroup = oAlign->SampleLineGroups->Add(sSampLineGrpsName, "Sample Lines", oGrpPlotStyle, oSampLineStyle, oLabelStyle);
			IEnumerator^ stationEnum = oStations->GetEnumerator();
			while (stationEnum->MoveNext() == true) {
				Autodesk::AECC::Interop::Land::AeccAlignmentStation^ oStation = static_cast<Autodesk::AECC::Interop::Land::AeccAlignmentStation^>(stationEnum->Current);
				double dStation = oStation->Station;
				nIndex++;
				String^ strName = String::Concat("Test", nIndex.ToString());
				try
				{
					Autodesk::AECC::Interop::Land::AeccSampleLine^ oSampleLine = oSampleLineGroup->SampleLines->AddByStation(strName, dStation, 60, 60);
					oSampleLine->Update();
					oSampleLine = nullptr;
				}
				catch (Exception^ ex) {
					String^ sError = String::Concat("Exception caught while adding sample line to Alignment '", oAlign->Name, String::Format(L"' at station {0:F4} : ", dStation), ex->Message, "\n");
					acutPrintf((const wchar_t*)(Marshal::StringToHGlobalUni(sError)).ToPointer());
				}
			}
			m_nSLGIndex++;
			oSampleLineGroup = nullptr;
		}
	}
}

//void
//Form2::Dispose(bool disposing)
//{
//	m_oAeccDb = nullptr;
//	m_oAeccApp = nullptr;
//	m_oAcadApp = nullptr;
//
//	if(disposing )
//	{
//		if(m_pComponents != nullptr)
//		{
//			m_pComponents->Dispose();
//		}
//	}
//	Form::Dispose(disposing);
//}



