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

Public Class Overlay_Mill_Level_Crown
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: Overlay_Mill_Level_Crown
    '
    '   Description: The Overlay_Mill_Level_Crown subassembly is used to add an overlay
    '                layer on an existing uncrowned corridor or ramp, with leveling
    '                layer added As required.
    '
    ' Logical Names: Name                    Type           Optional   Default value    Description
    '                ------------------------------------------------------------------------
    '                TargetHA_Crown          Alignment      yes        none             Name of the alignment defining the offset of the crown point at each station along the corridor
    '                TargetHA_LeftOEOL       Alignment      yes        none             Name of the alignment defining the offset of the left outside edge of lane at each station along the corridor
    '                TargetHA_RightOEOL      Alignment      yes        none             Name of the alignment defining the offset of the right outside edge of lane at each station along the corridor
    '                TargetDTM               Surface        no         none             The existing road surface
    '                TargetHA_LeftIEOEL      Alignment      yes        none             Name of the alignment defining the offset of the inside edge of left existing lane at each station along the corridor
    '                TargetHA_LeftOEOEL      Alignment      yes        none             Name of the alignment defining the offset of the outside edge of left existing lane at each station along the corridor
    '                TargetHA_RightIEOEL     Alignment      yes        none             Name of the alignment defining the offset of the inside edge of right existing lane at each station along the corridor
    '                TargetHA_RightOEOEL     Alignment      yes        none             Name of the alignment defining the offset of the outside edge of right existing lane at each station along the corridor

    '    Parameters: Name                          Type     Optional   Default Value    Description
    '                -------------------------------------------------------------------------
    '                OverlayDepth                  double   no        0.3              The thickness of the overlay layer
    '                LeftOverlaySlopeOptions       long     no        3                Specifies for the left overlay layer(a) User Defined With Flapping (b) Match slope (c) Outside  lane superelevation (d) User Defined Without Flapping
    '                RightOverlaySlopeOptions      long     no        3                Specifies for the right overlay layer(a) User Defined With Flapping (b) Match slope (c) Outside  lane superelevation (d) User Defined Without Flapping
    '                LeftDefaultSlope              double   no        -0.02            Specifies user defined slope of left lane
    '                RightDefaultSlope             double   no        -0.02            Specifies user defined slope of right lane
    '                CrownOffset                   double   no        0.0              Offset of the crown point
    '                LeftLaneWidth                 double   no        12.0             Width of left lane
    '                RightLaneWidth                double   no        12.0             Width of right lane
    '                DesignLaneWidthSameAsExisting long     no        Yes              Specifies design lane width same as existing lane width
    '                LeftInsideEdgeOfExistingLane  double   yes       0.0              Offset of the inside edge of left existing lane
    '                LeftOutsideEdgeOfExistingLane double   yes       12.0             Offset of the outside edge of left existing lane
    '                RightInsideEdgeOfExistingLane double   yes       0.0              Offset of the inside edge of right existing lane
    '                RightOutsideEdgeOfExistingLane double  yes       12.0             Offset of the outside edge of right existing lane
    '                UseProfileOptions             long     no        0                Specifies the elevation (a) Minimum Level Depth (b) Use Profile (c) Ping to previous
    '                LeftMinLevelDepth             double   yes       0.6              The minimum vertical depth of leveling of left lane
    '                RightMinLevelDepth            double   yes       0.6              The minimum vertical depth of leveling of right lane
    '                LeftMinMillDepth              double   no        0.3              The minimum mill depth between the existing surface and the bottom of the left overlay layer
    '                RightMinMillDepth             double   no        0.3              The minimum mill depth between the existing surface and the bottom of the right overlay layer
    '                LeftSlopeTolerance            double   no        0.005            The value that the left Overlay Slope is allowed vary from its design value
    '                RightSlopeTolerance           double   no        0.005            The value that the right Overlay Slope is allowed vary from its design value
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const OverlaySlopeOptionsDefault = 3
    Private Const SlopeDefault = -0.02
    Private Const CrownOffset = 0.0#
    Private Const LaneWidth = 12.0#
    Private Const UseProfileOptionsDefault = 1
    Private Const UseEdgeOfExistingLaneDefault = 0
    Private Const MinLevelDepthDefault = 0.6
    Private Const MinMillDepthDefault = 0.3
    Private Const OverlayDepthDefault = 0.3
    Private Const SlopeToleranceDefault = 0.005
    Private Const EGSlope = -0.02

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler


        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '----------------------------------------------------------------------------
        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "12765"

        oParamLong = oParamsLong.Add("TargetHA_Crown", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12766"

        oParamLong = oParamsLong.Add("TargetHA_LeftOEOL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12767"

        oParamLong = oParamsLong.Add("TargetHA_RightOEOL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12768"

        oParamLong = oParamsLong.Add("TargetHA_LeftIEOEL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "14019"

        oParamLong = oParamsLong.Add("TargetHA_LeftOEOEL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "14020"

        oParamLong = oParamsLong.Add("TargetHA_RightIEOEL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "14021"

        oParamLong = oParamsLong.Add("TargetHA_RightOEOEL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "14022"
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler


        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '----------------------------------------------------------------------------
        ' Add the input parameters we use in this script
        oParamsDouble.Add("OverlayDepth", OverlayDepthDefault)
        oParamsLong.Add("LeftOverlaySlopeOptions", OverlaySlopeOptionsDefault)
        oParamsLong.Add("RightOverlaySlopeOptions", OverlaySlopeOptionsDefault)
        oParamsDouble.Add("LeftDefaultSlope", SlopeDefault)
        oParamsDouble.Add("RightDefaultSlope", SlopeDefault)
        oParamsDouble.Add("CrownOffset", CrownOffset)
        oParamsDouble.Add("LeftLaneWidth", LaneWidth)
        oParamsDouble.Add("RightLaneWidth", LaneWidth)
        oParamsLong.Add("DesignLaneWidthSameAsExisting", UseEdgeOfExistingLaneDefault)
        oParamsDouble.Add("LeftInsideEdgeOfExistingLane", CrownOffset)
        oParamsDouble.Add("LeftOutsideEdgeOfExistingLane", LaneWidth)
        oParamsDouble.Add("RightInsideEdgeOfExistingLane", CrownOffset)
        oParamsDouble.Add("RightOutsideEdgeOfExistingLane", LaneWidth)
        oParamsLong.Add("UseProfileOptions", UseProfileOptionsDefault)
        oParamsDouble.Add("LeftMinLevelDepth", MinLevelDepthDefault)
        oParamsDouble.Add("RightMinLevelDepth", MinLevelDepthDefault)
        oParamsDouble.Add("LeftMinMillDepth", MinMillDepthDefault)
        oParamsDouble.Add("RightMinMillDepth", MinMillDepthDefault)
        oParamsDouble.Add("LeftSlopeTolerance", SlopeToleranceDefault)
        oParamsDouble.Add("RightSlopeTolerance", SlopeToleranceDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler


        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '----------------------------------------------------------------------------
        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Left Corrected Cross Slope", SlopeDefault)
        oParam.DisplayName = "12763"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right Corrected Cross Slope", SlopeDefault)
        oParam.DisplayName = "12764"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Left EG Slope", EGSlope)
        oParam.DisplayName = "12769"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right EG Slope", EGSlope)
        oParam.DisplayName = "12770"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Left Outside Edge of Lane Offset", LaneWidth - CrownOffset)
        oParam.DisplayName = "14027"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right Outside Edge of Lane Offset", CrownOffset + LaneWidth)
        oParam.DisplayName = "14028"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the Overlay_Level_Crown
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim dCrownOffset As Double
        Dim dCrownElevation As Double
        Try
            dCrownOffset = oParamsDouble.Value("CrownOffset")
        Catch
            dCrownOffset = CrownOffset
        End Try

        Dim dLeftLaneWidth As Double
        Try
            dLeftLaneWidth = oParamsDouble.Value("LeftLaneWidth")
        Catch
            dLeftLaneWidth = LaneWidth
        End Try

        If dLeftLaneWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Left Lane Width should be greater than zero", "Overlay_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim dRightLaneWidth As Double
        Try
            dRightLaneWidth = oParamsDouble.Value("RightLaneWidth")
        Catch
            dRightLaneWidth = LaneWidth
        End Try

        If dRightLaneWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Right Lane Width should be greater than zero", "Overlay_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim dLeftOEOLOffset As Double
        dLeftOEOLOffset = dCrownOffset - dLeftLaneWidth
        Dim dRightOEOLOffset As Double
        dRightOEOLOffset = dCrownOffset + dRightLaneWidth

        Dim vUseEdgeOfExistingLane As Double
        Try
            vUseEdgeOfExistingLane = oParamsLong.Value("DesignLaneWidthSameAsExisting")
        Catch
            vUseEdgeOfExistingLane = UseEdgeOfExistingLaneDefault
        End Try

        Dim dLeftInsideEdgeOfExistingLane As Double
        Try
            dLeftInsideEdgeOfExistingLane = oParamsDouble.Value("LeftInsideEdgeOfExistingLane")
        Catch
            dLeftInsideEdgeOfExistingLane = CrownOffset
        End Try

        Dim dLeftOutsideEdgeOfExistingLane As Double
        Try
            dLeftOutsideEdgeOfExistingLane = oParamsDouble.Value("LeftOutsideEdgeOfExistingLane")
        Catch
            dLeftOutsideEdgeOfExistingLane = CrownOffset + LaneWidth
        End Try

        Dim dRightInsideEdgeOfExistingLane As Double
        Try
            dRightInsideEdgeOfExistingLane = oParamsDouble.Value("RightInsideEdgeOfExistingLane")
        Catch
            dRightInsideEdgeOfExistingLane = CrownOffset
        End Try

        Dim dRightOutsideEdgeOfExistingLane As Double
        Try
            dRightOutsideEdgeOfExistingLane = oParamsDouble.Value("RightOutsideEdgeOfExistingLane")
        Catch
            dRightOutsideEdgeOfExistingLane = CrownOffset + LaneWidth
        End Try

        Dim dLeftDefaultSlope As Double
        Try
            dLeftDefaultSlope = oParamsDouble.Value("LeftDefaultSlope")
        Catch
            dLeftDefaultSlope = SlopeDefault
        End Try

        If (dLeftDefaultSlope >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Left Ideal Cross Slope is too large. Please select a value less than 1000000:1.", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        Dim dRightDefaultSlope As Double
        Try
            dRightDefaultSlope = oParamsDouble.Value("RightDefaultSlope")
        Catch
            dRightDefaultSlope = SlopeDefault
        End Try

        If (dRightDefaultSlope >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Right Ideal Cross Slope is too large. Please select a value less than 1000000:1.", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        Dim dOverlayDepth As Double
        Try
            dOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            dOverlayDepth = OverlayDepthDefault
        End Try

        If dOverlayDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Overlay Depth should be greater than zero", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        Dim dLeftMinLevelDepth As Double
        Try
            dLeftMinLevelDepth = oParamsDouble.Value("LeftMinLevelDepth")
        Catch
            dLeftMinLevelDepth = MinLevelDepthDefault
        End Try

        If dLeftMinLevelDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Left Minimum Level Depth should be greater than or equal to zero", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        Dim dRightMinLevelDepth As Double
        Try
            dRightMinLevelDepth = oParamsDouble.Value("RightMinLevelDepth")
        Catch
            dRightMinLevelDepth = MinLevelDepthDefault
        End Try

        If dRightMinLevelDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Right Minimum Level Depth should be greater than or equal to zero", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        Dim dLeftMinMillDepth As Double
        Try
            dLeftMinMillDepth = oParamsDouble.Value("LeftMinMillDepth")
        Catch
            dLeftMinMillDepth = MinMillDepthDefault
        End Try

        If dLeftMinMillDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Left Minimum Mill Depth should be greater than or equal to zero", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        Dim dRightMinMillDepth As Double
        Try
            dRightMinMillDepth = oParamsDouble.Value("RightMinMillDepth")
        Catch
            dRightMinMillDepth = MinMillDepthDefault
        End Try

        If dRightMinMillDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Right Minimum Mill Depth should be greater than or equal to zero", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        Dim vUseProfileOptions As Long
        Try
            vUseProfileOptions = oParamsLong.Value("UseProfileOptions")
        Catch
            vUseProfileOptions = UseProfileOptionsDefault
        End Try

        Dim vLeftOverlaySlopeOption As Long
        Try
            vLeftOverlaySlopeOption = oParamsLong.Value("LeftOverlaySlopeOptions")
        Catch
            vLeftOverlaySlopeOption = OverlaySlopeOptionsDefault
        End Try

        Dim vRightOverlaySlopeOption As Long
        Try
            vRightOverlaySlopeOption = oParamsLong.Value("RightOverlaySlopeOptions")
        Catch
            vRightOverlaySlopeOption = OverlaySlopeOptionsDefault
        End Try

        Dim dLeftSlopeTolerance As Double
        Try
            dLeftSlopeTolerance = oParamsDouble.Value("LeftSlopeTolerance")
        Catch
            dLeftSlopeTolerance = SlopeToleranceDefault
        End Try

        If (dLeftSlopeTolerance < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Left Slope Tolerance should be greater than or equal to zero", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        If (dLeftSlopeTolerance >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Left Slope Tolerance is too large", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        Dim dRightSlopeTolerance As Double
        Try
            dRightSlopeTolerance = oParamsDouble.Value("RightSlopeTolerance")
        Catch
            dRightSlopeTolerance = SlopeToleranceDefault
        End Try

        If (dRightSlopeTolerance < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Right Slope Tolerance should be greater than or equal to zero", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        If (dRightSlopeTolerance >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Right Slope Tolerance is too large", "Overlay_Mill_Level_Crown")
            Exit Sub
        End If

        Dim dHorzArray(0 To 12) As Double
        Dim dVertArray(0 To 12) As Double
        Dim ptArr() As PointInMem ' save all point along surface
        Dim oOrigin As New PointInMem ' declare the origin point for write it back into input parameters

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim dLeftDesignSlope As Double
        Dim dRightDesignSlope As Double
        Dim dLeftExistSlope As Double
        Dim dRightExistSlope As Double

        Dim leftControlPoint As New PointInMem
        Dim rightControlPoint As New PointInMem
        Dim bControlPtOnLeft As Boolean = True
        Dim dLeftClearance As Double = dLeftMinMillDepth
        Dim dRightClearance As Double = dRightMinMillDepth
        'In layout mode, don't compute dLeftDesignSlope and dRightDesignSlope
        If (corridorState.Mode = CorridorMode.Layout) Then
            'in layout model,using default leftdesignslope and rightdesignslope
            dLeftDesignSlope = dLeftDefaultSlope
            dRightDesignSlope = dRightDefaultSlope

            dHorzArray(1) = dCrownOffset
            dHorzArray(4) = dHorzArray(1)
            dHorzArray(10) = dHorzArray(1)
            dHorzArray(7) = dHorzArray(1)

            dHorzArray(2) = dLeftOEOLOffset
            dHorzArray(5) = dHorzArray(2)
            dHorzArray(11) = dHorzArray(2)
            dHorzArray(8) = dHorzArray(2)

            dHorzArray(3) = dRightOEOLOffset
            dHorzArray(6) = dHorzArray(3)
            dHorzArray(12) = dHorzArray(3)
            dHorzArray(9) = dHorzArray(3)

            dVertArray(1) = 0.0#
            dVertArray(4) = dVertArray(1) - dOverlayDepth
            dVertArray(7) = dVertArray(4) - (dLeftMinLevelDepth + dRightMinLevelDepth) / 2
            dVertArray(10) = dVertArray(7) + (dLeftMinMillDepth + dRightMinMillDepth) / 2

            dVertArray(2) = dVertArray(1) + dLeftDesignSlope * Abs(dHorzArray(2) - dHorzArray(1))
            dVertArray(5) = dVertArray(2) - dOverlayDepth
            dVertArray(8) = dVertArray(5) - (dLeftMinLevelDepth + dRightMinLevelDepth) / 2
            dVertArray(11) = dVertArray(8) + (dLeftMinMillDepth + dRightMinMillDepth) / 2

            dVertArray(3) = dVertArray(1) + dRightDesignSlope * Abs(dHorzArray(3) - dHorzArray(1))
            dVertArray(6) = dVertArray(3) - dOverlayDepth
            dVertArray(9) = dVertArray(6) - (dLeftMinLevelDepth + dRightMinLevelDepth) / 2
            dVertArray(12) = dVertArray(9) + (dLeftMinMillDepth + dRightMinMillDepth) / 2

            ReDim ptArr(0 To 2)

            ptArr(0) = New PointInMem
            ptArr(0).Offset = dHorzArray(11)
            ptArr(0).Elevation = dVertArray(11)
            ptArr(1) = New PointInMem
            ptArr(1).Offset = dHorzArray(10)
            ptArr(1).Elevation = dVertArray(10)
            ptArr(2) = New PointInMem
            ptArr(2).Offset = dHorzArray(12)
            ptArr(2).Elevation = dVertArray(12)
        Else
            ' Corridor mode
            'Calculate the existing slope

            '----------------------------------------------------------------------------
            ' Get surface we'll be Mill or Level with
            '*********************************************************
            'On Error Resume Next
            Dim oSurfaceId As ObjectId

            Try
                oSurfaceId = corridorState.ParamsSurface.Value("TargetDTM")
            Catch
                oSurfaceId = Nothing
            End Try

            If oSurfaceId = Nothing Then
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Target Surface", "Overlay_Mill_Level_Crown")
                Exit Sub
            End If

            Dim oCrownOffsetTarget As WidthOffsetTarget
            Try
                oCrownOffsetTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_Crown")
            Catch
                oCrownOffsetTarget = Nothing
            End Try

            Dim oLeftWidthTarget As WidthOffsetTarget
            Try
                oLeftWidthTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_LeftOEOL")
            Catch
                oLeftWidthTarget = Nothing
            End Try

            Dim oRightWidthTarget As WidthOffsetTarget
            Try
                oRightWidthTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_RightOEOL")
            Catch
                oRightWidthTarget = Nothing
            End Try

            Dim oLeftInsideEdgeOfExistingLaneTarget As WidthOffsetTarget
            Try
                oLeftInsideEdgeOfExistingLaneTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_LeftIEOEL")
            Catch
                oLeftInsideEdgeOfExistingLaneTarget = Nothing
            End Try

            Dim oLeftOutsideEdgeOfExistingLaneTarget As WidthOffsetTarget
            Try
                oLeftOutsideEdgeOfExistingLaneTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_LeftOEOEL")
            Catch
                oLeftOutsideEdgeOfExistingLaneTarget = Nothing
            End Try

            Dim oRightInsideEdgeOfExistingLaneTarget As WidthOffsetTarget
            Try
                oRightInsideEdgeOfExistingLaneTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_RightIEOEL")
            Catch
                oRightInsideEdgeOfExistingLaneTarget = Nothing
            End Try

            Dim oRightOutsideEdgeOfExistingLaneTarget As WidthOffsetTarget
            Try
                oRightOutsideEdgeOfExistingLaneTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_RightOEOEL")
            Catch
                oRightOutsideEdgeOfExistingLaneTarget = Nothing
            End Try

            Dim oAlignment As Alignment
            Dim oAlignmentId As ObjectId
            Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

            Dim dXOnTarget As Double
            Dim dYOnTarget As Double
            If Not oCrownOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oCrownOffsetTarget, dCrownOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Crown Offset Target", "Overlay_Mill_Level_Crown")
                End If
            End If

            If oLeftWidthTarget Is Nothing Then
                dLeftOEOLOffset = dCrownOffset - dLeftLaneWidth
            Else
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftWidthTarget, dLeftOEOLOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Lane Width Target", "Overlay_Mill_Level_Crown")
                End If
            End If

            If (dCrownOffset - dLeftOEOLOffset < 0.00001) Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Left Lane Width", "Overlay_Mill_Level_Crown")
                Exit Sub
            End If

            If oRightWidthTarget Is Nothing Then
                dRightOEOLOffset = dCrownOffset + dRightLaneWidth
            Else
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightWidthTarget, dRightOEOLOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Lane Width Target", "Overlay_Mill_Level_Crown")
                End If
            End If

            If (dRightOEOLOffset - dCrownOffset < 0.00001) Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Right Lane Width", "Overlay_Mill_Level_Crown")
                Exit Sub
            End If

            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dCrownOffset, dCrownElevation)
            Dim dLeftOEOLElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLeftOEOLOffset, dLeftOEOLElevation)
            Dim dRightOEOLElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRightOEOLOffset, dRightOEOLElevation)

            Dim dLeftInsideSamplePtOffset As Double
            dLeftInsideSamplePtOffset = dCrownOffset
            If vUseEdgeOfExistingLane = 1 Then 'No
                dLeftInsideSamplePtOffset = -dLeftInsideEdgeOfExistingLane
                If Not oLeftInsideEdgeOfExistingLaneTarget Is Nothing Then
                    If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftInsideEdgeOfExistingLaneTarget, dLeftInsideSamplePtOffset, dXOnTarget, dYOnTarget) Then
                    Else
                        'recordwarning
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Inside Edge of Existing Lane Offset Target", "Overlay_Mill_Level_Crown")
                    End If
                End If
            End If

            Dim dLeftOutsideSamplePtOffset As Double
            dLeftOutsideSamplePtOffset = dLeftOEOLOffset
            If vUseEdgeOfExistingLane = 1 Then 'No
                dLeftOutsideSamplePtOffset = -dLeftOutsideEdgeOfExistingLane
                If Not oLeftOutsideEdgeOfExistingLaneTarget Is Nothing Then
                    If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftOutsideEdgeOfExistingLaneTarget, dLeftOutsideSamplePtOffset, dXOnTarget, dYOnTarget) Then
                    Else
                        'recordwarning
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Outside Edge of Existing Lane Offset Target", "Overlay_Mill_Level_Crown")
                    End If
                End If
            End If

            Dim dRightInsideSamplePtOffset As Double
            dRightInsideSamplePtOffset = dCrownOffset
            If vUseEdgeOfExistingLane = 1 Then 'No
                dRightInsideSamplePtOffset = dRightInsideEdgeOfExistingLane
                If Not oRightInsideEdgeOfExistingLaneTarget Is Nothing Then
                    If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightInsideEdgeOfExistingLaneTarget, dRightInsideSamplePtOffset, dXOnTarget, dYOnTarget) Then
                    Else
                        'recordwarning
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Inside Edge of Existing Lane Offset Target", "Overlay_Mill_Level_Crown")
                    End If
                End If
            End If

            Dim dRightOutsideSamplePtOffset As Double
            dRightOutsideSamplePtOffset = dRightOEOLOffset
            If vUseEdgeOfExistingLane = 1 Then 'No
                dRightOutsideSamplePtOffset = dRightOutsideEdgeOfExistingLane
                If Not oRightOutsideEdgeOfExistingLaneTarget Is Nothing Then
                    If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightOutsideEdgeOfExistingLaneTarget, dRightOutsideSamplePtOffset, dXOnTarget, dYOnTarget) Then
                    Else
                        'recordwarning
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Outside Edge of Existing Lane Offset Target", "Overlay_Mill_Level_Crown")
                    End If
                End If
            End If

            Dim dLeftInsideSamplePtElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLeftInsideSamplePtOffset, dLeftInsideSamplePtElevation)
            Dim dLeftOutsideSamplePtElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLeftOutsideSamplePtOffset, dLeftOutsideSamplePtElevation)

            Dim dRightInsideSamplePtElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRightInsideSamplePtOffset, dRightInsideSamplePtElevation)
            Dim dRightOutsideSamplePtElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRightOutsideSamplePtOffset, dRightOutsideSamplePtElevation)

            If (dLeftInsideSamplePtOffset - dLeftOutsideSamplePtOffset > 0.00001) Then
                dLeftExistSlope = (dLeftOutsideSamplePtElevation - dLeftInsideSamplePtElevation) / Abs(dLeftOutsideSamplePtOffset - dLeftInsideSamplePtOffset)
            Else
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Left lane width from inside edge to outside edge of existing lane", "Overlay_Mill_Level_Crown")
                Exit Sub
            End If

            If (dRightOutsideSamplePtOffset - dRightInsideSamplePtOffset > 0.00001) Then
                dRightExistSlope = (dRightOutsideSamplePtElevation - dRightInsideSamplePtElevation) / Abs(dRightOutsideSamplePtOffset - dRightInsideSamplePtOffset)
            Else
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Right lane width from inside edge to outside edge of existing lane", "Overlay_Mill_Level_Crown")
                Exit Sub
            End If

            Dim oCrownPoint As New PointInMem
            oCrownPoint.Offset = dCrownOffset
            oCrownPoint.Elevation = dCrownElevation
            oCrownPoint.Station = corridorState.CurrentStation

            Dim oSampleBeginPoint As New PointInMem
            oSampleBeginPoint.Offset = dLeftOEOLOffset
            oSampleBeginPoint.Elevation = dLeftOEOLElevation
            oSampleBeginPoint.Station = corridorState.CurrentStation

            Dim oSampleEndPoint As New PointInMem
            oSampleEndPoint.Offset = dRightOEOLOffset
            oSampleEndPoint.Elevation = dRightOEOLElevation
            oSampleEndPoint.Station = corridorState.CurrentStation

            Dim arrLeftSampledSectionLinks As SampledSectionLinkCollection
            arrLeftSampledSectionLinks = corridorState.SampleSection(oSurfaceId, oAlignmentId, oCrownPoint, oSampleBeginPoint)

            Dim arrRightSampledSectionLinks As SampledSectionLinkCollection
            arrRightSampledSectionLinks = corridorState.SampleSection(oSurfaceId, oAlignmentId, oCrownPoint, oSampleEndPoint)

            Dim arrSampledSectionLinks As SampledSectionLinkCollection
            arrSampledSectionLinks = corridorState.SampleSection(oSurfaceId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)

            '----------------------------------------------------------------------------
            'get the number of link on the existing surface between inside trim point and outside trim point
            Dim iLeftNumLinksOnSurface As Integer = 0
            Dim oLeftSampledSectionLink As SampledSectionLink
            For Each oLeftSampledSectionLink In arrLeftSampledSectionLinks
                iLeftNumLinksOnSurface = iLeftNumLinksOnSurface + 1
            Next

            Dim ptArrLeft(0 To iLeftNumLinksOnSurface) As PointInMem
            ptArrLeft(0) = New PointInMem
            ptArrLeft(0).Offset = dCrownOffset - oOrigin.Offset
            ptArrLeft(0).Elevation = dCrownElevation - oOrigin.Elevation

            Dim iIndex As Integer = 1
            For Each oLeftSampledSectionLink In arrLeftSampledSectionLinks
                ptArrLeft(iIndex) = New PointInMem
                ptArrLeft(iIndex).Offset = oLeftSampledSectionLink.EndPointOffset - oOrigin.Offset
                ptArrLeft(iIndex).Elevation = oLeftSampledSectionLink.EndPointElevation - oOrigin.Elevation
                iIndex = iIndex + 1
            Next

            Dim iRightNumLinksOnSurface As Integer = 0
            Dim oRightSampledSectionLink As SampledSectionLink
            For Each oRightSampledSectionLink In arrRightSampledSectionLinks
                iRightNumLinksOnSurface = iRightNumLinksOnSurface + 1
            Next

            Dim ptArrRight(0 To iRightNumLinksOnSurface) As PointInMem
            ptArrRight(0) = New PointInMem
            ptArrRight(0).Offset = dCrownOffset - oOrigin.Offset
            ptArrRight(0).Elevation = dCrownElevation - oOrigin.Elevation

            iIndex = 1
            For Each oRightSampledSectionLink In arrRightSampledSectionLinks
                ptArrRight(iIndex) = New PointInMem
                ptArrRight(iIndex).Offset = oRightSampledSectionLink.EndPointOffset - oOrigin.Offset
                ptArrRight(iIndex).Elevation = oRightSampledSectionLink.EndPointElevation - oOrigin.Elevation
                iIndex = iIndex + 1
            Next

            Dim iNumLinksOnSurface As Integer = 0
            Dim oSampledSectionLink As SampledSectionLink
            For Each oSampledSectionLink In arrSampledSectionLinks
                iNumLinksOnSurface = iNumLinksOnSurface + 1
            Next

            ReDim ptArr(0 To iNumLinksOnSurface)
            ptArr(0) = New PointInMem
            ptArr(0).Offset = dLeftOEOLOffset - oOrigin.Offset
            ptArr(0).Elevation = dLeftOEOLElevation - oOrigin.Elevation

            iIndex = 1
            For Each oSampledSectionLink In arrSampledSectionLinks
                ptArr(iIndex) = New PointInMem
                ptArr(iIndex).Offset = oSampledSectionLink.EndPointOffset - oOrigin.Offset
                ptArr(iIndex).Elevation = oSampledSectionLink.EndPointElevation - oOrigin.Elevation
                iIndex = iIndex + 1
            Next

            dCrownOffset = dCrownOffset - oOrigin.Offset
            dLeftOEOLOffset = dLeftOEOLOffset - oOrigin.Offset
            dRightOEOLOffset = dRightOEOLOffset - oOrigin.Offset
            dCrownElevation = dCrownElevation - oOrigin.Elevation
            dLeftOEOLElevation = dLeftOEOLElevation - oOrigin.Elevation
            dRightOEOLElevation = dRightOEOLElevation - oOrigin.Elevation

            dHorzArray(1) = dCrownOffset
            dHorzArray(4) = dHorzArray(1)
            dHorzArray(10) = dHorzArray(1)
            dHorzArray(7) = dHorzArray(1)

            dHorzArray(2) = dLeftOEOLOffset
            dHorzArray(5) = dHorzArray(2)
            dHorzArray(11) = dHorzArray(2)
            dHorzArray(8) = dHorzArray(2)

            dHorzArray(3) = dRightOEOLOffset
            dHorzArray(6) = dHorzArray(3)
            dHorzArray(12) = dHorzArray(3)
            dHorzArray(9) = dHorzArray(3)

            dVertArray(11) = dLeftOEOLElevation
            dVertArray(10) = dCrownElevation
            dVertArray(12) = dRightOEOLElevation

            ' Get left and right design slope by Overlay Slope Options
            Dim dLeftSuperSlope As Double
            dLeftSuperSlope = Utilities.GetSuperSlope(vLeftOverlaySlopeOption, Utilities.Left, oAlignment, corridorState, dLeftDefaultSlope)
            dLeftDesignSlope = Utilities.GetDesignSlopeFromOverlaySlopeOption(vLeftOverlaySlopeOption, dLeftDefaultSlope, dLeftExistSlope, dLeftSuperSlope, dLeftSlopeTolerance)

            Dim dRightSuperSlope As Double
            dRightSuperSlope = Utilities.GetSuperSlope(vRightOverlaySlopeOption, Utilities.Right, oAlignment, corridorState, dRightDefaultSlope)
            dRightDesignSlope = Utilities.GetDesignSlopeFromOverlaySlopeOption(vRightOverlaySlopeOption, dRightDefaultSlope, dRightExistSlope, dRightSuperSlope, dRightSlopeTolerance)

            Dim referencePoint As New PointInMem
            referencePoint.Offset = dCrownOffset
            referencePoint.Elevation = dCrownElevation - 100 * 0.3
            Utilities.GetControlPointByPointAndSlope(referencePoint, dLeftDesignSlope, ptArrLeft, False, leftControlPoint)
            Utilities.GetControlPointByPointAndSlope(referencePoint, dRightDesignSlope, ptArrRight, False, rightControlPoint)

            Dim dCrownMillElevFromLeft As Double
            dCrownMillElevFromLeft = leftControlPoint.Elevation - dLeftMinMillDepth - Abs(leftControlPoint.Offset - dHorzArray(7)) * dLeftDesignSlope

            Dim dCrownMillElevFromRight As Double
            dCrownMillElevFromRight = rightControlPoint.Elevation - dRightMinMillDepth - Abs(rightControlPoint.Offset - dHorzArray(7)) * dRightDesignSlope

            dVertArray(7) = dCrownMillElevFromLeft
            If dCrownMillElevFromLeft > dCrownMillElevFromRight Then
                dVertArray(7) = dCrownMillElevFromRight
                bControlPtOnLeft = False
            End If

            If bControlPtOnLeft = True Then
                'Update the right control point and right minimun mill depth
                Dim startPoint As New PointInMem
                startPoint.Offset = dHorzArray(7)
                startPoint.Elevation = dVertArray(7)
                Utilities.GetControlPointByPointAndSlope(startPoint, dRightDesignSlope, ptArrRight, False, rightControlPoint)
                dRightClearance = rightControlPoint.Elevation - (startPoint.Elevation + Abs(rightControlPoint.Offset - startPoint.Offset) * dRightDesignSlope)
            Else
                'Update the left control point and left minimun mill depth
                Dim startPoint As New PointInMem
                startPoint.Offset = dHorzArray(7)
                startPoint.Elevation = dVertArray(7)
                Utilities.GetControlPointByPointAndSlope(startPoint, dLeftDesignSlope, ptArrLeft, False, leftControlPoint)
                dLeftClearance = leftControlPoint.Elevation - (startPoint.Elevation + Abs(leftControlPoint.Offset - startPoint.Offset) * dLeftDesignSlope)
            End If

            dVertArray(8) = dVertArray(7) + Abs(dHorzArray(8) - dHorzArray(7)) * dLeftDesignSlope
            dVertArray(9) = dVertArray(7) + Abs(dHorzArray(9) - dHorzArray(7)) * dRightDesignSlope

            If (vUseProfileOptions = 1) Then 'Use profile
                Dim oProfileId As ObjectId
                oProfileId = corridorState.CurrentProfileId
                Dim oProfile As Profile = Nothing
                oProfile = tm.GetObject(oProfileId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                Dim dProfileElevation As Double
                dProfileElevation = oProfile.ElevationAt(corridorState.CurrentStation) - oOrigin.Elevation

                dVertArray(1) = dProfileElevation
                dVertArray(4) = dVertArray(1) - dOverlayDepth

                dVertArray(2) = dVertArray(1) + Abs(dHorzArray(2) - dHorzArray(1)) * dLeftDesignSlope
                dVertArray(5) = dVertArray(2) - dOverlayDepth

                dVertArray(3) = dVertArray(1) + Abs(dHorzArray(3) - dHorzArray(1)) * dRightDesignSlope
                dVertArray(6) = dVertArray(3) - dOverlayDepth
            Else ''Minimum Level Depth
                Dim dCrownOverlayElevetion As Double = dVertArray(7) + dLeftMinLevelDepth
                If dLeftMinLevelDepth < dRightMinLevelDepth Then
                    dCrownOverlayElevetion = dVertArray(7) + dRightMinLevelDepth
                End If
                dVertArray(4) = dCrownOverlayElevetion
                dVertArray(5) = dVertArray(4) + Abs(dHorzArray(5) - dHorzArray(4)) * dLeftDesignSlope
                dVertArray(6) = dVertArray(4) + Abs(dHorzArray(6) - dHorzArray(4)) * dRightDesignSlope

                dVertArray(1) = dVertArray(4) + dOverlayDepth
                dVertArray(2) = dVertArray(5) + dOverlayDepth
                dVertArray(3) = dVertArray(6) + dOverlayDepth
            End If

            If dVertArray(4) - dVertArray(7) < -0.00001 Then
                Utilities.RecordWarning(corridorState, CorridorError.None, "Overlay is below the milling datum. Please confirm the correct modification in Rehab Manager and settings in Subassembly.", "Overlay_Mill_Level_Crown")
                Dim dMinMillDepth As Double = dLeftMinMillDepth
                If dLeftMinMillDepth < dRightMinMillDepth Then
                    dMinMillDepth = dRightMinMillDepth
                End If
                dVertArray(7) = dVertArray(4) - dMinMillDepth
                dVertArray(8) = dVertArray(5) - dMinMillDepth
                dVertArray(9) = dVertArray(6) - dMinMillDepth

                'update minimun clearance for output
                dLeftClearance = leftControlPoint.Elevation - (dVertArray(7) + Abs(leftControlPoint.Offset - dHorzArray(7)) * dLeftDesignSlope)
                dRightClearance = rightControlPoint.Elevation - (dVertArray(7) + Abs(rightControlPoint.Offset - dHorzArray(7)) * dRightDesignSlope)
            End If
        End If

        'Add output parameter
        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Left Corrected Cross Slope", dLeftDesignSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12763"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Right Corrected Cross Slope", dRightDesignSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12764"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Left EG Slope", dLeftExistSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12769"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Right EG Slope", dRightExistSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12770"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Left Outside Edge of Lane Offset", -(dLeftOEOLOffset + oOrigin.Offset))
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "14027"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If

        oParamDouble = oParamsDouble.Add("Right Outside Edge of Lane Offset", dRightOEOLOffset + oOrigin.Offset)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "14028"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If

        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point
        Dim oPoint5 As Point
        Dim oPoint6 As Point
        Dim oPoint7 As Point
        Dim oPoint8 As Point
        Dim oPoint9 As Point

        'Add points
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Crown.Code)
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.EOV.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.EOV.Code)
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.EOVOverlay.Code)
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.EOVOverlay.Code)
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.CrownOverlay.Code)
        oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.CrownMilling.Code)
        oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), Codes.EOVMillingOuter.Code)
        oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), Codes.EOVMillingOuter.Code)

        'add shape S1
        Dim oLinkPointArray(1) As Point
        Dim oLink1 As Link
        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint1
        oLink1 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink1.Codes.TryAdd(Codes.Top.Code)
            oLink1.Codes.TryAdd(Codes.Pave.Code)
        End If

        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint3
        Dim oLink2 As Link
        oLink2 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink2.Codes.TryAdd(Codes.Top.Code)
            oLink2.Codes.TryAdd(Codes.Pave.Code)
        End If

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint6
        Dim oLink6 As Link
        oLink6 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink6.Codes.TryAdd(Codes.Overlay.Code)
        End If

        oLinkPointArray(0) = oPoint6
        oLinkPointArray(1) = oPoint4
        Dim oLink4 As Link
        oLink4 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink4.Codes.TryAdd(Codes.Overlay.Code)
        End If

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint5
        Dim oLink3 As Link
        oLink3 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink3.Codes.TryAdd(Codes.Overlay.Code)
        End If

        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint2
        Dim oLink5 As Link
        oLink5 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink5.Codes.TryAdd(Codes.Overlay.Code)
        End If

        Dim oShapeLinkArray(5) As Link
        oShapeLinkArray(0) = oLink1
        oShapeLinkArray(1) = oLink2
        oShapeLinkArray(2) = oLink6
        oShapeLinkArray(3) = oLink4
        oShapeLinkArray(4) = oLink3
        oShapeLinkArray(5) = oLink5
        corridorShapes.Add(oShapeLinkArray, Codes.Overlay.Code)

        'add shape S2
        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint4
        Dim oLink3Rev As Link
        oLink3Rev = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint6
        Dim oLink4Rev As Link
        oLink4Rev = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint6
        oLinkPointArray(1) = oPoint9
        Dim oLink10 As Link
        oLink10 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink10.Codes.TryAdd(Codes.Level.Code)
        End If

        oLinkPointArray(0) = oPoint9
        oLinkPointArray(1) = oPoint7
        Dim oLink8 As Link
        oLink8 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink8.Codes.TryAdd(Codes.Level.Code)
            oLink8.Codes.TryAdd(Codes.Mill.Code)
            oLink8.Codes.TryAdd(Codes.Datum.Code)
        End If

        oLinkPointArray(0) = oPoint7
        oLinkPointArray(1) = oPoint8
        Dim oLink7 As Link
        oLink7 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink7.Codes.TryAdd(Codes.Level.Code)
            oLink7.Codes.TryAdd(Codes.Mill.Code)
            oLink7.Codes.TryAdd(Codes.Datum.Code)
        End If

        oLinkPointArray(0) = oPoint8
        oLinkPointArray(1) = oPoint5
        Dim oLink9 As Link
        oLink9 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink9.Codes.TryAdd(Codes.Level.Code)
        End If

        Dim oShapeLinkArray2(6) As Link
        oShapeLinkArray2(0) = oLink3Rev
        oShapeLinkArray2(1) = oLink4Rev
        oShapeLinkArray2(2) = oLink10
        oShapeLinkArray2(3) = oLink8
        oShapeLinkArray2(4) = oLink7
        oShapeLinkArray2(5) = oLink9
        corridorShapes.Add(oShapeLinkArray2, Codes.Level.Code)

        'add shape S3
        Dim length As Integer = ptArr.Length
        Dim oPointArray(length) As Point
        Dim bAddCrownPt As Boolean = False
        Dim iLoop As Integer
        For iLoop = 0 To length - 1
            oPointArray(iLoop) = corridorPoints.Add(ptArr(iLoop).Offset, ptArr(iLoop).Elevation, "")
            If Abs(ptArr(iLoop).Offset - dCrownOffset) < 0.00001 And Abs(ptArr(iLoop).Elevation - dCrownElevation) < 0.00001 Then
                bAddCrownPt = True
            End If
        Next

        If bAddCrownPt = False Then
            corridorPoints.Add(dCrownOffset, dCrownElevation, "")
        End If

        oLinkPointArray(0) = oPointArray(length - 1)
        oLinkPointArray(1) = oPoint9
        Dim oLink12 As Link
        oLink12 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink12.Codes.TryAdd(Codes.Mill.Code)
        End If

        oLinkPointArray(0) = oPoint8
        oLinkPointArray(1) = oPointArray(0)
        Dim oLink11 As Link
        oLink11 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink11.Codes.TryAdd(Codes.Mill.Code)
        End If

        Dim links(0 To length + 3) As Link
        For iLoop = 0 To length - 2
            oLinkPointArray(0) = oPointArray(iLoop)
            oLinkPointArray(1) = oPointArray(iLoop + 1)
            links(iLoop) = oCorridorLinks.Add(oLinkPointArray, "")
        Next

        links(length - 1) = oLink12
        links(length) = oLink8
        links(length + 1) = oLink7
        links(length + 2) = oLink11
        corridorShapes.Add(links, Codes.Mill.Code)

        'Add these output parameters for getting control point information, and these output parameters will not show up in UI
        If corridorState.Mode = CorridorMode.Design Then
            Dim oParamClearance As ParamDouble
            oParamClearance = oParamsDouble.Add("Left Minimum Clearance", -dLeftClearance)
            If Not oParamClearance Is Nothing Then
                oParamClearance.DisplayName = "14030"
                oParamClearance.Access = ParamAccessType.Output
                oParamClearance.TypeInfo = TypeInfoDouble.Double
            End If

            oParamClearance = oParamsDouble.Add("Left Minimum Level Depth", dVertArray(4) - dVertArray(7))
            If Not oParamClearance Is Nothing Then
                oParamClearance.DisplayName = "14033"
                oParamClearance.Access = ParamAccessType.Output
                oParamClearance.TypeInfo = TypeInfoDouble.Double
            End If

            oParamClearance = oParamsDouble.Add("Right Minimum Clearance", -dRightClearance)
            If Not oParamClearance Is Nothing Then
                oParamClearance.DisplayName = "14031"
                oParamClearance.Access = ParamAccessType.Output
                oParamClearance.TypeInfo = TypeInfoDouble.Double
            End If

            oParamClearance = oParamsDouble.Add("Right Minimum Level Depth", dVertArray(4) - dVertArray(7))
            If Not oParamClearance Is Nothing Then
                oParamClearance.DisplayName = "14034"
                oParamClearance.Access = ParamAccessType.Output
                oParamClearance.TypeInfo = TypeInfoDouble.Double
            End If

            Dim iIndex As Integer = 0
            Dim iLeftIndex As Integer = -1
            Dim iRightIndex As Integer = -1
            Dim pt As Point
            For Each pt In corridorPoints
                If iLeftIndex <> -1 And iRightIndex <> -1 Then
                    Exit For
                End If
                If Abs(leftControlPoint.Offset - pt.Offset) < 0.00001 And Abs(leftControlPoint.Elevation - pt.Elevation) < 0.00001 Then
                    iLeftIndex = iIndex
                End If
                If Abs(rightControlPoint.Offset - pt.Offset) < 0.00001 And Abs(rightControlPoint.Elevation - pt.Elevation) < 0.00001 Then
                    iRightIndex = iIndex
                End If
                iIndex = iIndex + 1
            Next

            Dim oParamIndex As ParamLong
            oParamIndex = oParamsLong.Add("Left Control Point Index", iLeftIndex)
            If Not oParamIndex Is Nothing Then
                oParamIndex.DisplayName = "14036"
                oParamIndex.Access = ParamAccessType.Output
                oParamIndex.TypeInfo = TypeInfoLong.Long
            End If

            oParamIndex = oParamsLong.Add("Right Control Point Index", iRightIndex)
            If Not oParamIndex Is Nothing Then
                oParamIndex.DisplayName = "14037"
                oParamIndex.Access = ParamAccessType.Output
                oParamIndex.TypeInfo = TypeInfoLong.Long
            End If

            Dim oParamBool As ParamBool
            oParamBool = corridorState.ParamsBool.Add("Has Level", True)
            If Not oParamBool Is Nothing Then
                oParamBool.DisplayName = "14038"
                oParamBool.Access = ParamAccessType.Output
                oParamBool.TypeInfo = TypeInfoBool.Bool
            End If

            oParamBool = corridorState.ParamsBool.Add("Has Mill", True)
            If Not oParamBool Is Nothing Then
                oParamBool.DisplayName = "14039"
                oParamBool.Access = ParamAccessType.Output
                oParamBool.TypeInfo = TypeInfoBool.Bool
            End If
        End If

        'to indicate that this SA is using SE but doesn't support AOR calculation
        Utilities.SetSEAORUnsupportedTag(corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("OverlayDepth", dOverlayDepth)
        oParamsLong.Add("LeftOverlaySlopeOptions", vLeftOverlaySlopeOption)
        oParamsLong.Add("RightOverlaySlopeOptions", vRightOverlaySlopeOption)
        oParamsDouble.Add("LeftDefaultSlope", dLeftDefaultSlope)
        oParamsDouble.Add("RightDefaultSlope", dRightDefaultSlope)
        oParamsDouble.Add("CrownOffset", dCrownOffset + oOrigin.Offset)
        oParamsDouble.Add("LeftLaneWidth", dCrownOffset - dLeftOEOLOffset)
        oParamsDouble.Add("RightLaneWidth", dRightOEOLOffset - dCrownOffset)
        oParamsLong.Add("DesignLaneWidthSameAsExisting", vUseEdgeOfExistingLane)
        oParamsDouble.Add("LeftInsideEdgeOfExistingLane", -dLeftInsideEdgeOfExistingLane)
        oParamsDouble.Add("LeftOutsideEdgeOfExistingLane", -dLeftOutsideEdgeOfExistingLane)
        oParamsDouble.Add("RightInsideEdgeOfExistingLane", dRightInsideEdgeOfExistingLane)
        oParamsDouble.Add("RightOutsideEdgeOfExistingLane", dRightOutsideEdgeOfExistingLane)
        oParamsLong.Add("UseProfileOptions", vUseProfileOptions)
        oParamsDouble.Add("LeftMinLevelDepth", dLeftMinLevelDepth)
        oParamsDouble.Add("RightMinLevelDepth", dRightMinLevelDepth)
        oParamsDouble.Add("LeftMinMillDepth", dLeftMinMillDepth)
        oParamsDouble.Add("RightMinMillDepth", dRightMinMillDepth)
        oParamsDouble.Add("LeftSlopeTolerance", dLeftSlopeTolerance)
        oParamsDouble.Add("RightSlopeTolerance", dRightSlopeTolerance)
    End Sub
End Class
