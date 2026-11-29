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


Public Class SideDitchWithLid
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: SideDitchWithLid
    '
    '   Description: This subassembly is used to create ditch structure to add either on left or right sides of the assembly.
    '                This subassembly also optionally adds daylight links on either side of the structure
    '
    ' Logical Names: Name                       Type       Optional  Description
    '                --------------------------------------------------------------
    '                None
    ' Input Parameters: Name               Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                  long     no         g_iRight         Indicates which side the subassembly is inserted.
    '                DitchBottomWidth      double   no         1.0              Ditch bottom width on the inside
    '                InsideWallThickness   double   no         0.6              Inside Wall Thickness
    '                OutsideWallThickness  double   no         0.6              Outside Wall Thickness
    '                DitchOpeningAtLid     double   no         2.0              Ditch Opening at Lid
    '                InsideWallThicknessAtLid double   no     0.45              Wall Thickness at Lid (Inside)
    '                DitchBedDepth         double   no         0.6              Ditch Bed Depth
    '                DitchDepth            double   no         2.0              Ditch Depth
    '                InsideLidDepth        double   no         0.6              Lid Depth on Inside
    '                OutsideLidDepth       double   no         0.45             Lid Depth on Outside
    '                LidGapToOpening       double   no         0.0              Lid Gap to Opening
    '                OutsideWallThicknessAtLid  double   no    0.45             Wall Thickness at Lid (Outside)
    '                OutsideHingePointDepth     double   no    0.0              Outside Hinge Point Depth
    '                InsideDaylightSlope        double   no    1.0(1:1)         Inside Daylight Slope
    '                InsideBenchWidth      double   no         1.5              Inside Bench Width
    '                InsideBenchSlope      double   no         0.04(4%)         Inside Bench Slope
    '                InsideDaylightWidth   double   no         1.0              Inside Daylight Width
    '                OutsideDaylightWidth  double   no         1.0              Outside daylight Width
    '                OutsideDaylightSlope  double   no         1.0(1:1)         Outside daylight Slope
    '                OutsideBenchWidth     double   no         3.5              Outside Bench Width
    '                OutsideBenchSlope     double   no         0.04(4%)         Outside Bench Slope

    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None

    Private Const Side = Utilities.Right
    Private Const DitchBottomWidthDefault = 1.0#
    Private Const InsideWallThicknessDefault = 0.6
    Private Const OutsideWallThicknessDefault = 0.6
    Private Const DitchOpeningAtLidDefault = 2.0#
    Private Const InsideWallThicknessAtLidDefault = 0.45
    Private Const DitchBedDepthDefault = 0.6
    Private Const DitchDepthDefault = 2.0#
    Private Const InsideLidDepthDefault = 0.6
    Private Const OutsideLidDepthDefault = 0.45
    Private Const LidGapToOpeningDefault = 0.0#
    Private Const OutsideWallThicknessAtLidDefault = 0.45
    Private Const OutsideHingePointDepthDefault = 0.0#
    Private Const InsideDaylightSlopeDefault = 1.0#
    Private Const InsideBenchWidthDefault = 1.5
    Private Const InsideBenchSlopeDefault = 0.04
    Private Const InsideDaylightWidthDefault = 1.0#
    Private Const OutsideDaylightWidthDefault = 1.0#
    Private Const OutsideDaylightSlopeDefault = 1.5
    Private Const OutsideBenchWidthDefault = 0.04
    Private Const OutsideBenchSlopeDefault = 1.0#

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsLong.Add("Side", Side)

        oParamsDouble.Add("DitchBottomWidth", DitchBottomWidthDefault)
        oParamsDouble.Add("InsideWallThickness", InsideWallThicknessDefault)
        oParamsDouble.Add("OutsideWallThickness", OutsideWallThicknessDefault)
        oParamsDouble.Add("DitchOpeningAtLid", DitchOpeningAtLidDefault)
        oParamsDouble.Add("InsideWallThicknessAtLid", InsideWallThicknessAtLidDefault)
        oParamsDouble.Add("DitchBedDepth", DitchBedDepthDefault)
        oParamsDouble.Add("DitchDepth", DitchDepthDefault)
        oParamsDouble.Add("InsideLidDepth", InsideLidDepthDefault)
        oParamsDouble.Add("OutsideLidDepth", OutsideLidDepthDefault)
        oParamsDouble.Add("LidGapToOpening", LidGapToOpeningDefault)
        oParamsDouble.Add("OutsideWallThicknessAtLid", OutsideWallThicknessAtLidDefault)
        oParamsDouble.Add("OutsideHingePointDepth", OutsideHingePointDepthDefault)
        oParamsDouble.Add("InsideDaylightSlope", InsideDaylightSlopeDefault)
        oParamsDouble.Add("InsideBenchWidth", InsideBenchWidthDefault)
        oParamsDouble.Add("InsideBenchSlope", InsideBenchSlopeDefault)
        oParamsDouble.Add("InsideDaylightWidth", InsideDaylightWidthDefault)
        oParamsDouble.Add("OutsideDaylightWidth", OutsideDaylightWidthDefault)
        oParamsDouble.Add("OutsideDaylightSlope", OutsideDaylightSlopeDefault)
        oParamsDouble.Add("OutsideBenchWidth", OutsideBenchWidthDefault)
        oParamsDouble.Add("OutsideBenchSlope", OutsideBenchSlopeDefault)

    End Sub

    ' --------------------------------------------------------------------------
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next

        '-------------------------------------------------------
        ' SideDitchWithLid dimensions
        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = Side
        End Try


        Dim vDitchBottomWidth As Double
        Try
            vDitchBottomWidth = oParamsDouble.Value("DitchBottomWidth")
        Catch
            vDitchBottomWidth = DitchBottomWidthDefault
        End Try


        Dim vInsideWallThickness As Double
        Try
            vInsideWallThickness = oParamsDouble.Value("InsideWallThickness")
        Catch
            vInsideWallThickness = InsideWallThicknessDefault
        End Try


        Dim vOutsideWallThickness As Double
        Try
            vOutsideWallThickness = oParamsDouble.Value("OutsideWallThickness")
        Catch
            vOutsideWallThickness = OutsideWallThicknessDefault
        End Try


        Dim vDitchOpeningAtLid As Double
        Try
            vDitchOpeningAtLid = oParamsDouble.Value("DitchOpeningAtLid")
        Catch
            vDitchOpeningAtLid = DitchOpeningAtLidDefault
        End Try


        Dim vInsideWallThicknessAtLid As Double
        Try
            vInsideWallThicknessAtLid = oParamsDouble.Value("InsideWallThicknessAtLid")
        Catch
            vInsideWallThicknessAtLid = InsideWallThicknessAtLidDefault
        End Try


        Dim vDitchBedDepth As Double
        Try
            vDitchBedDepth = oParamsDouble.Value("DitchBedDepth")
        Catch
            vDitchBedDepth = DitchBedDepthDefault
        End Try


        Dim vDitchDepth As Double
        Try
            vDitchDepth = oParamsDouble.Value("DitchDepth")
        Catch
            vDitchDepth = DitchDepthDefault
        End Try


        Dim vInsideLidDepth As Double
        Try
            vInsideLidDepth = oParamsDouble.Value("InsideLidDepth")
        Catch
            vInsideLidDepth = InsideLidDepthDefault
        End Try


        Dim vOutsideLidDepth As Double
        Try
            vOutsideLidDepth = oParamsDouble.Value("OutsideLidDepth")
        Catch
            vOutsideLidDepth = OutsideLidDepthDefault
        End Try


        Dim vLidGapToOpening As Double
        Try
            vLidGapToOpening = oParamsDouble.Value("LidGapToOpening")
        Catch
            vLidGapToOpening = LidGapToOpeningDefault
        End Try


        Dim vOutsideWallThicknessAtLid As Double
        Try
            vOutsideWallThicknessAtLid = oParamsDouble.Value("OutsideWallThicknessAtLid")
        Catch
            vOutsideWallThicknessAtLid = OutsideWallThicknessAtLidDefault
        End Try


        Dim vOutsideHingePointDepth As Double
        Try
            vOutsideHingePointDepth = oParamsDouble.Value("OutsideHingePointDepth")
        Catch
            vOutsideHingePointDepth = OutsideHingePointDepthDefault
        End Try


        Dim vInsideDaylightSlope As Double
        Try
            vInsideDaylightSlope = oParamsDouble.Value("InsideDaylightSlope")
        Catch
            vInsideDaylightSlope = InsideDaylightSlopeDefault
        End Try


        Dim vInsideBenchWidth As Double
        Try
            vInsideBenchWidth = oParamsDouble.Value("InsideBenchWidth")
        Catch
            vInsideBenchWidth = InsideBenchWidthDefault
        End Try


        Dim vInsideBenchSlope As Double
        Try
            vInsideBenchSlope = oParamsDouble.Value("InsideBenchSlope")
        Catch
            vInsideBenchSlope = InsideBenchSlopeDefault
        End Try


        Dim vInsideDaylightWidth As Double
        Try
            vInsideDaylightWidth = oParamsDouble.Value("InsideDaylightWidth")
        Catch
            vInsideDaylightWidth = InsideDaylightWidthDefault
        End Try


        Dim vOutsideDaylightWidth As Double
        Try
            vOutsideDaylightWidth = oParamsDouble.Value("OutsideDaylightWidth")
        Catch
            vOutsideDaylightWidth = OutsideDaylightWidthDefault
        End Try


        Dim vOutsideDaylightSlope As Double
        Try
            vOutsideDaylightSlope = oParamsDouble.Value("OutsideDaylightSlope")
        Catch
            vOutsideDaylightSlope = OutsideDaylightSlopeDefault
        End Try


        Dim vOutsideBenchWidth As Double
        Try
            vOutsideBenchWidth = oParamsDouble.Value("OutsideBenchWidth")
        Catch
            vOutsideBenchWidth = OutsideBenchWidthDefault
        End Try


        Dim vOutsideBenchSlope As Double
        Try
            vOutsideBenchSlope = oParamsDouble.Value("OutsideBenchSlope")
        Catch
            vOutsideBenchSlope = OutsideBenchSlopeDefault
        End Try

        ' flip about Y-axis
        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
        Else
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oCurrentAlignmentId As ObjectId

        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

        '---------------------------------------------------------
        ' Check user input
        If vDitchBottomWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchBottomWidth", "SideDitchWithLid")
            vDitchBottomWidth = DitchBottomWidthDefault
        End If

        If vInsideWallThickness <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "InsideWallThickness", "SideDitchWithLid")
            vInsideWallThickness = InsideWallThicknessDefault
        End If

        If vOutsideWallThickness <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "OutsideWallThickness", "SideDitchWithLid")
            vOutsideWallThickness = OutsideWallThicknessDefault
        End If

        If vDitchOpeningAtLid <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchOpeningAtLid", "SideDitchWithLid")
            vDitchOpeningAtLid = DitchOpeningAtLidDefault
        End If

        If vInsideWallThicknessAtLid <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "InsideWallThicknessAtLid", "SideDitchWithLid")
            vInsideWallThicknessAtLid = InsideWallThicknessAtLidDefault
        End If

        If vDitchBedDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchBedDepth", "SideDitchWithLid")
            vDitchBedDepth = DitchBedDepthDefault
        End If

        If vDitchDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchDepth", "SideDitchWithLid")
            vDitchDepth = DitchDepthDefault
        End If

        If vInsideLidDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "InsideLidDepth", "SideDitchWithLid")
            vInsideLidDepth = InsideLidDepthDefault
        End If

        If vOutsideLidDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "OutsideLidDepth", "SideDitchWithLid")
            vOutsideLidDepth = OutsideLidDepthDefault
        End If

        If vLidGapToOpening < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LidGapToOpening", "SideDitchWithLid")
            vLidGapToOpening = LidGapToOpeningDefault
        End If

        If vOutsideWallThicknessAtLid < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideWallThicknessAtLid", "SideDitchWithLid")
            vOutsideWallThicknessAtLid = OutsideWallThicknessAtLidDefault
        End If

        If vInsideBenchWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideBenchWidth", "SideDitchWithLid")
            vInsideBenchWidth = InsideBenchWidthDefault
        End If

        If vInsideDaylightWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideDaylightWidth", "SideDitchWithLid")
            vInsideDaylightWidth = InsideDaylightWidthDefault
        End If

        If vOutsideDaylightWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideDaylightWidth", "SideDitchWithLid")
            vOutsideDaylightWidth = OutsideDaylightWidthDefault
        End If

        If vOutsideBenchWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideBenchWidth", "SideDitchWithLid")
            vOutsideBenchWidth = OutsideBenchWidthDefault
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Create the subassembly points & links
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points
        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links
        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point
        Dim oPoint5 As Point
        Dim oPoint6 As Point
        Dim oPoint7 As Point
        Dim oPoint8 As Point
        Dim oPoint9 As Point
        Dim oPoint10 As Point
        Dim oPoint11 As Point
        Dim oPoint12 As Point
        Dim oPoint15 As Point
        Dim oPoint16 As Point
        Dim oPoint17 As Point
        Dim oPoint18 As Point
        Dim oPoint19 As Point
        Dim oPoint20 As Point
        Dim oPoint21 As Point
        Dim oPoint22 As Point
        Dim oPoint23 As Point

        Dim oLinkPointArray(1) As Point
        Dim oLink1 As Link
        Dim oLink2 As Link
        Dim oLink3 As Link
        Dim oLink4 As Link
        Dim oLink5 As Link
        Dim oLink6 As Link
        Dim oLink7 As Link
        Dim oLink8 As Link
        Dim oLink9 As Link
        Dim oLink10 As Link
        Dim oLink11 As Link
        Dim oLink12 As Link
        Dim oLink13 As Link
        Dim oLink14 As Link
        Dim oLink15 As Link
        Dim oLink16 As Link
        'Dim oLink17 As Link 'Unused var
        Dim oLink18 As Link
        Dim oLink19 As Link
        Dim oLink20 As Link
        Dim oLink21 As Link

        Dim oShapeDitchLinkArray(0 To 12) As Link
        Dim oShapeLidLinkArray(0 To 3) As Link

        Dim dHorzArray(0 To 23) As Double
        Dim dVertArray(0 To 23) As Double


        'inside daylight and bench points
        dHorzArray(19) = 0.0#
        dVertArray(19) = 0.0#
        dHorzArray(20) = dFlip * vInsideDaylightWidth
        dVertArray(20) = -vInsideDaylightWidth * Abs(vInsideDaylightSlope)
        dHorzArray(1) = dHorzArray(20) + dFlip * vInsideBenchWidth
        dVertArray(1) = dVertArray(20) - vInsideBenchWidth * Abs(vInsideBenchSlope)
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.DitchIn.Code)
        Try
            oPoint1.Codes.TryAdd(Codes.DitchBack.Code)
        Catch
        End Try

        If vInsideBenchWidth > 0.0# Then
            oPoint20 = corridorPoints.Add(dHorzArray(20), dVertArray(20), "")
            oLinkPointArray(0) = oPoint20
            oLinkPointArray(1) = oPoint1
            oLink19 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            Try
                oLink19.Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try

        Else
            oPoint20 = oPoint1
        End If
        If vInsideDaylightWidth > 0.0# Then
            oPoint19 = corridorPoints.Add(dHorzArray(19), dVertArray(19), "")
            oLinkPointArray(0) = oPoint19
            oLinkPointArray(1) = oPoint20
            oLink18 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            Try
                oLink18.Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try

        Else
            oPoint19 = oPoint20
        End If

        Dim dInsideH As Double
        Dim dOutsideH As Double
        Dim dDeltaW As Double
        Dim dInsideDeltaW As Double
        Dim dOutsideDeltaW As Double

        dInsideH = vInsideLidDepth + vLidGapToOpening + vDitchDepth + vDitchBedDepth
        dOutsideH = vOutsideLidDepth + vLidGapToOpening + vDitchDepth + vDitchBedDepth
        dDeltaW = vInsideWallThicknessAtLid + vDitchOpeningAtLid + vOutsideWallThicknessAtLid - (vInsideWallThickness + vDitchBottomWidth + vOutsideWallThickness)
        If dDeltaW < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "DitchOpeningAtLid", "SideDitchWithLid")
        End If
        dInsideDeltaW = dDeltaW / (1 + dOutsideH / dInsideH)
        dOutsideDeltaW = dDeltaW - dInsideDeltaW

        dHorzArray(2) = dHorzArray(1) + dFlip * vInsideWallThicknessAtLid
        dVertArray(2) = dVertArray(1)
        dHorzArray(5) = dHorzArray(2)
        dVertArray(5) = dVertArray(2) - (vInsideLidDepth + vLidGapToOpening)
        dHorzArray(3) = dHorzArray(1) + dFlip * (vInsideWallThicknessAtLid + vDitchOpeningAtLid)
        dVertArray(3) = dVertArray(1) - (vInsideLidDepth - vOutsideLidDepth)
        dHorzArray(4) = dHorzArray(3) + dFlip * vOutsideWallThicknessAtLid
        dVertArray(4) = dVertArray(3)
        dHorzArray(10) = dHorzArray(3)
        dVertArray(10) = dVertArray(3) - (vOutsideLidDepth + vLidGapToOpening)
        dHorzArray(11) = dHorzArray(1) + dFlip * dInsideDeltaW
        dVertArray(11) = dVertArray(1) - dInsideH
        dHorzArray(12) = dHorzArray(4) - dFlip * dOutsideDeltaW
        dVertArray(12) = dVertArray(11)
        dHorzArray(7) = dHorzArray(11) + dFlip * vInsideWallThickness
        dVertArray(7) = dVertArray(11) + vDitchBedDepth
        dHorzArray(8) = dHorzArray(12) - dFlip * vOutsideWallThickness
        dVertArray(8) = dVertArray(12) + vDitchBedDepth
        dHorzArray(6) = dHorzArray(7) - dFlip * Abs((dHorzArray(1) - dHorzArray(11)) * (dVertArray(5) - dVertArray(7)) / (dVertArray(1) - dVertArray(11)))
        dVertArray(6) = dVertArray(5)
        dHorzArray(9) = dHorzArray(8) + dFlip * Abs((dHorzArray(4) - dHorzArray(12)) * (dVertArray(10) - dVertArray(8)) / (dVertArray(4) - dVertArray(12)))
        dVertArray(9) = dVertArray(10)
        dHorzArray(13) = (dHorzArray(11) + dHorzArray(12)) / 2.0#
        dVertArray(13) = dVertArray(12)
        dHorzArray(14) = (dHorzArray(7) + dHorzArray(8)) / 2.0#
        dVertArray(14) = dVertArray(8)

        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.DitchLidFace.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.DitchLidFace.Code)
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.DitchBack.Code)
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")
        oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
        oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")
        oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
        oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")
        oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), "")
        oPoint10 = corridorPoints.Add(dHorzArray(10), dVertArray(10), "")
        oPoint11 = corridorPoints.Add(dHorzArray(11), dVertArray(11), "")
        oPoint12 = corridorPoints.Add(dHorzArray(12), dVertArray(12), "")
        corridorPoints.Add(dHorzArray(13), dVertArray(13), "")
        corridorPoints.Add(dHorzArray(14), dVertArray(14), "")


        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLink1 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)

        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint5
        oLink7 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint6
        oLink8 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint6
        oLinkPointArray(1) = oPoint7
        oLink9 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint7
        oLinkPointArray(1) = oPoint8
        oLink10 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint8
        oLinkPointArray(1) = oPoint9
        oLink11 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint9
        oLinkPointArray(1) = oPoint10
        oLink12 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint10
        oLinkPointArray(1) = oPoint3
        oLink13 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint4
        oLink3 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint12
        oLink6 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)

        oLinkPointArray(0) = oPoint12
        oLinkPointArray(1) = oPoint11
        oLink5 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)

        oLinkPointArray(0) = oPoint11
        oLinkPointArray(1) = oPoint1
        oLink4 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)

        oShapeDitchLinkArray(0) = oLink1
        oShapeDitchLinkArray(1) = oLink7
        oShapeDitchLinkArray(2) = oLink8
        oShapeDitchLinkArray(3) = oLink9
        oShapeDitchLinkArray(4) = oLink10
        oShapeDitchLinkArray(5) = oLink11
        oShapeDitchLinkArray(6) = oLink12
        oShapeDitchLinkArray(7) = oLink13
        oShapeDitchLinkArray(8) = oLink3
        oShapeDitchLinkArray(9) = oLink6
        oShapeDitchLinkArray(10) = oLink5
        oShapeDitchLinkArray(11) = oLink4
        corridorShapes.Add(oShapeDitchLinkArray, Codes.Ditch.Code)

        'lid points
        dHorzArray(15) = dHorzArray(2) + dFlip * vLidGapToOpening
        dVertArray(15) = dVertArray(2)
        dHorzArray(16) = dHorzArray(3) - dFlip * vLidGapToOpening
        dVertArray(16) = dVertArray(3)
        dHorzArray(17) = dHorzArray(15)
        dVertArray(17) = dVertArray(15) - vInsideLidDepth
        dHorzArray(18) = dHorzArray(16)
        dVertArray(18) = dVertArray(16) - vOutsideLidDepth

        oPoint15 = corridorPoints.Add(dHorzArray(15), dVertArray(15), Codes.LidTop.Code)
        oPoint16 = corridorPoints.Add(dHorzArray(16), dVertArray(16), Codes.LidTop.Code)
        oPoint17 = corridorPoints.Add(dHorzArray(17), dVertArray(17), "")
        oPoint18 = corridorPoints.Add(dHorzArray(18), dVertArray(18), "")

        oLinkPointArray(0) = oPoint15
        oLinkPointArray(1) = oPoint16
        oLink2 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)

        oLinkPointArray(0) = oPoint16
        oLinkPointArray(1) = oPoint18
        oLink16 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint18
        oLinkPointArray(1) = oPoint17
        oLink15 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint17
        oLinkPointArray(1) = oPoint15
        oLink14 = oCorridorLinks.Add(oLinkPointArray, "")

        oShapeLidLinkArray(0) = oLink2
        oShapeLidLinkArray(1) = oLink16
        oShapeLidLinkArray(2) = oLink15
        oShapeLidLinkArray(3) = oLink14
        corridorShapes.Add(oShapeLidLinkArray, Codes.Lid.Code)

        'outside bench and daylight points
        dHorzArray(21) = dHorzArray(16) - dFlip * Abs((dHorzArray(4) - dHorzArray(12)) * (vOutsideHingePointDepth) / (dVertArray(4) - dVertArray(12)))
        dVertArray(21) = dVertArray(4) - vOutsideHingePointDepth
        dHorzArray(22) = dHorzArray(21) + dFlip * vOutsideBenchWidth
        dVertArray(22) = dVertArray(21) + vOutsideBenchWidth * Abs(vOutsideBenchSlope)
        dHorzArray(23) = dHorzArray(22) + dFlip * vOutsideDaylightWidth
        dVertArray(23) = dVertArray(22) + vOutsideDaylightWidth * Abs(vOutsideDaylightSlope)

        If vOutsideHingePointDepth > 0.0# Then
            oPoint21 = corridorPoints.Add(dHorzArray(21), dVertArray(21), Codes.DitchBackFill.Code)
        Else
            oPoint4.Codes.TryAdd(Codes.DitchBackFill.Code)
            oPoint21 = oPoint4
        End If

        If vOutsideBenchWidth > 0.0# Then
            oPoint22 = corridorPoints.Add(dHorzArray(22), dVertArray(22), "")
            oLinkPointArray(0) = oPoint21
            oLinkPointArray(1) = oPoint22
            oLink20 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            oLink20.Codes.TryAdd(Codes.Datum.Code)
        Else
            oPoint22 = oPoint21
        End If

        If vOutsideDaylightWidth > 0.0# Then
            oPoint23 = corridorPoints.Add(dHorzArray(23), dVertArray(23), Codes.DitchOut.Code)
            oLinkPointArray(0) = oPoint22
            oLinkPointArray(1) = oPoint23
            oLink21 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            oLink21.Codes.TryAdd(Codes.Datum.Code)
        Else
            oPoint23 = oPoint22
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("Side", vSide)
        oParamsDouble.Add("DitchBottomWidth", vDitchBottomWidth)
        oParamsDouble.Add("InsideWallThickness", vInsideWallThickness)
        oParamsDouble.Add("OutsideWallThickness", vOutsideWallThickness)
        oParamsDouble.Add("DitchOpeningAtLid", vDitchOpeningAtLid)
        oParamsDouble.Add("InsideWallThicknessAtLid", vInsideWallThicknessAtLid)
        oParamsDouble.Add("DitchBedDepth", vDitchBedDepth)
        oParamsDouble.Add("DitchDepth", vDitchDepth)
        oParamsDouble.Add("InsideLidDepth", vInsideLidDepth)
        oParamsDouble.Add("OutsideLidDepth", vOutsideLidDepth)
        oParamsDouble.Add("LidGapToOpening", vLidGapToOpening)
        oParamsDouble.Add("OutsideWallThicknessAtLid", vOutsideWallThicknessAtLid)
        oParamsDouble.Add("OutsideHingePointDepth", vOutsideHingePointDepth)
        oParamsDouble.Add("InsideDaylightSlope", vInsideDaylightSlope)
        oParamsDouble.Add("InsideBenchWidth", vInsideBenchWidth)
        oParamsDouble.Add("InsideBenchSlope", vInsideBenchSlope)
        oParamsDouble.Add("InsideDaylightWidth", vInsideDaylightWidth)
        oParamsDouble.Add("OutsideDaylightWidth", vOutsideDaylightWidth)
        oParamsDouble.Add("OutsideDaylightSlope", vOutsideDaylightSlope)
        oParamsDouble.Add("OutsideBenchWidth", vOutsideBenchWidth)
        oParamsDouble.Add("OutsideBenchSlope", vOutsideBenchSlope)

    End Sub

End Class
