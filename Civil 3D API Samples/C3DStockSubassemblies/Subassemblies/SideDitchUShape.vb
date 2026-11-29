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


Public Class SideDitchUShape
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: SideDitchUShape
    '
    '   Description: The subassembly is used to create ditch structure with back and fore slopes
    '
    ' Logical Names: Name                       Type       Optional  Description
    '                --------------------------------------------------------------
    '                None
    ' Input Parameters: Name                        Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                           long     no         g_iRight         Indicates which side the subassembly is inserted.
    '                DitchBottomThickness           double   no         0.5              Thickness of ditch bottom lining
    '                IncreasedWallThickness         double   no         0.6              Increased wall thicknessof the insde wall at the bottom
    '                InsideTaperedFaceDepth         double   no         2.0              Depth of the tapered face on the inside wall
    '                InsideWallThickness            double   no         0.45             Inside wall thickness at Top
    '                DitchBottomWidth               double   no         2.0              Ditch Bottom Width
    '                OutsideTaperedFaceWidth        double   no         0.6              Ditch outside wall tapered face width
    '                DitchDepth                     double   no         2.0              Depth of the Ditch
    '                OutsideWallThickness           double   no         0.45             Outside Wall Thickness at Top
    '                InsideBenchWidth               double   no         1.5              Inside Bench Width
    '                InsideBenchSlope               double   no         0.04(4%)         Inside Bench Slope
    '                InsideBackslopeWidth           double   no         1.0              Inside Backslope Width
    '                InsideBackslope                double   no         1.0(1:1)         Inside Backslope
    '                InsideHingePointDepth          double   no         0.0              Inside Hinge Point Depth
    '                OutsideHingePointDepth         double   no         1.0              Outside Hinge Point Depth
    '                OutsideBackslopeWidth          double   no         1.0              Outside Backslope Width
    '                OutsideBackslope               double   no         1.0(1:1)         Outside Backslope
    '                OutsideBenchWidth              double   no         3.0              Outside Bench Width
    '                OutsideBenchSlope              double   no         0.04(4%)         Outside Bench Slope

    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None

    Private Const Side = Utilities.Right
    Private Const DitchBottomThicknessDefault = 0.5
    Private Const IncreasedWallThicknessDefault = 0.6
    Private Const InsideTaperedFaceDepthDefault = 2.0#
    Private Const InsideWallThicknessDefault = 0.45
    Private Const DitchBottomWidthDefault = 2.0#
    Private Const OutsideTaperedFaceWidthDefault = 0.6
    Private Const DitchDepthDefault = 2.0#
    Private Const OutsideWallThicknessDefault = 0.45
    Private Const InsideBenchWidthDefault = 1.5
    Private Const InsideBenchSlopeDefault = 0.04
    Private Const InsideBackslopeWidthDefault = 1.0#
    Private Const InsideBackslopeDefault = 1.0#
    Private Const InsideHingePointDepthDefault = 0.0#
    Private Const OutsideHingePointDepthDefault = 1.0#
    Private Const OutsideBackslopeWidthDefault = 1.0#
    Private Const OutsideBackslopeDefault = 1.0#
    Private Const OutsideBenchWidthDefault = 3.0#
    Private Const OutsideBenchSlopeDefault = 0.04

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsLong.Add("Side", Side)

        oParamsDouble.Add("DitchBottomThickness", DitchBottomThicknessDefault)
        oParamsDouble.Add("IncreasedWallThickness", IncreasedWallThicknessDefault)
        oParamsDouble.Add("InsideTaperedFaceDepth", InsideTaperedFaceDepthDefault)
        oParamsDouble.Add("InsideWallThickness", InsideWallThicknessDefault)
        oParamsDouble.Add("DitchBottomWidth", DitchBottomWidthDefault)
        oParamsDouble.Add("OutsideTaperedFaceWidth", OutsideTaperedFaceWidthDefault)
        oParamsDouble.Add("DitchDepth", DitchDepthDefault)
        oParamsDouble.Add("OutsideWallThickness", OutsideWallThicknessDefault)
        oParamsDouble.Add("InsideBenchWidth", InsideBenchWidthDefault)
        oParamsDouble.Add("InsideBenchSlope", InsideBenchSlopeDefault)
        oParamsDouble.Add("InsideBackslopeWidth", InsideBackslopeWidthDefault)
        oParamsDouble.Add("InsideBackslope", InsideBackslopeDefault)
        oParamsDouble.Add("InsideHingePointDepth", InsideHingePointDepthDefault)

        oParamsDouble.Add("OutsideHingePointDepth", OutsideHingePointDepthDefault)
        oParamsDouble.Add("OutsideBackslopeWidth", OutsideBackslopeWidthDefault)
        oParamsDouble.Add("OutsideBackslope", OutsideBackslopeDefault)
        oParamsDouble.Add("OutsideBenchWidth", OutsideBenchWidthDefault)
        oParamsDouble.Add("OutsideBenchSlope", OutsideBenchSlopeDefault)

    End Sub

    ' --------------------------------------------------------------------------
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        '***************************************************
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
        ' SideDitchUShape dimensions
        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = Side
        End Try


        Dim vDitchBottomThickness As Double
        Try
            vDitchBottomThickness = oParamsDouble.Value("DitchBottomThickness")
        Catch
            vDitchBottomThickness = DitchBottomThicknessDefault
        End Try


        Dim vIncreasedWallThickness As Double
        Try
            vIncreasedWallThickness = oParamsDouble.Value("IncreasedWallThickness")
        Catch
            vIncreasedWallThickness = IncreasedWallThicknessDefault
        End Try


        Dim vInsideTaperedFaceDepth As Double
        Try
            vInsideTaperedFaceDepth = oParamsDouble.Value("InsideTaperedFaceDepth")
        Catch
            vInsideTaperedFaceDepth = InsideTaperedFaceDepthDefault
        End Try


        Dim vInsideWallThickness As Double
        Try
            vInsideWallThickness = oParamsDouble.Value("InsideWallThickness")
        Catch
            vInsideWallThickness = InsideWallThicknessDefault
        End Try


        Dim vDitchBottomWidth As Double
        Try
            vDitchBottomWidth = oParamsDouble.Value("DitchBottomWidth")
        Catch
            vDitchBottomWidth = DitchBottomWidthDefault
        End Try


        Dim vOutsideTaperedFaceWidth As Double
        Try
            vOutsideTaperedFaceWidth = oParamsDouble.Value("OutsideTaperedFaceWidth")
        Catch
            vOutsideTaperedFaceWidth = OutsideTaperedFaceWidthDefault
        End Try


        Dim vDitchDepth As Double
        Try
            vDitchDepth = oParamsDouble.Value("DitchDepth")
        Catch
            vDitchDepth = DitchDepthDefault
        End Try


        Dim vOutsideWallThickness As Double
        Try
            vOutsideWallThickness = oParamsDouble.Value("OutsideWallThickness")
        Catch
            vOutsideWallThickness = OutsideWallThicknessDefault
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


        Dim vInsideBackslopeWidth As Double
        Try
            vInsideBackslopeWidth = oParamsDouble.Value("InsideBackslopeWidth")
        Catch
            vInsideBackslopeWidth = InsideBackslopeWidthDefault
        End Try


        Dim vInsideBackslope As Double
        Try
            vInsideBackslope = oParamsDouble.Value("InsideBackslope")
        Catch
            vInsideBackslope = InsideBackslopeDefault
        End Try


        Dim vInsideHingePointDepth As Double
        Try
            vInsideHingePointDepth = oParamsDouble.Value("InsideHingePointDepth")
        Catch
            vInsideHingePointDepth = InsideHingePointDepthDefault
        End Try


        Dim vOutsideHingePointDepth As Double
        Try
            vOutsideHingePointDepth = oParamsDouble.Value("OutsideHingePointDepth")
        Catch
            vOutsideHingePointDepth = OutsideHingePointDepthDefault
        End Try


        Dim vOutsideBackslopeWidth As Double
        Try
            vOutsideBackslopeWidth = oParamsDouble.Value("OutsideBackslopeWidth")
        Catch
            vOutsideBackslopeWidth = OutsideBackslopeWidthDefault
        End Try


        Dim vOutsideBackslope As Double
        Try
            vOutsideBackslope = oParamsDouble.Value("OutsideBackslope")
        Catch
            vOutsideBackslope = OutsideBackslopeDefault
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
        'Dim oCurrentAlignment As AeccAlignment
        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

        '---------------------------------------------------------
        ' Check user input
        If vDitchBottomThickness <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchBottomThickness", "SideDitchUShape")
            vDitchBottomThickness = DitchBottomThicknessDefault
        End If
        If vIncreasedWallThickness <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "IncreasedWallThickness", "SideDitchUShape")
            vIncreasedWallThickness = IncreasedWallThicknessDefault
        End If
        If vInsideTaperedFaceDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "InsideTaperedFaceDepth", "SideDitchUShape")
            vInsideTaperedFaceDepth = InsideTaperedFaceDepthDefault
        End If
        If vInsideWallThickness <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "InsideWallThickness", "SideDitchUShape")
            vInsideWallThickness = InsideWallThicknessDefault
        End If

        If vDitchBottomWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchBottomWidth", "SideDitchUShape")
            vDitchBottomWidth = DitchBottomWidthDefault
        End If
        If vOutsideTaperedFaceWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "OutsideTaperedFaceWidth", "SideDitchUShape")
            vOutsideTaperedFaceWidth = OutsideTaperedFaceWidthDefault
        End If
        If vDitchDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchDepth", "SideDitchUShape")
            vDitchDepth = DitchDepthDefault
        End If
        If vOutsideWallThickness <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "OutsideWallThickness", "SideDitchUShape")
            vOutsideWallThickness = OutsideWallThicknessDefault
        End If
        If vInsideBenchWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideBenchWidth", "SideDitchUShape")
            vInsideBenchWidth = InsideBenchWidthDefault
        End If
        If vInsideBackslopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideBackslopeWidth", "SideDitchUShape")
            vInsideBackslopeWidth = InsideBackslopeWidthDefault
        End If
        If vInsideHingePointDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideHingePointDepth", "SideDitchUShape")
            vInsideHingePointDepth = InsideHingePointDepthDefault
        End If
        If vOutsideHingePointDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideHingePointDepth", "SideDitchUShape")
            vOutsideHingePointDepth = OutsideHingePointDepthDefault
        End If
        If vOutsideBackslopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideBackslopeWidth", "SideDitchUShape")
            vOutsideBackslopeWidth = OutsideBackslopeWidthDefault
        End If
        If vOutsideBenchWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideBenchWidth", "SideDitchUShape")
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
        Dim oPoint13 As Point
        Dim oPoint14 As Point
        Dim oPoint15 As Point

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

        'Dim oShapeLinkArray(1 To 9) As Link
        Dim oShapeLinkArray(0 To 8) As Link

        Dim dHorzArray(0 To 15) As Double
        Dim dVertArray(0 To 15) As Double

        dHorzArray(10) = 0.0#
        dVertArray(10) = 0.0#
        dHorzArray(11) = dFlip * vInsideBackslopeWidth
        dVertArray(11) = -vInsideBackslopeWidth * Abs(vInsideBackslope)
        dHorzArray(15) = dHorzArray(11) + dFlip * vInsideBenchWidth
        dVertArray(15) = dVertArray(11) - vInsideBenchWidth * Abs(vInsideBenchSlope)

        dHorzArray(1) = dHorzArray(15) + dFlip * vInsideHingePointDepth / (vInsideTaperedFaceDepth / vIncreasedWallThickness)
        dVertArray(1) = dVertArray(15) + vInsideHingePointDepth
        dHorzArray(2) = dHorzArray(1) + dFlip * vInsideWallThickness
        dVertArray(2) = dVertArray(1)
        dHorzArray(3) = dHorzArray(2)
        dVertArray(3) = dVertArray(2) - vDitchDepth
        dHorzArray(4) = dHorzArray(3) + dFlip * vDitchBottomWidth
        dVertArray(4) = dVertArray(3)
        dHorzArray(5) = dHorzArray(4) + dFlip * vOutsideTaperedFaceWidth
        dVertArray(5) = dVertArray(4) + vDitchDepth
        dHorzArray(6) = dHorzArray(5) + dFlip * vOutsideWallThickness
        dVertArray(6) = dVertArray(5)
        dHorzArray(7) = dHorzArray(1) - dFlip * vIncreasedWallThickness
        dVertArray(7) = dVertArray(1) - vInsideTaperedFaceDepth
        dHorzArray(8) = dHorzArray(7)
        dVertArray(8) = dVertArray(7) - vDitchBottomThickness
        dHorzArray(9) = dHorzArray(6)
        dVertArray(9) = dVertArray(6) - (vInsideTaperedFaceDepth + vDitchBottomThickness)

        dHorzArray(12) = dHorzArray(6)
        dVertArray(12) = dVertArray(6) - vOutsideHingePointDepth
        dHorzArray(13) = dHorzArray(12) + dFlip * vOutsideBenchWidth
        dVertArray(13) = dVertArray(12) + vOutsideBenchWidth * Abs(vOutsideBenchSlope)
        dHorzArray(14) = dHorzArray(13) + dFlip * vOutsideBackslopeWidth
        dVertArray(14) = dVertArray(13) + vOutsideBackslopeWidth * Abs(vOutsideBackslope)

        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.DitchBack.Code)
        If vInsideHingePointDepth > 0.0# Then
            oPoint15 = corridorPoints.Add(dHorzArray(15), dVertArray(15), "")
        Else
            oPoint15 = oPoint1
        End If
        If vInsideBenchWidth > 0.0# Then
            oPoint11 = corridorPoints.Add(dHorzArray(11), dVertArray(11), "")
            oLinkPointArray(0) = oPoint11
            oLinkPointArray(1) = oPoint15
            oLink11 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            Try
                oLink11.Codes.TryAdd(Codes.Backfill.Code)
            Catch
            End Try
        Else
            oPoint11 = oPoint15
        End If
        If vInsideBackslopeWidth > 0.0# Then
            oPoint10 = corridorPoints.Add(dHorzArray(10), dVertArray(10), Codes.DitchIn.Code)
            oLinkPointArray(0) = oPoint10
            oLinkPointArray(1) = oPoint11
            oLink10 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            Try
                oLink10.Codes.TryAdd(Codes.Backfill.Code)
            Catch
            End Try

            If Abs(dHorzArray(11)) < Abs(dHorzArray(8)) Then
                Try
                    oLink10.Codes.TryAdd(Codes.Datum.Code)
                Catch
                End Try
            End If
        Else
            oPoint10 = oPoint11
        End If


        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.DitchFace.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.DitchFace.Code)
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.DitchBack.Code)
        oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
        oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")
        oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), "")

        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLink1 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink1.Codes.TryAdd(Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint3
        oLink2 = oCorridorLinks.Add(oLinkPointArray, Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint4
        oLink3 = oCorridorLinks.Add(oLinkPointArray, Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint5
        oLink4 = oCorridorLinks.Add(oLinkPointArray, Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint6
        oLink5 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink5.Codes.TryAdd(Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint6
        oLinkPointArray(1) = oPoint9
        oLink9 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)

        oLinkPointArray(0) = oPoint9
        oLinkPointArray(1) = oPoint8
        oLink8 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)

        oLinkPointArray(0) = oPoint8
        oLinkPointArray(1) = oPoint7
        oLink7 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint7
        oLinkPointArray(1) = oPoint1
        oLink6 = oCorridorLinks.Add(oLinkPointArray, Codes.BackfillFace.Code)

        oShapeLinkArray(0) = oLink1
        oShapeLinkArray(1) = oLink2
        oShapeLinkArray(2) = oLink3
        oShapeLinkArray(3) = oLink4
        oShapeLinkArray(4) = oLink5
        oShapeLinkArray(5) = oLink9
        oShapeLinkArray(6) = oLink8
        oShapeLinkArray(7) = oLink7
        oShapeLinkArray(8) = oLink6
        corridorShapes.Add(oShapeLinkArray, Codes.Ditch.Code)

        If vOutsideHingePointDepth > 0.0# Then
            oPoint12 = corridorPoints.Add(dHorzArray(12), dVertArray(12), "")
        Else
            oPoint12 = oPoint6
        End If

        If vOutsideBenchWidth > 0.0# Then
            oPoint13 = corridorPoints.Add(dHorzArray(13), dVertArray(13), "")
            oLinkPointArray(0) = oPoint12
            oLinkPointArray(1) = oPoint13
            oLink12 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            Try
                oLink12.Codes.TryAdd(Codes.Backfill.Code)
            Catch
            End Try
        Else
            oPoint13 = oPoint12
        End If

        If vOutsideBenchWidth > 0.0# Then
            oPoint14 = corridorPoints.Add(dHorzArray(14), dVertArray(14), Codes.DitchOut.Code)
            oLinkPointArray(0) = oPoint13
            oLinkPointArray(1) = oPoint14
            oLink13 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            Try
                oLink13.Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try
            Try
                oLink13.Codes.TryAdd(Codes.Backfill.Code)
            Catch
            End Try
        Else
            oPoint14 = oPoint13
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("Side", vSide)
        oParamsDouble.Add("DitchBottomThickness", vDitchBottomThickness)
        oParamsDouble.Add("IncreasedWallThickness", vIncreasedWallThickness)
        oParamsDouble.Add("InsideTaperedFaceDepth", vInsideTaperedFaceDepth)
        oParamsDouble.Add("InsideWallThickness", vInsideWallThickness)
        oParamsDouble.Add("DitchBottomWidth", vDitchBottomWidth)
        oParamsDouble.Add("OutsideTaperedFaceWidth", vOutsideTaperedFaceWidth)
        oParamsDouble.Add("DitchDepth", vDitchDepth)
        oParamsDouble.Add("OutsideWallThickness", vOutsideWallThickness)
        oParamsDouble.Add("InsideBenchWidth", vInsideBenchWidth)
        oParamsDouble.Add("InsideBenchSlope", vInsideBenchSlope)
        oParamsDouble.Add("InsideBackslopeWidth", vInsideBackslopeWidth)
        oParamsDouble.Add("InsideBackslope", vInsideBackslope)
        oParamsDouble.Add("InsideHingePointDepth", vInsideHingePointDepth)
        oParamsDouble.Add("OutsideHingePointDepth", vOutsideHingePointDepth)
        oParamsDouble.Add("OutsideBackslopeWidth", vOutsideBackslopeWidth)
        oParamsDouble.Add("OutsideBackslope", vOutsideBackslope)
        oParamsDouble.Add("OutsideBenchWidth", vOutsideBenchWidth)
        oParamsDouble.Add("OutsideBenchSlope", vOutsideBenchSlope)

    End Sub

End Class
