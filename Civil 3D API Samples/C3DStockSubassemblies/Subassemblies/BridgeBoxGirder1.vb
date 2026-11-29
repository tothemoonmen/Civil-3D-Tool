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



Public Class BridgeBoxGirder1
    Inherits SATemplate

    ' Default values for input parameters
    Private Const LeftWidthDefault = 17.8
    Private Const RightWidthDefault = 17.8
    Private Const LeftUseSuperelevation = 2
    Private Const LeftDefaultSlope = -0.02
    Private Const RightUseSuperelevation = 2
    Private Const RightDefaultSlope = -0.02
    Private Const SoffitDepthDefault = 6.67
    Private Const EdgeDepthDefault = 0.5
    Private Const FlangeDepthDefault = 1.0#
    Private Const OverhangWidthDefault = 4.0#
    Private Const GirderWidthDefault = 6.67
    Private Const IncludeBarriersDefault = Utilities.ITrue
    Private Const BarrierADefault = 2.66667
    Private Const BarrierBDefault = 0.375
    Private Const BarrierCDefault = 0.16667
    Private Const BarrierDDefault = 0.41667
    Private Const BarrierEDefault = 1.83333
    Private Const BarrierFDefault = 0.58333

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong
        oParamLong = oParamsLong.Add("TargetHA_LeftWidth", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "1090"

        oParamLong = oParamsLong.Add("TargetHA_RightWidth", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "1091"

    End Sub

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        oParamsDouble.Add("LeftWidth", LeftWidthDefault)
        oParamsDouble.Add("RightWidth", RightWidthDefault)
        oParamsLong.Add("LeftUseSuperelevation", LeftUseSuperelevation)
        oParamsDouble.Add("LeftDefaultSlope", LeftDefaultSlope)
        oParamsLong.Add("RightUseSuperelevation", RightUseSuperelevation)
        oParamsDouble.Add("RightDefaultSlope", RightDefaultSlope)
        oParamsDouble.Add("SoffitDepth", SoffitDepthDefault)
        oParamsDouble.Add("EdgeDepth", EdgeDepthDefault)
        oParamsDouble.Add("FlangeDepth", FlangeDepthDefault)
        oParamsDouble.Add("OverhangWidth", OverhangWidthDefault)
        oParamsDouble.Add("GirderWidth", GirderWidthDefault)
        oParamsLong.Add("IncludeBarriers", IncludeBarriersDefault)
        oParamsDouble.Add("BarrierA", BarrierADefault)
        oParamsDouble.Add("BarrierB", BarrierBDefault)
        oParamsDouble.Add("BarrierC", BarrierCDefault)
        oParamsDouble.Add("BarrierD", BarrierDDefault)
        oParamsDouble.Add("BarrierE", BarrierEDefault)
        oParamsDouble.Add("BarrierF", BarrierFDefault)
    End Sub



    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '---------------------------------------------------------
        ' BridgeBoxGirder1 dimensions
        Dim vLeftWidth As Double
        Try
            vLeftWidth = oParamsDouble.Value("LeftWidth")
        Catch
            vLeftWidth = LeftWidthDefault
        End Try



        Dim vRightWidth As Double
        Try
            vRightWidth = oParamsDouble.Value("RightWidth")
        Catch
            vRightWidth = RightWidthDefault
        End Try


        Dim vLeftUseSuperelevation As Long
        Try
            vLeftUseSuperelevation = oParamsLong.Value("LeftUseSuperelevation")
        Catch
            vLeftUseSuperelevation = LeftUseSuperelevation
        End Try



        Dim vLeftDefaultSlope As Double
        Try
            vLeftDefaultSlope = oParamsDouble.Value("LeftDefaultSlope")
        Catch
            vLeftDefaultSlope = LeftDefaultSlope
        End Try



        Dim vRightUseSuperelevation As Long
        Try
            vRightUseSuperelevation = oParamsLong.Value("RightUseSuperelevation")
        Catch
            vRightUseSuperelevation = RightUseSuperelevation
        End Try



        Dim vRightDefaultSlope As Double
        Try
            vRightDefaultSlope = oParamsDouble.Value("RightDefaultSlope")
        Catch
            vRightDefaultSlope = RightDefaultSlope
        End Try



        Dim vSoffitDepth As Double
        Try
            vSoffitDepth = oParamsDouble.Value("SoffitDepth")
        Catch
            vSoffitDepth = SoffitDepthDefault
        End Try

        Dim vEdgeDepth As Double
        Try
            vEdgeDepth = oParamsDouble.Value("EdgeDepth")
        Catch
            vEdgeDepth = EdgeDepthDefault
        End Try

        Dim vFlangeDepth As Double
        Try
            vFlangeDepth = oParamsDouble.Value("FlangeDepth")
        Catch
            vFlangeDepth = FlangeDepthDefault
        End Try

        Dim vOverhangWidth As Double
        Try
            vOverhangWidth = oParamsDouble.Value("OverhangWidth")
        Catch
            vOverhangWidth = OverhangWidthDefault
        End Try

        Dim vGirderWidth As Double
        Try
            vGirderWidth = oParamsDouble.Value("GirderWidth")
        Catch
            vGirderWidth = GirderWidthDefault
        End Try

        Dim vIncludeBarriers As Long
        Try
            vIncludeBarriers = oParamsLong.Value("IncludeBarriers")
        Catch
            vIncludeBarriers = IncludeBarriersDefault
        End Try

        Dim vBarrierA As Double
        Try
            vBarrierA = oParamsDouble.Value("BarrierA")
        Catch
            vBarrierA = BarrierADefault
        End Try

        Dim vBarrierB As Double
        Try
            vBarrierB = oParamsDouble.Value("BarrierB")
        Catch
            vBarrierB = BarrierBDefault
        End Try

        Dim vBarrierC As Double
        Try
            vBarrierC = oParamsDouble.Value("BarrierC")
        Catch
            vBarrierC = BarrierCDefault
        End Try

        Dim vBarrierD As Double
        Try
            vBarrierD = oParamsDouble.Value("BarrierD")
        Catch
            vBarrierD = BarrierDDefault
        End Try

        Dim vBarrierE As Double
        Try
            vBarrierE = oParamsDouble.Value("BarrierE")
        Catch
            vBarrierE = BarrierEDefault
        End Try


        Dim vBarrierF As Double
        Try
            vBarrierF = oParamsDouble.Value("BarrierF")
        Catch
            vBarrierF = BarrierFDefault
        End Try

        ' Calculate the current alignment and origin according to the assembly offset
        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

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
            vBarrierA = vBarrierA / dDivisor
            vBarrierB = vBarrierB / dDivisor
            vBarrierC = vBarrierC / dDivisor
            vBarrierD = vBarrierD / dDivisor
            vBarrierE = vBarrierE / dDivisor
            vBarrierF = vBarrierF / dDivisor
        End If


        Dim dLeftSlope As Double, dRightSlope As Double
        dLeftSlope = vLeftDefaultSlope
        dRightSlope = vRightDefaultSlope

        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                If vLeftUseSuperelevation = 1 Then
                    dLeftSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                ElseIf vLeftUseSuperelevation = 2 Then
                    dLeftSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                End If
            Catch
            End Try

            Try
                If vRightUseSuperelevation = 1 Then
                    dRightSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                ElseIf vRightUseSuperelevation = 2 Then
                    dRightSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                End If
            Catch
            End Try
        End If

        '---------------------------------------------------------
        ' Check user input
        If vLeftWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftWidth", "BridgeBoxGirder1")
            vLeftWidth = LeftWidthDefault
        End If

        If vRightWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightWidth", "BridgeBoxGirder1")
            vRightWidth = RightWidthDefault
        End If

        If vSoffitDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SoffitDepth", "BridgeBoxGirder1")
            vSoffitDepth = SoffitDepthDefault
        End If

        If vEdgeDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "EdgeDepth", "BridgeBoxGirder1")
            vEdgeDepth = EdgeDepthDefault
        End If

        If vFlangeDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "FlangeDepth", "BridgeBoxGirder1")
            vFlangeDepth = FlangeDepthDefault
        End If

        If vOverhangWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OverhangWidth", "BridgeBoxGirder1")
            vOverhangWidth = OverhangWidthDefault
        End If

        If vGirderWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "GirderWidth", "BridgeBoxGirder1")
            vGirderWidth = GirderWidthDefault
        End If

        If vBarrierA < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierA", "BridgeBoxGirder1")
            vBarrierA = BarrierADefault
        End If

        If vBarrierB < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierB", "BridgeBoxGirder1")
            vBarrierB = BarrierBDefault
        End If

        If vBarrierC < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierC", "BridgeBoxGirder1")
            vBarrierC = BarrierCDefault
        End If

        If vBarrierD < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierD", "BridgeBoxGirder1")
            vBarrierD = BarrierDDefault
        End If

        If vBarrierE < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierE", "BridgeBoxGirder1")
            vBarrierE = BarrierEDefault
        End If

        If vBarrierF < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierF", "BridgeBoxGirder1")
            vBarrierF = BarrierFDefault
        End If

        If vOverhangWidth + vGirderWidth > vLeftWidth Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "LeftWidth", "BridgeBoxGirder1")
        End If

        If vOverhangWidth + vGirderWidth > vRightWidth Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "RightWidth", "BridgeBoxGirder1")
        End If
        '---------------------------------------------------------

        '---------------------------------------------------------
        ' In layout mode, don't compute leftwidth and rightwidth
        If (corridorState.Mode = CorridorMode.Layout) Then

        Else

            '---------------------------------------------------------
            ' Get left width alignment and calculate vLeftWidth
            Dim leftOffsetTarget As WidthOffsetTarget 'width or offset target
            leftOffsetTarget = Nothing
            Try
                leftOffsetTarget = oParamsOffsetTarget.Value("TargetHA_LeftWidth")
            Catch
                leftOffsetTarget = Nothing
            End Try


            Dim dOffsetToThisAlignment As Double ' an alignment offset to baseline alignment
            Dim dTempOffsetToAttachPoint As Double ' an alignment offset to the attachment point,
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            If leftOffsetTarget Is Nothing Then
            Else
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, corridorState.CurrentStation, leftOffsetTarget, AlignmentSide.Left, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_LeftWidth", "BridgeBoxGirder1")
                    'vLeftWidth = vLeftWidth'remain the leftwith value as parameter input value
                Else ' no exception
                    dTempOffsetToAttachPoint = dOffsetToThisAlignment - oOrigin.Offset
                    vLeftWidth = Abs(dTempOffsetToAttachPoint)

                    ' Judge whether or not the left alignment is left to the base alignment.
                    If dTempOffsetToAttachPoint > 0.0# Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftWidth", "BridgeBoxGirder1")
                    End If
                End If
            End If

            '---------------------------------------------------------
            ' Get right width alignment and calculate vRightWidth
            Dim rightOffsetTarget As WidthOffsetTarget 'width or offset target
            rightOffsetTarget = Nothing
            Try
                rightOffsetTarget = oParamsOffsetTarget.Value("TargetHA_RightWidth")
            Catch
                rightOffsetTarget = Nothing
            End Try

            If rightOffsetTarget Is Nothing Then
            Else
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, corridorState.CurrentStation, rightOffsetTarget, AlignmentSide.Right, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_RightWidth", "BridgeBoxGirder1")
                    'left rightWidth value as input parameter value
                Else
                    dTempOffsetToAttachPoint = dOffsetToThisAlignment - oOrigin.Offset
                    vRightWidth = Abs(dTempOffsetToAttachPoint)

                    ' Judge whether or not the right alignment is right to the base alignment.
                    If dTempOffsetToAttachPoint < 0.0# Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightWidth", "BridgeBoxGirder1")
                    End If
                End If
            End If


        End If


        '---------------------------------------------------------
        ' Create the girder points

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(0 To 9) As Double
        Dim dVertArray(0 To 9) As Double

        dHorzArray(1) = -vLeftWidth
        dVertArray(1) = vLeftWidth * dLeftSlope
        Dim oPoint1 As Point
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.EBD.Code)

        dHorzArray(2) = 0.0#
        dVertArray(2) = 0.0#
        Dim oPoint2 As Point
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.CrownDeck.Code)

        dHorzArray(3) = vRightWidth
        dVertArray(3) = vRightWidth * dRightSlope
        Dim oPoint3 As Point
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.EBD.Code)

        dHorzArray(4) = dHorzArray(1)
        dVertArray(4) = dVertArray(1) - vEdgeDepth
        Dim oPoint4 As Point
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")

        dHorzArray(5) = dHorzArray(4) + vOverhangWidth
        dVertArray(5) = dVertArray(1) - vFlangeDepth
        Dim oPoint5 As Point
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")

        Dim dTempSlope As Double ' slope of P1-->P3
        dTempSlope = (dVertArray(3) - dVertArray(1)) / (dHorzArray(3) - dHorzArray(1))

        dHorzArray(9) = dHorzArray(3)
        dVertArray(9) = dVertArray(3) - vEdgeDepth
        Dim oPoint9 As Point
        oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), "")

        dHorzArray(8) = dHorzArray(3) - vOverhangWidth
        dVertArray(8) = dVertArray(3) - vFlangeDepth
        Dim oPoint8 As Point
        oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")

        dHorzArray(7) = dHorzArray(8) - vGirderWidth
        dVertArray(7) = dVertArray(3) - vSoffitDepth
        Dim oPoint7 As Point
        oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")

        dHorzArray(6) = dHorzArray(5) + vGirderWidth
        dVertArray(6) = dVertArray(7) - dTempSlope * (dHorzArray(7) - dHorzArray(6))
        Dim oPoint6 As Point
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")

        '---------------------------------------------------------
        ' Create the girder links

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oPointArray(1) As Point
        Dim oLinkArray(0 To 8) As Link

        '-------------------------------------------------------
        ' Link array
        oPointArray(0) = oPoint1
        oPointArray(1) = oPoint2
        oLinkArray(0) = oCorridorLinks.Add(oPointArray, Codes.Deck.Code) 'L1
        oLinkArray(0).Codes.TryAdd(Codes.Top.Code)

        oPointArray(0) = oPoint2
        oPointArray(1) = oPoint3
        oLinkArray(1) = oCorridorLinks.Add(oPointArray, Codes.Deck.Code) 'L2
        oLinkArray(1).Codes.TryAdd(Codes.Top.Code)

        oPointArray(0) = oPoint3
        oPointArray(1) = oPoint9
        oLinkArray(2) = oCorridorLinks.Add(oPointArray, Codes.Bridge.Code) 'L9

        oPointArray(0) = oPoint9
        oPointArray(1) = oPoint8
        oLinkArray(3) = oCorridorLinks.Add(oPointArray, Codes.Bridge.Code) 'L8

        oPointArray(0) = oPoint8
        oPointArray(1) = oPoint7
        oLinkArray(4) = oCorridorLinks.Add(oPointArray, Codes.Bridge.Code) 'L7

        oPointArray(0) = oPoint7
        oPointArray(1) = oPoint6
        oLinkArray(5) = oCorridorLinks.Add(oPointArray, Codes.Bridge.Code) 'L6

        oPointArray(0) = oPoint6
        oPointArray(1) = oPoint5
        oLinkArray(6) = oCorridorLinks.Add(oPointArray, Codes.Bridge.Code) 'L5

        oPointArray(0) = oPoint5
        oPointArray(1) = oPoint4
        oLinkArray(7) = oCorridorLinks.Add(oPointArray, Codes.Bridge.Code) 'L4

        oPointArray(0) = oPoint4
        oPointArray(1) = oPoint1
        oLinkArray(8) = oCorridorLinks.Add(oPointArray, Codes.Bridge.Code) 'L3


        '---------------------------------------------------------
        ' Create the girder shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes


        corridorShapes.Add(oLinkArray, Codes.Bridge.Code)


        '--------------------------------------------------------
        ' Add barriers

        If vIncludeBarriers = Utilities.ITrue Then
            '---------------------------------------------------
            ' Left Barrier points
            Dim dLBHorzArray(0 To 6) As Double
            Dim dLBVertArray(0 To 6) As Double
            Dim oLBPointArray(0 To 6) As Point

            dLBHorzArray(1) = dHorzArray(1)
            dLBVertArray(1) = dVertArray(1)
            oLBPointArray(1) = corridorPoints.Add(dLBHorzArray(1), dLBVertArray(1), "")

            dLBHorzArray(2) = dLBHorzArray(1)
            dLBVertArray(2) = dLBVertArray(1) + vBarrierA
            oLBPointArray(2) = corridorPoints.Add(dLBHorzArray(2), dLBVertArray(2), "")

            dLBHorzArray(3) = dLBHorzArray(2) + vBarrierB
            dLBVertArray(3) = dLBVertArray(2)
            oLBPointArray(3) = corridorPoints.Add(dLBHorzArray(3), dLBVertArray(3), "")

            dLBHorzArray(4) = dLBHorzArray(3) + vBarrierC
            dLBVertArray(4) = dLBVertArray(3) - vBarrierE
            oLBPointArray(4) = corridorPoints.Add(dLBHorzArray(4), dLBVertArray(4), "")

            dLBHorzArray(5) = dLBHorzArray(4) + vBarrierD
            dLBVertArray(5) = dLBVertArray(4) - vBarrierF
            oLBPointArray(5) = corridorPoints.Add(dLBHorzArray(5), dLBVertArray(5), "")

            dLBHorzArray(6) = dLBHorzArray(5)
            dLBVertArray(6) = dLBVertArray(1) - (vBarrierB + vBarrierC + vBarrierD) * dLeftSlope
            oLBPointArray(6) = corridorPoints.Add(dLBHorzArray(6), dLBVertArray(6), "")

            '-------------------------------------------------------------------------------
            ' Left Barrier links
            Dim oLBLinkArray(6) As Link

            oPointArray(0) = oLBPointArray(1)
            oPointArray(1) = oLBPointArray(2)
            oLBLinkArray(0) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oLBPointArray(2)
            oPointArray(1) = oLBPointArray(3)
            oLBLinkArray(1) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oLBPointArray(3)
            oPointArray(1) = oLBPointArray(4)
            oLBLinkArray(2) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oLBPointArray(4)
            oPointArray(1) = oLBPointArray(5)
            oLBLinkArray(3) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oLBPointArray(5)
            oPointArray(1) = oLBPointArray(6)
            oLBLinkArray(4) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oLBPointArray(6)
            oPointArray(1) = oLBPointArray(1)
            oLBLinkArray(5) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            '-------------------------------------------------------------------------------
            ' Left Barrier shape
            corridorShapes.Add(oLBLinkArray, Codes.Barrier.Code)


            '---------------------------------------------------
            ' Right Barrier point
            Dim dRBHorzArray(0 To 6) As Double
            Dim dRBVertArray(0 To 6) As Double
            Dim oRBPointArray(0 To 6) As Point

            dRBHorzArray(1) = dHorzArray(3)
            dRBVertArray(1) = dVertArray(3)
            oRBPointArray(1) = corridorPoints.Add(dRBHorzArray(1), dRBVertArray(1), "")

            dRBHorzArray(2) = dRBHorzArray(1)
            dRBVertArray(2) = dRBVertArray(1) + vBarrierA
            oRBPointArray(2) = corridorPoints.Add(dRBHorzArray(2), dRBVertArray(2), "")

            dRBHorzArray(3) = dRBHorzArray(2) - vBarrierB
            dRBVertArray(3) = dRBVertArray(2)
            oRBPointArray(3) = corridorPoints.Add(dRBHorzArray(3), dRBVertArray(3), "")

            dRBHorzArray(4) = dRBHorzArray(3) - vBarrierC
            dRBVertArray(4) = dRBVertArray(3) - vBarrierE
            oRBPointArray(4) = corridorPoints.Add(dRBHorzArray(4), dRBVertArray(4), "")

            dRBHorzArray(5) = dRBHorzArray(4) - vBarrierD
            dRBVertArray(5) = dRBVertArray(4) - vBarrierF
            oRBPointArray(5) = corridorPoints.Add(dRBHorzArray(5), dRBVertArray(5), "")

            dRBHorzArray(6) = dRBHorzArray(5)
            dRBVertArray(6) = dRBVertArray(1) - (vBarrierB + vBarrierC + vBarrierD) * dRightSlope
            oRBPointArray(6) = corridorPoints.Add(dRBHorzArray(6), dRBVertArray(6), "")

            '-------------------------------------------------------------------------------
            ' Right Barrier links
            Dim oRBLinkArray(6) As Link

            oPointArray(0) = oRBPointArray(1)
            oPointArray(1) = oRBPointArray(6)
            oRBLinkArray(0) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oRBPointArray(6)
            oPointArray(1) = oRBPointArray(5)
            oRBLinkArray(1) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oRBPointArray(5)
            oPointArray(1) = oRBPointArray(4)
            oRBLinkArray(2) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oRBPointArray(4)
            oPointArray(1) = oRBPointArray(3)
            oRBLinkArray(3) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oRBPointArray(3)
            oPointArray(1) = oRBPointArray(2)
            oRBLinkArray(4) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oRBPointArray(2)
            oPointArray(1) = oRBPointArray(1)
            oRBLinkArray(5) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            '-------------------------------------------------------------------------------
            ' Right Barrier shape
            corridorShapes.Add(oRBLinkArray, Codes.Barrier.Code)

        End If ' end of adding barriers

        'to indicate that this SA is using SE but doesn't support AOR calculation
        Utilities.SetSEAORUnsupportedTag(corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("LeftWidth", Math.Abs(vLeftWidth))
        oParamsDouble.Add("RightWidth", Math.Abs(vRightWidth))
        oParamsLong.Add("LeftUseSuperelevation", vLeftUseSuperelevation)
        oParamsDouble.Add("LeftDefaultSlope", vLeftDefaultSlope)
        oParamsLong.Add("RightUseSuperelevation", vRightUseSuperelevation)
        oParamsDouble.Add("RightDefaultSlope", vRightDefaultSlope)
        oParamsDouble.Add("SoffitDepth", Math.Abs(vSoffitDepth))
        oParamsDouble.Add("EdgeDepth", Math.Abs(vEdgeDepth))
        oParamsDouble.Add("FlangeDepth", Math.Abs(vFlangeDepth))
        oParamsDouble.Add("OverhangWidth", Math.Abs(vOverhangWidth))
        oParamsDouble.Add("GirderWidth", Math.Abs(vGirderWidth))
        oParamsLong.Add("IncludeBarriers", vIncludeBarriers)

        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            ' Change units to inch or millimeter
            Dim dDivisor As Double
            dDivisor = Utilities.GetProjectUnitsDivisor()
            vBarrierA = vBarrierA * dDivisor
            vBarrierB = vBarrierB * dDivisor
            vBarrierC = vBarrierC * dDivisor
            vBarrierD = vBarrierD * dDivisor
            vBarrierE = vBarrierE * dDivisor
            vBarrierF = vBarrierF * dDivisor
        End If
        oParamsDouble.Add("BarrierA", vBarrierA)
        oParamsDouble.Add("BarrierB", vBarrierB)
        oParamsDouble.Add("BarrierC", vBarrierC)
        oParamsDouble.Add("BarrierD", vBarrierD)
        oParamsDouble.Add("BarrierE", vBarrierE)
        oParamsDouble.Add("BarrierF", vBarrierF)

    End Sub

End Class
