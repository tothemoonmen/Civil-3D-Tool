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







Public Class SimpleNoiseBarrier
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: SimpleNoiseBarrier
    '
    '   Description: Creates a simple cross-sectional representation of a corridor
    '                lane composed of a single closed shape.  Attachment origin
    '                is at top, most inside portion of lane.
    '
    ' Logical Names: <none>
    '
    '    Parameters: Name        Type    Optional    Default Value    Description
    '                --------------------------------------------------------------
    '                Side        long    no          Right          specifies side to place SA on
    '                TopWidth    double  no          3.0            Width of the top barrier top
    '                ForeSlope   double  no          1.5            Default slope of the barrier forslope link.
    '                BackSlope   double  no          1.5            Default slope of the barrier back slope link.
    '                Height      double  no          9.0            height of the barrier measure from the attachment point elevation
    '                TopsoilThickness double no      0.0            depth of material lining along daylight link
    '                TopsoilShapeCode string yes     "Topsoil"      shape code for the topsoil material
    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDefault = 0 '"right"
    Private Const TopWidthDefault = 3.0#
    Private Const ForeslopeDefault = 1.5
    Private Const BackslopeDefault = 1.5
    Private Const HeightDefault = 9.0#
    Private Const TopsoilThicknessDefault = 0.0
    Private Const TopsoilShapeCodeDefault = "Topsoil"

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ' '*********************************************************

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetSurface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "9690"

    End Sub

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        ' Add the input parameters we use in this script
        paramsLong.Add(Utilities.Side, SideDefault)
        paramsDouble.Add("TopWidth", TopWidthDefault)
        paramsDouble.Add("Foreslope", ForeslopeDefault)
        paramsDouble.Add("Backslope", BackslopeDefault)
        paramsDouble.Add("Height", HeightDefault)
        paramsDouble.Add("TopsoilThickness", TopsoilThicknessDefault)
        paramsString.Add("TopsoilShapeCode", TopsoilShapeCodeDefault)
    End Sub



    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim param As IParam

        param = paramsDouble.Add("Barrier Top Elevation", 0)
        param.DisplayName = "9680"
        If Not param Is Nothing Then param.Access = ParamAccessType.Output

        param = paramsDouble.Add("Barrier Top Offset", 0)
        param.DisplayName = "9681"
        If Not param Is Nothing Then param.Access = ParamAccessType.Output

        param = paramsDouble.Add("TopsoilThickness", TopsoilThicknessDefault)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

        param = paramsDouble.Add("Backslope", BackslopeDefault)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

        param = paramsDouble.Add("Barrier End Offset", 0)
        param.DisplayName = "9682"
        If Not param Is Nothing Then param.Access = ParamAccessType.Output

        param = paramsDouble.Add("Barrier End Elevation", 0)
        param.DisplayName = "9683"
        If Not param Is Nothing Then param.Access = ParamAccessType.Output

    End Sub



    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        Dim side As Long
        Try
            side = paramsLong.Value(Utilities.Side)
        Catch
            side = SideDefault
        End Try

        '---------------------------------------------------------
        ' flip about Y-axis
        Dim flip As Double
        flip = 1.0#
        If side = Utilities.Left Then
            flip = -1.0#
        End If


        '---------------------------------------------------------
        ' Lane dimensions
        Dim topWidth As Double
        Try
            topWidth = paramsDouble.Value("TopWidth")
        Catch
            topWidth = TopWidthDefault
        End Try

        Dim foreslope As Double
        Try
            foreslope = paramsDouble.Value("Foreslope")
        Catch
            foreslope = ForeslopeDefault
        End Try
        If foreslope < 0 Then foreslope = -foreslope ' make backslope > 0

        Dim backslope As Double
        Try
            backslope = paramsDouble.Value("Backslope")
        Catch
            backslope = BackslopeDefault
        End Try
        If backslope > 0 Then backslope = -backslope ' make backslope < 0

        Dim height As Double
        Try
            height = paramsDouble.Value("Height")
        Catch
            height = HeightDefault
        End Try

        Dim topsoilThickness As Double
        Try
            topsoilThickness = paramsDouble.Value("TopsoilThickness")
        Catch
            topsoilThickness = TopsoilThicknessDefault
        End Try

        Dim topsoilShapeCode As String
        Try
            topsoilShapeCode = paramsString.Value("TopsoilShapeCode")
        Catch
            topsoilShapeCode = TopsoilShapeCodeDefault
        End Try

        '---------------------------------------------------------
        ' Check user input
        If topWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "TopWidth", "SimpleNoiseBarrier")
            topWidth = TopWidthDefault
        End If

        If height <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Height", "SimpleNoiseBarrier")
            height = HeightDefault
        End If

        If topsoilThickness < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "topsoilThickness", "SimpleNoiseBarrier")
            topsoilThickness = TopsoilThicknessDefault
        End If


        '---------------------------------------------------------
        ' Create the subassembly points

        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        '---------------------------------------------------------
        Dim bThicknessNotNull As Boolean
        If topsoilThickness = 0 Then
            bThicknessNotNull = True
        Else
            bThicknessNotNull = False
        End If

        Dim bP3IntersectWithSurface As Boolean
        Dim bP9IntersectWithSurface As Boolean

        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Dim oTargetDTMId As ObjectId
        Dim oP3IntersectWithSurface As IPoint
        Dim oP9IntersectWithSurface As IPoint

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(0 To 8) As Double
        Dim dVertArray(0 To 8) As Double

        'P1
        dHorzArray(0) = 0.0#
        dVertArray(0) = 0.0#
        'P4
        dHorzArray(3) = flip * height / foreslope
        dVertArray(3) = height
        'P5
        dHorzArray(4) = dHorzArray(3) + flip * topWidth
        dVertArray(4) = dVertArray(3)
        'P2
        dHorzArray(1) = (dHorzArray(3) + dHorzArray(4)) / 2
        dVertArray(1) = dVertArray(3)
        'P6
        dHorzArray(5) = dHorzArray(0) + flip * topsoilThickness / foreslope
        dVertArray(5) = dVertArray(0)
        'P7
        dHorzArray(6) = dHorzArray(3)
        dVertArray(6) = dVertArray(3) - topsoilThickness
        'P8
        dHorzArray(7) = dHorzArray(4)
        dVertArray(7) = dVertArray(4) - topsoilThickness
        Dim tempPoint As PointInMem = New PointInMem
        If (corridorState.Mode = CorridorMode.Layout) Then
            bP3IntersectWithSurface = False
            bP9IntersectWithSurface = False
        Else
            Try
                oTargetDTMId = oParamsSurface.Value("TargetSurface")
                Try
                    tempPoint.Station = corridorState.CurrentStation
                    tempPoint.Offset = dHorzArray(4) + oOrigin.Offset 'P5
                    tempPoint.Elevation = dVertArray(4) + oOrigin.Elevation
                    oP3IntersectWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, tempPoint, Not (side = Utilities.Left), backslope)
                    If oP3IntersectWithSurface Is Nothing Then
                        bP3IntersectWithSurface = False
                    Else
                        bP3IntersectWithSurface = True
                        dHorzArray(2) = oP3IntersectWithSurface.Offset - oOrigin.Offset
                        dVertArray(2) = oP3IntersectWithSurface.Elevation - oOrigin.Elevation
                    End If
                Catch
                    'Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "LinkSlopeToSurface")
                    'Exit Sub
                    bP3IntersectWithSurface = False
                End Try
                Try
                    tempPoint.Station = corridorState.CurrentStation
                    tempPoint.Offset = dHorzArray(7) + oOrigin.Offset 'P8
                    tempPoint.Elevation = dVertArray(7) + oOrigin.Elevation
                    oP9IntersectWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, tempPoint, Not (side = Utilities.Left), backslope)
                    If oP9IntersectWithSurface Is Nothing Then
                        bP9IntersectWithSurface = False
                    Else
                        bP9IntersectWithSurface = True
                        dHorzArray(8) = oP9IntersectWithSurface.Offset - oOrigin.Offset
                        dVertArray(8) = oP9IntersectWithSurface.Elevation - oOrigin.Elevation
                    End If
                Catch
                    'Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "LinkSlopeToSurface")
                    'Exit Sub
                    bP9IntersectWithSurface = False
                End Try
            Catch
                bP3IntersectWithSurface = False
                bP9IntersectWithSurface = False
            End Try
        End If
        'P3
        If Not bP3IntersectWithSurface Then
            dHorzArray(2) = dHorzArray(4) - flip * height / backslope
            dVertArray(2) = dVertArray(4) - height
        End If
        'P9
        If Not bP9IntersectWithSurface Then
            dHorzArray(8) = dHorzArray(2) + flip * topsoilThickness / backslope
            dVertArray(8) = dVertArray(2)
        End If


        Dim oPointArray(0 To 8) As Point
        oPointArray(0) = corridorPoints.Add(dHorzArray(0), dVertArray(0), "")

        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        oPointArray(1).Codes.TryAdd(Codes.RWTop.Code)

        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        oPointArray(2).Codes.TryAdd(Codes.RWOutside.Code)
        If bP3IntersectWithSurface Then oPointArray(2).Codes.TryAdd(Codes.Daylight.Code)

        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        If topWidth > 0 Then oPointArray(3).Codes.TryAdd(Codes.BenchIn.Code)

        oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        If topWidth > 0 Then oPointArray(4).Codes.TryAdd(Codes.BenchOut.Code)

        If topsoilThickness > 0 Then
            oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")

            oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")

            oPointArray(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")

            oPointArray(8) = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")
        End If
        '---------------------------------------------------------
        ' Create the subassembly links

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkPointArray(1) As Point
        Dim oLinkArray(0 To 7) As Link
        'L1
        oLinkPointArray(0) = oPointArray(0)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(0).Codes.TryAdd(Codes.Top.Code)
        oLinkArray(0).Codes.TryAdd(Codes.Barrier.Code)
        If topsoilThickness = 0 Then oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
        'L2
        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(1).Codes.TryAdd(Codes.Top.Code)
        oLinkArray(1).Codes.TryAdd(Codes.Barrier.Code)
        If topsoilThickness = 0 Then oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
        'L3
        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(2).Codes.TryAdd(Codes.Top.Code)
        oLinkArray(2).Codes.TryAdd(Codes.Barrier.Code)
        If topsoilThickness = 0 Then oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
        'L4
        If topsoilThickness > 0 Then
            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(0)
            oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(7).Codes.TryAdd(Codes.Datum.Code)
            'L5
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(5)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(6).Codes.TryAdd(Codes.Datum.Code)
            'L6
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(6)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
            'L7
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(7)
            oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
            'L8
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(8)
            oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            If bP3IntersectWithSurface = False And bP9IntersectWithSurface = False Then
                oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
            End If
        End If


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oShape1 As Autodesk.Civil.DatabaseServices.Shape
        If topsoilThickness > 0 Then
            oShape1 = corridorShapes.Add(oLinkArray, "")
            oShape1.Codes.TryAdd(topsoilShapeCode)
        End If

        Dim param As IParam

        If (corridorState.Mode <> CorridorMode.Layout) Then
            param = paramsDouble.Add("Barrier Top Elevation", dVertArray(1))
            If Not param Is Nothing Then
                param.DisplayName = "9680"
                param.Access = ParamAccessType.Output
            End If

            param = paramsDouble.Add("Barrier Top Offset", dHorzArray(1))
            If Not param Is Nothing Then
                param.DisplayName = "9681"
                param.Access = ParamAccessType.Output
            End If

            param = paramsDouble.Add("TopsoilThickness", topsoilThickness)
            If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

            param = paramsDouble.Add("BackSlope", backslope)
            If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

            param = paramsDouble.Add("Barrier End Offset", dHorzArray(2))
            If Not param Is Nothing Then
                param.DisplayName = "9682"
                param.Access = ParamAccessType.Output
            End If

            param = paramsDouble.Add("Barrier End Elevation", dVertArray(2))
            If Not param Is Nothing Then
                param.DisplayName = "9683"
                param.Access = ParamAccessType.Output
            End If

        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsLong.Add(Utilities.Side, side)
        paramsDouble.Add("TopWidth", topWidth)
        paramsDouble.Add("Foreslope", foreslope)
        paramsDouble.Add("Backslope", backslope)
        paramsDouble.Add("Height", height)
        paramsDouble.Add("TopsoilThickness", topsoilThickness)
        paramsString.Add("TopsoilShapeCode", topsoilShapeCode)

    End Sub

End Class


