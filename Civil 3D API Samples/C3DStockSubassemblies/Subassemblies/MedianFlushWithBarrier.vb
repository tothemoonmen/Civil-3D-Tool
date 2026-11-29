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

Public Class MedianFlushWithBarrier
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: MedianFlushWithBarrier
    '
    '   Description: Inserts surfaces to define a flush median with an optional
    '                New Jersey Barrier. The pavement structure follows the standards
    '                described under Pavement Structure of Paved Sections.
    '
    ' Logical Names: Name                  Type        Optional   Default value    Description
    '                -------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                TargetHA_LeftWidth    Alignment   yes        none             May be used to override the fixed Left Width and tie the left edge-of-median to an offset alignment.
    '                TargetHA_RightWidth   Alignment   yes        none             May be used to override the fixed Right Width and tie the edge-of-median to an offset alignment.
    '
    '    Parameters: Name            Type       Optional    Default Value   Description
    '                -------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                IncludeBarrier  long       yes         True         True to show the New Jersey barrier. False to omit the barrier.
    '                LeftWidth       double     yes         4            Width from the median centerline to the left edge of median.
    '                RightWidth      double     yes         4            Width from the median centerline to the right edge of median.
    '                LeftUseSuperelevation  long yes        1            Specifies to use superelevation slope for the left lane.    Sring (a) No, (b) Yes
    '                LeftDefaultSlope double    yes         -0.02        Specifies default slope of left lane, if superelevation slope is not specified. Numeric, Grade Type -2%
    '                RightUseSuperelevation  long yes       1            Specifies to use superelevation slope for the Right lane.    Sring (a) No, (b) Yes
    '                RightDefaultSlope double    yes        -0.02        Specifies default slope of Right lane, if superelevation slope is not specified. Numeric, Grade Type -2%
    '                Pave1Depth      double     yes         0.083        Thickness of the Pave1 layer (zero to omit).
    '                Pave2Depth      double     yes         0.083        Thickness of the Pave2 layer (zero to omit).
    '                BaseDepth       double     yes         0.333          Thickness of the base layer.
    '                SubbaseDepth    double     yes         1            Thickness of the subbase layer.
    '                DimensionA      double     yes         32(in)       Height of the barrier at the center of median.
    '                DimensionB      double     yes         9(in)        Top width of the barrier.
    '                DimensionC      double     yes         2(in)        Upper slope width of the barrier.
    '                DimensionD      double     yes         5(in)        Lower slope width of the barrier.
    '                DimensionE      double     yes         22(in)       Upper slope height of the barrier.
    '                DimensionF      double     yes         7(in)        Lower slope height of the barrier.


    ' --------------------------------------------------------------------------
    ' Default values for input parameters.

    Private Const IncludeBarrierDefault = Utilities.ITrue
    Private Const LeftWidthDefault = 4.0#
    Private Const RightWidthDefault = 4.0#
    Private Const LeftUseSuperelevation = 1
    Private Const LeftDefaultSlope = -0.02
    Private Const RightUseSuperelevation = 1
    Private Const RightDefaultSlope = -0.02
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.333
    Private Const SubbaseDepthDefault = 1.0#
    Private Const DimensionADefault = 2.66667
    Private Const DimensionBDefault = 0.75
    Private Const DimensionCDefault = 0.16667
    Private Const DimensionDDefault = 0.41667
    Private Const DimensionEDefault = 1.83333
    Private Const DimensionFDefault = 0.58333

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' Add the logical names we use in this script.
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetHA_LeftWidth", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "4690"

        oParamLong = oParamsLong.Add("TargetHA_RightWidth", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "4691"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' Add the input parameters we use in this script.

        oParamsLong.Add("IncludeBarrier", IncludeBarrierDefault)
        oParamsDouble.Add("LeftWidth", LeftWidthDefault)
        oParamsDouble.Add("RightWidth", RightWidthDefault)
        oParamsLong.Add("LeftUseSuperelevation", LeftUseSuperelevation)
        oParamsDouble.Add("LeftDefaultSlope", LeftDefaultSlope)
        oParamsLong.Add("RightUseSuperelevation", RightUseSuperelevation)
        oParamsDouble.Add("RightDefaultSlope", RightDefaultSlope)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)
        oParamsDouble.Add("DimensionA", DimensionADefault)
        oParamsDouble.Add("DimensionB", DimensionBDefault)
        oParamsDouble.Add("DimensionC", DimensionCDefault)
        oParamsDouble.Add("DimensionD", DimensionDDefault)
        oParamsDouble.Add("DimensionE", DimensionEDefault)
        oParamsDouble.Add("DimensionF", DimensionFDefault)
    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' Add the output parameters we use in this script.

        Dim oParam As IParam

        '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$
        oParam = oParamsDouble.Add("Left Slope", LeftDefaultSlope)
        oParam.DisplayName = "4680"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right Slope", RightDefaultSlope)
        oParam.DisplayName = "4681"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' Now fetch a few parameters we're interested in.

        ' On Error Resume Next


        '---------------------------------------------------------
        ' MedianFlushWithBarrier dimensions.

        Dim vIncludeBarrier As Long
        Try
            vIncludeBarrier = oParamsLong.Value("IncludeBarrier")
        Catch
            vIncludeBarrier = IncludeBarrierDefault
        End Try

        Dim vLeftWidth As Double
        Try
            vLeftWidth = oParamsDouble.Value("LeftWidth")
        Catch
            vLeftWidth = LeftWidthDefault
        End Try
        If vLeftWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftWidth", "MedianFlushWithBarrier")
            vLeftWidth = LeftWidthDefault
        End If

        Dim vRightWidth As Double
        Try
            vRightWidth = oParamsDouble.Value("RightWidth")
        Catch
            vRightWidth = RightWidthDefault
        End Try
        If vRightWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightWidth", "MedianFlushWithBarrier")
            vRightWidth = RightWidthDefault
        End If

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

        Dim vShoulderSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vShoulderSlopeDirection = oParamsLong.Value("ShoulderSlopeDirection")
        Catch
            vShoulderSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try
        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "MedianFlushWithBarrier")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try
        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "MedianFlushWithBarrier")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try
        If vBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "MedianFlushWithBarrier")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try
        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "MedianFlushWithBarrier")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        Dim vDimensionA As Double
        Try
            vDimensionA = oParamsDouble.Value("DimensionA")
        Catch
            vDimensionA = DimensionADefault
        End Try
        If vDimensionA < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionA", "MedianFlushWithBarrier")
            vDimensionA = DimensionADefault
        End If

        Dim vDimensionB As Double
        Try
            vDimensionB = oParamsDouble.Value("DimensionB")
        Catch
            vDimensionB = DimensionBDefault
        End Try
        If vDimensionB < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionB", "MedianFlushWithBarrier")
            vDimensionB = DimensionBDefault
        End If

        Dim vDimensionC As Double
        Try
            vDimensionC = oParamsDouble.Value("DimensionC")
        Catch
            vDimensionC = DimensionCDefault
        End Try
        If vDimensionC < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionC", "MedianFlushWithBarrier")
            vDimensionC = DimensionCDefault
        End If

        Dim vDimensionD As Double
        Try
            vDimensionD = oParamsDouble.Value("DimensionD")
        Catch
            vDimensionD = DimensionDDefault
        End Try
        If vDimensionD < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionD", "MedianFlushWithBarrier")
            vDimensionD = DimensionDDefault
        End If

        Dim vDimensionE As Double
        Try
            vDimensionE = oParamsDouble.Value("DimensionE")
        Catch
            vDimensionE = DimensionEDefault
        End Try
        If vDimensionE < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionE", "MedianFlushWithBarrier")
            vDimensionE = DimensionEDefault
        End If

        Dim vDimensionF As Double
        Try
            vDimensionF = oParamsDouble.Value("DimensionF")
        Catch
            vDimensionF = DimensionFDefault
        End Try
        If vDimensionF < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionF", "MedianFlushWithBarrier")
            vDimensionF = DimensionFDefault
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            ' Change units to feet or meters
            Dim dDivisor As Double
            dDivisor = Utilities.GetProjectUnitsDivisor()
            vDimensionA = vDimensionA / dDivisor
            vDimensionB = vDimensionB / dDivisor
            vDimensionC = vDimensionC / dDivisor
            vDimensionD = vDimensionD / dDivisor
            vDimensionE = vDimensionE / dDivisor
            vDimensionF = vDimensionF / dDivisor
        End If

        Dim dLeftSlope As Double, dRightSlope As Double
        dLeftSlope = vLeftDefaultSlope
        dRightSlope = vRightDefaultSlope
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)

        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                If nVersion < 2012 Then
                    If vLeftUseSuperelevation = 1 Then
                        '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$S
                        dLeftSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    ElseIf vLeftUseSuperelevation = 2 Then
                        dLeftSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    End If
                Else
                    If vLeftUseSuperelevation = 1 Then
                        dLeftSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    End If
                End If
            Catch
            End Try

            Try
                If nVersion < 2012 Then
                    If vRightUseSuperelevation = 1 Then
                        dRightSlope = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    ElseIf vRightUseSuperelevation = 2 Then
                        dRightSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    End If
                Else
                    If vRightUseSuperelevation = 1 Then
                        dRightSlope = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    End If
                End If
            Catch
            End Try

        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dLeftSlope = -dLeftSlope
            dRightSlope = -dRightSlope
        End If

        '---------------------------------------------------------
        ' Add the output parameters we use in this script.

        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Left Slope", dLeftSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "4680"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If
        oParamDouble = oParamsDouble.Add("Right Slope", dRightSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "4681"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        '---------------------------------------------------------

        '---------------------------------------------------------
        ' Calculate the current alignment and origin according to the assembly offset
        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)


        '---------------------------------------------------------
        ' In layout mode, use default value.

        If (corridorState.Mode = CorridorMode.Layout) Then
            dLeftSlope = -0.02
            dRightSlope = -0.02
        Else
            '---------------------------------------------------------
            ' Get left width alignment and calculate vLeftWidth.           
            Dim oLeftOffsetTarget As WidthOffsetTarget = Nothing
            Dim oRighteOffsetTarget As WidthOffsetTarget = Nothing
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            Try
                oLeftOffsetTarget = oParamsOffsetTarget.Value("TargetHA_LeftWidth")
            Catch
                oLeftOffsetTarget = Nothing
            End Try
            Try
                oRighteOffsetTarget = oParamsOffsetTarget.Value("TargetHA_RightWidth")
            Catch
                oRighteOffsetTarget = Nothing
            End Try

            Dim dOffsetToThisAlignment As Double
            Dim dTempOffsetToAttachPoint As Double ' An alignment offset to attach point

            '---------------------------------------------------------------
            ' Get distance between the base alignment and the left alignment.
            '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$
            If Not oLeftOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, corridorState.CurrentStation, oLeftOffsetTarget, AlignmentSide.Left, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_LeftWidth", "MedianFlushWithBarrier")
                Else
                    dTempOffsetToAttachPoint = dOffsetToThisAlignment - oOrigin.Offset
                    vLeftWidth = Abs(dTempOffsetToAttachPoint)

                    '---------------------------------------------------------------------
                    ' Judge whether or not the left alignment is left to the base alignment.

                    If dTempOffsetToAttachPoint > 0.0# Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftWidth", "MedianFlushWithBarrier")
                    End If

                End If

            End If

            '---------------------------------------------------------------
            ' Get distance between the base alignment and the right alignment.

            If Not oRighteOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, corridorState.CurrentStation, oRighteOffsetTarget, AlignmentSide.Right, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_RightWidth", "MedianFlushWithBarrier")
                Else
                    dTempOffsetToAttachPoint = dOffsetToThisAlignment - oOrigin.Offset
                    vRightWidth = Abs(dTempOffsetToAttachPoint)

                    '------------------------------------------------------------------------
                    ' Judge whether or not the right alignment is right to the base alignment.

                    If dTempOffsetToAttachPoint < 0.0# Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightWidth", "MedianFlushWithBarrier")
                    End If

                End If

            End If
        End If


        '---------------------------------------------------------
        ' Create the subassembly points.

        'On Error GoTo ErrorHandler

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(0 To 15) As Double
        Dim dVertArray(0 To 15) As Double

        dHorzArray(1) = -vLeftWidth
        dVertArray(1) = vLeftWidth * dLeftSlope
        Dim oPoint1 As Point
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.ETW.Code)

        dHorzArray(2) = 0.0#
        dVertArray(2) = 0.0#
        Dim oPoint2 As Point
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.Crown.Code)

        dHorzArray(3) = vRightWidth
        dVertArray(3) = vRightWidth * dRightSlope
        Dim oPoint3 As Point
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.ETW.Code)

        '-------------------------------------------------------
        ' With Pave1.

        Dim oPoint4 As Point
        dHorzArray(4) = dHorzArray(1)
        dVertArray(4) = dVertArray(1) - vPave1Depth
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")

        Dim oPoint5 As Point
        dHorzArray(5) = dHorzArray(2)
        dVertArray(5) = dVertArray(2) - vPave1Depth
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")

        Dim oPoint6 As Point
        dHorzArray(6) = dHorzArray(3)
        dVertArray(6) = dVertArray(3) - vPave1Depth
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")

        If vPave1Depth > 0.0# Then
            oPoint4.Codes.TryAdd(Codes.ETWPave1.Code)
            oPoint5.Codes.TryAdd(Codes.CrownPave1.Code)
            oPoint6.Codes.TryAdd(Codes.ETWPave1.Code)
        End If

        '-------------------------------------------------------
        ' With Pave2.

        Dim oPoint7 As Point
        dHorzArray(7) = dHorzArray(4)
        dVertArray(7) = dVertArray(4) - vPave2Depth
        oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")

        Dim oPoint8 As Point
        dHorzArray(8) = dHorzArray(5)
        dVertArray(8) = dVertArray(5) - vPave2Depth
        oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")

        Dim oPoint9 As Point
        dHorzArray(9) = dHorzArray(6)
        dVertArray(9) = dVertArray(6) - vPave2Depth
        oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), "")

        If vPave2Depth > 0.0# Then
            oPoint7.Codes.TryAdd(Codes.ETWPave2.Code)
            oPoint8.Codes.TryAdd(Codes.CrownPave2.Code)
            oPoint9.Codes.TryAdd(Codes.ETWPave2.Code)
        End If


        dHorzArray(10) = dHorzArray(7)
        dVertArray(10) = dVertArray(7) - vBaseDepth
        Dim oPoint10 As Point
        oPoint10 = corridorPoints.Add(dHorzArray(10), dVertArray(10), Codes.ETWBase.Code)

        dHorzArray(11) = dHorzArray(8)
        dVertArray(11) = dVertArray(8) - vBaseDepth
        Dim oPoint11 As Point
        oPoint11 = corridorPoints.Add(dHorzArray(11), dVertArray(11), Codes.CrownBase.Code)

        dHorzArray(12) = dHorzArray(9)
        dVertArray(12) = dVertArray(9) - vBaseDepth
        Dim oPoint12 As Point
        oPoint12 = corridorPoints.Add(dHorzArray(12), dVertArray(12), Codes.ETWBase.Code)

        dHorzArray(13) = dHorzArray(10)
        dVertArray(13) = dVertArray(10) - vSubbaseDepth
        Dim oPoint13 As Point
        oPoint13 = corridorPoints.Add(dHorzArray(13), dVertArray(13), Codes.ETWSub.Code)

        dHorzArray(14) = dHorzArray(11)
        dVertArray(14) = dVertArray(11) - vSubbaseDepth
        Dim oPoint14 As Point
        oPoint14 = corridorPoints.Add(dHorzArray(14), dVertArray(14), Codes.CrownSub.Code)

        dHorzArray(15) = dHorzArray(12)
        dVertArray(15) = dVertArray(12) - vSubbaseDepth
        Dim oPoint15 As Point
        oPoint15 = corridorPoints.Add(dHorzArray(15), dVertArray(15), Codes.ETWSub.Code)

        '---------------------------------------------------------
        ' Create the subassembly links.

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oPointArray(1) As Point
        Dim oLinkArray1(0 To 6) As Link
        Dim oLinkArray2(0 To 6) As Link
        Dim oLinkArray3(0 To 6) As Link
        Dim oLinkArray4(0 To 6) As Link


        '-------------------------------------------------------
        ' Link array 1. With Pave1.

        If vPave1Depth > 0.0# Then
            oPointArray(0) = oPoint1
            oPointArray(1) = oPoint2
            oLinkArray1(1) = oCorridorLinks.Add(oPointArray, Codes.Top.Code) 'L1
            oLinkArray1(1).Codes.TryAdd(Codes.Pave.Code)


            oPointArray(0) = oPoint2
            oPointArray(1) = oPoint3
            oLinkArray1(2) = oCorridorLinks.Add(oPointArray, Codes.Top.Code) 'L2
            oLinkArray1(2).Codes.TryAdd(Codes.Pave.Code)

            oPointArray(0) = oPoint3
            oPointArray(1) = oPoint6
            oLinkArray1(3) = oCorridorLinks.Add(oPointArray, "")

            oPointArray(0) = oPoint6
            oPointArray(1) = oPoint5
            oLinkArray1(4) = oCorridorLinks.Add(oPointArray, Codes.Pave1.Code) 'L4

            oPointArray(0) = oPoint5
            oPointArray(1) = oPoint4
            oLinkArray1(5) = oCorridorLinks.Add(oPointArray, Codes.Pave1.Code) 'L3

            oPointArray(0) = oPoint4
            oPointArray(1) = oPoint1
            oLinkArray1(6) = oCorridorLinks.Add(oPointArray, "")
        End If


        '-------------------------------------------------------
        ' Link array 2. With Pave2.

        If vPave2Depth > 0.0# Then
            oPointArray(0) = oPoint4
            oPointArray(1) = oPoint5
            oLinkArray2(1) = oCorridorLinks.Add(oPointArray, "") 'L3

            oPointArray(0) = oPoint5
            oPointArray(1) = oPoint6
            oLinkArray2(2) = oCorridorLinks.Add(oPointArray, "") 'L4

            If vPave1Depth = 0.0# Then
                oLinkArray2(1).Codes.TryAdd(Codes.Top.Code)
                oLinkArray2(1).Codes.TryAdd(Codes.Pave.Code)
                oLinkArray2(2).Codes.TryAdd(Codes.Top.Code)
                oLinkArray2(2).Codes.TryAdd(Codes.Pave.Code)
            Else
                oLinkArray2(1).Codes.TryAdd(Codes.Pave1.Code)
                oLinkArray2(2).Codes.TryAdd(Codes.Pave1.Code)
            End If

            oPointArray(0) = oPoint6
            oPointArray(1) = oPoint9
            oLinkArray2(3) = oCorridorLinks.Add(oPointArray, "")

            oPointArray(0) = oPoint9
            oPointArray(1) = oPoint8
            oLinkArray2(4) = oCorridorLinks.Add(oPointArray, Codes.Pave2.Code) 'L6

            oPointArray(0) = oPoint8
            oPointArray(1) = oPoint7
            oLinkArray2(5) = oCorridorLinks.Add(oPointArray, Codes.Pave2.Code) 'L5

            oPointArray(0) = oPoint7
            oPointArray(1) = oPoint4
            oLinkArray2(6) = oCorridorLinks.Add(oPointArray, "")
        End If

        '-------------------------------------------------------
        ' Link array 3.

        oPointArray(0) = oPoint7
        oPointArray(1) = oPoint8
        oLinkArray3(1) = oCorridorLinks.Add(oPointArray, "") 'L5

        oPointArray(0) = oPoint8
        oPointArray(1) = oPoint9
        oLinkArray3(2) = oCorridorLinks.Add(oPointArray, "") 'L6

        If vPave1Depth = 0.0# And vPave2Depth = 0.0# Then
            oLinkArray3(1).Codes.TryAdd(Codes.Top.Code)
            oLinkArray3(1).Codes.TryAdd(Codes.Pave.Code)
            oLinkArray3(2).Codes.TryAdd(Codes.Top.Code)
            oLinkArray3(2).Codes.TryAdd(Codes.Pave.Code)
        ElseIf vPave1Depth > 0.0# And vPave2Depth = 0.0# Then
            oLinkArray3(1).Codes.TryAdd(Codes.Pave1.Code)
            oLinkArray3(2).Codes.TryAdd(Codes.Pave1.Code)
        Else
            oLinkArray3(1).Codes.TryAdd(Codes.Pave2.Code)
            oLinkArray3(2).Codes.TryAdd(Codes.Pave2.Code)
        End If

        oPointArray(0) = oPoint9
        oPointArray(1) = oPoint12
        oLinkArray3(3) = oCorridorLinks.Add(oPointArray, "")

        oPointArray(0) = oPoint12
        oPointArray(1) = oPoint11
        oLinkArray3(4) = oCorridorLinks.Add(oPointArray, Codes.Base.Code) 'L8

        oPointArray(0) = oPoint11
        oPointArray(1) = oPoint10
        oLinkArray3(5) = oCorridorLinks.Add(oPointArray, Codes.Base.Code) 'L7

        oPointArray(0) = oPoint10
        oPointArray(1) = oPoint7
        oLinkArray3(6) = oCorridorLinks.Add(oPointArray, "")

        '-------------------------------------------------------
        ' Link array 4.

        oPointArray(0) = oPoint10
        oPointArray(1) = oPoint11
        oLinkArray4(1) = oCorridorLinks.Add(oPointArray, Codes.Base.Code) 'L7

        oPointArray(0) = oPoint11
        oPointArray(1) = oPoint12
        oLinkArray4(2) = oCorridorLinks.Add(oPointArray, Codes.Base.Code) 'L8

        oPointArray(0) = oPoint12
        oPointArray(1) = oPoint15
        oLinkArray4(3) = oCorridorLinks.Add(oPointArray, "")

        oPointArray(0) = oPoint15
        oPointArray(1) = oPoint14
        oLinkArray4(4) = oCorridorLinks.Add(oPointArray, Codes.SubBase.Code) 'L10
        oLinkArray4(4).Codes.TryAdd(Codes.Datum.Code)


        oPointArray(0) = oPoint14
        oPointArray(1) = oPoint13
        oLinkArray4(5) = oCorridorLinks.Add(oPointArray, Codes.SubBase.Code) 'L9
        oLinkArray4(5).Codes.TryAdd(Codes.Datum.Code)

        oPointArray(0) = oPoint13
        oPointArray(1) = oPoint10
        oLinkArray4(6) = oCorridorLinks.Add(oPointArray, "")

        '---------------------------------------------------------
        ' Create the subassembly shapes.

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oAddLinkArray1(6) As Link
        Dim oAddLinkArray2(6) As Link
        Dim oAddLinkArray3(6) As Link
        Dim oAddLinkArray4(6) As Link

        Dim i As Integer

        '---------------------------------------------------------
        ' With Pave1.

        If vPave1Depth > 0.0# Then
            For i = 0 To 5
                oAddLinkArray1(i) = oLinkArray1(i + 1)
            Next
            corridorShapes.Add(oAddLinkArray1, Codes.Pave1.Code)
        End If

        '---------------------------------------------------------
        ' With Pave2.

        If vPave2Depth > 0.0# Then
            For i = 0 To 5
                oAddLinkArray2(i) = oLinkArray2(i + 1)
            Next
            corridorShapes.Add(oAddLinkArray2, Codes.Pave2.Code)
        End If


        For i = 0 To 5
            oAddLinkArray3(i) = oLinkArray3(i + 1)
            oAddLinkArray4(i) = oLinkArray4(i + 1)
        Next

        corridorShapes.Add(oAddLinkArray3, Codes.Base.Code)
        corridorShapes.Add(oAddLinkArray4, Codes.SubBase.Code)

        '--------------------------------------------------------
        ' Add barriers.

        If vIncludeBarrier = Utilities.ITrue Then

            Dim dBHorzArray(0 To 8) As Double
            Dim dBVertArray(0 To 8) As Double
            Dim oBPointArray(0 To 8) As Point

            If dLeftSlope = -dRightSlope Then

                '-----------------------------------------------------------------------------------------------------------
                ' Barrier point. If the median is in superelevation with a single constant slople accross the entire median.
                ' the top of the barrier is slanted to match the median slope. The barrier height is held constant at the
                ' certerline of the barrier.

                dBHorzArray(1) = dHorzArray(2) - vDimensionB / 2 * Cos(Atan(dLeftSlope))
                dBVertArray(1) = dVertArray(2) + vDimensionA + vDimensionB / 2 * Sin((Atan(dLeftSlope)))
                oBPointArray(1) = corridorPoints.Add(dBHorzArray(1), dBVertArray(1), Codes.Barrier.Code)

                dBHorzArray(2) = dHorzArray(2) + vDimensionB / 2 * Cos(Atan(Abs(dLeftSlope)))
                dBVertArray(2) = dVertArray(2) + vDimensionA - vDimensionB / 2 * Sin((Atan(dLeftSlope)))
                oBPointArray(2) = corridorPoints.Add(dBHorzArray(2), dBVertArray(2), Codes.Barrier.Code)

                dBHorzArray(3) = dBHorzArray(1) - vDimensionC * Cos(Atan(dLeftSlope))
                dBVertArray(3) = dBVertArray(1) - vDimensionE * Cos((Atan(dLeftSlope)))
                oBPointArray(3) = corridorPoints.Add(dBHorzArray(3), dBVertArray(3), Codes.Barrier.Code)

                dBHorzArray(4) = dBHorzArray(2) + vDimensionC * Cos(Atan(dLeftSlope))
                dBVertArray(4) = dBVertArray(2) - vDimensionE * Cos((Atan(dLeftSlope)))
                oBPointArray(4) = corridorPoints.Add(dBHorzArray(4), dBVertArray(4), Codes.Barrier.Code)

                dBHorzArray(5) = dBHorzArray(3) - vDimensionD * Cos(Atan(dLeftSlope))
                dBVertArray(5) = dBVertArray(3) - vDimensionF * Cos((Atan(dLeftSlope)))
                oBPointArray(5) = corridorPoints.Add(dBHorzArray(5), dBVertArray(5), Codes.Barrier.Code)

                dBHorzArray(6) = dBHorzArray(4) + vDimensionD * Cos(Atan(dLeftSlope))
                dBVertArray(6) = dBVertArray(4) - vDimensionF * Cos((Atan(dLeftSlope)))
                oBPointArray(6) = corridorPoints.Add(dBHorzArray(6), dBVertArray(6), Codes.Barrier.Code)

                dBHorzArray(7) = dHorzArray(2) - (vDimensionB / 2 + vDimensionC + vDimensionD) * Cos(Atan(dLeftSlope))
                dBVertArray(7) = dVertArray(2) + (vDimensionB / 2 + vDimensionC + vDimensionD) * Sin(Atan(dLeftSlope))
                oBPointArray(7) = corridorPoints.Add(dBHorzArray(7), dBVertArray(7), Codes.Barrier.Code)

                dBHorzArray(8) = dHorzArray(2) + (vDimensionB / 2 + vDimensionC + vDimensionD) * Cos(Atan(dLeftSlope))
                dBVertArray(8) = dVertArray(2) - (vDimensionB / 2 + vDimensionC + vDimensionD) * Sin(Atan(dLeftSlope))
                oBPointArray(8) = corridorPoints.Add(dBHorzArray(8), dBVertArray(8), Codes.Barrier.Code)
            Else

                '-----------------------------------------------------------------------------------------------------------
                ' Barrier point. Otherwise the top of the barrier remains horizontal. The barrier height is held constant at the
                ' certerline of the barrier.

                dBHorzArray(1) = dHorzArray(2) - vDimensionB / 2
                dBVertArray(1) = dVertArray(2) + vDimensionA
                oBPointArray(1) = corridorPoints.Add(dBHorzArray(1), dBVertArray(1), Codes.Barrier.Code)

                dBHorzArray(2) = -dBHorzArray(1)
                dBVertArray(2) = dBVertArray(1)
                oBPointArray(2) = corridorPoints.Add(dBHorzArray(2), dBVertArray(2), Codes.Barrier.Code)

                dBHorzArray(3) = dBHorzArray(1) - vDimensionC
                dBVertArray(3) = dBVertArray(1) - vDimensionE
                oBPointArray(3) = corridorPoints.Add(dBHorzArray(3), dBVertArray(3), Codes.Barrier.Code)

                dBHorzArray(4) = -dBHorzArray(3)
                dBVertArray(4) = dBVertArray(3)
                oBPointArray(4) = corridorPoints.Add(dBHorzArray(4), dBVertArray(4), Codes.Barrier.Code)

                dBHorzArray(5) = dBHorzArray(3) - vDimensionD
                dBVertArray(5) = dBVertArray(3) - vDimensionF
                oBPointArray(5) = corridorPoints.Add(dBHorzArray(5), dBVertArray(5), Codes.Barrier.Code)

                dBHorzArray(6) = -dBHorzArray(5)
                dBVertArray(6) = dBVertArray(5)
                oBPointArray(6) = corridorPoints.Add(dBHorzArray(6), dBVertArray(6), Codes.Barrier.Code)

                dBHorzArray(7) = dBHorzArray(5)
                dBVertArray(7) = dVertArray(2) + (vDimensionB / 2 + vDimensionC + vDimensionD) * dLeftSlope
                oBPointArray(7) = corridorPoints.Add(dBHorzArray(7), dBVertArray(7), Codes.Barrier.Code)

                dBHorzArray(8) = dBHorzArray(6)
                dBVertArray(8) = dVertArray(2) + (vDimensionB / 2 + vDimensionC + vDimensionD) * dRightSlope
                oBPointArray(8) = corridorPoints.Add(dBHorzArray(8), dBVertArray(8), Codes.Barrier.Code)
            End If

            '-------------------------------------------------------------------------------
            ' Barrier links.

            Dim oBLinkArray(0 To 8) As Link

            oPointArray(0) = oBPointArray(1)
            oPointArray(1) = oBPointArray(2)
            oBLinkArray(0) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oBPointArray(2)
            oPointArray(1) = oBPointArray(4)
            oBLinkArray(1) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oBPointArray(4)
            oPointArray(1) = oBPointArray(6)
            oBLinkArray(2) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oBPointArray(6)
            oPointArray(1) = oBPointArray(8)
            oBLinkArray(3) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oBPointArray(8)
            oPointArray(1) = oPoint2
            oBLinkArray(4) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oPoint2
            oPointArray(1) = oBPointArray(7)
            oBLinkArray(5) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oBPointArray(7)
            oPointArray(1) = oBPointArray(5)
            oBLinkArray(6) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oBPointArray(5)
            oPointArray(1) = oBPointArray(3)
            oBLinkArray(7) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            oPointArray(0) = oBPointArray(3)
            oPointArray(1) = oBPointArray(1)
            oBLinkArray(8) = oCorridorLinks.Add(oPointArray, Codes.Barrier.Code)

            '-------------------------------------------------------------------------------
            ' Barrier shape.
            corridorShapes.Add(oBLinkArray, Codes.Barrier.Code)

        End If

        If vLeftUseSuperelevation = 0 And vRightUseSuperelevation = 0 Then
            'to indicate that this SA supports AOR calculation when not using SE
            Utilities.ClearSEAORUnsupportedTag(corridorState)
        Else
            'to indicate that this SA does not support AOR calculation when using SE
            Utilities.SetSEAORUnsupportedTag(corridorState)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("IncludeBarrier", vIncludeBarrier)
        oParamsDouble.Add("LeftWidth", vLeftWidth)
        oParamsDouble.Add("RightWidth", vRightWidth)
        oParamsLong.Add("LeftUseSuperelevation", vLeftUseSuperelevation)
        oParamsDouble.Add("LeftDefaultSlope", vLeftDefaultSlope)
        oParamsLong.Add("RightUseSuperelevation", vRightUseSuperelevation)
        oParamsDouble.Add("RightDefaultSlope", vRightDefaultSlope)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            ' Change units to inch or millimeter
            Dim dDivisor As Double
            dDivisor = Utilities.GetProjectUnitsDivisor()
            vDimensionA = vDimensionA * dDivisor
            vDimensionB = vDimensionB * dDivisor
            vDimensionC = vDimensionC * dDivisor
            vDimensionD = vDimensionD * dDivisor
            vDimensionE = vDimensionE * dDivisor
            vDimensionF = vDimensionF * dDivisor
        End If
        oParamsDouble.Add("DimensionA", vDimensionA)
        oParamsDouble.Add("DimensionB", vDimensionB)
        oParamsDouble.Add("DimensionC", vDimensionC)
        oParamsDouble.Add("DimensionD", vDimensionD)
        oParamsDouble.Add("DimensionE", vDimensionE)
        oParamsDouble.Add("DimensionF", vDimensionF)

    End Sub

End Class
