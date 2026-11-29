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

#include "StdAfx.h"

using namespace System;
using namespace System::Reflection;
using namespace System::Collections;
using namespace System::ComponentModel;
using namespace System::Drawing;
using namespace System::Windows::Forms;
using namespace System::Security::Policy;
using namespace System::Runtime::InteropServices;

ref class Form2 : public Form
{
public:
	Form2(void);
	~Form2(void);
	void InitializeComponent();
	void m_pBtnStatistics_Click(Object^ pSender, System::EventArgs^ pEA);
	void m_pBtnCreate_Click(Object^ pSender, System::EventArgs^ pEA);

private:
	Button^ m_pBtnStatistics;
	Button^ m_pBtnCreate;
	Label^ m_pLabelText;

	System::ComponentModel::Container^ m_pComponents;

	Autodesk::AutoCAD::Interop::AcadApplication^ m_oAcadApp;
	//Autodesk::AutoCAD::Interop::IAcadDocument
	Autodesk::AECC::Interop::UiLand::AeccApplication^ m_oAeccApp;
	Autodesk::AECC::Interop::Land::AeccDatabase^ m_oAeccDb;

	String^ m_sAcadProdID;
	String^ m_sAeccAppProgId;

//protected:
	//virtual void Dispose(bool disposing);
};

