'(C) Copyright 2025 by Autodesk, Inc.
'
'
'By using this code, you are agreeing to the terms
'and conditions of the License Agreement that appeared
'and was accepted upon download or installation
'(or in connection with the download or installation)
'of the Autodesk software in which this code is included.
'All permissions on use of this code are as set forth
'in such License Agreement provided that the above copyright
'notice appears in all authorized copies and that both that
'copyright notice and the limited warranty and
'restricted rights notice below appear in all supporting
'documentation.
'
'AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
'AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
'MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
'DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
'UNINTERRUPTED OR ERROR FREE.
'
'Use, duplication, or disclosure by the U.S. Government is subject to
'restrictions set forth in FAR 52.227-19 (Commercial Computer
'Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
'(Rights in Technical Data and Computer Software), as applicable.

Option Explicit On
Option Strict Off






Imports System.Math
Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager


Public Class DaylightRockCut
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: DaylightRockCut
    '
    '   Description: This subassembly allows the user to select both an existing ground surface and a Rock 
    '   surface as targets.  Based on the existence/position(above below eg) the daylight will use varied 
    '   slopes and ditching solutions.  In Fill and non rock cut will behave as BasicSideslopeCutDitch. 
    '
    ' Logical Names: Name                   Type       Optional   Default value    Description
    '                --------------------------------------------------------------
    '                EGSurface              Surface    no         none             Name of the existing ground surface for daylighting
    '                RockSurface            Surface    yes        none             Rock surface for rock cut
    ' 
    ' Input Parameters: Name               Type     Optional    Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                               long    no          Utilities.Right         Indicates which side the subassembly is inserted towards.
    '                OmitDaylightLink                   long    no          Utilities.IFalse        Select whether to omit daylight link
    '                CutSlope                           double  no          2                       Slope of the daylight link for cut in Non Rock
    '                FillSlope                          double  no          4                       Slope of the daylight link for fill
    '                ForeSlopeSlope                     double  no          3                The x : 1 slope for the basin foreslope link
    '                DitchDepth                         double  no          4.0              Depth of Ditch.
    '                BottomWidth                        double  no          2.0                Width of the bottom of ditch(zero for V ditch).
    '                BackSlopeSlope                     double  no          4                Slope of the ditch backslope link (cut only)
    '                BackSlopeWidth                     double  no          4.0              Width of the ditch backslope link (cut only)
    '                RockCut1DepthLimit                 double  no          9.0              Height of first rock cut slope
    '                RockCut1Slope                      double  no          4                Slope of first Rock cut Segment
    '                RockCut2Slope                      double  no          1                Slope of second rock cut segment.
    '                EGStrippingWidth                   double  no          5.0              Width of EG to strip at top of rock
    '                DaylightLinkSlope                  double  no          2                Slope of link to EG
    '                PlaceMaterial   long     yes        3(None)          specifies to place optional material lining along daylight links
    '                SlopeLimit1     double   yes        1.0(1 : 1)       specifies slope limit until which the associated material lining is placed
    '                MaterialThickness1 double yes       12"=1'(positive) specifies thickness of lined material
    '                MaterialName1   String   yes        "Rip Rap"        Spceifies name of the material applied for lining along garding links
    '                SlopeLimit2     double   yes        0.5(2 : 1)       specifies slope limit until which the associated material lining is placed
    '                MaterialThickness2 double yes       6"=0.5'(positive)specifies thickness of lined material
    '                MaterialName2   String   yes        "Rip Rap"        Spceifies name of the material applied for lining along garding links
    '                SlopeLimit3     double   yes        0.25(4 : 1)      specifies slope limit until which the associated material lining is placed
    '                MaterialThickness3 double yes       4"=0.3333'(positive)     specifies thickness of lined material
    '                MaterialName3   String   yes        "Seeded Grass"   Spceifies name of the material applied for lining along garding links

    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None

    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const SideDefault = Utilities.Right
    Private Const OmitDaylightLinkDefault = Utilities.IFalse
    Private Const CutSlopeDefault = 0.5
    Private Const FillSlopeDefault = 0.25
    Private Const ForeSlopeSlopeDefault = 0.25
    Private Const DitchDepthDefault = 4.0
    Private Const BottomWidthDefault = 2.0
    Private Const BackSlopeSlopeDefault = 0.25
    Private Const BackSlopeWidthDefault = 4.0
    Private Const RockCut1DepthLimitDefault = 9.0
    Private Const RockCut1SlopeDefault = 0.25
    Private Const RockCut2SlopeDefault = 1
    Private Const EGStrippingWidthDefault = 5.0
    Private Const DaylightLinkSlopeDefault = 0.5
    Private Const PlaceMaterialDefault = 3
    Private Const SlopeLimit1Default = 1.0#
    Private Const MaterialThickness1Default = 1.0#
    Private Const sMaterialName1Default = "Rip Rap"
    Private Const SlopeLimit2Default = 0.5
    Private Const MaterialThickness2Default = 0.5
    Private Const MaterialName2Default = "Rip Rap"
    Private Const SlopeLimit3Default = 0.25
    Private Const MaterialThickness3Default = 1.0# / 3.0#
    Private Const MaterialName3Default = "Seeded Grass"

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ' On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetEGSurface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "10490"

        oParamLong = oParamsLong.Add("TargetRockSurface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "10491"
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParam As IParam
        Dim oParamLong As ParamLong

        ' Add the input parameters we use in this script
        oParamLong = oParamsLong.Add(Utilities.Side, SideDefault)
        oParamLong.DisplayName = "10405"
        oParamLong.Description = "10406"
        oParamLong.AddEnumData("Right", "10407", 0)
        oParamLong.AddEnumData("Left", "10408", 1)
        oParamLong = oParamsLong.Add("OmitDaylightLink", OmitDaylightLinkDefault)
        oParamLong.DisplayName = "10409"
        oParamLong.Description = "10410"
        oParamLong.AddEnumData("True", "10411", 1)
        oParamLong.AddEnumData("False", "10412", 0)
        oParam = oParamsDouble.Add("CutSlope", CutSlopeDefault)
        oParam.DisplayName = "10413"
        oParam.Description = "10414"
        oParam = oParamsDouble.Add("FillSlope", FillSlopeDefault)
        oParam.DisplayName = "10415"
        oParam.Description = "10416"
        oParam = oParamsDouble.Add("ForeSlopeSlope", ForeSlopeSlopeDefault)
        oParam.DisplayName = "10417"
        oParam.Description = "10418"
        oParam = oParamsDouble.Add("DitchDepth", DitchDepthDefault)
        oParam.DisplayName = "10419"
        oParam.Description = "10420"
        oParam = oParamsDouble.Add("BottomWidth", BottomWidthDefault)
        oParam.DisplayName = "10421"
        oParam.Description = "10422"
        oParam = oParamsDouble.Add("BackSlopeSlope", BackSlopeSlopeDefault)
        oParam.DisplayName = "10423"
        oParam.Description = "10424"
        oParam = oParamsDouble.Add("BackSlopeWidth", BackSlopeWidthDefault)
        oParam.DisplayName = "10425"
        oParam.Description = "10426"
        oParam = oParamsDouble.Add("RockCut1DepthLimit", RockCut1DepthLimitDefault)
        oParam.DisplayName = "10427"
        oParam.Description = "10428"
        oParam = oParamsDouble.Add("RockCut1Slope", RockCut1SlopeDefault)
        oParam.DisplayName = "10429"
        oParam.Description = "10430"
        oParam = oParamsDouble.Add("RockCut2Slope", RockCut2SlopeDefault)
        oParam.DisplayName = "10431"
        oParam.Description = "10432"
        oParam = oParamsDouble.Add("EGStrippingWidth", EGStrippingWidthDefault)
        oParam.DisplayName = "10433"
        oParam.Description = "10434"
        oParam = oParamsDouble.Add("DaylightLinkSlope", DaylightLinkSlopeDefault)
        oParam.DisplayName = "10435"
        oParam.Description = "10436"
        oParamLong = oParamsLong.Add("PlaceMaterial", PlaceMaterialDefault)
        oParamLong.DisplayName = "10437"
        oParamLong.Description = "10438"
        oParamLong.AddEnumData("AllLinks", "10439", 0)
        oParamLong.AddEnumData("DaylightLinks", "10440", 1)
        oParamLong.AddEnumData("FillLinks", "10441", 2)
        oParamLong.AddEnumData("None", "10442", 3)
        oParam = oParamsDouble.Add("SlopeLimit1", SlopeLimit1Default)
        oParam.DisplayName = "10443"
        oParam.Description = "10444"
        oParam = oParamsDouble.Add("MaterialThickness1", MaterialThickness1Default)
        oParam.DisplayName = "10445"
        oParam.Description = "10446"
        oParam = oParamsDouble.Add("SlopeLimit2", SlopeLimit2Default)
        oParam.DisplayName = "10449"
        oParam.Description = "10450"
        oParam = oParamsDouble.Add("MaterialThickness2", MaterialThickness2Default)
        oParam.DisplayName = "10451"
        oParam.Description = "10452"
        oParam = oParamsDouble.Add("SlopeLimit3", SlopeLimit3Default)
        oParam.DisplayName = "10455"
        oParam.Description = "10456"
        oParam = oParamsDouble.Add("MaterialThickness3", MaterialThickness3Default)
        oParam.DisplayName = "10457"
        oParam.Description = "10458"
        oParam = oParamsString.Add("MaterialName1", sMaterialName1Default)
        oParam.DisplayName = "10447"
        oParam.Description = "10448"
        oParam = oParamsString.Add("MaterialName2", MaterialName2Default)
        oParam.DisplayName = "10453"
        oParam.Description = "10454"
        oParam = oParamsString.Add("MaterialName3", MaterialName3Default)
        oParam.DisplayName = "10459"
        oParam.Description = "10460"


    End Sub


    ' --------------------------------------------------------------------------
    ' Computes the Lane
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim paramsSurface As ParamSurfaceCollection
        paramsSurface = corridorState.ParamsSurface

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in
        '*******************************************************
        'On Error Resume Next
        '-------------------------------------------------------

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Object
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try

        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If


        Dim vOmitDaylightLink As Integer
        Try
            vOmitDaylightLink = oParamsLong.Value("OmitDaylightLink")
        Catch
            vOmitDaylightLink = OmitDaylightLinkDefault
        End Try

        Dim vCutSlope As Double
        Try
            vCutSlope = oParamsDouble.Value("CutSlope")
        Catch
            vCutSlope = CutSlopeDefault
        End Try

        Dim vFillSlope As Double
        Try
            vFillSlope = oParamsDouble.Value("FillSlope")
        Catch
            vFillSlope = FillSlopeDefault
        End Try

        Dim vForeSlopeSlope As Double
        Try
            vForeSlopeSlope = oParamsDouble.Value("ForeSlopeSlope")
        Catch
            vForeSlopeSlope = ForeSlopeSlopeDefault
        End Try

        Dim vDitchDepth As Double
        Try
            vDitchDepth = oParamsDouble.Value("DitchDepth")
        Catch
            vDitchDepth = DitchDepthDefault
        End Try

        Dim vBottomWidth As Double
        Try
            vBottomWidth = oParamsDouble.Value("BottomWidth")
        Catch
            vBottomWidth = BottomWidthDefault
        End Try

        Dim vBackSlopeSlope As Double
        Try
            vBackSlopeSlope = oParamsDouble.Value("BackSlopeSlope")
        Catch
            vBackSlopeSlope = BackSlopeSlopeDefault
        End Try

        Dim vBackSlopeWidth As Double
        Try
            vBackSlopeWidth = oParamsDouble.Value("BackSlopeWidth")
        Catch
            vBackSlopeWidth = BackSlopeWidthDefault
        End Try

        Dim vRockCut1DepthLimit As Double
        Try
            vRockCut1DepthLimit = oParamsDouble.Value("RockCut1DepthLimit")
        Catch
            vRockCut1DepthLimit = RockCut1DepthLimitDefault
        End Try

        Dim vRockCut1Slope As Double
        Try
            vRockCut1Slope = oParamsDouble.Value("RockCut1Slope")
        Catch
            vRockCut1Slope = RockCut1SlopeDefault
        End Try

        Dim vRockCut2Slope As Double
        Try
            vRockCut2Slope = oParamsDouble.Value("RockCut2Slope")
        Catch
            vRockCut2Slope = RockCut2SlopeDefault
        End Try

        Dim vEGStrippingWidth As Double
        Try
            vEGStrippingWidth = oParamsDouble.Value("EGStrippingWidth")
        Catch
            vEGStrippingWidth = EGStrippingWidthDefault
        End Try

        Dim vDaylightLinkSlope As Double
        Try
            vDaylightLinkSlope = oParamsDouble.Value("DaylightLinkSlope")
        Catch
            vDaylightLinkSlope = DaylightLinkSlopeDefault
        End Try

        'Get Material Values:
        Dim vPlaceMaterial As Integer
        Try
            vPlaceMaterial = oParamsLong.Value("PlaceMaterial")
        Catch
            vPlaceMaterial = PlaceMaterialDefault
        End Try

        Dim vSlopeLimit1 As Double
        Try
            vSlopeLimit1 = oParamsDouble.Value("SlopeLimit1")
        Catch
            vSlopeLimit1 = SlopeLimit1Default
        End Try

        Dim vSlopeLimit2 As Double
        Try
            vSlopeLimit2 = oParamsDouble.Value("SlopeLimit2")
        Catch
            vSlopeLimit2 = SlopeLimit2Default
        End Try

        Dim vSlopeLimit3 As Double
        Try
            vSlopeLimit3 = oParamsDouble.Value("SlopeLimit3")
        Catch
            vSlopeLimit3 = SlopeLimit3Default
        End Try
        If vSlopeLimit3 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightRockCut")
            vSlopeLimit3 = SlopeLimit3Default
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightRockCut")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightRockCut")
            vSlopeLimit1 = vSlopeLimit2
        End If

        Dim vMaterialThickness1 As Double
        Try
            vMaterialThickness1 = oParamsDouble.Value("MaterialThickness1")
        Catch
            vMaterialThickness1 = MaterialThickness1Default
        End Try

        Dim vMaterialThickness2 As Double
        Try
            vMaterialThickness2 = oParamsDouble.Value("MaterialThickness2")
        Catch
            vMaterialThickness2 = MaterialThickness2Default
        End Try

        Dim vMaterialThickness3 As Double
        Try
            vMaterialThickness3 = oParamsDouble.Value("MaterialThickness3")
        Catch
            vMaterialThickness3 = MaterialThickness3Default
        End Try

        If vMaterialThickness1 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightRockCut")
            vMaterialThickness1 = MaterialThickness1Default
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightRockCut")
            vMaterialThickness2 = MaterialThickness2Default
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightRockCut")
            vMaterialThickness3 = MaterialThickness3Default
        End If

        Dim vMaterialName1 As String
        Try
            vMaterialName1 = oParamsString.Value("MaterialName1")
        Catch
            vMaterialName1 = sMaterialName1Default
        End Try

        Dim vMaterialName2 As String
        Try
            vMaterialName2 = oParamsString.Value("MaterialName2")
        Catch
            vMaterialName2 = MaterialName2Default
        End Try

        Dim vMaterialName3 As String
        Try
            vMaterialName3 = oParamsString.Value("MaterialName3")
        Catch
            vMaterialName3 = MaterialName3Default
        End Try

        '---------------------------------------------------------
        ' Check user input
        If vCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vCutSlope", "DaylightRockCut")
            vCutSlope = CutSlopeDefault
        End If

        If vFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vFillSlope", "DaylightRockCut")
            vFillSlope = FillSlopeDefault
        End If

        If vForeSlopeSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vForeSlopeSlope", "DaylightRockCut")
            vForeSlopeSlope = ForeSlopeSlopeDefault
        End If

        If vDitchDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vDitchDepth", "DaylightRockCut")
            vDitchDepth = DitchDepthDefault
        End If

        If vBottomWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vBottomWidth", "DaylightRockCut")
            vBottomWidth = BottomWidthDefault
        End If

        If vBackSlopeSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vBackSlopeSlope", "DaylightRockCut")
            vBackSlopeSlope = BackSlopeSlopeDefault
        End If

        If vBackSlopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vBackSlopeWidth", "DaylightRockCut")
            vBackSlopeWidth = BackSlopeWidthDefault
        End If

        If vRockCut1DepthLimit < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vRockCut1DepthLimit", "DaylightRockCut")
            vRockCut1DepthLimit = RockCut1DepthLimitDefault
        End If

        If vRockCut1Slope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vRockCut1Slope", "DaylightRockCut")
            vRockCut1Slope = RockCut1SlopeDefault
        End If

        If vRockCut2Slope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vRockCut2Slope", "DaylightRockCut")
            vRockCut2Slope = RockCut2SlopeDefault
        End If

        If vEGStrippingWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vEGStrippingWidth", "DaylightRockCut")
            vEGStrippingWidth = EGStrippingWidthDefault
        End If

        If vDaylightLinkSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vDaylightLinkSlope", "DaylightRockCut")
            vDaylightLinkSlope = DaylightLinkSlopeDefault
        End If

        If vSlopeLimit1 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit1", "DaylightRockCut")
            vSlopeLimit1 = SlopeLimit1Default
        End If

        If vMaterialThickness1 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness1", "DaylightRockCut")
            vMaterialThickness1 = MaterialThickness1Default
        End If

        If vSlopeLimit2 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit2", "DaylightRockCut")
            vSlopeLimit2 = SlopeLimit2Default
        End If

        If vMaterialThickness2 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness2", "DaylightRockCut")
            vMaterialThickness2 = MaterialThickness2Default
        End If

        If vSlopeLimit3 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit3", "DaylightRockCut")
            vSlopeLimit3 = SlopeLimit3Default
        End If

        If vMaterialThickness3 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness3", "DaylightRockCut")
            vMaterialThickness3 = MaterialThickness3Default
        End If
        '*********************************************************
        'On Error GoTo ErrorHandler

        ' In layout mode, don't compute sideslope, it's a special case? TBC
        If (corridorState.Mode = CorridorMode.Layout) Then
            corridorState.LayoutModeDisplayType = CorridorLayoutModeDisplay.Sideslope
            corridorState.RecordError(CorridorError.CouldNotSolveInLayoutMode, CorridorErrorLevel.Informational, "", "", False)
            Exit Sub
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)
        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Dim oTargetEGSurfaceId As ObjectId
        Try
            oTargetEGSurfaceId = paramsSurface.Value("TargetEGSurface")
        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetEGSurface", "DaylightRockCut")
            Exit Sub
        End Try

        Dim oTargetRockSurfaceId As ObjectId
        Try
            oTargetRockSurfaceId = paramsSurface.Value("TargetRockSurface")
        Catch
            Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetRockSurface", "DaylightRockCut")
            oTargetRockSurfaceId = Nothing
        End Try

        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        Dim bFillSituation As Boolean
        Try
            bFillSituation = corridorState.IsAboveSurface(oTargetEGSurfaceId, oCurrentAlignmentId, oOrigin)
        Catch
            bFillSituation = False
        End Try

        '---------------------------------------------------------
        ' Create the subassembly points & links
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points
        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links
        Dim oShapes As ShapeCollection
        oShapes = corridorState.Shapes

        Dim oLinkPointArray(1) As IPoint
        'for convenience, takes the end point on RockSurface as P7, and intersection point on EGSurface as P8
        Dim oPointArray(0 To 8) As Point
        'for convenience, takes the last daylightlink as L6
        Dim oLinkArray(0 To 5) As Link
        Dim oShapeLinkArray(0 To 3) As Link


        Dim dHorzArray(0 To 6) As Double
        Dim dVertArray(0 To 6) As Double

        Dim dMaterialThick As Double
        Dim strMaterialName As String = Nothing
        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point

        Dim oIntersectionPointWithSurface As IPoint

        If bFillSituation Then
            dHorzArray(1) = 0.0
            dVertArray(1) = 0.0
            oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Hinge.Code)
            oPointArray(1).Codes.TryAdd(Codes.HingeFill.Code)
            If vOmitDaylightLink = Utilities.IFalse Then
                Try
                    oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetEGSurfaceId, oCurrentAlignmentId, oOrigin, Not (vSide = Utilities.Left), -vFillSlope)
                Catch
                    oIntersectionPointWithSurface = Nothing
                End Try

                If Not oIntersectionPointWithSurface Is Nothing Then
                    oPointArray(2) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                    oPointArray(2).Codes.TryAdd(Codes.Daylight.Code)
                    oPointArray(2).Codes.TryAdd(Codes.DaylightFill.Code)
                    oLinkPointArray(0) = oPointArray(1)
                    oLinkPointArray(1) = oPointArray(2)
                    oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkArray(0).Codes.TryAdd(Codes.Top.Code)
                    oLinkArray(0).Codes.TryAdd(Codes.Daylight.Code)
                    oLinkArray(0).Codes.TryAdd(Codes.DaylightFill.Code)

                    If vPlaceMaterial = 0 Or vPlaceMaterial = 2 Then
                        If Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit1 Then
                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vFillSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness1
                            End If
                            strMaterialName = vMaterialName1
                        ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit2 Then
                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vFillSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness2
                            End If
                            strMaterialName = vMaterialName2
                        ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit3 Then
                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vFillSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness3
                            End If
                            strMaterialName = vMaterialName3
                        Else
                            dMaterialThick = -1.0#
                        End If
                        If dMaterialThick > 0.0# Then
                            oMaterialPt1 = corridorPoints.Add(oPointArray(1).Offset, oPointArray(1).Elevation - dMaterialThick, "")
                            oMaterialPt2 = corridorPoints.Add(oPointArray(2).Offset, oPointArray(2).Elevation - dMaterialThick, "")
                            oShapeLinkArray(0) = oLinkArray(0)
                            oLinkPointArray(0) = oPointArray(2)
                            oLinkPointArray(1) = oMaterialPt2
                            oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                            oLinkPointArray(0) = oMaterialPt2
                            oLinkPointArray(1) = oMaterialPt1
                            oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                            oLinkPointArray(0) = oMaterialPt1
                            oLinkPointArray(1) = oPointArray(1)
                            oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                            oShapes.Add(oShapeLinkArray, strMaterialName)
                        Else
                            oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
                        End If
                    Else
                        oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
                    End If
                Else
                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightRockCut")
                    Exit Sub
                End If
            End If 'If vOmitDaylightLink = Utilities.IFalse
        Else 'If bFillSituation
            'For cut Situation
            '--------------------
            dHorzArray(1) = 0.0
            dVertArray(1) = 0.0
            oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            dHorzArray(2) = 0.0 + dFlip * vDitchDepth / vForeSlopeSlope
            dVertArray(2) = 0.0 - vDitchDepth
            oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.DitchIn.Code)
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(2)
            oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(0).Codes.TryAdd(Codes.Top.Code)
            '-----------
            If vPlaceMaterial = 0 Then
                If Math.Abs(vForeSlopeSlope) + 0.000001 > vSlopeLimit1 Then
                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vForeSlopeSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness1
                    End If
                    strMaterialName = vMaterialName1
                ElseIf Math.Abs(vForeSlopeSlope) + 0.000001 > vSlopeLimit2 Then
                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vForeSlopeSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness2
                    End If
                    strMaterialName = vMaterialName2
                ElseIf Math.Abs(vForeSlopeSlope) + 0.000001 > vSlopeLimit3 Then
                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vForeSlopeSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness3
                    End If
                    strMaterialName = vMaterialName3
                Else
                    dMaterialThick = -1.0#
                End If
                If dMaterialThick > 0.0# Then
                    oMaterialPt1 = corridorPoints.Add(oPointArray(1).Offset, oPointArray(1).Elevation - dMaterialThick, "")
                    oMaterialPt2 = corridorPoints.Add(oPointArray(2).Offset, oPointArray(2).Elevation - dMaterialThick, "")
                    oShapeLinkArray(0) = oLinkArray(0)
                    oLinkPointArray(0) = oPointArray(2)
                    oLinkPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oMaterialPt2
                    oLinkPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                    oLinkPointArray(0) = oMaterialPt1
                    oLinkPointArray(1) = oPointArray(1)
                    oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oShapes.Add(oShapeLinkArray, strMaterialName)
                Else
                    oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
                End If
            Else
                oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
            End If
            '------------
            dHorzArray(3) = dHorzArray(2) + dFlip * vBottomWidth
            dVertArray(3) = dVertArray(2)
            oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.DitchOut.Code)
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(3)
            oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(1).Codes.TryAdd(Codes.Top.Code)
            oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(1).Codes.TryAdd(Codes.Ditch.Code)
            dHorzArray(4) = dHorzArray(3) + dFlip * vBackSlopeWidth
            dVertArray(4) = dVertArray(3) + vBackSlopeSlope * vBackSlopeWidth
            oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.HingeCut.Code)
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(4)
            oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(2).Codes.TryAdd(Codes.Top.Code)
            oLinkArray(2).Codes.TryAdd(Codes.Slope_Link.Code)
            '-----------
            If vPlaceMaterial = 0 Then
                If Math.Abs(vBackSlopeSlope) + 0.000001 > vSlopeLimit1 Then
                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vBackSlopeSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness1
                    End If
                    strMaterialName = vMaterialName1
                ElseIf Math.Abs(vBackSlopeSlope) + 0.000001 > vSlopeLimit2 Then
                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vBackSlopeSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness2
                    End If
                    strMaterialName = vMaterialName2
                ElseIf Math.Abs(vBackSlopeSlope) + 0.000001 > vSlopeLimit3 Then
                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vBackSlopeSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness3
                    End If
                    strMaterialName = vMaterialName3
                Else
                    dMaterialThick = -1.0#
                End If
                If dMaterialThick > 0.0# Then
                    oMaterialPt1 = corridorPoints.Add(oPointArray(3).Offset, oPointArray(3).Elevation - dMaterialThick, "")
                    oMaterialPt2 = corridorPoints.Add(oPointArray(4).Offset, oPointArray(4).Elevation - dMaterialThick, "")
                    oShapeLinkArray(0) = oLinkArray(2)
                    oLinkPointArray(0) = oPointArray(4)
                    oLinkPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oMaterialPt2
                    oLinkPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                    oLinkPointArray(0) = oMaterialPt1
                    oLinkPointArray(1) = oPointArray(3)
                    oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oShapes.Add(oShapeLinkArray, strMaterialName)
                Else
                    oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
                End If
            Else
                oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
            End If
            '------------
            Dim oTestPoint1 As New PointInMem
            Dim oTestPoint2 As New PointInMem
            oTestPoint1.Station = oOrigin.Station
            oTestPoint1.Offset = oPointArray(1).Offset + oOrigin.Offset
            oTestPoint1.Elevation = oPointArray(1).Elevation + oOrigin.Elevation

            oTestPoint2.Station = oOrigin.Station
            oTestPoint2.Offset = oPointArray(2).Offset + oOrigin.Offset
            oTestPoint2.Elevation = oPointArray(2).Elevation + oOrigin.Elevation

            Dim bSimpleCutCondition As Boolean = True

            'check whethere P1 or P2 are below the Rock surface
            If Not (oTargetRockSurfaceId = Nothing) Then
                If corridorState.IsAboveSurface(oTargetRockSurfaceId, oCurrentAlignmentId, oTestPoint1) And corridorState.IsAboveSurface(oTargetRockSurfaceId, oCurrentAlignmentId, oTestPoint2) Then
                    bSimpleCutCondition = True
                Else
                    bSimpleCutCondition = False
                End If 'If P1 and P2 are both above Rock Surface
            Else 'If Not (oTargetRockSurfaceId = Nothing)
                'RockSurface is not specified
                bSimpleCutCondition = True
            End If 'If Not (oTargetRockSurfaceId = Nothing)
            If bSimpleCutCondition Then
                '----------------------
                If vOmitDaylightLink = Utilities.IFalse Then
                    oTestPoint1.Station = oOrigin.Station
                    oTestPoint1.Offset = oPointArray(4).Offset + oOrigin.Offset
                    oTestPoint1.Elevation = oPointArray(4).Elevation + oOrigin.Elevation
                    Try
                        oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetEGSurfaceId, oCurrentAlignmentId, oTestPoint1, Not (vSide = Utilities.Left), vCutSlope)
                    Catch
                        oIntersectionPointWithSurface = Nothing
                    End Try

                    If Not oIntersectionPointWithSurface Is Nothing Then
                        oPointArray(5) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                        oPointArray(5).Codes.TryAdd(Codes.Daylight.Code)
                        oPointArray(5).Codes.TryAdd(Codes.DaylightCut.Code)
                        oLinkPointArray(0) = oPointArray(4)
                        oLinkPointArray(1) = oPointArray(5)
                        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                        oLinkArray(3).Codes.TryAdd(Codes.Top.Code)
                        oLinkArray(3).Codes.TryAdd(Codes.Daylight.Code)
                        oLinkArray(3).Codes.TryAdd(Codes.DaylightCut.Code)

                        If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                            If Math.Abs(vCutSlope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vCutSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Math.Abs(vCutSlope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vCutSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Math.Abs(vCutSlope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vCutSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
                                oMaterialPt1 = corridorPoints.Add(oPointArray(4).Offset, oPointArray(4).Elevation - dMaterialThick, "")
                                oMaterialPt2 = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation - dMaterialThick, "")
                                oShapeLinkArray(0) = oLinkArray(3)
                                oLinkPointArray(0) = oPointArray(5)
                                oLinkPointArray(1) = oMaterialPt2
                                oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                oLinkPointArray(0) = oMaterialPt2
                                oLinkPointArray(1) = oMaterialPt1
                                oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                oLinkPointArray(0) = oMaterialPt1
                                oLinkPointArray(1) = oPointArray(4)
                                oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                oShapes.Add(oShapeLinkArray, strMaterialName)
                            Else
                                oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
                            End If
                        Else
                            oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
                        End If
                    Else
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "EG Surface", "DaylightRockCut")
                        Exit Sub
                    End If
                End If 'If vOmitDaylightLink = Utilities.IFalse
                '----------------------
            Else 'If bSimpleCutCondition
                'not in SimpleCutCondition
                If vOmitDaylightLink = Utilities.IFalse Then
                    oTestPoint1.Station = oOrigin.Station
                    oTestPoint1.Offset = oPointArray(4).Offset + oOrigin.Offset
                    oTestPoint1.Elevation = oPointArray(4).Elevation + oOrigin.Elevation
                    ' consider the case in Ncc1.dwg, station 25.0, if P4 is above EG surface, we should not add remaining daylight links
                    If Not corridorState.IsAboveSurface(oTargetEGSurfaceId, oCurrentAlignmentId, oTestPoint1) Then
                        'Fix for DID1194098
                        Dim bContinueRockCut As Boolean = True
                        Dim bIntersectWithEG As Boolean = False
                        oTestPoint1.Station = oOrigin.Station
                        oTestPoint1.Offset = oPointArray(4).Offset + oOrigin.Offset
                        oTestPoint1.Elevation = oPointArray(4).Elevation + oOrigin.Elevation
                        Try
                            oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetRockSurfaceId, oCurrentAlignmentId, oTestPoint1, Not (vSide = Utilities.Left), vRockCut1Slope)
                        Catch
                            oIntersectionPointWithSurface = Nothing
                        End Try

                        If Not oIntersectionPointWithSurface Is Nothing Then
                            ' Joe, 24-FEB-2011, fix for defect #1359767
                            If ((oIntersectionPointWithSurface.Elevation - oOrigin.Elevation - oPointArray(4).Elevation) <= vRockCut1DepthLimit) Then
                                oPointArray(5) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                                bContinueRockCut = False
                            Else
                                dVertArray(5) = oPointArray(4).Elevation + vRockCut1DepthLimit
                                dHorzArray(5) = oPointArray(4).Offset + dFlip * vRockCut1DepthLimit / vRockCut1Slope
                                oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")
                                bContinueRockCut = True
                            End If

                        Else
                            'for special case as in Ncc1.dwg, station 0, we should also check whether it intersects with EG
                            oTestPoint1.Station = oOrigin.Station
                            oTestPoint1.Offset = oPointArray(4).Offset + oOrigin.Offset
                            oTestPoint1.Elevation = oPointArray(4).Elevation + oOrigin.Elevation
                            Try
                                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetEGSurfaceId, oCurrentAlignmentId, oTestPoint1, Not (vSide = Utilities.Left), vRockCut1Slope)
                            Catch
                                oIntersectionPointWithSurface = Nothing
                            End Try

                            If Not oIntersectionPointWithSurface Is Nothing Then
                                bContinueRockCut = False
                                bIntersectWithEG = True
                                oPointArray(5) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                            Else
                                dHorzArray(5) = dHorzArray(4) + dFlip * vRockCut1DepthLimit / vRockCut1Slope
                                dVertArray(5) = dVertArray(4) + vRockCut1DepthLimit
                                oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")
                            End If
                        End If
                        oPointArray(5).Codes.TryAdd(Codes.Daylight.Code)
                        oPointArray(5).Codes.TryAdd(Codes.DaylightCut.Code)
                        oLinkPointArray(0) = oPointArray(4)
                        oLinkPointArray(1) = oPointArray(5)
                        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                        oLinkArray(3).Codes.TryAdd(Codes.Top.Code)
                        oLinkArray(3).Codes.TryAdd(Codes.Daylight.Code)
                        oLinkArray(3).Codes.TryAdd(Codes.DaylightCut.Code)
                        '-----------------

                        If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                            If Math.Abs(vRockCut1Slope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vRockCut1Slope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Math.Abs(vRockCut1Slope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vRockCut1Slope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Math.Abs(vRockCut1Slope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vRockCut1Slope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
                                oMaterialPt1 = corridorPoints.Add(oPointArray(4).Offset, oPointArray(4).Elevation - dMaterialThick, "")
                                oMaterialPt2 = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation - dMaterialThick, "")
                                oShapeLinkArray(0) = oLinkArray(3)
                                oLinkPointArray(0) = oPointArray(5)
                                oLinkPointArray(1) = oMaterialPt2
                                oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                oLinkPointArray(0) = oMaterialPt2
                                oLinkPointArray(1) = oMaterialPt1
                                oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                oLinkPointArray(0) = oMaterialPt1
                                oLinkPointArray(1) = oPointArray(4)
                                oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                oShapes.Add(oShapeLinkArray, strMaterialName)
                            Else
                                oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
                            End If
                        Else
                            oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
                        End If
                        '------------------
                        '-------------------------
                        If bContinueRockCut Then
                            oTestPoint1.Station = oOrigin.Station
                            oTestPoint1.Offset = oPointArray(5).Offset + oOrigin.Offset
                            oTestPoint1.Elevation = oPointArray(5).Elevation + oOrigin.Elevation
                            Try
                                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetRockSurfaceId, oCurrentAlignmentId, oTestPoint1, Not (vSide = Utilities.Left), vRockCut2Slope)
                            Catch
                                oIntersectionPointWithSurface = Nothing
                            End Try

                            If Not oIntersectionPointWithSurface Is Nothing Then
                                oPointArray(6) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                                oPointArray(6).Codes.TryAdd(Codes.Daylight.Code)
                                oPointArray(6).Codes.TryAdd(Codes.DaylightCut.Code)
                                oLinkPointArray(0) = oPointArray(5)
                                oLinkPointArray(1) = oPointArray(6)
                                oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
                                oLinkArray(4).Codes.TryAdd(Codes.Top.Code)
                                oLinkArray(4).Codes.TryAdd(Codes.Daylight.Code)
                                oLinkArray(4).Codes.TryAdd(Codes.DaylightFill.Code)

                                If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                                    If Math.Abs(vRockCut2Slope) + 0.000001 > vSlopeLimit1 Then
                                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vRockCut2Slope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness1
                                        End If
                                        strMaterialName = vMaterialName1
                                    ElseIf Math.Abs(vRockCut2Slope) + 0.000001 > vSlopeLimit2 Then
                                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vRockCut2Slope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness2
                                        End If
                                        strMaterialName = vMaterialName2
                                    ElseIf Math.Abs(vRockCut2Slope) + 0.000001 > vSlopeLimit3 Then
                                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vRockCut2Slope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness3
                                        End If
                                        strMaterialName = vMaterialName3
                                    Else
                                        dMaterialThick = -1.0#
                                    End If
                                    If dMaterialThick > 0.0# Then
                                        oMaterialPt1 = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation - dMaterialThick, "")
                                        oMaterialPt2 = corridorPoints.Add(oPointArray(6).Offset, oPointArray(6).Elevation - dMaterialThick, "")
                                        oShapeLinkArray(0) = oLinkArray(4)
                                        oLinkPointArray(0) = oPointArray(6)
                                        oLinkPointArray(1) = oMaterialPt2
                                        oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                        oLinkPointArray(0) = oMaterialPt2
                                        oLinkPointArray(1) = oMaterialPt1
                                        oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                        oLinkPointArray(0) = oMaterialPt1
                                        oLinkPointArray(1) = oPointArray(5)
                                        oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                        oShapes.Add(oShapeLinkArray, strMaterialName)
                                    Else
                                        oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                                    End If
                                Else
                                    oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                                End If
                            Else
                                'for special case as in Ncc1.dwg, station 0, we should also check whether it intersects with EG
                                oTestPoint1.Station = oOrigin.Station
                                oTestPoint1.Offset = oPointArray(5).Offset + oOrigin.Offset
                                oTestPoint1.Elevation = oPointArray(5).Elevation + oOrigin.Elevation
                                Try
                                    oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetEGSurfaceId, oCurrentAlignmentId, oTestPoint1, Not (vSide = Utilities.Left), vRockCut2Slope)
                                Catch
                                    oIntersectionPointWithSurface = Nothing
                                End Try

                                If Not oIntersectionPointWithSurface Is Nothing Then
                                    bIntersectWithEG = True
                                    oPointArray(6) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                                    oPointArray(6).Codes.TryAdd(Codes.Daylight.Code)
                                    oPointArray(6).Codes.TryAdd(Codes.DaylightCut.Code)
                                Else
                                    ' for this case, I think we should consider it as above rock cut case
                                    oPointArray(6) = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation, "")
                                    oPointArray(6).Codes.TryAdd(Codes.Daylight.Code)
                                    oPointArray(6).Codes.TryAdd(Codes.DaylightCut.Code)
                                End If
                            End If
                        Else
                            ' for this case, we think P6 and P5 are the same point
                            oPointArray(6) = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation, "")
                            oPointArray(6).Codes.TryAdd(Codes.Daylight.Code)
                            oPointArray(6).Codes.TryAdd(Codes.DaylightCut.Code)
                        End If
                        If Not bIntersectWithEG Then
                            'Forward on the Rock surface, TBC
                            Dim oStartPtOnSurface As New PointInMem
                            Dim oEndPtOnSurface As New PointInMem

                            oStartPtOnSurface.Elevation = oPointArray(6).Elevation + oOrigin.Elevation
                            oStartPtOnSurface.Offset = oPointArray(6).Offset + oOrigin.Offset
                            oStartPtOnSurface.Station = oOrigin.Station

                            oEndPtOnSurface.Station = corridorState.CurrentStation
                            oEndPtOnSurface.Offset = oPointArray(6).Offset + dFlip * vEGStrippingWidth + oOrigin.Offset
                            Dim dTempElevation As Double
                            Utilities.CalcElevationOnSurface(oTargetRockSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oEndPtOnSurface.Offset, dTempElevation)
                            oEndPtOnSurface.Elevation = dTempElevation

                            '----------------

                            Dim oSampledSectionLinks As SampledSectionLinkCollection
                            oSampledSectionLinks = corridorState.SampleSection(oTargetRockSurfaceId, oCurrentAlignmentId, oStartPtOnSurface, oEndPtOnSurface)
                            Dim oSectionLink As SampledSectionLink

                            '--------------------
                            Dim iLinksOnSurface As Integer
                            iLinksOnSurface = 0
                            For Each oSectionLink In oSampledSectionLinks
                                iLinksOnSurface = iLinksOnSurface + 1
                            Next
                            If iLinksOnSurface < 1 Then
                                Utilities.RecordError(corridorState, CorridorError.ElevationAtStationNotFound, "TargetRockSurface", "DaylightRockCut")
                            End If

                            ' Dynamically allocated array for the points on existing surface below strippingDepth
                            Dim dHorzDynArray() As Double
                            Dim dVertDynArray() As Double
                            ReDim dHorzDynArray(0 To iLinksOnSurface - 1)
                            ReDim dVertDynArray(0 To iLinksOnSurface - 1)
                            ' the last point is set equal to oRealPt2
                            Dim iIndex As Integer
                            iIndex = 0
                            For Each oSectionLink In oSampledSectionLinks
                                dHorzDynArray(iIndex) = oSectionLink.StartPointOffset - oOrigin.Offset
                                dVertDynArray(iIndex) = oSectionLink.StartPointElevation - oOrigin.Elevation
                                iIndex = iIndex + 1
                            Next
                            Dim oTempLink As Link
                            For iIndex = 0 To iLinksOnSurface - 1
                                oLinkPointArray(0) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), "")
                                oLinkPointArray(0).Codes.TryAdd(Codes.Daylight.Code)
                                oLinkPointArray(0).Codes.TryAdd(Codes.DaylightCut.Code)
                                If iIndex < iLinksOnSurface - 1 Then
                                    oLinkPointArray(1) = corridorPoints.Add(dHorzDynArray(iIndex + 1), dVertDynArray(iIndex + 1), "")
                                Else
                                    oLinkPointArray(1) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, "")
                                    oPointArray(7) = oLinkPointArray(1)
                                End If
                                oLinkPointArray(1).Codes.TryAdd(Codes.Daylight.Code)
                                oLinkPointArray(1).Codes.TryAdd(Codes.DaylightCut.Code)
                                oTempLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                                oTempLink.Codes.TryAdd(Codes.Daylight.Code)
                                oTempLink.Codes.TryAdd(Codes.DaylightCut.Code)
                                'check whether need to place lined material
                                '----------------------------
                                'first calculate the link slope
                                Dim dLinkSlope = (oLinkPointArray(1).Elevation - oLinkPointArray(0).Elevation) / (oLinkPointArray(1).Offset - oLinkPointArray(0).Offset)
                                If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                                    If Math.Abs(dLinkSlope) + 0.000001 > vSlopeLimit1 Then
                                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dLinkSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness1
                                        End If
                                        strMaterialName = vMaterialName1
                                    ElseIf Math.Abs(dLinkSlope) + 0.000001 > vSlopeLimit2 Then
                                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dLinkSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness2
                                        End If
                                        strMaterialName = vMaterialName2
                                    ElseIf Math.Abs(dLinkSlope) + 0.000001 > vSlopeLimit3 Then
                                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dLinkSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness3
                                        End If
                                        strMaterialName = vMaterialName3
                                    Else
                                        dMaterialThick = -1.0#
                                    End If
                                    If dMaterialThick > 0.0# Then
                                        Dim oLinkStartPoint As IPoint = oLinkPointArray(0)
                                        Dim oLinkEndPoint As IPoint = oLinkPointArray(1)
                                        oMaterialPt1 = corridorPoints.Add(oLinkStartPoint.Offset, oLinkStartPoint.Elevation - dMaterialThick, "")
                                        oMaterialPt2 = corridorPoints.Add(oLinkEndPoint.Offset, oLinkEndPoint.Elevation - dMaterialThick, "")
                                        oShapeLinkArray(0) = oTempLink
                                        oLinkPointArray(0) = oLinkEndPoint
                                        oLinkPointArray(1) = oMaterialPt2
                                        oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                        oLinkPointArray(0) = oMaterialPt2
                                        oLinkPointArray(1) = oMaterialPt1
                                        oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                        oLinkPointArray(0) = oMaterialPt1
                                        oLinkPointArray(1) = oLinkStartPoint
                                        oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                        oShapes.Add(oShapeLinkArray, strMaterialName)
                                    Else
                                        oTempLink.Codes.TryAdd(Codes.Datum.Code)
                                    End If
                                Else
                                    oTempLink.Codes.TryAdd(Codes.Datum.Code)
                                End If
                                '----------------------------
                            Next iIndex
                            '----------------
                            'add the last daylight link
                            '------------------
                            Try
                                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetEGSurfaceId, oCurrentAlignmentId, oEndPtOnSurface, Not (vSide = Utilities.Left), vDaylightLinkSlope)
                            Catch
                                oIntersectionPointWithSurface = Nothing
                            End Try

                            If Not oIntersectionPointWithSurface Is Nothing Then
                                oPointArray(8) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                                oPointArray(8).Codes.TryAdd(Codes.Daylight.Code)
                                oPointArray(8).Codes.TryAdd(Codes.DaylightCut.Code)
                                oLinkPointArray(0) = oPointArray(7)
                                oLinkPointArray(1) = oPointArray(8)
                                oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")
                                oLinkArray(5).Codes.TryAdd(Codes.Top.Code)
                                oLinkArray(5).Codes.TryAdd(Codes.Daylight.Code)
                                oLinkArray(5).Codes.TryAdd(Codes.DaylightCut.Code)

                                If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                                    If Math.Abs(vDaylightLinkSlope) + 0.000001 > vSlopeLimit1 Then
                                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vDaylightLinkSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness1
                                        End If
                                        strMaterialName = vMaterialName1
                                    ElseIf Math.Abs(vDaylightLinkSlope) + 0.000001 > vSlopeLimit2 Then
                                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vDaylightLinkSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness2
                                        End If
                                        strMaterialName = vMaterialName2
                                    ElseIf Math.Abs(vDaylightLinkSlope) + 0.000001 > vSlopeLimit3 Then
                                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vDaylightLinkSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness3
                                        End If
                                        strMaterialName = vMaterialName3
                                    Else
                                        dMaterialThick = -1.0#
                                    End If
                                    If dMaterialThick > 0.0# Then
                                        oMaterialPt1 = corridorPoints.Add(oPointArray(7).Offset, oPointArray(7).Elevation - dMaterialThick, "")
                                        oMaterialPt2 = corridorPoints.Add(oPointArray(8).Offset, oPointArray(8).Elevation - dMaterialThick, "")
                                        oShapeLinkArray(0) = oLinkArray(5)
                                        oLinkPointArray(0) = oPointArray(8)
                                        oLinkPointArray(1) = oMaterialPt2
                                        oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                        oLinkPointArray(0) = oMaterialPt2
                                        oLinkPointArray(1) = oMaterialPt1
                                        oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                        oLinkPointArray(0) = oMaterialPt1
                                        oLinkPointArray(1) = oPointArray(7)
                                        oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                        oShapes.Add(oShapeLinkArray, strMaterialName)
                                    Else
                                        oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
                                    End If
                                Else
                                    oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
                                End If
                            Else
                                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "EG Surface", "DaylightRockCut")
                                Exit Sub
                            End If
                        End If
                        '------------------
                    End If

                End If 'If vOmitDaylightLink = Utilities.IFalse
                '-------------------------
            End If 'If bSimpleCutCondition
            '--------------------
        End If 'If bFillSituation
        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsLong.Add("OmitDaylightLink", vOmitDaylightLink)
        oParamsDouble.Add("CutSlope", vCutSlope)
        oParamsDouble.Add("FillSlope", vFillSlope)
        oParamsDouble.Add("ForeSlopeSlope", vForeSlopeSlope)
        oParamsDouble.Add("DitchDepth", vDitchDepth)
        oParamsDouble.Add("BottomWidth", vBottomWidth)
        oParamsDouble.Add("BackSlopeSlope", vBackSlopeSlope)
        oParamsDouble.Add("BackSlopeWidth", vBackSlopeWidth)
        oParamsDouble.Add("RockCut1DepthLimit", vRockCut1DepthLimit)
        oParamsDouble.Add("RockCut1Slope", vRockCut1Slope)
        oParamsDouble.Add("RockCut2Slope", vRockCut2Slope)
        oParamsDouble.Add("EGStrippingWidth", vEGStrippingWidth)
        oParamsDouble.Add("DaylightLinkSlope", vDaylightLinkSlope)
        oParamsLong.Add("PlaceMaterial", vPlaceMaterial)
        oParamsDouble.Add("MaterialThickness1", vMaterialThickness1)
        oParamsDouble.Add("MaterialThickness2", vMaterialThickness2)
        oParamsDouble.Add("MaterialThickness3", vMaterialThickness3)
        oParamsString.Add("MaterialName1", vMaterialName1)
        oParamsString.Add("MaterialName2", vMaterialName2)
        oParamsString.Add("MaterialName3", vMaterialName3)
        oParamsDouble.Add("SlopeLimit1", vSlopeLimit1)
        oParamsDouble.Add("SlopeLimit2", vSlopeLimit2)
        oParamsDouble.Add("SlopeLimit3", vSlopeLimit3)

    End Sub
End Class

