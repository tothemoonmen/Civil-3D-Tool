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


Public Class OverlayMedianSymmetrical
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: OverlayMedianSymmetrical
    '
    '   Description: to widen an existing divided highway by extending from the
    '       travel lane edges inward over a depressed median, with an symmetrical
    '       barrier at the centerline.
    '
    ' Logical Names:    Name                        Type        Optional
    '                   Existing Surface            surface     no
    '                   Top of Barrier              profile     yes
    '                   Left Insert Offset          alignment   yes
    '                   Left Inside Sample Offset   alignment   yes
    '                   Left Outside Sample Offset  alignment   yes
    '                   Right Insert Offset         alignment   yes
    '                   Right Inside Sample Offset  alignment   yes
    '                   Right Outside Sample Offset alignment   yes
    '
    '    Parameters: Name               Type    Optional    Default Value   Description
    '                --------------------------------------------------------------
    '                OverlayDepth       double  yes         0.3         Thichness of the median overlay layer
    '                SlopeTolerance     double  yes         5           slope tolerance
    '                LeftInsertOffset   double  yes         0           Offset where the median extension layer begins on the left side
    '                LISOffset          double  yes         0           Offset of the inside smaple point on the left side
    '                LOSOffset          double  yes         0           Offset of the outside sample point on the left side
    '                RightInsertOffset  double  yes         0           Offset where the median extension layer begins on the Right side
    '                RISOffset          double  yes         0           Offset of the inside smaple point on the Right side
    '                ROSOffset          double  yes         0           Offset of the outside sample point on the Right side
    '                DimensionA         double  yes         32          inches
    '                DimensionB         double  yes         9           inches
    '                DimensionC         double  yes         2           inches
    '                DimensionD         double  yes         5           inches
    '                DimensionE         double  yes         22          inches
    '                DimensionF         double  yes         7           inches


    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const OverlayDepthDefault = 0.3
    Private Const SlopeToleranceDefault = 0.05
    Private Const LeftInsertOffsetDefault = 0.0#
    Private Const LISOffsetDefault = 0.0#
    Private Const LOSOffsetDefault = 0.0#
    Private Const RightInsertOffsetDefault = 0.0#
    Private Const RISOffsetDefault = 0.0#
    Private Const ROSOffsetDefault = 0.0#
    Private Const DimensionADefault = 2.666667
    Private Const DimensionBDefault = 0.75
    Private Const DimensionCDefault = 0.166667
    Private Const DimensionDDefault = 0.416667
    Private Const DimensionEDefault = 1.833333
    Private Const DimensionFDefault = 0.583333

    ' used to draw median in layout mode
    Private Const LeftOverlaySlopeDefault = -0.02
    Private Const RightOverlaySlopeDefault = -0.02
    Private Const LeftOverlayWidthMeters = 2.0#
    Private Const LeftOverlayWidthFeet = 6.0#
    Private Const RightOverlayWidthMeters = 2.0#
    Private Const RightOverlayWidthFeet = 6.0#

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Existing Surface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "5390"

        oParamLong = oParamsLong.Add("Top of Barrier", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "5391"

        oParamLong = oParamsLong.Add("Left Insert Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5392"

        oParamLong = oParamsLong.Add("Left Inside Sample Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5393"

        oParamLong = oParamsLong.Add("Left Outside Sample Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5394"

        oParamLong = oParamsLong.Add("Right Insert Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5395"

        oParamLong = oParamsLong.Add("Right Inside Sample Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5396"

        oParamLong = oParamsLong.Add("Right Outside Sample Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5397"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler


        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble


        ' Add the input parameters we use in this script
        oParamsDouble.Add("OverlayDepth", OverlayDepthDefault)
        oParamsDouble.Add("SlopeTolerance", SlopeToleranceDefault)
        oParamsDouble.Add("LeftInsertOffset", LeftInsertOffsetDefault)
        oParamsDouble.Add("LISOffset", LISOffsetDefault)
        oParamsDouble.Add("LOSOffset", LOSOffsetDefault)
        oParamsDouble.Add("RightInsertOffset", RightInsertOffsetDefault)
        oParamsDouble.Add("RISOffset", RISOffsetDefault)
        oParamsDouble.Add("ROSOffset", ROSOffsetDefault)
        oParamsDouble.Add("DimensionA", DimensionADefault)
        oParamsDouble.Add("DimensionB", DimensionBDefault)
        oParamsDouble.Add("DimensionC", DimensionCDefault)
        oParamsDouble.Add("DimensionD", DimensionDDefault)
        oParamsDouble.Add("DimensionE", DimensionEDefault)
        oParamsDouble.Add("DimensionF", DimensionFDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the OverlayMedianSymmetrical
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next


        '---------------------------------------------------------
        ' OverlayMedianSymmetrical dimensions
        Dim vOverlayDepth As Double
        Try
            vOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            vOverlayDepth = OverlayDepthDefault
        End Try


        Dim vSlopeTolerance As Double
        Try
            vSlopeTolerance = oParamsDouble.Value("SlopeTolerance")
        Catch
            vSlopeTolerance = SlopeToleranceDefault
        End Try


        Dim vLeftInsertOffset As Double
        Try
            vLeftInsertOffset = oParamsDouble.Value("LeftInsertOffset")
        Catch
            vLeftInsertOffset = LeftInsertOffsetDefault
        End Try


        Dim vLISOffset As Double
        Try
            vLISOffset = oParamsDouble.Value("LISOffset")
        Catch
            vLISOffset = LISOffsetDefault
        End Try


        Dim vLOSOffset As Double
        Try
            vLOSOffset = oParamsDouble.Value("LOSOffset")
        Catch
            vLOSOffset = LOSOffsetDefault
        End Try


        Dim vRightInsertOffset As Double
        Try
            vRightInsertOffset = oParamsDouble.Value("RightInsertOffset")
        Catch
            vRightInsertOffset = RightInsertOffsetDefault
        End Try


        Dim vRISOffset As Double
        Try
            vRISOffset = oParamsDouble.Value("RISOffset")
        Catch
            vRISOffset = RISOffsetDefault
        End Try


        Dim vROSOffset As Double
        Try
            vROSOffset = oParamsDouble.Value("ROSOffset")
        Catch
            vROSOffset = ROSOffsetDefault
        End Try


        Dim vDimensionA As Double
        Try
            vDimensionA = oParamsDouble.Value("DimensionA")
        Catch
            vDimensionA = DimensionADefault
        End Try


        Dim vDimensionB As Double
        Try
            vDimensionB = oParamsDouble.Value("DimensionB")
        Catch
            vDimensionB = DimensionBDefault
        End Try


        Dim vDimensionC As Double
        Try
            vDimensionC = oParamsDouble.Value("DimensionC")
        Catch
            vDimensionC = DimensionCDefault
        End Try


        Dim vDimensionD As Double
        Try
            vDimensionD = oParamsDouble.Value("DimensionD")
        Catch
            vDimensionD = DimensionDDefault
        End Try


        Dim vDimensionE As Double
        Try
            vDimensionE = oParamsDouble.Value("DimensionE")
        Catch
            vDimensionE = DimensionEDefault
        End Try


        Dim vDimensionF As Double
        Try
            vDimensionF = oParamsDouble.Value("DimensionF")
        Catch
            vDimensionF = DimensionFDefault
        End Try




        ' Calculate the current alignment and origin according to the assembly offset
        Dim oAlignment As Alignment
        Dim oAlignmentId As ObjectId

        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        '*********************************************************
        'On Error GoTo ErrorHandler


        '-----------------------------------------------------------
        ' Change units to feet or meter
        '    Dim dDivisor As Double
        '    dDivisor = GetProjectUnitsDivisor()
        '    vDimensionA = vDimensionA / dDivisor
        '    vDimensionB = vDimensionB / dDivisor
        '    vDimensionC = vDimensionC / dDivisor
        '    vDimensionD = vDimensionD / dDivisor
        '    vDimensionE = vDimensionE / dDivisor
        '    vDimensionF = vDimensionF / dDivisor

        '---------------------------------------------------------
        ' Check user input
        If vOverlayDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OverlayDepth", "OverlayMedianSymmetrical")
            vOverlayDepth = OverlayDepthDefault
        End If

        If vSlopeTolerance < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeTolerance", "OverlayMedianSymmetrical")
            vSlopeTolerance = SlopeToleranceDefault
        End If

        If vDimensionA < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionA", "OverlayMedianSymmetrical")
            vDimensionA = DimensionADefault
        End If

        If vDimensionB < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionB", "OverlayMedianSymmetrical")
            vDimensionB = DimensionBDefault
        End If

        If vDimensionC < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionC", "OverlayMedianSymmetrical")
            vDimensionC = DimensionCDefault
        End If

        If vDimensionD < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionD", "OverlayMedianSymmetrical")
            vDimensionD = DimensionDDefault
        End If

        If vDimensionE < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionE", "OverlayMedianSymmetrical")
            vDimensionE = DimensionEDefault
        End If

        If vDimensionF < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DimensionF", "OverlayMedianSymmetrical")
            vDimensionF = DimensionFDefault
        End If




        '---------------------------------------------------------
        ' Define codes for points, links and shapes
        Dim sPointCodesArray(0 To 3, 0) As String
        Dim sLinkCodesArray(0 To 3, 0) As String
        Dim sShapeCodesArray(0 To 2) As String

        FillCodesFromTable(sPointCodesArray, sLinkCodesArray, sShapeCodesArray)

        Dim dLeftOverlaySlope As Double, dRightOverlaySlope As Double
        Dim dLeftOverlayWidth As Double, dRightOverlayWidth As Double

        Dim dDimA As Double, dDimB As Double, dDimC As Double, dDimD As Double, dDimE As Double, dDimF As Double, dOverlayDepth As Double
        dDimA = vDimensionA
        dDimB = vDimensionB
        dDimC = vDimensionC
        dDimD = vDimensionD
        dDimE = vDimensionE
        dDimF = vDimensionF
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double
        dOverlayDepth = vOverlayDepth ' /100

        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' In layout mode, use the default LeftOverlaySlope, RightOverlaySlope, leftOverlayWidth, rightOverlayWidth
            dLeftOverlaySlope = LeftOverlaySlopeDefault
            dRightOverlaySlope = RightOverlaySlopeDefault
            If Utilities.IsProjectUnitsFeet() = True Then
                dLeftOverlayWidth = LeftOverlayWidthFeet
                dRightOverlayWidth = RightOverlayWidthFeet
            Else
                dLeftOverlayWidth = LeftOverlayWidthMeters
                dRightOverlayWidth = RightOverlayWidthMeters
            End If

        Else
            '---------------------------------------------------------
            ' In design mode, calculate LeftOverlaySlope, RightOverlaySlope, leftOverlayWidth, rightOverlayWidth

            ' Steps to calculate LeftOverlaySlope, RightOverlaySlope, leftOverlayWidth, rightOverlayWidth
            ' 1. calculate position of  LIS(Left Inside Sample) point in the subassembly coordinate
            '                           LOS(Left Outside Sample)
            '                           RIS(Right Inside Sample)
            '                           ROS(Right Outside Sample)
            ' 2. calculate position of LeftInsert point
            '                         RightInsert point
            ' 3. calculate leftOverlayWidth and rightOvelayWidth
            ' 4. adjust by slope tolerance
            ' 5. calcuate LeftOverlaySlope and RightOverlaySlope

            '*********************************************************
            'On Error Resume Next
            ' Get existing surface
            'Dim oSurface As IAeccSurface
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Dim oSurfaceId As ObjectId
            Try
                oSurfaceId = oParamsSurface.Value("Existing Surface")
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Existing Surface", "OverlayMedianSymmetrical")
                Exit Sub
            End Try


            Dim dTempElevation As Double
            Dim dTempOffset As Double
            Dim dSlopeTolerance As Double
            dSlopeTolerance = vSlopeTolerance

            ' 1. calculate position of  LIS(Left Inside Sample) point in the subassembly coordinate
            '                           LOS(Left Outside Sample)
            '                           RIS(Right Inside Sample)
            '                           ROS(Right Outside Sample)

            ' 1.1 LIS
            Dim dLISOffset As Double ' offset from Left Inside Sample(LIS) point to the baseline, not to the attachment point
            Dim dLISX As Double ' horz value of LIS in subassembly coordinate
            Dim dLISY As Double ' vert value of LIS in subassembly coordinate
            'Dim oHA_LIS As IAeccAlignment
            Dim oLISOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oLISOffsetTarget = oParamsOffsetTarget.Value("Left Inside Sample Offset")
            Catch
                oLISOffsetTarget = Nothing
            End Try

            If Not oLISOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLISOffsetTarget, AlignmentSide.Left, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Inside Sample Offset", "OverlayWidenWithSuper1")
                    dLISOffset = vLISOffset + oOrigin.Offset
                Else
                    dLISOffset = dTempOffset
                End If
            Else
                dLISOffset = vLISOffset + oOrigin.Offset
            End If

            Try
                Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLISOffset, dTempElevation)
            Catch
            End Try

            dLISX = dLISOffset - oOrigin.Offset
            dLISY = dTempElevation - oOrigin.Elevation

            ' 1.2 LOS
            Dim dLOSOffset As Double ' offset from Left Outside Sample(LOS) point to the baseline, not to the attachment point
            Dim dLOSX As Double ' horz value of LOS in subassembly coordinate
            Dim dLOSY As Double ' vert value of LOS in subassembly coordinate
            'Dim oHA_LOS As IAeccAlignment
            Dim oLOSOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oLOSOffsetTarget = oParamsOffsetTarget.Value("Left Outside Sample Offset")
            Catch
                oLOSOffsetTarget = Nothing
            End Try

            If Not oLOSOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLOSOffsetTarget, AlignmentSide.Left, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Outside Sample Offset", "OverlayWidenWithSuper1")
                    dLOSOffset = vLOSOffset + oOrigin.Offset
                Else
                    dLOSOffset = dTempOffset
                End If
            Else
                ' fixed value
                dLOSOffset = vLOSOffset + oOrigin.Offset
            End If

            Try
                Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLOSOffset, dTempElevation)
            Catch
            End Try

            dLOSX = dLOSOffset - oOrigin.Offset
            dLOSY = dTempElevation - oOrigin.Elevation

            ' 1.3 RIS
            Dim dRISOffset As Double ' offset from Right Inside Sample(RIS) point to the baseline, not to the attachment point
            Dim dRISX As Double ' horz value of LIS in subassembly coordinate
            Dim dRISY As Double ' vert value of LIS in subassembly coordinate
            'Dim oHA_RIS As IAeccAlignment
            Dim oRISOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oRISOffsetTarget = oParamsOffsetTarget.Value("Right Inside Sample Offset")
            Catch
                oRISOffsetTarget = Nothing
            End Try

            If Not oRISOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRISOffsetTarget, AlignmentSide.Right, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Inside Sample Offset", "OverlayWidenWithSuper1")
                    dRISOffset = vRISOffset + oOrigin.Offset
                Else
                    dRISOffset = dTempOffset
                End If
            Else
                ' fixed value
                dRISOffset = vRISOffset + oOrigin.Offset
            End If

            Try
                Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRISOffset, dTempElevation)
            Catch
            End Try
            dRISX = dRISOffset - oOrigin.Offset
            dRISY = dTempElevation - oOrigin.Elevation

            ' 1.4 ROS
            Dim dROSOffset As Double ' offset from Right Outside Sample(LOS) point to the baseline, not to the attachment point
            Dim dROSX As Double ' horz value of LOS in subassembly coordinate
            Dim dROSY As Double ' vert value of LOS in subassembly coordinate
            'Dim oHA_ROS As IAeccAlignment
            Dim oROSOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oROSOffsetTarget = oParamsOffsetTarget.Value("Right Outside Sample Offset")
            Catch
                oROSOffsetTarget = Nothing
            End Try

            If Not oROSOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oROSOffsetTarget, AlignmentSide.Right, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Outside Sample Offset", "OverlayWidenWithSuper1")
                    dROSOffset = vROSOffset + oOrigin.Offset
                Else
                    dROSOffset = dTempOffset
                End If
            Else
                ' fixed value
                dROSOffset = vROSOffset + oOrigin.Offset
            End If

            Try
                Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dROSOffset, dTempElevation)
            Catch
            End Try
            dROSX = dROSOffset - oOrigin.Offset
            dROSY = dTempElevation - oOrigin.Elevation

            ' 2. calculate position of LeftInsert point
            '                         RightInsert point
            ' 2.1 calculate X of leftInsert and rightInsert Points
            ' 2.2 calculate leftSurfaceSlope and rightSurfaceSlope by LOS, LIS, RIS, ROS
            ' 2.3 calcualte Y of leftInsert and rightInsert points

            ' 2.1 calculate X of leftInsert and rightInsert Points
            Dim dLeftInsertOffset As Double ' offset from Left Insert point to the baseline, not to the attachment point
            Dim dLeftInsertX As Double ' horz value of Left Insert point in subassembly coordinate
            Dim dLeftInsertY As Double ' vert value of Left Insert point in subassembly coordinate
            'Dim oHA_LeftInsert As IAeccAlignment
            Dim oLeftInsertOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oLeftInsertOffsetTarget = oParamsOffsetTarget.Value("Left Insert Offset")
            Catch
                oLeftInsertOffsetTarget = Nothing
            End Try

            If Not oLeftInsertOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftInsertOffsetTarget, AlignmentSide.Left, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Insert Offset", "OverlayWidenWithSuper1")
                    dLeftInsertOffset = vLeftInsertOffset + oOrigin.Offset
                Else
                    dLeftInsertOffset = dTempOffset
                End If
            Else
                ' fixed value
                dLeftInsertOffset = vLeftInsertOffset + oOrigin.Offset
            End If

            dLeftInsertX = dLeftInsertOffset - oOrigin.Offset

            Dim dRightInsertOffset As Double ' offset from Right Insert point to the baseline, not to the attachment point
            Dim dRightInsertX As Double ' horz value of Right Insert point in subassembly coordinate
            Dim dRightInsertY As Double ' vert value of Right Insert point in subassembly coordinate
            'Dim oHA_RightInsert As IAeccAlignment
            Dim oRightInsertOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oRightInsertOffsetTarget = oParamsOffsetTarget.Value("Right Insert Offset")
            Catch
                oRightInsertOffsetTarget = Nothing
            End Try

            If Not oRightInsertOffsetTarget Is Nothing Then
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightInsertOffsetTarget, AlignmentSide.Right, dTempOffset, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Insert Offset", "OverlayWidenWithSuper1")
                    dRightInsertOffset = vRightInsertOffset + oOrigin.Offset
                Else
                    dRightInsertOffset = dTempOffset
                End If
            Else
                ' fixed value
                dRightInsertOffset = vRightInsertOffset + oOrigin.Offset
            End If

            dRightInsertX = dRightInsertOffset - oOrigin.Offset

            '*********************************************************
            'On Error GoTo ErrorHandler

            ' 2.2 calculate leftSurfaceSlope and rightSurfaceSlope by LOS, LIS, RIS, ROS
            Dim dLeftSurfaceSlope As Double
            Dim dRightSurfaceSlope As Double
            dLeftSurfaceSlope = (dLISY - dLOSY) / (dLISX - dLOSX)
            dRightSurfaceSlope = (dRISY - dROSY) / (dRISX - dROSX)
            If Double.IsNaN(dLeftSurfaceSlope) Then
                Utilities.RecordError(corridorState, CorridorError.Failure, "LeftSurfaceSlope", "OverlayMedianSymmetrical")
                Exit Sub
            End If
            If Double.IsNaN(dRightSurfaceSlope) Then
                Utilities.RecordError(corridorState, CorridorError.Failure, "RightSurfaceSlope", "OverlayMedianSymmetrical")
                Exit Sub
            End If

            ' 2.3 calcualte Y of leftInsert and rightInsert points
            dLeftInsertY = dLeftSurfaceSlope * (dLeftInsertX - dLOSX) + dLOSY
            dRightInsertY = dRightSurfaceSlope * (dRightInsertX - dROSX) + dROSY

            ' 3. calculate leftOverlayWidth and rightOvelayWidth
            Dim dBarrierBaseWidth As Double
            dBarrierBaseWidth = dDimB + dDimC * 2 + dDimD * 2
            dLeftOverlayWidth = Abs(dLeftInsertX) - dBarrierBaseWidth / 2
            dRightOverlayWidth = Abs(dRightInsertX) - dBarrierBaseWidth / 2

            ' 4. adjust by slope tolerance
            Dim dLeftElevTol As Double ' elevation tolerence of Left Insert point
            Dim dRightElevTol As Double ' elevation tolerence of Right Insert point
            dLeftElevTol = dLeftOverlayWidth * dSlopeTolerance
            dRightElevTol = dRightOverlayWidth * dSlopeTolerance

            ' If the high side was adjusted by the slope tolerance and the two sides still
            ' do not meet, the low side is adjusted upward.  If the adjustment required is greated
            ' than the Slope Tolerance, the subassembly exits without storing any points, links, or shapes.
            If Abs(dLeftInsertY - dRightInsertY) > (dLeftElevTol + dRightElevTol) Then
                Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeTolerance", "OverlayMedianSymmetrical")
                Exit Sub
            End If

            If dLeftInsertY > dRightInsertY Then
                If dLeftInsertY - dRightInsertY <= dLeftElevTol Then
                    dLeftInsertY = dRightInsertY
                Else
                    dLeftInsertY = dLeftInsertY - dLeftElevTol
                    dRightInsertY = dLeftInsertY
                End If
            Else
                If dRightInsertY - dLeftInsertY <= dRightElevTol Then
                    dRightInsertY = dLeftInsertY
                Else
                    dRightInsertY = dRightInsertY - dRightElevTol
                    dLeftInsertY = dRightInsertY
                End If
            End If


            ' 5. calcuate LeftOverlaySlope and RightOverlaySlope
            dLeftOverlaySlope = dLeftInsertY / dLeftOverlayWidth
            dRightOverlaySlope = dRightInsertY / dRightOverlayWidth

            ' 6 if a top of barrier profile is given, adjust dimension E
            Dim dHeight1to2 As Double ' the height between P1 and P2
            dHeight1to2 = dDimA - dDimE - dDimF

            Dim oElevationTarget As SlopeElevationTarget = Nothing
            Dim dTopElevation As Double

            '*********************************************************
            'On Error Resume Next
            'Err.Clear()
            Try
                oElevationTarget = oParamsElevationTarget.Value("Top of Barrier")
            Catch
                oElevationTarget = Nothing
            End Try

            If Not oElevationTarget Is Nothing Then
                Try
                    dTopElevation = oElevationTarget.GetElevation(oAlignmentId, oOrigin.Station)
                    dDimE = dTopElevation - oOrigin.Elevation - dDimF - dHeight1to2
                    dDimA = dDimE + dDimF + dHeight1to2
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Top of Barrier", "OverlayWidenWithSuper1")
                End Try
            End If
            '*********************************************************
            'On Error GoTo ErrorHandler

            '---------------------------------------------------------
            '---------------------------------------------------------
            ' Write back all the Calculated values of the input parameters into the RoadwayState object.
            ' Because they may be different from the default design values,
            ' we should write them back to make sure that the RoadwayState object
            ' contains the Actual information of the parameters.
            oParamsDouble.Add("OverlayDepth", dOverlayDepth) ' Not "vOverlayDepth"
            oParamsDouble.Add("SlopeTolerance", dSlopeTolerance) ' Not "vSlopeTolerance"
            oParamsDouble.Add("LeftInsertOffset", dLeftInsertOffset) ' Not "vLeftInsertOffset"
            oParamsDouble.Add("LISOffset", dLISOffset) ' Not "vLISOffset"
            oParamsDouble.Add("LOSOffset", dLOSOffset) ' Not "vLOSOffset"
            oParamsDouble.Add("RightInsertOffset", dRightInsertOffset) ' Not "vRightInsertOffset"
            oParamsDouble.Add("RISOffset", dRISOffset) ' Not "vRISOffset"
            oParamsDouble.Add("ROSOffset", dROSOffset) ' Not "vROSOffset"
            oParamsDouble.Add("DimensionA", dDimA) ' Not "vDimensionA"
            oParamsDouble.Add("DimensionB", dDimB) ' Not "vDimensionB"
            oParamsDouble.Add("DimensionC", dDimC) ' Not "vDimensionC"
            oParamsDouble.Add("DimensionD", dDimD) ' Not "vDimensionD"
            oParamsDouble.Add("DimensionE", dDimE) ' Not "vDimensionE"
            oParamsDouble.Add("DimensionF", dDimF) ' Not "vDimensionF"

        End If ' end of design mode

        DrawSymmetricalMedian(corridorState, dDimA, dDimB, dDimC, dDimD, dDimE, dDimF, _
            dLeftOverlaySlope, dRightOverlaySlope, dLeftOverlayWidth, dRightOverlayWidth, dOverlayDepth, _
            sPointCodesArray, sLinkCodesArray, sShapeCodesArray)

    End Sub

    Private Sub DrawSymmetricalMedian( _
    ByVal corridorState As CorridorState, _
    ByVal dDimA As Double, _
    ByVal dDimB As Double, _
    ByVal dDimC As Double, _
    ByVal dDimD As Double, _
    ByVal dDimE As Double, _
    ByVal dDimF As Double, _
    ByVal dLeftOverlaySlope As Double, _
    ByVal dRightOverlaySlope As Double, _
    ByVal dLeftOverlayWidth As Double, _
    ByVal dRightOverlayWidth As Double, _
    ByVal dOverlayDepth As Double, _
    ByVal sPointCodesArray(,) As String, _
    ByVal sLinkCodesArray(,) As String, _
    ByVal sShapeCodesArray() As String _
    )

        Dim dBarrierWidth As Double
        dBarrierWidth = dDimB + dDimC * 2 + dDimD * 2

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '---------------------------------------------------
        ' draw overlay
        '---------------------------------------------------

        Dim dHorzArray(0 To 8) As Double
        Dim dVertArray(0 To 8) As Double

        Dim oPointArray(0 To 8) As Point

        ' left half of overlay
        dHorzArray(2) = 0 - dBarrierWidth / 2
        dVertArray(2) = 0
        dHorzArray(1) = dHorzArray(2) - dLeftOverlayWidth
        dVertArray(1) = dVertArray(2) + dLeftOverlayWidth * dLeftOverlaySlope
        dHorzArray(3) = dHorzArray(1)
        dVertArray(3) = dVertArray(1) - dOverlayDepth
        dHorzArray(4) = dHorzArray(2)
        dVertArray(4) = dVertArray(2) - dOverlayDepth
        ' right half of overlay
        dHorzArray(6) = dHorzArray(2) + dBarrierWidth
        dVertArray(6) = dVertArray(2)
        dHorzArray(5) = dHorzArray(6) + dRightOverlayWidth
        dVertArray(5) = dVertArray(6) + dRightOverlayWidth * dRightOverlaySlope
        dHorzArray(7) = dHorzArray(5)
        dVertArray(7) = dVertArray(5) - dOverlayDepth
        dHorzArray(8) = dHorzArray(6)
        dVertArray(8) = dVertArray(6) - dOverlayDepth
        ' add points of overlay
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), sPointCodesArray(1, 0))
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), sPointCodesArray(2, 0))
        oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), sPointCodesArray(1, 0))
        oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")
        oPointArray(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), sPointCodesArray(2, 0))
        oPointArray(8) = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")

        ' add links of overlay
        'Dim oLinkArray(1 To 8) As Link
        Dim oLinkArray(0 To 7) As Link
        Dim oLinkPointArray(1) As Point

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(1, 0)) 'L1

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(1, 0)) 'L2

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(1, 0)) 'L3

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0)) 'L8

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0)) 'L6

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0)) 'L5

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0)) 'L4

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(1)
        oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0)) 'L7

        ' add the shape of overlay
        corridorShapes.Add(oLinkArray, sShapeCodesArray(1))

        '---------------------------------------------------
        ' draw barrier
        '---------------------------------------------------

        Dim dBarrierHorzArray(0 To 8) As Double
        Dim dBarrierVertArray(0 To 8) As Double

        Dim oBarrierPointArray(0 To 8) As Point

        ' calculate barrier point clockwise
        dBarrierHorzArray(1) = dHorzArray(2)
        dBarrierVertArray(1) = dVertArray(2)
        dBarrierHorzArray(2) = dBarrierHorzArray(1)
        dBarrierVertArray(2) = dBarrierVertArray(1) + dDimA - dDimE - dDimF
        dBarrierHorzArray(3) = dBarrierHorzArray(2) + dDimD
        dBarrierVertArray(3) = dBarrierVertArray(2) + dDimF
        dBarrierHorzArray(4) = dBarrierHorzArray(3) + dDimC
        dBarrierVertArray(4) = dBarrierVertArray(3) + dDimE
        dBarrierHorzArray(5) = dBarrierHorzArray(4) + dDimB
        dBarrierVertArray(5) = dBarrierVertArray(4)
        dBarrierHorzArray(6) = dBarrierHorzArray(5) + dDimC
        dBarrierVertArray(6) = dBarrierVertArray(3)
        dBarrierHorzArray(7) = dBarrierHorzArray(6) + dDimD
        dBarrierVertArray(7) = dBarrierVertArray(2)
        dBarrierHorzArray(8) = dBarrierHorzArray(7)
        dBarrierVertArray(8) = dBarrierVertArray(1)
        ' add points of Barrier
        oBarrierPointArray(1) = corridorPoints.Add(dBarrierHorzArray(1), dBarrierVertArray(1), sPointCodesArray(3, 0))
        oBarrierPointArray(2) = corridorPoints.Add(dBarrierHorzArray(2), dBarrierVertArray(2), sPointCodesArray(3, 0))
        oBarrierPointArray(3) = corridorPoints.Add(dBarrierHorzArray(3), dBarrierVertArray(3), sPointCodesArray(3, 0))
        oBarrierPointArray(4) = corridorPoints.Add(dBarrierHorzArray(4), dBarrierVertArray(4), sPointCodesArray(3, 0))
        oBarrierPointArray(5) = corridorPoints.Add(dBarrierHorzArray(5), dBarrierVertArray(5), sPointCodesArray(3, 0))
        oBarrierPointArray(6) = corridorPoints.Add(dBarrierHorzArray(6), dBarrierVertArray(6), sPointCodesArray(3, 0))
        oBarrierPointArray(7) = corridorPoints.Add(dBarrierHorzArray(7), dBarrierVertArray(7), sPointCodesArray(3, 0))
        oBarrierPointArray(8) = corridorPoints.Add(dBarrierHorzArray(8), dBarrierVertArray(8), sPointCodesArray(3, 0))

        ' add links of Barrier
        'Dim oBarrierLinkArray(1 To 8) As Link
        Dim oBarrierLinkArray(0 To 7) As Link

        oLinkPointArray(0) = oBarrierPointArray(1)
        oLinkPointArray(1) = oBarrierPointArray(2)
        oBarrierLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

        oLinkPointArray(0) = oBarrierPointArray(2)
        oLinkPointArray(1) = oBarrierPointArray(3)
        oBarrierLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

        oLinkPointArray(0) = oBarrierPointArray(3)
        oLinkPointArray(1) = oBarrierPointArray(4)
        oBarrierLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

        oLinkPointArray(0) = oBarrierPointArray(4)
        oLinkPointArray(1) = oBarrierPointArray(5)
        oBarrierLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

        oLinkPointArray(0) = oBarrierPointArray(5)
        oLinkPointArray(1) = oBarrierPointArray(6)
        oBarrierLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

        oLinkPointArray(0) = oBarrierPointArray(6)
        oLinkPointArray(1) = oBarrierPointArray(7)
        oBarrierLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

        oLinkPointArray(0) = oBarrierPointArray(7)
        oLinkPointArray(1) = oBarrierPointArray(8)
        oBarrierLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

        oLinkPointArray(0) = oBarrierPointArray(8)
        oLinkPointArray(1) = oBarrierPointArray(1)
        oBarrierLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

        ' add the shape of overlay
        corridorShapes.Add(oBarrierLinkArray, sShapeCodesArray(2))

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)
        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If

        sPointCodeArray(1, 0) = Codes.ETW.Code
        sPointCodeArray(2, 0) = Codes.ETWOverlay.Code
        sPointCodeArray(3, 0) = Codes.Barrier.Code

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(2, 0) = Codes.Overlay.Code
        sLinkCodeArray(3, 0) = Codes.Barrier.Code

        sShapeCodeArray(1) = Codes.Overlay.Code
        sShapeCodeArray(2) = Codes.Barrier.Code

    End Sub
End Class
