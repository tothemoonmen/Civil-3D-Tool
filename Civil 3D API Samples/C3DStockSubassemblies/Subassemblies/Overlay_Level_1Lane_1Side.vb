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

Public Class Overlay_Level_1Lane_1Side
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: Overlay_Level_1Lane_1Side
    '
    '   Description: The Overlay_Level_1Lane_1Side subassembly is used to add an overlay
    '                layer on an existing uncrowned corridor or ramp, with leveling
    '                layer added As required.
    '
    ' Logical Names: Name                    Type           Optional   Default value    Description
    '                ------------------------------------------------------------------------
    '                TargetHA_IEOL           Alignment      yes        none             Name of the alignment defining the offset of the inside edge of lane at each station along the corridor
    '                TargetHA_Width          Alignment      yes        none             Name of the alignment defining the offset of the outside edge of lane at each station along the corridor
    '                TargetDTM               Surface        no         none             The existing road surface
    '                TargetHA_IEOEL          Alignment      yes        none             Name of the alignment defining the offset of the inside edge of existing lane at each station along the corridor
    '                TargetHA_OEOEL          Alignment      yes        none             Name of the alignment defining the offset of the outside edge of existing lane at each station along the corridor

    '    Parameters: Name                            Type     Optional   Default Value    Description
    '                -------------------------------------------------------------------------
    '                Side                            long     no         Right            Specifies side to place SA on
    '                OverlayDepth                    double   no         0.3              The thickness of the overlay layer
    '                OverlaySlopeOptions             long     no         3                Specifies (a) User Defined With Flapping (b) Match slope (c) Outside  lane superelevation (d) User Defined Without Flapping
    '                DefaultSlope                    double   no         -0.02            Specifies user defined slope
    '                IEOLOffset                      double   no         0.0              Offset of the inside edge of lane
    '                LaneWidth                       double   no         12.0             Width of lane
    '                DesignLaneWidthSameAsExisting   long     no         Yes              Specifies design lane width same as existing lane width
    '                InsideEdgeOfExistingLane        double   yes        0.0              Offset of the inside edge of existing lane
    '                OutsideEdgeOfExistingLane       double   yes        12.0             Offset of the outside edge of existing lane
    '                UseProfileOptions               long     no         0                Specifies the elevation (a) Minimum Level Depth (b) Use Profile (c) Ping to previous
    '                MinLevelDepth                   double   yes        0.3              The minimum level depth between the existing surface and the bottom of the overlay layer
    '                SlopeTolerance                  double   no         0.005            The value that the Overlay Slope is allowed vary from its design value
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDefault = Utilities.Right
    Private Const OverlaySlopeOptionsDefault = 3
    Private Const SlopeDefault = -0.02
    Private Const IEOLOffsetDefault = 0.0#
    Private Const LaneWidthDefault = 12.0#
    Private Const UseEdgeOfExistingLaneDefault = 0
    Private Const UseProfileOptionsDefault = 1
    Private Const MinLevelDepthDefault = 0.3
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
        oParamLong.DisplayName = "12528"

        oParamLong = oParamsLong.Add("TargetHA_IEOL", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12529"

        oParamLong = oParamsLong.Add("TargetHA_Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12530"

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
        oParamsDouble.Add("IEOLOffset", IEOLOffsetDefault)
        oParamsDouble.Add("LaneWidth", LaneWidthDefault)
        oParamsLong.Add("DesignLaneWidthSameAsExisting", UseEdgeOfExistingLaneDefault)
        oParamsDouble.Add("InsideEdgeOfExistingLane", IEOLOffsetDefault)
        oParamsDouble.Add("OutsideEdgeOfExistingLane", IEOLOffsetDefault + LaneWidthDefault)
        oParamsLong.Add("UseProfileOptions", UseProfileOptionsDefault)
        oParamsDouble.Add("MinLevelDepth", MinLevelDepthDefault)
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
        oParam.DisplayName = "12527"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("EG Slope", EGSlope)
        oParam.DisplayName = "12531"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Outside Edge of Lane Offset", IEOLOffsetDefault + LaneWidthDefault)
        oParam.DisplayName = "14026"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the Overlay_Level_1Lane_1Side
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
            dIEOLOffset = IEOLOffsetDefault
        End Try

        Dim dLaneWidth As Double
        Try
            dLaneWidth = oParamsDouble.Value("LaneWidth")
        Catch
            dLaneWidth = LaneWidthDefault
        End Try

        If dLaneWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Lane Width should be greater than zero", "Overlay_Level_1Lane_1Side")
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
            dInsideEdgeOfExistingLane = IEOLOffsetDefault
        End Try

        Dim dOutsideEdgeOfExistingLane As Double
        Try
            dOutsideEdgeOfExistingLane = oParamsDouble.Value("OutsideEdgeOfExistingLane")
        Catch
            dOutsideEdgeOfExistingLane = IEOLOffsetDefault + LaneWidthDefault
        End Try

        Dim dDefaultSlope As Double
        Try
            dDefaultSlope = oParamsDouble.Value("DefaultSlope")
        Catch
            dDefaultSlope = SlopeDefault
        End Try

        If (dDefaultSlope >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Ideal Cross Slope is too large. Please select a value less than 1000000:1.", "Overlay_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim dOverlayDepth As Double
        Try
            dOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            dOverlayDepth = OverlayDepthDefault
        End Try

        If dOverlayDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Overlay Depth should be greater than zero", "Overlay_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim dHorzArray(0 To 6) As Double
        Dim dVertArray(0 To 6) As Double

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '----------------------------------------------------------------------------
        'detemine codes for L5, L6 based on the value of dMinLevelDepth
        Dim dMinLevelDepth As Double
        Try
            dMinLevelDepth = oParamsDouble.Value("MinLevelDepth")
        Catch
            dMinLevelDepth = MinLevelDepthDefault
        End Try

        If dMinLevelDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Minimum Level Depth should be greater than or equal to zero", "Overlay_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim sLevelOrMill As String
        If (dMinLevelDepth >= 0) Then
            sLevelOrMill = "Level"
        Else
            sLevelOrMill = "Mill"
        End If

        ' OverlayMillAndLevel1 dimensions
        Dim vUseProfile As Long
        Try
            vUseProfile = oParamsLong.Value("UseProfileOptions")
        Catch
            vUseProfile = UseProfileOptionsDefault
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Slope Tolerance should be greater than or equal to zero", "Overlay_Level_1Lane_1Side")
            Exit Sub
        End If

        If (dSlopeTolerance >= 1000000) Then 'it's an infinite value, it shows "vertical" in UI
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Slope Tolerance is too large", "Overlay_Level_1Lane_1Side")
            Exit Sub
        End If

        Dim oOrigin As New PointInMem ' declare the origin point for write it back into input parameters

        'define codes for points and links
        Dim sPointCodesArray(0 To 2) As String
        Dim sLinkCodesArray(0 To 3, 0 To 1) As String
        Dim sShapeCodesArray(0 To 2) As String

        FillCodesFromTable(sPointCodesArray, sLinkCodesArray, sLevelOrMill, sShapeCodesArray)

        'some dynamic array
        Dim oPointArray() As Point
        Dim oLinkArray() As Link

        Dim ptArr() As PointInMem ' save all points along surface

        Dim iIndex As Integer
        iIndex = 0

        Dim dDesignSlope As Double = dDefaultSlope
        Dim dExistSlope As Double = dDefaultSlope

        Dim controlPt As New PointInMem
        Dim dClearance As Double
        Dim bHasLevel As Boolean = True
        Dim bHasMill As Boolean = False
        'In layout mode, don't compute dDesignSlope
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

            dHorzArray(5) = dHorzArray(3)
            dVertArray(5) = dVertArray(3) - dMinLevelDepth

            dHorzArray(6) = dHorzArray(4)
            dVertArray(6) = dVertArray(4) - dMinLevelDepth

            '----------------------------------------------------------------------------
            'reallocate the array for dynamic create points and links
            ReDim oPointArray(0 To 3)
            ReDim oLinkArray(0 To 3)
            ReDim ptArr(0 To 1)

            ptArr(0) = New PointInMem
            ptArr(0).Offset = dHorzArray(5)
            ptArr(0).Elevation = dVertArray(5)
            ptArr(1) = New PointInMem
            ptArr(1).Offset = dHorzArray(6)
            ptArr(1).Elevation = dVertArray(6)

            'in layout model, the number of point on Sample link is 2
            iIndex = 2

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
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Target Surface", "Overlay_Level_1Lane_1Side")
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
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Inside Edge of Lane Offset Target", "Overlay_Level_1Lane_1Side")
                End If
            End If

            If oWidthTarget Is Nothing Then
                dOEOLOffset = dIEOLOffset + dLaneWidth * dFlip
            Else
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oWidthTarget, dOEOLOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Lane Width Target", "Overlay_Level_1Lane_1Side")
                End If
            End If

            Dim dIEOLElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dIEOLOffset, dIEOLElevation)
            Dim dOEOLElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dOEOLOffset, dOEOLElevation)

            If (vSide = Utilities.Left And (dOEOLOffset - dIEOLOffset) > -0.00001 Or vSide = Utilities.Right And (dIEOLOffset - dOEOLOffset) > -0.00001) Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Lane Width", "Overlay_Level_1Lane_1Side")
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

            ReDim oPointArray(0 To iNumLinksOnSurface + 2)
            ReDim oLinkArray(0 To iNumLinksOnSurface + 2)

            ReDim ptArr(0 To iNumLinksOnSurface)
            ptArr(0) = New PointInMem
            ptArr(0).Offset = dIEOLOffset - oOrigin.Offset
            ptArr(0).Elevation = dIEOLElevation - oOrigin.Elevation

            iIndex = 1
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
            dVertArray(5) = dIEOLElevation
            dVertArray(6) = dOEOLElevation

            Dim dProfileElevation As Double
            If (vUseProfile = 1) Then 'Use profile
                Dim oInsideProfileId As ObjectId
                oInsideProfileId = corridorState.CurrentProfileId
                Dim oInsideProfile As Profile
                oInsideProfile = tm.GetObject(oInsideProfileId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                dProfileElevation = oInsideProfile.ElevationAt(corridorState.CurrentStation)
            End If

            ' Get design slope by Overlay Slope Options
            Dim dSuperSlope As Double
            dSuperSlope = Utilities.GetSuperSlope(vOverlaySlopeOption, vSide, oAlignment, corridorState, dDefaultSlope)
            dDesignSlope = Utilities.GetDesignSlopeFromOverlaySlopeOption(vOverlaySlopeOption, dDefaultSlope, dExistSlope, dSuperSlope, dSlopeTolerance)

            ' Use Profile Options
            If (vUseProfile = 1) Then 'Use profile
                dVertArray(1) = dProfileElevation - oOrigin.Elevation
                dVertArray(2) = dVertArray(1) + Abs(dHorzArray(2) - dHorzArray(1)) * dDesignSlope
                dVertArray(3) = dVertArray(1) - dOverlayDepth
                dVertArray(4) = dVertArray(2) - dOverlayDepth
            ElseIf (vUseProfile = 0) Then 'MinLevelDepth
                Dim referencePoint As New PointInMem
                referencePoint.Offset = dHorzArray(5)
                referencePoint.Elevation = dVertArray(5) + 100 * 0.3

                Dim controlPoint As New PointInMem
                Utilities.GetControlPointByPointAndSlope(referencePoint, dDesignSlope, ptArr, True, controlPoint)

                dVertArray(3) = controlPoint.Elevation + dMinLevelDepth - Abs(controlPoint.Offset - dHorzArray(5)) * dDesignSlope
                dVertArray(4) = dVertArray(3) + Abs(dHorzArray(3) - dHorzArray(4)) * dDesignSlope

                dVertArray(1) = dVertArray(3) + dOverlayDepth
                dVertArray(2) = dVertArray(4) + dOverlayDepth
            ElseIf (vUseProfile = 2) Then 'Lock to previous
                dVertArray(1) = 0
                dVertArray(2) = dVertArray(1) + Abs(dHorzArray(2) - dHorzArray(1)) * dDesignSlope
                dVertArray(3) = dVertArray(1) - dOverlayDepth
                dVertArray(4) = dVertArray(2) - dOverlayDepth
            End If

            'Check if need mill and record error
            'Control point and minimum clearance will be output
            Dim referencePt As New PointInMem
            referencePt.Offset = dHorzArray(3)
            referencePt.Elevation = dVertArray(3)
            Dim bAllPtsAtOneSide As Boolean
            bAllPtsAtOneSide = Utilities.GetControlPointByPointAndSlope(referencePt, dDesignSlope, ptArr, True, controlPt)
            If dVertArray(3) - dVertArray(5) < -0.00001 Or bAllPtsAtOneSide = False Then
                Utilities.RecordWarning(corridorState, CorridorError.Failure, "Milling required. Please confirm the correct modification in Rehab Manager and settings in Subassembly.", "Overlay_Level_1Lane_1Side")
                bHasMill = True
            End If

            If dVertArray(3) - dVertArray(5) > 0.00001 Or bAllPtsAtOneSide = False Then
                bHasLevel = True
            End If

            'Check if keep minimum level depth and record warning
            dClearance = referencePt.Elevation + Abs(controlPt.Offset - referencePt.Offset) * dDesignSlope - controlPt.Elevation
            If Abs(dClearance - dMinLevelDepth) > 0.00001 Or bAllPtsAtOneSide = False Then
                Utilities.RecordWarning(corridorState, CorridorError.Failure, "Failed to maintain minimum level depth. Please confirm the correct modification in Rehab Manager and settings in Subassembly.", "Overlay_Level_1Lane_1Side")
            End If
        End If

        'Add output parameter
        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Corrected Cross Slope", dDesignSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12527"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("EG Slope", dExistSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12531"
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
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), sPointCodesArray(1))
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), sPointCodesArray(1))
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), sPointCodesArray(2))
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), sPointCodesArray(2))

        Dim iLoop As Integer
        For iLoop = 0 To iIndex - 1
            oPointArray(iLoop) = corridorPoints.Add(ptArr(iLoop).Offset, ptArr(iLoop).Elevation, "")
        Next

        oPointArray(0).Codes.TryAdd(Codes.EOVLeveling.Code)
        oPointArray(iIndex - 1).Codes.TryAdd(Codes.EOVLeveling.Code)

        oPointArray(iIndex) = oPoint4
        oPointArray(iIndex + 1) = oPoint3

        Dim oLinkPointArray(1) As Point
        Dim oLink1 As Link

        'add shape S1
        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLink1 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink1.Codes.TryAdd(sLinkCodesArray(1, 0))
            oLink1.Codes.TryAdd(sLinkCodesArray(1, 1))
        End If

        Dim oLink2 As Link
        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint3
        oLink2 = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0))

        Dim oLink3 As Link
        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint1
        oLink3 = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0))

        Dim oLink4 As Link
        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint4
        oLink4 = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0))

        Dim oShapeLinkArray(3) As Link
        oShapeLinkArray(0) = oLink1
        oShapeLinkArray(1) = oLink4
        oShapeLinkArray(2) = oLink2
        oShapeLinkArray(3) = oLink3

        corridorShapes.Add(oShapeLinkArray, sShapeCodesArray(1))

        'add link5
        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPointArray(0)
        Dim oLink5 As Link
        oLink5 = oCorridorLinks.Add(oLinkPointArray, Codes.Level.Code)

        'add Link6
        oLinkPointArray(0) = oPointArray(iIndex - 1)
        oLinkPointArray(1) = oPoint4
        Dim oLink6 As Link
        oLink6 = oCorridorLinks.Add(oLinkPointArray, Codes.Level.Code)

        Dim pointArray(0 To iIndex - 1) As Point
        For iLoop = 0 To iIndex - 1
            pointArray(iLoop) = oPointArray(iLoop)
        Next
        '----------------------------------------------------------------------------
        'Add Mill and Level shape
        If ((corridorState.Mode = CorridorMode.Layout) And (vUseProfile = 1)) Then
            CreateMillLevelShape(pointArray, oPoint3, oPoint4, oLink2, corridorPoints, oCorridorLinks, corridorShapes, True)
        Else
            CreateMillLevelShape(pointArray, oPoint3, oPoint4, oLink2, corridorPoints, oCorridorLinks, corridorShapes, False)
        End If

        'Add these output parameters for getting control point information, and these output parameters will not show up in UI
        If corridorState.Mode = CorridorMode.Design Then
            Dim oParamClearance As ParamDouble
            oParamClearance = oParamsDouble.Add("Minimum Clearance", dClearance)
            If Not oParamClearance Is Nothing Then
                oParamClearance.DisplayName = "14029"
                oParamClearance.Access = ParamAccessType.Output
                oParamClearance.TypeInfo = TypeInfoDouble.Double
            End If

            iIndex = 0
            Dim pt As Point
            For Each pt In corridorPoints
                If Abs(controlPt.Offset - pt.Offset) < 0.00001 And Abs(controlPt.Elevation - pt.Elevation) < 0.00001 Then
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
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("OverlayDepth", dOverlayDepth)
        oParamsLong.Add("OverlaySlopeOptions", vOverlaySlopeOption)
        oParamsDouble.Add("DefaultSlope", dDefaultSlope)
        oParamsDouble.Add("IEOLOffset", (dIEOLOffset + oOrigin.Offset) / dFlip)
        oParamsDouble.Add("LaneWidth", Abs(dOEOLOffset - dIEOLOffset))
        oParamsLong.Add("DesignLaneWidthSameAsExisting", vUseEdgeOfExistingLane)
        oParamsDouble.Add("InsideEdgeOfExistingLane", dInsideEdgeOfExistingLane / dFlip)
        oParamsDouble.Add("OutsideEdgeOfExistingLane", dOutsideEdgeOfExistingLane / dFlip)
        oParamsLong.Add("UseProfileOptions", vUseProfile)
        oParamsDouble.Add("MinLevelDepth", dMinLevelDepth)
        oParamsDouble.Add("SlopeTolerance", dSlopeTolerance)
    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodesArray() As String, ByVal sLinkCodesArray(,) As String, ByVal sLevelOrMill As String, ByVal sShapeCodesArray() As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If

        sPointCodesArray(1) = Codes.EOV.Code
        sPointCodesArray(2) = Codes.EOVOverlay.Code

        sLinkCodesArray(1, 0) = Codes.Top.Code
        sLinkCodesArray(1, 1) = Codes.Pave.Code
        sLinkCodesArray(2, 0) = Codes.Overlay.Code

        If (sLevelOrMill = "Level") Then
            sLinkCodesArray(3, 0) = Codes.Level.Code
        Else
            sLinkCodesArray(3, 0) = Codes.Mill.Code
        End If

        sShapeCodesArray(1) = Codes.Overlay.Code

        If (sLevelOrMill = "Level") Then
            sShapeCodesArray(2) = Codes.Level.Code
        Else
            sShapeCodesArray(2) = Codes.Mill.Code
        End If

        Exit Sub

    End Sub

    Private Enum Position
        Above
        Below
        CrossL2
    End Enum
    Private Function isPointBelowL2(ByVal xPt As Double, ByVal yPt As Double, ByRef l2 As Link) As Boolean
        Dim yOnl2 = l2.Points(1).Elevation + (l2.Points(0).Elevation - l2.Points(1).Elevation) / (l2.Points(0).Offset - l2.Points(1).Offset) * (xPt - l2.Points(1).Offset)

        If yPt > yOnl2 Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Function LinkPositionToL2(ByVal pt1OnLink As Point, ByVal pt2OnLink As Point, ByRef l2 As Link, ByRef xCrossPoint As Double, ByRef yCrossPoint As Double) As Position

        Dim tanLink = (pt2OnLink.Elevation - pt1OnLink.Elevation) / (pt2OnLink.Offset - pt1OnLink.Offset)
        Dim tanL2 = (l2.Points(0).Elevation - l2.Points(1).Elevation) / (l2.Points(0).Offset - l2.Points(1).Offset)

        Dim isPt1BelowL2 = isPointBelowL2(pt1OnLink.Offset, pt1OnLink.Elevation, l2)
        Dim isPt2BelowL2 = isPointBelowL2(pt2OnLink.Offset, pt2OnLink.Elevation, l2)

        If (isPt1BelowL2 = isPt2BelowL2) Then
            If (isPt1BelowL2 = True) Then
                Return Position.Below
            Else
                Return Position.Above
            End If
        Else
            'compute cross point
            'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l2.Points(1).Elevation + (xCrossPoint - l2.Points(1).Offset) * tanL2
            xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l2.Points(1).Elevation + l2.Points(1).Offset * tanL2) / (tanL2 - tanLink)
            yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
            Return Position.CrossL2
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

    Private Sub CreateMillLevelShape(ByRef pointArray() As Point, ByRef p3 As Point, ByRef p4 As Point, ByRef l2 As Link, ByRef corridorPoints As PointCollection, ByRef corridorLinks As LinkCollection, ByRef corridorShapes As ShapeCollection, isLayoutModeAndUseProfile As Boolean)
        Dim pointList = New List(Of Point)
        Dim p3Temp = p3
        Dim p4Temp = p4

        Dim index = 0
        Dim isMill = True
        Dim isMillLevelHasBeenDecided = False
        While index < pointArray.Length
            Dim xCrossPoint As Double
            Dim yCrossPoint As Double
            Dim pos As Position

            If (index < pointArray.Length - 1) Then
                pos = LinkPositionToL2(pointArray(index), pointArray(index + 1), l2, xCrossPoint, yCrossPoint)
            Else
                'We find final point loop to create a shape
                pointList.Add(pointArray(index))
                pointList.Add(p4Temp)
                pointList.Add(p3Temp)
                If (isPointBelowL2(pointArray(index).Offset, pointArray(index).Elevation, l2) = True) Then
                    CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                Else
                    CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                End If
            End If

            If (index = pointArray.Length - 2 And (pos = Position.Above Or pos = Position.Below)) Then
                'We find final point loop to create a shape
                pointList.Add(pointArray(index))
                pointList.Add(pointArray(index + 1))
                pointList.Add(p4Temp)
                pointList.Add(p3Temp)

                If (isMillLevelHasBeenDecided = True) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL2(pointArray(index).Offset, pointArray(index).Elevation, l2) = True) Then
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

            If (pos = Position.CrossL2) Then
                'We find a point loop to create a shape
                pointList.Add(pointArray(index))
                Dim newPt = corridorPoints.Add(xCrossPoint, yCrossPoint, "")
                pointList.Add(newPt)
                pointList.Add(p3Temp)

                If (isMillLevelHasBeenDecided) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL2(pointArray(index).Offset, pointArray(index).Elevation, l2) = True) Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    End If
                End If

                p3Temp = newPt
                pointList.clear()
                index = index + 1
                isMillLevelHasBeenDecided = False
                Continue While
            End If

        End While
    End Sub
End Class
