#pragma once
/////////////////////////////////////////////////////////////////////////////
//
//
// (C) Copyright 2003-2006 Autodesk, Inc. All rights reserved.
//
//                     ****  CONFIDENTIAL MATERIAL  ****
//
// The information contained herein is confidential, proprietary to
// Autodesk, Inc., and considered a trade secret.  Use of this information
// by anyone other than authorized employees of Autodesk, Inc. is granted
// only under a written nondisclosure agreement, expressly prescribing the
// the scope and manner of such use.
//
/////////////////////////////////////////////////////////////////////////////



/////////////////////////////////////////////////////////////////////////////
// Forward declarations

class AeccCustomUIImp;


/////////////////////////////////////////////////////////////////////////////
// AeccCustomUI
/////////////////////////////////////////////////////////////////////////////

/* Summary
   Applies custom UI to several parts of Autodesk Civil 3D's UI
   Remarks
   To apply custom UI to object property sheets or object style sheets:
     1. Build an ARX application that links with the
        AeccCustomUI.lib library.
     2. Include this header file as necessary.
     3. In the application's acrxEntryPoint function, declare a
        static instance of an AeccCustomUI object.
     4. When the AcRx::kInitAppMsg message is received, register
        one or more UI callbacks using the appropriate method(s) on
        the AeccCustomUI object.
     5. When the AcRx::kUnloadAppMsg message is received, be
        sure to unregister your application's callbacks using the
        clearAll() method on the AeccCustomUI object.
     6. One of your application's callbacks is called after the user has 
        presses the custom UI button on the object property sheet or
        object style sheet.
     7. Your callback will also receive the object ID for the object
        currently being serviced by the UI.
     8. At this point you are free to activate a modal dialog box or
        property sheet with your custom UI.  Your dialog should support
        the concept of OK (or APPLY) and CANCEL buttons.  When 
        OK (or APPLY) is pressed, you should write any data modified by
        the user in your UI to the object specified by "object ID".  If
        CANCEL is pressed, then do not write any data to the object.
     8. Finally, have your callback return true if the user presses the
        OK button in your UI, and return false otherwise.
     9. If true is returned, Civil 3D will refresh the data its object
        property sheet or object style sheet because your UI may have
        modified some values that appear on the default pages.
*/


class AeccCustomUI 
{
public:

    /// <summary>
    /// List of object property sheets that support custom UI
    /// </summary>
    enum AeccPropertySheetID 
    {
        kPropertySheetID_None = 0,
        kPropertySheetID_Start = 1,

        kPropertySheetID_Alignment = kPropertySheetID_Start,
        kPropertySheetID_AlignmentLabels,
        kPropertySheetID_Assembly,
        kPropertySheetID_BuildingSite,
        kPropertySheetID_Corridor,
        kPropertySheetID_DescriptionKeySet,
        kPropertySheetID_Appurtenance,
        kPropertySheetID_FeatureLine,
        kPropertySheetID_FeatureLineSite,
        kPropertySheetID_Fitting,
        kPropertySheetID_GradingGroup,
        kPropertySheetID_Interference,
        kPropertySheetID_InterferenceCheck,
        kPropertySheetID_Intersection,
        kPropertySheetID_MassHaulLine,
        kPropertySheetID_MassHaulView,
        kPropertySheetID_Network,
        kPropertySheetID_Parcel,
        kPropertySheetID_Pipe,
        kPropertySheetID_PointGroup,
        kPropertySheetID_PressurePipe,
        kPropertySheetID_PressurePipeNetwork,
        kPropertySheetID_Profile,
        kPropertySheetID_ProfileLabelSet,
        kPropertySheetID_ProfileView,
        kPropertySheetID_QuantityTakeoffMaterialList,
        kPropertySheetID_SampleLine,
        kPropertySheetID_SampleLineGroup,
        kPropertySheetID_SampleLineGroupLabels,
        kPropertySheetID_SampleLineGroupSourceInSectionViewBatch,
        kPropertySheetID_Section,
        kPropertySheetID_SectionCorridor,
        kPropertySheetID_SectionLabelSet,
        kPropertySheetID_SectionPipe,
        kPropertySheetID_SectionPressureNetwork,
        kPropertySheetID_SectionView,
        kPropertySheetID_SectionViewBatch,
        kPropertySheetID_SectionViewGroupOffsetElevation,
        kPropertySheetID_SectionViewTables,
        kPropertySheetID_Sheet,
        kPropertySheetID_Site,
        kPropertySheetID_SiteParcel,
        kPropertySheetID_Structure,
        kPropertySheetID_Subassembly,
        kPropertySheetID_SuperimposeProfile,
        kPropertySheetID_Surface,
        kPropertySheetID_TableTag,
        kPropertySheetID_ViewFrameGroup,
        kPropertySheetID_CatchmentArea,
        kPropertySheetID_HydroRegion,
        kPropertySheetID_PointCloud,
        kPropertySheetID_CatchmentAreaGroup,
        kPropertySheetID_End = kPropertySheetID_PointCloud
    };


