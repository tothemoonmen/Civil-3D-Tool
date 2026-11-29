// (C) Copyright 2026 by Autodesk, Inc.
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

//-----------------------------------------------------------------------------
//----- acrxEntryPoint.cpp
//-----------------------------------------------------------------------------
#include "StdAfx.h"
#include "AeccCustomUI.h"
#include "AdvancedSurfaceProperties.h"
#include "AdvancedAlignmentProperties.h"
#include "CustomToolspacePalette.h"

#ifdef _DEBUG

#import "AcAx26enu.tlb" raw_interfaces_only no_namespace named_guids rename("GetObject", "acaxGetObject")
#import "AecXBase89.tlb"  raw_interfaces_only named_guids no_namespace
#import "AeccXLand.tlb"  raw_interfaces_only named_guids no_namespace exclude("tagDOMNodeType", "IXMLDOMImplementation", "IXMLDOMParseError", "IXMLDOMNode", "IXMLDOMNodeList", "IXMLDOMNamedNodeMap", "IXMLDOMDocumentType", "IXMLDOMDocumentFragment", "IXMLDOMCharacterData", "IXMLDOMText", "IXMLDOMComment", "IXMLDOMCDATASection", "IXMLDOMProcessingInstruction", "IXMLDOMAttribute", "IXMLDOMElement", "IXMLDOMEntityReference", "IXMLDOMDocument")

#else

#import "AcAx26enu.tlb" raw_interfaces_only no_namespace named_guids rename("GetObject", "acaxGetObject")
#import "AecXBase89.tlb"  raw_interfaces_only named_guids no_namespace
#import "AeccXLand.tlb"  raw_interfaces_only named_guids no_namespace exclude("tagDOMNodeType", "IXMLDOMImplementation", "IXMLDOMParseError", "IXMLDOMNode", "IXMLDOMNodeList", "IXMLDOMNamedNodeMap", "IXMLDOMDocumentType", "IXMLDOMDocumentFragment", "IXMLDOMCharacterData", "IXMLDOMText", "IXMLDOMComment", "IXMLDOMCDATASection", "IXMLDOMProcessingInstruction", "IXMLDOMAttribute", "IXMLDOMElement", "IXMLDOMEntityReference", "IXMLDOMDocument")

#endif // _DEBUG


AC_IMPLEMENT_EXTENSION_MODULE(C3DCustomUIApp);



// ******************************************
// Civil 3D Custom UI server name
// ******************************************
#define CustomUIServerApp _T("AeccCustomUI130")


// ******************************************
// Civil 3D Custom UI callbacks and helpers
// ******************************************
static AeccCustomUI g_CustomUI (_T("C3DCustomUIApp")); // "C3DCustomUIApp" is a unique name for your application


