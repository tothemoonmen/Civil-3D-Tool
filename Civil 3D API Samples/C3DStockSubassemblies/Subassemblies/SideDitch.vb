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


Public Class SideDitch
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: SideDitch
    '
    '   Description: This subassembly is used to create an open SideDitch with optional lining and backslope links
    '
    ' Logical Names: Name                       Type       Optional  Description
    '                --------------------------------------------------------------
    '                None
    ' Input Parameters: Name               Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                  long     no         g_iRight         Indicates which side the subassembly is inserted.
    '                InsideDepth           double   no         1.5              Inside depth of the ditch.
    '                BottomWidth           double   no         1.5              Width of bottom of the ditch.
    '                Sideslope             double   no         2.0(1:2)         Ditch sideslopes
    '                DitchWallDepth        double   no         0.33             Depth of the ditch wall
    '                InsideExtensionHeight double   no         0.45             Non-lined extension of ditch inside over the insertion point
    '                InsideBackslopeWidth  double   no         5.0              Ditch backfill width on left side
    '                RightBackslopeWidth   double   no         0.33       Width of non-lined width beyound the uter point of the ditch structure

    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None

    Private Const Side = Utilities.Right
    Private Const InsideDepthDefault = 1.5
    Private Const DefaultBottomWidth = 1.5
    Private Const SideslopeDefault = 2.0#
    Private Const DitchWallDepthDefault = 0.33
    Private Const InsideExtensionHeightDefault = 0.45
    Private Const InsideBackslopeWidthDefault = 5.0#
    Private Const RightBackslopeWidthDefault = 0.33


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

        oParamsDouble.Add("InsideDepth", InsideDepthDefault)
        oParamsDouble.Add("BottomWidth", DefaultBottomWidth)
        oParamsDouble.Add("Sideslope", SideslopeDefault)
        oParamsDouble.Add("DitchWallDepth", DitchWallDepthDefault)
        oParamsDouble.Add("InsideExtensionHeight", InsideExtensionHeightDefault)
        oParamsDouble.Add("InsideBackslopeWidth", InsideBackslopeWidthDefault)
        oParamsDouble.Add("RightBackslopeWidth", RightBackslopeWidthDefault)

    End Sub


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
        '*******************************************************
        'On Error Resume Next
        '-------------------------------------------------------
        ' SideDitch dimensions
        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = Side
        End Try


        Dim vInsideDepth As Double
        Try
            vInsideDepth = oParamsDouble.Value("InsideDepth")
        Catch
            vInsideDepth = InsideDepthDefault
        End Try


        Dim vBottomWidth As Double
        Try
            vBottomWidth = oParamsDouble.Value("BottomWidth")
        Catch
            vBottomWidth = DefaultBottomWidth
        End Try


        Dim vSideslope As Double
        Try
            vSideslope = oParamsDouble.Value("Sideslope")
        Catch
            vSideslope = SideslopeDefault
        End Try


        Dim vDitchWallDepth As Double
        Try
            vDitchWallDepth = oParamsDouble.Value("DitchWallDepth")
            If Utilities.GetVersionInt(corridorState) >= 2011 Then
                vDitchWallDepth = vDitchWallDepth / Math.Sin(Math.Atan(vSideslope))
            End If
        Catch
            vDitchWallDepth = DitchWallDepthDefault
        End Try


        Dim vInsideExtensionHeight As Double
        Try
            vInsideExtensionHeight = oParamsDouble.Value("InsideExtensionHeight")
        Catch
            vInsideExtensionHeight = InsideExtensionHeightDefault
        End Try


        Dim vInsideBackslopeWidth As Double
        Try
            vInsideBackslopeWidth = oParamsDouble.Value("InsideBackslopeWidth")
        Catch
            vInsideBackslopeWidth = InsideBackslopeWidthDefault
        End Try


        Dim vRightBackslopeWidth As Double
        Try
            vRightBackslopeWidth = oParamsDouble.Value("RightBackslopeWidth")
        Catch
            vRightBackslopeWidth = RightBackslopeWidthDefault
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
        If vInsideDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "InsideDepth", "SideDitch")
            vInsideDepth = InsideDepthDefault
        End If
        If vBottomWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "BottomWidth", "SideDitch")
            vBottomWidth = DefaultBottomWidth
        End If
        If Abs(vSideslope) < 0.001 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "Sideslope", "SideDitch")
            vSideslope = SideslopeDefault
        End If
        If vDitchWallDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchWallDepth", "SideDitch")
            vDitchWallDepth = DitchWallDepthDefault
        End If
        If vInsideExtensionHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideExtensionHeight", "SideDitch")
            vInsideExtensionHeight = InsideExtensionHeightDefault
        End If
        If vInsideBackslopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideBackslopeWidth", "SideDitch")
            vInsideBackslopeWidth = InsideBackslopeWidthDefault
        End If
        If vRightBackslopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightBackslopeWidth", "SideDitch")
            vRightBackslopeWidth = RightBackslopeWidthDefault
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

        Dim oShapeLinkArray(0 To 7) As Link

        Dim dHorzArray(0 To 11) As Double
        Dim dVertArray(0 To 11) As Double

        dHorzArray(9) = 0.0#
        dVertArray(9) = 0.0#
        dHorzArray(10) = dFlip * vInsideBackslopeWidth
        dVertArray(10) = vInsideExtensionHeight
        dHorzArray(1) = dHorzArray(10) + dFlip * vInsideExtensionHeight / Abs(vSideslope)
        dVertArray(1) = 0.0#
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.DitchBack.Code)
        If vInsideExtensionHeight > 0.0# Then
            oPoint10 = corridorPoints.Add(dHorzArray(10), dVertArray(10), Codes.DitchIn.Code)
            oLinkPointArray(0) = oPoint10
            oLinkPointArray(1) = oPoint1
            oLink10 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            oLink10.Codes.TryAdd(Codes.Datum.Code)
            oLink10.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            oPoint10 = oPoint1
        End If
        If vInsideBackslopeWidth > 0.0# Then
            oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), "")
            oLinkPointArray(0) = oPoint9
            oLinkPointArray(1) = oPoint10
            oLink9 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            oLink9.Codes.TryAdd(Codes.Datum.Code)
            oLink9.Codes.TryAdd(Codes.Channel_Side.Code)
        Else
            oPoint9 = oPoint10
        End If

        dHorzArray(2) = dHorzArray(1) + dFlip * vDitchWallDepth
        dVertArray(2) = dVertArray(1)
        dHorzArray(3) = dHorzArray(2) + dFlip * vInsideDepth / Abs(vSideslope)
        dVertArray(3) = dVertArray(2) - vInsideDepth
        dHorzArray(4) = dHorzArray(3) + dFlip * vBottomWidth
        dVertArray(4) = dVertArray(3)
        dHorzArray(5) = dHorzArray(4) + dFlip * vInsideDepth / Abs(vSideslope)
        dVertArray(5) = dVertArray(4) + vInsideDepth
        dHorzArray(6) = dHorzArray(5) + dFlip * vDitchWallDepth
        dVertArray(6) = dVertArray(5)
        dHorzArray(7) = dHorzArray(3) - dFlip * vDitchWallDepth / 2.0#
        dVertArray(7) = dVertArray(1) - Abs((dHorzArray(7) - dHorzArray(1)) * vSideslope)
        dHorzArray(8) = dHorzArray(4) + dFlip * vDitchWallDepth / 2.0#
        dVertArray(8) = dVertArray(7)
        dHorzArray(11) = dHorzArray(6) + dFlip * vRightBackslopeWidth
        dVertArray(11) = dVertArray(6) + vRightBackslopeWidth * Abs(vSideslope)


        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.DitchFace.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.DitchFace.Code)
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.DitchBack.Code)
        oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
        oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")

        If vRightBackslopeWidth > 0.0# Then
            oPoint11 = corridorPoints.Add(dHorzArray(11), dVertArray(11), Codes.DitchOut.Code)
            oLinkPointArray(0) = oPoint6
            oLinkPointArray(1) = oPoint11
            oLink11 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            oLink11.Codes.TryAdd(Codes.Datum.Code)
            oLink11.Codes.TryAdd(Codes.Channel_Side.Code)
        End If

        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLink1 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink1.Codes.TryAdd(Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint3
        oLink2 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink2.Codes.TryAdd(Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint4
        oLink3 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink3.Codes.TryAdd(Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint5
        oLink4 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink4.Codes.TryAdd(Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint6
        oLink5 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink5.Codes.TryAdd(Codes.DitchTop.Code)

        oLinkPointArray(0) = oPoint6
        oLinkPointArray(1) = oPoint8
        oLink8 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
        oLink8.Codes.TryAdd(Codes.DitchBottom.Code)

        oLinkPointArray(0) = oPoint8
        oLinkPointArray(1) = oPoint7
        oLink7 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
        oLink7.Codes.TryAdd(Codes.DitchBottom.Code)

        oLinkPointArray(0) = oPoint7
        oLinkPointArray(1) = oPoint1
        oLink6 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
        oLink6.Codes.TryAdd(Codes.DitchBottom.Code)

        oShapeLinkArray(0) = oLink1
        oShapeLinkArray(1) = oLink2
        oShapeLinkArray(2) = oLink3
        oShapeLinkArray(3) = oLink4
        oShapeLinkArray(4) = oLink5
        oShapeLinkArray(5) = oLink8
        oShapeLinkArray(6) = oLink7
        oShapeLinkArray(7) = oLink6
        corridorShapes.Add(oShapeLinkArray, Codes.Ditch.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("Side", vSide)
        oParamsDouble.Add("InsideDepth", vInsideDepth)
        oParamsDouble.Add("BottomWidth", vBottomWidth)
        oParamsDouble.Add("Sideslope", vSideslope)
        If Utilities.GetVersionInt(corridorState) >= 2011 Then
            oParamsDouble.Add("DitchWallDepth", vDitchWallDepth * Math.Sin(Math.Atan(vSideslope)))
        Else
            oParamsDouble.Add("DitchWallDepth", vDitchWallDepth)
        End If
        oParamsDouble.Add("InsideExtensionHeight", vInsideExtensionHeight)
        oParamsDouble.Add("InsideBackslopeWidth", vInsideBackslopeWidth)
        oParamsDouble.Add("RightBackslopeWidth", vRightBackslopeWidth)

    End Sub

End Class
