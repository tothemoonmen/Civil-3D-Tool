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

//-----------------------------------------------------------------------------
//----- acrxEntryPoint.cpp
//-----------------------------------------------------------------------------
#include "StdAfx.h"
#include "axpnt3d.h"
#include "AeccCustomDraw.h"

//-----------------------------------------------------------------------------
#define szRDS _RXST("")

//-----------------------------------------------------------------------------

// ******************************************
// Civil 3D Custom Draw callbacks and helpers
// ******************************************

static AeccCustomDraw g_CustomDraw (_T("C3DCustomDrawApp")); // "C3DCustomDrawApp" is a unique name for your application

bool
testAlignmentDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccAlignment *pAlignment,             //  => alignment to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testProfileDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccProfile *pProfile,                 //  => profile to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testProfileViewDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccProfileView *pProfileView,         //  => profile view to draw
 const VARIANT &varOrigin,               //  => profile view's origin
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testProfileViewBandDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccProfileView *pProfileView,         //  => profile view containing band
 const VARIANT &varOrigin,               //  => profile view band's origin
 const int nBandIndex,                   //  => profile view band's index
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testSectionDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccSection *pSection,                 //  => section to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testSectionViewDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccSectionView *pSectionView,         //  => section view to draw
 const VARIANT &varOrigin,               //  => section view's origin
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testSectionViewBandDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccSectionView *pSectionView,         //  => section view containing band
 const VARIANT &varOrigin,               //  => section view band's origin
 const int nBandIndex,                   //  => profile view band's index
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}
bool
testSampleLineDraw (
                    const AeccDisplayOrientation &viewMode, //  => view orientation
                    IAeccSampleLine *pSampleLine,           //  => sample line to draw
                    IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
                    )
{
    return true;
}
// draw some custom surface components
bool
testSurfaceDraw ( const AeccDisplayOrientation &viewMode, IAeccSurface* surface, IAcadBlock* anonymousBlock )
{
    HRESULT hr = S_OK;

    CComQIPtr<IAeccTinSurface> pSurfaceTin( static_cast<IAeccSurface *>(surface) );
    if ( pSurfaceTin ) {

        CComVariant varTriangles;
        hr = pSurfaceTin->get_OutputTriangles( &varTriangles );
        if ( SUCCEEDED(hr) ) {
            AcAxPoint3dArray pPointArray;
            pPointArray.append(varTriangles);

            // text width
            const double dblWidthAndHeight = 10.0;
            int j = 1;
            for (int i = 0; i < pPointArray.length(); i += 3) {
                AcAxPoint3d axCenterPoint;
                // compute the center point
                axCenterPoint.x = (pPointArray[i].x + pPointArray[i+1].x + pPointArray[i+2].x) / 3;
                axCenterPoint.y = (pPointArray[i].y + pPointArray[i+1].y + pPointArray[i+2].y) / 3;
                axCenterPoint.z = (pPointArray[i].z + pPointArray[i+1].z + pPointArray[i+2].z) / 3;
                CComVariant pVarCenterPoint;
                pVarCenterPoint.Attach(axCenterPoint.asVariantPtr());
                // convert the triangle index into a piece of text
                CString strText;
                strText.Format( _T("%d"), j );
                CComBSTR bstrText( strText );
                // and stick it in the anonymous block
                IAcadMText *pIAcadMText = 0;
                hr = anonymousBlock->AddMText( pVarCenterPoint, dblWidthAndHeight, bstrText, &pIAcadMText );
                if ( SUCCEEDED(hr) ) {
                    pIAcadMText->put_Height( dblWidthAndHeight );
                    pIAcadMText->put_AttachmentPoint( acAttachmentPointMiddleCenter );
                }
                j +=1; // increment the triangle number counter
            }
        }
    }
    return true;
}


bool
testPointGroupDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccPoints *pPoints,                   //  => points collection
 IAeccPointGroup *pPointGroup,           //  => point group to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
)
{
    return true;
}

bool
testParcelSegementDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccParcelSegment *pParcelSegment,     //  => parcel segment to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testParcelDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccParcel *pParcel,                   //  => parcel to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}


