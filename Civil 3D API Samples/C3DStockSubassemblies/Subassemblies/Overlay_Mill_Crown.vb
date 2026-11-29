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

Public Class Overlay_Mill_Crown
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: Overlay_Mill_Crown
    '
    '   Description: The Overlay_Mill_Crown subassembly is used to add an overlay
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
    '                OverlayDepth                  double   no        0.6              The thickness of the overlay layer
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
    '                UseProfileOptions             long     no        0                Specifies the elevation (a) Minimum Mill Depth (b) Use Profile (c) Ping to previous
    '                LeftMinMillDepth              double   yes       0.3              The minimum mill depth between the existing surface and the bottom of the left overlay layer
    '                RightMinMillDepth             double   yes       0.3              The minimum mill depth between the existing surface and the bottom of the right overlay layer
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
    Private Const MinMillDepthDefault = 0.3
    Private Const OverlayDepthDefault = 0.6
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
        oParamLong.DisplayName = "12841"

        oParamLong = oParamsLong.Add("TargetHA_Crown", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12842"

        oParamLong = oParamsLong.Add("TargetHA_LeftOEOL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12843"

        oParamLong = oParamsLong.Add("TargetHA_RightOEOL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12844"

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
        oParam.DisplayName = "12839"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right Corrected Cross Slope", SlopeDefault)
        oParam.DisplayName = "12840"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Left EG Slope", EGSlope)
        oParam.DisplayName = "12845"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right EG Slope", EGSlope)
        oParam.DisplayName = "12846"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Left Outside Edge of Lane Offset", LaneWidth - CrownOffset)
        oParam.DisplayName = "14027"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right Outside Edge of Lane Offset", CrownOffset + LaneWidth)
        oParam.DisplayName = "14028"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the Overlay_Mill_Crown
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
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Left Ideal Cross Slope is too large. Please select a value less than 1000000:1.", "Overlay_Mill_Crown")
            Exit Sub
        End If

        Dim dRightDefaultSlope As Double
        Try
            dRightDefaultSlope = oParamsDouble.Value("RightDefaultSlope")
        Catch
            dRightDefaultSlope = SlopeDefault
        End Try

        If (dRightDefaultSlope >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Right Ideal Cross Slope is too large. Please select a value less than 1000000:1.", "Overlay_Mill_Crown")
            Exit Sub
        End If

        Dim dOverlayDepth As Double
        Try
            dOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            dOverlayDepth = OverlayDepthDefault
        End Try

        If dOverlayDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Overlay Depth should be greater than zero", "Overlay_Mill_Crown")
            Exit Sub
        End If

        Dim dLeftMinMillDepth As Double
        Try
            dLeftMinMillDepth = oParamsDouble.Value("LeftMinMillDepth")
        Catch
            dLeftMinMillDepth = MinMillDepthDefault
        End Try

        If dLeftMinMillDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Left Minimum Mill Depth should be greater than or equal to zero", "Overlay_Mill_Crown")
            Exit Sub
        End If

        Dim dRightMinMillDepth As Double
        Try
            dRightMinMillDepth = oParamsDouble.Value("RightMinMillDepth")
        Catch
            dRightMinMillDepth = MinMillDepthDefault
        End Try

        If dRightMinMillDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Right Minimum Mill Depth should be greater than or equal to zero", "Overlay_Mill_Crown")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Left Slope Tolerance should be greater than or equal to zero", "Overlay_Mill_Crown")
            Exit Sub
        End If

        If (dLeftSlopeTolerance >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Left Slope Tolerance is too large", "Overlay_Mill_Crown")
            Exit Sub
        End If

        Dim dRightSlopeTolerance As Double
        Try
            dRightSlopeTolerance = oParamsDouble.Value("RightSlopeTolerance")
        Catch
            dRightSlopeTolerance = SlopeToleranceDefault
        End Try

        If (dRightSlopeTolerance < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Right Slope Tolerance should be greater than or equal to zero", "Overlay_Mill_Crown")
            Exit Sub
        End If

        If (dRightSlopeTolerance >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Right Slope Tolerance is too large", "Overlay_Mill_Crown")
            Exit Sub
        End If

        Dim dHorzArray(0 To 8) As Double
        Dim dVertArray(0 To 8) As Double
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

        Dim controlPtOfLeft As New PointInMem
        Dim controlPtOfRight As New PointInMem
        Dim dLeftClearance As Double
        Dim dRightClearance As Double
        Dim bHasLevel As Boolean = False
        Dim bHasMill As Boolean = True
        'In layout mode, don't compute dLeftDesignSlope and dRightDesignSlope
        If (corridorState.Mode = CorridorMode.Layout) Then
            'in layout model,using default leftdesignslope and rightdesignslope
            dLeftDesignSlope = dLeftDefaultSlope
            dRightDesignSlope = dRightDefaultSlope

            dHorzArray(1) = dCrownOffset
            dHorzArray(4) = dCrownOffset

            dHorzArray(2) = dLeftOEOLOffset
            dHorzArray(5) = dHorzArray(2)
            dHorzArray(7) = dHorzArray(2)

            dHorzArray(3) = dRightOEOLOffset
            dHorzArray(6) = dHorzArray(3)
            dHorzArray(8) = dHorzArray(3)

            dVertArray(1) = 0.0#
            dVertArray(4) = dVertArray(1) - dOverlayDepth

            dVertArray(2) = dVertArray(1) + dLeftDesignSlope * Abs(dHorzArray(2) - dHorzArray(1))
            dVertArray(5) = dVertArray(2) - dOverlayDepth
            dVertArray(7) = dVertArray(5) + dLeftMinMillDepth

            dVertArray(3) = dVertArray(1) + dRightDesignSlope * Abs(dHorzArray(3) - dHorzArray(1))
            dVertArray(6) = dVertArray(3) - dOverlayDepth
            dVertArray(8) = dVertArray(6) + dRightMinMillDepth

            ReDim ptArr(0 To 2)

            ptArr(0) = New PointInMem
            ptArr(0).Offset = dHorzArray(7)
            ptArr(0).Elevation = dVertArray(7)
            ptArr(1) = New PointInMem
            ptArr(1).Offset = dHorzArray(4)
            dCrownElevation = dVertArray(4) + 0.5 * (dLeftMinMillDepth + dRightMinMillDepth)
            ptArr(1).Elevation = dCrownElevation
            ptArr(2) = New PointInMem
            ptArr(2).Offset = dHorzArray(8)
            ptArr(2).Elevation = dVertArray(8)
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
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetDTM", "Overlay_Mill_Crown")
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
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Crown Offset Target", "Overlay_Mill_Crown")
                End If
            End If

            If oLeftWidthTarget Is Nothing Then
                dLeftOEOLOffset = dCrownOffset - dLeftLaneWidth
            Else
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftWidthTarget, dLeftOEOLOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Lane Width Target", "Overlay_Mill_Crown")
                End If
            End If

            If (dCrownOffset - dLeftOEOLOffset < 0.00001) Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Left Lane Width", "Overlay_Mill_Crown")
                Exit Sub
            End If

            If oRightWidthTarget Is Nothing Then
                dRightOEOLOffset = dCrownOffset + dRightLaneWidth
            Else
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightWidthTarget, dRightOEOLOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Lane Width Target", "Overlay_Mill_Crown")
                End If
            End If

            If (dRightOEOLOffset - dCrownOffset < 0.00001) Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Right Lane Width", "Overlay_Mill_Crown")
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
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Inside Edge of Existing Lane Offset Target", "Overlay_Mill_Crown")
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
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Outside Edge of Existing Lane Offset Target", "Overlay_Mill_Crown")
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
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Inside Edge of Existing Lane Offset Target", "Overlay_Mill_Crown")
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
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Outside Edge of Existing Lane Offset Target", "Overlay_Mill_Crown")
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
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Left lane width from inside edge to outside edge of existing lane", "Overlay_Mill_Crown")
                Exit Sub
            End If

            If (dRightOutsideSamplePtOffset - dRightInsideSamplePtOffset > 0.00001) Then
                dRightExistSlope = (dRightOutsideSamplePtElevation - dRightInsideSamplePtElevation) / Abs(dRightOutsideSamplePtOffset - dRightInsideSamplePtOffset)
            Else
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Right lane width from inside edge to outside edge of existing lane", "Overlay_Mill_Crown")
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
            '----------------------------------------------------------------------------
            'stroe all points' offset and elevation of links on sample section to dDynamicPointHorzArray and dDynamicPointVertArray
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

            dHorzArray(2) = dLeftOEOLOffset
            dHorzArray(5) = dHorzArray(2)
            dHorzArray(7) = dHorzArray(2)

            dHorzArray(3) = dRightOEOLOffset
            dHorzArray(6) = dHorzArray(3)
            dHorzArray(8) = dHorzArray(3)

            dVertArray(7) = dLeftOEOLElevation
            dVertArray(8) = dRightOEOLElevation

            Dim dProfileElevation As Double
            If (vUseProfileOptions = 1) Then 'Use profile
                Dim oProfileId As ObjectId
                oProfileId = corridorState.CurrentProfileId
                Dim oProfile As Profile = Nothing
                oProfile = tm.GetObject(oProfileId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                dProfileElevation = oProfile.ElevationAt(corridorState.CurrentStation) - oOrigin.Elevation
            End If

            ' Get left and right design slope by Overlay Slope Options
            Dim dLeftSuperSlope As Double
            dLeftSuperSlope = Utilities.GetSuperSlope(vLeftOverlaySlopeOption, Utilities.Left, oAlignment, corridorState, dLeftDefaultSlope)
            dLeftDesignSlope = Utilities.GetDesignSlopeFromOverlaySlopeOption(vLeftOverlaySlopeOption, dLeftDefaultSlope, dLeftExistSlope, dLeftSuperSlope, dLeftSlopeTolerance)

            Dim dRightSuperSlope As Double
            dRightSuperSlope = Utilities.GetSuperSlope(vRightOverlaySlopeOption, Utilities.Right, oAlignment, corridorState, dRightDefaultSlope)
            dRightDesignSlope = Utilities.GetDesignSlopeFromOverlaySlopeOption(vRightOverlaySlopeOption, dRightDefaultSlope, dRightExistSlope, dRightSuperSlope, dRightSlopeTolerance)

            If (vUseProfileOptions = 1) Then 'Use profile
                dVertArray(1) = dProfileElevation
                dVertArray(4) = dVertArray(1) - dOverlayDepth

                dVertArray(2) = dVertArray(1) + Abs(dHorzArray(2) - dHorzArray(1)) * dLeftDesignSlope
                dVertArray(5) = dVertArray(2) - dOverlayDepth

                dVertArray(3) = dVertArray(1) + Abs(dHorzArray(3) - dHorzArray(1)) * dRightDesignSlope
                dVertArray(6) = dVertArray(3) - dOverlayDepth
            Else 'Minimum Mill Depth
                Dim dCrownOverlayElevetion As Double = Double.MaxValue
                'check the left part of crown point
                Dim pt As PointInMem
                For Each pt In ptArrLeft
                    Dim dElevation As Double
                    dElevation = pt.Elevation - Abs(pt.Offset - dCrownOffset) * dLeftDesignSlope - dLeftMinMillDepth
                    If dElevation < dCrownOverlayElevetion Then
                        dCrownOverlayElevetion = dElevation
                    End If
                Next
                'check the right part of crown point
                For Each pt In ptArrRight
                    Dim dElevation As Double
                    dElevation = pt.Elevation - Abs(pt.Offset - dCrownOffset) * dRightDesignSlope - dRightMinMillDepth
                    If dElevation < dCrownOverlayElevetion Then
                        dCrownOverlayElevetion = dElevation
                    End If
                Next

                dVertArray(4) = dCrownOverlayElevetion
                dVertArray(5) = dVertArray(4) + Abs(dHorzArray(4) - dHorzArray(5)) * dLeftDesignSlope
                dVertArray(6) = dVertArray(4) + Abs(dHorzArray(4) - dHorzArray(6)) * dRightDesignSlope

                dVertArray(1) = dVertArray(4) + dOverlayDepth
                dVertArray(2) = dVertArray(5) + dOverlayDepth
                dVertArray(3) = dVertArray(6) + dOverlayDepth
            End If

            Dim referencePt As New PointInMem
            referencePt.Offset = dHorzArray(4)
            referencePt.Elevation = dVertArray(4)

            'Check if need level and record error
            Dim bAllPtsAtOneSideOfLeft As Boolean
            bAllPtsAtOneSideOfLeft = Utilities.GetControlPointByPointAndSlope(referencePt, dLeftDesignSlope, ptArrLeft, False, controlPtOfLeft)
            Dim bAllPtsAtOneSideOfRight As Boolean
            bAllPtsAtOneSideOfRight = Utilities.GetControlPointByPointAndSlope(referencePt, dRightDesignSlope, ptArrRight, False, controlPtOfRight)
            If dVertArray(4) - dCrownElevation > 0.00001 Or bAllPtsAtOneSideOfLeft = False Or bAllPtsAtOneSideOfRight = False Then
                Utilities.RecordError(corridorState, CorridorError.Failure, "Leveling required. Please confirm the correct modification in Rehab Manager and settings in Subassembly.", "Overlay_Mill_Crown")
                bHasLevel = True
            End If

            If dVertArray(4) - dCrownElevation < -0.00001 Or bAllPtsAtOneSideOfLeft = False Or bAllPtsAtOneSideOfRight = False Then
                bHasMill = True
            End If

            'Check if keep minimum level depth and record warning
            dLeftClearance = controlPtOfLeft.Elevation - (referencePt.Elevation + Abs(controlPtOfLeft.Offset - referencePt.Offset) * dLeftDesignSlope)
            dRightClearance = controlPtOfRight.Elevation - (referencePt.Elevation + Abs(controlPtOfRight.Offset - referencePt.Offset) * dRightDesignSlope)
            If Abs(dLeftClearance - dLeftMinMillDepth) > 0.00001 Or bAllPtsAtOneSideOfLeft = False Then
                Utilities.RecordWarning(corridorState, CorridorError.Failure, "Failed to maintain minimum mill depth of left lane. Please confirm the correct modification in Rehab Manager and settings in Subassembly.", "Overlay_Mill_Crown")
            End If
            If Abs(dRightClearance - dRightMinMillDepth) > 0.00001 Or bAllPtsAtOneSideOfRight = False Then
                Utilities.RecordWarning(corridorState, CorridorError.Failure, "Failed to maintain minimum mill depth of right lane. Please confirm the correct modification in Rehab Manager and settings in Subassembly.", "Overlay_Mill_Crown")
            End If
        End If

        'Add output parameter
        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Left Corrected Cross Slope", dLeftDesignSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12839"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Right Corrected Cross Slope", dRightDesignSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12840"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Left EG Slope", dLeftExistSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12845"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Right EG Slope", dRightExistSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12846"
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

        'Add points
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Crown.Code)
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.EOV.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.EOV.Code)
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.CrownOverlay.Code)
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.EOVOverlay.Code)
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.EOVOverlay.Code)

        Dim length As Integer = ptArr.Length
        Dim oPointArray(length + 3) As Point
        Dim bAddCrownMilling As Boolean = False
        Dim iLoop As Integer
        For iLoop = 0 To length - 1
            oPointArray(iLoop) = corridorPoints.Add(ptArr(iLoop).Offset, ptArr(iLoop).Elevation, "")
            If Abs(ptArr(iLoop).Offset - dCrownOffset) < 0.00001 And Abs(ptArr(iLoop).Elevation - dCrownElevation) < 0.00001 Then
                oPointArray(iLoop).Codes.TryAdd(Codes.CrownMilling.Code)
                bAddCrownMilling = True
            End If
        Next

        oPointArray(0).Codes.TryAdd(Codes.EOVMilling.Code)
        oPointArray(length - 1).Codes.TryAdd(Codes.EOVMilling.Code)

        If bAddCrownMilling = False Then
            corridorPoints.Add(dCrownOffset, dCrownElevation, Codes.CrownMilling.Code)
        End If

        oPointArray(length) = oPoint6
        oPointArray(length + 1) = oPoint4
        oPointArray(length + 2) = oPoint5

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

        Dim pointArray(0 To length - 1) As Point
        For iLoop = 0 To length - 1
            pointArray(iLoop) = oPointArray(iLoop)
        Next

        'Add L7
        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPointArray(0)
        Dim oLink7 = oCorridorLinks.Add(oLinkPointArray, "")
        If Not (oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset) Then
            If oLinkPointArray(0).Elevation > oLinkPointArray(1).Elevation Then
                oLink7.Codes.TryAdd(Codes.Level.Code)
            Else
                oLink7.Codes.TryAdd(Codes.Mill.Code)
            End If
        End If

        'Add L8
        oLinkPointArray(0) = oPointArray(length - 1)
        oLinkPointArray(1) = oPoint6
        Dim oLink8 = oCorridorLinks.Add(oLinkPointArray, "")
        If Not (oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset) Then
            If oLinkPointArray(0).Elevation > oLinkPointArray(1).Elevation Then
                oLink8.Codes.TryAdd(Codes.Mill.Code)
            Else
                oLink8.Codes.TryAdd(Codes.Level.Code)
            End If
        End If

        '----------------------------------------------------------------------------
        'Add Mill and Level shape
        If ((corridorState.Mode = CorridorMode.Layout) And (vUseProfileOptions = 1)) Then
            CreateMillLevelShape(pointArray, oPoint5, oPoint4, oPoint6, oLink3, oLink4, corridorPoints, oCorridorLinks, corridorShapes, True)
        Else
            CreateMillLevelShape(pointArray, oPoint5, oPoint4, oPoint6, oLink3, oLink4, corridorPoints, oCorridorLinks, corridorShapes, False)
        End If

        'Add these output parameters for getting control point information, and these output parameters will not show up in UI
        If corridorState.Mode = CorridorMode.Design Then
            Dim oParamClearance As ParamDouble
            oParamClearance = oParamsDouble.Add("Left Minimum Clearance", -dLeftClearance)
            If Not oParamClearance Is Nothing Then
                oParamClearance.DisplayName = "14030"
                oParamClearance.Access = ParamAccessType.Output
                oParamClearance.TypeInfo = TypeInfoDouble.Double
            End If

            oParamClearance = oParamsDouble.Add("Right Minimum Clearance", -dRightClearance)
            If Not oParamClearance Is Nothing Then
                oParamClearance.DisplayName = "14031"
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
                If Abs(controlPtOfLeft.Offset - pt.Offset) < 0.00001 And Abs(controlPtOfLeft.Elevation - pt.Elevation) < 0.00001 Then
                    iLeftIndex = iIndex
                End If
                If Abs(controlPtOfRight.Offset - pt.Offset) < 0.00001 And Abs(controlPtOfRight.Elevation - pt.Elevation) < 0.00001 Then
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
            oParamBool = corridorState.ParamsBool.Add("Has Level", bHasLevel)
            If Not oParamBool Is Nothing Then
                oParamBool.DisplayName = "14038"
                oParamBool.Access = ParamAccessType.Output
                oParamBool.TypeInfo = TypeInfoBool.Bool
            End If

            oParamBool = corridorState.ParamsBool.Add("Has Mill", bHasMill)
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
        oParamsDouble.Add("LeftMinMillDepth", dLeftMinMillDepth)
        oParamsDouble.Add("RightMinMillDepth", dRightMinMillDepth)
        oParamsDouble.Add("LeftSlopeTolerance", dLeftSlopeTolerance)
        oParamsDouble.Add("RightSlopeTolerance", dRightSlopeTolerance)
    End Sub

    Private Enum Position
        Above
        Below
        CrossL3
        CrossL4
    End Enum

    Private Function LinkPositionToL3L4(ByVal pt1OnLink As Point, ByVal pt2OnLink As Point, ByRef l3 As Link, ByRef l4 As Link, ByRef xCrossPoint As Double, ByRef yCrossPoint As Double) As Position

        Dim tanLink = (pt2OnLink.Elevation - pt1OnLink.Elevation) / (pt2OnLink.Offset - pt1OnLink.Offset)
        Dim tanL3 = (l3.Points(0).Elevation - l3.Points(1).Elevation) / (l3.Points(0).Offset - l3.Points(1).Offset)
        Dim tanL4 = (l4.Points(0).Elevation - l4.Points(1).Elevation) / (l4.Points(0).Offset - l4.Points(1).Offset)

        If (pt2OnLink.Offset <= l3.Points(0).Offset) Then
            'Only Check with l3
            Dim isPt1BelowL3 = isPointBelowL3(pt1OnLink.Offset, pt1OnLink.Elevation, l3)
            Dim isPt2BelowL3 = isPointBelowL3(pt2OnLink.Offset, pt2OnLink.Elevation, l3)

            If (isPt1BelowL3 = isPt2BelowL3) Then
                If (isPt1BelowL3 = True) Then
                    Return Position.Below
                Else
                    Return Position.Above
                End If
            Else
                'compute cross point
                'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l3.Points(1).Elevation + (xCrossPoint - l3.Points(1).Offset) * tanL3
                xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l3.Points(1).Elevation + l3.Points(1).Offset * tanL3) / (tanL3 - tanLink)
                yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
                Return Position.CrossL3
            End If
        End If

        If (pt1OnLink.Offset >= l3.Points(0).Offset) Then
            'Only Check with l4
            Dim isPt1BelowL4 = isPointBelowL4(pt1OnLink.Offset, pt1OnLink.Elevation, l4)
            Dim isPt2BelowL4 = isPointBelowL4(pt2OnLink.Offset, pt2OnLink.Elevation, l4)

            If (isPt1BelowL4 = isPt2BelowL4) Then
                If (isPt1BelowL4 = True) Then
                    Return Position.Below
                Else
                    Return Position.Above
                End If
            Else
                'compute cross point
                'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l4.Points(1).Elevation + (xCrossPoint - l4.Points(1).Offset) * tanL4
                xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l4.Points(1).Elevation + l4.Points(1).Offset * tanL4) / (tanL4 - tanLink)
                yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
                Return Position.CrossL4
            End If
        End If

        '----------------------------------------------------------------------------------------------
        'check with l3 and l4
        Dim yOnLinkAtl3End = pt1OnLink.Elevation + (l3.Points(0).Offset - pt1OnLink.Offset) * tanLink
        'check pt1 and (l3.Points(0).Offset, yOnLinkAtl3End) with l3
        Dim isPt1OnLinkBelowL3 = isPointBelowL3(pt1OnLink.Offset, pt1OnLink.Elevation, l3)
        Dim isPtOnLinkBelowl3 = isPointBelowL3(l3.Points(0).Offset, yOnLinkAtl3End, l3)
        If (isPt1OnLinkBelowL3 = isPtOnLinkBelowl3) Then
            'check (l3.Points(0).Offset, yOnLinkAtl3End) and pt2 with l4
            Dim isPt2OnLinkBelowL4 = isPointBelowL4(pt2OnLink.Offset, pt2OnLink.Elevation, l4)
            Dim isPtOnLinkBelowL4 = isPointBelowL4(l3.Points(0).Offset, yOnLinkAtl3End, l4)

            If (isPtOnLinkBelowL4 = isPt2OnLinkBelowL4) Then
                If (isPtOnLinkBelowL4 = True) Then
                    Return Position.Below
                Else
                    Return Position.Above
                End If
            Else
                'compute cross point
                'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l4.Points(1).Elevation + (xCrossPoint - l4.Points(1).Offset) * tanL4
                xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l4.Points(1).Elevation + l4.Points(1).Offset * tanL4) / (tanL4 - tanLink)
                yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
                Return Position.CrossL4
            End If
        Else
            'compute cross point
            'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l3.Points(1).Elevation + (xCrossPoint - l3.Points(1).Offset) * tanL3
            xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l3.Points(1).Elevation + l3.Points(1).Offset * tanL3) / (tanL3 - tanLink)
            yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
            Return Position.CrossL3
        End If
        '----------------------------------------------------------------------------------------------

    End Function

    Private Function isPointBelowL3(ByVal xPt As Double, ByVal yPt As Double, ByRef l3 As Link) As Boolean
        Dim yOnl3 = l3.Points(1).Elevation + (l3.Points(0).Elevation - l3.Points(1).Elevation) / (l3.Points(0).Offset - l3.Points(1).Offset) * (xPt - l3.Points(1).Offset)

        If yPt > yOnl3 Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Function isPointBelowL4(ByVal xPt As Double, ByVal yPt As Double, ByRef l4 As Link) As Boolean
        Dim yOnl4 = l4.Points(1).Elevation + (l4.Points(0).Elevation - l4.Points(1).Elevation) / (l4.Points(0).Offset - l4.Points(1).Offset) * (xPt - l4.Points(1).Offset)

        If yPt > yOnl4 Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Sub CreateMillLevelShape(ByRef pointList As List(Of Point), ByRef corridorLinks As LinkCollection, ByRef corridorShapes As ShapeCollection, code As String, isLayoutModeAndUseProfile As Boolean)
        Dim links(0 To pointList.Count - 1) As Link
        Dim index = 0
        Dim pointsOfLink(1) As Point

        While (index < pointList.Count - 1)
            pointsOfLink(0) = pointList(index)
            pointsOfLink(1) = pointList(index + 1)
            links(index) = corridorLinks.Add(pointsOfLink, "")
            index = index + 1
        End While

        pointsOfLink(0) = pointList(index)
        pointsOfLink(1) = pointList(0)
        links(index) = corridorLinks.Add(pointsOfLink, "")

        Dim millLevelShape As Autodesk.Civil.DatabaseServices.Shape = corridorShapes.Add(links, "")
        If (isLayoutModeAndUseProfile) Then
            millLevelShape.Codes.TryAdd(Codes.Mill.Code)
            millLevelShape.Codes.TryAdd(Codes.Level.Code)
        Else
            millLevelShape.Codes.TryAdd(code)
        End If
    End Sub

    Private Sub CreateMillLevelShape(ByRef pointArray() As Point, ByRef p5 As Point, ByRef p4 As Point, ByRef p6 As Point, ByRef l3 As Link, ByRef l4 As Link, ByRef corridorPoints As PointCollection, ByRef corridorLinks As LinkCollection, ByRef corridorShapes As ShapeCollection, isLayoutModeAndUseProfile As Boolean)
        Dim pointList = New List(Of Point)
        Dim p5Temp = p5
        Dim p4Temp = p4
        Dim p6Temp = p6

        Dim index = 0
        Dim isMill = True
        Dim isMillLevelHasBeenDecided = False
        Dim p5TempFlag = True 'Use to track whether we should include p5 into the point loop
        While index < pointArray.Length
            Dim xCrossPoint As Double
            Dim yCrossPoint As Double
            Dim pos As Position

            If (index < pointArray.Length - 1) Then
                pos = LinkPositionToL3L4(pointArray(index), pointArray(index + 1), l3, l4, xCrossPoint, yCrossPoint)
            Else
                'We find final point loop to create a shape
                pointList.Add(pointArray(index))
                pointList.Add(p6Temp)
                pointList.Add(p4Temp)
                If (p5TempFlag = True) Then
                    pointList.Add(p5Temp)
                    p5TempFlag = False
                End If
                If (isPointBelowL4(pointArray(index).Offset, pointArray(index).Elevation, l4) = True) Then
                    CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                Else
                    CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                End If
            End If

            If (index = pointArray.Length - 2 And (pos = Position.Above Or pos = Position.Below)) Then
                'We find final point loop to create a shape
                pointList.Add(pointArray(index))
                pointList.Add(pointArray(index + 1))
                pointList.Add(p6Temp)
                pointList.Add(p4Temp)
                If (p5TempFlag = True) Then
                    pointList.Add(p5Temp)
                    p5TempFlag = False
                End If

                If (isMillLevelHasBeenDecided = True) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL4(pointArray(index).Offset, pointArray(index).Elevation, l4) = True) Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    End If
                End If
                Exit While
            End If

            If (pos = Position.Above) Then
                If (Not isMillLevelHasBeenDecided) Then
                    isMill = False
                End If
                pointList.Add(pointArray(index))
                index = index + 1
                Continue While
            End If

            If (pos = Position.Below) Then
                If (Not isMillLevelHasBeenDecided) Then
                    isMill = True
                End If
                pointList.Add(pointArray(index))
                index = index + 1
                Continue While
            End If

            If (pos = Position.CrossL3) Then
                'We find a point loop to create a shape
                pointList.Add(pointArray(index))
                Dim newPt = corridorPoints.Add(xCrossPoint, yCrossPoint, "")
                pointList.Add(newPt)
                pointList.Add(p5Temp)

                If (isMillLevelHasBeenDecided) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL3(pointArray(index).Offset, pointArray(index).Elevation, l3) = True) Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    End If
                End If

                p5Temp = newPt
                pointList.clear()
                index = index + 1
                isMillLevelHasBeenDecided = False
                Continue While
            End If

            If (pos = Position.CrossL4) Then
                'We find a point loop to create a shape
                pointList.Add(pointArray(index))
                Dim newPt = corridorPoints.Add(xCrossPoint, yCrossPoint, "")
                pointList.Add(newPt)
                pointList.Add(p4Temp)
                If (p5TempFlag = True) Then
                    pointList.Add(p5Temp)
                    p5TempFlag = False
                End If
                If (isMillLevelHasBeenDecided) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL4(pointArray(index).Offset, pointArray(index).Elevation, l4) = True) Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    End If
                End If

                p4Temp = newPt
                pointList.clear()
                index = index + 1
                isMillLevelHasBeenDecided = False
                Continue While
            End If

        End While
    End Sub
End Class
