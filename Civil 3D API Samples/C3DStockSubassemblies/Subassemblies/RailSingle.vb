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

Public Class RailSingle
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: RailSingle
    '
    '    Description: The RailSingle  subassembly is used to insert the rails, sleeper,
    '                 ballast, and sub-ballast for a single-track railroad.

    '    Parameters: Name                 Type     Optional   Default Value    Description
    '                -------------------------------------------------------------------------------------------------
    '                RailSlope            double   yes        0.0              %slope of the roadbed.
    '                GaugeWidth           double   yes        4.7083           Width of the rail gauge from inside-to-inside rail
    '                SleeperWidth         double   yes        8.0              Width of the sleeper
    '                SleeperHeight        double   yes        0.67             Height of the sleeper
    '                BallastWidth         double   yes        12               Width of the top of the ballast layer
    '                BallastDepth         double   yes        1.0              Thickness of the ballast layer from finish grade
    '                BallastSideSlope     double   yes        0.5(2:1)            Side slope (x : 1) of the ballast layer
    '                SubballastWidth      double   yes        22               Width of the top of the sub-ballast layer
    '                SubballastDepth      double   yes        1.0              Thickness of the sub-ballast layer
    '                SubballastSideSlope  double   yes        0.5(2:1)            Side slope of the sub-ballast layer
    ' ----------------------------------------------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const RailSlopeDefault = 0.0#
    Private Const GaugeWidthDefault = 4.7083
    Private Const SleeperWidthDefault = 8.0#
    Private Const SleeperHeightDefault = 0.67
    Private Const BallastWidthDefault = 12.0#
    Private Const BallastDepthDefault = 1.0#
    Private Const BallastSideSlopeDefault = 0.5
    Private Const SubballastWidthDefault = 22
    Private Const SubballastDepthDefault = 1.0#
    Private Const SubballastSideSlopeDefault = 0.5

    '----------------------------------------------------------------------------
    'Rail details parameters(unit is feet),if rail detail changed,pls modify it here
    Private RailTopWidthDefault = 0.23
    Private RailTopDepthDefault = 0.13
    Private RailMiddleWidthDefault = 0.05
    Private RailMiddleDepthDefault = 0.28
    Private RailBaseDepth1Default = 0.05
    Private RailBaseDepth2Default = 0.04
    Private RailBaseSlopeDefault = 4.0# 'format is X:1
    Private RailBaseWidthDefault = 0.46
    Private RailHeightDefault = 0.5

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '----------------------------------------------------------------------------
        ' Add the input parameters we use in this script
        oParamsDouble.Add("RailSlope", RailSlopeDefault)
        oParamsDouble.Add("GaugeWidth", GaugeWidthDefault)
        oParamsDouble.Add("SleeperWidth", SleeperWidthDefault)
        oParamsDouble.Add("SleeperHeight", SleeperHeightDefault)
        oParamsDouble.Add("BallastWidth", BallastWidthDefault)
        oParamsDouble.Add("BallastDepth", BallastDepthDefault)
        oParamsDouble.Add("BallastSideSlope", BallastSideSlopeDefault)
        oParamsDouble.Add("SubballastWidth", SubballastWidthDefault)
        oParamsDouble.Add("SubballastDepth", SubballastDepthDefault)
        oParamsDouble.Add("SubballastSideSlope", SubballastSideSlopeDefault)
    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '----------------------------------------------------------------------------
        'now fetch a few parameters we're interested in
        ' On Error Resume Next

        '----------------------------------------------------------------------------
        ' RailSingle dimensions, total 10 parameters
        Dim vRailSlope As Double
        Try
            vRailSlope = oParamsDouble.Value("RailSlope")
        Catch
            vRailSlope = RailSlopeDefault
        End Try


        Dim vGaugeWidth As Double
        Try
            vGaugeWidth = oParamsDouble.Value("GaugeWidth")
        Catch
            vGaugeWidth = GaugeWidthDefault
        End Try


        Dim vSleeperWidth As Double
        Try
            vSleeperWidth = oParamsDouble.Value("SleeperWidth")
        Catch
            vSleeperWidth = SleeperWidthDefault
        End Try


        Dim vSleeperHeight As Double
        Try
            vSleeperHeight = oParamsDouble.Value("SleeperHeight")
        Catch
            vSleeperHeight = SleeperHeightDefault
        End Try


        Dim vBallastWidth As Double
        Try
            vBallastWidth = oParamsDouble.Value("BallastWidth")
        Catch
            vBallastWidth = BallastWidthDefault
        End Try


        Dim vBallastDepth As Double
        Try
            vBallastDepth = oParamsDouble.Value("BallastDepth")
        Catch
            vBallastDepth = BallastDepthDefault
        End Try


        Dim vBallastSideSlope As Double
        Try
            vBallastSideSlope = oParamsDouble.Value("BallastSideSlope")
        Catch
            vBallastSideSlope = BallastSideSlopeDefault
        End Try

        vBallastSideSlope = -vBallastSideSlope

        Dim vSubballastWidth As Double
        Try
            vSubballastWidth = oParamsDouble.Value("SubballastWidth")
        Catch
            vSubballastWidth = SubballastWidthDefault
        End Try


        Dim vSubballastDepth As Double
        Try
            vSubballastDepth = oParamsDouble.Value("SubballastDepth")
        Catch
            vSubballastDepth = SubballastDepthDefault
        End Try


        Dim vSubballastSideSlope As Double
        Try
            vSubballastSideSlope = oParamsDouble.Value("SubballastSideSlope")
        Catch
            vSubballastSideSlope = SubballastSideSlopeDefault
        End Try

        vSubballastSideSlope = -vSubballastSideSlope

        If (vGaugeWidth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Gauge Width", Err.Source)
            vGaugeWidth = GaugeWidthDefault
        End If

        If (vSleeperWidth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Sleeper Width", Err.Source)
            vSleeperWidth = SleeperWidthDefault
        End If

        If (vSleeperHeight < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Sleeper Height", Err.Source)
            vSleeperHeight = SleeperHeightDefault
        End If

        If (vBallastWidth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Ballast Width ", Err.Source)
            vBallastWidth = BallastWidthDefault
        End If

        If (vBallastDepth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Ballast Depth", Err.Source)
            vBallastDepth = BallastDepthDefault
        End If

        If (vSubballastWidth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subballast Width ", Err.Source)
            vSubballastWidth = SubballastWidthDefault
        End If

        If (vSubballastDepth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subballast Depth", Err.Source)
            vSubballastDepth = SubballastDepthDefault
        End If

        If Not Utilities.IsProjectUnitsFeet() Then
            RailTopWidthDefault = 0.07
            RailTopDepthDefault = 0.04
            RailMiddleWidthDefault = 0.014
            RailMiddleDepthDefault = 0.0854
            RailBaseDepth1Default = 0.015
            RailBaseDepth2Default = 0.012
            RailBaseSlopeDefault = 4.0# 'format is X:1
            RailBaseWidthDefault = 0.14
            RailHeightDefault = 0.1524
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'Parameter converting
            vRailSlope = vRailSlope / 100
            vBallastSideSlope = FormateSlopeToPercent(vBallastSideSlope)
            vSubballastSideSlope = FormateSlopeToPercent(vSubballastSideSlope)
        End If

        ' On Error GoTo ErrorHandler

        '----------------------------------------------------------------------------
        ' Point's horizontal offset and vertical elevation from the subassembly original
        ' P1 - P12
        Dim dHorzArray(0 To 12) As Double
        Dim dVertArray(0 To 12) As Double

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes


        Dim oRwyPointArray(0 To 12) As Point
        Dim oRwyLinkArray(0 To 14) As Link

        Dim oLinkPointArray(0 To 1) As Point
        'Dim oShapeLinkArray(1 To 8) As Link
        Dim oS1LinkArray(0 To 3) As Link
        Dim oS2LinkArray(0 To 7) As Link
        Dim oS3LinkArray(0 To 5) As Link

        Dim dStartPointOffset As Double
        Dim dStartPointElev As Double

        Dim dLeftPointOffset As Double
        Dim dLeftPointElev As Double

        Dim dRightPointOffset As Double
        Dim dRightPointElev As Double

        Dim dAttachmentPointOffset As Double
        Dim dAttachmentPointElev As Double

        Dim dRailSlope As Double
        dRailSlope = vRailSlope

        'Reset dRailSlope if it's in cant region
        Dim dCenterDeltaEle As Double = 0.0
        resetSlopeByCant(corridorState, dRailSlope, dCenterDeltaEle)

        Dim dSinRailSlope As Double
        Dim dCosRailSlope As Double
        CalcSinCos(dRailSlope, dSinRailSlope, dCosRailSlope)
        '----------------------------------------------------------------------------
        'In layout mode, don't compute attachment point
        '    If (oRwyState.Mode = aeccCorridorModeLayout) Then

        ' ajusted the attachment point to (0,0)
        dAttachmentPointOffset = 0.0#
        dAttachmentPointElev = dCenterDeltaEle

        '    Else
        '        Dim oProfile As IAeccProfile
        '        Dim dProfileElev As Double
        '        Set oProfile = oRwyState.CurrentProfile
        '
        '        dProfileElev = oProfile.ElevationAt(oRwyState.CurrentStation)
        '        dProfileElev = dProfileElev - oRwyState.CurrentElevation
        '
        '        dAttachmentPointOffset = 0#
        '        dAttachmentPointElev = dProfileElev - Abs(vGaugeWidth / 2 + c_RailTopWidth * dCosRailSlope) * vRailSlope
        '
        '    End If

        dStartPointOffset = dAttachmentPointOffset
        dStartPointElev = dAttachmentPointElev - RailHeightDefault / dCosRailSlope '- 0.0012

        dRightPointOffset = dAttachmentPointOffset + vGaugeWidth / 2 + RailTopWidthDefault / 2 * dCosRailSlope
        dRightPointElev = dAttachmentPointElev + Abs(dRightPointOffset - dAttachmentPointOffset) * dRailSlope

        dLeftPointOffset = dAttachmentPointOffset - vGaugeWidth / 2 - RailTopWidthDefault / 2 * dCosRailSlope
        dLeftPointElev = dAttachmentPointElev - Abs(dRightPointOffset - dAttachmentPointOffset) * dRailSlope

        'Draw left rail and right rail
        DrawRail(dRightPointOffset, dRightPointElev, dRailSlope, corridorState)
        DrawRail(dLeftPointOffset, dLeftPointElev, dRailSlope, corridorState)

        'Temp variable,using to store point location
        Dim dPointOffset As Double
        Dim dPointElev As Double

        'Calculate dHorzArray and dVertArray
        dHorzArray(1) = dStartPointOffset - vBallastWidth / 2
        dVertArray(1) = dStartPointElev - dRailSlope * vBallastWidth / 2

        dHorzArray(2) = dStartPointOffset - vSleeperWidth / 2
        dVertArray(2) = dStartPointElev - dRailSlope * vSleeperWidth / 2

        dHorzArray(3) = dStartPointOffset + vSleeperWidth / 2
        dVertArray(3) = dStartPointElev + dRailSlope * vSleeperWidth / 2

        dHorzArray(4) = dStartPointOffset + vBallastWidth / 2
        dVertArray(4) = dStartPointElev + dRailSlope * vBallastWidth / 2

        dHorzArray(5) = dHorzArray(2)
        dVertArray(5) = dVertArray(2) - vSleeperHeight

        dHorzArray(6) = dHorzArray(3)
        dVertArray(6) = dVertArray(3) - vSleeperHeight

        dPointOffset = dHorzArray(4)
        dPointElev = dVertArray(4)
        CalcPointOffsetAndElev(dRailSlope, vBallastSideSlope, vBallastDepth, dPointOffset, dPointElev, 1)
        dHorzArray(9) = dPointOffset
        dVertArray(9) = dPointElev

        dPointOffset = dHorzArray(1)
        dPointElev = dVertArray(1)
        CalcPointOffsetAndElev(dRailSlope, vBallastSideSlope, vBallastDepth, dPointOffset, dPointElev, -1)
        dHorzArray(8) = dPointOffset
        dVertArray(8) = dPointElev

        dHorzArray(7) = dStartPointOffset - vSubballastWidth / 2
        dVertArray(7) = dStartPointElev - Abs(dStartPointOffset - dHorzArray(7)) * dRailSlope - (vBallastDepth / dCosRailSlope)

        dHorzArray(10) = dStartPointOffset + vSubballastWidth / 2
        dVertArray(10) = dStartPointElev + Abs(dStartPointOffset - dHorzArray(10)) * dRailSlope - (vBallastDepth / dCosRailSlope)

        dPointOffset = dHorzArray(7)
        dPointElev = dVertArray(7)
        CalcPointOffsetAndElev(dRailSlope, vSubballastSideSlope, vSubballastDepth, dPointOffset, dPointElev, -1)
        dHorzArray(11) = dPointOffset
        dVertArray(11) = dPointElev

        dPointOffset = dHorzArray(10)
        dPointElev = dVertArray(10)
        CalcPointOffsetAndElev(dRailSlope, vSubballastSideSlope, vSubballastDepth, dPointOffset, dPointElev, 1)
        dHorzArray(12) = dPointOffset
        dVertArray(12) = dPointElev


        Dim sPointCodesArray(0 To 20) As String
        Dim sLinkCodesArray(0 To 20, 0 To 1) As String
        Dim sShapeCodesArray(0 To 20) As String
        FillCodesFromTable(sPointCodesArray, sLinkCodesArray, sShapeCodesArray)

        'Add point P1 - P12
        Dim iLoop As Integer
        For iLoop = 1 To 12
            oRwyPointArray(iLoop) = corridorPoints.Add(dHorzArray(iLoop), dVertArray(iLoop), sPointCodesArray(iLoop))
        Next

        'Add link L2,L6,L5,L4 for S1
        oLinkPointArray(0) = oRwyPointArray(2)
        oLinkPointArray(1) = oRwyPointArray(3)
        oRwyLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0))
        oRwyLinkArray(2).Codes.TryAdd(sLinkCodesArray(2, 1))

        oLinkPointArray(0) = oRwyPointArray(3)
        oLinkPointArray(1) = oRwyPointArray(6)
        oRwyLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(6, 0))

        oLinkPointArray(0) = oRwyPointArray(6)
        oLinkPointArray(1) = oRwyPointArray(5)
        oRwyLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(5, 0))

        oLinkPointArray(0) = oRwyPointArray(5)
        oLinkPointArray(1) = oRwyPointArray(2)
        oRwyLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(4, 0))

        'Add Shape S1
        oS1LinkArray(0) = oRwyLinkArray(2)
        oS1LinkArray(1) = oRwyLinkArray(6)
        oS1LinkArray(2) = oRwyLinkArray(5)
        oS1LinkArray(3) = oRwyLinkArray(4)
        corridorShapes.Add(oS1LinkArray, sShapeCodesArray(1))

        'Add Link L1,L4,L5,L6,L3,L8,L10,L7 for S2
        oLinkPointArray(0) = oRwyPointArray(1)
        oLinkPointArray(1) = oRwyPointArray(2)
        oRwyLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(1, 0))
        oRwyLinkArray(1).Codes.TryAdd(sLinkCodesArray(1, 1))

        oLinkPointArray(0) = oRwyPointArray(2)
        oLinkPointArray(1) = oRwyPointArray(5)
        oRwyLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oRwyPointArray(5)
        oLinkPointArray(1) = oRwyPointArray(6)
        oRwyLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oRwyPointArray(6)
        oLinkPointArray(1) = oRwyPointArray(3)
        oRwyLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oRwyPointArray(3)
        oLinkPointArray(1) = oRwyPointArray(4)
        oRwyLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))
        oRwyLinkArray(3).Codes.TryAdd(sLinkCodesArray(3, 1))

        oLinkPointArray(0) = oRwyPointArray(4)
        oLinkPointArray(1) = oRwyPointArray(9)
        oRwyLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(8, 0))
        oRwyLinkArray(8).Codes.TryAdd(sLinkCodesArray(8, 1))

        oLinkPointArray(0) = oRwyPointArray(9)
        oLinkPointArray(1) = oRwyPointArray(8)
        oRwyLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(10, 0))

        oLinkPointArray(0) = oRwyPointArray(8)
        oLinkPointArray(1) = oRwyPointArray(1)
        oRwyLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(7, 0))
        oRwyLinkArray(7).Codes.TryAdd(sLinkCodesArray(7, 1))

        'Add Shape S2
        oS2LinkArray(0) = oRwyLinkArray(1)
        oS2LinkArray(1) = oRwyLinkArray(4)
        oS2LinkArray(2) = oRwyLinkArray(5)
        oS2LinkArray(3) = oRwyLinkArray(6)
        oS2LinkArray(4) = oRwyLinkArray(3)
        oS2LinkArray(5) = oRwyLinkArray(8)
        oS2LinkArray(6) = oRwyLinkArray(10)
        oS2LinkArray(7) = oRwyLinkArray(7)
        corridorShapes.Add(oS2LinkArray, sShapeCodesArray(2))

        'Add L11,L14,L13,L12,L9,L10 for S3
        oLinkPointArray(0) = oRwyPointArray(9)
        oLinkPointArray(1) = oRwyPointArray(10)
        oRwyLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(11, 0))
        oRwyLinkArray(11).Codes.TryAdd(sLinkCodesArray(11, 1))

        oLinkPointArray(0) = oRwyPointArray(10)
        oLinkPointArray(1) = oRwyPointArray(12)
        oRwyLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(14, 0))
        oRwyLinkArray(14).Codes.TryAdd(sLinkCodesArray(14, 1))

        oLinkPointArray(0) = oRwyPointArray(12)
        oLinkPointArray(1) = oRwyPointArray(11)
        oRwyLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(13, 0))
        oRwyLinkArray(13).Codes.TryAdd(sLinkCodesArray(13, 1))

        oLinkPointArray(0) = oRwyPointArray(11)
        oLinkPointArray(1) = oRwyPointArray(7)
        oRwyLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(12, 0))
        oRwyLinkArray(12).Codes.TryAdd(sLinkCodesArray(12, 1))

        oLinkPointArray(0) = oRwyPointArray(7)
        oLinkPointArray(1) = oRwyPointArray(8)
        oRwyLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(9, 0))
        oRwyLinkArray(9).Codes.TryAdd(sLinkCodesArray(1, 1))

        oLinkPointArray(0) = oRwyPointArray(8)
        oLinkPointArray(1) = oRwyPointArray(9)
        oRwyLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, "")

        'Add Shape S3
        oS3LinkArray(0) = oRwyLinkArray(11)
        oS3LinkArray(1) = oRwyLinkArray(14)
        oS3LinkArray(2) = oRwyLinkArray(13)
        oS3LinkArray(3) = oRwyLinkArray(12)
        oS3LinkArray(4) = oRwyLinkArray(9)
        oS3LinkArray(5) = oRwyLinkArray(10)
        corridorShapes.Add(oS3LinkArray, sShapeCodesArray(3))

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("GaugeWidth", vGaugeWidth)
        oParamsDouble.Add("SleeperWidth", vSleeperWidth)
        oParamsDouble.Add("SleeperHeight", vSleeperHeight)
        oParamsDouble.Add("BallastWidth", vBallastWidth)
        oParamsDouble.Add("BallastDepth", vBallastDepth)
        oParamsDouble.Add("SubballastWidth", vSubballastWidth)
        oParamsDouble.Add("SubballastDepth", vSubballastDepth)

        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'Parameter converting
            vRailSlope = vRailSlope * 100
            vBallastSideSlope = FormateSlopeToPercent(vBallastSideSlope)
            vSubballastSideSlope = FormateSlopeToPercent(vSubballastSideSlope)
        End If
        oParamsDouble.Add("RailSlope", vRailSlope)
        oParamsDouble.Add("BallastSideSlope", vBallastSideSlope)
        oParamsDouble.Add("SubballastSideSlope", vSubballastSideSlope)

    End Sub

    Private Sub DrawRail(ByVal dTopCenterPointOffset As Double, ByVal dTopCenterPointElev As Double, ByVal dSlope As Double, ByVal oRwyState As CorridorState)
        Dim dRailHorzArray(0 To 12) As Double
        Dim dRailVertArray(0 To 12) As Double

        Dim corridorPoints As PointCollection
        corridorPoints = oRwyState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = oRwyState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = oRwyState.Shapes

        Dim oLinkPointArray(0 To 1) As Point
        'Dim oShapeLinkArray(1 To 12) As Link
        Dim oShapeLinkArray(0 To 11) As Link


        Dim sinSlope As Double
        Dim cosSlope As Double
        If (dSlope = 0.0#) Then
            sinSlope = 0.0#
            cosSlope = 1.0#
        Else
            sinSlope = 1 / Sqrt((1 + 1 / (dSlope) ^ 2))
            cosSlope = 1 / Sqrt((1 + (dSlope) ^ 2))
        End If

        Dim iPositive As Integer
        If (dSlope > 0) Then
            iPositive = 1
        Else
            iPositive = -1
        End If

        dRailHorzArray(1) = dTopCenterPointOffset - (RailTopWidthDefault / 2) * cosSlope
        dRailVertArray(1) = dTopCenterPointElev - (RailTopWidthDefault / 2) * sinSlope * iPositive

        dRailHorzArray(2) = dTopCenterPointOffset + (RailTopWidthDefault / 2) * cosSlope
        dRailVertArray(2) = dTopCenterPointElev + (RailTopWidthDefault / 2) * sinSlope * iPositive


        dRailHorzArray(3) = dRailHorzArray(1) + RailTopDepthDefault * sinSlope * iPositive
        dRailVertArray(3) = dRailVertArray(1) - RailTopDepthDefault * cosSlope

        dRailHorzArray(4) = dRailHorzArray(2) + RailTopDepthDefault * sinSlope * iPositive
        dRailVertArray(4) = dRailVertArray(2) - RailTopDepthDefault * cosSlope

        dRailHorzArray(5) = dRailHorzArray(3) + ((RailTopWidthDefault - RailMiddleWidthDefault) / 2) * cosSlope
        dRailVertArray(5) = dRailVertArray(3) + ((RailTopWidthDefault - RailMiddleWidthDefault) / 2) * sinSlope * iPositive

        dRailHorzArray(6) = dRailHorzArray(4) - ((RailTopWidthDefault - RailMiddleWidthDefault) / 2) * cosSlope
        dRailVertArray(6) = dRailVertArray(4) - ((RailTopWidthDefault - RailMiddleWidthDefault) / 2) * sinSlope * iPositive

        dRailHorzArray(7) = dRailHorzArray(5) + (RailMiddleDepthDefault) * sinSlope * iPositive
        dRailVertArray(7) = dRailVertArray(5) - (RailMiddleDepthDefault) * cosSlope

        dRailHorzArray(8) = dRailHorzArray(6) + (RailMiddleDepthDefault) * sinSlope * iPositive
        dRailVertArray(8) = dRailVertArray(6) - (RailMiddleDepthDefault) * cosSlope

        Dim dFootSlopeLen As Double
        dFootSlopeLen = Sqrt(RailBaseDepth1Default ^ 2 + ((RailBaseWidthDefault - RailMiddleWidthDefault) / 2) ^ 2)
        Dim dDeltaSlope1 As Double
        Dim dsinDeltaSlope1 As Double
        Dim dcosDeltaSlope1 As Double
        Dim dDeltaSlope2 As Double
        Dim dsinDeltaSlope2 As Double
        Dim dcosDeltaSlope2 As Double
        'left difference angle
        dDeltaSlope1 = (FormateSlopeToPercent(RailBaseSlopeDefault) + (dSlope)) / (1 - FormateSlopeToPercent(RailBaseSlopeDefault) * (dSlope))
        'right difference angle
        dDeltaSlope2 = (FormateSlopeToPercent(RailBaseSlopeDefault) - (dSlope)) / (1 + FormateSlopeToPercent(RailBaseSlopeDefault) * (dSlope))

        dsinDeltaSlope1 = 1 / Sqrt(1 + 1 / (dDeltaSlope1) ^ 2)
        dcosDeltaSlope1 = 1 / Sqrt(1 + (dDeltaSlope1) ^ 2)
        dsinDeltaSlope2 = 1 / Sqrt(1 + 1 / (dDeltaSlope2) ^ 2)
        dcosDeltaSlope2 = 1 / Sqrt(1 + (dDeltaSlope2) ^ 2)

        dRailHorzArray(9) = dRailHorzArray(7) - dFootSlopeLen * dcosDeltaSlope1
        dRailVertArray(9) = dRailVertArray(7) - dFootSlopeLen * dsinDeltaSlope1

        dRailHorzArray(10) = dRailHorzArray(8) + dFootSlopeLen * dcosDeltaSlope2
        dRailVertArray(10) = dRailVertArray(8) - dFootSlopeLen * dsinDeltaSlope2

        dRailHorzArray(11) = dRailHorzArray(9) + (RailBaseDepth2Default) * sinSlope * iPositive
        dRailVertArray(11) = dRailVertArray(9) - (RailBaseDepth2Default) * cosSlope

        dRailHorzArray(12) = dRailHorzArray(10) + (RailBaseDepth2Default) * sinSlope * iPositive
        dRailVertArray(12) = dRailVertArray(10) - (RailBaseDepth2Default) * cosSlope

        Dim sPointCodesArray(0 To 12) As String
        Dim sShapeCodesArray(0 To 1) As String
        FillCodesFromTable(sPointCodesArray, sShapeCodesArray)
        'Draw rail shape

        Dim oFirstPoint As Point
        oFirstPoint = corridorPoints.Add(dRailHorzArray(1), dRailVertArray(1), sPointCodesArray(1))
        oLinkPointArray(0) = oFirstPoint
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(2), dRailVertArray(2), sPointCodesArray(2))
        oShapeLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(4), dRailVertArray(4), sPointCodesArray(4))
        oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(6), dRailVertArray(6), sPointCodesArray(6))
        oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(8), dRailVertArray(8), sPointCodesArray(8))
        oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(10), dRailVertArray(10), sPointCodesArray(10))
        oShapeLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(12), dRailVertArray(12), sPointCodesArray(12))
        oShapeLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(11), dRailVertArray(11), sPointCodesArray(11))
        oShapeLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(9), dRailVertArray(9), sPointCodesArray(9))
        oShapeLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(7), dRailVertArray(7), sPointCodesArray(7))
        oShapeLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(5), dRailVertArray(5), sPointCodesArray(5))
        oShapeLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = corridorPoints.Add(dRailHorzArray(3), dRailVertArray(3), sPointCodesArray(3))
        oShapeLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oLinkPointArray(1)
        oLinkPointArray(1) = oFirstPoint
        oShapeLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, "")

        corridorShapes.Add(oShapeLinkArray, sShapeCodesArray(1))
    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodesArray() As String, _
    ByVal sLinkCodesArray(,) As String, _
    ByVal sShapeCodesArray() As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)


        sPointCodesArray(1) = Codes.EBS.Code
        sPointCodesArray(2) = Codes.ESL.Code
        sPointCodesArray(3) = Codes.ESL.Code
        sPointCodesArray(4) = Codes.EBS.Code
        sPointCodesArray(5) = ""
        sPointCodesArray(6) = ""
        sPointCodesArray(7) = Codes.ESBS.Code
        sPointCodesArray(8) = Codes.DaylightBallast.Code
        sPointCodesArray(9) = Codes.DaylightBallast.Code
        sPointCodesArray(10) = Codes.ESBS.Code
        sPointCodesArray(11) = Codes.DaylightSubballast.Code
        sPointCodesArray(12) = Codes.DaylightSubballast.Code
        sPointCodesArray(13) = Codes.R1.Code
        sPointCodesArray(14) = Codes.R2.Code
        sPointCodesArray(15) = Codes.R3.Code
        sPointCodesArray(16) = Codes.R4.Code
        sPointCodesArray(17) = Codes.R5.Code
        sPointCodesArray(18) = Codes.R6.Code

        sLinkCodesArray(1, 0) = Codes.Top.Code
        sLinkCodesArray(1, 1) = Codes.Ballast.Code
        sLinkCodesArray(2, 0) = Codes.Top.Code
        sLinkCodesArray(2, 1) = Codes.Sleeper.Code
        sLinkCodesArray(3, 0) = Codes.Top.Code
        sLinkCodesArray(3, 1) = Codes.Ballast.Code
        sLinkCodesArray(4, 0) = Codes.Sleeper.Code
        sLinkCodesArray(5, 0) = ""
        sLinkCodesArray(6, 0) = Codes.Sleeper.Code
        sLinkCodesArray(7, 0) = Codes.Top.Code
        sLinkCodesArray(7, 1) = Codes.Ballast.Code
        sLinkCodesArray(8, 0) = Codes.Top.Code
        sLinkCodesArray(8, 1) = Codes.Ballast.Code
        sLinkCodesArray(9, 0) = Codes.Top.Code
        sLinkCodesArray(9, 1) = Codes.Subballast.Code
        sLinkCodesArray(10, 0) = Codes.Ballast.Code
        sLinkCodesArray(11, 0) = Codes.Top.Code
        sLinkCodesArray(11, 1) = Codes.Subballast.Code
        sLinkCodesArray(12, 0) = Codes.Top.Code
        sLinkCodesArray(12, 1) = Codes.Subballast.Code
        sLinkCodesArray(14, 0) = Codes.Top.Code
        sLinkCodesArray(14, 1) = Codes.Subballast.Code
        sLinkCodesArray(13, 0) = Codes.Subballast.Code
        sLinkCodesArray(13, 1) = Codes.Datum.Code

        sShapeCodesArray(1) = Codes.Sleeper.Code
        sShapeCodesArray(2) = Codes.Ballast.Code
        sShapeCodesArray(3) = Codes.Subballast.Code
        sShapeCodesArray(4) = Codes.Rail.Code
        'Exit Sub

    End Sub
    Private Sub FillCodesFromTable(ByVal sPointCodesArray() As String, ByVal sShapeCodesArray() As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)


        sPointCodesArray(1) = Codes.R1.Code
        sPointCodesArray(2) = Codes.R1.Code
        sPointCodesArray(3) = Codes.R2.Code
        sPointCodesArray(4) = Codes.R2.Code
        sPointCodesArray(5) = Codes.R3.Code
        sPointCodesArray(6) = Codes.R3.Code
        sPointCodesArray(7) = Codes.R4.Code
        sPointCodesArray(8) = Codes.R4.Code
        sPointCodesArray(9) = Codes.R5.Code
        sPointCodesArray(10) = Codes.R5.Code
        sPointCodesArray(11) = Codes.R6.Code
        sPointCodesArray(12) = Codes.R6.Code

        sShapeCodesArray(1) = Codes.Rail.Code

        'Exit Sub

    End Sub

    Private Function FormateSlopeToPercent(ByVal dSlope As Object) As Double 'convert slope style from X:1 to %

        FormateSlopeToPercent = 1 / dSlope

    End Function

    Private Sub CalcPointOffsetAndElev(ByVal dRailSlope As Object, ByVal dSideSlope As Object, ByVal dDepth As Object, ByRef dPointOffset As Object, _
    ByRef dPointElev As Object, ByVal dFlip As Integer)

        Dim Length As Double
        Dim dDeltaSlope As Double
        Dim sinDeltaSlope As Double

        If (dFlip < 0) Then
            dDeltaSlope = (Abs(dSideSlope) - dRailSlope) / (1 + Abs(dSideSlope) * dRailSlope)
        Else
            dDeltaSlope = (Abs(dSideSlope) + dRailSlope) / (1 - Abs(dSideSlope) * dRailSlope)
        End If

        sinDeltaSlope = 1 / Sqrt((1 + 1 / (dDeltaSlope) ^ 2))

        Length = dDepth / sinDeltaSlope

        Dim sinSideSlope As Double
        Dim cosSideSlope As Double

        sinSideSlope = 1 / Sqrt((1 + 1 / (dSideSlope) ^ 2))
        cosSideSlope = 1 / Sqrt(1 + (dSideSlope) ^ 2)

        dPointOffset = dPointOffset + Length * cosSideSlope * dFlip
        dPointElev = dPointElev - Length * sinSideSlope

    End Sub

    Private Sub CalcSinCos(ByVal dSlope As Double, ByRef dSin As Double, ByRef dCos As Double)

        If (dSlope = 0) Then
            dSin = 0
            dCos = 1
        Else
            dSin = 1 / Sqrt((1 + 1 / (dSlope) ^ 2))
            dCos = 1 / Sqrt(1 + (dSlope) ^ 2)
        End If

    End Sub

    'calculate the railway cross slope and delta elevation in center line by given cant info
    Private Sub resetSlopeByCant(ByVal corridorState As CorridorState, ByRef dSlope As Double, ByRef dDeltaEleInCenterline As Double)

        If (corridorState.Mode = CorridorMode.Layout) Then
            Return
        End If


        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)
        Dim db As Database = HostApplicationServices.WorkingDatabase
        Dim tm As DBTransactionManager = db.TransactionManager


        Dim currentAlignment As Alignment
        currentAlignment = tm.GetObject(oCurrentAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False, False)

        If (currentAlignment.AlignmentType <> AlignmentType.Rail) Then
            Return
        End If

        'if any exception thrown, we think it has no Cant in current station,just return
        Try
            Dim railCantInfo As RailCANTInfo
            railCantInfo = currentAlignment.RailAlignmentInfo.GetCantInfoAtStation(corridorState.CurrentStation)

            Dim dLeftRailDeltaEle As Double = railCantInfo.LeftRailElevationDifference
            Dim dRightRailDeltaEle As Double = railCantInfo.RightRailElevationDifference

            dSlope = (dRightRailDeltaEle - dLeftRailDeltaEle) / (currentAlignment.RailAlignmentInfo.TrackWidth)

            If railCantInfo.Pivot = RailAlignmentPivotType.Centerline Then
                dDeltaEleInCenterline = 0.0
            ElseIf railCantInfo.Pivot = RailAlignmentPivotType.LeftRail Then
                dDeltaEleInCenterline = dRightRailDeltaEle / 2.0
            ElseIf railCantInfo.Pivot = RailAlignmentPivotType.RightRail Then
                dDeltaEleInCenterline = dLeftRailDeltaEle / 2.0
            End If
        Catch
        End Try

    End Sub

End Class