bool
testParcelSegmentDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccParcelSegment *pParcelSegment,     //  => parcel segment to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testSubassemblyDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccSubassembly *pSubassembly,         //  => subassembly to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testAssemblyDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccAssembly *pAssembly,               //  => assembly to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

bool
testCorridorDraw
(
 const AeccDisplayOrientation &viewMode, //  => view orientation
 IAeccCorridor *pCorridor,               //  => corridor to draw
 IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
 )
{
    return true;
}

void
setDrawCallbacks( AeccCustomDraw &customDraw )
{
    //customDraw.setAlignmentDraw( testAlignmentDraw );
    //customDraw.setProfileDraw( testProfileDraw );
    //customDraw.setProfileViewDraw( testProfileViewDraw );
    //customDraw.setProfileViewBandDraw( testProfileViewBandDraw );
    //customDraw.setSectionDraw( testSectionDraw );
    //customDraw.setSectionViewDraw( testSectionViewDraw );
    //customDraw.setSectionViewBandDraw( testSectionViewBandDraw );
    //customDraw.setSampleLineDraw( testSampleLineDraw );
    customDraw.setSurfaceDraw( testSurfaceDraw );
    //customDraw.setPointGroupDraw( testPointGroupDraw );
    //customDraw.setParcelSegmentDraw ( testParcelSegmentDraw );
    //customDraw.setSubassemblyDraw( testSubassemblyDraw );
    //customDraw.setAssemblyDraw( testAssemblyDraw );
    //customDraw.setCorridorDraw( testCorridorDraw );
}

//---------------------------------------------------------------------
void
clearDrawCallbacks( AeccCustomDraw &customDraw )
{
    customDraw.clearAll();
}



// **************************
//----- ObjectARX EntryPoint
// **************************
class CC3DCustomDrawApp : public AcRxArxApp {

public:
    CC3DCustomDrawApp () : AcRxArxApp () {}

    virtual AcRx::AppRetCode On_kInitAppMsg (void *pkt) {
        AcRx::AppRetCode retCode =AcRxArxApp::On_kInitAppMsg (pkt) ;

        // make sure Custom Draw app module is loaded
        if (!acrxLoadApp(_T("AeccCustomDraw130")))
            return AcRx::kRetError;
        // set the draw callbacks
        setDrawCallbacks( g_CustomDraw );

        return (retCode) ;
    }

    virtual AcRx::AppRetCode On_kUnloadAppMsg (void *pkt) {
        AcRx::AppRetCode retCode =AcRxArxApp::On_kUnloadAppMsg (pkt) ;

        // unload Custom Draw app module
        acrxUnloadApp(_T("AeccCustomDraw130"));
        // clear the draw call backs
        clearDrawCallbacks( g_CustomDraw );

        return (retCode) ;
    }

    virtual void RegisterServerComponents () {
    }

    // ********************
    // COMMANDS
    // ********************

