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







Public Class BridgeBoxGirder2
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: BridgeBoxGirder2
    '
    '   Description: Creates a two-chamber box girder bridge shape with optional
    '                half-barriers.  Attachment origin is at top, most inside portion of lane.
    '
    ' Logical Names: <none>

    '    Parameters: Name            Type    Optional    Default Value   Description
    '                --------------------------------------------------------------
    '                LeftWidth       double  yes         17.8         Width of the left side of the bridge deck
    '                RightWidth      double  yes         17.8         Width of the right side of the bridge deck.
    '                DeckSlopeUseSuperelevation long no  2            Specifies to use superelevation slope for deck  String, (a) No, (b) Left Inside Lane Slope, (c) Left Outsode Lane Slope
    '                DefaultDeckSlope  double no         0.02         Specifies default deck slope, if superelevation slope is not specified. Numeric, Grade Type 2%
    '                IncludeBarriers long    yes         ITrue      True to add barriers to each side of the bridge deck.False to omit the barriers.
    '                DimensionA      double  yes         0.667        Deck thickness at the edge.
    '                DimensionB      double  yes         1            Deck thickness at the flange.
    '                DimensionC      double  yes         6.0          Total depth from finish grade to bottom of soffit.
    '                DimensionD      double  yes         0.5          Step width.
    '                DimensionE      double  yes         4.75         Total flange width.
    '                DimensionF      double  yes         0.5625       Bottom girder thickness.
    '                DimensionG      double  yes         0.833        Center girder thickness.
    '                DimensionH      double  yes         0.7          Top girder thickness.
    '                DimensionI      double  yes         1.0          Width of the top corner of the inside girder.
    '                DimensionJ      double  yes         2.0          Step height.
    '                BarrierA        double  yes         2.667        Height of the barrier at the center of median
    '                BarrierB        double  yes         0.375        Top width of the barrier.
    '                BarrierC        double  yes         0.167        Upper slope width of the barrier.
    '                BarrierD        double  yes         0.417        Lower slope width of the barrier.
    '                BarrierE        double  yes         1.833        Upper slope height of the barrier.
    '                BarrierF        double  yes         0.583        Lower slope height of the barrier.


    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const LeftWidthDefault = 17.8
    Private Const RightWidthDefault = 17.8
    Private Const DeckSlopeUseSuperelevation = 2
    Private Const DefaultDeckSlope = 0.02
    Private Const IncludeBarriersDefault = Utilities.ITrue
    Private Const DimensionADefault = 0.667
    Private Const DimensionBDefault = 1
    Private Const DimensionCDefault = 6.0#
    Private Const DimensionDDefault = 0.5
    Private Const DimensionEDefault = 4.75
    Private Const DimensionFDefault = 0.5625
    Private Const DimensionGDefault = 0.833
    Private Const DimensionHDefault = 0.7
    Private Const DimensionIDefault = 1.0#
    Private Const DimensionJDefault = 2.0#
    Private Const BarrierADefault = 2.66667
    Private Const BarrierBDefault = 0.375
    Private Const BarrierCDefault = 0.16667
    Private Const BarrierDDefault = 0.41667
    Private Const BarrierEDefault = 1.83333
    Private Const BarrierFDefault = 0.58333


    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim paramLong As ParamLong
        paramLong = paramsLong.Add("TargetHA_LeftWidth", ParamLogicalNameType.OffsetTarget)
        paramLong.DisplayName = "1190"

        paramLong = paramsLong.Add("TargetHA_RightWidth", ParamLogicalNameType.OffsetTarget)
        paramLong.DisplayName = "1191"



    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        paramsDouble.Add("LeftWidth", LeftWidthDefault)
        paramsDouble.Add("RightWidth", RightWidthDefault)
        paramsLong.Add("DeckSlopeUseSuperelevation", DeckSlopeUseSuperelevation)
        paramsDouble.Add("DefaultDeckSlope", DefaultDeckSlope)
        paramsLong.Add("IncludeBarriers", IncludeBarriersDefault)
        paramsDouble.Add("DimensionA", DimensionADefault)
        paramsDouble.Add("DimensionB", DimensionBDefault)
        paramsDouble.Add("DimensionC", DimensionCDefault)
        paramsDouble.Add("DimensionD", DimensionDDefault)
        paramsDouble.Add("DimensionE", DimensionEDefault)
        paramsDouble.Add("DimensionF", DimensionFDefault)
        paramsDouble.Add("DimensionC", DimensionCDefault)
        paramsDouble.Add("DimensionD", DimensionDDefault)
        paramsDouble.Add("DimensionE", DimensionEDefault)
        paramsDouble.Add("DimensionF", DimensionFDefault)
        paramsDouble.Add("BarrierA", BarrierADefault)
        paramsDouble.Add("BarrierB", BarrierBDefault)
        paramsDouble.Add("BarrierC", BarrierCDefault)
        paramsDouble.Add("BarrierD", BarrierDDefault)
        paramsDouble.Add("BarrierE", BarrierEDefault)
        paramsDouble.Add("BarrierF", BarrierFDefault)



    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the BridgeBoxGirder2
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '-----------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '---------------------------------------------------------
        ' BridgeBoxGirder2 dimensions
        Dim leftWidth As Double
        Try
            leftWidth = paramsDouble.Value("LeftWidth")
        Catch
            leftWidth = LeftWidthDefault
        End Try

        Dim rightWidth As Double
        Try
            rightWidth = paramsDouble.Value("RightWidth")
        Catch
            rightWidth = RightWidthDefault
        End Try

        Dim deckSlopeUseSuperelevation As Integer
        Try
            deckSlopeUseSuperelevation = paramsLong.Value("DeckSlopeUseSuperelevation")
        Catch
            deckSlopeUseSuperelevation = deckSlopeUseSuperelevation
        End Try

        Dim defaultDeckSlope As Double
        Try
            defaultDeckSlope = paramsDouble.Value("DefaultDeckSlope")
        Catch
            defaultDeckSlope = defaultDeckSlope
        End Try

        Dim includeBarriers As Integer
        Try
            includeBarriers = paramsLong.Value("IncludeBarriers")
        Catch
            includeBarriers = IncludeBarriersDefault
        End Try

        Dim dimensionA As Double
        Try
            dimensionA = paramsDouble.Value("DimensionA")
        Catch
            dimensionA = DimensionADefault
        End Try

        Dim dimensionB As Double
        Try
            dimensionB = paramsDouble.Value("DimensionB")
        Catch
            dimensionB = DimensionBDefault
        End Try

        Dim dimensionC As Double
        Try
            dimensionC = paramsDouble.Value("DimensionC")
        Catch
            dimensionC = DimensionCDefault
        End Try

        Dim dimensionD As Double
        Try
            dimensionD = paramsDouble.Value("DimensionD")
        Catch
            dimensionD = DimensionDDefault
        End Try

        Dim dimensionE As Double
        Try
            dimensionE = paramsDouble.Value("DimensionE")
        Catch
            dimensionE = DimensionEDefault
        End Try

        Dim dimensionF As Double
        Try
            dimensionF = paramsDouble.Value("DimensionF")
        Catch
            dimensionF = DimensionFDefault
        End Try

        Dim dimensionG As Double
        Try
            dimensionG = paramsDouble.Value("DimensionG")
        Catch
            dimensionG = DimensionGDefault
        End Try

        Dim dimensionH As Double
        Try
            dimensionH = paramsDouble.Value("DimensionH")
        Catch
            dimensionH = DimensionHDefault
        End Try

        Dim dimensionI As Double
        Try
            dimensionI = paramsDouble.Value("DimensionI")
        Catch
            dimensionI = DimensionIDefault
        End Try

        Dim dimensionJ As Double
        Try
            dimensionJ = paramsDouble.Value("DimensionJ")
        Catch
            dimensionJ = DimensionJDefault
        End Try

        Dim barrierA As Double
        Try
            barrierA = paramsDouble.Value("BarrierA")
        Catch
            barrierA = BarrierADefault
        End Try

        Dim barrierB As Double
        Try
            barrierB = paramsDouble.Value("BarrierB")
        Catch
            barrierB = BarrierBDefault
        End Try

        Dim barrierC As Double
        Try
            barrierC = paramsDouble.Value("BarrierC")
        Catch
            barrierC = BarrierCDefault
        End Try

        Dim barrierD As Double
        Try
            barrierD = paramsDouble.Value("BarrierD")
        Catch
            barrierD = BarrierDDefault
        End Try

        Dim barrierE As Double
        Try
            barrierE = paramsDouble.Value("BarrierE")
        Catch
            barrierE = BarrierEDefault
        End Try

        Dim barrierF As Double
        Try
            barrierF = paramsDouble.Value("BarrierF")
        Catch
            barrierF = BarrierFDefault
        End Try

        ' Calculate the current alignment and origin according to the assembly offset
        Dim currentAlignmentId As ObjectId
        Dim origin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, currentAlignmentId, origin)

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            ' Change units to feet or meter
            Dim dDivisor As Double
            dDivisor = Utilities.GetProjectUnitsDivisor()
            barrierA = barrierA / dDivisor
            barrierB = barrierB / dDivisor
            barrierC = barrierC / dDivisor
            barrierD = barrierD / dDivisor
            barrierE = barrierE / dDivisor
            barrierF = barrierF / dDivisor
        End If

        Dim deckSlope As Double
        deckSlope = defaultDeckSlope

        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                If deckSlopeUseSuperelevation = 1 Then
                    deckSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                ElseIf deckSlopeUseSuperelevation = 2 Then
                    deckSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                End If
            Catch
            End Try
        End If

        '---------------------------------------------------------
        ' Check user input
        If leftWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftWidth", "BridgeBoxGirder2")
            leftWidth = LeftWidthDefault
        End If

        If rightWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightWidth", "BridgeBoxGirder2")
            rightWidth = RightWidthDefault
        End If

        If dimensionA < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionA", "BridgeBoxGirder2")
            dimensionA = DimensionADefault
        End If

        If dimensionB < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionB", "BridgeBoxGirder2")
            dimensionB = DimensionBDefault
        End If

        If dimensionC < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionC", "BridgeBoxGirder2")
            dimensionC = DimensionCDefault
        End If

        If dimensionD < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionD", "BridgeBoxGirder2")
            dimensionD = DimensionDDefault
        End If

        If dimensionE < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionE", "BridgeBoxGirder2")
            dimensionE = DimensionEDefault
        End If

        If dimensionF < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionF", "BridgeBoxGirder2")
            dimensionF = DimensionFDefault
        End If

        If dimensionG < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionG", "BridgeBoxGirder2")
            dimensionG = DimensionGDefault
        End If

        If dimensionH < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionH", "BridgeBoxGirder2")
            dimensionH = DimensionHDefault
        End If

        If dimensionI < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionI", "BridgeBoxGirder2")
            dimensionI = DimensionIDefault
        End If

        If dimensionJ < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionJ", "BridgeBoxGirder2")
            dimensionJ = DimensionJDefault
        End If

        If barrierA < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierA", "BridgeBoxGirder2")
            barrierA = BarrierADefault
        End If

        If barrierB < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierB", "BridgeBoxGirder2")
            barrierB = BarrierBDefault
        End If

        If barrierC < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierC", "BridgeBoxGirder2")
            barrierC = BarrierCDefault
        End If

        If barrierD < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierD", "BridgeBoxGirder2")
            barrierD = BarrierDDefault
        End If

        If barrierE < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierE", "BridgeBoxGirder2")
            barrierE = BarrierEDefault
        End If

        If barrierF < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierF", "BridgeBoxGirder2")
            barrierF = BarrierFDefault
        End If

        '---------------------------------------------------------

        '---------------------------------------------------------
        ' In layout mode, don't compute leftwidth and rightwidth
        If (corridorState.Mode = CorridorMode.Layout) Then

        Else
            '-----------------------------------------------------------------------
            ' Get left width alignment and calculate leftWidth
            Dim leftOffsetTarget As WidthOffsetTarget 'width or offset target
            leftOffsetTarget = Nothing
            Try
                leftOffsetTarget = oParamsOffsetTarget.Value("TargetHA_LeftWidth")
            Catch
                leftOffsetTarget = Nothing
            End Try

            Dim offsetToThisAlignment As Double ' an alignment offset to baseline alignment
            Dim tempOffsetToAttachPoint As Double ' an alignment offset to the attachment point,
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            If leftOffsetTarget Is Nothing Then
            Else
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(currentAlignmentId, corridorState.CurrentStation, leftOffsetTarget, AlignmentSide.Left, offsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_LeftWidth", "BridgeBoxGirder2")
                Else
                    tempOffsetToAttachPoint = offsetToThisAlignment - origin.Offset
                    leftWidth = Math.Abs(tempOffsetToAttachPoint)

                    ' Judge whether or not the left alignment is left to the base alignment.
                    If tempOffsetToAttachPoint > 0.0# Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftWidth", "BridgeBoxGirder2")
                    End If
                End If

            End If

            '---------------------------------------------------------
            ' Get right width alignment and calculate rightWidth
            Dim rightOffsetTarget As WidthOffsetTarget 'width or offset target
            rightOffsetTarget = Nothing
            Try
                rightOffsetTarget = oParamsOffsetTarget.Value("TargetHA_RightWidth")
            Catch
                rightOffsetTarget = Nothing
            End Try

            If rightOffsetTarget Is Nothing Then
            Else
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(currentAlignmentId, corridorState.CurrentStation, rightOffsetTarget, AlignmentSide.Right, offsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_RightWidth", "BridgeBoxGirder2")
                Else
                    tempOffsetToAttachPoint = offsetToThisAlignment - origin.Offset
                    rightWidth = Math.Abs(tempOffsetToAttachPoint)

                    ' Judge whether or not the right alignment is right to the base alignment.
                    If tempOffsetToAttachPoint < 0.0# Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightWidth", "BridgeBoxGirder2")
                    End If
                End If

            End If

        End If

        '---------------------------------------------------------
        ' Create the girder points

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim horzArray(0 To 25) As Double
        Dim vertArray(0 To 25) As Double
        Dim pointArray(0 To 25) As Point
        Dim codeArray(0 To 25) As String

        Dim tempThickness As Double ' the thickness at the center line.
        tempThickness = dimensionC + dimensionE * deckSlope

        Dim tempLeftWidth As Double ' left inner width
        Dim tempRightWidth As Double ' right inner width
        tempLeftWidth = leftWidth - dimensionE - dimensionG
        tempRightWidth = rightWidth - dimensionE - dimensionG

        Dim tempDistance As Double 'the virtical distance between p18 and Link(P17-->P22)
        tempDistance = dimensionH 'the spec not define this

        ' upper points
        horzArray(1) = -leftWidth : vertArray(1) = leftWidth * deckSlope
        horzArray(2) = 0.0# : vertArray(2) = 0.0#
        horzArray(3) = rightWidth : vertArray(3) = -rightWidth * deckSlope
        ' left outside points
        horzArray(4) = horzArray(1) : vertArray(4) = vertArray(1) - dimensionA
        horzArray(5) = horzArray(1) + dimensionE - dimensionD : vertArray(5) = (leftWidth - dimensionE + dimensionD) * deckSlope - dimensionB
        horzArray(6) = horzArray(5) : vertArray(6) = vertArray(5) - dimensionJ
        horzArray(7) = horzArray(6) + dimensionD : vertArray(7) = vertArray(6)
        horzArray(8) = horzArray(7) : vertArray(8) = -tempThickness + (leftWidth - dimensionE) * deckSlope
        ' right outside points
        horzArray(13) = horzArray(3) : vertArray(13) = vertArray(3) - dimensionA
        horzArray(12) = horzArray(13) - dimensionE + dimensionD : vertArray(12) = -(rightWidth - dimensionE + dimensionD) * deckSlope - dimensionB
        horzArray(11) = horzArray(12) : vertArray(11) = vertArray(12) - dimensionJ
        horzArray(10) = horzArray(11) - dimensionD : vertArray(10) = vertArray(11)
        horzArray(9) = horzArray(10) : vertArray(9) = -tempThickness - (rightWidth - dimensionE) * deckSlope
        ' left inside points
        horzArray(17) = -dimensionI - dimensionG / 2.0# : vertArray(17) = -horzArray(17) * deckSlope - dimensionH
        horzArray(18) = -dimensionG / 2.0# : vertArray(18) = -horzArray(18) * deckSlope - dimensionH - tempDistance
        horzArray(19) = horzArray(18) : vertArray(19) = -(tempThickness - dimensionG / 2.0# * deckSlope) + dimensionF
        horzArray(14) = horzArray(19) - tempLeftWidth : vertArray(14) = vertArray(19) + tempLeftWidth * deckSlope
        horzArray(15) = horzArray(14) : vertArray(15) = vertArray(14) + (vertArray(18) - vertArray(19))
        horzArray(16) = horzArray(15) + dimensionI : vertArray(16) = vertArray(17) + (tempLeftWidth - dimensionI * 2.0#) * deckSlope
        ' right inside points
        horzArray(22) = dimensionI + dimensionG / 2.0# : vertArray(22) = -horzArray(22) * deckSlope - dimensionH
        horzArray(21) = dimensionG / 2.0# : vertArray(21) = -horzArray(21) * deckSlope - dimensionH - tempDistance
        horzArray(20) = horzArray(21) : vertArray(20) = -(tempThickness - dimensionG / 2.0# * deckSlope) + dimensionF
        horzArray(25) = horzArray(20) + tempRightWidth : vertArray(25) = vertArray(20) - tempRightWidth * deckSlope
        horzArray(24) = horzArray(25) : vertArray(24) = vertArray(25) + (vertArray(18) - vertArray(19))
        horzArray(23) = horzArray(24) - dimensionI : vertArray(23) = vertArray(22) - (tempRightWidth - dimensionI * 2.0#) * deckSlope

        codeArray(1) = Codes.EBD.Code
        codeArray(2) = Codes.CrownDeck.Code
        codeArray(3) = Codes.EBD.Code
        Dim j As Integer
        For j = 4 To 25
            codeArray(4) = ""
        Next

        '----------------------------------------------------------------
        ' Add points with codes
        Utilities.AddPoints(25, corridorPoints, pointArray, horzArray, vertArray, codeArray)


        '---------------------------------------------------------
        ' Create the girder links

        Dim corridorLinks As LinkCollection
        corridorLinks = corridorState.Links

        Dim tempPointArray(1) As Point
        Dim linkArray(0 To 12) As Link
        Dim leftGirderLinkArray(0 To 5) As Link
        Dim rightGirderLinkArray(0 To 5) As Link

        '-------------------------------------------------------
        ' Link array

        ' exterior links
        tempPointArray(0) = pointArray(2)
        tempPointArray(1) = pointArray(3)
        linkArray(0) = corridorLinks.Add(tempPointArray, Codes.Deck.Code)
        If Not String.IsNullOrEmpty(Codes.Top.Code) Then
            linkArray(0).Codes.TryAdd(Codes.Top.Code)
        End If

        tempPointArray(0) = pointArray(3)
        tempPointArray(1) = pointArray(13)
        linkArray(1) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(13)
        tempPointArray(1) = pointArray(12)
        linkArray(2) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(12)
        tempPointArray(1) = pointArray(11)
        linkArray(3) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(11)
        tempPointArray(1) = pointArray(10)
        linkArray(4) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(10)
        tempPointArray(1) = pointArray(9)
        linkArray(5) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(9)
        tempPointArray(1) = pointArray(8)
        linkArray(6) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(8)
        tempPointArray(1) = pointArray(7)
        linkArray(7) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(7)
        tempPointArray(1) = pointArray(6)
        linkArray(8) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(6)
        tempPointArray(1) = pointArray(5)
        linkArray(9) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(5)
        tempPointArray(1) = pointArray(4)
        linkArray(10) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(4)
        tempPointArray(1) = pointArray(1)
        linkArray(11) = corridorLinks.Add(tempPointArray, Codes.Bridge.Code)

        tempPointArray(0) = pointArray(1)
        tempPointArray(1) = pointArray(2)
        linkArray(12) = corridorLinks.Add(tempPointArray, Codes.Deck.Code)
        If Not String.IsNullOrEmpty(Codes.Top.Code) Then
            linkArray(12).Codes.TryAdd(Codes.Top.Code)
        End If

        ' right interior links
        tempPointArray(0) = pointArray(22)
        tempPointArray(1) = pointArray(23)
        rightGirderLinkArray(0) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(23)
        tempPointArray(1) = pointArray(24)
        rightGirderLinkArray(1) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(24)
        tempPointArray(1) = pointArray(25)
        rightGirderLinkArray(2) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(25)
        tempPointArray(1) = pointArray(20)
        rightGirderLinkArray(3) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(20)
        tempPointArray(1) = pointArray(21)
        rightGirderLinkArray(4) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(21)
        tempPointArray(1) = pointArray(22)
        rightGirderLinkArray(5) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        ' left interior links
        tempPointArray(0) = pointArray(17)
        tempPointArray(1) = pointArray(16)
        leftGirderLinkArray(0) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(16)
        tempPointArray(1) = pointArray(15)
        leftGirderLinkArray(1) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(15)
        tempPointArray(1) = pointArray(14)
        leftGirderLinkArray(2) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(14)
        tempPointArray(1) = pointArray(19)
        leftGirderLinkArray(3) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(19)
        tempPointArray(1) = pointArray(18)
        leftGirderLinkArray(4) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        tempPointArray(0) = pointArray(18)
        tempPointArray(1) = pointArray(17)
        leftGirderLinkArray(5) = corridorLinks.Add(tempPointArray, Codes.Girder.Code)

        '---------------------------------------------------------
        ' Create the girder shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim girderShape As Autodesk.Civil.DatabaseServices.Shape
        girderShape = corridorShapes.Add(linkArray, Codes.Bridge.Code)
        girderShape.AddHole(leftGirderLinkArray)
        girderShape.AddHole(rightGirderLinkArray)

        '--------------------------------------------------------
        ' Add barriers

        If includeBarriers = Utilities.ITrue Then
            '-------------------------------------------------------------------------
            ' Left Barrier point
            Dim leftBarrierHorzArray(0 To 6) As Double
            Dim leftBarrierVertArray(0 To 6) As Double
            Dim leftBarrierPointArray(0 To 6) As IPoint

            leftBarrierHorzArray(1) = horzArray(1)
            leftBarrierVertArray(1) = vertArray(1)
            leftBarrierPointArray(1) = corridorPoints.Add(leftBarrierHorzArray(1), leftBarrierVertArray(1), "")

            leftBarrierHorzArray(2) = leftBarrierHorzArray(1)
            leftBarrierVertArray(2) = leftBarrierVertArray(1) + barrierA
            leftBarrierPointArray(2) = corridorPoints.Add(leftBarrierHorzArray(2), leftBarrierVertArray(2), "")

            leftBarrierHorzArray(3) = leftBarrierHorzArray(2) + barrierB
            leftBarrierVertArray(3) = leftBarrierVertArray(2)
            leftBarrierPointArray(3) = corridorPoints.Add(leftBarrierHorzArray(3), leftBarrierVertArray(3), "")

            leftBarrierHorzArray(4) = leftBarrierHorzArray(3) + barrierC
            leftBarrierVertArray(4) = leftBarrierVertArray(3) - barrierE
            leftBarrierPointArray(4) = corridorPoints.Add(leftBarrierHorzArray(4), leftBarrierVertArray(4), "")

            leftBarrierHorzArray(5) = leftBarrierHorzArray(4) + barrierD
            leftBarrierVertArray(5) = leftBarrierVertArray(4) - barrierF
            leftBarrierPointArray(5) = corridorPoints.Add(leftBarrierHorzArray(5), leftBarrierVertArray(5), "")

            leftBarrierHorzArray(6) = leftBarrierHorzArray(5)
            leftBarrierVertArray(6) = leftBarrierVertArray(1) - (barrierB + barrierC + barrierD) * deckSlope
            leftBarrierPointArray(6) = corridorPoints.Add(leftBarrierHorzArray(6), leftBarrierVertArray(6), "")

            '-------------------------------------------------------------------------------
            ' Left Barrier links
            Dim leftBarrierLinkArray(5) As Link

            tempPointArray(0) = leftBarrierPointArray(1)
            tempPointArray(1) = leftBarrierPointArray(2)
            leftBarrierLinkArray(0) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = leftBarrierPointArray(2)
            tempPointArray(1) = leftBarrierPointArray(3)
            leftBarrierLinkArray(1) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = leftBarrierPointArray(3)
            tempPointArray(1) = leftBarrierPointArray(4)
            leftBarrierLinkArray(2) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = leftBarrierPointArray(4)
            tempPointArray(1) = leftBarrierPointArray(5)
            leftBarrierLinkArray(3) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = leftBarrierPointArray(5)
            tempPointArray(1) = leftBarrierPointArray(6)
            leftBarrierLinkArray(4) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = leftBarrierPointArray(6)
            tempPointArray(1) = leftBarrierPointArray(1)
            leftBarrierLinkArray(5) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            '-------------------------------------------------------------------------------
            ' Left Barrier shape
            corridorShapes.Add(leftBarrierLinkArray, Codes.Barrier.Code)


            '---------------------------------------------------
            ' Right Barrier point
            Dim rightBarrierHorzArray(0 To 6) As Double
            Dim rightBarrierVertArray(0 To 6) As Double
            Dim rightBarrierPointArray(0 To 6) As IPoint

            rightBarrierHorzArray(1) = horzArray(3)
            rightBarrierVertArray(1) = vertArray(3)
            rightBarrierPointArray(1) = corridorPoints.Add(rightBarrierHorzArray(1), rightBarrierVertArray(1), "")

            rightBarrierHorzArray(2) = rightBarrierHorzArray(1)
            rightBarrierVertArray(2) = rightBarrierVertArray(1) + barrierA
            rightBarrierPointArray(2) = corridorPoints.Add(rightBarrierHorzArray(2), rightBarrierVertArray(2), "")

            rightBarrierHorzArray(3) = rightBarrierHorzArray(2) - barrierB
            rightBarrierVertArray(3) = rightBarrierVertArray(2)
            rightBarrierPointArray(3) = corridorPoints.Add(rightBarrierHorzArray(3), rightBarrierVertArray(3), "")

            rightBarrierHorzArray(4) = rightBarrierHorzArray(3) - barrierC
            rightBarrierVertArray(4) = rightBarrierVertArray(3) - barrierE
            rightBarrierPointArray(4) = corridorPoints.Add(rightBarrierHorzArray(4), rightBarrierVertArray(4), "")

            rightBarrierHorzArray(5) = rightBarrierHorzArray(4) - barrierD
            rightBarrierVertArray(5) = rightBarrierVertArray(4) - barrierF
            rightBarrierPointArray(5) = corridorPoints.Add(rightBarrierHorzArray(5), rightBarrierVertArray(5), "")

            rightBarrierHorzArray(6) = rightBarrierHorzArray(5)
            rightBarrierVertArray(6) = rightBarrierVertArray(1) + (barrierB + barrierC + barrierD) * deckSlope
            rightBarrierPointArray(6) = corridorPoints.Add(rightBarrierHorzArray(6), rightBarrierVertArray(6), "")

            '-------------------------------------------------------------------------------
            ' Right Barrier links
            Dim rightBarrierLinkArray(5) As Link

            tempPointArray(0) = rightBarrierPointArray(1)
            tempPointArray(1) = rightBarrierPointArray(6)
            rightBarrierLinkArray(0) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = rightBarrierPointArray(6)
            tempPointArray(1) = rightBarrierPointArray(5)
            rightBarrierLinkArray(1) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = rightBarrierPointArray(5)
            tempPointArray(1) = rightBarrierPointArray(4)
            rightBarrierLinkArray(2) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = rightBarrierPointArray(4)
            tempPointArray(1) = rightBarrierPointArray(3)
            rightBarrierLinkArray(3) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = rightBarrierPointArray(3)
            tempPointArray(1) = rightBarrierPointArray(2)
            rightBarrierLinkArray(4) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            tempPointArray(0) = rightBarrierPointArray(2)
            tempPointArray(1) = rightBarrierPointArray(1)
            rightBarrierLinkArray(5) = corridorLinks.Add(tempPointArray, Codes.Barrier.Code)

            '-------------------------------------------------------------------------------
            ' Right Barrier shape
            corridorShapes.Add(rightBarrierLinkArray, Codes.Barrier.Code)

        End If ' end of adding barriers

        'to indicate that this SA is using SE but doesn't support AOR calculation
        Utilities.SetSEAORUnsupportedTag(corridorState)


        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsDouble.Add("LeftWidth", Math.Abs(leftWidth))
        paramsDouble.Add("RightWidth", Math.Abs(rightWidth))
        paramsLong.Add("DeckSlopeUseSuperelevation", deckSlopeUseSuperelevation)
        paramsDouble.Add("DefaultDeckSlope", defaultDeckSlope) ' Not "deckSlope", for the semantics of the parameter
        paramsLong.Add("IncludeBarriers", includeBarriers)
        paramsDouble.Add("DimensionA", Math.Abs(dimensionA))
        paramsDouble.Add("DimensionB", Math.Abs(dimensionB))
        paramsDouble.Add("DimensionC", Math.Abs(dimensionC))
        paramsDouble.Add("DimensionD", Math.Abs(dimensionD))
        paramsDouble.Add("DimensionE", Math.Abs(dimensionE))
        paramsDouble.Add("DimensionF", Math.Abs(dimensionF))
        paramsDouble.Add("DimensionC", Math.Abs(dimensionC))
        paramsDouble.Add("DimensionD", Math.Abs(dimensionD))
        paramsDouble.Add("DimensionE", Math.Abs(dimensionE))
        paramsDouble.Add("DimensionF", Math.Abs(dimensionF))
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            ' Change units to inch or millimeter
            Dim dDivisor As Double
            dDivisor = Utilities.GetProjectUnitsDivisor()
            barrierA = barrierA * dDivisor
            barrierB = barrierB * dDivisor
            barrierC = barrierC * dDivisor
            barrierD = barrierD * dDivisor
            barrierE = barrierE * dDivisor
            barrierF = barrierF * dDivisor
        End If
        paramsDouble.Add("BarrierA", barrierA)
        paramsDouble.Add("BarrierB", barrierB)
        paramsDouble.Add("BarrierC", barrierC)
        paramsDouble.Add("BarrierD", barrierD)
        paramsDouble.Add("BarrierE", barrierE)
        paramsDouble.Add("BarrierF", barrierF)

    End Sub

End Class
