// (C) Copyright 2008-2009 by Autodesk, Inc.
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

#include "stdafx.h"
#include "AeccCustomUI.h"
#include "CustomToolspacePalette.h"

///////////////////////////////////////////////////////////////////////////////
/// <summary>
/// A simple class derived from CListBox to illustrate its hosting in a Civil 3D 
/// palette within Toolspace.
/// </summary>
class CCustomToolspacePaletteControl : public CListBox
{
public:
    DECLARE_DYNCREATE(CCustomToolspacePaletteControl)
    CCustomToolspacePaletteControl()
    {
    }
    virtual ~CCustomToolspacePaletteControl()
    {
    }    
    /// <summary>
    /// The AeccCustomUI::WM_PALETTE_SET_DOCKED message is sent when 
    /// Toolspace is docked.  Toolspace only docks on the left and 
    /// right sides.  This can be used in order to change the orientation
    /// of controls contained in the palette if desired.  Handling this
    /// message is optional.
    /// </summary>
    /// <param name="wParam">Specifies the side on which Toolspace is docked (AFX_IDW_DOCKBAR_RIGHT or AFX_IDW_DOCKBAR_LEFT).</param>
    /// <param name="lParam">Not used.</param>
    LRESULT OnPaletteSetDocked(WPARAM wParam, LPARAM lParam)
    {
        UNREFERENCED_PARAMETER(lParam);
        // determine and handle the dock event
        switch( wParam )
        {
            case AFX_IDW_DOCKBAR_RIGHT:
            {
                AddString( _DNT("Custom palette docked on right side."));
                break;
            }
            case AFX_IDW_DOCKBAR_LEFT:
            {
                AddString( _DNT("Custom palette docked on left side."));
                break;
            }
        }
        // propogate the dock message to all children
        CWnd * pWnd = GetWindow( GW_CHILD );
        while( pWnd != NULL )
        {
            CWnd * _pWnd = pWnd;
            pWnd->PostMessage( AeccCustomUI::WM_PALETTE_SET_DOCKED, wParam, 0 );
            pWnd = GetWindow( GW_HWNDNEXT );
            if( pWnd == _pWnd ) break;
        }
        return 0;
    }
    /// <summary>
    /// The AeccCustomUI::WM_PALETTE_SET_FLOATED message is sent when 
    /// Toolspace is undocked (floated).  Handling this message is optional.
    /// </summary>
    /// <param name="wParam">Not used.</param>
    /// <param name="lParam">Not used.</param>
    LRESULT OnPaletteSetFloated(WPARAM wParam, LPARAM lParam)
    {
        UNREFERENCED_PARAMETER(wParam);
        UNREFERENCED_PARAMETER(lParam);
        // handle the float event
        AddString( _DNT("Custom palette floated."));
        // propogate the float event to all children
        CWnd * pWnd = GetWindow( GW_CHILD );
        while( pWnd != NULL )
        {
            CWnd * _pWnd = pWnd;
            pWnd->PostMessage( AeccCustomUI::WM_PALETTE_SET_FLOATED, 0, 0 );
            pWnd = GetWindow( GW_HWNDNEXT );
            if( pWnd == _pWnd ) break;
        }
        return 0;
    }
    /// <summary>
    /// The AeccCustomUI::WM_PALETTE_SET_FLOATED message is sent when 
    /// Toolspace is undocked (floated).  Handling this message is optional.
    /// </summary>
    /// <param name="wParam">0 indicates palette deactivation, non-zero indicates activation.</param>
    /// <param name="lParam">Not used.</param>
    LRESULT OnPaletteActivated(WPARAM wParam, LPARAM lParam)
    {
        UNREFERENCED_PARAMETER(lParam);
        // determine and handle the de/activation
        if( wParam == 0 )
        {
            AddString( _DNT("Custom palette deactivated."));
        }
        else
        {
            AddString( _DNT("Custom palette activated."));
        }
        // propogate the activation event to all children
        CWnd * pWnd = GetWindow( GW_CHILD );
        while( pWnd != NULL )
        {
            CWnd * _pWnd = pWnd;
            pWnd->PostMessage( AeccCustomUI::WM_PALETTE_SET_FLOATED, wParam, 0 );
            pWnd = GetWindow( GW_HWNDNEXT );
            if( pWnd == _pWnd ) break;
        }
        return 0;
    }
    DECLARE_MESSAGE_MAP()
};