    // ----- C3DCustomDraw._TestCommand command (do not rename)
    static void C3DCustomDrawTestCommand(void)
    {
        // AutoCAD App
        CComQIPtr <IAcadApplication> pAcad (acedGetAcadWinApp()->GetIDispatch (TRUE));

        // Vine App
        CComQIPtr <IAeccApplication> pVine;
        pAcad->GetInterfaceObject(_bstr_t("AeccXUiLand.AeccApplication.13.9"), (IDispatch**)&pVine);

        // Vine Doc
        CComQIPtr<IAeccDocument> pC3DDoc;
        pVine->get_ActiveDocument((IAcadDocument**)&pC3DDoc);

        // Point adding test
        //==================

        // Points Collection
        CComPtr<IAeccPoints> pPoints;
        pC3DDoc->get_Points(&pPoints);

        // 1a) Add Point (if in ARX so have access to AcAx classes)
        AcAxPoint3d p1(100, 200, 300);
        VARIANT *vLoc1 = p1.asVariantPtr();
        CComPtr<IAeccPoint> pPt1;
        pPoints->Add(*vLoc1, &pPt1);
        VariantClear(vLoc1);
        delete vLoc1;

        // 1b) Add Point (as in 1a, but use CComVariant)
        AcAxPoint3d p2(150, 250, 350);
        CComVariant pVar2;
        pVar2.Attach(p2.asVariantPtr());
        CComPtr<IAeccPoint> pPt2;
        pPoints->Add(pVar2, &pPt2);
        // no need for any Clear or Delete

        // 2) Add Point (if not in ARX, so best use CComSafeArray and CComVariant)
        CComSafeArray<double> sa((ULONG)3);
        sa.SetAt(0, 200);
        sa.SetAt(1, 300);
        sa.SetAt(2, 400);
        CComVariant pVar3(*(sa.GetSafeArrayPtr()));
        CComPtr<IAeccPoint> pPt3;
        pPoints->Add(pVar3, &pPt3);
        // no need for any Clear or Delete

        // Test a Vine specific-collection, e.g Surface Styles
        // ===================================================

        CComPtr<IAeccSurfaceStyles> pcSurfStyles;
        pC3DDoc->get_SurfaceStyles(&pcSurfStyles);

        long iNumSurf;
        pcSurfStyles->get_Count(&iNumSurf);

        acutPrintf(_T("\nNumber of Surface Styles = %d:"), iNumSurf);

        CComPtr<IAeccSurfaceStyle> pStyle;
        CComBSTR styleName;

        // loop all styles and output name
        for(int i=0; i<iNumSurf; ++i) {

            pcSurfStyles->get_Item(CComVariant(i), &pStyle);
            styleName.Empty();
            pStyle->get_Name(&styleName);
            acutPrintf(_T("\n  %s"), CString(styleName));

        }

        acutPrintf(_T("\n"));

        // ObjectID to COM object
        // ======================

        // Could use ActiveX Utility.GetEntity to get COM object directly, but here we simulate the case
        // when you already have ID stored somewhere else. Could also be Handle - then use HandleToObject
        ads_name name;
        ads_point pt;
        if (RTNORM != acedEntSel(_T("\nSelect an entity"), name, pt))
            return;

        AcDbObjectId id;
        if(Acad::eOk != acdbGetObjectId(id, name))
            return;

        acutPrintf(_T("\nSelected Id = %d"), id.asOldId());

        // We don't know what has been picked, so must use IAcadObject and test further.
        // If we were sure about the Id type, we could use <IKnownType>...
        CComQIPtr<IAcadObject> pObj;
        pC3DDoc->ObjectIdToObject(id.asOldId(), (IDispatch**)&pObj);

        CComBSTR comObjName;
        pObj->get_ObjectName(&comObjName);
        CString sName(comObjName);
        acutPrintf(_T("\nCOM Object type = %s"), sName);

        // Create corresponding COM Interface (example - note there are several Surface entities...)
        if (_T("AcDbLine") == sName) {

            CComQIPtr<IAcadLine> pLine(pObj);

            // do something LINE-specific
            CComVariant endPt;
            pLine->get_EndPoint(&endPt);

            AcAxPoint3d ep(endPt);
            acutPrintf(_T("\nLine End Point = %f,%f,%f"), ep.x, ep.y, ep.z);
        }

        else if ( _T("AeccDbSurfaceTin") == sName ) {

            CComQIPtr<IAeccTinSurface> pTinSurf(pObj);

            // do something TIN Surface-specific
            CComPtr<IAeccSurfaceStyle> pSurfStyle;
            pTinSurf->get_Style(&pSurfStyle);

            CComBSTR pStyleName;
            pSurfStyle->get_Name(&pStyleName);

            acutPrintf(_T("\nSurface style name = %s"), CString(pStyleName));
        }
    }
} ;

///////////////////////////////////////////////////////////////////////////////

IMPLEMENT_ARX_ENTRYPOINT(CC3DCustomDrawApp)

ACED_ARXCOMMAND_ENTRY_AUTO(CC3DCustomDrawApp, C3DCustomDraw, TestCommand, TC, ACRX_CMD_TRANSPARENT, NULL)

///////////////////////////////////////////////////////////////////////////////