    /// <summary>
    /// List of object style sheets that support custom UI
    /// </summary>
    enum AeccStyleSheetID 
    {
        kStyleSheetID_None = 0,
        kStyleSheetID_Start = 1,

        kStyleSheetID_Alignment = kStyleSheetID_Start,
        kStyleSheetID_AlignmentDesignCheckSet,
        kStyleSheetID_AlignmentLabelSet,
        kStyleSheetID_Assembly,
        kStyleSheetID_BuildingSite,
        kStyleSheetID_CodeSet,
        kStyleSheetID_Corridor,
        kStyleSheetID_CrossSection,
        kStyleSheetID_CurveLabel,
        kStyleSheetID_FaceLabel,
        kStyleSheetID_FeatureLine,
        kStyleSheetID_Grading,
        kStyleSheetID_GradingCriteria,
        kStyleSheetID_GradingCriteriaSet,
        kStyleSheetID_Graph,
        kStyleSheetID_GraphBand,
        kStyleSheetID_GraphBandSet,
        kStyleSheetID_Interference,
        kStyleSheetID_Intersection,
        kStyleSheetID_LabelSetCollector,
        kStyleSheetID_LabelStyle,
        kStyleSheetID_LegendTable,
        kStyleSheetID_LotLineLabel,
        kStyleSheetID_MarkerStyle,
        kStyleSheetID_MassHaulLine,
        kStyleSheetID_MassHaulView,
        kStyleSheetID_MatchLine,
        kStyleSheetID_Network,
        kStyleSheetID_Parcel,
        kStyleSheetID_PartList,
        kStyleSheetID_Pipe,
        kStyleSheetID_PipeRules,
        kStyleSheetID_Point,
        kStyleSheetID_PointLabel,
        kStyleSheetID_Profile,
        kStyleSheetID_ProfileSectionEntity,
        kStyleSheetID_ProfileView,
        kStyleSheetID_ProfileViewBands,
        kStyleSheetID_ProfileViewPipe,
        kStyleSheetID_QuantityTakeoffCriteria,
        kStyleSheetID_RoadwayLink,
        kStyleSheetID_RoadwayShape,
        kStyleSheetID_SampleLine,
        kStyleSheetID_SampleLineGroup,
        kStyleSheetID_SectionView,
        kStyleSheetID_SectionViewBands,
        kStyleSheetID_SectionViewBandSet,
        kStyleSheetID_Sheet,
        kStyleSheetID_SlopePattern,
        kStyleSheetID_StationFormat,
        kStyleSheetID_Structure,
        kStyleSheetID_StructureRules,
        kStyleSheetID_Subassembly,
        kStyleSheetID_SuperelevationView,
        kStyleSheetID_Surface,
        kStyleSheetID_SurveyFigure,
        kStyleSheetID_SurveyNetwork,
        kStyleSheetID_Table,
        kStyleSheetID_ViewFrame,
        kStyleSheetID_CatchmentArea,
        kStyleSheetID_HydroRegion,
        kStyleSheetID_BridgeProjection,
        kStyleSheetID_BridgeProjectionLabelSet,
        kStyleSheetID_RailTurnout,
        kStyleSheetID_RailTurnoutLabelSet,
        kStyleSheetID_RailTurnoutLabels,

        kStyleSheetID_End = kStyleSheetID_BridgeProjectionLabelSet // to be updated
    };


    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="pszAppName">Constant reference to your application's unique application name.</param>
    AeccCustomUI
    (
        LPCTSTR pszAppName                  //  => unique application name
    );