IMPLEMENT_DYNCREATE(CCustomToolspacePaletteControl, CListBox)
BEGIN_MESSAGE_MAP(CCustomToolspacePaletteControl, CListBox)
    ON_MESSAGE(AeccCustomUI::WM_PALETTE_SET_DOCKED, CCustomToolspacePaletteControl::OnPaletteSetDocked)
    ON_MESSAGE(AeccCustomUI::WM_PALETTE_SET_FLOATED,CCustomToolspacePaletteControl::OnPaletteSetFloated)
    ON_MESSAGE(AeccCustomUI::WM_PALETTE_ACTIVATED,  CCustomToolspacePaletteControl::OnPaletteActivated)
END_MESSAGE_MAP()

///////////////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////

static CWnd * gpCustomPalette = NULL;   // our global custom palette pointer

/// <summary>
/// This command routine is registered and un-registered in the 
/// acrxEntryPoint.cpp file, in the acrxEntryPoint function.  
/// It will create a single custom palette, within Toolspace, that will contain
/// a single child window (a CCustomToolspacePaletteControl).  These custom 
/// palettes must contain only one child window, so typically a CFrame (or WPF
/// assembelage) would be more useful.
/// </summary>
void cmdShowCustomToolspacePalette()
{
    do
    {   
        // check to see if we have already created the custom palette
        if( gpCustomPalette != NULL )
        {
            // we have already created one, so notify the user on the command line
            acutPrintf( _DNT("The custom palette is already visible in the Toolspace palette set.\r\n"));
            // and then activate the custom palette is already added to Toolspace, so just activate it.
            AeccCustomUI::ActivateToolspacePalette( gpCustomPalette );
            break;
        }
        // ask for a palette to be added called "Custom Palette" in its Toolspace tab.
        CWnd * pWnd = AeccCustomUI::AddToolspacePalette( _DNT("Custom Palette"));
        // get the palette's client rectangle
        CRect rClient;
        pWnd->GetClientRect( rClient );
        // create the one child window
        CCustomToolspacePaletteControl * pCC = new CCustomToolspacePaletteControl();
        if( !pCC->Create( WS_CHILD | WS_VISIBLE | WS_TABSTOP | WS_GROUP | WS_BORDER, rClient, pWnd, 1 )) 
        {
            // if we could not create the child window, then get rid of the palette as well.
            AeccCustomUI::RemoveToolspacePalette( pWnd );
            // and notify the user in the command line.
            acutPrintf( _DNT("\r\nThe custom palette could not be added to the Toolspace palette set.\r\n"));
            break;
        }
        // remember the pointer to the palette.  
        gpCustomPalette = pWnd;
        // and then activate it (switch to it) because 
        AeccCustomUI::ActivateToolspacePalette( gpCustomPalette );
    }
    while( false );
}

/// <summary>
/// This command routine is registered and un-registered in the 
/// acrxEntryPoint.cpp file, in the acrxEntryPoint function.  
/// It will remove the custom palette from Toolspace.  The palette
/// and child windows will be destroyed in the process.
/// </summary>
void cmdHideCustomToolspacePalette()
{
    do
    {
        // see if we actually have a custom palette up
        if( gpCustomPalette == NULL )
        {
            // we don't, so tell the user at the command prompt.
            acutPrintf( _DNT("\r\nThe custom palette is already not visible in the Toolspace palette set.\r\n"));
            break;
        }
        // remove the custom palette from Toolspace.  
        // This will destroy the palette and its child window.
        AeccCustomUI::RemoveToolspacePalette( gpCustomPalette );
        // null out our global pointer since that palette is gone.
        gpCustomPalette = NULL;
    }
    while( false );
}

