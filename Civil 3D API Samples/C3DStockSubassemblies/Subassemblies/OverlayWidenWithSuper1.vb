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






Imports System.Math

Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager


Public Class OverlayWidenWithSuper1
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: OverlayWidenWithSuper1
    '
    '   Description: The OverlayWidenWithSuper1 subassembly is used to overlay
    '                one side of an existing road, and add one or more travel
    '                lanes to the edge using the superelevation slope defined
    '                for the outside travel lane.
    '
    ' Logical Names: Name                   Type     Optional   Default value    Description
    '                ------------------------------------------------------------------------
    '                TargetHA_ControlPoint  Alg      yes        none             Horizontal alignment of control point offset
    '                TargetHA_InsertPoint   Alg      yes        none             Horizontal alignment of insert point offset
    '                TargetHA_Width         Alg      yes        none             Horizontal alignment of width
    '                TargetDTM              Surface  no         none             The existing road surface
    '
    '    Parameters: Name                   Type     Optional   Default Value    Description
    '                -------------------------------------------------------------------------
    '                ControlPointOffset     double   yes        0.0              Offset of the control point
    '                InsertPointOffset      double   yes        0.0              Offset of the insert point
    '                OverlayDepth           double   yes        0.3              Depth of the overlay above the existing finish grade at the control point
    '                Width                  double   yes        12.0             Width of the widening lane
    '                Pave1Depth             double   yes        0.083            Thickness of the Pave1 layer for the lane widening
    '                Pave2Depth             double   yes        0.083            Thickness of the Pave2 layer for the lane widening
    '                BaseDepth              double   yes        0.5              Thickness of the base layer for the lane widening
    '                SubbaseDepth           double   yes        1.0              Thickness of the subbase layer for the lane widening
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const ControlPointOffsetDefault = 0.0#
    Private Const InsertPointOffsetDefault = 0.0#
    Private Const OverlayDepthDefault = 0.3
    Private Const WidthDefault = 12.0#
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.5
    Private Const SubbaseDepthDefault = 1.0#
    Private Const SuperElevationSlopeDefault = -0.02

    Private Const VerticalSlope = 3000 ' Vertical links have to be made slighly non vertical (300000% slope)


    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        'Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetHA_ControlPoint", ParamLogicalNameType.OffsetTarget)  'Control Point Offset
        oParamLong.DisplayName = "5990"

        oParamLong = oParamsLong.Add("TargetHA_InsertPoint", ParamLogicalNameType.OffsetTarget)   'Insert Point Offset
        oParamLong.DisplayName = "5991"

        oParamLong = oParamsLong.Add("TargetHA_Width", ParamLogicalNameType.OffsetTarget)         'Width
        oParamLong.DisplayName = "5992"

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "5993"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler


        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        oParamsDouble.Add("ControlPointOffset", ControlPointOffsetDefault)
        oParamsDouble.Add("InsertPointOffset", InsertPointOffsetDefault)
        oParamsDouble.Add("OverlayDepth", OverlayDepthDefault)
        oParamsDouble.Add("Width", WidthDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Slope", SuperElevationSlopeDefault)
        oParam.DisplayName = "5980"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the OverlayWidenWithSuper1
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next

        ' OverlayWidenWithSuper1 dimensions

        Dim vControlPointOffset As Double
        Try
            vControlPointOffset = oParamsDouble.Value("ControlPointOffset")
        Catch
            vControlPointOffset = ControlPointOffsetDefault
        End Try

        Dim dControlPointOffset As Double
        dControlPointOffset = vControlPointOffset

        Dim vInsertPointOffset As Double
        Try
            vInsertPointOffset = oParamsDouble.Value("InsertPointOffset")
        Catch
            vInsertPointOffset = InsertPointOffsetDefault
        End Try

        Dim dInsertPointOffset As Double
        dInsertPointOffset = vInsertPointOffset

        Dim vOverlayDepth As Double
        Try
            vOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            vOverlayDepth = OverlayDepthDefault
        End Try

        If vOverlayDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Overlay Depth", "OverlayWidenWithSuper1")
            vOverlayDepth = OverlayDepthDefault
        End If

        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try

        If vWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Width", "OverlayWidenWithSuper1")
            vWidth = WidthDefault
        End If

        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try

        If vPave1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1 Depth", "OverlayWidenWithSuper1")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try

        If vPave2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2 Depth", "OverlayWidenWithSuper1")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try

        If vBaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Base Depth", "OverlayWidenWithSuper1")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase Depth", "OverlayWidenWithSuper1")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler

        ' Get alignment we're currently working from
        Dim oAlignment As Alignment
        Dim oAlignmentId As ObjectId

        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        '----------------------------------------------------------------------------
        ' adjust offset to main baseline if it is in fixed offset baseline
        dControlPointOffset = Utilities.AdjustOffset(corridorState, dControlPointOffset)
        dInsertPointOffset = Utilities.AdjustOffset(corridorState, dInsertPointOffset)
        vControlPointOffset = dControlPointOffset
        vInsertPointOffset = dInsertPointOffset

        Dim dWidthOffset As Double
        If (dControlPointOffset <= dInsertPointOffset) Then
            dWidthOffset = dInsertPointOffset + vWidth
        Else
            dWidthOffset = dInsertPointOffset - vWidth
        End If

        '---------------------------------------------------------
        ' Case 1 - non-zero Overlay Depth
        ' Case 2 - zero Overlay Depth given
        Dim bCase1 As Boolean
        If vOverlayDepth = 0.0# Then
            bCase1 = False
        Else
            bCase1 = True
        End If

        ' Point's horizontal offset from the subassembly original
        ' P1 - P13
        Dim dHorzArray(0 To 13) As Double
        Dim dVertArray(0 To 13) As Double

        ' Dynamically allocated array for the points on existing surface
        ' The first point is set equal to P3, and the last point is set equal to P4
        Dim dHorzDynArray() As Double = Nothing
        Dim dVertDynArray() As Double = Nothing

        ' Number of sampled section links on existing surface between sample point and insert point
        Dim iLinksOnSurface As Integer
        Dim iIndex As Integer

        ' Superelevation slope of the corridor
        Dim dSuperElevationSlope As Double

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        ' Calculate P1-P4 point offset

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oPointArray(0 To 13) As Point
        Dim oLinkPointArray(0 To 1) As Point

        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        If (corridorState.Mode = CorridorMode.Layout) Then

            ' In layout mode, the overlay layer is extended at a slope of -2%.
            dSuperElevationSlope = SuperElevationSlopeDefault

            ' Calculate point offset for P1-P4
            If (bCase1) Then
                dHorzArray(1) = 0.0#
                dVertArray(1) = 0.0#

                dHorzArray(2) = dInsertPointOffset - dControlPointOffset
                dVertArray(2) = Abs(dHorzArray(2)) * dSuperElevationSlope

                dHorzArray(3) = 0.0# + vOverlayDepth / VerticalSlope
                dVertArray(3) = -vOverlayDepth

                dHorzArray(4) = dInsertPointOffset - dControlPointOffset
                dVertArray(4) = dVertArray(2) - vOverlayDepth

                ' In layout mode, only one link between P3 - P4
                iLinksOnSurface = 1
                ReDim dHorzDynArray(0 To 1)
                ReDim dVertDynArray(0 To 1)
                ' The first point is set equal to P3, and the last point is set equal to P4
                dHorzDynArray(0) = dHorzArray(3)
                dVertDynArray(0) = dVertArray(3)
                dHorzDynArray(1) = dHorzArray(4)
                dVertDynArray(1) = dVertArray(4)
            Else
                dHorzArray(1) = 0.0#
                dVertArray(1) = 0.0#

                dHorzArray(2) = dInsertPointOffset - dControlPointOffset
                dVertArray(2) = Abs(dHorzArray(2)) * dSuperElevationSlope
            End If


        Else

            '*********************************************************
            'On Error Resume Next

            Dim dTempDouble As Double 'declared when deal with CalcAlignmentOffsetToThisAlignment
            ' Get control point alignment and calculate dControlPointOffset
            Dim oTargetHA_ControlPoint As WidthOffsetTarget

            Try
                oTargetHA_ControlPoint = oParamsOffsetTarget.Value("TargetHA_ControlPoint")
            Catch
                oTargetHA_ControlPoint = Nothing
            End Try

            If Not oTargetHA_ControlPoint Is Nothing Then
                Dim dXOnControlPoint As Double
                Dim dYOnControlPoint As Double

                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oTargetHA_ControlPoint, dTempDouble, dXOnControlPoint, dYOnControlPoint) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_ControlPoint", "OverlayWidenWithSuper1")
                Else
                    dControlPointOffset = dTempDouble
                End If

            End If

            ' Get insert point alignment and calculate dInsertPointOffset
            Dim oTargetHA_InsertPoint As WidthOffsetTarget

            Try
                oTargetHA_InsertPoint = oParamsOffsetTarget.Value("TargetHA_InsertPoint")
            Catch
                oTargetHA_InsertPoint = Nothing
            End Try

            If Not oTargetHA_InsertPoint Is Nothing Then
                Dim dXOnInsertPoint As Double
                Dim dYOnInsertPoint As Double
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oTargetHA_InsertPoint, dTempDouble, dXOnInsertPoint, dYOnInsertPoint) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_InsertPoint", "OverlayWidenWithSuper1")
                Else
                    dInsertPointOffset = dTempDouble
                End If

            End If

            ' Get width alignment and calculate dWidthOffset
            Dim oTargetHA_Width As WidthOffsetTarget

            Try
                oTargetHA_Width = oParamsOffsetTarget.Value("TargetHA_Width")
            Catch
                oTargetHA_Width = Nothing
            End Try

            If Not oTargetHA_Width Is Nothing Then
                Dim dXOnWidthAlignment As Double
                Dim dYOnWidthAlignment As Double
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oTargetHA_Width, dTempDouble, dXOnWidthAlignment, dYOnWidthAlignment) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_Width", "OverlayWidenWithSuper1")
                Else
                    dWidthOffset = dTempDouble
                End If

            End If

            ' left_or_right
            Dim bRight As Boolean
            If dControlPointOffset <= dInsertPointOffset And dInsertPointOffset < dWidthOffset Then
                bRight = True
            ElseIf dControlPointOffset >= dInsertPointOffset And dInsertPointOffset > dWidthOffset Then
                bRight = False
            Else
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Control Point and Insert Point", "OverlayWidenWithSuper1")
            End If

            ''*********************************************************
            'On Error GoTo ErrorHandler

            '*********************************************************
            'On Error Resume Next

            If bRight Then
                Try
                    oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                    dSuperElevationSlope = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                    slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                    slopeForAOR = dSuperElevationSlope
                    supportAOR = True
                Catch
                End Try
            Else
                Try
                    oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                    dSuperElevationSlope = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                    slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                    slopeForAOR = dSuperElevationSlope
                    supportAOR = True
                Catch
                End Try
            End If

            ''*********************************************************
            'On Error Resume Next
            ' Get existing surface
            'Dim oTargetDTM As IAeccSurface
            Dim oTargetDTMId As ObjectId

            Try
                oTargetDTMId = oParamsSurface.Value("TargetDTM")
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetDTM", Err.Source)
                Exit Sub
            End Try

            '*********************************************************
            'On Error GoTo ErrorHandler

            ' Get the control point on existing surface
            Dim oControlPoint As New PointInMem
            oControlPoint.Station = corridorState.CurrentStation
            oControlPoint.Offset = dControlPointOffset
            Dim dElevation As Double
            Utilities.CalcElevationOnSurface(oTargetDTMId, oAlignmentId, corridorState.CurrentStation, dControlPointOffset, dElevation)
            oControlPoint.Elevation = dElevation

            ' Get the insert point on existing surface
            Dim oInsertPoint As New PointInMem
            oInsertPoint.Station = corridorState.CurrentStation
            oInsertPoint.Offset = dInsertPointOffset
            Utilities.CalcElevationOnSurface(oTargetDTMId, oAlignmentId, corridorState.CurrentStation, dInsertPointOffset, dElevation)
            oInsertPoint.Elevation = dElevation

            'Move it outside the if...else
            'Dim oPointArray(0 To 13) As Point
            'Dim oLinkPointArray(0 To 1) As Point

            If bCase1 Then
                dHorzArray(1) = dControlPointOffset - oOrigin.Offset
                dVertArray(1) = oControlPoint.Elevation + vOverlayDepth - oOrigin.Elevation

                dHorzArray(2) = dHorzArray(1) + dInsertPointOffset - dControlPointOffset
                dVertArray(2) = dVertArray(1) + Abs(dInsertPointOffset - dControlPointOffset) * dSuperElevationSlope

                dHorzArray(3) = dHorzArray(1) + vOverlayDepth / VerticalSlope
                dVertArray(3) = dVertArray(1) - vOverlayDepth

                dHorzArray(4) = dHorzArray(2)
                dVertArray(4) = oInsertPoint.Elevation - oOrigin.Elevation

                If dVertArray(4) > dVertArray(2) Then
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Insert Point", "OverlayWidenWithSuper1")
                End If

                ' There may be more than one link between P3 and P4
                Dim oSampledSectionLinks As SampledSectionLinkCollection
                oSampledSectionLinks = corridorState.SampleSection(oTargetDTMId, oAlignmentId, oInsertPoint, oControlPoint)
                Dim oSectionLink As SampledSectionLink

                '--------------------
                iLinksOnSurface = 0
                For Each oSectionLink In oSampledSectionLinks
                    iLinksOnSurface = iLinksOnSurface + 1
                Next

                ' Dynamically allocated array for the points on existing surface

                ReDim dHorzDynArray(0 To iLinksOnSurface)
                ReDim dVertDynArray(0 To iLinksOnSurface)
                ' The first point is set equal to P3, and the last point is set equal to P4

                iIndex = 1
                For Each oSectionLink In oSampledSectionLinks
                    dHorzDynArray(iIndex) = oSectionLink.EndPointOffset - oOrigin.Offset
                    dVertDynArray(iIndex) = oSectionLink.EndPointElevation - oOrigin.Elevation
                    iIndex = iIndex + 1
                Next
                ' Dynamic-sized array of links for Shape1

                ' Dynamical corridor link array for links on existing surface
            Else
                dHorzArray(1) = dControlPointOffset - oOrigin.Offset
                dVertArray(1) = oControlPoint.Elevation - oOrigin.Elevation

                dHorzArray(2) = dHorzArray(1) + dInsertPointOffset - dControlPointOffset
                dVertArray(2) = dVertArray(1) + Abs(dInsertPointOffset - dControlPointOffset) * dSuperElevationSlope
            End If
        End If

        '------------------------------------------------------------------
        ' Fix defect 738342, the sampled section points should be added last!! 
        ' Otherwise, the Hook Point Index will point to the Wrong Point.
        '------------------------------------------------------------------
        Dim oPointDynArray() As Point

        ' Fix defect 825823: When control point and insert point are the same, "iLinksOnSurface" will be Zero, then oPointDynArray(3) will be out of range.
        If iLinksOnSurface = 0 Then
            ReDim oPointDynArray(0 To 3)
        Else
            ReDim oPointDynArray(0 To iLinksOnSurface + 2)
        End If

        If (bCase1) Then
            oPointDynArray(0) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
            oPointDynArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            oPointDynArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
            oPointDynArray(3) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        Else
            ' Fix defect 916492. P3 and P4 should be added to the PointCollection to make sure not to affect the location of the Hook Point.
            corridorPoints.Add(dHorzArray(1), dVertArray(1), "")

            oPointDynArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            oPointDynArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")

            corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        End If


        'Add output parameter
        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Slope", dSuperElevationSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "5980"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        '---------------------------------------------------------
        ' Calculate P5-P13 point offset
        dHorzArray(5) = dHorzArray(2) + (dWidthOffset - dInsertPointOffset)
        dVertArray(5) = dVertArray(2) + Abs(dWidthOffset - dInsertPointOffset) * dSuperElevationSlope

        dHorzArray(6) = dHorzArray(2) + vPave1Depth / VerticalSlope
        dVertArray(6) = dVertArray(2) - vPave1Depth

        dHorzArray(7) = dHorzArray(5)
        dVertArray(7) = dVertArray(5) - vPave1Depth

        dHorzArray(8) = dHorzArray(6) + vPave2Depth / VerticalSlope
        dVertArray(8) = dVertArray(6) - vPave2Depth

        dHorzArray(9) = dHorzArray(7)
        dVertArray(9) = dVertArray(7) - vPave2Depth

        dHorzArray(10) = dHorzArray(8) + vBaseDepth / VerticalSlope
        dVertArray(10) = dVertArray(8) - vBaseDepth

        dHorzArray(11) = dHorzArray(9)
        dVertArray(11) = dVertArray(9) - vBaseDepth

        dHorzArray(12) = dHorzArray(10) + vSubbaseDepth / VerticalSlope
        dVertArray(12) = dVertArray(10) - vSubbaseDepth

        dHorzArray(13) = dHorzArray(11)
        dVertArray(13) = dVertArray(11) - vSubbaseDepth

        '---------------------------------------------------------
        ' create L10
        If bCase1 Then
            oLinkPointArray(0) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        Else
            oLinkPointArray(0) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        End If

        oLinkPointArray(1) = corridorPoints.Add(dHorzArray(12), dVertArray(12), "")
        Dim oL10 As Link
        oL10 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oL10.Codes.TryAdd(Codes.Datum.Code)
        End If

        '------------------------------------------------------------------
        ' Create the subassembly shapes S2,S3,S4,S5
        Dim oShapeLinkArray(3) As Link

        Dim size As Integer
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.ETW.Code)
        oPointArray(1) = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.ETW.Code)
        size = 2 'refer to the number of points

        Dim oLinkL5 As Link

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(1)
        oLinkL5 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLinkL5.Codes.TryAdd(Codes.Pave.Code)

        'if Pave1's depth is not zero, draw S2
        If (vPave1Depth <> 0) Then
            size = size + 2
            oPointArray(size - 1) = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.ETWPave1.Code)
            oPointArray(size) = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")

            oShapeLinkArray(0) = oLinkL5

            oLinkPointArray(0) = oPointArray(size - 3)
            oLinkPointArray(1) = oPointArray(size - 1)
            oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPointArray(size - 1)
            oLinkPointArray(1) = oPointArray(size)
            oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Pave1.Code)

            oLinkPointArray(0) = oPointArray(size)
            oLinkPointArray(1) = oPointArray(size - 2)
            oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")

            corridorShapes.Add(oShapeLinkArray, Codes.Pave1.Code)
        End If

        'if Pave2's depth is not zero, draw S3
        If (vPave2Depth <> 0) Then
            size = size + 2
            oPointArray(size - 1) = corridorPoints.Add(dHorzArray(9), dVertArray(9), Codes.ETWPave2.Code)
            oPointArray(size) = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")

            If (vPave1Depth = 0) Then
                oShapeLinkArray(0) = oLinkL5
            Else
                oLinkPointArray(0) = oPointArray(size - 2)
                oLinkPointArray(1) = oPointArray(size - 3)
                oShapeLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
            End If

            oLinkPointArray(0) = oPointArray(size - 3)
            oLinkPointArray(1) = oPointArray(size - 1)
            oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPointArray(size - 1)
            oLinkPointArray(1) = oPointArray(size)
            oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Pave2.Code)

            oLinkPointArray(0) = oPointArray(size)
            oLinkPointArray(1) = oPointArray(size - 2)
            oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")

            corridorShapes.Add(oShapeLinkArray, Codes.Pave2.Code)
        End If

        'draw S4
        size = size + 2
        oPointArray(size - 1) = corridorPoints.Add(dHorzArray(11), dVertArray(11), Codes.ETWBase.Code)
        oPointArray(size) = corridorPoints.Add(dHorzArray(10), dVertArray(10), "")

        If (vPave1Depth = 0 And vPave2Depth = 0) Then
            oShapeLinkArray(0) = oLinkL5
        Else
            oLinkPointArray(0) = oPointArray(size - 2)
            oLinkPointArray(1) = oPointArray(size - 3)
            oShapeLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(size - 3)
        oLinkPointArray(1) = oPointArray(size - 1)
        oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(size - 1)
        oLinkPointArray(1) = oPointArray(size)
        oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Base.Code)

        oLinkPointArray(0) = oPointArray(size)
        oLinkPointArray(1) = oPointArray(size - 2)
        oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")

        corridorShapes.Add(oShapeLinkArray, Codes.Base.Code)

        'draw S5
        size = size + 2
        oPointArray(size - 1) = corridorPoints.Add(dHorzArray(13), dVertArray(13), Codes.ETWSub.Code)
        oPointArray(size) = corridorPoints.Add(dHorzArray(12), dVertArray(12), "")

        oLinkPointArray(0) = oPointArray(size - 2)
        oLinkPointArray(1) = oPointArray(size - 3)
        oShapeLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(size - 3)
        oLinkPointArray(1) = oPointArray(size - 1)
        oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(size - 1)
        oLinkPointArray(1) = oPointArray(size)
        oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.SubBase.Code)
        oShapeLinkArray(2).Codes.TryAdd(Codes.Datum.Code)

        oLinkPointArray(0) = oPointArray(size)
        oLinkPointArray(1) = oPointArray(size - 2)
        oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")

        corridorShapes.Add(oShapeLinkArray, Codes.SubBase.Code)


        '------------------------------------------------------------------
        ' Fix defect 738342, the sampled section points should be added last!! 
        ' Otherwise, the Hook Point Index will point to the Wrong Point.
        '------------------------------------------------------------------

        'draw S1
        If (bCase1) Then
            For iIndex = 1 To iLinksOnSurface - 1
                oPointDynArray(iIndex + 3) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), "")
            Next iIndex
            Dim oLinkDynArray() As Link
            ' Fix defect 825823: When control point and insert point are the same, "iLinksOnSurface" will be Zero, then oLinkDynArray(3) will be out of range.
            If iLinksOnSurface = 0 Then
                ReDim oLinkDynArray(0 To 3)
            Else
                ReDim oLinkDynArray(0 To iLinksOnSurface + 2)
            End If

            ' Add links of existing surface to collection
            oLinkPointArray(0) = oPointDynArray(0)
            oLinkPointArray(1) = oPointDynArray(1)
            oLinkDynArray(0) = oCorridorLinks.Add(oLinkPointArray, "")

            'Add links to collection
            oLinkPointArray(0) = oPointDynArray(1)
            oLinkPointArray(1) = oPointDynArray(2)
            oLinkDynArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
            Else
                oLinkDynArray(1).Codes.TryAdd(Codes.Top.Code)
                oLinkDynArray(1).Codes.TryAdd(Codes.Pave.Code)
            End If

            oLinkPointArray(0) = oPointDynArray(2)
            oLinkPointArray(1) = oPointDynArray(3)
            oLinkDynArray(2) = oCorridorLinks.Add(oLinkPointArray, "")

            ' Add links of existing surface to collection
            For iIndex = 1 To iLinksOnSurface - 1
                oLinkPointArray(0) = oPointDynArray(iIndex + 2)
                oLinkPointArray(1) = oPointDynArray(iIndex + 3)
                oLinkDynArray(iIndex + 2) = oCorridorLinks.Add(oLinkPointArray, Codes.Overlay.Code)
            Next iIndex
            oLinkPointArray(0) = oPointDynArray(iIndex + 2)
            oLinkPointArray(1) = oPointDynArray(0)
            oLinkDynArray(iIndex + 2) = oCorridorLinks.Add(oLinkPointArray, Codes.Overlay.Code)

            corridorShapes.Add(oLinkDynArray, Codes.Overlay.Code)
        Else
            oLinkPointArray(0) = oPointDynArray(1)
            oLinkPointArray(1) = oPointDynArray(2)
            Dim oLink As Link
            oLink = oCorridorLinks.Add(oLinkPointArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
            Else
                oLink.Codes.TryAdd(Codes.Top.Code)
                oLink.Codes.TryAdd(Codes.Pave.Code)
            End If
        End If

        'save AOR(Axis of Rotation) information to CorridorState
        If (supportAOR) Then
            corridorState.SetAxisOfRotationInformation(False, slopeForAOR, slopeType, False)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("ControlPointOffset", dControlPointOffset)
        oParamsDouble.Add("InsertPointOffset", dInsertPointOffset)
        oParamsDouble.Add("OverlayDepth", vOverlayDepth)
        oParamsDouble.Add("Width", Abs(dWidthOffset - dInsertPointOffset)) ' Not "vWidth"
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)

    End Sub

End Class
