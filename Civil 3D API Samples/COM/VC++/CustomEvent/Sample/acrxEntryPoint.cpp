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
#include "AeccCustomEvent.h"

//-----------------------------------------------------------------------------
#define szRDS _RXST("")

//-----------------------------------------------------------------------------

// ******************************************
// Civil 3D Custom Event callbacks and helpers
// ******************************************

static AeccCustomEvent g_CustomEvent (_T("C3DCustomEventApp")); // "C3DCustomEventApp" is a unique name for your application


//---------------------------------------------------------------------
static
bool
onBeforeCorridorRebuild( const AcDbObjectId &objectId )
{
	acutPrintf(_T("\n*** Custom Event: Before Corridor Rebuild\n"));
	return true;
}

//---------------------------------------------------------------------
static
bool
onAfterCorridorRebuild( const AcDbObjectId &objectId )
{
    acutPrintf(_T("\n*** Custom Event: After Corridor Rebuild\n"));
    return true;
}

//---------------------------------------------------------------------
static
void
setEventCallbacks( AeccCustomEvent &customEvent )
{
    customEvent.setBeforeCorridorRebuild( onBeforeCorridorRebuild );
    customEvent.setAfterCorridorRebuild( onAfterCorridorRebuild );
}

//---------------------------------------------------------------------
static
void
clearEventCallbacks( AeccCustomEvent &customEvent )
{
    customEvent.clearAll();
}



// **************************
//----- ObjectARX EntryPoint
// **************************
class CC3DCustomEventApp : public AcRxArxApp {

public:
    CC3DCustomEventApp () : AcRxArxApp () {}

    virtual AcRx::AppRetCode On_kInitAppMsg (void *pkt) {
        AcRx::AppRetCode retCode =AcRxArxApp::On_kInitAppMsg (pkt) ;

        // make sure Custom Event app module is loaded
        if (!acrxLoadApp(_T("AeccCustomEvent130")))
            return AcRx::kRetError;
        // set the event callbacks
        setEventCallbacks( g_CustomEvent );

        return (retCode) ;
    }

    virtual AcRx::AppRetCode On_kUnloadAppMsg (void *pkt) {
        AcRx::AppRetCode retCode =AcRxArxApp::On_kUnloadAppMsg (pkt) ;

        // unload Custom Event app mudule
        acrxUnloadApp(_T("AeccCustomEvent130"));
        // clear the event call backs
        clearEventCallbacks( g_CustomEvent );

        return (retCode) ;
    }

    virtual void RegisterServerComponents () {
    }
};

///////////////////////////////////////////////////////////////////////////////

IMPLEMENT_ARX_ENTRYPOINT(CC3DCustomEventApp)

///////////////////////////////////////////////////////////////////////////////
