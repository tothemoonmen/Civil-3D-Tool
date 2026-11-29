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






Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager


Public Class OverlayCrownBetweenEdges
    Inherits SATemplate

    '          Name: OverlayCrownBetweenEdges
    '
    '   Description: The OverlayCrownBetweenEdges subassembly is used to create a simple
    '                   crowned corridor between two edge-of-pavement points.
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '
    '
    '    Parameters: Name              Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                <LeftEdgeOffset DataType="Double" TypeInfo="16" DisplayName="Left Edge Offset" Description="Distance between deafult attachment point to left edge of pavement. This value is used only if no alignment or marked point is associated to left edge.">12</LeftEdgeOffset>
    '                <RightEdgeOffset DataType="Double" TypeInfo="16" DisplayName="Right Edge Offset" Description="Distance between deafult attachment point to right edge of pavement. This value is used only if no alignment or marked point is associated to right edge">12</RightEdgeOffset>
    '                <LeftEdgeMarkedPoint DataType="String" DisplayName="Left Edge - Marked Point" Description="To provide existing left edge of pavement offset and elevation to start the subassembly (OPTIONAL)">none</LeftEdgeMarkedPoint>
    '                <RightEdgeMarkedPoint DataType="String" DisplayName="Right Edge - Marked Point" Description="To provide existing right edge of pavement offset and elevation to start the subassembly (OPTIONAL)">none</RightEdgeMarkedPoint>
    '                <CrownHeight DataType="Double" TypeInfo="16" DisplayName="Crown Height" Description="Height from the center point of the string line to the crown point">0.33</CrownHeight>
    '                <MinSlope DataType="Double" TypeInfo="16" DisplayName="Right Insert Offset" Description="Minimum % slope allowed for the outside lanes, in the outward direction from the attachment point. The slope is a numeric value">-0.01</MinSlope>
    '                <MaxSlope DataType="Double" TypeInfo="16" DisplayName="Right Inside Sample Offset" Description="Maximum % slope allowed for the outside lanes, in the outward direction from the attachment point.  The slope is a numeric value">-0.03</MaxSlope>
    '                <OverlayDepth DataType="Double" TypeInfo="16" DisplayName="Overlay Depth" Description="Depth of overlay above existing finish grades.">0.3</OverlayDepth>

    Private Const LeftEdgeOffsetDefault = -12.0#
    Private Const RightEdgeOffsetDefault = 12.0#
    Private Const LeftEdgeMarkedPointDefault = "none"
    Private Const RightEdgeMarkedPointDefault = "none"
    Private Const CrownHeightDefault = 0.33
    Private Const MinSlopeDefault = -0.01
    Private Const MaxSlopeDefault = -0.01
    Private Const OverlayDepthDefault = 0.3

    Private Const MedianOffsetDefault = 12 ' used in layout mode


    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Left Edge Alignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5190"

        oParamLong = oParamsLong.Add("Right Edge Alignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5191"

        oParamLong = oParamsLong.Add("Left Edge Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "5192"

        oParamLong = oParamsLong.Add("Right Edge Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "5193"

        oParamLong = oParamsLong.Add("EGTopSurf", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "5194"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler ''

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        oParamsDouble.Add("LeftEdgeOffset", LeftEdgeOffsetDefault)
        oParamsDouble.Add("RightEdgeOffset", RightEdgeOffsetDefault)
        oParamsString.Add("LeftEdgeMarkedPoint", LeftEdgeMarkedPointDefault)
        oParamsString.Add("RightEdgeMarkedPoint", RightEdgeMarkedPointDefault)
        oParamsDouble.Add("CrownHeight", CrownHeightDefault)
        oParamsDouble.Add("MinSlope", MinSlopeDefault)
        oParamsDouble.Add("MaxSlope", MaxSlopeDefault)
        oParamsDouble.Add("OverlayDepth", OverlayDepthDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Left Lane Slope", 0)
        oParam.DisplayName = "5180"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right Lane Slope", 0)
        oParam.DisplayName = "5181"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the OverlayCrownBetweenEdges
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

        Dim vLeftEdgeOffset As Double
        Try
            vLeftEdgeOffset = oParamsDouble.Value("LeftEdgeOffset")
        Catch
            vLeftEdgeOffset = LeftEdgeOffsetDefault
        End Try


        Dim vRightEdgeOffset As Double
        Try
            vRightEdgeOffset = oParamsDouble.Value("RightEdgeOffset")
        Catch
            vRightEdgeOffset = RightEdgeOffsetDefault
        End Try


        Dim vLeftEdgeMarkedPoint As String
        Try
            vLeftEdgeMarkedPoint = oParamsString.Value("LeftEdgeMarkedPoint")
        Catch
            vLeftEdgeMarkedPoint = LeftEdgeMarkedPointDefault
        End Try

        vLeftEdgeMarkedPoint = UCase(vLeftEdgeMarkedPoint)

        Dim vRightEdgeMarkedPoint As String
        Try
            vRightEdgeMarkedPoint = oParamsString.Value("RightEdgeMarkedPoint")
        Catch
            vRightEdgeMarkedPoint = RightEdgeMarkedPointDefault
        End Try

        vRightEdgeMarkedPoint = UCase(vRightEdgeMarkedPoint)

        Dim vCrownHeight As Double
        Try
            vCrownHeight = oParamsDouble.Value("CrownHeight")
        Catch
            vCrownHeight = CrownHeightDefault
        End Try


        Dim vMinSlope As Double
        Try
            vMinSlope = oParamsDouble.Value("MinSlope")
        Catch
            vMinSlope = MinSlopeDefault
        End Try


        Dim vMaxSlope As Double
        Try
            vMaxSlope = oParamsDouble.Value("MaxSlope")
        Catch
            vMaxSlope = MaxSlopeDefault
        End Try


        Dim vOverlayDepth As Double
        Try
            vOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            vOverlayDepth = OverlayDepthDefault
        End Try

        '*******************************************************
        'On Error GoTo ErrorHandler

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim dLeftEdgePointX As Double
        Dim dLeftEdgePointY As Double
        Dim dRightEdgePointX As Double
        Dim dRightEdgePointY As Double
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point
        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        '---------------------------------------------------------
        ' In layout mode,
        If (corridorState.Mode = CorridorMode.Layout) Then
            dLeftEdgePointX = vLeftEdgeOffset
            dRightEdgePointX = vRightEdgeOffset
            dLeftEdgePointY = -vCrownHeight
            dRightEdgePointY = dLeftEdgePointY
        Else
            '*******************************************************
            'On Error Resume Next

            ' Get existing surface
            'Dim oSurface As Autodesk.Civil.DatabaseServices.surface
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Dim oSurfaceId As ObjectId
            Try
                oSurfaceId = oParamsSurface.Value("EGTopSurf")
            Catch
                oSurfaceId = Nothing
            End Try

            Dim dTempElevation As Double
            Dim dTempOffset As Double
            Dim dMarkStation As Double 'markpoint's station, offset, elevation
            Dim dMarkOffset As Double
            Dim dMarkElevation As Double

            '------------------------------------------------------------------------
            ' calculate LeftEdgeX
            'Dim dLeftEdgeOffset As Double ' offset from Left Edge point to the attachment point
            'Dim oHA_LeftEdge As IAeccAlignment
            Dim oLeftEdgeOffsetTarget As WidthOffsetTarget = Nothing
            Dim oMP_LeftEdge As ParamPoint = Nothing

            Try
                oLeftEdgeOffsetTarget = oParamsOffsetTarget.Value("Left Edge Alignment")
            Catch
                oLeftEdgeOffsetTarget = Nothing
            End Try

            If Not oLeftEdgeOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftEdgeOffsetTarget, AlignmentSide.Left, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Edge Alignment", "OverlayCrownBetweenEdges")
                    dLeftEdgePointX = vLeftEdgeOffset ' use input offset if failed to get alignment
                Else
                    dLeftEdgePointX = dTempOffset - oOrigin.Offset
                End If
            Else
                ' if no alignment provided, get the marked point(to Left Edge)
                Try
                    oMP_LeftEdge = Utilities.GetMarkedPoint(vLeftEdgeMarkedPoint, corridorState)
                Catch
                    oMP_LeftEdge = Nothing
                End Try

                If Not oMP_LeftEdge Is Nothing Then
                    'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
                    Try
                        oAlignment.StationOffset(oMP_LeftEdge.Station, oMP_LeftEdge.Offset, dMarkStation, dMarkOffset)
                    Catch
                    End Try

                    dMarkElevation = oMP_LeftEdge.Elevation
                    dLeftEdgePointX = dMarkOffset - oOrigin.Offset
                    dLeftEdgePointY = dMarkElevation - oOrigin.Elevation
                Else
                    ' if no alignment and no marked point, use the input value
                    dLeftEdgePointX = vLeftEdgeOffset
                End If

            End If

            '------------------------------------------------------------------------
            ' calculate LeftEdgeY


            Dim oLeftEdgeElevationTarget As SlopeElevationTarget = Nothing
            Dim dLeftEdgeElevation As Double

            Try
                oLeftEdgeElevationTarget = oParamsElevationTarget.Value("Left Edge Profile")

            Catch
                oLeftEdgeElevationTarget = Nothing
            End Try

            If Not oLeftEdgeElevationTarget Is Nothing Then
                Try
                    dLeftEdgeElevation = oLeftEdgeElevationTarget.GetElevation(oAlignmentId, oOrigin.Station, AlignmentSide.Left)
                    dLeftEdgePointY = dLeftEdgeElevation - oOrigin.Elevation
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Edge Profile", "OverlayCrownBetweenEdges")
                End Try
            Else
                ' if no profile, find out the surface elevation.
                If Not oSurfaceId = Nothing And oMP_LeftEdge Is Nothing Then
                    Try
                        Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLeftEdgePointX + oOrigin.Offset, dTempElevation)
                    Catch
                    End Try

                    dLeftEdgePointY = dTempElevation - oOrigin.Elevation
                Else
                    ' no profile, no surface, no marked point, throws error message
                    If oMP_LeftEdge Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "OverlayCrownBetweenEdges")
                        Exit Sub
                    Else
                        ' dLeftEdgePointY has been set
                    End If
                End If
            End If

            '------------------------------------------------------------------------
            ' calculate RightEdgeX
            'Dim dRightEdgeOffset As Double ' offset from Right Edge point to the attachment point
            Dim oRightEdgeOffsetTarget As WidthOffsetTarget = Nothing
            Dim oMP_RightEdge As ParamPoint = Nothing
            Try
                oRightEdgeOffsetTarget = oParamsOffsetTarget.Value("Right Edge Alignment")
            Catch
                oRightEdgeOffsetTarget = Nothing
            End Try

            If Not oRightEdgeOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightEdgeOffsetTarget, AlignmentSide.Right, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Edge Alignment", "OverlayCrownBetweenEdges")
                    dRightEdgePointX = vRightEdgeOffset ' use input offset if failed to get alignment
                Else
                    dRightEdgePointX = dTempOffset - oOrigin.Offset
                End If
            Else
                ' if no alignment provided, get the marked point(to Right Edge)

                Try
                    oMP_RightEdge = Utilities.GetMarkedPoint(CStr(vRightEdgeMarkedPoint), corridorState)
                Catch
                    oMP_RightEdge = Nothing
                End Try
                If Not oMP_RightEdge Is Nothing Then
                    'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
                    Try
                        oAlignment.StationOffset(oMP_RightEdge.Station, oMP_RightEdge.Offset, dMarkStation, dMarkOffset)
                    Catch
                    End Try

                    dMarkElevation = oMP_RightEdge.Elevation
                    dRightEdgePointX = dMarkOffset - oOrigin.Offset
                    dRightEdgePointY = dMarkElevation - oOrigin.Elevation
                Else
                    ' if no alignment and no marked point, use the input value
                    dRightEdgePointX = vRightEdgeOffset
                End If

                '************************************************************
                'On Error GoTo ErrorHandler
            End If

            '------------------------------------------------------------------------
            ' calculate RightEdgeY

            Dim oRightEdgeElevationTarget As SlopeElevationTarget = Nothing
            Dim dRightEdgeElevation As Double

            '*******************************************************
            'On Error Resume Next
            'Err.Clear()
            Try
                oRightEdgeElevationTarget = oParamsElevationTarget.Value("Right Edge Profile")

            Catch
                oRightEdgeElevationTarget = Nothing
            End Try

            If Not oRightEdgeElevationTarget Is Nothing Then
                Try
                    dRightEdgeElevation = oRightEdgeElevationTarget.GetElevation(oAlignmentId, oOrigin.Station, AlignmentSide.Right)
                    dRightEdgePointY = dRightEdgeElevation - oOrigin.Elevation
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Edge Profile", "OverlayCrownBetweenEdges")
                End Try
            Else
                ' if no profile, find out the surface elevation.
                If Not oSurfaceId = Nothing And oMP_RightEdge Is Nothing Then
                    Try
                        Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRightEdgePointX + oOrigin.Offset, dTempElevation)
                    Catch
                    End Try

                    dRightEdgePointY = dTempElevation - oOrigin.Elevation
                Else
                    ' no profile, no surface and no marked point, throws error message
                    If oMP_RightEdge Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "OverlayCrownBetweenEdges")
                        Exit Sub
                    Else
                        'dRightEdgePointY has been set
                    End If
                End If
            End If

            '*****************************************************
            'On Error GoTo ErrorHandler
        End If

        '-------------------------------------------------------------------------
        ' calculate Crown Point, and adjust it according to MinSlope and MaxSlope
        Dim dCrownPointX As Double
        Dim dCrownPointY As Double
        dCrownPointX = (dLeftEdgePointX + dRightEdgePointX) / 2
        dCrownPointY = (dLeftEdgePointY + dRightEdgePointY) / 2 + vCrownHeight

        '----------------------------------------------------------------------------
        ' only if in corridor model, adjust crownpoint
        Dim dLeftSlope As Double
        Dim dRightSlope As Double
        If (corridorState.Mode <> CorridorMode.Layout) Then
            ' adjust Crown Point according to MinSlope and MaxSlope

            dLeftSlope = -(dCrownPointY - dLeftEdgePointY) / (dCrownPointX - dLeftEdgePointX)
            dRightSlope = (dCrownPointY - dRightEdgePointY) / (dCrownPointX - dRightEdgePointX)

            Dim dMinCrownPointY As Double ' the range of CrownPointY
            Dim dMaxCrownPointY As Double ' MaxY should > MinY, else error

            If (dLeftSlope < dRightSlope) Then
                dMaxCrownPointY = (dCrownPointX - dLeftEdgePointX) * (-vMaxSlope) + dLeftEdgePointY
                dMinCrownPointY = (dRightEdgePointX - dCrownPointY) * (-vMinSlope) + dRightEdgePointY
            Else
                dMaxCrownPointY = (dRightEdgePointX - dCrownPointY) * (-vMaxSlope) + dRightEdgePointY
                dMinCrownPointY = (dCrownPointX - dLeftEdgePointX) * (-vMinSlope) + dLeftEdgePointY
            End If

            ' MaxY should > MinY, else error
            If dMaxCrownPointY < dMinCrownPointY Then
                Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Max %Slope", "OverlayCrownBetweenEdges")
                Exit Sub
            End If

            ' adjust CrownPointY
            If dCrownPointY < dMinCrownPointY Then dCrownPointY = dMinCrownPointY
            If dCrownPointY > dMaxCrownPointY Then dCrownPointY = dMaxCrownPointY
        End If

        '---------------------------------------------------------------------
        ' compute all points' coordinate

        Dim dHorzArray(0 To 6) As Double
        Dim dVertArray(0 To 6) As Double

        dHorzArray(1) = dLeftEdgePointX
        dVertArray(1) = dLeftEdgePointY
        dHorzArray(2) = dCrownPointX
        dVertArray(2) = dCrownPointY
        dHorzArray(3) = dRightEdgePointX
        dVertArray(3) = dRightEdgePointY
        dHorzArray(4) = dHorzArray(1)
        dVertArray(4) = dVertArray(1) - vOverlayDepth
        dHorzArray(5) = dHorzArray(2)
        dVertArray(5) = dVertArray(2) - vOverlayDepth
        dHorzArray(6) = dHorzArray(3)
        dVertArray(6) = dVertArray(3) - vOverlayDepth

        Dim oPointArray(0 To 6) As Point
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.ETW.Code)
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.Crown.Code)
        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.ETW.Code)
        oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.ETWOverlay.Code)
        oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.CrownOverlay.Code)
        oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.ETWOverlay.Code)

        Dim oLinkArray(0 To 5) As Link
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
        oTempPointArray(1) = oPointArray(6)
        oLinkArray(2) = oCorridorLinks.Add(oTempPointArray, "") 'L6

        oTempPointArray(0) = oPointArray(6)
        oTempPointArray(1) = oPointArray(5)
        oLinkArray(3) = oCorridorLinks.Add(oTempPointArray, Codes.Overlay.Code) 'L4

        oTempPointArray(0) = oPointArray(5)
        oTempPointArray(1) = oPointArray(4)
        oLinkArray(4) = oCorridorLinks.Add(oTempPointArray, Codes.Overlay.Code) 'L3

        oTempPointArray(0) = oPointArray(4)
        oTempPointArray(1) = oPointArray(1)
        oLinkArray(5) = oCorridorLinks.Add(oTempPointArray, "") 'L5

        ' add a shape
        corridorShapes.Add(oLinkArray, Codes.Overlay.Code)

        ' output params
        dLeftSlope = -(dCrownPointY - dLeftEdgePointY) / (dCrownPointX - dLeftEdgePointX)
        dRightSlope = (dCrownPointY - dRightEdgePointY) / (dCrownPointX - dRightEdgePointX)

        Dim oParamDouble As ParamDouble
        Try
            oParamDouble = oParamsDouble.Add("Left Lane Slope", dLeftSlope)
            oParamDouble.DisplayName = "5180"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        Try
            oParamDouble = oParamsDouble.Add("Right Lane Slope", dRightSlope)
            oParamDouble.DisplayName = "5181"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("LeftEdgeOffset", dLeftEdgePointX) ' Not "vLeftEdgeOffset"
        oParamsDouble.Add("RightEdgeOffset", dRightEdgePointX) ' NOt "vRightEdgeOffset"
        oParamsString.Add("LeftEdgeMarkedPoint", vLeftEdgeMarkedPoint)
        oParamsString.Add("RightEdgeMarkedPoint", vRightEdgeMarkedPoint)
        oParamsDouble.Add("CrownHeight", vCrownHeight)
        oParamsDouble.Add("MinSlope", vMinSlope)
        oParamsDouble.Add("MaxSlope", vMaxSlope)
        oParamsDouble.Add("OverlayDepth", vOverlayDepth)

    End Sub

End Class
