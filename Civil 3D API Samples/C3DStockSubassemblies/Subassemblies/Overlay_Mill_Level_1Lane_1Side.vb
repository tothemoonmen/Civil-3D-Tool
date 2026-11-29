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

Public Class Overlay_Mill_Level_1Lane_1Side
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: Overlay_Mill_Level_1Lane_1Side
    '
    '   Description: The Overlay_Mill_Level_1Lane_1Side subassembly is used to add an overlay
    '                layer on an existing uncrowned corridor or ramp, with milling and leveling
    '                layer added As required.
    '
    ' Logical Names: Name                    Type           Optional   Default value    Description
    '                ------------------------------------------------------------------------
    '                TargetHA_IEOL           Alignment      yes        none             Name of the alignment defining the offset of the inside edge of lane at each station along the corridor
    '                TargetHA_Width          Alignment      yes        none             Name of the alignment defining the offset of the outside edge of lane at each station along the corridor
    '                TargetDTM               Surface        no         none             The existing road surface
    '                TargetHA_IEOEL          Alignment      yes        none             Name of the alignment defining the offset of the inside edge of existing lane at each station along the corridor
    '                TargetHA_OEOEL          Alignment      yes        none             Name of the alignment defining the offset of the outside edge of existing lane at each station along the corridor

    '    Parameters: Name                          Type     Optional   Default Value    Description
    '                -------------------------------------------------------------------------
    '                Side                          long     no         Right            Specifies side to place SA on
    '                OverlayDepth                  double   no         0.3              The thickness of the overlay layer
    '                OverlaySlopeOptions           long     no         3                Specifies (a) User Defined With Flapping (b) Match slope (c) Outside  lane superelevation (d) User Defined Without Flapping
    '                DefaultSlope                  double   no         -0.02            Specifies user defined slope
    '                IEOLOffset                    double   no         0.0              Offset of the inside edge of lane
    '                LaneWidth                     double   no         12.0             Width of lane
    '                DesignLaneWidthSameAsExisting long     no         Yes              Specifies design lane width same as existing lane width
    '                InsideEdgeOfExistingLane      double   yes        0.0              Offset of the inside edge of existing lane
    '                OutsideEdgeOfExistingLane     double   yes        12.0             Offset of the outside edge of existing lane
    '                UseProfileOptions             long     no         0                Specifies the elevation (a) Minimum Level Depth (b) Use Profile (c) Ping to previous
    '                MinLevelDepth                 double   yes        0.6              The minimum vertical depth of leveling
    '                MinMillDepth                  double   no         0.3              The minimum vertical clearance below the existing surface and the bottom of the overlay layer
    '                SlopeTolerance                double   no         0.005            The value that the Overlay Slope is allowed vary from its design value
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDefault = Utilities.Right
    Private Const OverlaySlopeOptionsDefault = 3
    Private Const SlopeDefault = -0.02
    Private Const IEOLOffset = 0.0#
    Private Const LaneWidthDefault = 12.0#
    Private Const UseEdgeOfExistingLaneDefault = 0
    Private Const UseProfileOptionsDefault = 1
    Private Const MinimumLevelDepthDefault = 0.6
    Private Const MinimumMillDepthDefault = 0.3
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
        oParamLong.DisplayName = "12583"

        oParamLong = oParamsLong.Add("TargetHA_IEOL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12584"

        oParamLong = oParamsLong.Add("TargetHA_Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12585"

        oParamLong = oParamsLong.Add("TargetHA_IEOEL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "14009"

        oParamLong = oParamsLong.Add("TargetHA_OEOEL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "14010"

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
        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("OverlayDepth", OverlayDepthDefault)
        oParamsLong.Add("OverlaySlopeOptions", OverlaySlopeOptionsDefault)
        oParamsDouble.Add("DefaultSlope", SlopeDefault)
        oParamsDouble.Add("IEOLOffset", IEOLOffset)
        oParamsDouble.Add("LaneWidth", LaneWidthDefault)
        oParamsLong.Add("DesignLaneWidthSameAsExisting", UseEdgeOfExistingLaneDefault)
        oParamsDouble.Add("InsideEdgeOfExistingLane", IEOLOffset)
        oParamsDouble.Add("OutsideEdgeOfExistingLane", IEOLOffset + LaneWidthDefault)
        oParamsLong.Add("UseProfileOptions", UseProfileOptionsDefault)
        oParamsDouble.Add("MinLevelDepth", MinimumLevelDepthDefault)
        oParamsDouble.Add("MinMillDepth", MinimumMillDepthDefault)
        oParamsDouble.Add("SlopeTolerance", SlopeToleranceDefault)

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

        oParam = oParamsDouble.Add("Corrected Cross Slope", SlopeDefault)
        oParam.DisplayName = "12582"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("EG Slope", EGSlope)
        oParam.DisplayName = "12586"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Outside Edge of Lane Offset", IEOLOffset + LaneWidthDefault)
        oParam.DisplayName = "14026"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the Overlay_Mill_Level_1Lane_1Side
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Long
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

        Dim dIEOLOffset As Double
        Try
            dIEOLOffset = oParamsDouble.Value("IEOLOffset")
        Catch
            dIEOLOffset = IEOLOffset
        End Try

        Dim dLaneWidth As Double
        Try
            dLaneWidth = oParamsDouble.Value("LaneWidth")
        Catch
            dLaneWidth = LaneWidthDefault
        End Try

        If dLaneWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Lane Width should be greater than zero", "Overlay_Mill_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim dOEOLOffset As Double
        dOEOLOffset = (dIEOLOffset + dLaneWidth) * dFlip
        dIEOLOffset = dIEOLOffset * dFlip

        Dim vUseEdgeOfExistingLane As Double
        Try
            vUseEdgeOfExistingLane = oParamsLong.Value("DesignLaneWidthSameAsExisting")
        Catch
            vUseEdgeOfExistingLane = UseEdgeOfExistingLaneDefault
        End Try

        Dim dInsideEdgeOfExistingLane As Double
        Try
            dInsideEdgeOfExistingLane = oParamsDouble.Value("InsideEdgeOfExistingLane")
        Catch
            dInsideEdgeOfExistingLane = IEOLOffset
        End Try

        Dim dOutsideEdgeOfExistingLane As Double
        Try
            dOutsideEdgeOfExistingLane = oParamsDouble.Value("OutsideEdgeOfExistingLane")
        Catch
            dOutsideEdgeOfExistingLane = IEOLOffset + LaneWidthDefault
        End Try

        Dim dDefaultSlope As Double
        Try
            dDefaultSlope = oParamsDouble.Value("DefaultSlope")
        Catch
            dDefaultSlope = SlopeDefault
        End Try

        If (dDefaultSlope >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Ideal Cross Slope is too large. Please select a value less than 1000000:1.", "Overlay_Mill_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim dOverlayDepth As Double
        Try
            dOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            dOverlayDepth = OverlayDepthDefault
        End Try

        If dOverlayDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Overlay Depth should be greater than zero", "Overlay_Mill_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim dMinimumLevelDepth As Double
        Try
            dMinimumLevelDepth = oParamsDouble.Value("MinLevelDepth")
        Catch
            dMinimumLevelDepth = MinimumLevelDepthDefault
        End Try

        If dMinimumLevelDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Minimum Level Depth should be greater than or equal to zero", "Overlay_Mill_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim dMinimumMillDepth As Double
        Try
            dMinimumMillDepth = oParamsDouble.Value("MinMillDepth")
        Catch
            dMinimumMillDepth = MinimumMillDepthDefault
        End Try

        If dMinimumMillDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Minimum Mill Depth should be greater than or equal to zero", "Overlay_Mill_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim vUseProfileOptions As Long
        Try
            vUseProfileOptions = oParamsLong.Value("UseProfileOptions")
        Catch
            vUseProfileOptions = UseProfileOptionsDefault
        End Try

        Dim vOverlaySlopeOption As Long
        Try
            vOverlaySlopeOption = oParamsLong.Value("OverlaySlopeOptions")
        Catch
            vOverlaySlopeOption = OverlaySlopeOptionsDefault
        End Try

        Dim dSlopeTolerance As Double
        Try
            dSlopeTolerance = oParamsDouble.Value("SlopeTolerance")
        Catch
            dSlopeTolerance = SlopeToleranceDefault
        End Try

        If (dSlopeTolerance < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Slope Tolerance should be greater than or equal to zero", "Overlay_Mill_Level_1Lane_1Side")
            Exit Sub
        End If

        If (dSlopeTolerance >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Slope Tolerance is too large", "Overlay_Mill_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim oOrigin As New PointInMem ' declare the origin point for write it back into input parameters

        Dim dHorzArray(0 To 8) As Double ' save p1 - p8
        Dim dVertArray(0 To 8) As Double
        Dim ptArr() As PointInMem ' save all point along surface

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim dDesignSlope As Double = dDefaultSlope
        Dim dExistSlope As Double = dDefaultSlope
        Dim controlPoint As New PointInMem
        Dim dClearance As Double = dMinimumMillDepth
        If (corridorState.Mode = CorridorMode.Layout) Then
            'in layout model,default dDesignSlope
            dDesignSlope = dDefaultSlope

            dHorzArray(1) = 0
            dVertArray(1) = 0

            dHorzArray(2) = dOEOLOffset - dIEOLOffset
            dVertArray(2) = dVertArray(1) + dDesignSlope * Abs(dHorzArray(2) - dHorzArray(1))

            dHorzArray(3) = dHorzArray(1)
            dVertArray(3) = dVertArray(1) - dOverlayDepth

            dHorzArray(4) = dHorzArray(2)
            dVertArray(4) = dVertArray(2) - dOverlayDepth

            dHorzArray(7) = dHorzArray(3)
            dVertArray(7) = dVertArray(3) - dMinimumLevelDepth

            dHorzArray(8) = dHorzArray(4)
            dVertArray(8) = dVertArray(4) - dMinimumLevelDepth

            dHorzArray(5) = dHorzArray(7)
            dVertArray(5) = dVertArray(7) + dMinimumMillDepth

            dHorzArray(6) = dHorzArray(8)
            dVertArray(6) = dVertArray(8) + dMinimumMillDepth

            ReDim ptArr(0 To 1)

            ptArr(0) = New PointInMem
            ptArr(0).Offset = dHorzArray(5)
            ptArr(0).Elevation = dVertArray(5)
            ptArr(1) = New PointInMem
            ptArr(1).Offset = dHorzArray(6)
            ptArr(1).Elevation = dVertArray(6)
        Else
            ' Corridor mode
            'Calculate the existing slope
            Dim oSurfaceId As ObjectId

            Try
                oSurfaceId = corridorState.ParamsSurface.Value("TargetDTM")
            Catch
                oSurfaceId = Nothing
            End Try

            If oSurfaceId = Nothing Then
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Target Surface", "Overlay_Mill_Level_1Lane_1Side")
                Exit Sub
            End If

            Dim oIEOLOffsetTarget As WidthOffsetTarget
            Try
                oIEOLOffsetTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_IEOL")
            Catch
                oIEOLOffsetTarget = Nothing
            End Try

            Dim oWidthTarget As WidthOffsetTarget
            Try
                oWidthTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_Width")
            Catch
                oWidthTarget = Nothing
            End Try

            Dim oInsideEdgeOfExistingLaneTarget As WidthOffsetTarget
            Try
                oInsideEdgeOfExistingLaneTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_IEOEL")
            Catch
                oInsideEdgeOfExistingLaneTarget = Nothing
            End Try

            Dim oOutsideEdgeOfExistingLaneTarget As WidthOffsetTarget
            Try
                oOutsideEdgeOfExistingLaneTarget = corridorState.ParamsOffsetTarget.Value("TargetHA_OEOEL")
            Catch
                oOutsideEdgeOfExistingLaneTarget = Nothing
            End Try

            Dim oAlignment As Alignment
            Dim oAlignmentId As ObjectId
            Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

            Dim dXOnTarget As Double
            Dim dYOnTarget As Double
            If Not oIEOLOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oIEOLOffsetTarget, dIEOLOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Inside Edge of Lane Offset Target", "Overlay_Mill_Level_1Lane_1Side")
                End If
            End If

            If oWidthTarget Is Nothing Then
                dOEOLOffset = dIEOLOffset + dLaneWidth * dFlip
            Else
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oWidthTarget, dOEOLOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Lane Width Target", "Overlay_Mill_Level_1Lane_1Side")
                End If
            End If

            Dim dIEOLElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dIEOLOffset, dIEOLElevation)
            Dim dOEOLElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dOEOLOffset, dOEOLElevation)

            If (vSide = Utilities.Left And (dOEOLOffset - dIEOLOffset) > -0.00001 Or vSide = Utilities.Right And (dIEOLOffset - dOEOLOffset) > -0.00001) Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Lane Width", "Overlay_Mill_Level_1Lane_1Side")
                Exit Sub
            End If

            Dim dInsideSamplePtOffset As Double
            dInsideSamplePtOffset = dIEOLOffset
            If vUseEdgeOfExistingLane = 1 Then 'No
                dInsideSamplePtOffset = dInsideEdgeOfExistingLane * dFlip
                If Not oInsideEdgeOfExistingLaneTarget Is Nothing Then
                    If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oInsideEdgeOfExistingLaneTarget, dInsideSamplePtOffset, dXOnTarget, dYOnTarget) Then
                    Else
                        'recordwarning
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Inside Edge of Existing Lane Offset Target", "Overlay_Level_1Lane_1Side")
                    End If
                End If
            End If

            Dim dOutsideSamplePtOffset As Double
            dOutsideSamplePtOffset = dOEOLOffset
            If vUseEdgeOfExistingLane = 1 Then 'No
                dOutsideSamplePtOffset = dOutsideEdgeOfExistingLane * dFlip
                If Not oOutsideEdgeOfExistingLaneTarget Is Nothing Then
                    If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oOutsideEdgeOfExistingLaneTarget, dOutsideSamplePtOffset, dXOnTarget, dYOnTarget) Then
                    Else
                        'recordwarning
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Edge of Existing Lane Offset Target", "Overlay_Level_1Lane_1Side")
                    End If
                End If
            End If

            If (vSide = Utilities.Left And (dOutsideSamplePtOffset - dInsideSamplePtOffset) > -0.00001 Or vSide = Utilities.Right And (dInsideSamplePtOffset - dOutsideSamplePtOffset) > -0.00001) Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Width from inside edge to outside edge of existing lane", "Overlay_Level_1Lane_1Side")
                Exit Sub
            End If

            Dim dInsideSamplePtElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dInsideSamplePtOffset, dInsideSamplePtElevation)
            Dim dOutsideSamplePtElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dOutsideSamplePtOffset, dOutsideSamplePtElevation)

            dExistSlope = (dOutsideSamplePtElevation - dInsideSamplePtElevation) / Abs(dOutsideSamplePtOffset - dInsideSamplePtOffset)

            Dim oSampleBeginPoint As New PointInMem
            oSampleBeginPoint.Offset = dIEOLOffset
            oSampleBeginPoint.Elevation = dIEOLElevation
            oSampleBeginPoint.Station = corridorState.CurrentStation

            Dim oSampleEndPoint As New PointInMem
            oSampleEndPoint.Offset = dOEOLOffset
            oSampleEndPoint.Elevation = dOEOLElevation
            oSampleEndPoint.Station = corridorState.CurrentStation

            Dim arrSampledSectionLinks As SampledSectionLinkCollection
            arrSampledSectionLinks = corridorState.SampleSection(oSurfaceId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)

            '----------------------------------------------------------------------------
            'get the number of link on the existing surface between inside trim point and outside trim point
            Dim iNumLinksOnSurface As Integer = 0
            Dim oSampledSectionLink As SampledSectionLink
            For Each oSampledSectionLink In arrSampledSectionLinks
                iNumLinksOnSurface = iNumLinksOnSurface + 1
            Next

            ReDim ptArr(0 To iNumLinksOnSurface)
            ptArr(0) = New PointInMem
            ptArr(0).Offset = dIEOLOffset - oOrigin.Offset
            ptArr(0).Elevation = dIEOLElevation - oOrigin.Elevation

            Dim iIndex As Integer = 1
            For Each oSampledSectionLink In arrSampledSectionLinks
                ptArr(iIndex) = New PointInMem
                ptArr(iIndex).Offset = oSampledSectionLink.EndPointOffset - oOrigin.Offset
                ptArr(iIndex).Elevation = oSampledSectionLink.EndPointElevation - oOrigin.Elevation
                iIndex = iIndex + 1
            Next

            dIEOLOffset = dIEOLOffset - oOrigin.Offset
            dOEOLOffset = dOEOLOffset - oOrigin.Offset
            dIEOLElevation = dIEOLElevation - oOrigin.Elevation
            dOEOLElevation = dOEOLElevation - oOrigin.Elevation

            dHorzArray(1) = dIEOLOffset
            dHorzArray(2) = dOEOLOffset
            dHorzArray(3) = dHorzArray(1)
            dHorzArray(4) = dHorzArray(2)
            dHorzArray(5) = dHorzArray(1)
            dHorzArray(6) = dHorzArray(2)
            dHorzArray(7) = dHorzArray(1)
            dHorzArray(8) = dHorzArray(2)
            dVertArray(5) = dIEOLElevation
            dVertArray(6) = dOEOLElevation

            ' Get design slope by Overlay Slope Options
            Dim dSuperSlope As Double
            dSuperSlope = Utilities.GetSuperSlope(vOverlaySlopeOption, vSide, oAlignment, corridorState, dDefaultSlope)
            dDesignSlope = Utilities.GetDesignSlopeFromOverlaySlopeOption(vOverlaySlopeOption, dDefaultSlope, dExistSlope, dSuperSlope, dSlopeTolerance)

            Dim referencePoint As New PointInMem
            referencePoint.Offset = dHorzArray(5)
            referencePoint.Elevation = dVertArray(5) - 100 * 0.3
            Utilities.GetControlPointByPointAndSlope(referencePoint, dDesignSlope, ptArr, False, controlPoint)

            dVertArray(7) = controlPoint.Elevation - dMinimumMillDepth - Abs(controlPoint.Offset - dHorzArray(5)) * dDesignSlope
            dVertArray(8) = dVertArray(7) + Abs(dHorzArray(8) - dHorzArray(7)) * dDesignSlope

            ' Use Profile Options
            If (vUseProfileOptions = 1) Then 'Use profile
                Dim oInsideProfileId As ObjectId
                oInsideProfileId = corridorState.CurrentProfileId
                Dim oInsideProfile As Profile
                oInsideProfile = tm.GetObject(oInsideProfileId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                Dim dProfileElevation As Double
                dProfileElevation = oInsideProfile.ElevationAt(corridorState.CurrentStation)

                dVertArray(1) = dProfileElevation - oOrigin.Elevation
                dVertArray(2) = dVertArray(1) + Abs(dHorzArray(2) - dHorzArray(1)) * dDesignSlope
                dVertArray(3) = dVertArray(1) - dOverlayDepth
                dVertArray(4) = dVertArray(2) - dOverlayDepth
            ElseIf (vUseProfileOptions = 2) Then 'Ping to previous
                dVertArray(1) = 0
                dVertArray(2) = dVertArray(1) + Abs(dHorzArray(2) - dHorzArray(1)) * dDesignSlope
                dVertArray(3) = dVertArray(1) - dOverlayDepth
                dVertArray(4) = dVertArray(2) - dOverlayDepth
            ElseIf (vUseProfileOptions = 0) Then 'Minimun level depth
                dVertArray(3) = dVertArray(7) + dMinimumLevelDepth
                dVertArray(4) = dVertArray(8) + dMinimumLevelDepth
                dVertArray(1) = dVertArray(3) + dOverlayDepth
                dVertArray(2) = dVertArray(4) + dOverlayDepth
            End If
        End If

        If dVertArray(3) - dVertArray(7) < -0.00001 Then
            Utilities.RecordWarning(corridorState, CorridorError.None, "Overlay is below the milling datum. Please confirm the correct modification in Rehab Manager and settings in Subassembly.", "Overlay_Mill_Level_1Lane_1Side")
            dVertArray(7) = dVertArray(3) - dMinimumMillDepth
            dVertArray(8) = dVertArray(4) - dMinimumMillDepth

            'update minimun clearance for output
            dClearance = controlPoint.Elevation - (dVertArray(7) + Abs(controlPoint.Offset - dHorzArray(7)) * dDesignSlope)
        End If

        'Add output parameter
        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Corrected Cross Slope", dDesignSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12582"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("EG Slope", dExistSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12586"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Outside Edge of Lane Offset", (dOEOLOffset + oOrigin.Offset) / dFlip)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "14026"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If

        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point

        'Add points
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.EOV.Code)
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.EOV.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.EOVOverlay.Code)
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.EOVOverlay.Code)

        Dim oLinkPointArray(1) As Point
        Dim oLink1 As Link

        'Add shape S1
        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLink1 = oCorridorLinks.Add(oLinkPointArray, "")
        'If the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink1.Codes.TryAdd(Codes.Top.Code)
            oLink1.Codes.TryAdd(Codes.Pave.Code)
        End If

        Dim oLink2 As Link
        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint3
        oLink2 = oCorridorLinks.Add(oLinkPointArray, Codes.Overlay.Code)

        Dim oLink3 As Link
        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint1
        oLink3 = oCorridorLinks.Add(oLinkPointArray, Codes.Overlay.Code)

        Dim oLink4 As Link
        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint4
        oLink4 = oCorridorLinks.Add(oLinkPointArray, Codes.Overlay.Code)

        Dim oShapeLinkArray(3) As Link
        oShapeLinkArray(0) = oLink1
        oShapeLinkArray(1) = oLink4
        oShapeLinkArray(2) = oLink2
        oShapeLinkArray(3) = oLink3

        corridorShapes.Add(oShapeLinkArray, Codes.Overlay.Code)

        'Add shape S2
        Dim oPoint7 As Point
        Dim oPoint8 As Point
        oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.EOVMillingInner.Code)
        oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), Codes.EOVMillingOuter.Code)

        Dim oLink5 As Link
        oLinkPointArray(0) = oPoint7
        oLinkPointArray(1) = oPoint3
        oLink5 = oCorridorLinks.Add(oLinkPointArray, Codes.Level.Code)

        Dim oLink6 As Link
        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint8
        oLink6 = oCorridorLinks.Add(oLinkPointArray, Codes.Level.Code)

        Dim oLink9 As Link
        oLinkPointArray(0) = oPoint8
        oLinkPointArray(1) = oPoint7
        oLink9 = oCorridorLinks.Add(oLinkPointArray, "")
        oLink9.Codes.TryAdd(Codes.Level.Code)
        oLink9.Codes.TryAdd(Codes.Mill.Code)
        oLink9.Codes.TryAdd(Codes.Datum.Code)

        Dim oLink2Rev As Link
        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint4
        oLink2Rev = oCorridorLinks.Add(oLinkPointArray, "")

        oShapeLinkArray(0) = oLink2Rev
        oShapeLinkArray(1) = oLink6
        oShapeLinkArray(2) = oLink9
        oShapeLinkArray(3) = oLink5
        corridorShapes.Add(oShapeLinkArray, Codes.Level.Code)


        'Add shape S3
        Dim iLength As Integer = ptArr.Length
        Dim oPointArray(0 To iLength - 1) As Point
        Dim iLoop As Integer
        For iLoop = 0 To iLength - 1
            oPointArray(iLoop) = corridorPoints.Add(ptArr(iLoop).Offset, ptArr(iLoop).Elevation, "")
        Next

        Dim oLink7 As Link
        oLinkPointArray(0) = oPointArray(iLength - 1) ' P6
        oLinkPointArray(1) = oPoint8
        oLink7 = oCorridorLinks.Add(oLinkPointArray, Codes.Mill.Code)

        Dim oLink8 As Link
        oLinkPointArray(0) = oPoint7
        oLinkPointArray(1) = oPointArray(0) ' P5
        oLink8 = oCorridorLinks.Add(oLinkPointArray, Codes.Mill.Code)

        Dim links(0 To iLength + 1) As Link
        For iLoop = 0 To iLength - 2
            oLinkPointArray(0) = oPointArray(iLoop)
            oLinkPointArray(1) = oPointArray(iLoop + 1)
            links(iLoop) = oCorridorLinks.Add(oLinkPointArray, "")
        Next

        links(iLength - 1) = oLink7
        links(iLength) = oLink9
        links(iLength + 1) = oLink8
        corridorShapes.Add(links, Codes.Mill.Code)

        'Add these output parameters for getting control point information, and these output parameters will not show up in UI
        If corridorState.Mode = CorridorMode.Design Then
            Dim oParamClearance As ParamDouble
            oParamClearance = oParamsDouble.Add("Minimum Clearance", -dClearance)
            If Not oParamClearance Is Nothing Then
                oParamClearance.DisplayName = "14029"
                oParamClearance.Access = ParamAccessType.Output
                oParamClearance.TypeInfo = TypeInfoDouble.Double
            End If

            oParamClearance = oParamsDouble.Add("Minimum Level Depth", dVertArray(3) - dVertArray(7))
            If Not oParamClearance Is Nothing Then
                oParamClearance.DisplayName = "14032"
                oParamClearance.Access = ParamAccessType.Output
                oParamClearance.TypeInfo = TypeInfoDouble.Double
            End If

            Dim iIndex As Integer = 0
            Dim pt As Point
            For Each pt In corridorPoints
                If Abs(controlPoint.Offset - pt.Offset) < 0.00001 And Abs(controlPoint.Elevation - pt.Elevation) < 0.00001 Then
                    Exit For
                End If
                iIndex = iIndex + 1
            Next

            Dim oParamIndex As ParamLong
            oParamIndex = oParamsLong.Add("Control Point Index", iIndex)
            If Not oParamIndex Is Nothing Then
                oParamIndex.DisplayName = "14035"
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
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("OverlayDepth", dOverlayDepth)
        oParamsLong.Add("OverlaySlopeOptions", vOverlaySlopeOption)
        oParamsDouble.Add("DefaultSlope", dDefaultSlope)
        oParamsDouble.Add("IEOLOffset", (dIEOLOffset + oOrigin.Offset) / dFlip)
        oParamsDouble.Add("LaneWidth", Abs(dOEOLOffset - dIEOLOffset))
        oParamsLong.Add("DesignLaneWidthSameAsExisting", vUseEdgeOfExistingLane)
        oParamsDouble.Add("InsideEdgeOfExistingLane", dInsideEdgeOfExistingLane / dFlip)
        oParamsDouble.Add("OutsideEdgeOfExistingLane", dOutsideEdgeOfExistingLane / dFlip)
        oParamsLong.Add("UseProfileOptions", vUseProfileOptions)
        oParamsDouble.Add("MinLevelDepth", dMinimumLevelDepth)
        oParamsDouble.Add("MinMillDepth", dMinimumMillDepth)
        oParamsDouble.Add("SlopeTolerance", dSlopeTolerance)
    End Sub
End Class
