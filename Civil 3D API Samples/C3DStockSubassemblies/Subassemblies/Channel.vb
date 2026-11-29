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
Imports Autodesk.AutoCAD.Geometry





Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager


Public Class Channel
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: Channel
    '
    '   Description: This subassembly is used to create an open channel with optional lining and backslope links
    '
    ' Logical Names: Name                       Type       Optional  Description
    '                --------------------------------------------------------------
    '                LeftExtensionHeightVA      Profile    Yes       May be used to override the fixed extension height on left side and tie to a profile.
    '                LeftBackslopeWidthHA       Alignment  Yes       May be used to override the fixed Left Backslope Width and tie to an offset alignment.
    '                LeftBackslopeElevationVA   Profile    Yes       May be used to override the fixed Left Backslope and tie to a profile.
    '                RightExtensionHeightVA     Profile    Yes       May be used to override the fixed extension height on right side and tie to a profile.
    '                RightBackslopeWidthHA      Alignment  Yes       May be used to override the fixed Right Backslope Width and tie to an offset alignment.
    '                RightBackslopeElevationVA  Profile    Yes       May be used to override the fixed Right Backslope and tie to a profile.

    ' Input Parameters: Name               Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Depth                 double   No         6.0              The vertical offset down from the profile grade line elevation to the bottom of the channel.
    '                BottomWidth           double   No         6.0              Width of bottom of the channel.
    '                Sideslope             double   No         1.0(1:1)         Channel sideslopes
    '                LiningDepth           double   No         0.33             Depth of channel lining
    '                LeftMarkedPoint       String   Yes        none             Optional marked point on the outermost channel point on the left side; If no code is entered then marked point is not inserted.
    '                RightMarkedPoint      String   Yes        none             Optional marked point on the outermost channel point on he right side; If no code is entered then marked point is not inserted.
    '                LeftExtensionHeight   double   No         1.67             Extension of channel left side over the insertion point
    '                LeftBackslopeWidth    double   No         5.0              Channel backfill width on left side
    '                LeftBackslope         double   No         0.25(4:1)        Channel backfill slope on left side
    '                RightExtensionHeight  double   No         1.67             Extension of channel right side over the insertion point
    '                RightBackslopeWidth   double   No         5.0              Channel backfill width on right side
    '                RightBackslope        double   No         0.25(4:1)        Channel backfill slope on right side

    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None

    Private Const DepthDefault = 6.0#
    Private Const BottomWidthDefault = 6.0#
    Private Const SideslopeDefault = 1.0#
    Private Const LiningDepthDefault = 0.33
    Private Const LeftMarkedPointDefault = "none"
    Private Const RightMarkedPointDefault = "none"
    Private Const LeftExtensionHeightDefault = 1.67
    Private Const LeftBackslopeWidthDefault = 5.0#
    Private Const LeftBackslopeDefault = 0.25
    Private Const RightExtensionHeightDefault = 1.67
    Private Const RightBackslopeWidthDefault = 5.0#
    Private Const RightBackslopeDefault = 0.25

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim paramLong As ParamLong

        paramLong = paramsLong.Add("LeftExtensionHeightVA", ParamLogicalNameType.ElevationTarget)
        paramLong.DisplayName = "8190"
        paramLong = paramsLong.Add("LeftBackslopeWidthHA", ParamLogicalNameType.OffsetTarget)
        paramLong.DisplayName = "8191"
        paramLong = paramsLong.Add("LeftBackslopeElevationVA", ParamLogicalNameType.ElevationTarget)
        paramLong.DisplayName = "8192"

        paramLong = paramsLong.Add("RightExtensionHeightVA", ParamLogicalNameType.ElevationTarget)
        paramLong.DisplayName = "8193"
        paramLong = paramsLong.Add("RightBackslopeWidthHA", ParamLogicalNameType.OffsetTarget)
        paramLong.DisplayName = "8194"
        paramLong = paramsLong.Add("RightBackslopeElevationVA", ParamLogicalNameType.ElevationTarget)
        paramLong.DisplayName = "8195"

    End Sub


    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        paramsDouble.Add("Depth", DepthDefault)
        paramsDouble.Add("BottomWidth", BottomWidthDefault)
        paramsDouble.Add("Sideslope", SideslopeDefault)
        paramsDouble.Add("LiningDepth", LiningDepthDefault)

        paramsString.Add("LeftMarkedPoint", LeftMarkedPointDefault)
        paramsString.Add("RightMarkedPoint", RightMarkedPointDefault)

        paramsDouble.Add("LeftExtensionHeight", LeftExtensionHeightDefault)
        paramsDouble.Add("LeftBackslopeWidth", LeftBackslopeWidthDefault)
        paramsDouble.Add("LeftBackslope", LeftBackslopeDefault)
        paramsDouble.Add("RightExtensionHeight", RightExtensionHeightDefault)
        paramsDouble.Add("RightBackslopeWidth", RightBackslopeWidthDefault)
        paramsDouble.Add("RightBackslope", RightBackslopeDefault)
    End Sub


    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        ' Retrieve parameter buckets from the corridor state   

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '-------------------------------------------------------
        ' Channel dimensions
        Dim _depth As Double
        Try
            _depth = paramsDouble.Value("Depth")
        Catch
            _depth = DepthDefault
        End Try

        Dim _bottomWidth As Double
        Try
            _bottomWidth = paramsDouble.Value("BottomWidth")
        Catch
            _bottomWidth = BottomWidthDefault
        End Try

        Dim _sideslope As Double
        Try
            _sideslope = paramsDouble.Value("Sideslope")
        Catch
            _sideslope = SideslopeDefault
        End Try

        Dim _liningDepth As Double
        Try
            _liningDepth = paramsDouble.Value("LiningDepth")
        Catch
            _liningDepth = LiningDepthDefault
        End Try

        Dim _leftMarkedPoint As String
        Try
            _leftMarkedPoint = paramsString.Value("LeftMarkedPoint")
        Catch
            _leftMarkedPoint = LeftMarkedPointDefault
        End Try
        _leftMarkedPoint = UCase(_leftMarkedPoint)

        Dim _rightMarkedPoint As String
        Try
            _rightMarkedPoint = paramsString.Value("RightMarkedPoint")
        Catch
            _rightMarkedPoint = RightMarkedPointDefault
        End Try
        _rightMarkedPoint = UCase(_rightMarkedPoint)

        Dim _leftExtensionHeight As Double
        Try
            _leftExtensionHeight = paramsDouble.Value("LeftExtensionHeight")
        Catch
            _leftExtensionHeight = LeftExtensionHeightDefault
        End Try

        Dim _leftBackslopeWidth As Double
        Try
            _leftBackslopeWidth = paramsDouble.Value("LeftBackslopeWidth")
        Catch
            _leftBackslopeWidth = LeftBackslopeWidthDefault
        End Try

        Dim _leftBackslope As Double
        Try
            _leftBackslope = paramsDouble.Value("LeftBackslope")
        Catch
            _leftBackslope = LeftBackslopeDefault
        End Try

        Dim _rightExtensionHeight As Double
        Try
            _rightExtensionHeight = paramsDouble.Value("RightExtensionHeight")
        Catch
            _rightExtensionHeight = RightExtensionHeightDefault
        End Try

        Dim _rightBackslopeWidth As Double
        Try
            _rightBackslopeWidth = paramsDouble.Value("RightBackslopeWidth")
        Catch
            _rightBackslopeWidth = RightBackslopeWidthDefault
        End Try

        Dim _rightBackslope As Double
        Try
            _rightBackslope = paramsDouble.Value("RightBackslope")
        Catch
            _rightBackslope = RightBackslopeDefault
        End Try

        '-------------------------------------------------------
        ' Get version, and convert values if necessary

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim currentAlignmentId As ObjectId
        Dim origin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, currentAlignmentId, origin)

        '---------------------------------------------------------
        ' Check user input
        If _depth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Depth", "Channel")
            _depth = DepthDefault
        End If
        If _bottomWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "BottomWidth", "Channel")
            _bottomWidth = BottomWidthDefault
        End If

        If Abs(_sideslope) < 0.001 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "Sideslope", "Channel")
            _sideslope = SideslopeDefault
        End If

        If _liningDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LiningDepth", "Channel")
            _liningDepth = LiningDepthDefault
        End If

        If _liningDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LiningDepth", "Channel")
            _liningDepth = LiningDepthDefault
        End If

        If _leftExtensionHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftExtensionHeight", "Channel")
            _leftExtensionHeight = LeftExtensionHeightDefault
        End If

        If _leftBackslopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftBackslopeWidth", "Channel")
            _leftBackslopeWidth = LeftBackslopeWidthDefault
        End If

        If _rightExtensionHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightExtensionHeight", "Channel")
            _rightExtensionHeight = RightExtensionHeightDefault
        End If

        If _rightBackslopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightBackslopeWidth", "Channel")
            _rightBackslopeWidth = RightBackslopeWidthDefault
        End If

        '----------------------------------------------------------------
        ' Get the Logical Assignments and the superElevation slope
        If corridorState.Mode <> CorridorMode.Layout Then
            Dim tempOffset As Double
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            Dim leftExtensionElevationTarget As SlopeElevationTarget 'slope or elevation target
            leftExtensionElevationTarget = Nothing
            Try
                leftExtensionElevationTarget = oParamsElevationTarget.Value("LeftExtensionHeightVA")
            Catch
                leftExtensionElevationTarget = Nothing
            End Try

            If leftExtensionElevationTarget Is Nothing Then
            Else
                Try
                    _leftExtensionHeight = leftExtensionElevationTarget.GetElevation(currentAlignmentId, corridorState.CurrentStation, AlignmentSide.Left) - origin.Elevation

                    If _leftExtensionHeight < 0 Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Left Extension Height", "Channel")
                        _leftExtensionHeight = LeftExtensionHeightDefault
                    End If
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Extension Height", "Channel")
                End Try
            End If

            Dim leftBackslopeOffsetTarget As WidthOffsetTarget
            Try
                leftBackslopeOffsetTarget = oParamsOffsetTarget.Value("LeftBackslopeWidthHA")
            Catch
                leftBackslopeOffsetTarget = Nothing
            End Try

            If leftBackslopeOffsetTarget Is Nothing Then
            Else
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(currentAlignmentId, origin.Station, leftBackslopeOffsetTarget, AlignmentSide.Left, tempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Backslope Width", "Channel")
                Else
                    _leftBackslopeWidth = tempOffset - origin.Offset + Abs(_bottomWidth / 2.0# + Abs((_depth + _leftExtensionHeight) / _sideslope) + _liningDepth)
                    If _leftBackslopeWidth > 0 Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Left Backslope Width", "Channel")
                        _leftBackslopeWidth = LeftBackslopeWidthDefault
                    Else
                        _leftBackslopeWidth = Abs(_leftBackslopeWidth)
                    End If
                End If
            End If

            If _leftBackslopeWidth > 0 Then
                Dim leftBackslopeElevationTarget As SlopeElevationTarget
                Try
                    leftBackslopeElevationTarget = oParamsElevationTarget.Value("LeftBackslopeElevationVA")
                Catch
                    leftBackslopeElevationTarget = Nothing
                End Try

                If Not leftBackslopeElevationTarget Is Nothing Then
                    Dim dTempElevation As Double

                    Try
                        dTempElevation = leftBackslopeElevationTarget.GetElevation(currentAlignmentId, corridorState.CurrentStation, AlignmentSide.Left)

                        If dTempElevation - origin.Elevation > _leftExtensionHeight Then
                            Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Left Backslope Elevation", "Channel")
                        Else
                            _leftBackslope = (dTempElevation - origin.Elevation - _leftExtensionHeight) / _leftBackslopeWidth
                        End If
                    Catch
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Backslope Elevation", "Channel")
                    End Try
                End If
            End If

            Dim rightExtensionElevationTarget As SlopeElevationTarget
            Try
                rightExtensionElevationTarget = oParamsElevationTarget.Value("RightExtensionHeightVA")
            Catch
                rightExtensionElevationTarget = Nothing
            End Try

            If Not rightExtensionElevationTarget Is Nothing Then
                Try
                    _rightExtensionHeight = rightExtensionElevationTarget.GetElevation(currentAlignmentId, corridorState.CurrentStation, AlignmentSide.Right) - origin.Elevation

                    If _rightExtensionHeight < 0 Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Right Extension Height", "Channel")
                        _rightExtensionHeight = RightExtensionHeightDefault
                    End If
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Extension Height", "Channel")
                End Try
            End If

            Dim rightBackslopeOffsetTarget As WidthOffsetTarget
            Try
                rightBackslopeOffsetTarget = oParamsOffsetTarget.Value("RightBackslopeWidthHA")
            Catch
                rightBackslopeOffsetTarget = Nothing
            End Try

            If Not rightBackslopeOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(currentAlignmentId, origin.Station, rightBackslopeOffsetTarget, AlignmentSide.Right, tempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Backslope Width", "Channel")
                Else
                    _rightBackslopeWidth = tempOffset - origin.Offset - Abs(_bottomWidth / 2.0# + Abs((_depth + _rightExtensionHeight) / _sideslope) + _liningDepth)
                    If _rightBackslopeWidth < 0 Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Right Backslope Width", "Channel")
                        _rightBackslopeWidth = RightBackslopeWidthDefault
                    Else
                        _rightBackslopeWidth = Abs(_rightBackslopeWidth)
                    End If
                End If
            End If

            If _rightBackslopeWidth > 0 Then
                Dim rightBackslopeElevationTarget As SlopeElevationTarget
                Try
                    rightBackslopeElevationTarget = oParamsElevationTarget.Value("RightBackslopeElevationVA")
                Catch
                    rightBackslopeElevationTarget = Nothing
                End Try

                If Not rightBackslopeElevationTarget Is Nothing Then
                    Dim dTempElevation As Double
                    Try
                        dTempElevation = rightBackslopeElevationTarget.GetElevation(currentAlignmentId, corridorState.CurrentStation, AlignmentSide.Right)

                        If dTempElevation - origin.Elevation > _rightExtensionHeight Then
                            Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Right Backslope Elevation", "Channel")
                        Else
                            _rightBackslope = (dTempElevation - origin.Elevation - _rightExtensionHeight) / _rightBackslopeWidth
                        End If
                    Catch
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Backslope Elevation", "Channel")
                    End Try
                End If
            End If

        End If

        '---------------------------------------------------------

        '---------------------------------------------------------
        ' Create the subassembly points & links
        Dim points As PointCollection
        points = corridorState.Points
        Dim links As LinkCollection
        links = corridorState.Links
        Dim shapes As ShapeCollection
        shapes = corridorState.Shapes

        Dim point2 As Point
        Dim point3 As Point
        Dim point4 As Point
        Dim point5 As Point
        Dim point6 As Point
        Dim point7 As Point
        Dim point8 As Point
        Dim point9 As Point
        Dim point10 As Point
        Dim point11 As Point
        Dim point12 As Point
        Dim point13 As Point

        Dim linkPointArray(1) As Point
        Dim link1 As Link
        Dim link2 As Link
        Dim link3 As Link
        Dim link4 As Link
        Dim link5 As Link
        Dim link6 As Link
        Dim link7 As Link
        Dim link8 As Link
        Dim link9 As Link
        Dim link10 As Link
        Dim link11 As Link
        Dim link12 As Link


        Dim shapeLinkArray(0 To 7) As Link

        Dim horzArray(0 To 13) As Double
        Dim vertArray(0 To 13) As Double

        horzArray(1) = 0.0#
        vertArray(1) = -_depth
        horzArray(2) = -_bottomWidth / 2.0#
        vertArray(2) = -_depth
        horzArray(3) = _bottomWidth / 2.0#
        vertArray(3) = -_depth
        horzArray(4) = horzArray(2) - Abs(_depth / _sideslope)
        vertArray(4) = 0.0#
        horzArray(5) = horzArray(3) + Abs(_depth / _sideslope)
        vertArray(5) = 0.0#
        points.Add(horzArray(1), vertArray(1), Codes.ChannelFlowline.Code)
        point2 = points.Add(horzArray(2), vertArray(2), Codes.Channe_Bottom.Code)
        point3 = points.Add(horzArray(3), vertArray(3), Codes.Channe_Bottom.Code)
        point4 = points.Add(horzArray(4), vertArray(4), Codes.ChannelTop.Code)
        point5 = points.Add(horzArray(5), vertArray(5), Codes.ChannelTop.Code)

        If _liningDepth > 0 Then
            Dim _horizonLiningDepth As Double = _liningDepth
            If Utilities.GetVersionInt(corridorState) >= 2011 Then
                _horizonLiningDepth = _horizonLiningDepth / Math.Sin(Math.Atan(_sideslope))
            End If

            horzArray(10) = horzArray(4) - _horizonLiningDepth
            vertArray(10) = 0.0#
            horzArray(11) = horzArray(5) + _horizonLiningDepth
            vertArray(11) = 0.0#

            'to calculate Point12 and Point13
            Dim tempPt10 As Point2d = New Point2d(horzArray(10), vertArray(10))
            Dim tempPt11 As Point2d = New Point2d(horzArray(11), vertArray(11))
            Dim tempPt2 As Point2d = New Point2d(horzArray(2) - _horizonLiningDepth, vertArray(2))
            Dim tempPt3 As Point2d = New Point2d(horzArray(3) + _horizonLiningDepth, vertArray(3))
            Dim tempPt1 As Point2d = New Point2d(horzArray(1), vertArray(1) - _liningDepth)

            Dim tempLeftLine As Line2d = New Line2d(tempPt10, tempPt2)
            Dim tempRightLine As Line2d = New Line2d(tempPt11, tempPt3)
            Dim tempHorizonLine As Line2d = New Line2d(tempPt1, New Vector2d(1, 0))

            Dim intPts As Point2d() = tempLeftLine.IntersectWith(tempHorizonLine)
            Dim tempPt12 As Point2d = New Point2d(tempPt2.X - _liningDepth, tempPt2.Y - _liningDepth)
            If intPts.Length > 0 Then
                tempPt12 = intPts(0)
            End If

            intPts = tempRightLine.IntersectWith(tempHorizonLine)
            Dim tempPt13 As Point2d = New Point2d(tempPt3.X + _liningDepth, tempPt3.Y - _liningDepth)
            If intPts.Length > 0 Then
                tempPt13 = intPts(0)
            End If

            horzArray(12) = tempPt12.X
            vertArray(12) = tempPt12.Y
            horzArray(13) = tempPt13.X
            vertArray(13) = tempPt13.Y

            point10 = points.Add(horzArray(10), vertArray(10), "")
            point11 = points.Add(horzArray(11), vertArray(11), "")
            point12 = points.Add(horzArray(12), vertArray(12), "")
            point13 = points.Add(horzArray(13), vertArray(13), "")

            linkPointArray(0) = point12
            linkPointArray(1) = point13
            link1 = links.Add(linkPointArray, Codes.Datum.Code)
            linkPointArray(0) = point10
            linkPointArray(1) = point12
            link2 = links.Add(linkPointArray, Codes.Datum.Code)
            linkPointArray(0) = point13
            linkPointArray(1) = point11
            link3 = links.Add(linkPointArray, Codes.Datum.Code)
            linkPointArray(0) = point4
            linkPointArray(1) = point10
            link8 = links.Add(linkPointArray, Codes.Channe_Bottom.Code)
            link8.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point11
            linkPointArray(1) = point5
            link9 = links.Add(linkPointArray, Codes.Channe_Bottom.Code)
            link9.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point2
            linkPointArray(1) = point4
            link10 = links.Add(linkPointArray, Codes.Channe_Bottom.Code)
            link10.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point5
            linkPointArray(1) = point3
            link11 = links.Add(linkPointArray, Codes.Channe_Bottom.Code)
            link11.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point3
            linkPointArray(1) = point2
            link12 = links.Add(linkPointArray, Codes.Channe_Bottom.Code)
            link12.Codes.TryAdd(Codes.Top.Code)

            shapeLinkArray(0) = link1
            shapeLinkArray(1) = link3
            shapeLinkArray(2) = link9
            shapeLinkArray(3) = link11
            shapeLinkArray(4) = link12
            shapeLinkArray(5) = link10
            shapeLinkArray(6) = link8
            shapeLinkArray(7) = link2
            shapes.Add(shapeLinkArray, Codes.LiningMaterial.Code)

            horzArray(4) = horzArray(10)
            vertArray(4) = vertArray(10)
            point4 = point10
            horzArray(5) = horzArray(11)
            vertArray(5) = vertArray(11)
            point5 = point11
        Else
            linkPointArray(0) = point2
            linkPointArray(1) = point3
            link1 = links.Add(linkPointArray, Codes.Datum.Code)
            link1.Codes.TryAdd(Codes.Channe_Bottom.Code)
            link1.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point4
            linkPointArray(1) = point2
            link2 = links.Add(linkPointArray, Codes.Datum.Code)
            link2.Codes.TryAdd(Codes.Channe_Bottom.Code)
            link2.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point3
            linkPointArray(1) = point5
            link3 = links.Add(linkPointArray, Codes.Datum.Code)
            link3.Codes.TryAdd(Codes.Channe_Bottom.Code)
            link3.Codes.TryAdd(Codes.Top.Code)
        End If

        If _leftExtensionHeight > 0 Then
            horzArray(6) = horzArray(4) - Abs(_leftExtensionHeight / _sideslope)
            vertArray(6) = vertArray(4) + _leftExtensionHeight
            point6 = points.Add(horzArray(6), vertArray(6), Codes.ChannelExtension.Code)

            linkPointArray(0) = point4
            linkPointArray(1) = point6
            link4 = links.Add(linkPointArray, Codes.Datum.Code)
            link4.Codes.TryAdd(Codes.Top.Code)
            link4.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            horzArray(6) = horzArray(4)
            vertArray(6) = vertArray(4)
            point6 = point4
        End If

        If _leftBackslopeWidth > 0 Then
            horzArray(8) = horzArray(6) - _leftBackslopeWidth
            vertArray(8) = vertArray(6) - Abs(_leftBackslopeWidth * _leftBackslope)
            point8 = points.Add(horzArray(8), vertArray(8), Codes.ChannelBackslope.Code)

            linkPointArray(0) = point6
            linkPointArray(1) = point8
            link6 = links.Add(linkPointArray, Codes.Datum.Code)
            link6.Codes.TryAdd(Codes.Top.Code)
            link6.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            point8 = point6
        End If

        If _rightExtensionHeight > 0 Then
            horzArray(7) = horzArray(5) + Abs(_rightExtensionHeight / _sideslope)
            vertArray(7) = vertArray(5) + _rightExtensionHeight
            point7 = points.Add(horzArray(7), vertArray(7), Codes.ChannelExtension.Code)

            linkPointArray(0) = point5
            linkPointArray(1) = point7
            link5 = links.Add(linkPointArray, Codes.Datum.Code)
            link5.Codes.TryAdd(Codes.Top.Code)
            link5.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            horzArray(7) = horzArray(5)
            vertArray(7) = vertArray(5)
            point7 = point5
        End If

        If _rightBackslopeWidth > 0 Then
            horzArray(9) = horzArray(7) + _rightBackslopeWidth
            vertArray(9) = vertArray(7) - Abs(_rightBackslopeWidth * _rightBackslope)
            point9 = points.Add(horzArray(9), vertArray(9), Codes.ChannelBackslope.Code)

            linkPointArray(0) = point7
            linkPointArray(1) = point9
            link7 = links.Add(linkPointArray, Codes.Datum.Code)
            link7.Codes.TryAdd(Codes.Top.Code)
            link7.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            point9 = point7
        End If

        'add leftMarkedPoint and rightMarkedPoint
        Dim oParamsPoint As ParamPointCollection
        oParamsPoint = corridorState.ParamsPoint
        Dim oParamPoint As ParamPoint
        Dim dX As Double
        Dim dy As Double
        Dim dZ As Double

        If corridorState.Mode = CorridorMode.Layout Then
            If _leftMarkedPoint <> "NONE" Then
                oParamPoint = oParamsPoint.Add(_leftMarkedPoint)
                oParamPoint.SetPoint(point8.Offset, point8.Elevation, 0.0)
            End If
            If _rightMarkedPoint <> "NONE" Then
                oParamPoint = oParamsPoint.Add(_rightMarkedPoint)
                oParamPoint.SetPoint(point9.Offset, point9.Elevation, 0.0)
            End If
        End If

        If Not currentAlignmentId = Nothing Then
            Dim currentAlignment As Alignment
            currentAlignment = tm.GetObject(currentAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)

            If _leftMarkedPoint <> "NONE" Then
                oParamPoint = oParamsPoint.Add(_leftMarkedPoint)
                'to get origin point's world coordinate values and store into point's content (station, offset, elevation)

                currentAlignment.PointLocation(origin.Station, point8.Offset + origin.Offset, dX, dy)
                dZ = point8.Elevation
                oParamPoint.SetPoint(dX, dy, dZ)
            End If
            If _rightMarkedPoint <> "NONE" Then
                oParamPoint = oParamsPoint.Add(_rightMarkedPoint)
                'to get origin point's world coordinate values and store into point's content (station, offset, elevation)
                currentAlignment.PointLocation(origin.Station, point9.Offset + origin.Offset, dX, dy)
                dZ = point9.Elevation
                oParamPoint.SetPoint(dX, dy, dZ)
            End If
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsDouble.Add("Depth", Math.Abs(_depth))
        paramsDouble.Add("BottomWidth", Math.Abs(_bottomWidth))
        paramsDouble.Add("Sideslope", _sideslope)
        If Utilities.GetVersionInt(corridorState) >= 2011 Then
            paramsDouble.Add("LiningDepth", Math.Abs(_liningDepth) * Math.Sin(Math.Atan(_sideslope)))
        Else
            paramsDouble.Add("LiningDepth", Math.Abs(_liningDepth))
        End If
        paramsString.Add("LeftMarkedPoint", _leftMarkedPoint)
        paramsString.Add("RightMarkedPoint", _rightMarkedPoint)
        paramsDouble.Add("LeftExtensionHeight", Math.Abs(_leftExtensionHeight))
        paramsDouble.Add("LeftBackslopeWidth", Math.Abs(_leftBackslopeWidth))
        paramsDouble.Add("LeftBackslope", _leftBackslope)
        paramsDouble.Add("RightExtensionHeight", Math.Abs(_rightExtensionHeight))
        paramsDouble.Add("RightBackslopeWidth", Math.Abs(_rightBackslopeWidth))
        paramsDouble.Add("RightBackslope", _rightBackslope)

    End Sub

End Class

