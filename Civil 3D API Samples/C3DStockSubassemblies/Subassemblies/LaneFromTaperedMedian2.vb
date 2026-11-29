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



Public Class LaneFromTaperedMedian2
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LaneFromTaperedMedian2
    '
    '    Description:    The LaneFromTaperedMedian2 subassembly is used to insert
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
    '               InsideLaneWidth     Double  no          12.0            Width of the Inside lane for the condition where there is no median; i.e., from the attachment point to the outside edge-of-traveled-way.
    '               InsideUseSuperelevation  long no        2               Specifies to use superelevation slope for the inside lane.  Sring (a) No, (b) Outside lane slope, (c) Inside lane slope Inside lane slope
    '               DefaultInsideSlope  double  no          0.02            Specifies default slope of inside lane, if superelevation slope is not specified.
    '               OutsideLaneWidth    double  no          12.0            Width of the outside lane for the condition where there is no median; i.e., from the attachment point to the outside edge-of-traveled-way.
    '               OutsideUseSuperelevation long no        1               Specifies to use superelevation slope for the outside lane. Sring (a) No, (b) Outside lane slope, (c) Inside lane slope Outside lane slope
    '               DefaultOutsideSlope double  no          -0.02           Specifies default slope of outside lane, if superelevation slope is not specified.
    '               InsideAdjustment    double  no          0               Inside adjustment
    '               OutsideAdjustment   double  no          0               Outside adjustment
    '               Pave1Depth          Double  no          0.083           zero to omit this layer
    '               Pave2Depth          Double  no          0.083           zero to omit this layer
    '               BaseDepth           Double  no          0.33
    '               SubbaseDepth        Double  no          1.0


    Private Const SideDefault = Utilities.Right
    Private Const InsideLaneWidthDefault = 12.0#
    Private Const InsideUseSuperelevation = 2
    Private Const DefaultInsideSlope = 0.02
    Private Const OutsideLaneWidthDefault = 12.0#
    Private Const OutsideUseSuperelevation = 1
    Private Const DefaultOutsideSlope = -0.02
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
        ''*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamslong.Add("Median Edge", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "2590"

        oParamLong = oParamslong.Add("Inside Lane Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "2591"

        oParamLong = oParamslong.Add("Outside Lane Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "2592"

        oParamLong = oParamslong.Add("Outside Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "2593"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler ''


        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        oParamslong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("InsideLaneWidth", InsideLaneWidthDefault)
        oParamslong.Add("InsideUseSuperelevation", InsideUseSuperelevation)
        oParamsDouble.Add("DefaultInsideSlope", DefaultInsideSlope)
        oParamsDouble.Add("OutsideLaneWidth", OutsideLaneWidthDefault)
        oParamslong.Add("OutsideUseSuperelevation", OutsideUseSuperelevation)
        oParamsDouble.Add("DefaultOutsideSlope", DefaultOutsideSlope)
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
        ' '*********************************************************
        'On Error GoTo ErrorHandler


        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam1 As IParam, oParam2 As IParam
        oParam1 = oParamsDouble.Add("Inside Lane Width", InsideLaneWidthDefault)
        oParam1.DisplayName = "2509"
        If Not oParam1 Is Nothing Then oParam1.Access = ParamAccessType.Output

        oParam2 = oParamsDouble.Add("Outside Lane Width", OutsideLaneWidthDefault)
        oParam2.DisplayName = "2513"
        If Not oParam2 Is Nothing Then oParam2.Access = ParamAccessType.Output

        oParam1 = oParamsDouble.Add("Inside Lane Slope", DefaultInsideSlope)
        oParam1.DisplayName = "2580"
        If Not oParam1 Is Nothing Then oParam1.Access = ParamAccessType.Output

        oParam2 = oParamsDouble.Add("Outside Lane Slope", DefaultOutsideSlope)
        oParam2.DisplayName = "2581"
        If Not oParam2 Is Nothing Then oParam2.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the LaneFromTaperedMedian2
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

        Dim vInsideLaneWidth As Double
        Try
            vInsideLaneWidth = oParamsDouble.Value("InsideLaneWidth")
        Catch
            vInsideLaneWidth = InsideLaneWidthDefault
        End Try


        Dim vInsideUseSuperelevation As Long
        Try
            vInsideUseSuperelevation = oParamslong.Value("InsideUseSuperelevation")
        Catch
            vInsideUseSuperelevation = InsideUseSuperelevation
        End Try


        Dim vDefaultInsideSlope As Double
        Try
            vDefaultInsideSlope = oParamsDouble.Value("DefaultInsideSlope")
        Catch
            vDefaultInsideSlope = DefaultInsideSlope
        End Try


        Dim vOutsideLaneWidth As Double
        Try
            vOutsideLaneWidth = oParamsDouble.Value("OutsideLaneWidth")
        Catch
            vOutsideLaneWidth = OutsideLaneWidthDefault
        End Try


        Dim vOutsideUseSuperelevation As Long
        Try
            vOutsideUseSuperelevation = oParamslong.Value("OutsideUseSuperelevation")
        Catch
            vOutsideUseSuperelevation = OutsideUseSuperelevation
        End Try


        Dim vDefaultOutsideSlope As Double
        Try
            vDefaultOutsideSlope = oParamsDouble.Value("DefaultOutsideSlope")
        Catch
            vDefaultOutsideSlope = DefaultOutsideSlope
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

        If vInsideLaneWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideLaneWidth", "LaneFromTaperedMedian2")
            vInsideLaneWidth = InsideLaneWidthDefault
        End If

        If vOutsideLaneWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideLaneWidth", "LaneFromTaperedMedian2")
            vOutsideLaneWidth = OutsideLaneWidthDefault
        End If

        If vInsideAdjustment < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideAdjustment", "LaneFromTaperedMedian2")
            vInsideAdjustment = InsideAdjustmentDefault
        End If

        If vOutsideAdjustment < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideAdjustment", "LaneFromTaperedMedian2")
            vOutsideAdjustment = OutsideAdjustmentDefault
        End If

        If vPave1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "LaneFromTaperedMedian2")
            vPave1Depth = Pave1DepthDefault
        End If

        If vPave2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "LaneFromTaperedMedian2")
            vPave2Depth = Pave2DepthDefault
        End If

        If vBaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "LaneFromTaperedMedian2")
            vBaseDepth = BaseDepthDefault
        End If

        If vSubbaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubBaseDepth", "LaneFromTaperedMedian2")
            vSubbaseDepth = SubbaseDepthDefault
        End If


        '------------------------------------------------------------------
        ' get other dimensions
        Dim dMedianEdgeOffset As Double ' the offset of Median edge to attachment point, +/-
        Dim dInsideLaneOffset As Double       ' the offset of inside Lane width alignment to attachment point, +/-
        Dim dOutsideLaneOffset As Double       ' the offset of outside Lane width alignment to attachment point, +/-
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double
        ' default value of MedianEdge and LaneWidth
        ' they will be changed if they are alignments.
        dMedianEdgeOffset = 0
        dInsideLaneOffset = vInsideLaneWidth * dFlip
        dOutsideLaneOffset = vOutsideLaneWidth * dFlip

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        If (corridorState.Mode <> CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' Get alignment we're currently working from
            'Dim oHA_InsideLaneWidth As AeccAlignment
            'Dim oHA_OutsideLaneWidth As AeccAlignment
            'Dim oHA_MedianEdge As AeccAlignment
            Dim oInsideLaneWidthOffsetTarget As WidthOffsetTarget = Nothing
            Dim oOutsideLaneWidthOffsetTarget As WidthOffsetTarget = Nothing
            Dim oMedianEdgeOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oInsideLaneWidthOffsetTarget = oParamsOffsetTarget.Value("Inside Lane Width")
            Catch
                oInsideLaneWidthOffsetTarget = Nothing
            End Try

            Try
                oOutsideLaneWidthOffsetTarget = oParamsOffsetTarget.Value("Outside Lane Width")
            Catch
                oOutsideLaneWidthOffsetTarget = Nothing
            End Try

            Try
                oMedianEdgeOffsetTarget = oParamsOffsetTarget.Value("Median Edge")
            Catch
                oMedianEdgeOffsetTarget = Nothing
            End Try

            Dim dTempOffset As Double
            If Not oMedianEdgeOffsetTarget Is Nothing Then
                ' calculate dMedianEdgeOffset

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
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "MedianEdge", "LaneFromTaperedMedian2")
                    'leave the current value
                End If
            End If

            If Not oInsideLaneWidthOffsetTarget Is Nothing Then
                ' calculate dInsideLaneOffset
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                             oOrigin.Station, _
                                                             oInsideLaneWidthOffsetTarget, _
                                                             Utilities.GetSide(vSide), _
                                                             dTempOffset, _
                                                             dXOnTarget, dYOnTarget) Then
                    ' adjust the inside lane offset
                    dInsideLaneOffset = dTempOffset - oOrigin.Offset
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "InsideLaneWidth", "LaneFromTaperedMedian2")
                    'leave the current value
                End If
            End If

            If Not oOutsideLaneWidthOffsetTarget Is Nothing Then
                ' calculate dOutsideLaneOffset
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                             oOrigin.Station, _
                                                             oOutsideLaneWidthOffsetTarget, _
                                                             Utilities.GetSide(vSide), _
                                                             dTempOffset, _
                                                             dXOnTarget, dYOnTarget) Then
                    ' adjust the outside lane offset
                    dOutsideLaneOffset = dTempOffset - oOrigin.Offset - dInsideLaneOffset
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "OutsideLaneWidth", "LaneFromTaperedMedian2")
                    'leave the current value
                End If
            End If
        End If

        ' get inside and outside slope values
        Dim dInsideSlope As Double
        dInsideSlope = vDefaultInsideSlope
        If corridorState.Mode <> CorridorMode.Layout Then
            If vInsideUseSuperelevation = 1 Then
                If vSide = Utilities.Left Then
                    Try
                        dInsideSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    Catch
                    End Try
                Else
                    Try
                        dInsideSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    Catch
                    End Try
                End If
            ElseIf vInsideUseSuperelevation = 2 Then
                If vSide = Utilities.Left Then
                    Try
                        dInsideSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    Catch
                    End Try
                Else
                    Try
                        dInsideSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    Catch
                    End Try
                End If
            End If
        End If

        Dim dOutsideSlope As Double
        dOutsideSlope = vDefaultOutsideSlope
        If corridorState.Mode <> CorridorMode.Layout Then
            If vOutsideUseSuperelevation = 1 Then
                If vSide = Utilities.Left Then
                    Try
                        dOutsideSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    Catch
                    End Try
                Else
                    Try
                        dOutsideSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    Catch
                    End Try
                End If
            ElseIf vOutsideUseSuperelevation = 2 Then
                If vSide = Utilities.Left Then
                    Try
                        dOutsideSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    Catch
                    End Try
                Else
                    Try
                        dOutsideSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    Catch
                    End Try
                End If
            End If
        End If

        ' if Outside Elevation profile is set,
        ' dOutsideSlope should be re-calculated according to the profile elevation
        If corridorState.Mode <> CorridorMode.Layout Then
            Dim elevationTarget As SlopeElevationTarget 'slope or elevation target
            elevationTarget = Nothing

            Dim oAlignmentParent As Alignment = Nothing

            Dim dOutsideElevation As Double
            '*********************************************************
            'On Error Resume Next
            'Err.Clear()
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
                    If dOutsideLaneOffset = 0 Then
                        Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "Outside Lane Width", "LaneFromTaperedMedian2")
                        Exit Sub
                    End If
                    dOutsideSlope = (dOutsideElevation - oOrigin.Elevation - dInsideLaneOffset * dInsideSlope * dFlip) _
                                    / dOutsideLaneOffset * dFlip
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Elevation", "LaneFromTaperedMedian2")
                End Try
            End If
        End If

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

        '----------------------------------------------------------------------
        ' check whether inside adjustment is larger than the calculated inside lane with
        Dim bOmitInsideLane As Boolean
        bOmitInsideLane = False
        If vInsideAdjustment >= Abs(dInsideLaneOffset - dMedianEdgeOffset) Then
            bOmitInsideLane = True
        End If

        '---------------------------------------------------------------------
        ' compute all points' coordinate

        Dim dHorzArray(0 To 15) As Double
        Dim dVertArray(0 To 15) As Double
        Dim oPoint(0 To 15) As Point

        If bOmitInsideLane = False Then
            dHorzArray(1) = dMedianEdgeOffset + vInsideAdjustment * dFlip
            dVertArray(1) = (dMedianEdgeOffset + vInsideAdjustment * dFlip) * dInsideSlope * dFlip

            dHorzArray(2) = dInsideLaneOffset
            dVertArray(2) = dInsideLaneOffset * dInsideSlope * dFlip

            dHorzArray(3) = dHorzArray(2) + dOutsideLaneOffset - vOutsideAdjustment * dFlip
            dVertArray(3) = dVertArray(2) + (dOutsideLaneOffset - vOutsideAdjustment * dFlip) * dOutsideSlope * dFlip
        Else
            Dim dCrownHorz, dCrownVert As Double ' vurtual crown point
            dCrownHorz = dInsideLaneOffset
            dCrownVert = dInsideLaneOffset * dInsideSlope * dFlip

            Dim dWidthToCrown As Double 'horzontal width from the start point to the vurtual crown point, >= 0
            dWidthToCrown = vInsideAdjustment - Abs(dInsideLaneOffset - dMedianEdgeOffset)

            dHorzArray(1) = dCrownHorz + dWidthToCrown * dFlip
            dVertArray(1) = dCrownVert + dWidthToCrown * dOutsideSlope

            dHorzArray(2) = dHorzArray(1)
            dVertArray(2) = dVertArray(1)

            dHorzArray(3) = dCrownHorz + dOutsideLaneOffset - vOutsideAdjustment * dFlip
            dVertArray(3) = dCrownVert + (dOutsideLaneOffset - vOutsideAdjustment * dFlip) * dOutsideSlope * dFlip
        End If

        dHorzArray(4) = dHorzArray(1)
        dVertArray(4) = dVertArray(1) - vPave1Depth

        dHorzArray(5) = dHorzArray(2)
        dVertArray(5) = dVertArray(2) - vPave1Depth

        dHorzArray(6) = dHorzArray(3)
        dVertArray(6) = dVertArray(3) - vPave1Depth

        dHorzArray(7) = dHorzArray(4)
        dVertArray(7) = dVertArray(4) - vPave2Depth

        dHorzArray(8) = dHorzArray(5)
        dVertArray(8) = dVertArray(5) - vPave2Depth

        dHorzArray(9) = dHorzArray(6)
        dVertArray(9) = dVertArray(6) - vPave2Depth

        dHorzArray(10) = dHorzArray(7)
        dVertArray(10) = dVertArray(7) - vBaseDepth

        dHorzArray(11) = dHorzArray(8)
        dVertArray(11) = dVertArray(8) - vBaseDepth

        dHorzArray(12) = dHorzArray(9)
        dVertArray(12) = dVertArray(9) - vBaseDepth

        dHorzArray(13) = dHorzArray(10)
        dVertArray(13) = dVertArray(10) - vSubbaseDepth

        dHorzArray(14) = dHorzArray(11)
        dVertArray(14) = dVertArray(11) - vSubbaseDepth

        dHorzArray(15) = dHorzArray(12)
        dVertArray(15) = dVertArray(12) - vSubbaseDepth

        oPoint(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.ETW.Code)
        oPoint(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.Crown.Code)
        oPoint(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.ETW.Code)
        oPoint(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.ETWPave1.Code)
        oPoint(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.CrownPave1.Code)
        oPoint(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.ETWPave1.Code)
        oPoint(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.ETWPave2.Code)
        oPoint(8) = corridorPoints.Add(dHorzArray(8), dVertArray(8), Codes.CrownPave2.Code)
        oPoint(9) = corridorPoints.Add(dHorzArray(9), dVertArray(9), Codes.ETWPave2.Code)
        oPoint(10) = corridorPoints.Add(dHorzArray(10), dVertArray(10), Codes.ETWBase.Code)
        oPoint(11) = corridorPoints.Add(dHorzArray(11), dVertArray(11), Codes.CrownBase.Code)
        oPoint(12) = corridorPoints.Add(dHorzArray(12), dVertArray(12), Codes.ETWBase.Code)
        oPoint(13) = corridorPoints.Add(dHorzArray(13), dVertArray(13), Codes.ETWSub.Code)
        oPoint(14) = corridorPoints.Add(dHorzArray(14), dVertArray(14), Codes.CrownSubBase.Code)
        oPoint(15) = corridorPoints.Add(dHorzArray(15), dVertArray(15), Codes.ETWSub.Code)

        Dim oPointArray(1) As Point
        Dim oLinkArray(0 To 18) As Link

        '-------------------------------------------------------
        ' Link array
        oPointArray(0) = oPoint(1)
        oPointArray(1) = oPoint(2)
        oLinkArray(1) = oCorridorLinks.Add(oPointArray, Codes.Top.Code) 'L1
        Try
            oLinkArray(1).Codes.TryAdd(Codes.Pave.Code)
        Catch
        End Try


        oPointArray(0) = oPoint(2)
        oPointArray(1) = oPoint(3)
        oLinkArray(2) = oCorridorLinks.Add(oPointArray, Codes.Top.Code) 'L2
        Try
            oLinkArray(2).Codes.TryAdd(Codes.Pave.Code)
        Catch
        End Try


        oPointArray(0) = oPoint(4)
        oPointArray(1) = oPoint(5)
        oLinkArray(3) = oCorridorLinks.Add(oPointArray, Codes.Pave1.Code) 'L3

        oPointArray(0) = oPoint(5)
        oPointArray(1) = oPoint(6)
        oLinkArray(4) = oCorridorLinks.Add(oPointArray, Codes.Pave1.Code) 'L4

        oPointArray(0) = oPoint(7)
        oPointArray(1) = oPoint(8)
        oLinkArray(5) = oCorridorLinks.Add(oPointArray, Codes.Pave2.Code) 'L5

        oPointArray(0) = oPoint(8)
        oPointArray(1) = oPoint(9)
        oLinkArray(6) = oCorridorLinks.Add(oPointArray, Codes.Pave2.Code) 'L6

        oPointArray(0) = oPoint(10)
        oPointArray(1) = oPoint(11)
        oLinkArray(7) = oCorridorLinks.Add(oPointArray, Codes.Base.Code) 'L7

        oPointArray(0) = oPoint(11)
        oPointArray(1) = oPoint(12)
        oLinkArray(8) = oCorridorLinks.Add(oPointArray, Codes.Base.Code) 'L8

        oPointArray(0) = oPoint(13)
        oPointArray(1) = oPoint(14)
        oLinkArray(9) = oCorridorLinks.Add(oPointArray, Codes.SubBase.Code) 'L9
        oLinkArray(9).Codes.TryAdd(Codes.Datum.Code)

        oPointArray(0) = oPoint(14)
        oPointArray(1) = oPoint(15)
        oLinkArray(10) = oCorridorLinks.Add(oPointArray, Codes.SubBase.Code) 'L10
        oLinkArray(10).Codes.TryAdd(Codes.Datum.Code)

        oPointArray(0) = oPoint(1)
        oPointArray(1) = oPoint(4)
        oLinkArray(11) = oCorridorLinks.Add(oPointArray, "") 'L11

        oPointArray(0) = oPoint(4)
        oPointArray(1) = oPoint(7)
        oLinkArray(12) = oCorridorLinks.Add(oPointArray, "") 'L12

        oPointArray(0) = oPoint(7)
        oPointArray(1) = oPoint(10)
        oLinkArray(13) = oCorridorLinks.Add(oPointArray, "") 'L13

        oPointArray(0) = oPoint(10)
        oPointArray(1) = oPoint(13)
        oLinkArray(14) = oCorridorLinks.Add(oPointArray, "") 'L14

        oPointArray(0) = oPoint(3)
        oPointArray(1) = oPoint(6)
        oLinkArray(15) = oCorridorLinks.Add(oPointArray, "") 'L15

        oPointArray(0) = oPoint(6)
        oPointArray(1) = oPoint(9)
        oLinkArray(16) = oCorridorLinks.Add(oPointArray, "") 'L16

        oPointArray(0) = oPoint(9)
        oPointArray(1) = oPoint(12)
        oLinkArray(17) = oCorridorLinks.Add(oPointArray, "") 'L17

        oPointArray(0) = oPoint(12)
        oPointArray(1) = oPoint(15)
        oLinkArray(18) = oCorridorLinks.Add(oPointArray, "") 'L18

        Dim oS1LinkArray(0 To 5) As Link
        oS1LinkArray(0) = oLinkArray(1)
        oS1LinkArray(1) = oLinkArray(2)
        oS1LinkArray(2) = oLinkArray(15)
        oS1LinkArray(3) = oLinkArray(4)
        oS1LinkArray(4) = oLinkArray(3)
        oS1LinkArray(5) = oLinkArray(11)
        corridorShapes.Add(oS1LinkArray, Codes.Pave1.Code)

        Dim oS2LinkArray(0 To 5) As Link
        oS2LinkArray(0) = oLinkArray(3)
        oS2LinkArray(1) = oLinkArray(4)
        oS2LinkArray(2) = oLinkArray(16)
        oS2LinkArray(3) = oLinkArray(6)
        oS2LinkArray(4) = oLinkArray(5)
        oS2LinkArray(5) = oLinkArray(12)
        corridorShapes.Add(oS2LinkArray, Codes.Pave2.Code)

        Dim oS3LinkArray(0 To 5) As Link
        oS3LinkArray(0) = oLinkArray(5)
        oS3LinkArray(1) = oLinkArray(6)
        oS3LinkArray(2) = oLinkArray(17)
        oS3LinkArray(3) = oLinkArray(8)
        oS3LinkArray(4) = oLinkArray(7)
        oS3LinkArray(5) = oLinkArray(13)
        corridorShapes.Add(oS3LinkArray, Codes.Base.Code)

        Dim oS4LinkArray(0 To 5) As Link
        oS4LinkArray(0) = oLinkArray(7)
        oS4LinkArray(1) = oLinkArray(8)
        oS4LinkArray(2) = oLinkArray(18)
        oS4LinkArray(3) = oLinkArray(10)
        oS4LinkArray(4) = oLinkArray(9)
        oS4LinkArray(5) = oLinkArray(14)
        corridorShapes.Add(oS4LinkArray, Codes.SubBase.Code)

        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Inside Lane Width", vInsideLaneWidth)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2509"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If
        oParamDouble = oParamsDouble.Add("Outside Lane Width", vOutsideLaneWidth)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2513"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If
        oParamDouble = oParamsDouble.Add("Inside Lane Slope", dInsideSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2580"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If
        oParamDouble = oParamsDouble.Add("Outside Lane Slope", dOutsideSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2581"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        'to indicate that this SA is using SE but doesn't support AOR calculation
        Utilities.SetSEAORUnsupportedTag(corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamslong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("InsideLaneWidth", dHorzArray(2) - dHorzArray(1)) 'Not "vInsideLaneWidth"
        oParamslong.Add("InsideUseSuperelevation", vInsideUseSuperelevation)
        oParamsDouble.Add("DefaultInsideSlope", vDefaultInsideSlope)
        oParamsDouble.Add("OutsideLaneWidth", dHorzArray(3) - dHorzArray(2)) 'Not "vOutsideLaneWidth"
        oParamslong.Add("OutsideUseSuperelevation", vOutsideUseSuperelevation)
        oParamsDouble.Add("DefaultOutsideSlope", vDefaultOutsideSlope)
        oParamsDouble.Add("InsideAdjustment", vInsideAdjustment)
        oParamsDouble.Add("OutsideAdjustment", vOutsideAdjustment)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubBaseDepth", vSubbaseDepth)

    End Sub

End Class
