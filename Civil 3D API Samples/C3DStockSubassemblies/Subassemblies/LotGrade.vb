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

Public Class LotGrade
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LotGrade
    '
    '   Description: The LotGradeLane subassembly is used to grade lots from a Right of Way line . The lot grade
    '          assembly tool needs to start at the right of way and much like the basic lane transition will hold
    '          grade and change offset to the middle of the lot at a default slope of 1%.The value of the slope can be input by the user.
    '                At the middle of the lot will be an alignment with no profile. So the assembly will be a link
    '          from right of way to that mid lot alignment at 1% slope. Then the mid lot alignment will link to
    '          the back of lot which is a fixed elevation. Ex. 74.00' We need to maintain a min slope of 1% on
    '          the back half of the lot as well. So there needs to be a rule in place if the front of the lot
    '          grade at 1% slope does not allow for a minimum slope of 1% for the back half of the lot then the
    '          back half of the lot grade needs to change to 1% and the front half lot grade needs to go steeper.
    '
    ' Logical Names: Name            Type          Optional    Default value    Description
    '                --------------------------------------------------------------
    '                MiddleOffset    Alignment      yes         none       used to override the fixed Inside Width and tie the middle-of -way to an offset alignment.
    '                EdgeOffset      Alignment      yes         none       used to override the fixed Outside Width and tie the edge-of -way to an offset alignment.
    '                EdgeElevation   Profile        no          none       used to override the fixed elevation and tie the edge-of -way to an offset profile
    '
    '    Parameters: Name            Type     Optional    Default Value    Description
    '                ------------------------------------------------------------------
    '                Side            long     yes        g_iRight           specifies side to place SA on
    '                InsideWidth     double   yes        12.0               width of inside lane
    '                OutsideWidth    double   yes        12.0               width of outside lane
    '                MidSlope        double   yes        1.0%               Minimun slope for outside width of the lane

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const c_iSideDefault = Utilities.Right
    Private Const c_dInsideWidthDefault = 12.0#
    Private Const c_dOutsideWidthDefault = 12.0#
    Private Const c_dMinSlope = 0.01

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the roadway state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("MiddleOffset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "9990"

        oParamLong = oParamsLong.Add("EdgeOffset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "9991"

        oParamLong = oParamsLong.Add("EdgeElevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "9992"

    End Sub

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the roadway state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        oParamsLong.Add(Utilities.Side, c_iSideDefault)
        oParamsDouble.Add("InsideWidth", c_dInsideWidthDefault)
        oParamsDouble.Add("OutsideWidth", c_dOutsideWidthDefault)
        oParamsDouble.Add("MinSlope", c_dMinSlope)

    End Sub


    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        ' Retrieve parameter buckets from the roadway state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsPoint As ParamPointCollection
        oParamsPoint = corridorState.ParamsPoint


        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = c_iSideDefault
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '---------------------------------------------------------
        ' LotGrade dimensions

        Dim vInsideWidth As Double
        Try
            vInsideWidth = oParamsDouble.Value("InsideWidth")
        Catch
            vInsideWidth = c_dInsideWidthDefault
        End Try


        Dim vOutsideWidth As Double
        Try
            vOutsideWidth = oParamsDouble.Value("OutsideWidth")
        Catch
            vOutsideWidth = c_dOutsideWidthDefault
        End Try


        Dim vMinSlope As Double
        Try
            vMinSlope = oParamsDouble.Value("MinSlope")
        Catch
            vMinSlope = c_dMinSlope
        End Try


        '---------------------------------------------------------
        ' Check user input
        If vInsideWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "InsideWidth", "LotGrade")
            vInsideWidth = c_dInsideWidthDefault
        End If

        If vOutsideWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "OutsideWidth", "LotGrade")
            vOutsideWidth = c_dOutsideWidthDefault
        End If

        If vMinSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MinSlope", "LotGrade")
            vMinSlope = c_dMinSlope
        End If


        ' Calculate the current alignment and origin according to the assembly offset
        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)


        '---------------------------------------------------------
        ' Get alignment and profile we're currently working from

        Dim oMiddleOffsetTarget As WidthOffsetTarget = Nothing
        Dim oEdgeOffsetTarget As WidthOffsetTarget = Nothing
        Dim oEdgeElevationTarget As SlopeElevationTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        Dim dOffsetToTargetHA As Double


        Dim dEdgeHeight As Double  'relative height to origin point's elevation
        dEdgeHeight = 0.0#

        If corridorState.Mode = CorridorMode.Design Then

            Try
                oMiddleOffsetTarget = oParamsOffsetTarget.Value("MiddleOffset")
            Catch
                oMiddleOffsetTarget = Nothing
            End Try

            If Not oMiddleOffsetTarget Is Nothing Then
                'get offset to targetHA
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, corridorState.CurrentStation, oMiddleOffsetTarget, Utilities.GetSide(vSide), dOffsetToTargetHA, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "MiddleOffset", "LotGrade")
                    dOffsetToTargetHA = vInsideWidth + oOrigin.Offset
                End If
                vInsideWidth = Abs(dOffsetToTargetHA) - Abs(oOrigin.Offset)
                If vInsideWidth <= 0 Then
                    Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "InsideWidth", "LotGrade")
                    vInsideWidth = c_dInsideWidthDefault
                End If
            End If

            Try
                oEdgeOffsetTarget = oParamsOffsetTarget.Value("EdgeOffset")
            Catch
                oEdgeOffsetTarget = Nothing
            End Try

            If Not oEdgeOffsetTarget Is Nothing Then
                'get offset to targetHA
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, corridorState.CurrentStation, oEdgeOffsetTarget, Utilities.GetSide(vSide), dOffsetToTargetHA, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "EdgeOffset", "LotGrade")
                    dOffsetToTargetHA = vInsideWidth + vOutsideWidth + oOrigin.Offset
                End If
                vOutsideWidth = Abs(dOffsetToTargetHA) - Abs(oOrigin.Offset) - vInsideWidth
                If vOutsideWidth <= 0 Then
                    Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "OutsideWidth", "LotGrade")
                    vOutsideWidth = c_dOutsideWidthDefault
                End If
            End If

            Try
                oEdgeElevationTarget = oParamsElevationTarget.Value("EdgeElevation")
            Catch
                oEdgeElevationTarget = Nothing
            End Try

            If Not oEdgeElevationTarget Is Nothing Then
                'get elevation on profile      
                Try
                    dEdgeHeight = oEdgeElevationTarget.GetElevation(oCurrentAlignmentId, corridorState.CurrentStation, Utilities.GetSide(vSide)) - oOrigin.Elevation
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "EdgeElevation", "LotGrade")
                    'GoTo ErrorHandler
                End Try
            Else
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "EdgeElevation", "LotGrade")
                'GoTo ErrorHandler
                Return
            End If

        End If

        '---------------------------------------------------------
        ' Create the subassembly points

        ' On Error GoTo ErrorHandler

        Dim oRoadwayPoints As PointCollection
        oRoadwayPoints = corridorState.Points

        Dim dX As Double
        Dim dY As Double

        dX = 0.0#
        dY = 0.0#
        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point

        oPoint1 = oRoadwayPoints.Add(dX, dY, Codes.Crown.Code)
        oPoint3 = oRoadwayPoints.Add(dFlip * (vInsideWidth + vOutsideWidth), dEdgeHeight, Codes.ETW.Code)


        Dim dTempSlope As Double

        dTempSlope = (vInsideWidth * vMinSlope - dEdgeHeight) / vOutsideWidth
        If dTempSlope < vMinSlope Then
            dX = dFlip * vInsideWidth
            dY = oPoint3.Elevation + vOutsideWidth * vMinSlope
        Else
            dX = dFlip * vInsideWidth
            dY = vInsideWidth * vMinSlope
        End If
        oPoint2 = oRoadwayPoints.Add(dX, dY, Codes.Hinge.Code)

        '---------------------------------------------------------
        ' Create the subassembly links

        Dim oRoadwayLinks As LinkCollection
        oRoadwayLinks = corridorState.Links

        Dim oPoint(1) As Point
        Dim oLink(1) As Link

        oPoint(0) = oPoint1
        oPoint(1) = oPoint2
        oLink(0) = oRoadwayLinks.Add(oPoint, Codes.Top.Code)
        oLink(0).Codes.TryAdd(Codes.Lot.Code)

        oPoint(0) = oPoint2
        oPoint(1) = oPoint3
        oLink(1) = oRoadwayLinks.Add(oPoint, Codes.Top.Code)
        oLink(1).Codes.TryAdd(Codes.Lot.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("InsideWidth", vInsideWidth)
        oParamsDouble.Add("OutsideWidth", vOutsideWidth)
        oParamsDouble.Add("MinSlope", vMinSlope)

    End Sub

End Class