//---------------------------------------------------------------------
static
bool
testSurfaceUI( const AcDbObjectId &objectID )
{
    CAcModuleResourceOverride myResources;

    bool bSts = false;

    IAcadApplicationPtr pAcadApp;

    HRESULT hr = pAcadApp.GetActiveObject( L"AutoCAD.Application" );
    if ( FAILED(hr) ) {
        hr = pAcadApp.CreateInstance( L"AutoCAD.Application" );
    }

    if ( SUCCEEDED(hr) ) {
        if ( pAcadApp.GetInterfacePtr() ) {

            CComPtr<IAcadDocument> pDocument;
            hr = pAcadApp->get_ActiveDocument( &pDocument );
            if ( SUCCEEDED(hr) ) {

                CComPtr<IAeccTinSurface> pSurfaceTin;
                hr = pDocument->ObjectIdToObject( objectID.asOldId(), reinterpret_cast<IDispatch **>(&pSurfaceTin) );
                if ( SUCCEEDED(hr) ) {
                    if ( pSurfaceTin ) {

                        CComPtr<IAeccTinSurfaceDefinitionProperties> pSurfaceTinDefProps;
                        hr = pSurfaceTin->get_DefinitionProperties( &pSurfaceTinDefProps );
                        if ( SUCCEEDED(hr) ) {

                            double dblMaxTriangleLength = 0.0;
                            hr = pSurfaceTinDefProps->get_MaximumTriangleLength( &dblMaxTriangleLength );
                            if ( SUCCEEDED(hr) ) {

                                TCHAR szBuffer[1024];
                                _stprintf_s( szBuffer, L"%.4lf", dblMaxTriangleLength );

                                CAdvancedSurfaceProperties dlg;
                                dlg.m_strMaxTriLen = szBuffer;

                                if ( dlg.DoModal() == IDOK ) {

                                    dblMaxTriangleLength = _tstof( dlg.m_strMaxTriLen );

                                    hr = pSurfaceTinDefProps->put_MaximumTriangleLength( dblMaxTriangleLength );
                                    if ( SUCCEEDED(hr) ) {
                                        bSts = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    return bSts;
}


//---------------------------------------------------------------------
static
bool
testAlignmentUI( const AcDbObjectId &objectID )
{
    CAcModuleResourceOverride myResources;

    bool bSts = false;

    //HRESULT hr = S_OK;

    IAcadApplicationPtr pAcadApp;

    HRESULT hr = pAcadApp.GetActiveObject( L"AutoCAD.Application" );
    if ( FAILED(hr) ) {
        hr = pAcadApp.CreateInstance( L"AutoCAD.Application" );
    }

    if ( SUCCEEDED(hr) ) {
        if ( pAcadApp.GetInterfacePtr() ) {

            CComPtr<IAcadDocument> pDocument;
            hr = pAcadApp->get_ActiveDocument( &pDocument );
            if ( SUCCEEDED(hr) ) {

                CComPtr<IAeccAlignment> pAlignment;
                hr = pDocument->ObjectIdToObject( objectID.asOldId(), reinterpret_cast<IDispatch **>(&pAlignment) );
                if ( SUCCEEDED(hr) ) {
                    if ( pAlignment ) {

                        double dblStation = 0.0;
                        hr = pAlignment->get_ReferencePointStation( &dblStation );
                        if ( SUCCEEDED(hr) ) {

                            TCHAR szBuffer[1024];
                            _stprintf_s( szBuffer, L"%.4lf", dblStation );

                            CAdvancedAlignmentProperties dlg;
                            dlg.m_strStation = szBuffer;

                            if ( dlg.DoModal() == IDOK ) {

                                dblStation = _tstof( dlg.m_strStation );

                                hr = pAlignment->put_ReferencePointStation( dblStation );
                                if ( SUCCEEDED(hr) ) {
                                    bSts = true;
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    return bSts;
}



//---------------------------------------------------------------------
static
void
setUICallbacks( AeccCustomUI &customUI )
{
    customUI.setPropertySheetUI( AeccCustomUI::kPropertySheetID_Surface, testSurfaceUI, _T("Advanced") );
    customUI.setPropertySheetUI( AeccCustomUI::kPropertySheetID_Alignment, testAlignmentUI, _T("Advanced") );
}

//---------------------------------------------------------------------
static
void
clearUICallbacks( AeccCustomUI &customUI )
{
	customUI.clearAll();
}


extern "C" int APIENTRY
DllMain(HINSTANCE hInstance, DWORD dwReason, LPVOID lpReserved)
{
    // Remove this if you use lpReserved
    UNREFERENCED_PARAMETER(lpReserved);

    if (dwReason == DLL_PROCESS_ATTACH)
        C3DCustomUIApp.AttachInstance(hInstance);
    else if (dwReason == DLL_PROCESS_DETACH)
        C3DCustomUIApp.DetachInstance();  

    return 1;   // ok
}


// **************************
//----- ObjectARX EntryPoint
// **************************
extern "C" AcRx::AppRetCode acrxEntryPoint( AcRx::AppMsgCode msg, void* appId)
{
    switch( msg ) 
    {
    case AcRx::kInitAppMsg: 
        acrxDynamicLinker->unlockApplication(appId);
        acrxDynamicLinker->registerAppMDIAware(appId);

        // make sure Custom UI app module is loaded
        if (!acrxLoadApp(CustomUIServerApp))
            return AcRx::kRetError;

        // set the UI callbacks
        setUICallbacks( g_CustomUI );
        
        // register custom Toolspace palette commands
        acedRegCmds->addCommand(_DNT("C3DCustomUI"), _DNT("ShowCustomToolspacePalette"),  _T("SCTP"),  ACRX_CMD_TRANSPARENT, cmdShowCustomToolspacePalette );
        acedRegCmds->addCommand(_DNT("C3DCustomUI"), _DNT("HideCustomToolspacePalette"),  _T("HCTP"),  ACRX_CMD_TRANSPARENT, cmdHideCustomToolspacePalette );
        acutPrintf( _T("\r\nC3DCustomUI commands are:\r\n    ShowCustomToolspacePalette (SCTP)\r\n    HideCustomToolspacePalette (HCTP)\r\n"));
        
        break;

    case AcRx::kUnloadAppMsg: 
        // de-register custom Toolspace palette commands
        acedRegCmds->removeGroup(_DNT("C3DCustomUI"));
    
        // clear the UI call backs
        clearUICallbacks( g_CustomUI );

        // unload Custom UI app module
        acrxUnloadApp(CustomUIServerApp);
        break;
    default:
        break;
    }
    return AcRx::kRetOK;
}

