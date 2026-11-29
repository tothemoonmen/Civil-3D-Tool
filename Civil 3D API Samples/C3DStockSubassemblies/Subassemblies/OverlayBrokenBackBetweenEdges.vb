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



Public Class OverlayBrokenBackBetweenEdges
    Inherits SATemplate

    '          Name: OverlayBrokenBackBetweenEdges
    '
    '   Description:
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '
    '
    '    Parameters: Name              Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                <LeftFlangeOffset DataType="Double" TypeInfo="16" DisplayName="Left Flange Offset" Description="Distance between attachment point to left edge of pavement. This value is used only if no alignment or marked point is associated to left edge.">-18</LeftFlangeOffset>
    '                <RightFlangeOffset DataType="Double" TypeInfo="16" DisplayName="Right Flange Offset" Description="Distance between attachment point to right edge of pavement. This value is used only if no alignment or marked point is associated to right edge.">18</RightFlangeOffset>
    '                <LeftFlangeMarkedPoint DataType="String" DisplayName="Left Flange - Marked Point" Description="To provide existing left edge of pavement offset and elevation to start the subassembly (OPTIONAL)">none</LeftFlangeMarkedPoint>
    '                <RightFlangeMarkedPoint DataType="String" DisplayName="Right Flange - Marked Point" Description="To provide existing right edge of pavement offset and elevation to start the subassembly (OPTIONAL)">none</RightFlangeMarkedPoint>
    '                <MinimumOverlayDepth DataType="Double" TypeInfo="16" DisplayName="Minimum Overlay Depth" Description="Minimum depth of overlay at the quarter points and crown">0.33</MinimumOverlayDepth>
    '                <InsideMinSlope DataType="Double" TypeInfo="25" DisplayName="Inside Min %Slope" Description="Minimum % slope allowed for the inside lanes, in the outward direction from the attachment point. The slope is a numeric value.">-1</InsideMinSlope>
    '                <InsideMaxSlope DataType="Double" TypeInfo="25" DisplayName="Inside Max %Slope" Description="Maximum % slope allowed for the inside lanes, in the outward direction from the attachment point.  The slope is a numeric value">-4</InsideMaxSlope>
    '                <OutsideMinSlope DataType="Double" TypeInfo="25" DisplayName="Outside Min %Slope" Description="Minimum % slope allowed for the outside lanes, in the outward direction from the attachment point. The slope is a numeric value">-2</OutsideMinSlope>
    '                <OutsideMaxSlope DataType="Double" TypeInfo="25" DisplayName="Outside Max %Slope" Description="Maximum % slope allowed for the outside lanes, in the outward direction from the attachment point.  The slope is a numeric value">-6</OutsideMaxSlope>
    '                <MaxBreakover DataType="Double" TypeInfo="25" DisplayName="Max Breakover" Description="Maximum breakover, in % slope, at the centerline">4</MaxBreakover>
    '                <MinCrownDeflection DataType="Double" TypeInfo="16" DisplayName="Min Crown Deflection" Description="Minimum crown deflection at the quarter points.">0.16</MinCrownDeflection>


    Private Const LeftFlangeOffsetDefault = -18.0#
    Private Const RightFlangeOffsetDefault = 18.0#
    Private Const LeftFlangeMarkedPointDefault = "none"
    Private Const RightFlangeMarkedPointDefault = "none"
    Private Const MinimumOverlayDepthDefault = 0.33
    Private Const InsideMinSlopeDefault = -0.01
    Private Const InsideMaxSlopeDefault = -0.04
    Private Const OutsideMinSlopeDefault = -0.02
    Private Const OutsideMaxSlopeDefault = -0.06
    Private Const MaxBreakoverDefault = 0.04
    Private Const MinCrownDeflectionDefault = 0.16


    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Left Flange Alignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "4990"

        oParamLong = oParamsLong.Add("Right Flange Alignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "4991"

        oParamLong = oParamsLong.Add("Left Flange Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "4992"

        oParamLong = oParamsLong.Add("Right Flange Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "4993"

        oParamLong = oParamsLong.Add("EGTopSurf", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "4994"


    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler ''


        ' Retrieve parameter buckets from the corridor state

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        oParamsDouble.Add("LeftFlangeOffset", LeftFlangeOffsetDefault)
        oParamsDouble.Add("RightFlangeOffset", RightFlangeOffsetDefault)
        oParamsString.Add("LeftFlangeMarkedPoint", LeftFlangeMarkedPointDefault)
        oParamsString.Add("RightFlangeMarkedPoint", RightFlangeMarkedPointDefault)
        oParamsDouble.Add("MinimumOverlayDepth", MinimumOverlayDepthDefault)
        oParamsDouble.Add("InsideMinSlope", InsideMinSlopeDefault)
        oParamsDouble.Add("InsideMaxSlope", InsideMaxSlopeDefault)
        oParamsDouble.Add("OutsideMinSlope", OutsideMinSlopeDefault)
        oParamsDouble.Add("OutsideMaxSlope", OutsideMaxSlopeDefault)
        oParamsDouble.Add("MaxBreakover", MaxBreakoverDefault)
        oParamsDouble.Add("MinCrownDeflection", MinCrownDeflectionDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler


        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Left Inside Lane Slope", 0)
        oParam.DisplayName = "4980"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right Inside Lane Slope", 0)
        oParam.DisplayName = "4981"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Left Outside Lane Slope", 0)
        oParam.DisplayName = "4982"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right Outside Lane Slope", 0)
        oParam.DisplayName = "4983"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output


    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the OverlayBrokenBackBetweenEdges
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next


        Dim vLeftFlangeOffset As Double
        Try
            vLeftFlangeOffset = oParamsDouble.Value("LeftFlangeOffset")
        Catch
            vLeftFlangeOffset = LeftFlangeOffsetDefault
        End Try


        Dim vRightFlangeOffset As Double
        Try
            vRightFlangeOffset = oParamsDouble.Value("RightFlangeOffset")
        Catch
            vRightFlangeOffset = RightFlangeOffsetDefault
        End Try


        Dim vLeftFlangeMarkedPoint As String
        Try
            vLeftFlangeMarkedPoint = oParamsString.Value("LeftFlangeMarkedPoint")
        Catch
            vLeftFlangeMarkedPoint = LeftFlangeMarkedPointDefault
        End Try

        vLeftFlangeMarkedPoint = UCase(vLeftFlangeMarkedPoint)

        Dim vRightFlangeMarkedPoint As String
        Try
            vRightFlangeMarkedPoint = oParamsString.Value("RightFlangeMarkedPoint")
        Catch
            vRightFlangeMarkedPoint = RightFlangeMarkedPointDefault
        End Try

        vRightFlangeMarkedPoint = UCase(vRightFlangeMarkedPoint)

        Dim vMinimumOverlayDepth As Double
        Try
            vMinimumOverlayDepth = oParamsDouble.Value("MinimumOverlayDepth")
        Catch
            vMinimumOverlayDepth = MinimumOverlayDepthDefault
        End Try


        Dim vInsideMinSlope As Double
        Try
            vInsideMinSlope = oParamsDouble.Value("InsideMinSlope")
        Catch
            vInsideMinSlope = InsideMinSlopeDefault
        End Try


        Dim vInsideMaxSlope As Double
        Try
            vInsideMaxSlope = oParamsDouble.Value("InsideMaxSlope")
        Catch
            vInsideMaxSlope = InsideMaxSlopeDefault
        End Try


        Dim vOutsideMinSlope As Double
        Try
            vOutsideMinSlope = oParamsDouble.Value("OutsideMinSlope")
        Catch
            vOutsideMinSlope = OutsideMinSlopeDefault
        End Try


        Dim vOutsideMaxSlope As Double
        Try
            vOutsideMaxSlope = oParamsDouble.Value("OutsideMaxSlope")
        Catch
            vOutsideMaxSlope = OutsideMaxSlopeDefault
        End Try


        Dim vMaxBreakover As Double
        Try
            vMaxBreakover = oParamsDouble.Value("MaxBreakover")
        Catch
            vMaxBreakover = MaxBreakoverDefault
        End Try


        Dim vMinCrownDeflection As Double
        Try
            vMinCrownDeflection = oParamsDouble.Value("MinCrownDeflection")
        Catch
            vMinCrownDeflection = MinCrownDeflectionDefault
        End Try


        '*********************************************************
        'On Error GoTo ErrorHandler

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim dLeftFlangePointX As Double
        Dim dLeftFlangePointY As Double
        Dim dRightFlangePointX As Double
        Dim dRightFlangePointY As Double
        Dim dCrownPointX As Double
        Dim dCrownPointY As Double

        Dim dLeftQuarterPointX As Double
        Dim dLeftQuarterPointY As Double

        Dim dRightQuarterPointX As Double
        Dim dRightQuarterPointY As Double

        Dim dP7Y As Double, dP8Y As Double, dP9Y As Double

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point
        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        'The following vars are used in the big if...else and the codes after it
        Dim dLeftOutsideSlope As Double
        Dim dRightOutsideSlope As Double
        Dim dLeftInsideSlope As Double
        Dim dRightInsideSlope As Double

        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)




        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' In layout mode, calculate crownpoint first
            dLeftFlangePointX = vLeftFlangeOffset
            dRightFlangePointX = vRightFlangeOffset

            ' calculate crownpoint first
            dCrownPointX = (dLeftFlangePointX + dRightFlangePointX) / 2
            dCrownPointY = 0

            dLeftQuarterPointX = (dLeftFlangePointX + dCrownPointX) / 2
            dLeftQuarterPointY = dCrownPointY - (dCrownPointX - dLeftQuarterPointX) * (-vInsideMinSlope)
            dRightQuarterPointX = (dRightFlangePointX + dCrownPointX) / 2
            dRightQuarterPointY = dCrownPointY - (dRightQuarterPointX - dCrownPointX) * (-vInsideMinSlope)

            dLeftFlangePointY = dLeftQuarterPointY - (dLeftQuarterPointX - dLeftFlangePointX) * (-vOutsideMinSlope)
            dRightFlangePointY = dRightQuarterPointY - (dRightFlangePointX - dRightQuarterPointX) * (-vOutsideMinSlope)

            '-------------------------------------------------------------
            ' calculate P7,P8,P9's Y position
            dP7Y = dLeftQuarterPointY - vMinimumOverlayDepth
            dP8Y = dCrownPointY - vMinimumOverlayDepth
            dP9Y = dRightQuarterPointY - vMinimumOverlayDepth

        Else
            '--------------------------------------------------------
            ' in corridor mode, calculate leftFlangePoint and rightFlangePoint first
            '*********************************************************
            'On Error Resume Next

            ' Get existing surface
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Dim oSurface As Autodesk.Civil.DatabaseServices.surface
            Dim oSurfaceId As ObjectId
            ' if surface is mandatory
            Try
                oSurfaceId = oParamsSurface.Value("EGTopSurf")
                oSurface = tm.GetObject(oSurfaceId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "OverlayBrokenBackBetweenEdges")
                Exit Sub
            End Try



            Dim dTempElevation As Double
            Dim dTempOffset As Double
            Dim dMarkStation As Double 'markpoint's station, offset, elevation
            Dim dMarkOffset As Double
            Dim dMarkElevation As Double
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            '------------------------------------------------------------------------
            ' calculate LeftFlangeX
            'Dim dLeftFlangeOffset As Double ' offset from Left Flange point to the attachment point
            'Dim oHA_LeftFlange As Alignment
            Dim oLeftFlangeOffsetTarget As WidthOffsetTarget = Nothing
            Dim oMP_LeftFlange As ParamPoint = Nothing

            Try
                oLeftFlangeOffsetTarget = oParamsOffsetTarget.Value("Left Flange Alignment")
            Catch
                oLeftFlangeOffsetTarget = Nothing
            End Try

            If Not oLeftFlangeOffsetTarget Is Nothing Then

                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftFlangeOffsetTarget, AlignmentSide.Left, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Flange Alignment", "OverlayBrokenBackBetweenEdges")
                    dLeftFlangePointX = vLeftFlangeOffset ' use input offset if failed to get alignment
                Else
                    dLeftFlangePointX = dTempOffset - oOrigin.Offset
                End If
            Else
                ' if no alignment provided, get the marked point(to Left Flange)

                Try
                    oMP_LeftFlange = Utilities.GetMarkedPoint(vLeftFlangeMarkedPoint, corridorState)
                Catch
                    oMP_LeftFlange = Nothing
                End Try

                If Not oMP_LeftFlange Is Nothing Then
                    'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
                    oAlignment.StationOffset(oMP_LeftFlange.Station, oMP_LeftFlange.Offset, dMarkStation, dMarkOffset)
                    dMarkElevation = oMP_LeftFlange.Elevation

                    dLeftFlangePointX = dMarkOffset - oOrigin.Offset
                    dLeftFlangePointY = dMarkElevation - oOrigin.Elevation
                Else
                    ' if no alignment and no marked point, use the input value
                    dLeftFlangePointX = vLeftFlangeOffset
                End If

            End If

            '------------------------------------------------------------------------
            ' calculate LeftFlangeY
            Dim oAlignmentParent As Alignment = Nothing

            Dim oLeftFlangeElevationTarget As SlopeElevationTarget = Nothing

            Dim dLeftFlangeElevation As Double

            'Err.Clear()
            Try
                oLeftFlangeElevationTarget = oParamsElevationTarget.Value("Left Flange Profile")
            Catch
                oLeftFlangeElevationTarget = Nothing
            End Try

            If Not oLeftFlangeElevationTarget Is Nothing Then
                Try
                    dLeftFlangeElevation = oLeftFlangeElevationTarget.GetElevation(oAlignmentId, oOrigin.Station, AlignmentSide.Left)
                    dLeftFlangePointY = dLeftFlangeElevation - oOrigin.Elevation
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Flange Profile", "OverlayBrokenBackBetweenEdges")
                End Try
            Else
                ' if no profile, find out the surface elevation.
                If Not oSurface Is Nothing And oMP_LeftFlange Is Nothing Then
                    Try
                        Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLeftFlangePointX + oOrigin.Offset, dTempElevation)
                    Catch
                    End Try
                    dLeftFlangePointY = dTempElevation - oOrigin.Elevation
                Else
                    ' no profile, no surface, no marked point, throws error message
                    If oMP_LeftFlange Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "OverlayBrokenBackBetweenEdges")
                        Exit Sub
                    Else
                        ' dLeftFlangePointY has been set
                    End If
                End If
            End If

            '------------------------------------------------------------------------
            ' calculate RightFlangeX
            'Dim dRightFlangeOffset As Double ' offset from Right Flange point to the attachment point
            'Dim oHA_RightFlange As IAeccAlignment
            Dim oRightFlangeOffsetTarget As WidthOffsetTarget = Nothing
            Dim oMP_RightFlange As ParamPoint = Nothing

            Try
                oRightFlangeOffsetTarget = oParamsOffsetTarget.Value("Right Flange Alignment")

            Catch
                oRightFlangeOffsetTarget = Nothing
            End Try
            If Not oRightFlangeOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightFlangeOffsetTarget, AlignmentSide.Right, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Flange Alignment", "OverlayBrokenBackBetweenEdges")
                    dRightFlangePointX = vRightFlangeOffset ' use input offset if failed to get alignment
                Else
                    dRightFlangePointX = dTempOffset - oOrigin.Offset
                End If
            Else
                ' if no alignment provided, get the marked point(to Right Flange)

                Try
                    oMP_RightFlange = Utilities.GetMarkedPoint(vRightFlangeMarkedPoint, corridorState)
                Catch
                    oMP_RightFlange = Nothing
                End Try
                If Not oMP_RightFlange Is Nothing Then
                    'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
                    Try
                        oAlignment.StationOffset(oMP_RightFlange.Station, oMP_RightFlange.Offset, dMarkStation, dMarkOffset)
                    Catch
                    End Try
                    dMarkElevation = oMP_RightFlange.Elevation

                    dRightFlangePointX = dMarkOffset - oOrigin.Offset
                    dRightFlangePointY = dMarkElevation - oOrigin.Elevation
                Else
                    ' if no alignment and no marked point, use the input value
                    dRightFlangePointX = vRightFlangeOffset
                End If
            End If

            '------------------------------------------------------------------------
            ' calculate RightFlangeY
            Dim oRightFlangeElevationTarget As SlopeElevationTarget = Nothing

            Dim dRightFlangeElevation As Double

            '*********************************************************
            'On Error Resume Next
            'Err.Clear()
            Try
                oRightFlangeElevationTarget = oParamsElevationTarget.Value("Right Flange Profile")
            Catch
                oRightFlangeElevationTarget = Nothing
            End Try

            If Not oRightFlangeElevationTarget Is Nothing Then
                Try
                    dRightFlangeElevation = oRightFlangeElevationTarget.GetElevation(oAlignmentId, oOrigin.Station, AlignmentSide.Right)
                    dRightFlangePointY = dRightFlangeElevation - oOrigin.Elevation
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Flange Profile", "OverlayBrokenBackBetweenEdges")
                End Try
            Else
                ' if no profile, find out the surface elevation.
                If Not oSurfaceId = Nothing And oMP_RightFlange Is Nothing Then
                    Try
                        Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRightFlangePointX + oOrigin.Offset, dTempElevation)
                    Catch
                    End Try
                    dRightFlangePointY = dTempElevation - oOrigin.Elevation
                Else
                    ' no profile, no surface and no marked point, throws error message
                    If oMP_RightFlange Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "OverlayBrokenBackBetweenEdges")
                        Exit Sub
                    Else
                        'dRightFlangePointY has been set
                    End If
                End If
            End If
            '*********************************************************
            'On Error GoTo ErrorHandler

            '-------------------------------------------------------------------------
            ' calculate Crown Point, LeftQuarter, RightQuarter, and adjust it according to MinSlope and MaxSlope
            dCrownPointX = (dLeftFlangePointX + dRightFlangePointX) / 2
            dLeftQuarterPointX = (dLeftFlangePointX + dCrownPointX) / 2
            dRightQuarterPointX = (dRightFlangePointX + dCrownPointX) / 2

            Dim dSurfaceElevAtLeftQuarter As Double
            Dim dSurfaceElevAtCrown As Double
            Dim dSurfaceElevAtRightQuarter As Double

            '*********************************************************
            'On Error Resume Next
            ' get the elevations at the surface, so that we can get dLeftQuarterPointY,dCrownPointY,dRightQuarterPointY
            Try
                Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLeftQuarterPointX + oOrigin.Offset, dTempElevation)
            Catch
            End Try
            dSurfaceElevAtLeftQuarter = dTempElevation - oOrigin.Elevation

            Try
                Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dCrownPointX + oOrigin.Offset, dTempElevation)
            Catch
            End Try

            dSurfaceElevAtCrown = dTempElevation - oOrigin.Elevation
            Try
                Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRightQuarterPointX + oOrigin.Offset, dTempElevation)
            Catch
            End Try
            dSurfaceElevAtRightQuarter = dTempElevation - oOrigin.Elevation
            '*********************************************************
            'On Error GoTo ErrorHandler

            ' Y = surfaceElev + minimumoverlaydepth
            dLeftQuarterPointY = dSurfaceElevAtLeftQuarter + vMinimumOverlayDepth
            dCrownPointY = dSurfaceElevAtCrown + vMinimumOverlayDepth
            dRightQuarterPointY = dSurfaceElevAtRightQuarter + vMinimumOverlayDepth

            ' calculate slopes            
            dLeftOutsideSlope = -(dLeftQuarterPointY - dLeftFlangePointY) / (dLeftQuarterPointX - dLeftFlangePointX)
            dRightOutsideSlope = (dRightQuarterPointY - dRightFlangePointY) / (dRightQuarterPointX - dRightFlangePointX)

            dLeftInsideSlope = -(dCrownPointY - dLeftQuarterPointY) / (dCrownPointX - dLeftQuarterPointX)
            dRightInsideSlope = (dCrownPointY - dRightQuarterPointY) / (dCrownPointX - dRightQuarterPointX)

            ' check inside and outside slopes
            If dLeftInsideSlope > vInsideMinSlope Or dRightInsideSlope > vInsideMinSlope Then
                Utilities.RecordWarning(corridorState, CorridorError.ValueTooLarge, "Inside Min %Slope", "OverlayBrokenBackBetweenEdges")
            End If

            If dLeftInsideSlope < vInsideMaxSlope Or dRightInsideSlope < vInsideMaxSlope Then
                Utilities.RecordWarning(corridorState, CorridorError.ValueTooSmall, "Inside Max %Slope", "OverlayBrokenBackBetweenEdges")
            End If

            If dLeftOutsideSlope > vOutsideMinSlope Or dRightOutsideSlope > vOutsideMinSlope Then
                Utilities.RecordWarning(corridorState, CorridorError.ValueTooLarge, "Outside Min %Slope", "OverlayBrokenBackBetweenEdges")
            End If

            If dLeftOutsideSlope < vOutsideMaxSlope Or dRightOutsideSlope < vOutsideMaxSlope Then
                Utilities.RecordWarning(corridorState, CorridorError.ValueTooSmall, "Outside Max %Slope", "OverlayBrokenBackBetweenEdges")
            End If

            ' check the crown point
            If Abs(dRightInsideSlope + dLeftInsideSlope) > vMaxBreakover Then
                Utilities.RecordWarning(corridorState, CorridorError.ValueTooSmall, "Max Breakover", "OverlayBrokenBackBetweenEdges")
            End If

            ' check the quarter points
            If (dLeftQuarterPointY - (dCrownPointY + dLeftFlangePointY) / 2) < vMinCrownDeflection Or _
                (dRightQuarterPointY - (dCrownPointY + dRightFlangePointY) / 2) < vMinCrownDeflection Then
                Utilities.RecordWarning(corridorState, CorridorError.ValueTooLarge, "Min Crown Deflection", "OverlayBrokenBackBetweenEdges")
            End If

            ' !!!!!!!!!!! attention !!!!!!
            ' quarter points and crown point are not adjusted
            ' if necessary, they will be adjusted. But it's difficult to adjust them.
            ' I will discuss it with Chakri.

            '        Dim dMinCrownPointY As Double ' the range of CrownPointY
            '        Dim dMaxCrownPointY As Double ' MaxY should > MinY, else error
            '
            '        If (dLeftSlope < dRightSlope) Then
            '            dMaxCrownPointY = (dCrownPointX - dLeftFlangePointX) * (-vMaxSlope) + dLeftFlangePointY
            '            dMinCrownPointY = (dRightFlangePointX - dCrownPointY) * (-vMinSlope) + dRightFlangePointY
            '        Else
            '            dMaxCrownPointY = (dRightFlangePointX - dCrownPointY) * (-vMaxSlope) + dRightFlangePointY
            '            dMinCrownPointY = (dCrownPointX - dLeftFlangePointX) * (-vMinSlope) + dLeftFlangePointY
            '        End If
            '
            '        ' MaxY should > MinY, else error
            '        If dMaxCrownPointY < dMinCrownPointY Then
            '            RecordError aeccCorridorErrorValueTooSmall, "Max %Slope", "OverlayBrokenBackBetweenEdges"
            '            Exit Sub
            '        End If
            '
            '        ' adjust CrownPointY
            '        If dCrownPointY < dMinCrownPointY Then dCrownPointY = dMinCrownPointY
            '        If dCrownPointY > dMaxCrownPointY Then dCrownPointY = dMaxCrownPointY
            '
            '        ' adjust Crown Point according to MinSlope and MaxSlope
            '        Dim dLeftSlope As Double
            '        Dim dRightSlope As Double
            '        dLeftSlope = -(dCrownPointY - dLeftFlangePointY) / (dCrownPointX - dLeftFlangePointX)
            '        dRightSlope = (dCrownPointY - dRightFlangePointY) / (dCrownPointX - dRightFlangePointX)
            '
            '        Dim dMinCrownPointY As Double ' the range of CrownPointY
            '        Dim dMaxCrownPointY As Double ' MaxY should > MinY, else error
            '
            '        If (dLeftSlope < dRightSlope) Then
            '            dMaxCrownPointY = (dCrownPointX - dLeftFlangePointX) * (-vMaxSlope) + dLeftFlangePointY
            '            dMinCrownPointY = (dRightFlangePointX - dCrownPointY) * (-vMinSlope) + dRightFlangePointY
            '        Else
            '            dMaxCrownPointY = (dRightFlangePointX - dCrownPointY) * (-vMaxSlope) + dRightFlangePointY
            '            dMinCrownPointY = (dCrownPointX - dLeftFlangePointX) * (-vMinSlope) + dLeftFlangePointY
            '        End If
            '
            '        ' MaxY should > MinY, else error
            '        If dMaxCrownPointY < dMinCrownPointY Then
            '            RecordError aeccCorridorErrorValueTooSmall, "Max %Slope", "OverlayBrokenBackBetweenEdges"
            '            Exit Sub
            '        End If
            '
            '        ' adjust CrownPointY
            '        If dCrownPointY < dMinCrownPointY Then dCrownPointY = dMinCrownPointY
            '        If dCrownPointY > dMaxCrownPointY Then dCrownPointY = dMaxCrownPointY


            '-------------------------------------------------------------
            ' calculate P7,P8,P9's Y position,

            dP7Y = dLeftQuarterPointY - vMinimumOverlayDepth
            dP8Y = dCrownPointY - vMinimumOverlayDepth
            dP9Y = dRightQuarterPointY - vMinimumOverlayDepth
        End If

        '---------------------------------------------------------------------
        ' compute all points' coordinate

        Dim dHorzArray(0 To 10) As Double
        Dim dVertArray(0 To 10) As Double

        dHorzArray(1) = dLeftFlangePointX
        dVertArray(1) = dLeftFlangePointY
        dHorzArray(2) = dLeftQuarterPointX
        dVertArray(2) = dLeftQuarterPointY
        dHorzArray(3) = dCrownPointX
        dVertArray(3) = dCrownPointY
        dHorzArray(4) = dRightQuarterPointX
        dVertArray(4) = dRightQuarterPointY
        dHorzArray(5) = dRightFlangePointX
        dVertArray(5) = dRightFlangePointY
        dHorzArray(6) = dHorzArray(1) ' P6's position will be changed
        dVertArray(6) = dVertArray(1)
        dHorzArray(7) = dHorzArray(2)
        dVertArray(7) = dP7Y
        dHorzArray(8) = dHorzArray(3)
        dVertArray(8) = dP8Y
        dHorzArray(9) = dHorzArray(4)
        dVertArray(9) = dP9Y
        dHorzArray(10) = dHorzArray(5) ' P10's position will be changed
        dVertArray(10) = dVertArray(5)

        Dim oPointArray(0 To 10) As Point
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.ETW.Code)
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.LaneBreak.Code)
        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.Crown.Code)
        oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.LaneBreak.Code)
        oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.ETW.Code)
        oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.ETWOverlay.Code)
        oPointArray(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.LaneBreakOverlay.Code)
        oPointArray(8) = corridorPoints.Add(dHorzArray(8), dVertArray(8), Codes.CrownOverlay.Code)
        oPointArray(9) = corridorPoints.Add(dHorzArray(9), dVertArray(9), Codes.LaneBreakOverlay.Code)
        oPointArray(10) = corridorPoints.Add(dHorzArray(10), dVertArray(10), Codes.ETWOverlay.Code)

        Dim oLinkArray(0 To 9) As Link
        Dim oTempPointArray(1) As Point

        '-------------------------------------------------------
        ' Link array
        oTempPointArray(0) = oPointArray(1)
        oTempPointArray(1) = oPointArray(2)
        oLinkArray(0) = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L1
        oLinkArray(0).Codes.TryAdd(Codes.Pave.Code)

        oTempPointArray(0) = oPointArray(2)
        oTempPointArray(1) = oPointArray(3)
        oLinkArray(1) = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L2
        oLinkArray(1).Codes.TryAdd(Codes.Pave.Code)

        oTempPointArray(0) = oPointArray(3)
        oTempPointArray(1) = oPointArray(4)
        oLinkArray(2) = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L3
        oLinkArray(2).Codes.TryAdd(Codes.Pave.Code)

        oTempPointArray(0) = oPointArray(4)
        oTempPointArray(1) = oPointArray(5)
        oLinkArray(3) = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L4
        oLinkArray(3).Codes.TryAdd(Codes.Pave.Code)

        oTempPointArray(0) = oPointArray(5)
        oTempPointArray(1) = oPointArray(10)
        oLinkArray(4) = oCorridorLinks.Add(oTempPointArray, "") 'L10

        oTempPointArray(0) = oPointArray(10)
        oTempPointArray(1) = oPointArray(9)
        oLinkArray(5) = oCorridorLinks.Add(oTempPointArray, Codes.Overlay.Code) 'L8

        oTempPointArray(0) = oPointArray(9)
        oTempPointArray(1) = oPointArray(8)
        oLinkArray(6) = oCorridorLinks.Add(oTempPointArray, Codes.Overlay.Code) 'L7

        oTempPointArray(0) = oPointArray(8)
        oTempPointArray(1) = oPointArray(7)
        oLinkArray(7) = oCorridorLinks.Add(oTempPointArray, Codes.Overlay.Code) 'L6

        oTempPointArray(0) = oPointArray(7)
        oTempPointArray(1) = oPointArray(6)
        oLinkArray(8) = oCorridorLinks.Add(oTempPointArray, Codes.Overlay.Code) 'L5

        oTempPointArray(0) = oPointArray(6)
        oTempPointArray(1) = oPointArray(1)
        oLinkArray(9) = oCorridorLinks.Add(oTempPointArray, Codes.Overlay.Code) 'L9

        ' add a shape
        corridorShapes.Add(oLinkArray, Codes.Overlay.Code)

        ' output params
        Dim oParamDouble As ParamDouble

        dLeftOutsideSlope = -(dLeftQuarterPointY - dLeftFlangePointY) / (dLeftQuarterPointX - dLeftFlangePointX)
        dRightOutsideSlope = (dRightQuarterPointY - dRightFlangePointY) / (dRightQuarterPointX - dRightFlangePointX)

        dLeftInsideSlope = -(dCrownPointY - dLeftQuarterPointY) / (dCrownPointX - dLeftQuarterPointX)
        dRightInsideSlope = (dCrownPointY - dRightQuarterPointY) / (dCrownPointX - dRightQuarterPointX)

        oParamDouble = oParamsDouble.Add("Left Inside Lane Slope", dLeftInsideSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "4980"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Right Inside Lane Slope", dRightInsideSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "4981"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Left Outside Lane Slope", dLeftOutsideSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "4982"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oParamDouble = oParamsDouble.Add("Right Outside Lane Slope", dRightOutsideSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "4983"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("LeftFlangeOffset", dLeftFlangePointX) ' Not "vLeftFlangeOffset"
        oParamsDouble.Add("RightFlangeOffset", dRightFlangePointX) ' Not "vRightFlangeOffset"
        oParamsString.Add("LeftFlangeMarkedPoint", vLeftFlangeMarkedPoint)
        oParamsString.Add("RightFlangeMarkedPoint", vRightFlangeMarkedPoint)
        oParamsDouble.Add("MinimumOverlayDepth", vMinimumOverlayDepth)
        oParamsDouble.Add("InsideMinSlope", vInsideMinSlope)
        oParamsDouble.Add("InsideMaxSlope", vInsideMaxSlope)
        oParamsDouble.Add("OutsideMinSlope", vOutsideMinSlope)
        oParamsDouble.Add("OutsideMaxSlope", vOutsideMaxSlope)
        oParamsDouble.Add("MaxBreakover", vMaxBreakover)
        oParamsDouble.Add("MinCrownDeflection", vMinCrownDeflection)

    End Sub

End Class
