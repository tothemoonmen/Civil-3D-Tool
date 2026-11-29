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







Public Class ChannelParabolicBottom
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ChannelParabolicBottom
    '
    '   Description: This subassembly is used to create an open channel with parabolic bottom, with optional lining and backslope links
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
    '                CurveTessalationPoints long    No         7                Number of tessalation points on parabolic curve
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

    Private Const DepthDef = 6.0#
    Private Const BottomWidthDef = 6.0#
    Private Const CurveTessalationPointsDef = 7
    Private Const SideslopeDef = 1.0#
    Private Const LiningDepthDef = 0.33
    Private Const LeftMarkedPointDef = "none"
    Private Const RightMarkedPointDef = "none"
    Private Const LeftExtensionHeightDef = 1.67
    Private Const LeftBackslopeWidthDef = 5.0#
    Private Const LeftBackslopeDef = 0.25
    Private Const RightExtensionHeightDef = 1.67
    Private Const RightBackslopeWidthDef = 5.0#
    Private Const RightBackslopeDef = 0.25

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim paramLong As ParamLong

        paramLong = paramsLong.Add("LeftExtensionHeightVA", ParamLogicalNameType.ElevationTarget)
        paramLong.DisplayName = "8290"
        paramLong = paramsLong.Add("LeftBackslopeWidthHA", ParamLogicalNameType.OffsetTarget)
        paramLong.DisplayName = "8291"
        paramLong = paramsLong.Add("LeftBackslopeElevationVA", ParamLogicalNameType.ElevationTarget)
        paramLong.DisplayName = "8292"

        paramLong = paramsLong.Add("RightExtensionHeightVA", ParamLogicalNameType.ElevationTarget)
        paramLong.DisplayName = "8293"
        paramLong = paramsLong.Add("RightBackslopeWidthHA", ParamLogicalNameType.OffsetTarget)
        paramLong.DisplayName = "8294"
        paramLong = paramsLong.Add("RightBackslopeElevationVA", ParamLogicalNameType.ElevationTarget)
        ParamLong.DisplayName = "8295"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        paramsDouble.Add("Depth", DepthDef)
        paramsDouble.Add("BottomWidth", BottomWidthDef)

        paramsLong.Add("CurveTessalationPoints", CurveTessalationPointsDef)

        paramsDouble.Add("Sideslope", SideslopeDef)
        paramsDouble.Add("LiningDepth", LiningDepthDef)

        paramsString.Add("LeftMarkedPoint", LeftMarkedPointDef)
        paramsString.Add("RightMarkedPoint", RightMarkedPointDef)

        paramsDouble.Add("LeftExtensionHeight", LeftExtensionHeightDef)
        paramsDouble.Add("LeftBackslopeWidth", LeftBackslopeWidthDef)
        paramsDouble.Add("LeftBackslope", LeftBackslopeDef)
        paramsDouble.Add("RightExtensionHeight", RightExtensionHeightDef)
        paramsDouble.Add("RightBackslopeWidth", RightBackslopeWidthDef)
        paramsDouble.Add("RightBackslope", RightBackslopeDef)

    End Sub

    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim ParamsElevationTarget As ParamElevationTargetCollection
        ParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim ParamsOffsetTarget As ParamOffsetTargetCollection
        ParamsOffsetTarget = corridorState.ParamsOffsetTarget

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '-------------------------------------------------------
        ' Channel dimensions
        Dim depth As Double
        Try
            depth = paramsDouble.Value("Depth")
        Catch
            depth = DepthDef
        End Try

        Dim bottomWidth As Double
        Try
            bottomWidth = paramsDouble.Value("BottomWidth")
        Catch
            bottomWidth = BottomWidthDef
        End Try

        Dim curveTessalationPoints As Integer
        Try
            curveTessalationPoints = paramsLong.Value("CurveTessalationPoints")
        Catch
            curveTessalationPoints = CurveTessalationPointsDef
        End Try

        Dim sideslope As Double
        Try
            sideslope = paramsDouble.Value("Sideslope")
        Catch
            sideslope = SideslopeDef
        End Try

        Dim liningDepth As Double
        Try
            liningDepth = paramsDouble.Value("LiningDepth")
            If Utilities.GetVersionInt(corridorState) >= 2011 Then
                liningDepth = liningDepth / Math.Sin(Math.Atan(sideslope))
            End If
        Catch
            liningDepth = LiningDepthDef
        End Try

        Dim leftMarkedPoint As String
        Try
            leftMarkedPoint = paramsString.Value("LeftMarkedPoint")
        Catch
            leftMarkedPoint = LeftMarkedPointDef
        End Try
        leftMarkedPoint = UCase(leftMarkedPoint)

        Dim rightMarkedPoint As String
        Try
            rightMarkedPoint = paramsString.Value("RightMarkedPoint")
        Catch
            rightMarkedPoint = RightMarkedPointDef
        End Try
        rightMarkedPoint = UCase(rightMarkedPoint)

        Dim leftExtensionHeight As Double
        Try
            leftExtensionHeight = paramsDouble.Value("LeftExtensionHeight")
        Catch
            leftExtensionHeight = LeftExtensionHeightDef
        End Try

        Dim leftBackslopeWidth As Double
        Try
            leftBackslopeWidth = paramsDouble.Value("LeftBackslopeWidth")
        Catch
            leftBackslopeWidth = LeftBackslopeWidthDef
        End Try

        Dim leftBackslope As Double
        Try
            leftBackslope = paramsDouble.Value("LeftBackslope")
        Catch
            leftBackslope = LeftBackslopeDef
        End Try

        Dim rightExtensionHeight As Double
        Try
            rightExtensionHeight = paramsDouble.Value("RightExtensionHeight")
        Catch
            rightExtensionHeight = RightExtensionHeightDef
        End Try

        Dim rightBackslopeWidth As Double
        Try
            rightBackslopeWidth = paramsDouble.Value("RightBackslopeWidth")
        Catch
            rightBackslopeWidth = RightBackslopeWidthDef
        End Try

        Dim rightBackslope As Double
        Try
            rightBackslope = paramsDouble.Value("RightBackslope")
        Catch
            rightBackslope = RightBackslopeDef
        End Try

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim version As String
        version = Utilities.GetVersion(corridorState)
        If version <> Utilities.R2005 Then
        Else
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim currentAlignmentId As ObjectId = Nothing
        Dim currentAlignment As Alignment
        Dim origin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, currentAlignmentId, origin)

        '---------------------------------------------------------
        ' Check user input
        If depth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Depth", "ChannelParabolicBottom")
            depth = DepthDef
        End If
        If bottomWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "BottomWidth", "ChannelParabolicBottom")
            bottomWidth = BottomWidthDef
        End If
        If curveTessalationPoints < 2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "CurveTessalationPoints", "ChannelParabolicBottom")
            curveTessalationPoints = CurveTessalationPointsDef
        End If
        If curveTessalationPoints > 21 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "CurveTessalationPoints", "ChannelParabolicBottom")
            curveTessalationPoints = CurveTessalationPointsDef
        End If
        If Math.Abs(sideslope) < 0.001 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "Sideslope", "ChannelParabolicBottom")
            sideslope = SideslopeDef
        End If
        If liningDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LiningDepth", "ChannelParabolicBottom")
            liningDepth = LiningDepthDef
        End If
        If liningDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LiningDepth", "ChannelParabolicBottom")
            liningDepth = LiningDepthDef
        End If
        If leftExtensionHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftExtensionHeight", "ChannelParabolicBottom")
            leftExtensionHeight = LeftExtensionHeightDef
        End If
        If leftBackslopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftBackslopeWidth", "ChannelParabolicBottom")
            leftBackslopeWidth = LeftBackslopeWidthDef
        End If
        If rightExtensionHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightExtensionHeight", "ChannelParabolicBottom")
            rightExtensionHeight = RightExtensionHeightDef
        End If
        If rightBackslopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightBackslopeWidth", "ChannelParabolicBottom")
            rightBackslopeWidth = RightBackslopeWidthDef
        End If

        '----------------------------------------------------------------
        ' Get the Logical Assignments and the superElevation slope
        If corridorState.Mode <> CorridorMode.Layout Then
            Dim tempOffset As Double
            Dim elev As Double
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            Dim leftExtensionElevationTarget As SlopeElevationTarget 'slope or elevation target
            leftExtensionElevationTarget = Nothing
            Try
                leftExtensionElevationTarget = ParamsElevationTarget.Value("LeftExtensionHeightVA")
            Catch
                leftExtensionElevationTarget = Nothing
            End Try
            If Not leftExtensionElevationTarget Is Nothing Then
                Try
                    elev = leftExtensionElevationTarget.GetElevation(currentAlignmentId, corridorState.CurrentStation, AlignmentSide.Left)

                    leftExtensionHeight = elev - origin.Elevation
                    If leftExtensionHeight < 0 Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Left Extension Height", "ChannelParabolicBottom")
                        leftExtensionHeight = LeftExtensionHeightDef
                    End If
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Extension Height", "ChannelParabolicBottom")
                End Try

            End If

            Dim leftBackslopeOffsetTarget As WidthOffsetTarget
            Try
                leftBackslopeOffsetTarget = ParamsOffsetTarget.Value("LeftBackslopeWidthHA")
            Catch
                leftBackslopeOffsetTarget = Nothing
            End Try
            If Not leftBackslopeOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(currentAlignmentId, origin.Station, leftBackslopeOffsetTarget, AlignmentSide.Left, tempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Backslope Width", "ChannelParabolicBottom")
                Else
                    leftBackslopeWidth = tempOffset - origin.Offset + Math.Abs(bottomWidth / 2.0# + Math.Abs((depth + leftExtensionHeight) / sideslope) + liningDepth)
                    If leftBackslopeWidth > 0 Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Left Backslope Width", "ChannelParabolicBottom")
                        leftBackslopeWidth = LeftBackslopeWidthDef
                    Else
                        leftBackslopeWidth = Math.Abs(leftBackslopeWidth)
                    End If
                End If
            End If

            If leftBackslopeWidth > 0 Then
                Dim leftBackslopeElevationTarget As SlopeElevationTarget
                Try
                    leftBackslopeElevationTarget = ParamsElevationTarget.Value("LeftBackslopeElevationVA")
                Catch
                    leftBackslopeElevationTarget = Nothing
                End Try
                If Not leftBackslopeElevationTarget Is Nothing Then
                    Try
                        elev = leftBackslopeElevationTarget.GetElevation(currentAlignmentId, corridorState.CurrentStation, AlignmentSide.Left)

                        If elev - origin.Elevation > leftExtensionHeight Then
                            Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Left Backslope Elevation", "ChannelParabolicBottom")
                        Else
                            leftBackslope = (elev - origin.Elevation - leftExtensionHeight) / leftBackslopeWidth
                        End If
                    Catch
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Backslope Elevation", "ChannelParabolicBottom")
                    End Try
                End If
            End If

            Dim rightExtensionElevationTarget As SlopeElevationTarget
            Try
                rightExtensionElevationTarget = ParamsElevationTarget.Value("RightExtensionHeightVA")
            Catch
                rightExtensionElevationTarget = Nothing
            End Try
            If Not rightExtensionElevationTarget Is Nothing Then
                Try
                    elev = rightExtensionElevationTarget.GetElevation(currentAlignmentId, corridorState.CurrentStation, AlignmentSide.Right)

                    rightExtensionHeight = elev - origin.Elevation
                    If rightExtensionHeight < 0 Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Right Extension Height", "ChannelParabolicBottom")
                        rightExtensionHeight = RightExtensionHeightDef
                    End If
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Extension Height", "ChannelParabolicBottom")
                End Try
            End If

            Dim rightBackslopeOffsetTarget As WidthOffsetTarget
            Try
                rightBackslopeOffsetTarget = ParamsOffsetTarget.Value("RightBackslopeWidthHA")
            Catch
                rightBackslopeOffsetTarget = Nothing
            End Try
            If Not rightBackslopeOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(currentAlignmentId, origin.Station, rightBackslopeOffsetTarget, AlignmentSide.Right, tempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Backslope Width", "ChannelParabolicBottom")
                Else
                    rightBackslopeWidth = tempOffset - origin.Offset - Math.Abs(bottomWidth / 2.0# + Math.Abs((depth + rightExtensionHeight) / sideslope) + liningDepth)
                    If rightBackslopeWidth < 0 Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Right Backslope Width", "ChannelParabolicBottom")
                        rightBackslopeWidth = RightBackslopeWidthDef
                    Else
                        rightBackslopeWidth = Math.Abs(rightBackslopeWidth)
                    End If
                End If
            End If

            If rightBackslopeWidth > 0 Then
                Dim rightBackslopeElevationTarget As SlopeElevationTarget
                Try
                    rightBackslopeElevationTarget = ParamsElevationTarget.Value("RightBackslopeElevationVA")
                Catch
                    rightBackslopeElevationTarget = Nothing
                End Try
                If Not rightBackslopeElevationTarget Is Nothing Then
                    Try
                        elev = rightBackslopeElevationTarget.GetElevation(currentAlignmentId, corridorState.CurrentStation, AlignmentSide.Right)

                        If elev - origin.Elevation > rightExtensionHeight Then
                            Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Right Backslope Elevation", "ChannelParabolicBottom")
                        Else
                            rightBackslope = (elev - origin.Elevation - rightExtensionHeight) / rightBackslopeWidth
                        End If
                    Catch
                        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Backslope Elevation", "ChannelParabolicBottom")
                    End Try
                End If
            End If

        End If

        '---------------------------------------------------------

        '---------------------------------------------------------
        ' Create the subassembly points & links
        Dim iIndex As Integer

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points
        Dim corridorLinks As LinkCollection
        corridorLinks = corridorState.Links
        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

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
        Dim olink As Link
        'Dim link1 As Link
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
        'Dim link12 As Link


        Dim shapeLinkArray() As Link

        Dim horzArray(13) As Double
        Dim vertArray(13) As Double

        'Parabolic's parameter:  y=a*x^2 a=Math.Abs(sideslope/bottomWidth)
        Dim parabolicHorz As Double
        Dim parabolicVert As Double

        Dim insideA As Double
        insideA = Math.Abs(sideslope / bottomWidth)
        Dim outSideA As Double
        outSideA = Math.Abs(sideslope / (bottomWidth + liningDepth))
        Dim insideH As Double
        insideH = insideA * (bottomWidth / 2.0#) * (bottomWidth / 2.0#)
        Dim outsideH As Double
        outsideH = outSideA * ((bottomWidth + liningDepth) / 2.0#) * ((bottomWidth + liningDepth) / 2.0#)

        horzArray(1) = 0.0#
        vertArray(1) = -(depth + insideH)
        horzArray(2) = -bottomWidth / 2.0#
        vertArray(2) = -depth
        horzArray(3) = bottomWidth / 2.0#
        vertArray(3) = -depth
        horzArray(4) = horzArray(2) - Math.Abs(depth / sideslope)
        vertArray(4) = 0.0#
        horzArray(5) = horzArray(3) + Math.Abs(depth / sideslope)
        vertArray(5) = 0.0#
        corridorPoints.Add(horzArray(1), vertArray(1), Codes.ChannelFlowline.Code)
        point2 = corridorPoints.Add(horzArray(2), vertArray(2), Codes.Channe_Bottom.Code)
        point3 = corridorPoints.Add(horzArray(3), vertArray(3), Codes.Channe_Bottom.Code)
        point4 = corridorPoints.Add(horzArray(4), vertArray(4), Codes.ChannelTop.Code)
        point5 = corridorPoints.Add(horzArray(5), vertArray(5), Codes.ChannelTop.Code)

        If liningDepth > 0 Then
            horzArray(10) = horzArray(4) - liningDepth
            vertArray(10) = 0.0#
            horzArray(11) = horzArray(5) + liningDepth
            vertArray(11) = 0.0#
            horzArray(12) = horzArray(2) - liningDepth / 2.0#
            vertArray(12) = vertArray(10) - Math.Abs((horzArray(12) - horzArray(10)) * sideslope)
            horzArray(13) = horzArray(3) + liningDepth / 2.0#
            vertArray(13) = vertArray(11) - Math.Abs((horzArray(13) - horzArray(11)) * sideslope)

            point10 = corridorPoints.Add(horzArray(10), vertArray(10), "")
            point11 = corridorPoints.Add(horzArray(11), vertArray(11), "")
            point12 = corridorPoints.Add(horzArray(12), vertArray(12), "")
            point13 = corridorPoints.Add(horzArray(13), vertArray(13), "")

            ReDim shapeLinkArray((7 + 2 * curveTessalationPoints))

            'cal outside parabolic ( from P12 to P13 )
            For iIndex = 0 To curveTessalationPoints
                If iIndex = 0 Then
                    linkPointArray(0) = point12
                Else
                    linkPointArray(0) = linkPointArray(1)
                End If

                If iIndex = curveTessalationPoints Then
                    linkPointArray(1) = point13
                Else
                    parabolicHorz = horzArray(12) + (iIndex + 1) * (bottomWidth + liningDepth) / (curveTessalationPoints + 1)
                    parabolicVert = -(-vertArray(12) + outsideH) + outSideA * parabolicHorz * parabolicHorz
                    linkPointArray(1) = corridorPoints.Add(parabolicHorz, parabolicVert, "")
                End If

                shapeLinkArray(iIndex) = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
            Next iIndex

            linkPointArray(0) = point10
            linkPointArray(1) = point12
            link2 = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
            linkPointArray(0) = point13
            linkPointArray(1) = point11
            link3 = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
            linkPointArray(0) = point4
            linkPointArray(1) = point10
            link8 = corridorLinks.Add(linkPointArray, Codes.Channe_Bottom.Code)
            link8.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point11
            linkPointArray(1) = point5
            link9 = corridorLinks.Add(linkPointArray, Codes.Channe_Bottom.Code)
            link9.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point2
            linkPointArray(1) = point4
            link10 = corridorLinks.Add(linkPointArray, Codes.Channe_Bottom.Code)
            link10.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point5
            linkPointArray(1) = point3
            link11 = corridorLinks.Add(linkPointArray, Codes.Channe_Bottom.Code)
            link11.Codes.TryAdd(Codes.Top.Code)

            shapeLinkArray(curveTessalationPoints + 1) = link3
            shapeLinkArray(curveTessalationPoints + 2) = link9
            shapeLinkArray(curveTessalationPoints + 3) = link11

            'cal inside parabolic( from P3 to P2 )
            For iIndex = 0 To curveTessalationPoints
                If iIndex = 0 Then
                    linkPointArray(0) = point3
                Else
                    linkPointArray(0) = linkPointArray(1)
                End If

                If iIndex = curveTessalationPoints Then
                    linkPointArray(1) = point2
                Else
                    parabolicHorz = horzArray(3) - (iIndex + 1) * bottomWidth / (curveTessalationPoints + 1)
                    parabolicVert = -(depth + insideH) + insideA * parabolicHorz * parabolicHorz
                    linkPointArray(1) = corridorPoints.Add(parabolicHorz, parabolicVert, "")
                End If


                shapeLinkArray(curveTessalationPoints + 4 + iIndex) = corridorLinks.Add(linkPointArray, Codes.Channe_Bottom.Code)
                shapeLinkArray(curveTessalationPoints + 4 + iIndex).Codes.TryAdd(Codes.Top.Code)
            Next iIndex

            shapeLinkArray((curveTessalationPoints + 1) * 2 + 3) = link10
            shapeLinkArray((curveTessalationPoints + 1) * 2 + 4) = link8
            shapeLinkArray((curveTessalationPoints + 1) * 2 + 5) = link2


            corridorShapes.Add(shapeLinkArray, Codes.LiningMaterial.Code)

            horzArray(4) = horzArray(10)
            vertArray(4) = vertArray(10)
            point4 = point10
            horzArray(5) = horzArray(11)
            vertArray(5) = vertArray(11)
            point5 = point11
        Else
            'cal inside parabolic( from P2 to P3 )
            For iIndex = 0 To curveTessalationPoints
                If iIndex = 0 Then
                    linkPointArray(0) = point2
                Else
                    linkPointArray(0) = linkPointArray(1)
                End If

                If iIndex = curveTessalationPoints Then
                    linkPointArray(1) = point3
                Else
                    parabolicHorz = horzArray(2) + (iIndex + 1) * bottomWidth / (curveTessalationPoints + 1)
                    parabolicVert = -(depth + insideH) + insideA * parabolicHorz * parabolicHorz
                    linkPointArray(1) = corridorPoints.Add(parabolicHorz, parabolicVert, "")
                End If

                olink = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
                olink.Codes.TryAdd(Codes.Channe_Bottom.Code)
                olink.Codes.TryAdd(Codes.Top.Code)
            Next iIndex

            linkPointArray(0) = point4
            linkPointArray(1) = point2
            link2 = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
            link2.Codes.TryAdd(Codes.Channe_Bottom.Code)
            link2.Codes.TryAdd(Codes.Top.Code)
            linkPointArray(0) = point3
            linkPointArray(1) = point5
            link3 = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
            link3.Codes.TryAdd(Codes.Channe_Bottom.Code)
            link3.Codes.TryAdd(Codes.Top.Code)
        End If

        If leftExtensionHeight > 0 Then
            horzArray(6) = horzArray(4) - Math.Abs(leftExtensionHeight / sideslope)
            vertArray(6) = vertArray(4) + leftExtensionHeight
            point6 = corridorPoints.Add(horzArray(6), vertArray(6), Codes.ChannelExtension.Code)

            linkPointArray(0) = point4
            linkPointArray(1) = point6
            link4 = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
            link4.Codes.TryAdd(Codes.Top.Code)
            link4.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            horzArray(6) = horzArray(4)
            vertArray(6) = vertArray(4)
            point6 = point4
        End If

        If leftBackslopeWidth > 0 Then
            horzArray(8) = horzArray(6) - leftBackslopeWidth
            vertArray(8) = vertArray(6) - Math.Abs(leftBackslopeWidth * leftBackslope)
            point8 = corridorPoints.Add(horzArray(8), vertArray(8), Codes.ChannelBackslope.Code)

            linkPointArray(0) = point6
            linkPointArray(1) = point8
            link6 = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
            link6.Codes.TryAdd(Codes.Top.Code)
            link6.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            point8 = point6
        End If

        If rightExtensionHeight > 0 Then
            horzArray(7) = horzArray(5) + Math.Abs(rightExtensionHeight / sideslope)
            vertArray(7) = vertArray(5) + rightExtensionHeight
            point7 = corridorPoints.Add(horzArray(7), vertArray(7), Codes.ChannelExtension.Code)

            linkPointArray(0) = point5
            linkPointArray(1) = point7
            link5 = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
            link5.Codes.TryAdd(Codes.Top.Code)
            link5.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            horzArray(7) = horzArray(5)
            vertArray(7) = vertArray(5)
            point7 = point5
        End If

        If rightBackslopeWidth > 0 Then
            horzArray(9) = horzArray(7) + rightBackslopeWidth
            vertArray(9) = vertArray(7) - Math.Abs(rightBackslopeWidth * rightBackslope)
            point9 = corridorPoints.Add(horzArray(9), vertArray(9), Codes.ChannelBackslope.Code)

            linkPointArray(0) = point7
            linkPointArray(1) = point9
            link7 = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
            link7.Codes.TryAdd(Codes.Top.Code)
            link7.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            point9 = point7
        End If

        'add leftMarkedPoint and rightMarkedPoint
        Dim paramsPoint As ParamPointCollection
        paramsPoint = corridorState.ParamsPoint
        Dim paramPoint As ParamPoint
        Dim x As Double
        Dim y As Double
        Dim z As Double

        If corridorState.Mode = CorridorMode.Layout Then
            If leftMarkedPoint <> "NONE" Then
                paramPoint = paramsPoint.Add(leftMarkedPoint)
                paramPoint.SetPoint(point8.Offset, point8.Elevation, 0.0)
            End If
            If rightMarkedPoint <> "NONE" Then
                paramPoint = paramsPoint.Add(rightMarkedPoint)
                paramPoint.SetPoint(point9.Offset, point9.Elevation, 0.0)
            End If
        End If

        If Not currentAlignmentId = Nothing Then
            currentAlignment = HostApplicationServices.WorkingDatabase.TransactionManager().GetObject(currentAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            If leftMarkedPoint <> "NONE" Then
                paramPoint = paramsPoint.Add(leftMarkedPoint)
                'to get origin point's world coordinate values and store into point's content (station, offset, elevation)
                currentAlignment.PointLocation(origin.Station, point8.Offset + origin.Offset, x, y)
                z = point8.Elevation
                paramPoint.SetPoint(x, y, z)
            End If
            If rightMarkedPoint <> "NONE" Then
                paramPoint = paramsPoint.Add(rightMarkedPoint)
                'to get origin point's world coordinate values and store into point's content (station, offset, elevation)
                currentAlignment.PointLocation(origin.Station, point9.Offset + origin.Offset, x, y)
                z = point9.Elevation
                paramPoint.SetPoint(x, y, z)
            End If
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsDouble.Add("Depth", Math.Abs(depth))
        paramsDouble.Add("BottomWidth", Math.Abs(bottomWidth))
        paramsLong.Add("CurveTessalationPoints", curveTessalationPoints)
        paramsDouble.Add("Sideslope", sideslope)
        If Utilities.GetVersionInt(corridorState) >= 2011 Then
            paramsDouble.Add("LiningDepth", Math.Abs(liningDepth) * Math.Sin(Math.Atan(sideslope)))
        Else
            paramsDouble.Add("LiningDepth", Math.Abs(liningDepth))
        End If
        paramsString.Add("LeftMarkedPoint", leftMarkedPoint)
        paramsString.Add("RightMarkedPoint", rightMarkedPoint)
        paramsDouble.Add("LeftExtensionHeight", Math.Abs(leftExtensionHeight))
        paramsDouble.Add("LeftBackslopeWidth", Math.Abs(leftBackslopeWidth))
        paramsDouble.Add("LeftBackslope", leftBackslope)
        paramsDouble.Add("RightExtensionHeight", Math.Abs(rightExtensionHeight))
        paramsDouble.Add("RightBackslopeWidth", Math.Abs(rightBackslopeWidth))
        paramsDouble.Add("RightBackslope", rightBackslope)

    End Sub

End Class
