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


Public Class ShoulderExtendAll
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ShoulderExtendAll
    '
    '   Description: The ShoulderExtendAll subassembly is used to insert a paved shoulder, with all pavement, base, and subbase layers extended to the shoulder daylight slope.
    '
    ' Logical Names: Name                 Type       Optional   Default value    Description
    '                -------------------------------------------------------------------------------------
    '                Shoulder Width       Alignment  yes        none             Alignment to define Shoulder Width
    '
    '    Parameters: Name               Type    Optional    Default Value    Description
    '                -----------------------------------------------------------------------
    '                InsertLeft         long    yes         kRight          Side of Shoulder
    '                ShoulderWidth      double  yes         8.0             Shoulder Width
    '                UseSuperelevationSlope  long No        0               Specifies to use slope from superelevation specification defined on the baseline alignment.
    '                                                                       List of options (a) No (b) Left Outside Shoulder (c) Left Inside Shoulder (d) Right Inside Shoulder (e) Right Outside Shoulder
    '                ShoulderSlope      double  yes         -0.02           Default cross slope of the shape surface. This value is used if superelevation slope is not used or is not specified for the baseline alignment.
    '                HoldDaylightSlope  long    yes         True            Hold Daylight Slope
    '                DaylightSlope      double  yes         0.25(4:1)       The value of the fixed slope of the daylight link, used if “hold slope?option is used
    '                DaylightWidth      double  yes         5.4             The value of the fixed width of the daylight link ?used if “hold width?option is used
    '                SuperelevateSubBase  long  No          False           Specifies to use shoulder superelevation  slope to subbase.
    '                                                                       List of options (a) Yes (b) No
    '                SubbaseSlope       double  yes         -0.02           Default cross slope of the shape surface. This value is used if superelevation slope is not used or is not specified for the baseline alignment.
    '                Pave1Depth         double  yes         0.083           Pave1 Depth
    '                Pave2Depth         double  yes         0.083           Pave2 Depth
    '                BaseDepth          double  yes         0.333           Base Depth
    '                SubbaseDepth       double  yes         1.0             Subbase Depth
    '
    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const SideDefault = Utilities.Right
    Private Const ShoulderWidthDefatult = 8.0#
    Private Const UseSuperelevationSlopeDefault = 0
    Private Const ShoulderSlopeDefault = -0.02
    Private Const HoldDaylightSlopeDefault = Utilities.ITrue
    Private Const DaylightSlopeDefault = 0.25
    Private Const DaylightWidthDefault = 5.4#
    Private Const SuperelevateSubBase = Utilities.IFalse
    Private Const SubbaseSlopeDefault = -0.02
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.333
    Private Const SubbaseDepthDefault = 1.0#

    Private Const SumOfPoints = 10
    Private Const SumOfLinks = 14
    Private Const SumOfShapes = 4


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

        ' Add the logical names we use in this script
        oParamLong = oParamsLong.Add("TargetHA", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "7490"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler ''

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("ShoulderWidth", ShoulderWidthDefatult)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDefault)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("ShoulderSlope", ShoulderSlopeDefault)
        oParamsLong.Add("HoldDaylightSlope", HoldDaylightSlopeDefault)
        oParamsDouble.Add("DaylightSlope", DaylightSlopeDefault)
        oParamsDouble.Add("DaylightWidth", DaylightWidthDefault)
        oParamsLong.Add("SuperelevateSubBase", SuperelevateSubBase)
        oParamsDouble.Add("SubbaseSlope", SubbaseSlopeDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)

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
        oParam = oParamsDouble.Add("Shoulder Width", ShoulderWidthDefatult)
        oParam.DisplayName = "7409"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Shoulder Slope", ShoulderSlopeDefault)
        oParam.DisplayName = "7411"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Slope", 0)
        oParam.DisplayName = "7480"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "7481"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "7482"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the SideSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim vShoulderWidth As Double
        Try
            vShoulderWidth = oParamsDouble.Value("ShoulderWidth")
        Catch
            vShoulderWidth = ShoulderWidthDefatult
        End Try

        If vShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ShoulderWidth", "ShoulderExtendAll")
            vShoulderWidth = ShoulderWidthDefatult
        End If


        Dim vUseSuperelevationSlope As Long
        Try
            vUseSuperelevationSlope = oParamsLong.Value("UseSuperelevationSlope")
        Catch
            vUseSuperelevationSlope = UseSuperelevationSlopeDefault
        End Try

        Dim vShoulderSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vShoulderSlopeDirection = oParamsLong.Value("ShoulderSlopeDirection")
        Catch
            vShoulderSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vShoulderSlope As Double
        Try
            vShoulderSlope = oParamsDouble.Value("ShoulderSlope")
        Catch
            vShoulderSlope = ShoulderSlopeDefault
        End Try


        Dim vHoldDaylightSlope As Long
        Try
            vHoldDaylightSlope = oParamsLong.Value("HoldDaylightSlope")
        Catch
            vHoldDaylightSlope = HoldDaylightSlopeDefault
        End Try


        Dim vDaylightSlope As Double
        Try
            vDaylightSlope = oParamsDouble.Value("DaylightSlope")
        Catch
            vDaylightSlope = DaylightSlopeDefault
        End Try
        If vDaylightSlope <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DaylightSlope", "ShoulderExtendAll")
            vDaylightSlope = DaylightSlopeDefault
        End If


        Dim vDaylightWidth As Double
        Try
            vDaylightWidth = oParamsDouble.Value("DaylightWidth")
        Catch
            vDaylightWidth = DaylightWidthDefault
        End Try
        If vDaylightWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DaylightWidth", "ShoulderExtendAll")
            vDaylightWidth = DaylightWidthDefault
        End If

        Dim vSuperelevateSubBase As Long
        Try
            vSuperelevateSubBase = oParamsLong.Value("SuperelevateSubBase")
        Catch
            vSuperelevateSubBase = SuperelevateSubBase
        End Try


        Dim vSubbaseSlope As Double
        Try
            vSubbaseSlope = oParamsDouble.Value("SubbaseSlope")
        Catch
            vSubbaseSlope = SubbaseSlopeDefault
        End Try


        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1DepthShould", "ShoulderExtendAll")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "ShoulderExtendAll")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try


        If vBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "ShoulderExtendAll")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "ShoulderExtendAll")
            vSubbaseDepth = SubbaseDepthDefault
        End If


        ' flip about Y-axis
        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignmentId As ObjectId

        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
        '---------------------------------------------------------

        ' Get runtime logical assignment ("Left Median Width" & "Right Median Width")
        If corridorState.Mode = CorridorMode.Layout Then
        Else
            '---------------------------------------------------------
            ' Get profile we're currently working from
            Dim oShoulderWidthTarget As WidthOffsetTarget

            Try
                oShoulderWidthTarget = oParamsOffsetTarget.Value("TargetHA")
            Catch
                oShoulderWidthTarget = Nothing
            End Try

            If Not oShoulderWidthTarget Is Nothing Then

                Dim dOffsetToThisAlignment As Double
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oShoulderWidthTarget, Utilities.GetSide(vSide), dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA", "ShoulderExtendAll")
                    dOffsetToThisAlignment = dFlip * vShoulderWidth + oOrigin.Offset
                End If

                If vSide = Utilities.Left Then
                    vShoulderWidth = oOrigin.Offset - dOffsetToThisAlignment
                    ' Judge whether or not the left alignment is left to the base alignment
                    If dOffsetToThisAlignment > oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftMedianWidth", "ShoulderExtendAll")
                        Exit Sub
                    End If
                Else
                    vShoulderWidth = dOffsetToThisAlignment - oOrigin.Offset
                    ' Judge whether or not the right alignment is right to the base alignment
                    If dOffsetToThisAlignment < oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightMedianWidth", "ShoulderExtendAll")
                        Exit Sub
                    End If
                End If
            End If
        End If

        ' Get Shoulder Slope and Subbase Slope
        Dim dShoulderSlope As Double
        Dim dSubbaseSlope As Double
        dShoulderSlope = vShoulderSlope
        dSubbaseSlope = vSubbaseSlope
        'both slopes are in % format

        If corridorState.Mode = CorridorMode.Layout Then
            dShoulderSlope = vShoulderSlope
            dSubbaseSlope = vSubbaseSlope
        Else
            If nVersion < 2012 Then
                If vUseSuperelevationSlope = 0 Then
                    dShoulderSlope = vShoulderSlope
                ElseIf vUseSuperelevationSlope = 1 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, CBool((vSide = Utilities.Left)))
                    Catch
                    End Try
                Else
                    Try
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, CBool((vSide = Utilities.Left)))
                    Catch
                    End Try
                End If
            Else ' R2012 0 - No, 1 - Left Outside Shoulder, 2 - Left Inside Shoulder, 3 - Right Inside Shoulder, 4 - Right Outside Shoulder
                If vUseSuperelevationSlope = 0 Then
                    dShoulderSlope = vShoulderSlope
                ElseIf vUseSuperelevationSlope = 1 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Outside Shoulder
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 2 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Inside Shoulder
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 3 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Inside Shoulder
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 4 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Outside Shoulder
                    Catch
                    End Try
                End If
            End If

            If vSuperelevateSubBase = Utilities.ITrue Then
                dSubbaseSlope = dShoulderSlope
            Else
                dSubbaseSlope = vSubbaseSlope
            End If
        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dShoulderSlope = -dShoulderSlope
            dSubbaseSlope = -dSubbaseSlope
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler

        ' Define codes for points and links
        Dim sPointCodeArray(0 To SumOfPoints, 0) As String
        Dim sLinkCodeArray(0 To SumOfLinks, 0 To 1) As String
        Dim sShapeCodeArray(0 To SumOfShapes) As String
        FillCodesFromTable(sPointCodeArray, sLinkCodeArray, sShapeCodeArray)

        '---------------------------------------------------------
        ' Create the subassembly points

        ' Define point array
        Dim dHorzArray(0 To SumOfPoints) As Double
        Dim dVertArray(0 To SumOfPoints) As Double

        'from 1 to c_nSumOfPoints corresponding to P1 to P15
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        dHorzArray(2) = dHorzArray(1) + dFlip * vShoulderWidth
        dVertArray(2) = dVertArray(1) + vShoulderWidth * dShoulderSlope

        dHorzArray(3) = dHorzArray(1)
        dVertArray(3) = dVertArray(1) - vPave1Depth

        dHorzArray(5) = dHorzArray(3)
        dVertArray(5) = dVertArray(3) - vPave2Depth

        dHorzArray(7) = dHorzArray(5)
        dVertArray(7) = dVertArray(5) - vBaseDepth

        dHorzArray(9) = dHorzArray(7)
        dVertArray(9) = dVertArray(7) - vSubbaseDepth

        Dim dDaylightSlope As Double
        Dim dDaylightWidth As Double
        If vHoldDaylightSlope = Utilities.ITrue Then
            dDaylightSlope = -vDaylightSlope
            dDaylightWidth = Abs((-dVertArray(9) + dVertArray(2) - (dHorzArray(2) - dHorzArray(9)) * dFlip * dSubbaseSlope) / (-dDaylightSlope + dSubbaseSlope))
        Else
            dDaylightWidth = vDaylightWidth
            dDaylightSlope = (dVertArray(9) + (vShoulderWidth + dDaylightWidth) * dSubbaseSlope - dVertArray(2)) / dDaylightWidth
        End If

        dHorzArray(10) = dHorzArray(2) + dFlip * dDaylightWidth
        dVertArray(10) = dVertArray(9) + (dHorzArray(10) - dHorzArray(9)) * dSubbaseSlope * dFlip

        dVertArray(4) = dVertArray(2) - vPave1Depth * dDaylightSlope / (dDaylightSlope - dShoulderSlope)
        dHorzArray(4) = dHorzArray(2) - dFlip * vPave1Depth / (dDaylightSlope - dShoulderSlope)

        dVertArray(6) = dVertArray(4) - vPave2Depth * dDaylightSlope / (dDaylightSlope - dShoulderSlope)
        dHorzArray(6) = dHorzArray(4) - dFlip * vPave2Depth / (dDaylightSlope - dShoulderSlope)

        dVertArray(8) = dVertArray(6) - vBaseDepth * dDaylightSlope / (dDaylightSlope - dShoulderSlope)
        dHorzArray(8) = dHorzArray(6) - dFlip * vBaseDepth / (dDaylightSlope - dShoulderSlope)

        ' Set Outputparameters
        Dim oParamDouble As ParamDouble
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Width", vShoulderWidth)
            oParamDouble.DisplayName = "7409"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        Catch
        End Try
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Slope", dShoulderSlope)
            oParamDouble.DisplayName = "7411"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try
        Try
            ' Fix defect#815807. The value of "Daylight Slope" should not be inversed.
            oParamDouble = oParamsDouble.Add("Daylight Slope", -Abs(dDaylightSlope))
            oParamDouble.DisplayName = "7480"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdSlope
        Catch
        End Try

        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", dHorzArray(10) + oOrigin.Offset)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7481"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Daylight Elevation", dVertArray(10) + oOrigin.Elevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7482"
            oParam.Access = ParamAccessType.Output
        End If


        ' Add points to corridorState.Points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        '----------------------------------------------------------------
        ' Add points with codes
        Dim oPointArray(0 To SumOfPoints) As Point
        Dim i As Integer
        For i = 1 To SumOfPoints
            oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i, 0))
        Next

        '---------------------------------------------------------
        ' Create the subassembly links

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkArray(0 To SumOfLinks) As Link
        Dim oLinkPointArray(1) As Point

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(1).Codes.TryAdd(Codes.Top.Code)
            oLinkArray(1).Codes.TryAdd(Codes.Pave.Code)
        End If

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(3).Codes.TryAdd(Codes.Pave.Code)
        End If

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(4).Codes.TryAdd(Codes.Pave1.Code)
        End If

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(6).Codes.TryAdd(Codes.Pave1.Code)
        End If

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(7).Codes.TryAdd(Codes.Pave2.Code)
        End If

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(9).Codes.TryAdd(Codes.Pave2.Code)
        End If

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(10).Codes.TryAdd(Codes.Base.Code)
        End If

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(9)
        oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(12).Codes.TryAdd(Codes.Base.Code)
        End If

        oLinkPointArray(0) = oPointArray(9)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(13).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(13).Codes.TryAdd(Codes.SubBase.Code)
        End If

        ' Add L14 according to the new spec.
        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(14).Codes.TryAdd(Codes.Top.Code)
            oLinkArray(14).Codes.TryAdd(Codes.Slope_Link.Code)
        End If


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oTempLinks(3) As Link

        ' Shape1
        oTempLinks(0) = oLinkArray(1)
        oTempLinks(1) = oLinkArray(3)
        oTempLinks(2) = oLinkArray(4)
        oTempLinks(3) = oLinkArray(2)
        corridorShapes.Add(oTempLinks, Codes.Pave1.Code)

        ' Shape2
        oTempLinks(0) = oLinkArray(4)
        oTempLinks(1) = oLinkArray(6)
        oTempLinks(2) = oLinkArray(7)
        oTempLinks(3) = oLinkArray(5)
        corridorShapes.Add(oTempLinks, Codes.Pave2.Code)

        ' Shape3
        oTempLinks(0) = oLinkArray(7)
        oTempLinks(1) = oLinkArray(9)
        oTempLinks(2) = oLinkArray(10)
        oTempLinks(3) = oLinkArray(8)
        corridorShapes.Add(oTempLinks, Codes.Base.Code)

        ' Shape4
        oTempLinks(0) = oLinkArray(10)
        oTempLinks(1) = oLinkArray(12)
        oTempLinks(2) = oLinkArray(13)
        oTempLinks(3) = oLinkArray(11)
        corridorShapes.Add(oTempLinks, Codes.SubBase.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("ShoulderWidth", vShoulderWidth)
        oParamsLong.Add("UseSuperelevationSlope", vUseSuperelevationSlope)
        oParamsDouble.Add("ShoulderSlope", vShoulderSlope) ' Note: the meaning of the parameter is default value.
        oParamsLong.Add("HoldDaylightSlope", vHoldDaylightSlope)
        oParamsDouble.Add("DaylightSlope", vDaylightSlope) ' Note: the meaning of the parameter is default value.
        oParamsDouble.Add("DaylightWidth", vDaylightWidth) ' Note: the meaning of the parameter is default value.
        oParamsLong.Add("SuperelevateSubBase", vSuperelevateSubBase)
        oParamsDouble.Add("SubbaseSlope", vSubbaseSlope) ' Note: the meaning of the parameter is default value.
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        ''*********************************************************
        'On Error GoTo ErrorHandler

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If

        sPointCodeArray(1, 0) = ""
        sPointCodeArray(2, 0) = Codes.EPS.Code
        sPointCodeArray(3, 0) = ""
        sPointCodeArray(4, 0) = Codes.EPSPave1.Code
        sPointCodeArray(5, 0) = ""
        sPointCodeArray(6, 0) = Codes.EPSPave2.Code
        sPointCodeArray(7, 0) = ""
        sPointCodeArray(8, 0) = Codes.EPSBase.Code
        sPointCodeArray(9, 0) = ""
        sPointCodeArray(10, 0) = Codes.DaylightSub.Code

    End Sub

End Class
