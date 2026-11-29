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

Public Class MedianConstantSlopeWithBarrier
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: MedianConstantSlopeWithBarrier
    '
    '   Description: This subassembly is used to insert a median at the centerline, with asymmetrical
    '           barriers on either side of the centerline and tapered bottom with optional key.
    '
    ' Logical Names: Name                          Type        Optional   Default value    Description
    '                -------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                LeftPavedShoulderWidth    Alignment   yes        none             May be used to override the fixed Left Shoulder Width and tie the edge-of-shoulder to an offset alignment.
    '                RightPavedShoulderWidth   Alignment   yes        none             May be used to override the fixed Right Shoulder Width and tie the edge-of-shoulder to an offset alignment.
    '
    '    Parameters: Name                  Type                 Optional    Default Value   Description
    '                -------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                LeftMedianWidth       double,positive       no         6.0             Width of the median to the left of attachment point, including barrier area.
    '                RightMedianWidth      double,positive       no         6.0             Width of the median to the right of attachment point, including barrier area.
    '                LeftMedianCrossSlope       double                no         0.0             Cross slope of the median to the left of attachment point
    '                RightMedianCrossSlope      double                no         0.0             Cross slope of the median to the right of attachment point
    '                BarrierOption         long                  no         1 (Both Sides)  Specifies to place barriers on left and/or right sides. (0) None, (1) Both Sides,(2) Right (3) Left
    '                BarrierTopWidth       double,positive       no         0.5             Width of the top of the barrier       
    '                BarrierMiddleWidth    double,positive       no         0.75            Width of the middle of the barrier
    '                CurbHeight            double,positive       no         0.25            Height of the curb at the bottom of barrier
    '                BarrierBottomWidth    double,positive       no         2.0             Width of the bottom of the barrier
    '                BarrierTopHeight      double,positive       no         3.0             Height to the top of the barrier
    '                BarrierMiddleHeight   double,positive       no         1.5             Height to the middle of the barrier
    '                ShoulderHeightOffset  double                no         0.05            Difference in the median edge point elevation with respect to edge of paved shoulder
    '                LeftShoulderWidth     double,positive       no         4.0             Width from the left shoulder from inside edge of pavement to median start point. Zero value can be entered if no shoulder is needed on the left side
    '                LeftShoulderDefaultSlope  double            no         -0.02           Default cross slope of the shoulder surface. This value is used if superelevation slope is not used, or is not specified for the baseline alignment
    '                LSUseSuperelevationSlope  long              no         1 (Yes)          Specifies to use the slope from the superelevation specification defined on the baseline alignment. List of options: a.) No, b.) Yes
    '                RightShoulderWidth    double,positive       no         4.0             Width from the right shoulder from inside edge of pavement to median start point. Zero value can be entered if no shoulder is needed on the right side.
    '                RightShoulderDefaultSlope double            no         -0.02           Default cross slope of the right shoulder surface. This value is used if superelevation slope is not used, or is not specified for the baseline alignment
    '                RSUseSuperelevationSlope  long              no         1 (Yes)          Specifies to use the slope from the superelevation specification defined on the baseline alignment. List of options: a.) No, b.) Yes 
    '                SubbaseSlope          double                no         -0.04           Cross slope of subbase from each end towards middle. If optional “drain?key is selected ?till that point.
    '                DrainKey              long                  no         2 (Below right barrier)  Specifies to add drain key below one of the barriers.	String; (a) None, (b) Below Left Barrier, (c) Below Right Barrier
    '                KeyWidth              double,positive       no         1.0             Width of the optional key bottom
    '                KeyDepth              double,positive       no         1.0             Depth of the optional key on the short side.
    '                LeftPave1Depth        double,positive       no         0.083           Depth between finish grade and Pave1 for the left shoulder
    '                LeftPave2Depth        double,positive       no         0.083           Depth second level pavement material for the left shoulder
    '                LeftBaseDepth         double,positive       no         0.033           Depth of base course (between Pave2 and Base) for the left shoulder
    '                LeftSubbaseDepth      double,positive       no         1.0             Depth of the subbase layer at the left inside edge of pavement (start of the left shoulder). If shoulder width is set to zero ?then this is the depth of the subbase at left end of the median.
    '                LeftPave2Extension    double,positive       no         0.33            Width that the Pave2 layer extends beyond the edge of paved shoulder on the left side into the median. This is provided even if the left shoulder width is set to ZERO
    '                LeftBaseExtension     double,positive       no         0.83            Width that the Base layer extends beyond the edge of paved shoulder on the left side into the median. This is provided even if the left shoulder width is set to ZERO
    '                RightPave1Depth       double,positive       no         0.083           Depth between finish grade and Pave1 for the right shoulder
    '                RightPave2Depth       double,positive       no         0.083           Depth second level pavement material for the right shoulder
    '                RightBaseDepth        double,positive       no         0.033           Depth of base course (between Pave2 and Base) for the right shoulder
    '                RightSubbaseDepth     double,positive       no         1.0             Depth of the subbase layer at the right inside edge of pavement (start of the right shoulder). If shoulder width is set to zero ?then this is the depth of the subbase at right end of the median.
    '                RightPave2Extension   double,positive       no         0.33            Width that the Pave2 layer extends beyond the edge of paved shoulder on the right side into the median. This is provided even if the right shoulder width is set to ZERO.
    '                RightBaseExtension    double,positive       no         0.83            Width that the Base layer extends beyond the edge of paved shoulder on the right side into the median. This is provided even if the right shoulder width is set to ZERO.

    ' --------------------------------------------------------------------------
    ' Default values for input parameters.
    Private Const LeftMedianWidthDefault = 6.0
    Private Const RightMedianWidthDefault = 6.0
    Private Const CrownPointAtCenterDefault = 0
    Private Const LeftMedianCrossSlopeDefault = 0.0
    Private Const RightMedianCrossSlopeDefault = 0.0
    Private Const BarrierOptionDefault = 1
    Private Const BarrierTopWidthDefault = 0.5
    Private Const BarrierMiddleWidthDefault = 0.75
    Private Const CurbHeightDefault = 0.25
    Private Const BarrierBottomWidthDefault = 2.0
    Private Const BarrierHeightDefault = 3.0
    Private Const BarrierMiddleHeightDefault = 1.5
    Private Const ShoulderHeightOffsetDefault = 0.05
    Private Const LeftShoulderWidthDefault = 4.0
    Private Const LeftShoulderDefaultSlopeDefault = -0.02
    Private Const LSUseSuperelevationSlopeDefault = 1
    Private Const RightShoulderWidthDefault = 4.0
    Private Const RightShoulderDefaultSlopeDefault = -0.02
    Private Const RSUseSuperelevationSlopeDefault = 1
    Private Const SubbaseSlopeDefault = -0.04
    Private Const DrainKeyDefault = 2
    Private Const KeyWidthDefault = 1.0
    Private Const KeyDepthDefault = 1.0
    Private Const LeftPave1DepthDefault = 0.083
    Private Const LeftPave2DepthDefault = 0.083
    Private Const LeftBaseDepthDefault = 0.033
    Private Const LeftSubbaseDepthDefault = 1.0
    Private Const LeftPave2ExtensionDefault = 0.33
    Private Const LeftBaseExtensionDefault = 0.83
    Private Const RightPave1DepthDefault = 0.083
    Private Const RightPave2DepthDefault = 0.083
    Private Const RightBaseDepthDefault = 0.333
    Private Const RightSubbaseDepthDefault = 1.0
    Private Const RightPave2ExtensionDefault = 0.33
    Private Const RightBaseExtensionDefault = 0.83

    Private Const SumOfPoints = 39
    Private Const SumOfLinks = 47
    Private Const SumOfShapes = 9

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' Add the logical names we use in this script.
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("LeftPavedShoulderWidth", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10090"

        oParamLong = oParamsLong.Add("RightPavedShoulderWidth", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10091"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' Add the input parameters we use in this script.

        oParamsDouble.Add("LeftMedianWidth", LeftMedianWidthDefault)
        oParamsDouble.Add("RightMedianWidth", RightMedianWidthDefault)
        oParamsLong.Add("CrownPointAtCenter", CrownPointAtCenterDefault)
        oParamsDouble.Add("LeftMedianCrossSlope", LeftMedianCrossSlopeDefault)
        oParamsDouble.Add("RightMedianCrossSlope", RightMedianCrossSlopeDefault)
        oParamsLong.Add("BarrierOption", BarrierOptionDefault)
        oParamsDouble.Add("BarrierTopWidth", BarrierTopWidthDefault)
        oParamsDouble.Add("BarrierMiddleWidth", BarrierMiddleWidthDefault)
        oParamsDouble.Add("CurbHeight", CurbHeightDefault)
        oParamsDouble.Add("BarrierBottomWidth", BarrierBottomWidthDefault)
        oParamsDouble.Add("BarrierHeight", BarrierHeightDefault)
        oParamsDouble.Add("BarrierMiddleHeight", BarrierMiddleHeightDefault)
        oParamsDouble.Add("ShoulderHeightOffset", ShoulderHeightOffsetDefault)
        oParamsDouble.Add("LeftShoulderWidth", LeftShoulderWidthDefault)
        oParamsDouble.Add("LeftShoulderDefaultSlope", LeftShoulderDefaultSlopeDefault)
        oParamsLong.Add("LSUseSuperelevationSlope", LSUseSuperelevationSlopeDefault)
        oParamsDouble.Add("RightShoulderWidth", RightShoulderWidthDefault)
        oParamsDouble.Add("RightShoulderDefaultSlope", RightShoulderDefaultSlopeDefault)
        oParamsLong.Add("RSUseSuperelevationSlope", RSUseSuperelevationSlopeDefault)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("SubbaseSlope", SubbaseSlopeDefault)
        oParamsLong.Add("DrainKey", DrainKeyDefault)
        oParamsDouble.Add("KeyWidth", KeyWidthDefault)
        oParamsDouble.Add("KeyDepth", KeyDepthDefault)
        oParamsDouble.Add("LeftPave1Depth", LeftPave1DepthDefault)
        oParamsDouble.Add("LeftPave2Depth", LeftPave2DepthDefault)
        oParamsDouble.Add("LeftBaseDepth", LeftBaseDepthDefault)
        oParamsDouble.Add("LeftSubbaseDepth", LeftSubbaseDepthDefault)
        oParamsDouble.Add("LeftPave2Extension", LeftPave2ExtensionDefault)
        oParamsDouble.Add("LeftBaseExtension", LeftBaseExtensionDefault)
        oParamsDouble.Add("RightPave1Depth", RightPave1DepthDefault)
        oParamsDouble.Add("RightPave2Depth", RightPave2DepthDefault)
        oParamsDouble.Add("RightBaseDepth", RightBaseDepthDefault)
        oParamsDouble.Add("RightSubbaseDepth", RightSubbaseDepthDefault)
        oParamsDouble.Add("RightPave2Extension", RightPave2ExtensionDefault)
        oParamsDouble.Add("RightBaseExtension", RightBaseExtensionDefault)
    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("BarrierHeight", 0)
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.InputAndOutput

        oParam = oParamsDouble.Add("Left Shoulder Slope", LeftShoulderDefaultSlopeDefault)
        oParam.DisplayName = "10087"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Right Shoulder Slope", RightShoulderDefaultSlopeDefault)
        oParam.DisplayName = "10088"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Median Maximum Depth", RightPave1DepthDefault + RightPave2DepthDefault + RightBaseDepthDefault + RightSubbaseDepthDefault)
        oParam.DisplayName = "10089"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************

        Dim vLeftMedianWidth As Double
        Try
            vLeftMedianWidth = oParamsDouble.Value("LeftMedianWidth")
        Catch
            vLeftMedianWidth = LeftMedianWidthDefault
        End Try

        If vLeftMedianWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftMedianWidth", "MedianConstantSlopeWithBarrier")
            vLeftMedianWidth = LeftMedianWidthDefault
        End If

        Dim vRightMedianWidth As Double
        Try
            vRightMedianWidth = oParamsDouble.Value("RightMedianWidth")
        Catch
            vRightMedianWidth = RightMedianWidthDefault
        End Try

        If vRightMedianWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightMedianWidth", "MedianConstantSlopeWithBarrier")
            vRightMedianWidth = RightMedianWidthDefault
        End If

        Dim vCrownPointAtCenter As Long
        Try
            vCrownPointAtCenter = oParamsLong.Value("CrownPointAtCenter")
        Catch
            vCrownPointAtCenter = CrownPointAtCenterDefault
        End Try

        Dim vLeftMedianCrossSlope As Double
        Try
            vLeftMedianCrossSlope = oParamsDouble.Value("LeftMedianCrossSlope")
        Catch
            vLeftMedianCrossSlope = LeftMedianCrossSlopeDefault
        End Try

        Dim vRightMedianCrossSlope As Double
        Try
            vRightMedianCrossSlope = oParamsDouble.Value("RightMedianCrossSlope")
        Catch
            vRightMedianCrossSlope = RightMedianCrossSlopeDefault
        End Try

        Dim vBarrierOption As Long
        Try
            vBarrierOption = oParamsLong.Value("BarrierOption")
        Catch
            vBarrierOption = BarrierOptionDefault
        End Try

        Dim vBarrierTopWidth As Double
        Try
            vBarrierTopWidth = oParamsDouble.Value("BarrierTopWidth")
        Catch
            vBarrierTopWidth = BarrierTopWidthDefault
        End Try

        If vBarrierTopWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierTopWidth", "MedianConstantSlopeWithBarrier")
            vBarrierTopWidth = BarrierTopWidthDefault
        End If

        Dim vBarrierMiddleWidth As Double
        Try
            vBarrierMiddleWidth = oParamsDouble.Value("BarrierMiddleWidth")
        Catch
            vBarrierMiddleWidth = BarrierMiddleWidthDefault
        End Try

        If vBarrierMiddleWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierMiddleWidth", "MedianConstantSlopeWithBarrier")
            vBarrierMiddleWidth = BarrierMiddleWidthDefault
        End If

        Dim vCurbHeight As Double
        Try
            vCurbHeight = oParamsDouble.Value("CurbHeight")
        Catch
            vCurbHeight = CurbHeightDefault
        End Try

        If vCurbHeight < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "CurbHeight", "MedianConstantSlopeWithBarrier")
            vCurbHeight = CurbHeightDefault
        End If

        Dim vBarrierBottomWidth As Double
        Try
            vBarrierBottomWidth = oParamsDouble.Value("BarrierBottomWidth")
        Catch
            vBarrierBottomWidth = BarrierBottomWidthDefault
        End Try

        If vBarrierBottomWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierBottomWidth", "MedianConstantSlopeWithBarrier")
            vBarrierBottomWidth = BarrierBottomWidthDefault
        End If

        Dim vBarrierHeight As Double
        Try
            vBarrierHeight = oParamsDouble.Value("BarrierHeight")
        Catch
            vBarrierHeight = BarrierHeightDefault
        End Try

        If vBarrierHeight < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierHeight", "MedianConstantSlopeWithBarrier")
            vBarrierHeight = BarrierHeightDefault
        End If

        Dim vBarrierMiddleHeight As Double
        Try
            vBarrierMiddleHeight = oParamsDouble.Value("BarrierMiddleHeight")
        Catch
            vBarrierMiddleHeight = BarrierMiddleHeightDefault
        End Try

        If vBarrierMiddleHeight < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BarrierMiddleHeight", "MedianConstantSlopeWithBarrier")
            vBarrierMiddleHeight = BarrierMiddleHeightDefault
        End If

        Dim vShoulderHeightOffset As Double
        Try
            vShoulderHeightOffset = oParamsDouble.Value("ShoulderHeightOffset")
        Catch
            vShoulderHeightOffset = ShoulderHeightOffsetDefault
        End Try

        Dim vLeftShoulderWidth As Double
        Try
            vLeftShoulderWidth = oParamsDouble.Value("LeftShoulderWidth")
        Catch
            vLeftShoulderWidth = LeftShoulderWidthDefault
        End Try

        If vLeftShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftShoulderWidth", "MedianConstantSlopeWithBarrier")
            vLeftShoulderWidth = LeftShoulderWidthDefault
        End If

        Dim vLeftShoulderDefaultSlope As Double
        Try
            vLeftShoulderDefaultSlope = oParamsDouble.Value("LeftShoulderDefaultSlope")
        Catch
            vLeftShoulderDefaultSlope = LeftShoulderDefaultSlopeDefault
        End Try

        Dim vLSUseSuperelevationSlope As Long
        Try
            vLSUseSuperelevationSlope = oParamsLong.Value("LSUseSuperelevationSlope")
        Catch
            vLSUseSuperelevationSlope = LSUseSuperelevationSlopeDefault
        End Try

        Dim vRightShoulderWidth As Double
        Try
            vRightShoulderWidth = oParamsDouble.Value("RightShoulderWidth")
        Catch
            vRightShoulderWidth = RightShoulderWidthDefault
        End Try

        If vRightShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightShoulderWidth", "MedianConstantSlopeWithBarrier")
            vRightShoulderWidth = RightShoulderWidthDefault
        End If

        Dim vRightShoulderDefaultSlope As Double
        Try
            vRightShoulderDefaultSlope = oParamsDouble.Value("RightShoulderDefaultSlope")
        Catch
            vRightShoulderDefaultSlope = RightShoulderDefaultSlopeDefault
        End Try

        Dim vRSUseSuperelevationSlope As Long
        Try
            vRSUseSuperelevationSlope = oParamsLong.Value("RSUseSuperelevationSlope")
        Catch
            vRSUseSuperelevationSlope = RSUseSuperelevationSlopeDefault
        End Try

        Dim vShoulderSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vShoulderSlopeDirection = oParamsLong.Value("ShoulderSlopeDirection")
        Catch
            vShoulderSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vSubbaseSlope As Double
        Try
            vSubbaseSlope = oParamsDouble.Value("SubbaseSlope")
        Catch
            vSubbaseSlope = SubbaseSlopeDefault
        End Try

        Dim vDrainKey As Long
        Try
            vDrainKey = oParamsLong.Value("DrainKey")
        Catch
            vDrainKey = DrainKeyDefault
        End Try

        Dim vKeyWidth As Double
        Try
            vKeyWidth = oParamsDouble.Value("KeyWidth")
        Catch
            vKeyWidth = KeyWidthDefault
        End Try

        If vKeyWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "KeyWidth", "MedianConstantSlopeWithBarrier")
            vKeyWidth = KeyWidthDefault
        End If

        Dim vKeyDepth As Double
        Try
            vKeyDepth = oParamsDouble.Value("KeyDepth")
        Catch
            vKeyDepth = KeyDepthDefault
        End Try

        If vKeyDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "KeyDepth", "MedianConstantSlopeWithBarrier")
            vKeyDepth = KeyDepthDefault
        End If

        Dim vLeftPave1Depth As Double
        Try
            vLeftPave1Depth = oParamsDouble.Value("LeftPave1Depth")
        Catch
            vLeftPave1Depth = LeftPave1DepthDefault
        End Try

        If vLeftPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftPave1Depth", "MedianConstantSlopeWithBarrier")
            vLeftPave1Depth = LeftPave1DepthDefault
        End If

        Dim vLeftPave2Depth As Double
        Try
            vLeftPave2Depth = oParamsDouble.Value("LeftPave2Depth")
        Catch
            vLeftPave2Depth = LeftPave2DepthDefault
        End Try

        If vLeftPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftPave2Depth", "MedianConstantSlopeWithBarrier")
            vLeftPave2Depth = LeftPave2DepthDefault
        End If

        Dim vLeftBaseDepth As Double
        Try
            vLeftBaseDepth = oParamsDouble.Value("LeftBaseDepth")
        Catch
            vLeftBaseDepth = LeftBaseDepthDefault
        End Try

        If vLeftBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftBaseDepth", "MedianConstantSlopeWithBarrier")
            vLeftBaseDepth = LeftBaseDepthDefault
        End If

        Dim vLeftSubbaseDepth As Double
        Try
            vLeftSubbaseDepth = oParamsDouble.Value("LeftSubbaseDepth")
        Catch
            vLeftSubbaseDepth = LeftSubbaseDepthDefault
        End Try

        If vLeftSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftSubbaseDepth", "MedianConstantSlopeWithBarrier")
            vLeftSubbaseDepth = LeftSubbaseDepthDefault
        End If

        Dim vLeftPave2Extension As Double
        Try
            vLeftPave2Extension = oParamsDouble.Value("LeftPave2Extension")
        Catch
            vLeftPave2Extension = LeftPave2ExtensionDefault
        End Try

        If vLeftPave2Extension < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftPave2Extension", "MedianConstantSlopeWithBarrier")
            vLeftPave2Extension = LeftPave2ExtensionDefault
        End If

        Dim vLeftBaseExtension As Double
        Try
            vLeftBaseExtension = oParamsDouble.Value("LeftBaseExtension")
        Catch
            vLeftBaseExtension = LeftBaseExtensionDefault
        End Try

        If vLeftBaseExtension < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftBaseExtension", "MedianConstantSlopeWithBarrier")
            vLeftBaseExtension = LeftBaseExtensionDefault
        End If

        Dim vRightPave1Depth As Double
        Try
            vRightPave1Depth = oParamsDouble.Value("RightPave1Depth")
        Catch
            vRightPave1Depth = RightPave1DepthDefault
        End Try

        If vRightPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightPave1Depth", "MedianConstantSlopeWithBarrier")
            vRightPave1Depth = RightPave1DepthDefault
        End If

        Dim vRightPave2Depth As Double
        Try
            vRightPave2Depth = oParamsDouble.Value("RightPave2Depth")
        Catch
            vRightPave2Depth = RightPave2DepthDefault
        End Try

        If vRightPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightPave2Depth", "MedianConstantSlopeWithBarrier")
            vRightPave2Depth = RightPave2DepthDefault
        End If

        Dim vRightBaseDepth As Double
        Try
            vRightBaseDepth = oParamsDouble.Value("RightBaseDepth")
        Catch
            vRightBaseDepth = RightBaseDepthDefault
        End Try

        If vRightBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightBaseDepth", "MedianConstantSlopeWithBarrier")
            vRightBaseDepth = RightBaseDepthDefault
        End If

        Dim vRightSubbaseDepth As Double
        Try
            vRightSubbaseDepth = oParamsDouble.Value("RightSubbaseDepth")
        Catch
            vRightSubbaseDepth = RightSubbaseDepthDefault
        End Try

        If vRightSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightSubbaseDepth", "MedianConstantSlopeWithBarrier")
            vRightSubbaseDepth = RightSubbaseDepthDefault
        End If

        Dim vRightPave2Extension As Double
        Try
            vRightPave2Extension = oParamsDouble.Value("RightPave2Extension")
        Catch
            vRightPave2Extension = RightPave2ExtensionDefault
        End Try

        If vRightPave2Extension < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightPave2Extension", "MedianConstantSlopeWithBarrier")
            vRightPave2Extension = RightPave2ExtensionDefault
        End If

        Dim vRightBaseExtension As Double
        Try
            vRightBaseExtension = oParamsDouble.Value("RightBaseExtension")
        Catch
            vRightBaseExtension = RightBaseExtensionDefault
        End Try

        If vRightBaseExtension < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightBaseExtension", "MedianConstantSlopeWithBarrier")
            vRightBaseExtension = RightBaseExtensionDefault
        End If


        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignmentId As ObjectId
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
        '---------------------------------------------------------

        ' Get runtime logical assignment
        If corridorState.Mode = CorridorMode.Layout Then
        Else
            '---------------------------------------------------------
            ' Get left alignment we're currently working from
            Dim oLeftShoulderWidthOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oLeftShoulderWidthOffsetTarget = oParamsOffsetTarget.Value("LeftPavedShoulderWidth")
            Catch
                oLeftShoulderWidthOffsetTarget = Nothing
            End Try

            If Not oLeftShoulderWidthOffsetTarget Is Nothing Then

                Dim dOffsetToThisAlignment As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftShoulderWidthOffsetTarget, AlignmentSide.Left, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "LeftPavedShoulderWidth", "MedianCostantSlopeWithBarrier")
                    dOffsetToThisAlignment = -(vLeftShoulderWidth + vLeftMedianWidth - oOrigin.Offset)
                End If

                vLeftShoulderWidth = oOrigin.Offset - dOffsetToThisAlignment - vLeftMedianWidth
                ' Judge whether or not the left alignment is left to the base alignment
                If dOffsetToThisAlignment > oOrigin.Offset - vLeftMedianWidth Then
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftPavedShoulderWidth", "MedianCostantSlopeWithBarrier")
                End If

            End If
        End If

        '---------------------------------------------------------
        ' Get left alignment we're currently working from
        Dim oRightShoulderWidthOffsetTarget As WidthOffsetTarget = Nothing

        Try
            oRightShoulderWidthOffsetTarget = oParamsOffsetTarget.Value("RightPavedShoulderWidth")
        Catch
            oRightShoulderWidthOffsetTarget = Nothing
        End Try

        If Not oRightShoulderWidthOffsetTarget Is Nothing Then

            Dim dOffsetToThisAlignment As Double
            If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightShoulderWidthOffsetTarget, AlignmentSide.Right, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
            Else
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "RightPavedShoulderWidth", "MedianCostantSlopeWithBarrier")
                dOffsetToThisAlignment = vRightShoulderWidth + vRightMedianWidth + oOrigin.Offset
            End If

            vRightShoulderWidth = dOffsetToThisAlignment - oOrigin.Offset - vRightMedianWidth
            ' Judge whether or not the left alignment is left to the base alignment
            If dOffsetToThisAlignment < oOrigin.Offset + vRightMedianWidth Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightPavedShoulderWidth", "MedianCostantSlopeWithBarrier")
            End If

        End If

        '----------------------------------------------------------------------------
        ' Get Shoulder Slope and Subbase Slope
        Dim dLeftShoulderSlope As Double
        Dim dRightShoulderSlope As Double
        dLeftShoulderSlope = vLeftShoulderDefaultSlope
        dRightShoulderSlope = vRightShoulderDefaultSlope
        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)
        'both slopes are in % format
        If corridorState.Mode = CorridorMode.Layout Then
            dLeftShoulderSlope = vLeftShoulderDefaultSlope
            dRightShoulderSlope = vRightShoulderDefaultSlope
        Else
            Try
                If nVersion < 2012 Then
                    If vLSUseSuperelevationSlope = 1 Then
                        dLeftShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    Else
                        dLeftShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    End If
                Else
                    If vLSUseSuperelevationSlope = 1 Then
                        dLeftShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    End If
                End If
            Catch
            End Try

            Try
                If nVersion < 2012 Then
                    If vRSUseSuperelevationSlope = 1 Then
                        dRightShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    Else
                        dRightShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    End If
                Else
                    If vRSUseSuperelevationSlope = 1 Then
                        dRightShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    End If
                End If
            Catch
            End Try
        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dLeftShoulderSlope = -dLeftShoulderSlope
            dRightShoulderSlope = -dRightShoulderSlope
        End If

        ' Define codes for points and links
        Dim sPointCodeArray(0 To SumOfPoints, 0) As String
        Dim sLinkCodeArray(0 To SumOfLinks, 0 To 1) As String
        Dim sShapeCodeArray(0 To SumOfShapes) As String
        FillCodesFromTable(sPointCodeArray, sLinkCodeArray, sShapeCodeArray)
        '---------------------------------------------------------
        ' Create the subassembly points

        ' Define point array
        Dim dHorzArray(0 To 43) As Double
        Dim dVertArray(0 To 43) As Double

        'from 1 to c_nSumOfPoints corresponding to P1 to P16
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        ' Right Barrier
        If vBarrierOption = 1 Or vBarrierOption = 2 Then
            dHorzArray(5) = dHorzArray(1) + vRightMedianWidth - vBarrierBottomWidth
            dVertArray(5) = dVertArray(1) + (vRightMedianWidth - vBarrierBottomWidth) * vRightMedianCrossSlope
        Else
            dHorzArray(5) = dHorzArray(1) + vRightMedianWidth
            dVertArray(5) = dVertArray(1) + vRightMedianWidth * vRightMedianCrossSlope
        End If

        dHorzArray(25) = dHorzArray(5)
        dVertArray(25) = dVertArray(5) + vBarrierHeight

        dHorzArray(24) = dHorzArray(25) + vBarrierTopWidth
        dVertArray(24) = dVertArray(25) + vBarrierTopWidth * vRightMedianCrossSlope

        dHorzArray(23) = dHorzArray(25) + vBarrierMiddleWidth
        dVertArray(23) = dVertArray(5) + vBarrierMiddleWidth * vRightMedianCrossSlope + vBarrierMiddleHeight

        dHorzArray(21) = dHorzArray(1) + vRightMedianWidth
        dVertArray(21) = dVertArray(1) + vRightMedianWidth * vRightMedianCrossSlope

        dHorzArray(22) = dHorzArray(21)
        dVertArray(22) = dVertArray(21) + vCurbHeight

        ' Left barrier
        dHorzArray(16) = dHorzArray(1) - vLeftMedianWidth
        dVertArray(16) = dVertArray(1) + vLeftMedianWidth * vLeftMedianCrossSlope

        dHorzArray(17) = dHorzArray(16)
        dVertArray(17) = dVertArray(16) + vCurbHeight

        dHorzArray(18) = dHorzArray(1) - (vLeftMedianWidth - vBarrierBottomWidth + vBarrierMiddleWidth)
        dVertArray(18) = dVertArray(1) + vBarrierMiddleHeight + (vLeftMedianWidth - vBarrierBottomWidth + vBarrierMiddleWidth) * vLeftMedianCrossSlope

        If vBarrierOption = 1 Or vBarrierOption = 3 Then
            dHorzArray(4) = dHorzArray(1) - (vLeftMedianWidth - vBarrierBottomWidth)
            dVertArray(4) = dVertArray(1) + (vLeftMedianWidth - vBarrierBottomWidth) * vLeftMedianCrossSlope
        Else
            dHorzArray(4) = dHorzArray(1) - vLeftMedianWidth
            dVertArray(4) = dVertArray(1) + vLeftMedianWidth * vLeftMedianCrossSlope
        End If

        dHorzArray(20) = dHorzArray(4)
        dVertArray(20) = dVertArray(4) + vBarrierHeight

        dHorzArray(19) = dHorzArray(20) - vBarrierTopWidth
        dVertArray(19) = dVertArray(20) + vBarrierTopWidth * vLeftMedianCrossSlope

        ' Right Base
        dHorzArray(3) = dHorzArray(21)
        dVertArray(3) = dVertArray(21) + vShoulderHeightOffset + vRightShoulderWidth * dRightShoulderSlope

        dHorzArray(31) = dHorzArray(3) + vRightShoulderWidth
        dVertArray(31) = dVertArray(21) + vShoulderHeightOffset

        dHorzArray(7) = dHorzArray(3)
        dVertArray(7) = dVertArray(3) - vRightPave1Depth

        dHorzArray(32) = dHorzArray(31)
        dVertArray(32) = dVertArray(31) - vRightPave1Depth

        dHorzArray(9) = dHorzArray(7) - vRightPave2Extension
        dVertArray(9) = dVertArray(7) + vRightPave2Extension * dRightShoulderSlope

        dHorzArray(11) = dHorzArray(9)
        dVertArray(11) = dVertArray(9) - vRightPave2Depth

        dHorzArray(33) = dHorzArray(32)
        dVertArray(33) = dVertArray(32) - vRightPave2Depth

        dHorzArray(13) = dHorzArray(7) - vRightBaseExtension
        dVertArray(13) = dVertArray(7) - vRightPave2Depth + vRightBaseExtension * dRightShoulderSlope

        dHorzArray(15) = dHorzArray(13)
        dVertArray(15) = dVertArray(13) - vRightBaseDepth

        dHorzArray(34) = dHorzArray(33)
        dVertArray(34) = dVertArray(33) - vRightBaseDepth

        dHorzArray(39) = dHorzArray(34)
        dVertArray(39) = dVertArray(34) - vRightSubbaseDepth

        ' Left Base
        dHorzArray(2) = dHorzArray(16)
        dVertArray(2) = dVertArray(16) + vShoulderHeightOffset + vLeftShoulderWidth * dLeftShoulderSlope

        dHorzArray(6) = dHorzArray(2)
        dVertArray(6) = dVertArray(2) - vLeftPave1Depth

        dHorzArray(26) = dHorzArray(2) - vLeftShoulderWidth
        dVertArray(26) = dVertArray(16) + vShoulderHeightOffset

        dHorzArray(27) = dHorzArray(26)
        dVertArray(27) = dVertArray(26) - vLeftPave1Depth

        dHorzArray(8) = dHorzArray(6) + vLeftPave2Extension
        dVertArray(8) = dVertArray(6) + vLeftPave2Extension * dLeftShoulderSlope

        dHorzArray(10) = dHorzArray(8)
        dVertArray(10) = dVertArray(8) - vLeftPave2Depth

        dHorzArray(28) = dHorzArray(27)
        dVertArray(28) = dVertArray(27) - vLeftPave2Depth

        dHorzArray(12) = dHorzArray(6) + vLeftBaseExtension
        dVertArray(12) = dVertArray(6) - vLeftPave2Depth + vLeftBaseExtension * dLeftShoulderSlope

        dHorzArray(14) = dHorzArray(12)
        dVertArray(14) = dVertArray(12) - vLeftBaseDepth

        dHorzArray(29) = dHorzArray(28)
        dVertArray(29) = dVertArray(28) - vLeftBaseDepth

        dHorzArray(30) = dHorzArray(29)
        dVertArray(30) = dVertArray(29) - vLeftSubbaseDepth

        ' Optional Key
        If vDrainKey = 0 Then
            ' No Key
            dHorzArray(35) = (dHorzArray(30) + dHorzArray(39) - (dVertArray(39) - dVertArray(30)) / vSubbaseSlope) / 2
            dVertArray(35) = dVertArray(30) + (dHorzArray(39) - (dVertArray(39) - dVertArray(30)) / 2 - dHorzArray(30)) / 2 * vSubbaseSlope

            dHorzArray(36) = dHorzArray(35)
            dVertArray(36) = dVertArray(35)

            dHorzArray(37) = dHorzArray(35)
            dVertArray(37) = dVertArray(35)

            dHorzArray(38) = dHorzArray(35)
            dVertArray(38) = dVertArray(35)
        ElseIf vDrainKey = 1 Then
            ' Below Left Barrier
            dHorzArray(38) = dHorzArray(2)
            dVertArray(38) = dVertArray(39) + (dHorzArray(39) - dHorzArray(38)) * vSubbaseSlope

            dHorzArray(37) = dHorzArray(38)
            dVertArray(37) = dVertArray(38) - vKeyDepth

            dHorzArray(36) = dHorzArray(37) - vKeyWidth
            dVertArray(36) = dVertArray(37)

            dHorzArray(35) = dHorzArray(36)
            dVertArray(35) = dVertArray(30) + (dHorzArray(35) - dHorzArray(30)) * vSubbaseSlope
        Else
            ' Below Right Barrier
            dHorzArray(35) = dHorzArray(3)
            dVertArray(35) = dVertArray(30) + (dHorzArray(35) - dHorzArray(30)) * vSubbaseSlope

            dHorzArray(36) = dHorzArray(35)
            dVertArray(36) = dVertArray(35) - vKeyDepth

            dHorzArray(37) = dHorzArray(35) + vKeyWidth
            dVertArray(37) = dVertArray(36)

            dHorzArray(38) = dHorzArray(37)
            dVertArray(38) = dVertArray(39) + (dHorzArray(39) - dHorzArray(38)) * vSubbaseSlope
        End If

        ' Add points to corridorState.Points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        ' Set Outputparameters
        If corridorState.Mode <> CorridorMode.Layout Then
            Dim oParamDouble As ParamDouble
            Try
                oParamDouble = oParamsDouble.Add("BarrierHeight", vBarrierHeight)
                oParamDouble.Access = ParamAccessType.InputAndOutput
            Catch
            End Try

            oParamDouble = oParamsDouble.Add("Left Shoulder Slope", dLeftShoulderSlope)
            Try
                If Not oParamDouble Is Nothing Then
                    oParamDouble.DisplayName = "10087"
                    oParamDouble.Access = ParamAccessType.Output
                    oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
                End If
            Catch
            End Try

            oParamDouble = oParamsDouble.Add("Right Shoulder Slope", dRightShoulderSlope)
            Try
                If Not oParamDouble Is Nothing Then
                    oParamDouble.DisplayName = "10088"
                    oParamDouble.Access = ParamAccessType.Output
                    oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
                End If
            Catch
            End Try

            Dim dMaxDepth As Double
            dMaxDepth = dVertArray(1) - dVertArray(36)
            oParamDouble = oParamsDouble.Add("Median Maximum Depth", dMaxDepth)
            Try
                If Not oParamDouble Is Nothing Then
                    oParamDouble.DisplayName = "10089"
                    oParamDouble.Access = ParamAccessType.Output
                End If
            Catch
            End Try
        End If

        '----------------------------------------------------------------
        ' Add points with codes
        Dim oPointArray(0 To SumOfPoints) As Point
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        If vCrownPointAtCenter = 1 Then
            oPointArray(1).Codes.TryAdd(sPointCodeArray(1, 0))
        End If

        Dim i As Integer
        For i = 2 To 16
            oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i, 0))
        Next

        ' left barrier
        If vBarrierOption = 1 Or vBarrierOption = 3 Then
            For i = 17 To 20
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i, 0))
            Next
        End If

        i = 21
        oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i, 0))

        ' right barrier
        If vBarrierOption = 1 Or vBarrierOption = 2 Then
            For i = 22 To 25
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i, 0))
            Next
        End If

        For i = 26 To 39
            oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i, 0))
        Next

        '---------------------------------------------------------
        ' Create the subassembly links
        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkArray(0 To SumOfLinks) As Link
        Dim oLinkPointArray(1) As Point

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 0))
        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 1))

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(21)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(2).Codes.TryAdd(sLinkCodeArray(2, 0))

        ' right barrier
        If vBarrierOption = 1 Or vBarrierOption = 2 Then
            oLinkPointArray(0) = oPointArray(25)
            oLinkPointArray(1) = oPointArray(5)
            oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(3).Codes.TryAdd(sLinkCodeArray(3, 0))

            oLinkPointArray(0) = oPointArray(24)
            oLinkPointArray(1) = oPointArray(25)
            oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(4).Codes.TryAdd(sLinkCodeArray(4, 0))

            oLinkPointArray(0) = oPointArray(23)
            oLinkPointArray(1) = oPointArray(24)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(5).Codes.TryAdd(sLinkCodeArray(5, 0))

            oLinkPointArray(0) = oPointArray(22)
            oLinkPointArray(1) = oPointArray(23)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(6).Codes.TryAdd(sLinkCodeArray(6, 0))

            oLinkPointArray(0) = oPointArray(21)
            oLinkPointArray(1) = oPointArray(22)
            oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(7).Codes.TryAdd(sLinkCodeArray(7, 0))
        End If

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(31)
        oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(8).Codes.TryAdd(sLinkCodeArray(8, 0))
        oLinkArray(8).Codes.TryAdd(sLinkCodeArray(8, 1))

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(32)
        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(9).Codes.TryAdd(sLinkCodeArray(9, 0))

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(33)
        oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(10).Codes.TryAdd(sLinkCodeArray(10, 0))

        oLinkPointArray(0) = oPointArray(15)
        oLinkPointArray(1) = oPointArray(34)
        oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(11).Codes.TryAdd(sLinkCodeArray(11, 0))

        oLinkPointArray(0) = oPointArray(38)
        oLinkPointArray(1) = oPointArray(39)
        oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(12).Codes.TryAdd(sLinkCodeArray(12, 0))

        oLinkPointArray(0) = oPointArray(38)
        oLinkPointArray(1) = oPointArray(37)
        oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(36)
        oLinkPointArray(1) = oPointArray(37)
        oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(14).Codes.TryAdd(sLinkCodeArray(14, 0))

        oLinkPointArray(0) = oPointArray(35)
        oLinkPointArray(1) = oPointArray(36)
        oLinkArray(15) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(30)
        oLinkPointArray(1) = oPointArray(35)
        oLinkArray(16) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(16).Codes.TryAdd(sLinkCodeArray(16, 0))

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(17) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(17).Codes.TryAdd(sLinkCodeArray(17, 0))
        oLinkArray(17).Codes.TryAdd(sLinkCodeArray(17, 1))

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(16)
        oLinkArray(18) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(18).Codes.TryAdd(sLinkCodeArray(18, 0))

        ' left barrier
        If vBarrierOption = 1 Or vBarrierOption = 3 Then
            oLinkPointArray(0) = oPointArray(20)
            oLinkPointArray(1) = oPointArray(4)
            oLinkArray(19) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(19).Codes.TryAdd(sLinkCodeArray(19, 0))

            oLinkPointArray(0) = oPointArray(19)
            oLinkPointArray(1) = oPointArray(20)
            oLinkArray(20) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(20).Codes.TryAdd(sLinkCodeArray(20, 0))

            oLinkPointArray(0) = oPointArray(18)
            oLinkPointArray(1) = oPointArray(19)
            oLinkArray(21) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(21).Codes.TryAdd(sLinkCodeArray(21, 0))

            oLinkPointArray(0) = oPointArray(17)
            oLinkPointArray(1) = oPointArray(18)
            oLinkArray(22) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(22).Codes.TryAdd(sLinkCodeArray(22, 0))

            oLinkPointArray(0) = oPointArray(16)
            oLinkPointArray(1) = oPointArray(17)
            oLinkArray(23) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(23).Codes.TryAdd(sLinkCodeArray(23, 0))
        End If

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(26)
        oLinkArray(24) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(24).Codes.TryAdd(sLinkCodeArray(24, 0))
        oLinkArray(24).Codes.TryAdd(sLinkCodeArray(24, 1))

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(27)
        oLinkArray(25) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(25).Codes.TryAdd(sLinkCodeArray(25, 0))

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(28)
        oLinkArray(26) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(26).Codes.TryAdd(sLinkCodeArray(26, 0))

        oLinkPointArray(0) = oPointArray(14)
        oLinkPointArray(1) = oPointArray(29)
        oLinkArray(27) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(27).Codes.TryAdd(sLinkCodeArray(27, 0))

        oLinkPointArray(0) = oPointArray(21)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(28) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(29) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(31)
        oLinkPointArray(1) = oPointArray(32)
        oLinkArray(30) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(9)
        oLinkArray(31) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(9)
        oLinkPointArray(1) = oPointArray(11)
        oLinkArray(32) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(32)
        oLinkPointArray(1) = oPointArray(33)
        oLinkArray(33) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(13)
        oLinkArray(34) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(15)
        oLinkArray(35) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(33)
        oLinkPointArray(1) = oPointArray(34)
        oLinkArray(36) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(34)
        oLinkPointArray(1) = oPointArray(39)
        oLinkArray(37) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(16)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(38) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(26)
        oLinkPointArray(1) = oPointArray(27)
        oLinkArray(39) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(40) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(41) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(27)
        oLinkPointArray(1) = oPointArray(28)
        oLinkArray(42) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(43) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(12)
        oLinkArray(44) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(28)
        oLinkPointArray(1) = oPointArray(29)
        oLinkArray(45) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(12)
        oLinkPointArray(1) = oPointArray(14)
        oLinkArray(46) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(29)
        oLinkPointArray(1) = oPointArray(30)
        oLinkArray(47) = oCorridorLinks.Add(oLinkPointArray, "")

        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oTempLinks1(3) As Link
        Dim oTempLinks2(4) As Link
        Dim oTempLinks3(4) As Link
        Dim oTempLinks4(25) As Link
        Dim oTempLinks5(6) As Link
        Dim oTempLinks6(6) As Link
        Dim oTempLinks7(3) As Link
        Dim oTempLinks8(4) As Link
        Dim oTempLinks9(4) As Link

        ' Shape1
        oTempLinks1(0) = oLinkArray(24)
        oTempLinks1(1) = oLinkArray(39)
        oTempLinks1(2) = oLinkArray(25)
        oTempLinks1(3) = oLinkArray(40)
        corridorShapes.Add(oTempLinks1, sShapeCodeArray(1))

        ' Shape2
        oTempLinks2(0) = oLinkArray(25)
        oTempLinks2(1) = oLinkArray(42)
        oTempLinks2(2) = oLinkArray(26)
        oTempLinks2(3) = oLinkArray(43)
        oTempLinks2(4) = oLinkArray(41)
        corridorShapes.Add(oTempLinks2, sShapeCodeArray(2))

        ' Shape3
        oTempLinks3(0) = oLinkArray(26)
        oTempLinks3(1) = oLinkArray(45)
        oTempLinks3(2) = oLinkArray(27)
        oTempLinks3(3) = oLinkArray(46)
        oTempLinks3(4) = oLinkArray(44)
        corridorShapes.Add(oTempLinks3, sShapeCodeArray(3))

        ' Shape4
        oTempLinks4(0) = oLinkArray(1)
        oTempLinks4(1) = oLinkArray(2)
        oTempLinks4(2) = oLinkArray(28)
        oTempLinks4(3) = oLinkArray(29)
        oTempLinks4(4) = oLinkArray(31)
        oTempLinks4(5) = oLinkArray(32)
        oTempLinks4(6) = oLinkArray(34)
        oTempLinks4(7) = oLinkArray(35)
        oTempLinks4(8) = oLinkArray(11)
        oTempLinks4(9) = oLinkArray(37)
        oTempLinks4(10) = oLinkArray(12)
        oTempLinks4(11) = oLinkArray(13)
        oTempLinks4(12) = oLinkArray(14)
        oTempLinks4(13) = oLinkArray(15)
        oTempLinks4(14) = oLinkArray(16)
        oTempLinks4(15) = oLinkArray(47)
        oTempLinks4(16) = oLinkArray(27)
        oTempLinks4(17) = oLinkArray(46)
        oTempLinks4(18) = oLinkArray(44)
        oTempLinks4(19) = oLinkArray(43)
        oTempLinks4(20) = oLinkArray(41)
        oTempLinks4(21) = oLinkArray(40)
        oTempLinks4(22) = oLinkArray(38)
        oTempLinks4(23) = oLinkArray(18)
        oTempLinks4(24) = oLinkArray(17)
        corridorShapes.Add(oTempLinks4, sShapeCodeArray(4))

        ' Shape5 left barrier
        If vBarrierOption = 1 Or vBarrierOption = 3 Then
            oTempLinks5(0) = oLinkArray(18)
            oTempLinks5(1) = oLinkArray(23)
            oTempLinks5(2) = oLinkArray(22)
            oTempLinks5(3) = oLinkArray(21)
            oTempLinks5(4) = oLinkArray(20)
            oTempLinks5(5) = oLinkArray(19)
            corridorShapes.Add(oTempLinks5, sShapeCodeArray(5))
        End If

        ' Shape6 right barrier
        If vBarrierOption = 1 Or vBarrierOption = 2 Then
            oTempLinks6(0) = oLinkArray(2)
            oTempLinks6(1) = oLinkArray(7)
            oTempLinks6(2) = oLinkArray(6)
            oTempLinks6(3) = oLinkArray(5)
            oTempLinks6(4) = oLinkArray(4)
            oTempLinks6(5) = oLinkArray(3)
            corridorShapes.Add(oTempLinks6, sShapeCodeArray(6))
        End If

        ' Shape7
        oTempLinks7(0) = oLinkArray(8)
        oTempLinks7(1) = oLinkArray(30)
        oTempLinks7(2) = oLinkArray(9)
        oTempLinks7(3) = oLinkArray(29)
        corridorShapes.Add(oTempLinks7, sShapeCodeArray(7))

        ' Shape8
        oTempLinks8(0) = oLinkArray(9)
        oTempLinks8(1) = oLinkArray(33)
        oTempLinks8(2) = oLinkArray(10)
        oTempLinks8(3) = oLinkArray(32)
        oTempLinks8(4) = oLinkArray(31)
        corridorShapes.Add(oTempLinks8, sShapeCodeArray(8))

        ' Shape9
        oTempLinks9(0) = oLinkArray(10)
        oTempLinks9(1) = oLinkArray(36)
        oTempLinks9(2) = oLinkArray(11)
        oTempLinks9(3) = oLinkArray(35)
        oTempLinks9(4) = oLinkArray(34)
        corridorShapes.Add(oTempLinks9, sShapeCodeArray(9))

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("LeftMedianWidth", vLeftMedianWidth)
        oParamsDouble.Add("RightMedianWidth", vRightMedianWidth)
        oParamsLong.Add("CrownPointAtCenter", vCrownPointAtCenter)
        oParamsDouble.Add("LeftMedianCrossSlope", vLeftMedianCrossSlope)
        oParamsDouble.Add("RightMedianCrossSlope", vRightMedianCrossSlope)
        oParamsLong.Add("BarrierOption", vBarrierOption)
        oParamsDouble.Add("BarrierTopWidth", vBarrierTopWidth)
        oParamsDouble.Add("BarrierMiddleWidth", vBarrierMiddleWidth)
        oParamsDouble.Add("CurbHeight", vCurbHeight)
        oParamsDouble.Add("BarrierBottomWidth", vBarrierBottomWidth)
        oParamsDouble.Add("BarrierHeight", vBarrierHeight)
        oParamsDouble.Add("BarrierMiddleHeight", vBarrierMiddleHeight)
        oParamsDouble.Add("ShoulderHeightOffset", vShoulderHeightOffset)
        oParamsDouble.Add("LeftShoulderWidth", vLeftShoulderWidth)
        oParamsDouble.Add("LeftShoulderDefaultSlope", vLeftShoulderDefaultSlope)
        oParamsLong.Add("LSUseSuperelevationSlope", vLSUseSuperelevationSlope)
        oParamsDouble.Add("RightShoulderWidth", vRightShoulderWidth)
        oParamsDouble.Add("RightShoulderDefaultSlope", vRightShoulderDefaultSlope)
        oParamsLong.Add("RSUseSuperelevationSlope", vRSUseSuperelevationSlope)
        oParamsDouble.Add("SubbaseSlope", vSubbaseSlope)
        oParamsLong.Add("DrainKey", vDrainKey)
        oParamsDouble.Add("KeyWidth", vKeyWidth)
        oParamsDouble.Add("KeyDepth", vKeyDepth)
        oParamsDouble.Add("LeftPave1Depth", vLeftPave1Depth)
        oParamsDouble.Add("LeftPave2Depth", vLeftPave2Depth)
        oParamsDouble.Add("LeftBaseDepth", vLeftBaseDepth)
        oParamsDouble.Add("LeftSubbaseDepth", vLeftSubbaseDepth)
        oParamsDouble.Add("LeftPave2Extension", vLeftPave2Extension)
        oParamsDouble.Add("LeftBaseExtension", vLeftBaseExtension)
        oParamsDouble.Add("RightPave1Depth", vRightPave1Depth)
        oParamsDouble.Add("RightPave2Depth", vRightPave2Depth)
        oParamsDouble.Add("RightBaseDepth", vRightBaseDepth)
        oParamsDouble.Add("RightSubbaseDepth", vRightSubbaseDepth)
        oParamsDouble.Add("RightPave2Extension", vRightPave2Extension)
        oParamsDouble.Add("RightBaseExtension", vRightBaseExtension)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        sPointCodeArray(1, 0) = Codes.Crown.Code
        sPointCodeArray(2, 0) = Codes.EPS.Code
        sPointCodeArray(3, 0) = Codes.EPS.Code
        sPointCodeArray(4, 0) = Codes.Median.Code
        sPointCodeArray(5, 0) = Codes.Median.Code
        sPointCodeArray(6, 0) = Codes.EPSPave1.Code
        sPointCodeArray(7, 0) = Codes.EPSPave1.Code
        sPointCodeArray(10, 0) = Codes.EPSPave2.Code
        sPointCodeArray(11, 0) = Codes.EPSPave2.Code
        sPointCodeArray(14, 0) = Codes.EPSBase.Code
        sPointCodeArray(15, 0) = Codes.EPSBase.Code


        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Median.Code
        sLinkCodeArray(2, 0) = Codes.Top.Code
        sLinkCodeArray(17, 0) = Codes.Top.Code
        sLinkCodeArray(17, 1) = Codes.Median.Code
        sLinkCodeArray(18, 0) = Codes.Top.Code

        sLinkCodeArray(3, 0) = Codes.Barrier.Code
        sLinkCodeArray(4, 0) = Codes.Barrier.Code
        sLinkCodeArray(5, 0) = Codes.Barrier.Code
        sLinkCodeArray(6, 0) = Codes.Barrier.Code
        sLinkCodeArray(7, 0) = Codes.Barrier.Code
        sLinkCodeArray(19, 0) = Codes.Barrier.Code
        sLinkCodeArray(20, 0) = Codes.Barrier.Code
        sLinkCodeArray(21, 0) = Codes.Barrier.Code
        sLinkCodeArray(22, 0) = Codes.Barrier.Code
        sLinkCodeArray(23, 0) = Codes.Barrier.Code

        sLinkCodeArray(8, 0) = Codes.Top.Code
        sLinkCodeArray(8, 1) = Codes.Pave.Code
        sLinkCodeArray(24, 0) = Codes.Top.Code
        sLinkCodeArray(24, 1) = Codes.Pave.Code
        sLinkCodeArray(9, 0) = Codes.Pave1.Code
        sLinkCodeArray(25, 0) = Codes.Pave1.Code
        sLinkCodeArray(10, 0) = Codes.Pave2.Code
        sLinkCodeArray(26, 0) = Codes.Pave2.Code
        sLinkCodeArray(11, 0) = Codes.Base.Code
        sLinkCodeArray(27, 0) = Codes.Base.Code
        sLinkCodeArray(12, 0) = Codes.SubBase.Code
        sLinkCodeArray(14, 0) = Codes.SubBase.Code
        sLinkCodeArray(16, 0) = Codes.SubBase.Code

        sShapeCodeArray(1) = Codes.Pave1.Code
        sShapeCodeArray(2) = Codes.Pave2.Code
        sShapeCodeArray(3) = Codes.Base.Code
        sShapeCodeArray(4) = Codes.SubBase.Code
        sShapeCodeArray(5) = Codes.Barrier.Code
        sShapeCodeArray(6) = Codes.Barrier.Code
        sShapeCodeArray(7) = Codes.Pave1.Code
        sShapeCodeArray(8) = Codes.Pave2.Code
        sShapeCodeArray(9) = Codes.Base.Code
    End Sub
End Class

