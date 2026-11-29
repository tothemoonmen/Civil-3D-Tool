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


Public Class LaneOutsideSuperMultiLayer
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LaneOutsideSuperMultiLayer
    '
    '    Description:    This subassembly is similar to the regular lane outside 
    'super in terms of behavior.  There are additional layers within this subassembly 
    'as well the bottom layer does not follow the same slope as the finished grade. 



    'Logical Names: Name                    Type            Optional    Default value       Description
    '                -----------------------------------------------------------------------------------
    '               Width                   Alignment       Yes         none                May be used to override the fixed lane width and tie the edge of lane to an offset alignment


    '   Parameters: Name            Type    Optional    Default Value   Description
    '                ---------------------------------------------------------------


    '               Side               Long    no          k_iRight        Right=0, Left=1
    '               CrownPointOnInside Long    no          g_iFalse         Yes= 1,No =0Specifies that inside edge of travelway to be coded as Crown
    '               Width              Double  no          12.0
    '               DefaultSlope       Double  no          -0.02           default inside slope value if superelevation not defined
    '               Pave1Depth         Double  no          0.083           zero to omit this layer
    '               Pave2Depth         Double  no          0.083           zero to omit this layer
    '               Pave3Depth         Double  no          0.083           zero to omit this layer
    '               Base1Depth         Double  no          0.333
    '               Base2Depth         Double  no          0.333
    '               Base3Depth         Double  no          0.333
    '               Subbase1Depth      Double  no          1.0
    '               Subbase2Depth      Double  no          1.0
    '               Subbase3InnerDepth Double  no          1.0
    '               Subbase3OuterDepth Double  no          1.0
    '               InsertionPoint  long     yes        kCrown           Specifies insertion point of the lane either at (a) Crown or (b) Edge of Travel Way
    'Default values

    Private Enum InsertionPoint
        kCrown = 0
        kEdgeOfTravelWay = 1
    End Enum
    Private Const SideDefault = Utilities.Right
    Private Const InsertionPointDefault = InsertionPoint.kCrown
    Private Const CrownPtOnInside = Utilities.IFalse
    Private Const WidthDefault = 12.0#
    Private Const DefaultSlopeDefault = -0.02
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const Pave3DepthDefault = 0.083
    Private Const Base1DepthDefault = 0.333
    Private Const Base2DepthDefault = 0.333
    Private Const Base3DepthDefault = 0.333
    Private Const Subbase1DepthDefault = 1.0#
    Private Const Subbase2DepthDefault = 1.0#
    Private Const Subbase3InnerDepthDefault = 1.0#
    Private Const Subbase3OuterDepthDefault = 1.0#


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

        oParamLong = oParamslong.Add("Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10790"

        oParamLong = oParamslong.Add("Outside Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "10791"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler ''

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong
        ' Add the input parameters we use in this script

        oParamslong.Add(Utilities.Side, SideDefault)

        oParamsDouble.Add("Width", WidthDefault)
        oParamslong.Add("InsertionPoint", InsertionPointDefault)
        oParamsDouble.Add("DefaultSlope", DefaultSlopeDefault)

        ' 0 - default by side
        oParamslong.Add("SuperelevationSlope", 0)

        oParamslong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("Pave3Depth", Pave3DepthDefault)
        oParamsDouble.Add("Base1Depth", Base1DepthDefault)
        oParamsDouble.Add("Base2Depth", Base2DepthDefault)
        oParamsDouble.Add("Base3Depth", Base3DepthDefault)
        oParamsDouble.Add("Subbase1Depth", Subbase1DepthDefault)
        oParamsDouble.Add("Subbase2Depth", Subbase2DepthDefault)
        oParamsDouble.Add("Subbase3InnerDepth", Subbase3InnerDepthDefault)
        oParamsDouble.Add("Subbase3OuterDepth", Subbase3OuterDepthDefault)
        oParamslong.Add("CrownPointonInside", CrownPtOnInside)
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
        Dim oParam As IParam
        oParam = oParamsDouble.Add("Lane Width", WidthDefault)
        oParam.DisplayName = "10741"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Lane Slope", DefaultSlopeDefault)
        oParam.DisplayName = "10780"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the SideSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong
        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next
        '---------------------------------------------------------
        ' Insertion Ponit
        Dim vInsertionPoint As Long
        Try
            vInsertionPoint = oParamslong.Value("InsertionPoint")
        Catch
            vInsertionPoint = InsertionPointDefault
        End Try

        Dim vCrownPtOnInside As Long
        Try
            vCrownPtOnInside = oParamslong.Value("CrownPointonInside")
        Catch
            vCrownPtOnInside = CrownPtOnInside
        End Try

        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try


        Dim vDefaultSlope As Double
        Try
            vDefaultSlope = oParamsDouble.Value("DefaultSlope")
        Catch
            vDefaultSlope = DefaultSlopeDefault
        End Try


        ' 0 - default by side
        Dim vSuperelevationSlope As Long = 0
        Try
            vSuperelevationSlope = oParamslong.Value("SuperelevationSlope")
        Catch
            vSuperelevationSlope = 0
        End Try


        Dim vSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vSlopeDirection = oParamslong.Value("SlopeDirection")
        Catch
            vSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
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

        Dim vPave3Depth As Double
        Try
            vPave3Depth = oParamsDouble.Value("Pave3Depth")
        Catch
            vPave3Depth = Pave3DepthDefault
        End Try

        Dim vBase1Depth As Double
        Try
            vBase1Depth = oParamsDouble.Value("Base1Depth")
        Catch
            vBase1Depth = Base1DepthDefault
        End Try

        Dim vBase2Depth As Double
        Try
            vBase2Depth = oParamsDouble.Value("Base2Depth")
        Catch
            vBase2Depth = Base2DepthDefault
        End Try

        Dim vBase3Depth As Double
        Try
            vBase3Depth = oParamsDouble.Value("Base3Depth")
        Catch
            vBase3Depth = Base3DepthDefault
        End Try

        Dim vSubbase1Depth As Double
        Try
            vSubbase1Depth = oParamsDouble.Value("Subbase1Depth")
        Catch
            vSubbase1Depth = Subbase1DepthDefault
        End Try

        Dim vSubbase2Depth As Double
        Try
            vSubbase2Depth = oParamsDouble.Value("Subbase2Depth")
        Catch
            vSubbase2Depth = Subbase2DepthDefault
        End Try

        Dim vSubbase3InnerDepth As Double
        Try
            vSubbase3InnerDepth = oParamsDouble.Value("Subbase3InnerDepth")
        Catch
            vSubbase3InnerDepth = Subbase3InnerDepthDefault
        End Try

        Dim vSubbase3OuterDepth As Double
        Try
            vSubbase3OuterDepth = oParamsDouble.Value("Subbase3OuterDepth")
        Catch
            vSubbase3OuterDepth = Subbase3OuterDepthDefault
        End Try




        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert %slope to tangent value
            vDefaultSlope = vDefaultSlope / 100
        End If


        '------------------------------------------------------------------------
        'Check user input

        If vWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Width", "LaneOutsideSuperMultiLayer")
            vWidth = WidthDefault
        End If

        If vPave1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "LaneOutsideSuperMultiLayer")
            vPave1Depth = Pave1DepthDefault
        End If

        If vPave2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "LaneOutsideSuperMultiLayer")
            vPave2Depth = Pave2DepthDefault
        End If

        If vPave3Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave3Depth", "LaneOutsideSuperMultiLayer")
            vPave3Depth = Pave2DepthDefault
        End If

        If vBase1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Base1Depth", "LaneOutsideSuperMultiLayer")
            vBase1Depth = Base1DepthDefault
        End If

        If vBase2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Base2Depth", "LaneOutsideSuperMultiLayer")
            vBase2Depth = Base2DepthDefault
        End If

        If vBase3Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Base3Depth", "LaneOutsideSuperMultiLayer")
            vBase3Depth = Base1DepthDefault
        End If

        If vSubbase1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase1Depth", "LaneOutsideSuperMultiLayer")
            vSubbase1Depth = Subbase1DepthDefault
        End If

        If vSubbase2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase2Depth", "LaneOutsideSuperMultiLayer")
            vSubbase2Depth = Subbase2DepthDefault
        End If

        If vSubbase3InnerDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase3InnerDepth", "LaneOutsideSuperMultiLayer")
            vSubbase3InnerDepth = Subbase3InnerDepthDefault
        End If

        If vSubbase3OuterDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase3OuterDepth", "LaneOutsideSuperMultiLayer")
            vSubbase3OuterDepth = Subbase3OuterDepthDefault
        End If

        ''user input check finished
        ''------------------------------------------------------------------------

        'Dim oParam As IParam
        Dim bNumericWidth As Boolean
        bNumericWidth = True

        Dim offsetTarget As WidthOffsetTarget 'width or offset target
        offsetTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        If (corridorState.Mode <> CorridorMode.Layout) Then

            '---------------------------------------------------------
            ' Get alignment we're currently working from           

            Try
                offsetTarget = oParamsOffsetTarget.Value("Width")
                bNumericWidth = False
            Catch
            End Try
        End If


        '---------------------------------------------------------
        ' flip about Y-axis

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




        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        Dim dSlope As Double

        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        If (corridorState.Mode <> CorridorMode.Layout) Then

            '---------------------------------------------------------
            ' try to compute the distance from the current station on the current alignment

            If Not bNumericWidth Then

                Dim dTempOffset As Double
                ' change corridorState.CurrentAlignment --> oAlignment
                ' change corridorState.CurrentStation   --> oOrigin.Station
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                                       oOrigin.Station, _
                                                                       offsetTarget, _
                                                                       Utilities.GetSide(vSide), _
                                                                       dTempOffset, _
                                                                       dXOnTarget, _
                                                                       dYOnTarget) Then
                    If ((dTempOffset > oOrigin.Offset) And (vSide = Utilities.Left)) Or _
                            ((dTempOffset < oOrigin.Offset) And (vSide = Utilities.Right)) Then

                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Width alignment", "LaneOutsideSuperMultiLayer")
                        Exit Sub
                    ElseIf (dTempOffset = oOrigin.Offset) Then
                        Exit Sub
                    Else
                        vWidth = Abs(dTempOffset - oOrigin.Offset)
                    End If
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Width", "LaneOutsideSuperMultiLayer")
                    'leave the current value
                End If
            End If


            'to get the current alignment superelevation slope value, or default value if not define
            ' 0 - default by side; 1 - Left Outside Lane; 2 - Right Outside Lane
            'Dim dSlope As Double
            dSlope = vDefaultSlope

            If (vSuperelevationSlope = 1) Then
                Try
                    oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                    dSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                    slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                    slopeForAOR = dSlope
                    supportAOR = True
                Catch
                End Try
            ElseIf (vSuperelevationSlope = 2) Then
                Try
                    oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                    dSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                    slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                    slopeForAOR = dSlope
                    supportAOR = True
                Catch
                End Try
            End If

        Else
            dSlope = vDefaultSlope
        End If

        If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dSlope = -dSlope
        End If

        ' -------------------------------------------------------------------------------
        ' see if a profile was given for the Outside Elevation

        Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
        elevationTarget = Nothing
        Dim dOutsideElevation As Double

        If corridorState.Mode <> CorridorMode.Layout Then
            '*********************************************************
            'On Error Resume Next
            'Err.Clear()
            Try
                elevationTarget = oParamsElevationTarget.Value("Outside Elevation")
            Catch
                elevationTarget = Nothing
            End Try

            'get elevation on elevationTarget
            If Not elevationTarget Is Nothing Then
                Try
                    dOutsideElevation = elevationTarget.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    dSlope = (dOutsideElevation - oOrigin.Elevation) / vWidth
                    supportAOR = False
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Elevation", "LaneOutsideSuperMultiLayer")
                End Try
            End If
        End If

        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Lane Width", vWidth)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "10741"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If

        oParamDouble = oParamsDouble.Add("Lane Slope", dSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "10780"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If


        '*********************************************************
        'On Error GoTo ErrorHandler
        '---------------------------------------------------------------------
        'to compute all points' coordinate

        Dim dPointOffsetHorizontalArray(0 To 20) As Double
        Dim dPointOffsetVerticalArray(0 To 20) As Double

        ' vertical link points have to be offset to provide a 0.001 separation between finish and subbase

        Dim vTotalDepth As Double, vLayerDepth As Double
        Dim vOffsetForVerticalFace As Double, vLayerOffsetForVertical As Double

        vTotalDepth = vPave1Depth + vPave2Depth + vPave3Depth + vBase1Depth + vBase2Depth + vBase3Depth + vSubbase1Depth + vSubbase2Depth + vSubbase3InnerDepth
        vOffsetForVerticalFace = 0

        'from 1 to 20 corresponding to P1 to P20
        dPointOffsetHorizontalArray(1) = oOrigin.Offset - oOrigin.Offset
        dPointOffsetVerticalArray(1) = oOrigin.Elevation - oOrigin.Elevation

        dPointOffsetHorizontalArray(2) = dFlip * vWidth
        dPointOffsetVerticalArray(2) = vWidth * dSlope

        'vPave1Depth
        vLayerDepth = vTotalDepth - vPave1Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dPointOffsetHorizontalArray(3) = dPointOffsetHorizontalArray(1) + dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(3) = dPointOffsetVerticalArray(1) - vPave1Depth

        dPointOffsetHorizontalArray(4) = dPointOffsetHorizontalArray(2) - dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(4) = dPointOffsetVerticalArray(2) - vPave1Depth

        'vPave2Depth
        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dPointOffsetHorizontalArray(5) = dPointOffsetHorizontalArray(1) + dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(5) = dPointOffsetVerticalArray(3) - vPave2Depth

        dPointOffsetHorizontalArray(6) = dPointOffsetHorizontalArray(2) - dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(6) = dPointOffsetVerticalArray(4) - vPave2Depth

        'vPave3Depth
        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth - vPave3Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dPointOffsetHorizontalArray(7) = dPointOffsetHorizontalArray(1) + dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(7) = dPointOffsetVerticalArray(5) - vPave3Depth

        dPointOffsetHorizontalArray(8) = dPointOffsetHorizontalArray(2) - dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(8) = dPointOffsetVerticalArray(6) - vPave3Depth

        'vBase1Depth
        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth - vPave3Depth - vBase1Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dPointOffsetHorizontalArray(9) = dPointOffsetHorizontalArray(1) + dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(9) = dPointOffsetVerticalArray(7) - vBase1Depth

        dPointOffsetHorizontalArray(10) = dPointOffsetHorizontalArray(2) - dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(10) = dPointOffsetVerticalArray(8) - vBase1Depth

        'vBase2Depth
        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth - vPave3Depth - vBase1Depth - vBase2Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dPointOffsetHorizontalArray(11) = dPointOffsetHorizontalArray(1) + dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(11) = dPointOffsetVerticalArray(9) - vBase2Depth

        dPointOffsetHorizontalArray(12) = dPointOffsetHorizontalArray(2) - dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(12) = dPointOffsetVerticalArray(10) - vBase2Depth

        'vBase3Depth
        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth - vPave3Depth - vBase1Depth - vBase2Depth - vBase3Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dPointOffsetHorizontalArray(13) = dPointOffsetHorizontalArray(1) + dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(13) = dPointOffsetVerticalArray(11) - vBase3Depth

        dPointOffsetHorizontalArray(14) = dPointOffsetHorizontalArray(2) - dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(14) = dPointOffsetVerticalArray(12) - vBase3Depth

        'vSubbase1Depth
        dPointOffsetHorizontalArray(15) = dPointOffsetHorizontalArray(13) + dFlip * vOffsetForVerticalFace
        dPointOffsetVerticalArray(15) = dPointOffsetVerticalArray(13) - vSubbase1Depth

        dPointOffsetHorizontalArray(16) = dPointOffsetHorizontalArray(14) - dFlip * vOffsetForVerticalFace
        dPointOffsetVerticalArray(16) = dPointOffsetVerticalArray(14) - vSubbase1Depth

        'vSubbase2Depth
        dPointOffsetHorizontalArray(17) = dPointOffsetHorizontalArray(13) + dFlip * vOffsetForVerticalFace
        dPointOffsetVerticalArray(17) = dPointOffsetVerticalArray(15) - vSubbase2Depth

        dPointOffsetHorizontalArray(18) = dPointOffsetHorizontalArray(14) - dFlip * vOffsetForVerticalFace
        dPointOffsetVerticalArray(18) = dPointOffsetVerticalArray(16) - vSubbase2Depth

        'vSubbase3Depth
        dPointOffsetHorizontalArray(19) = dPointOffsetHorizontalArray(13) + dFlip * vOffsetForVerticalFace
        dPointOffsetVerticalArray(19) = dPointOffsetVerticalArray(17) - vSubbase3InnerDepth

        dPointOffsetHorizontalArray(20) = dPointOffsetHorizontalArray(14) - dFlip * vOffsetForVerticalFace
        dPointOffsetVerticalArray(20) = dPointOffsetVerticalArray(18) - vSubbase3OuterDepth

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '-------------------------------------------------------------------------------
        'declare arrays to hold all points, links, shapes

        Dim oCorridorPointArray(0 To 20) As Point
        Dim oCorridorLinkArray(0 To 28) As Link
        Dim oCorridorShapeArray(0 To 9) As Autodesk.Civil.DatabaseServices.Shape

        '-------------------------------------------------------------------------------

        oCorridorPointArray(1) = corridorPoints.Add(dPointOffsetHorizontalArray(1), dPointOffsetVerticalArray(1), "")
        oCorridorPointArray(2) = corridorPoints.Add(dPointOffsetHorizontalArray(2), dPointOffsetVerticalArray(2), "")
        If vCrownPtOnInside = Utilities.ITrue Then
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(1).Codes.TryAdd(Codes.ETW.Code)
                oCorridorPointArray(1).Codes.TryAdd(Codes.Crown.Code)
                oCorridorPointArray(2).Codes.TryAdd(Codes.Lane.Code)
            Else
                oCorridorPointArray(1).Codes.TryAdd(Codes.Lane.Code)
                oCorridorPointArray(2).Codes.TryAdd(Codes.ETW.Code)
                oCorridorPointArray(2).Codes.TryAdd(Codes.Crown.Code)
            End If
        Else
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(1).Codes.TryAdd(Codes.ETW.Code)
                oCorridorPointArray(2).Codes.TryAdd(Codes.Lane.Code)
            Else
                oCorridorPointArray(1).Codes.TryAdd(Codes.Lane.Code)
                oCorridorPointArray(2).Codes.TryAdd(Codes.ETW.Code)
            End If
        End If

        If vPave1Depth > 0.0# Then
            oCorridorPointArray(3) = corridorPoints.Add(dPointOffsetHorizontalArray(3), dPointOffsetVerticalArray(3), "")
            oCorridorPointArray(4) = corridorPoints.Add(dPointOffsetHorizontalArray(4), dPointOffsetVerticalArray(4), "")
            If vCrownPtOnInside = Utilities.ITrue Then
                If vInsertionPoint = InsertionPoint.kCrown Then
                    oCorridorPointArray(3).Codes.TryAdd(Codes.ETWPave1.Code)
                    oCorridorPointArray(3).Codes.TryAdd(Codes.CrownPave1.Code)
                    oCorridorPointArray(4).Codes.TryAdd(Codes.LanePave1.Code)
                Else
                    oCorridorPointArray(3).Codes.TryAdd(Codes.LanePave1.Code)
                    oCorridorPointArray(4).Codes.TryAdd(Codes.ETWPave1.Code)
                    oCorridorPointArray(4).Codes.TryAdd(Codes.CrownPave1.Code)
                End If
            Else
                If vInsertionPoint = InsertionPoint.kCrown Then
                    oCorridorPointArray(3).Codes.TryAdd(Codes.ETWPave1.Code)
                    oCorridorPointArray(4).Codes.TryAdd(Codes.LanePave1.Code)
                Else
                    oCorridorPointArray(3).Codes.TryAdd(Codes.LanePave1.Code)
                    oCorridorPointArray(4).Codes.TryAdd(Codes.ETWPave1.Code)
                End If
            End If
        End If

        If vPave2Depth > 0.0# Then
            oCorridorPointArray(5) = corridorPoints.Add(dPointOffsetHorizontalArray(5), dPointOffsetVerticalArray(5), "")
            oCorridorPointArray(6) = corridorPoints.Add(dPointOffsetHorizontalArray(6), dPointOffsetVerticalArray(6), "")
            If vCrownPtOnInside = Utilities.ITrue Then
                If vInsertionPoint = InsertionPoint.kCrown Then
                    oCorridorPointArray(5).Codes.TryAdd(Codes.ETWPave2.Code)
                    oCorridorPointArray(5).Codes.TryAdd(Codes.CrownPave2.Code)
                    oCorridorPointArray(6).Codes.TryAdd(Codes.LanePave2.Code)
                Else
                    oCorridorPointArray(5).Codes.TryAdd(Codes.LanePave2.Code)
                    oCorridorPointArray(6).Codes.TryAdd(Codes.ETWPave2.Code)
                    oCorridorPointArray(6).Codes.TryAdd(Codes.CrownPave2.Code)
                End If
            Else
                If vInsertionPoint = InsertionPoint.kCrown Then
                    oCorridorPointArray(5).Codes.TryAdd(Codes.ETWPave2.Code)
                    oCorridorPointArray(6).Codes.TryAdd(Codes.LanePave2.Code)
                Else
                    oCorridorPointArray(5).Codes.TryAdd(Codes.LanePave2.Code)
                    oCorridorPointArray(6).Codes.TryAdd(Codes.ETWPave2.Code)
                End If
            End If
        End If

        If vPave3Depth > 0.0# Then
            oCorridorPointArray(7) = corridorPoints.Add(dPointOffsetHorizontalArray(7), dPointOffsetVerticalArray(7), "")
            oCorridorPointArray(8) = corridorPoints.Add(dPointOffsetHorizontalArray(8), dPointOffsetVerticalArray(8), "")
            If vCrownPtOnInside = Utilities.ITrue Then
                If vInsertionPoint = InsertionPoint.kCrown Then
                    oCorridorPointArray(7).Codes.TryAdd(Codes.ETWPave3.Code)
                    oCorridorPointArray(7).Codes.TryAdd(Codes.CrownPave3.Code)
                    oCorridorPointArray(8).Codes.TryAdd(Codes.LanePave3.Code)
                Else
                    oCorridorPointArray(7).Codes.TryAdd(Codes.LanePave3.Code)
                    oCorridorPointArray(8).Codes.TryAdd(Codes.ETWPave3.Code)
                    oCorridorPointArray(8).Codes.TryAdd(Codes.CrownPave3.Code)
                End If
            Else
                If vInsertionPoint = InsertionPoint.kCrown Then
                    oCorridorPointArray(7).Codes.TryAdd(Codes.ETWPave3.Code)
                    oCorridorPointArray(8).Codes.TryAdd(Codes.LanePave3.Code)
                Else
                    oCorridorPointArray(7).Codes.TryAdd(Codes.LanePave3.Code)
                    oCorridorPointArray(8).Codes.TryAdd(Codes.ETWPave3.Code)
                End If
            End If
        End If

        oCorridorPointArray(9) = corridorPoints.Add(dPointOffsetHorizontalArray(9), dPointOffsetVerticalArray(9), "")
        oCorridorPointArray(10) = corridorPoints.Add(dPointOffsetHorizontalArray(10), dPointOffsetVerticalArray(10), "")
        If vCrownPtOnInside = Utilities.ITrue Then
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(9).Codes.TryAdd(Codes.ETWBase1.Code)
                oCorridorPointArray(9).Codes.TryAdd(Codes.CrownBase1.Code)
                oCorridorPointArray(10).Codes.TryAdd(Codes.LaneBase1.Code)
            Else
                oCorridorPointArray(9).Codes.TryAdd(Codes.LaneBase1.Code)
                oCorridorPointArray(10).Codes.TryAdd(Codes.ETWBase1.Code)
                oCorridorPointArray(10).Codes.TryAdd(Codes.CrownBase1.Code)
            End If
        Else
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(9).Codes.TryAdd(Codes.ETWBase1.Code)
                oCorridorPointArray(10).Codes.TryAdd(Codes.LaneBase1.Code)
            Else
                oCorridorPointArray(9).Codes.TryAdd(Codes.LaneBase1.Code)
                oCorridorPointArray(10).Codes.TryAdd(Codes.ETWBase1.Code)
            End If
        End If

        oCorridorPointArray(11) = corridorPoints.Add(dPointOffsetHorizontalArray(11), dPointOffsetVerticalArray(11), "")
        oCorridorPointArray(12) = corridorPoints.Add(dPointOffsetHorizontalArray(12), dPointOffsetVerticalArray(12), "")
        If vCrownPtOnInside = Utilities.ITrue Then
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(11).Codes.TryAdd(Codes.ETWBase2.Code)
                oCorridorPointArray(11).Codes.TryAdd(Codes.CrownBase2.Code)
                oCorridorPointArray(12).Codes.TryAdd(Codes.LaneBase2.Code)
            Else
                oCorridorPointArray(11).Codes.TryAdd(Codes.LaneBase2.Code)
                oCorridorPointArray(12).Codes.TryAdd(Codes.ETWBase2.Code)
                oCorridorPointArray(12).Codes.TryAdd(Codes.CrownBase2.Code)
            End If
        Else
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(11).Codes.TryAdd(Codes.ETWBase2.Code)
                oCorridorPointArray(12).Codes.TryAdd(Codes.LaneBase2.Code)
            Else
                oCorridorPointArray(11).Codes.TryAdd(Codes.LaneBase2.Code)
                oCorridorPointArray(12).Codes.TryAdd(Codes.ETWBase2.Code)
            End If
        End If

        oCorridorPointArray(13) = corridorPoints.Add(dPointOffsetHorizontalArray(13), dPointOffsetVerticalArray(13), "")
        oCorridorPointArray(14) = corridorPoints.Add(dPointOffsetHorizontalArray(14), dPointOffsetVerticalArray(14), "")
        If vCrownPtOnInside = Utilities.ITrue Then
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(13).Codes.TryAdd(Codes.ETWBase3.Code)
                oCorridorPointArray(13).Codes.TryAdd(Codes.CrownBase3.Code)
                oCorridorPointArray(14).Codes.TryAdd(Codes.LaneBase3.Code)
            Else
                oCorridorPointArray(13).Codes.TryAdd(Codes.LaneBase3.Code)
                oCorridorPointArray(14).Codes.TryAdd(Codes.ETWBase3.Code)
                oCorridorPointArray(14).Codes.TryAdd(Codes.CrownBase3.Code)
            End If
        Else
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(13).Codes.TryAdd(Codes.ETWBase3.Code)
                oCorridorPointArray(14).Codes.TryAdd(Codes.LaneBase3.Code)
            Else
                oCorridorPointArray(13).Codes.TryAdd(Codes.LaneBase3.Code)
                oCorridorPointArray(14).Codes.TryAdd(Codes.ETWBase3.Code)
            End If
        End If

        oCorridorPointArray(15) = corridorPoints.Add(dPointOffsetHorizontalArray(15), dPointOffsetVerticalArray(15), "")
        oCorridorPointArray(16) = corridorPoints.Add(dPointOffsetHorizontalArray(16), dPointOffsetVerticalArray(16), "")
        If vCrownPtOnInside = Utilities.ITrue Then
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(15).Codes.TryAdd(Codes.ETWSub1.Code)
                oCorridorPointArray(15).Codes.TryAdd(Codes.CrownSub1.Code)
                oCorridorPointArray(16).Codes.TryAdd(Codes.LaneSub1.Code)
            Else
                oCorridorPointArray(15).Codes.TryAdd(Codes.LaneSub1.Code)
                oCorridorPointArray(16).Codes.TryAdd(Codes.ETWSub1.Code)
                oCorridorPointArray(16).Codes.TryAdd(Codes.CrownSub1.Code)
            End If
        Else
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(15).Codes.TryAdd(Codes.ETWSub1.Code)
                oCorridorPointArray(16).Codes.TryAdd(Codes.LaneSub1.Code)
            Else
                oCorridorPointArray(15).Codes.TryAdd(Codes.LaneSub1.Code)
                oCorridorPointArray(16).Codes.TryAdd(Codes.ETWSub1.Code)
            End If
        End If

        oCorridorPointArray(17) = corridorPoints.Add(dPointOffsetHorizontalArray(17), dPointOffsetVerticalArray(17), "")
        oCorridorPointArray(18) = corridorPoints.Add(dPointOffsetHorizontalArray(18), dPointOffsetVerticalArray(18), "")
        If vCrownPtOnInside = Utilities.ITrue Then
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(17).Codes.TryAdd(Codes.ETWSub2.Code)
                oCorridorPointArray(17).Codes.TryAdd(Codes.CrownSub2.Code)
                oCorridorPointArray(18).Codes.TryAdd(Codes.LaneSub2.Code)
            Else
                oCorridorPointArray(17).Codes.TryAdd(Codes.LaneSub2.Code)
                oCorridorPointArray(18).Codes.TryAdd(Codes.ETWSub2.Code)
                oCorridorPointArray(18).Codes.TryAdd(Codes.CrownSub2.Code)
            End If
        Else
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(17).Codes.TryAdd(Codes.ETWSub2.Code)
                oCorridorPointArray(18).Codes.TryAdd(Codes.LaneSub2.Code)
            Else
                oCorridorPointArray(17).Codes.TryAdd(Codes.LaneSub2.Code)
                oCorridorPointArray(18).Codes.TryAdd(Codes.ETWSub2.Code)
            End If
        End If

        oCorridorPointArray(19) = corridorPoints.Add(dPointOffsetHorizontalArray(19), dPointOffsetVerticalArray(19), "")
        oCorridorPointArray(20) = corridorPoints.Add(dPointOffsetHorizontalArray(20), dPointOffsetVerticalArray(20), "")
        If vCrownPtOnInside = Utilities.ITrue Then
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(19).Codes.TryAdd(Codes.ETWSub3.Code)
                oCorridorPointArray(19).Codes.TryAdd(Codes.CrownSub3.Code)
                oCorridorPointArray(20).Codes.TryAdd(Codes.LaneSub3.Code)
            Else
                oCorridorPointArray(19).Codes.TryAdd(Codes.LaneSub3.Code)
                oCorridorPointArray(20).Codes.TryAdd(Codes.ETWSub3.Code)
                oCorridorPointArray(20).Codes.TryAdd(Codes.CrownSub3.Code)
            End If
        Else
            If vInsertionPoint = InsertionPoint.kCrown Then
                oCorridorPointArray(19).Codes.TryAdd(Codes.ETWSub3.Code)
                oCorridorPointArray(20).Codes.TryAdd(Codes.LaneSub3.Code)
            Else
                oCorridorPointArray(19).Codes.TryAdd(Codes.LaneSub3.Code)
                oCorridorPointArray(20).Codes.TryAdd(Codes.ETWSub3.Code)
            End If
        End If

        '-----------------------------------------------------------------------------
        ' all the links

        ' under certain conditions, the direction of some horizontal links need to be counter-direction, or to be dual-direction
        ' then with these conditions, we define a XXXCounterArraylink name to help to fulfil
        ' if depth1=0 and depth2>0 and depth3>0, link1 need counter direction

        ' if depth1>0 and depth2=0 and depth3>0, link2 need  dual directions

        ' if depth1=0 and depth2=0 and depth3>0, no counter link

        ' if depth1>0 and depth2>0 and depth3=0, link3 need  dual directions

        ' if depth1=0 and depth2>0 and depth3=0, link3 need counter direction

        ' if depth1>0 and depth2=0 and depth3=0, no counter link

        ' if depth1=0 and depth2=0 and depth3=0, link1 need counter direction


        Dim oCorridorLinkCounterArray(0 To 3) As Link

        Dim oTempCorridorPointArray(0 To 1) As Point

        oTempCorridorPointArray(0) = oCorridorPointArray(1)
        oTempCorridorPointArray(1) = oCorridorPointArray(2)
        oCorridorLinkArray(1) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Top.Code)
        oCorridorLinkArray(1).Codes.TryAdd(Codes.Pave.Code)

        'If vPave1Depth > 0.0# And vPave2Depth > 0.0# And vPave3Depth > 0.0# Then
        'ElseIf vPave1Depth = 0.0# And vPave2Depth > 0.0# And vPave3Depth > 0.0# Then
        'ElseIf vPave1Depth > 0.0# And vPave2Depth = 0.0# And vPave3Depth > 0.0# Then
        'ElseIf vPave1Depth = 0.0# And vPave2Depth = 0.0# And vPave3Depth > 0.0# Then
        'ElseIf vPave1Depth > 0.0# And vPave2Depth > 0.0# And vPave3Depth = 0.0# Then
        'ElseIf vPave1Depth = 0.0# And vPave2Depth > 0.0# And vPave3Depth = 0.0# Then
        'ElseIf vPave1Depth > 0.0# And vPave2Depth = 0.0# And vPave3Depth = 0.0# Then
        'ElseIf vPave1Depth = 0.0# And vPave2Depth = 0.0# And vPave3Depth = 0.0# Then

        'End If
        If vPave1Depth > 0.0# And vPave2Depth > 0.0# And vPave3Depth > 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)

            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)

            oTempCorridorPointArray(0) = oCorridorPointArray(8)
            oTempCorridorPointArray(1) = oCorridorPointArray(7)
            oCorridorLinkArray(4) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave3.Code)


        ElseIf vPave1Depth = 0.0# And vPave2Depth > 0.0# And vPave3Depth > 0.0# Then
            'Link1 should be counter

            'Link1's counter
            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkCounterArray(1) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            'Normal Link3 Link4
            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)

            oTempCorridorPointArray(0) = oCorridorPointArray(8)
            oTempCorridorPointArray(1) = oCorridorPointArray(7)
            oCorridorLinkArray(4) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave3.Code)
        ElseIf vPave1Depth > 0.0# And vPave2Depth = 0.0# And vPave3Depth > 0.0# Then
            'Link2 should be dual 

            'Counter Link2
            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkCounterArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            'Normal Link2,Link4
            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)

            oTempCorridorPointArray(0) = oCorridorPointArray(8)
            oTempCorridorPointArray(1) = oCorridorPointArray(7)
            oCorridorLinkArray(4) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave3.Code)
        ElseIf vPave1Depth = 0.0# And vPave2Depth = 0.0# And vPave3Depth > 0.0# Then
            'Normal Link4
            oTempCorridorPointArray(0) = oCorridorPointArray(8)
            oTempCorridorPointArray(1) = oCorridorPointArray(7)
            oCorridorLinkArray(4) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave3.Code)
        ElseIf vPave1Depth > 0.0# And vPave2Depth > 0.0# And vPave3Depth = 0.0# Then
            'Link3 should be dual

            'Normal Link2
            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)

            'Counter Link3
            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkCounterArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            'Normal Link3
            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)

        ElseIf vPave1Depth = 0.0# And vPave2Depth > 0.0# And vPave3Depth = 0.0# Then
            'Link3 should be counter
            'Counter Link3
            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkCounterArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        ElseIf vPave1Depth > 0.0# And vPave2Depth = 0.0# And vPave3Depth = 0.0# Then
            'Normal Link2
            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)
        ElseIf vPave1Depth = 0.0# And vPave2Depth = 0.0# And vPave3Depth = 0.0# Then
            'Link1 should be counter
            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkCounterArray(1) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        End If
        oTempCorridorPointArray(0) = oCorridorPointArray(9)
        oTempCorridorPointArray(1) = oCorridorPointArray(10)
        oCorridorLinkArray(5) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Base1.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(12)
        oTempCorridorPointArray(1) = oCorridorPointArray(11)
        oCorridorLinkArray(6) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Base2.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(13)
        oTempCorridorPointArray(1) = oCorridorPointArray(14)
        oCorridorLinkArray(7) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Base3.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(16)
        oTempCorridorPointArray(1) = oCorridorPointArray(15)
        oCorridorLinkArray(8) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Subbase1.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(17)
        oTempCorridorPointArray(1) = oCorridorPointArray(18)
        oCorridorLinkArray(9) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Subbase2.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(20)
        oTempCorridorPointArray(1) = oCorridorPointArray(19)
        oCorridorLinkArray(10) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Subbase3.Code)
        oCorridorLinkArray(10).Codes.TryAdd(Codes.Datum.Code)

        'add links for vertical edges
        If vPave1Depth > 0.0# And vPave2Depth > 0.0# And vPave3Depth > 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(15) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(16) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(17) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(18) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        ElseIf vPave1Depth = 0.0# And vPave2Depth > 0.0# And vPave3Depth > 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(1)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(2)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(15) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(16) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        ElseIf vPave1Depth > 0.0# And vPave2Depth = 0.0# And vPave3Depth > 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(15) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(16) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        ElseIf vPave1Depth = 0.0# And vPave2Depth = 0.0# And vPave3Depth > 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        ElseIf vPave1Depth > 0.0# And vPave2Depth > 0.0# And vPave3Depth = 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(15) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(16) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        ElseIf vPave1Depth = 0.0# And vPave2Depth > 0.0# And vPave3Depth = 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        ElseIf vPave1Depth > 0.0# And vPave2Depth = 0.0# And vPave3Depth = 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        ElseIf vPave1Depth = 0.0# And vPave2Depth = 0.0# And vPave3Depth = 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(1)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(2)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        End If

        oTempCorridorPointArray(0) = oCorridorPointArray(11)
        oTempCorridorPointArray(1) = oCorridorPointArray(9)
        oCorridorLinkArray(19) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(10)
        oTempCorridorPointArray(1) = oCorridorPointArray(12)
        oCorridorLinkArray(20) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(11)
        oTempCorridorPointArray(1) = oCorridorPointArray(13)
        oCorridorLinkArray(21) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(14)
        oTempCorridorPointArray(1) = oCorridorPointArray(12)
        oCorridorLinkArray(22) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(15)
        oTempCorridorPointArray(1) = oCorridorPointArray(13)
        oCorridorLinkArray(23) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(14)
        oTempCorridorPointArray(1) = oCorridorPointArray(16)
        oCorridorLinkArray(24) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(15)
        oTempCorridorPointArray(1) = oCorridorPointArray(17)
        oCorridorLinkArray(25) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(18)
        oTempCorridorPointArray(1) = oCorridorPointArray(16)
        oCorridorLinkArray(26) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(19)
        oTempCorridorPointArray(1) = oCorridorPointArray(17)
        oCorridorLinkArray(27) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(18)
        oTempCorridorPointArray(1) = oCorridorPointArray(20)
        oCorridorLinkArray(28) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        '-----------------------------------------------------------------------------
        'now deal with all shapes

        Dim oTempCorridorLinkArray(0 To 3) As Link

        If vPave1Depth > 0.0# And vPave2Depth > 0.0# And vPave3Depth > 0.0# Then
            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(11)
            oCorridorShapeArray(1) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(13)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(14)
            oCorridorShapeArray(2) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(16)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(15)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave3.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(17)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(18)
            oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base1.Code)



        ElseIf vPave1Depth = 0.0# And vPave2Depth > 0.0# And vPave3Depth > 0.0# Then

            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(11)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(12)
            oCorridorShapeArray(2) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(14)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(13)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave3.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(15)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(16)
            oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base1.Code)

        ElseIf vPave1Depth > 0.0# And vPave2Depth = 0.0# And vPave3Depth > 0.0# Then
            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(11)
            oCorridorShapeArray(1) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(14)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(13)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave3.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(15)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(16)
            oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base1.Code)
        ElseIf vPave1Depth = 0.0# And vPave2Depth = 0.0# And vPave3Depth > 0.0# Then
            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(11)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave3.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(13)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(14)
            oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base1.Code)

        ElseIf vPave1Depth > 0.0# And vPave2Depth > 0.0# And vPave3Depth = 0.0# Then
            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(11)
            oCorridorShapeArray(1) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(13)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(14)
            oCorridorShapeArray(2) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(3)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(15)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(16)
            oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base1.Code)

        ElseIf vPave1Depth = 0.0# And vPave2Depth > 0.0# And vPave3Depth = 0.0# Then
            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkCounterArray(3)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(11)
            oCorridorShapeArray(2) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(3)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(13)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(14)
            oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base1.Code)
        ElseIf vPave1Depth > 0.0# And vPave2Depth = 0.0# And vPave3Depth = 0.0# Then
            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(11)
            oCorridorShapeArray(1) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(13)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(14)
            oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base1.Code)
        ElseIf vPave1Depth = 0.0# And vPave2Depth = 0.0# And vPave3Depth = 0.0# Then
            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(11)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(12)
            oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base1.Code)
        End If

        oTempCorridorLinkArray(0) = oCorridorLinkArray(5)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(20)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(6)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(19)
        oCorridorShapeArray(5) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base2.Code)

        oTempCorridorLinkArray(0) = oCorridorLinkArray(6)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(21)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(7)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(22)
        oCorridorShapeArray(6) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base3.Code)

        oTempCorridorLinkArray(0) = oCorridorLinkArray(7)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(24)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(8)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(23)
        oCorridorShapeArray(7) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Subbase1.Code)

        oTempCorridorLinkArray(0) = oCorridorLinkArray(8)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(25)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(9)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(26)
        oCorridorShapeArray(8) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Subbase2.Code)

        oTempCorridorLinkArray(0) = oCorridorLinkArray(9)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(28)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(10)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(27)
        oCorridorShapeArray(9) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Subbase3.Code)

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
        oParamslong.Add("InsertionPoint", vInsertionPoint)
        oParamslong.Add("CrownPointonInside", vCrownPtOnInside)
        oParamsDouble.Add("Width", vWidth)
        oParamsDouble.Add("DefaultSlope", vDefaultSlope)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("Pave3Depth", vPave3Depth)
        oParamsDouble.Add("Base1Depth", vBase1Depth)
        oParamsDouble.Add("Base2Depth", vBase2Depth)
        oParamsDouble.Add("Base3Depth", vBase3Depth)
        oParamsDouble.Add("Subbase1Depth", vSubbase1Depth)
        oParamsDouble.Add("Subbase2Depth", vSubbase2Depth)
        oParamsDouble.Add("Subbase3InnerDepth", vSubbase3InnerDepth)
        oParamsDouble.Add("Subbase3OuterDepth", vSubbase3OuterDepth)


    End Sub

End Class

