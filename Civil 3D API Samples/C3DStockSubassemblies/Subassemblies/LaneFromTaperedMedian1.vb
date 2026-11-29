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


Public Class LaneFromTaperedMedian1
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LaneFromTaperedMedian1
    '
    '    Description:    The LaneFromTaperedMedian1 subassembly is used to insert
    '                   one or more travel lane outwards at a constant grade from
    '                   an alignment that defines the edge of a median that tapers
    '                   to allow for left-turn lanes.



    'Logical Names: Name                    Type            Optional    Default value       Description
    '                -----------------------------------------------------------------------------------
    '               MedianEdge              Alignment       Yes         none                May be used to shift the starting offset of the lane to follow an edge-of-median alignment
    '               LaneWidth               Alignment       Yes         none                May be used to shift the ending offset of the lane to follow an edge-of-lane alignment.
    '               OutsideElevation        Profile         Yes         none                May be used to override the normal lane slope and tie the outer edge of the travel lane to the elevation of a profile.


    '   Parameters: Name                Type    Optional    Default Value   Description
    '                ---------------------------------------------------------------
    '               Side                Long    no          k_iRight        Right=0, Left=1
    '               LaneWidth           Double  no          12.0            Width of the lane for the condition where there is no median; i.e., from the attachment point to the outside edge-of-traveled-way.
    '               InsideAdjustment    double  no          0               Inside adjustment
    '               OutsideAdjustment   double  no          0               Outside adjustment
    '               UseSuperelevationSlope long no          1               Specifies to use superelevation slope for the lane. Sring (a) No, (b) Outside lane slope, (c) Inside lane slope
    '               DefaultSlope        double  no          -0.02           Specifies default slope of the lane, if superelevation slope is not specified.
    '               Pave1Depth          Double  no          0.083           zero to omit this layer
    '               Pave2Depth          Double  no          0.083           zero to omit this layer
    '               BaseDepth           Double  no          0.33
    '               SubbaseDepth        Double  no          1.0


    Private Const SideDefault = Utilities.Right
    Private Const LaneWidthDefault = 12.0#
    Private Const UseSuperelevationSlope = 0
    Private Const DefaultSlope = -0.02
    Private Const InsideAdjustmentDefault = 0
    Private Const OutsideAdjustmentDefault = 0
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.5
    Private Const SubbaseDepthDefault = 1.0#

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamslong.Add("Median Edge", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "2490"

        oParamLong = oParamslong.Add("Lane Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "2491"

        oParamLong = oParamslong.Add("Outside Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "2492"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler ''


        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        oParamslong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("LaneWidth", LaneWidthDefault)
        oParamslong.Add("UseSuperelevationSlope", UseSuperelevationSlope)
        oParamslong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("DefaultSlope", DefaultSlope)
        oParamsDouble.Add("InsideAdjustment", InsideAdjustmentDefault)
        oParamsDouble.Add("OutsideAdjustment", OutsideAdjustmentDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubBaseDepth", SubbaseDepthDefault)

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
        oParam = oParamsDouble.Add("Lane Width", LaneWidthDefault)
        oParam.DisplayName = "2409"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Lane Slope", DefaultSlope)
        oParam.DisplayName = "2480"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the LaneFromTaperedMedian1
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong
        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next

        Dim vSide As Long
        Try
            vSide = oParamslong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        Dim vLaneWidth As Double
        Try
            vLaneWidth = oParamsDouble.Value("LaneWidth")
        Catch
            vLaneWidth = LaneWidthDefault
        End Try


        Dim vUseSuperelevationSlope As Long
        Try
            vUseSuperelevationSlope = oParamslong.Value("UseSuperelevationSlope")
        Catch
            vUseSuperelevationSlope = UseSuperelevationSlope
        End Try


        Dim vSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vSlopeDirection = oParamslong.Value("SlopeDirection")
        Catch
            vSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try


        Dim vDefaultSlope As Double
        Try
            vDefaultSlope = oParamsDouble.Value("DefaultSlope")
        Catch
            vDefaultSlope = DefaultSlope
        End Try


        Dim vInsideAdjustment As Double
        Try
            vInsideAdjustment = oParamsDouble.Value("InsideAdjustment")
        Catch
            vInsideAdjustment = InsideAdjustmentDefault
        End Try


        Dim vOutsideAdjustment As Double
        Try
            vOutsideAdjustment = oParamsDouble.Value("OutsideAdjustment")
        Catch
            vOutsideAdjustment = OutsideAdjustmentDefault
        End Try


        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try


        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubBaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try


        '------------------------------------------------------------------------
        'Check user input

        If vLaneWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LaneWidth", "LaneFromTaperedMedian1")
            vLaneWidth = LaneWidthDefault
        End If

        If vInsideAdjustment < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideAdjustment", "LaneFromTaperedMedian1")
            vInsideAdjustment = InsideAdjustmentDefault
        End If

        If vOutsideAdjustment < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideAdjustment", "LaneFromTaperedMedian1")
            vOutsideAdjustment = OutsideAdjustmentDefault
        End If

        If vPave1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "LaneFromTaperedMedian1")
            vPave1Depth = Pave1DepthDefault
        End If

        If vPave2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "LaneFromTaperedMedian1")
            vPave2Depth = Pave2DepthDefault
        End If

        If vBaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "LaneFromTaperedMedian1")
            vBaseDepth = BaseDepthDefault
        End If

        If vSubbaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubBaseDepth", "LaneFromTaperedMedian1")
            vSubbaseDepth = SubbaseDepthDefault
        End If


        '------------------------------------------------------------------
        ' get other dimensions
        Dim dMedianEdgeOffset As Double ' the offset of Median edge to attachment point, +/-
        Dim dLaneOffset As Double       ' the offset of Lane width alignment to attachment point, +/-
        ' default value of MedianEdge and LaneWidth
        ' they will be changed if they are alignments.
        dMedianEdgeOffset = 0
        dLaneOffset = vLaneWidth * dFlip

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignmentId As ObjectId
        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        If (corridorState.Mode <> CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' Get alignment we're currently working from
            'Dim oHA_LaneWidth As AeccAlignment
            'Dim oHA_MedianEdge As AeccAlignment
            Dim oLaneWidthOffsetTarget As WidthOffsetTarget = Nothing
            Dim oMedianEdgeOffsetTarget As WidthOffsetTarget = Nothing


            Try
                oLaneWidthOffsetTarget = oParamsOffsetTarget.Value("Lane Width")
            Catch
                oLaneWidthOffsetTarget = Nothing
            End Try
            Try
                oMedianEdgeOffsetTarget = oParamsOffsetTarget.Value("Median Edge")
            Catch
                oMedianEdgeOffsetTarget = Nothing
            End Try

            ' calculate dMedianEdgeOffset
            Dim dTempOffset As Double
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double
            If Not oMedianEdgeOffsetTarget Is Nothing Then


                ' change corridorState.CurrentAlignment --> oAlignment
                ' change corridorState.CurrentStation   --> oOrigin.Station
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                             oOrigin.Station, _
                                                             oMedianEdgeOffsetTarget, _
                                                             Utilities.GetSide(vSide), _
                                                             dTempOffset, _
                                                             dXOnTarget, dYOnTarget) Then
                    ' adjust the offset
                    dMedianEdgeOffset = dTempOffset - oOrigin.Offset
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "MedianEdge", "LaneFromTaperedMedian1")
                    'leave the current value
                End If
            End If

            If Not oLaneWidthOffsetTarget Is Nothing Then
                ' calculate dLaneOffset
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                             oOrigin.Station, _
                                                             oLaneWidthOffsetTarget, _
                                                             Utilities.GetSide(vSide), _
                                                             dTempOffset, _
                                                             dXOnTarget, dYOnTarget) Then
                    ' adjust the offset
                    dLaneOffset = dTempOffset - oOrigin.Offset
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "LaneWidth", "LaneFromTaperedMedian1")
                    'leave the current value
                End If
            End If
        End If

        'Get Slope
        Dim dSlope As Double
        dSlope = vDefaultSlope

        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                Dim nVersion As Integer
                nVersion = Utilities.GetVersionInt(corridorState)

                If nVersion < 2012 Then
                    If vUseSuperelevationSlope = 1 Then
                        If vSide = Utilities.Left Then
                            dSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                            slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                        Else
                            dSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                            slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                        End If
                    ElseIf vUseSuperelevationSlope = 2 Then
                        If vSide = Utilities.Left Then
                            dSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                            slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                        Else
                            dSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                            slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                        End If
                    End If
                    slopeForAOR = dSlope
                    supportAOR = True
                Else
                    ' 0 - No; 1 - Left Inside Lane; 2 - Left Outside Lane; 3 - Right Inside Lane; 4 - Right Outside Lane;
                    If vUseSuperelevationSlope <> 0 Then
                        Select Case vUseSuperelevationSlope
                            Case 1
                                dSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                                slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                            Case 2
                                dSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                                slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                            Case 3
                                dSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                                slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                            Case 4
                                dSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                                slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                        End Select
                        slopeForAOR = dSlope
                        supportAOR = True
                    End If
                End If
            Catch
            End Try
        End If

        If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dSlope = -dSlope
        End If

        ' if Outside Elevation profile is set,
        ' dSlope should be re-calculated according to the profile elevation
        If corridorState.Mode <> CorridorMode.Layout Then
            Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
            elevationTarget = Nothing
            Dim dOutsideElevation As Double

            '***************************************************
            'On Error Resume Next
            'Err.Clear()
            'oProfileVA = oParamsProfile.Value("Outside Elevation")
            'If Not oProfileVA Is Nothing Then
            '    oAlignmentParent = oProfileVA.Alignment
            '    oAlignment.DistanceToAlignment(oOrigin.Station, oAlignmentParent, dOffsetToParentHA, dStationOnParentHA)
            '    If Err.Number = 0 Then
            '        dOutsideElevation = oProfileVA.ElevationAt(dStationOnParentHA)
            '        ' re-calculate slope
            '        dSlope = (dOutsideElevation - oOrigin.Elevation) / dLaneOffset * dFlip
            '    Else
            '        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Elevation", "LaneFromTaperedMedian1")
            '    End If
            'End If
            Try
                elevationTarget = oParamsElevationTarget.Value("Outside Elevation")
            Catch
                elevationTarget = Nothing
            End Try

            If Not elevationTarget Is Nothing Then
                Try
                    dOutsideElevation = elevationTarget.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    ' re-calculate slope
                    ' Fix Defect#820552. Denominator should not be Zero, otherwise, "Overflow" exception will be thrown out.
                    If dLaneOffset = 0 Then
                        Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "Lane Width", "LaneFromTaperedMedian1")
                        Exit Sub
                    End If
                    dSlope = (dOutsideElevation - oOrigin.Elevation) / dLaneOffset * dFlip
                    supportAOR = False
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Elevation", "LaneFromTaperedMedian1")
                End Try
            End If
        End If

        'Dim oParam As IParam

        '******************************************************
        'On Error GoTo ErrorHandler

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '---------------------------------------------------------------------
        ' compute all points' coordinate

        Dim dHorzArray(0 To 10) As Double
        Dim dVertArray(0 To 10) As Double
        Dim oPoint(0 To 10) As Point

        dHorzArray(1) = dMedianEdgeOffset + vInsideAdjustment * dFlip
        dVertArray(1) = (dMedianEdgeOffset + vInsideAdjustment * dFlip) * dSlope * dFlip

        dHorzArray(2) = dLaneOffset - vOutsideAdjustment * dFlip
        dVertArray(2) = (dLaneOffset - vOutsideAdjustment * dFlip) * dSlope * dFlip

        dHorzArray(3) = dHorzArray(1)
        dVertArray(3) = dVertArray(1) - vPave1Depth

        dHorzArray(4) = dHorzArray(2)
        dVertArray(4) = dVertArray(2) - vPave1Depth

        dHorzArray(5) = dHorzArray(3)
        dVertArray(5) = dVertArray(3) - vPave2Depth

        dHorzArray(6) = dHorzArray(4)
        dVertArray(6) = dVertArray(4) - vPave2Depth

        dHorzArray(7) = dHorzArray(5)
        dVertArray(7) = dVertArray(5) - vBaseDepth

        dHorzArray(8) = dHorzArray(6)
        dVertArray(8) = dVertArray(6) - vBaseDepth

        dHorzArray(9) = dHorzArray(7)
        dVertArray(9) = dVertArray(7) - vSubbaseDepth

        dHorzArray(10) = dHorzArray(8)
        dVertArray(10) = dVertArray(8) - vSubbaseDepth

        oPoint(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.ETW.Code)
        oPoint(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.ETW.Code)
        oPoint(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.ETWPave1.Code)
        oPoint(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.ETWPave1.Code)
        oPoint(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.ETWPave2.Code)
        oPoint(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.ETWPave2.Code)
        oPoint(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.ETWBase.Code)
        oPoint(8) = corridorPoints.Add(dHorzArray(8), dVertArray(8), Codes.ETWBase.Code)
        oPoint(9) = corridorPoints.Add(dHorzArray(9), dVertArray(9), Codes.ETWSub.Code)
        oPoint(10) = corridorPoints.Add(dHorzArray(10), dVertArray(10), Codes.ETWSub.Code)

        Dim oPointArray(1) As Point
        Dim oLinkArray(0 To 13) As Link

        '-------------------------------------------------------
        ' Link array
        oPointArray(0) = oPoint(1)
        oPointArray(1) = oPoint(2)
        oLinkArray(1) = oCorridorLinks.Add(oPointArray, Codes.Top.Code) 'L1
        oLinkArray(1).Codes.TryAdd(Codes.Pave.Code)

        oPointArray(0) = oPoint(3)
        oPointArray(1) = oPoint(4)
        oLinkArray(2) = oCorridorLinks.Add(oPointArray, Codes.Pave1.Code) 'L2

        oPointArray(0) = oPoint(5)
        oPointArray(1) = oPoint(6)
        oLinkArray(3) = oCorridorLinks.Add(oPointArray, Codes.Pave2.Code) 'L3

        oPointArray(0) = oPoint(7)
        oPointArray(1) = oPoint(8)
        oLinkArray(4) = oCorridorLinks.Add(oPointArray, Codes.Base.Code) 'L4

        oPointArray(0) = oPoint(9)
        oPointArray(1) = oPoint(10)
        oLinkArray(5) = oCorridorLinks.Add(oPointArray, Codes.SubBase.Code) 'L5
        oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)

        oPointArray(0) = oPoint(1)
        oPointArray(1) = oPoint(3)
        oLinkArray(6) = oCorridorLinks.Add(oPointArray, "") 'L6

        oPointArray(0) = oPoint(3)
        oPointArray(1) = oPoint(5)
        oLinkArray(7) = oCorridorLinks.Add(oPointArray, "") 'L7

        oPointArray(0) = oPoint(5)
        oPointArray(1) = oPoint(7)
        oLinkArray(8) = oCorridorLinks.Add(oPointArray, "") 'L8

        oPointArray(0) = oPoint(7)
        oPointArray(1) = oPoint(9)
        oLinkArray(9) = oCorridorLinks.Add(oPointArray, "") 'L9

        oPointArray(0) = oPoint(2)
        oPointArray(1) = oPoint(4)
        oLinkArray(10) = oCorridorLinks.Add(oPointArray, "") 'L10

        oPointArray(0) = oPoint(4)
        oPointArray(1) = oPoint(6)
        oLinkArray(11) = oCorridorLinks.Add(oPointArray, "") 'L11

        oPointArray(0) = oPoint(6)
        oPointArray(1) = oPoint(8)
        oLinkArray(12) = oCorridorLinks.Add(oPointArray, "") 'L12

        oPointArray(0) = oPoint(8)
        oPointArray(1) = oPoint(10)
        oLinkArray(13) = oCorridorLinks.Add(oPointArray, "") 'L13

        Dim oS1LinkArray(0 To 3) As Link
        oS1LinkArray(0) = oLinkArray(1)
        oS1LinkArray(1) = oLinkArray(10)
        oS1LinkArray(2) = oLinkArray(2)
        oS1LinkArray(3) = oLinkArray(6)
        corridorShapes.Add(oS1LinkArray, Codes.Pave1.Code)

        Dim oS2LinkArray(0 To 3) As Link
        oS2LinkArray(0) = oLinkArray(2)
        oS2LinkArray(1) = oLinkArray(11)
        oS2LinkArray(2) = oLinkArray(3)
        oS2LinkArray(3) = oLinkArray(7)
        corridorShapes.Add(oS2LinkArray, Codes.Pave2.Code)

        Dim oS3LinkArray(0 To 3) As Link
        oS3LinkArray(0) = oLinkArray(3)
        oS3LinkArray(1) = oLinkArray(12)
        oS3LinkArray(2) = oLinkArray(4)
        oS3LinkArray(3) = oLinkArray(8)
        corridorShapes.Add(oS3LinkArray, Codes.Base.Code)

        Dim oS4LinkArray(0 To 3) As Link
        oS4LinkArray(0) = oLinkArray(4)
        oS4LinkArray(1) = oLinkArray(13)
        oS4LinkArray(2) = oLinkArray(5)
        oS4LinkArray(3) = oLinkArray(9)
        corridorShapes.Add(oS4LinkArray, Codes.SubBase.Code)

        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Lane Width", Abs(dHorzArray(2) - dHorzArray(1)))

        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2409"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If

        oParamDouble = oParamsDouble.Add("Lane Slope", dSlope)

        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2480"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        'save AOR(Axis of Rotation) information to CorridorState
        If (supportAOR) Then

            Dim vReverseSE As Boolean = False
            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vReverseSE = True
            End If

            corridorState.SetAxisOfRotationInformation(False, slopeForAOR, slopeType, vReverseSE)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamslong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("LaneWidth", Abs(dHorzArray(2) - dHorzArray(1))) 'Not "vLaneWidth"
        oParamslong.Add("UseSuperelevationSlope", vUseSuperelevationSlope)
        oParamsDouble.Add("DefaultSlope", vDefaultSlope) 'Not "dSlope"
        oParamsDouble.Add("InsideAdjustment", vInsideAdjustment)
        oParamsDouble.Add("OutsideAdjustment", vOutsideAdjustment)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubBaseDepth", vSubbaseDepth)

    End Sub


End Class