    // Custom UI class destructor.

    /// <summary>
    /// Destructor.
    /// </summary>
    ~AeccCustomUI();                          // this also calls clearAll()


    /// <summary>
    /// Clears all custom-UI callback methods defined by your application.
    /// </summary>
    void clearAll();


    /// <summary>
    /// Defines the signature for the callback method used to customize object property sheets.
    /// </summary>
    /// <param name="objectID"> Specifies the id the object open in the property sheet.</param>
    /// <returns>
    /// Returns true if the custom UI has written updated information to the object.
    /// </returns>
    typedef bool ( *AeccPropertySheet )
    (
        const AcDbObjectId &objectID            //  => object id
    );


    /// <summary>
    /// Sets the callback method used to display custom UI on property sheets.
    /// </summary>
    /// <param name="nPropertySheetID"> Specifies the Civil 3D property sheet that the custom UI should be associated with.</param>
    /// <param name="pCallback"> Specifies the custom UI function that is called when the custom UI button on the property sheet is pressed.</param>
    /// <param name="pszButtonText"> Specifies text to show on the custom UI button on the property sheet.</param>
    void setPropertySheetUI( AeccPropertySheetID nPropertySheetID, AeccPropertySheet pCallback, LPCTSTR pszButtonText );



    /// <summary>
    /// Defines the signature for the callback method used to customize object style sheets.
    /// </summary>
    /// <param name="objectID"> Specifies the id the style open in the style sheet.</param>
    /// <returns>
    /// Returns true if the custom UI has written updated information to the object.
    /// </returns>
    typedef bool ( *AeccStyleSheet )
    (
        const AcDbObjectId &objectID            //  => object id
    );


    /// <summary>
    /// Sets the callback method used to display custom UI on style sheets.
    /// </summary>
    /// <param name="nStyleSheetID"> Specifies the Civil 3D object style sheet that the custom UI should be associated with.</param>
    /// <param name="pCallback"> Specifies the custom UI function that is called when the custom UI button on the style sheet is pressed.</param>
    /// <param name="pszButtonText"> Specifies text to show on the custom UI button on the style sheet.</param>
    void setStyleSheetUI( AeccStyleSheetID nStyleSheetID, AeccStyleSheet pCallback, LPCTSTR pszButtonText );


    /// <summary>
    /// Creates a new empty palette window in the Toolspace palette set.  Note that you must create only
    /// one child window in the palette, and it must take up the whole client area of the palette.
    /// </summary>
    /// <param name="sPaletteName">Specifies the name to appear in the palette's tab of Toolspace.</param>
    static CWnd * AddToolspacePalette( LPCTSTR sPaletteName );
    /// <summary>
    /// Removes a previously added palette from the Toolspace palette set and destroys the window.
    /// </summary>
    /// <param name="hWnd">Window handle of the palette returned from previous call to AddToolspacePalette().</param>
    static void RemoveToolspacePalette( CWnd * pWnd );
    /// <summary>
    /// Activates a previously added palette int the Toolspace palette set.
    /// </summary>
    /// <param name="hWnd">Window handle of the palette returned from previous call to AddToolspacePalette().</param>
    static void ActivateToolspacePalette( CWnd * pWnd );

    /// <summary>
    /// List of special windows message sent to custom palette child windows.
    /// </summary>
    enum AeccCustomPaletteWindowMessage 
    {
        WM_PALETTE_SET_DOCKED  = (WM_USER+1236),    // wParam = what side docked to (AFX_IDW_DOCKBAR_TOP,AFX_IDW_DOCKBAR_BOTTOM,AFX_IDW_DOCKBAR_LEFT,AFX_IDW_DOCKBAR_RIGHT), lParam not used
        WM_PALETTE_SET_FLOATED = (WM_USER+1237),    // wParam not used, lParam not used
        WM_PALETTE_ACTIVATED   = (WM_USER+1238),    // wParam = 0 or 1 indicating activation, lParam not used
    };


private:

    AeccCustomUIImp *m_pImp;                    // pointer to implementation class


    // outlawed methods
    AeccCustomUI();                             // should never instantiate like this
    AeccCustomUI(const AeccCustomUI&);          // copy constructor not allowed
    AeccCustomUI& operator=(AeccCustomUI&);     // assignment operator not allowed
};



