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


Public Class ShoulderWithSubbaseInterlaced
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ShoulderWithSubbaseInterlaced
    '
    '   Description: The ShoulderWithSubbaseInterlaced subassembly is used to insert a paved shoulder, with all pavement, base, and subbase layers extended to the shoulder daylight slope.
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
    '                DaylightSlope      double  yes         0.25(4:1)       The value of the fixed slope of the daylight link, used if “hold slope option is used.
    '                DaylightWidth      double  yes         5.4             The value of the fixed width of the daylight link, used if “hold width option is used.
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
    Private Const ShoulderWidthDefault = 8.0#
    Private Const UseSuperelevationSlopeDefault = 0
    Private Const DefaultShoulderSlopeDefault = -0.04
    Private Const HoldDaylightSlopeDefault = Utilities.ITrue
    Private Const DaylightSlopeDefault = 0.25
    Private Const DaylightWidthDefault = 5.4
    'Private Const SuperelevateSubBase = Utilities.IFalse
    Private Const SubbaseSuperelevationDefault = 0
    Private Const DefaultSubbaseSlopeDefault = -0.04
    Private Const Pave1DepthDefault = 0.083
    Private Const GapPave1Pave2Default = 0.0
    Private Const Pave2DepthDefault = 0.083
    Private Const Pave2TrimDefault = 1.32
    Private Const GapPave2BaseDefault = 0.033
    Private Const BaseDepthDefault = 0.333
    Private Const BaseTrimDefault = 1.32
    Private Const SubbaseDepthDefault = 1.0#
    Private Const TopsoilThicknessDefault = 0.0
    Private Const TopsoilShapeCodeDefault = "Topsoil"
    Private Const Pave1ShapeCodeDefault = "Pave1"
    Private Const Pave2ShapeCodeDefault = "Pave2"

    Private Const SumOfPoints = 16
    Private Const SumOfLinks = 20
    Private Const SumOfShapes = 5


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
        oParamLong = oParamsLong.Add("ShoulderWidth", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "9790"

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

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("ShoulderWidth", ShoulderWidthDefault)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDefault)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("DefaultShoulderSlope", DefaultShoulderSlopeDefault)
        oParamsLong.Add("SubbaseDaylightType", HoldDaylightSlopeDefault)
        oParamsDouble.Add("DaylightSlope", DaylightSlopeDefault)
        oParamsDouble.Add("DaylightWidth", DaylightWidthDefault)
        oParamsLong.Add("SubbaseSuperelevation", SubbaseSuperelevationDefault)
        oParamsDouble.Add("DefaultSubbaseSlope", DefaultSubbaseSlopeDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("GapPave1Pave2", GapPave1Pave2Default)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("Pave2Trim", Pave2TrimDefault)
        oParamsDouble.Add("GapPave2Base", GapPave2BaseDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("BaseTrim", BaseTrimDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)
        oParamsDouble.Add("TopsoilThickness", TopsoilThicknessDefault)
        oParamsString.Add("TopsoilShapeCode", TopsoilShapeCodeDefault)
        oParamsString.Add("Pave1ShapeCode", Pave1ShapeCodeDefault)
        oParamsString.Add("Pave2ShapeCode", Pave2ShapeCodeDefault)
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
        oParam = oParamsDouble.Add("Shoulder Width", ShoulderWidthDefault)
        oParam.DisplayName = "9709"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Shoulder Slope", DefaultShoulderSlopeDefault)
        oParam.DisplayName = "9756"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Slope", 0)
        oParam.DisplayName = "9780"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "9781"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "9782"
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

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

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
            vShoulderWidth = ShoulderWidthDefault
        End Try

        If vShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ShoulderWidth", "ShoulderWithSubbaseInterlaced")
            vShoulderWidth = ShoulderWidthDefault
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

        Dim vDefaultShoulderSlope As Double
        Try
            vDefaultShoulderSlope = oParamsDouble.Value("DefaultShoulderSlope")
        Catch
            vDefaultShoulderSlope = DefaultShoulderSlopeDefault
        End Try


        Dim vHoldDaylightSlope As Long
        Try
            vHoldDaylightSlope = oParamsLong.Value("SubbaseDaylightType")
        Catch
            vHoldDaylightSlope = HoldDaylightSlopeDefault
        End Try


        Dim vDaylightSlope As Double
        Try
            vDaylightSlope = oParamsDouble.Value("DaylightSlope")
        Catch
            vDaylightSlope = DaylightSlopeDefault
        End Try

        If vDaylightSlope < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DaylightSlope", "ShoulderWithSubbaseInterlaced")
            vDaylightSlope = DaylightSlopeDefault
        End If

        Dim vDaylightWidth As Double
        Try
            vDaylightWidth = oParamsDouble.Value("DaylightWidth")
        Catch
            vDaylightWidth = DaylightWidthDefault
        End Try

        If vDaylightWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DaylightWidth", "ShoulderWithSubbaseInterlaced")
            vDaylightWidth = DaylightWidthDefault
        End If

        Dim vSubbaseSuperelevation As Long
        Try
            vSubbaseSuperelevation = oParamsLong.Value("SubbaseSuperelevation")
        Catch
            vSubbaseSuperelevation = SubbaseSuperelevationDefault
        End Try


        Dim vDefaultSubbaseSlope As Double
        Try
            vDefaultSubbaseSlope = oParamsDouble.Value("DefaultSubbaseSlope")
        Catch
            vDefaultSubbaseSlope = DefaultSubbaseSlopeDefault
        End Try


        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try

        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "ShoulderWithSubbaseInterlaced")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vGapPave1Pave2 As Double
        Try
            vGapPave1Pave2 = oParamsDouble.Value("GapPave1Pave2")
        Catch
            vGapPave1Pave2 = GapPave1Pave2Default
        End Try

        If vGapPave1Pave2 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "GapPave1Pave2", "ShoulderWithSubbaseInterlaced")
            vGapPave1Pave2 = GapPave1Pave2Default
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try

        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "ShoulderWithSubbaseInterlaced")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vPave2Trim As Double
        Try
            vPave2Trim = oParamsDouble.Value("Pave2Trim")
        Catch
            vPave2Trim = Pave2TrimDefault
        End Try

        If vPave2Trim < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Trim", "ShoulderWithSubbaseInterlaced")
            vPave2Trim = Pave2TrimDefault
        End If

        Dim vGapPave2Base As Double
        Try
            vGapPave2Base = oParamsDouble.Value("GapPave2Base")
        Catch
            vGapPave2Base = GapPave2BaseDefault
        End Try

        If vGapPave2Base < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "GapPave2Base", "ShoulderWithSubbaseInterlaced")
            vGapPave2Base = GapPave2BaseDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try

        If vBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "ShoulderWithSubbaseInterlaced")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vBaseTrim As Double
        Try
            vBaseTrim = oParamsDouble.Value("BaseTrim")
        Catch
            vBaseTrim = BaseTrimDefault
        End Try

        If vBaseTrim < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseTrim", "ShoulderWithSubbaseInterlaced")
            vBaseTrim = BaseTrimDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "ShoulderWithSubbaseInterlaced")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        Dim vTopsoilThickness As Double
        Try
            vTopsoilThickness = oParamsDouble.Value("TopsoilThickness")
        Catch
            vTopsoilThickness = TopsoilThicknessDefault
        End Try

        If vTopsoilThickness < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "TopsoilThickness", "ShoulderWithSubbaseInterlaced")
            vTopsoilThickness = TopsoilThicknessDefault
        End If

        Dim vTopsoilShapeCode As String
        Try
            vTopsoilShapeCode = oParamsString.Value("TopsoilShapeCode")
        Catch
            vTopsoilShapeCode = TopsoilShapeCodeDefault
        End Try

        Dim vPave1ShapeCode As String
        Try
            vPave1ShapeCode = oParamsString.Value("Pave1ShapeCode")
        Catch
            vPave1ShapeCode = Pave1ShapeCodeDefault
        End Try

        Dim vPave2ShapeCode As String
        Try
            vPave2ShapeCode = oParamsString.Value("Pave2ShapeCode")
        Catch
            vPave2ShapeCode = Pave2ShapeCodeDefault
        End Try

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


        ' Get runtime logical assignment
        If corridorState.Mode = CorridorMode.Layout Then
        Else
            '---------------------------------------------------------
            ' Get offset target we're currently working from
            Dim oShoulderWidthTarget As WidthOffsetTarget

            Try
                oShoulderWidthTarget = oParamsOffsetTarget.Value("ShoulderWidth")
            Catch
                oShoulderWidthTarget = Nothing
            End Try

            If Not oShoulderWidthTarget Is Nothing Then

                Dim dOffsetToThisAlignment As Double
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oShoulderWidthTarget, Utilities.GetSide(vSide), dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "ShoulderWidth", "ShoulderWithSubbaseInterlaced")
                    dOffsetToThisAlignment = dFlip * vShoulderWidth + oOrigin.Offset
                End If

                If vSide = Utilities.Left Then
                    vShoulderWidth = oOrigin.Offset - dOffsetToThisAlignment
                    ' Judge whether or not the left alignment is left to the base alignment
                    If dOffsetToThisAlignment > oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "ShoulderWidth", "ShoulderWithSubbaseInterlaced")
                        Exit Sub
                    End If
                Else
                    vShoulderWidth = dOffsetToThisAlignment - oOrigin.Offset
                    ' Judge whether or not the right alignment is right to the base alignment
                    If dOffsetToThisAlignment < oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "ShoulderWidth", "ShoulderWithSubbaseInterlaced")
                        Exit Sub
                    End If
                End If
            End If
        End If

        '----------------------------------------------------------------------------
        ' Get Shoulder Slope and Subbase Slope
        Dim dShoulderSlope As Double
        Dim dSubbaseSlope As Double
        dShoulderSlope = vDefaultShoulderSlope
        dSubbaseSlope = vDefaultSubbaseSlope
        'both slopes are in % format
        If corridorState.Mode = CorridorMode.Layout Then
            dShoulderSlope = vDefaultShoulderSlope
            dSubbaseSlope = vDefaultSubbaseSlope
        Else
            If nVersion < 2012 Then
                Try
                    If vUseSuperelevationSlope = 0 Then
                        dShoulderSlope = vDefaultShoulderSlope
                    ElseIf vUseSuperelevationSlope = 1 Then
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, CBool((vSide = Utilities.Left)))
                    Else
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, CBool((vSide = Utilities.Left)))
                    End If
                Catch
                End Try
            Else ' R2012 0 - No, 1 - Left Outside Shoulder, 2 - Left Inside Shoulder, 3 - Right Inside Shoulder, 4 - Right Outside Shoulder
                If vUseSuperelevationSlope = 0 Then
                    dShoulderSlope = vDefaultShoulderSlope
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

            Try
                If vSubbaseSuperelevation = 0 Then
                    dSubbaseSlope = vDefaultSubbaseSlope
                Else
                    dSubbaseSlope = dShoulderSlope
                End If
            Catch
            End Try
        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dShoulderSlope = -dShoulderSlope
            dSubbaseSlope = -dSubbaseSlope
        End If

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

        'from 1 to c_nSumOfPoints corresponding to P1 to P16
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        dHorzArray(2) = dHorzArray(1) + dFlip * vShoulderWidth
        dVertArray(2) = dVertArray(1) + vShoulderWidth * dShoulderSlope

        dHorzArray(4) = dHorzArray(1)
        dVertArray(4) = dVertArray(1) - vPave1Depth

        dHorzArray(11) = dHorzArray(4)
        dVertArray(11) = dVertArray(4) - vGapPave1Pave2

        dHorzArray(6) = dHorzArray(11)
        dVertArray(6) = dVertArray(11) - vPave2Depth

        dHorzArray(13) = dHorzArray(6)
        dVertArray(13) = dVertArray(6) - vGapPave2Base

        dHorzArray(8) = dHorzArray(13)
        dVertArray(8) = dVertArray(13) - vBaseDepth

        dHorzArray(15) = dHorzArray(8)
        dVertArray(15) = dVertArray(8) - vSubbaseDepth

        Dim dDaylightSlope As Double
        Dim dDaylightWidth As Double
        If vHoldDaylightSlope = Utilities.ITrue Then
            dDaylightSlope = -vDaylightSlope
            dDaylightWidth = Abs((-dVertArray(15) + dVertArray(2) - (dHorzArray(2) - dHorzArray(15)) * dFlip * dSubbaseSlope) / (-dDaylightSlope + dSubbaseSlope))
        Else
            dDaylightWidth = vDaylightWidth
            dDaylightSlope = (dVertArray(15) + (vShoulderWidth + dDaylightWidth) * dSubbaseSlope - dVertArray(2)) / dDaylightWidth
        End If

        dHorzArray(3) = dHorzArray(2) + dFlip * dDaylightWidth
        dVertArray(3) = dVertArray(15) + (dHorzArray(3) - dHorzArray(15)) * dSubbaseSlope * dFlip

        Dim lengthP10toP2 As Double
        If vTopsoilThickness = 0 Then
            lengthP10toP2 = 0
            dHorzArray(10) = dHorzArray(2)
            dVertArray(10) = dVertArray(2)
        Else
            lengthP10toP2 = vTopsoilThickness / Sin(Abs(Atan(dShoulderSlope) - Atan(dDaylightSlope)))
            dHorzArray(10) = dHorzArray(2) - dFlip * lengthP10toP2 * Cos(Atan(dShoulderSlope))
            dVertArray(10) = dVertArray(2) - lengthP10toP2 * Sin(Atan(dShoulderSlope))
        End If

        Dim lengthP16toP3 As Double
        If vTopsoilThickness = 0 Then
            lengthP16toP3 = 0
            dHorzArray(16) = dHorzArray(3)
            dVertArray(16) = dVertArray(3)
        Else
            lengthP16toP3 = vTopsoilThickness / Sin(Abs(Atan(dSubbaseSlope) - Atan(dDaylightSlope)))
            dHorzArray(16) = dHorzArray(3) - dFlip * lengthP16toP3 * Cos(Atan(dSubbaseSlope))
            dVertArray(16) = dVertArray(3) - lengthP16toP3 * Sin(Atan(dSubbaseSlope))
        End If

        'Dim lengthP10toP5 As Double
        'lengthP10toP5 = Sqrt(lengthP10toP2 * lengthP10toP2 - vTopsoilThickness * vTopsoilThickness)
        dHorzArray(5) = (dHorzArray(4) * dFlip * dShoulderSlope - dHorzArray(10) * dFlip * dDaylightSlope + dVertArray(10) - dVertArray(4)) / (dFlip * dShoulderSlope - dFlip * dDaylightSlope)
        dVertArray(5) = (dHorzArray(5) - dHorzArray(4)) * dFlip * dShoulderSlope + dVertArray(4)

        If vPave2Trim = 0 Then
            dHorzArray(12) = (dHorzArray(11) * dFlip * dShoulderSlope - dHorzArray(10) * dFlip * dDaylightSlope + dVertArray(10) - dVertArray(11)) / (dFlip * dShoulderSlope - dFlip * dDaylightSlope)
            dVertArray(12) = (dHorzArray(12) - dHorzArray(11)) * dFlip * dShoulderSlope + dVertArray(11)
            dHorzArray(7) = (dHorzArray(6) * dFlip * dShoulderSlope - dHorzArray(10) * dFlip * dDaylightSlope + dVertArray(10) - dVertArray(6)) / (dFlip * dShoulderSlope - dFlip * dDaylightSlope)
            dVertArray(7) = (dHorzArray(7) - dHorzArray(6)) * dFlip * dShoulderSlope + dVertArray(6)
        Else
            dHorzArray(12) = dHorzArray(11) + dFlip * (vShoulderWidth - vPave2Trim)
            dVertArray(12) = dVertArray(11) + (vShoulderWidth - vPave2Trim) * dShoulderSlope
            dHorzArray(7) = (dHorzArray(6) * dFlip * dShoulderSlope - dHorzArray(12) * dFlip * dDaylightSlope + dVertArray(12) - dVertArray(6)) / (dFlip * dShoulderSlope - dFlip * dDaylightSlope)
            dVertArray(7) = (dHorzArray(7) - dHorzArray(6)) * dFlip * dShoulderSlope + dVertArray(6)
        End If

        If vBaseTrim = 0 Then
            dHorzArray(14) = (dHorzArray(13) * dFlip * dShoulderSlope - dHorzArray(10) * dFlip * dDaylightSlope + dVertArray(10) - dVertArray(13)) / (dFlip * dShoulderSlope - dFlip * dDaylightSlope)
            dVertArray(14) = (dHorzArray(14) - dHorzArray(13)) * dFlip * dShoulderSlope + dVertArray(13)
            dHorzArray(9) = (dHorzArray(8) * dFlip * dShoulderSlope - dHorzArray(10) * dFlip * dDaylightSlope + dVertArray(10) - dVertArray(8)) / (dFlip * dShoulderSlope - dFlip * dDaylightSlope)
            dVertArray(9) = (dHorzArray(9) - dHorzArray(8)) * dFlip * dShoulderSlope + dVertArray(8)
        Else
            dHorzArray(14) = dHorzArray(13) + dFlip * (vShoulderWidth - vBaseTrim)
            dVertArray(14) = dVertArray(13) + (vShoulderWidth - vBaseTrim) * dShoulderSlope
            dHorzArray(9) = (dHorzArray(8) * dFlip * dShoulderSlope - dHorzArray(14) * dFlip * dDaylightSlope + dVertArray(14) - dVertArray(8)) / (dFlip * dShoulderSlope - dFlip * dDaylightSlope)
            dVertArray(9) = (dHorzArray(9) - dHorzArray(8)) * dFlip * dShoulderSlope + dVertArray(8)
        End If

        ' Set Outputparameters

        Dim oParamDouble As ParamDouble
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Width", vShoulderWidth)
            oParamDouble.DisplayName = "9709"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        Catch
        End Try
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Slope", dShoulderSlope)
            oParamDouble.DisplayName = "9756"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        Try
            ' Fix defect#815807. The value of "Daylight Slope" should not be inversed.
            oParamDouble = oParamsDouble.Add("Daylight Slope", -Abs(dDaylightSlope))
            oParamDouble.DisplayName = "9780"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", dHorzArray(3) + oOrigin.Offset)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "9781"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Daylight Elevation", dVertArray(3) + oOrigin.Elevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "9782"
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
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 0))
        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 1))

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(2).Codes.TryAdd(sLinkCodeArray(2, 0))
        oLinkArray(2).Codes.TryAdd(sLinkCodeArray(2, 1))

        oLinkPointArray(0) = oPointArray(15)
        oLinkPointArray(1) = oPointArray(16)
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(3).Codes.TryAdd(sLinkCodeArray(3, 0))
        oLinkArray(3).Codes.TryAdd(sLinkCodeArray(3, 1))

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(5)
        If (Abs(oPointArray(1).Elevation - oPointArray(4).Elevation) > 0) Then
            'to make sure Pave1 depth > 0
            oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(4).Codes.TryAdd(sLinkCodeArray(4, 0))
        End If

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(7)
        If (Abs(oPointArray(11).Elevation - oPointArray(6).Elevation) > 0) Then
            'to make sure Pave2 depth > 0
            oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(5).Codes.TryAdd(sLinkCodeArray(5, 0))
        End If

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(9)
        If (Abs(oPointArray(13).Elevation - oPointArray(8).Elevation) > 0) Then
            'to make sure Base depth > 0
            oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(6).Codes.TryAdd(sLinkCodeArray(6, 0))
        End If

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(2)
        If (Abs(oPointArray(10).Offset - oPointArray(2).Offset) > 0) Then
            'to make sure top soil thickness > 0
            oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(7).Codes.TryAdd(sLinkCodeArray(7, 0))
        End If

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(4)
        If (Abs(oPointArray(1).Elevation - oPointArray(4).Elevation) > 0) Then
            'to make sure Pave1 depth > 0
            oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(5)
        If (Abs(oPointArray(1).Elevation - oPointArray(4).Elevation) > 0) Then
            'to make sure Pave1 depth > 0
            oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(11)
        If (Abs(oPointArray(4).Elevation - oPointArray(11).Elevation) > 0) Then
            'to make sure Gap1 depth > 0
            oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(12)
        If (Abs(oPointArray(11).Elevation - oPointArray(6).Elevation) > 0) Then
            'to make sure Pave2 depth > 0
            oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(12)
        oLinkPointArray(1) = oPointArray(7)
        If (Abs(oPointArray(11).Elevation - oPointArray(6).Elevation) > 0) Then
            'to make sure Pave2 depth > 0
            oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(6)
        If (Abs(oPointArray(11).Elevation - oPointArray(6).Elevation) > 0) Then
            'to make sure Pave2 depth > 0
            oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(13)
        If (Abs(oPointArray(6).Elevation - oPointArray(13).Elevation) > 0) Then
            'to make sure Gap2 depth > 0
            oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(14)
        If (Abs(oPointArray(13).Elevation - oPointArray(8).Elevation) > 0) Then
            'to make sure Base depth > 0
            oLinkArray(15) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(14)
        oLinkPointArray(1) = oPointArray(9)
        If (Abs(oPointArray(13).Elevation - oPointArray(8).Elevation) > 0) Then
            'to make sure Base depth > 0
            oLinkArray(16) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(8)
        If (Abs(oPointArray(13).Elevation - oPointArray(8).Elevation) > 0) Then
            'to make sure Base depth > 0
            oLinkArray(17) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(15)
        oLinkArray(18) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(16)
        ' Joe, 28-FEB-2011, fix for defect #1379586, L19 should always exist no matter whether the topsoil thickness is zero or not    
        oLinkArray(19) = oCorridorLinks.Add(oLinkPointArray, "")


        oLinkPointArray(0) = oPointArray(16)
        oLinkPointArray(1) = oPointArray(3)
        If (Abs(oPointArray(10).Offset - oPointArray(2).Offset) > 0) Then
            'to make sure top soil thickness > 0
            oLinkArray(20) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(20).Codes.TryAdd(sLinkCodeArray(20, 0))
        End If

        'If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        'Else
        '    Try
        '        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 0))
        '    Catch
        '    End Try
        '    Try
        '        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 1))
        '    Catch
        '    End Try
        'End If


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oTempLinks(3) As Link
        Dim oTempLinks2(13) As Link

        ' Shape1
        oTempLinks(0) = oLinkArray(1)
        oTempLinks(1) = oLinkArray(9)
        oTempLinks(2) = oLinkArray(4)
        oTempLinks(3) = oLinkArray(8)
        If (Abs(oPointArray(1).Elevation - oPointArray(4).Elevation) > 0) Then
            'to make sure Pave1 depth > 0
            corridorShapes.Add(oTempLinks, vPave1ShapeCode)
        End If

        ' Shape2
        oTempLinks(0) = oLinkArray(11)
        oTempLinks(1) = oLinkArray(12)
        oTempLinks(2) = oLinkArray(5)
        oTempLinks(3) = oLinkArray(13)
        If (Abs(oPointArray(11).Elevation - oPointArray(6).Elevation) > 0) Then
            'to make sure Pave2 depth > 0
            corridorShapes.Add(oTempLinks, vPave2ShapeCode)
        End If

        ' Shape3
        oTempLinks(0) = oLinkArray(15)
        oTempLinks(1) = oLinkArray(16)
        oTempLinks(2) = oLinkArray(6)
        oTempLinks(3) = oLinkArray(17)
        If (Abs(oPointArray(13).Elevation - oPointArray(8).Elevation) > 0) Then
            'to make sure Base depth > 0
            corridorShapes.Add(oTempLinks, sShapeCodeArray(3))
        End If

        ' Shape4
        If (Abs(oPointArray(1).Elevation - oPointArray(4).Elevation) > 0) Then
            'to make sure Pave1 depth > 0
            oTempLinks2(0) = oLinkArray(4)
        Else
            oTempLinks2(0) = oLinkArray(1)
        End If
        oTempLinks2(1) = oLinkArray(19)
        oTempLinks2(2) = oLinkArray(3)
        oTempLinks2(3) = oLinkArray(18)
        oTempLinks2(4) = oLinkArray(6)
        oTempLinks2(5) = oLinkArray(16)
        oTempLinks2(6) = oLinkArray(15)
        oTempLinks2(7) = oLinkArray(14)
        oTempLinks2(8) = oLinkArray(5)
        oTempLinks2(9) = oLinkArray(12)
        oTempLinks2(10) = oLinkArray(11)
        oTempLinks2(11) = oLinkArray(10)
        'If (Abs(oPointArray(1).Elevation - oPointArray(4).Elevation) > 0) Then
        'to make sure Pave1 depth > 0
        'oTempLinks2(12) = oLinkArray(4)
        'Else
        'oTempLinks2(0) = oLinkArray(1)
        'End If
        corridorShapes.Add(oTempLinks2, sShapeCodeArray(4))

        ' Shape5
        If vTopsoilThickness <> 0 Then
            oTempLinks(0) = oLinkArray(7)
            oTempLinks(1) = oLinkArray(2)
            oTempLinks(2) = oLinkArray(20)
            oTempLinks(3) = oLinkArray(19)
            corridorShapes.Add(oTempLinks, vTopsoilShapeCode)
        End If

        'corridorState.RecordError(CorridorError.Success, CorridorErrorLevel.Informational, "", "", True)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("ShoulderWidth", vShoulderWidth)
        oParamsLong.Add("UseSuperelevationSlope", vUseSuperelevationSlope)
        oParamsDouble.Add("DefaultShoulderSlope", vDefaultShoulderSlope)
        oParamsLong.Add("SubbaseDaylightType", vHoldDaylightSlope)
        oParamsDouble.Add("DaylightSlope", vDaylightSlope) ' Note: the meaning of the parameter is default value.
        oParamsDouble.Add("DaylightWidth", vDaylightWidth) ' Note: the meaning of the parameter is default value.
        oParamsLong.Add("SubbaseSuperelevation", vSubbaseSuperelevation)
        oParamsDouble.Add("DefaultSubbaseSlope", vDefaultSubbaseSlope)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("GapPave1Pave2", vGapPave1Pave2)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("Pave2Trim", vPave2Trim)
        oParamsDouble.Add("GapPave2Base", vGapPave2Base)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("BaseTrim", vBaseTrim)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)
        oParamsDouble.Add("TopsoilThickness", vTopsoilThickness)
        oParamsString.Add("TopsoilShapeCode", vTopsoilShapeCode)
        oParamsString.Add("Pave1ShapeCode", vPave1ShapeCode)
        oParamsString.Add("Pave2ShapeCode", vPave2ShapeCode)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        sPointCodeArray(2, 0) = Codes.EPS.Code
        sPointCodeArray(3, 0) = Codes.DaylightSub.Code
        sPointCodeArray(5, 0) = Codes.EPSPave1.Code
        sPointCodeArray(7, 0) = Codes.EPSPave2.Code
        sPointCodeArray(9, 0) = Codes.EPSBase.Code


        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Pave.Code
        sLinkCodeArray(2, 0) = Codes.Top.Code
        sLinkCodeArray(2, 1) = Codes.Gravel.Code
        sLinkCodeArray(3, 0) = Codes.Datum.Code
        sLinkCodeArray(3, 1) = Codes.SubBase.Code
        sLinkCodeArray(4, 0) = Codes.Pave1.Code
        sLinkCodeArray(5, 0) = Codes.Pave2.Code
        sLinkCodeArray(6, 0) = Codes.Base.Code
        sLinkCodeArray(7, 0) = Codes.Top.Code
        sLinkCodeArray(20, 0) = Codes.Datum.Code
        sLinkCodeArray(20, 1) = Codes.SubBase.Code

        sShapeCodeArray(3) = Codes.Base.Code
        sShapeCodeArray(4) = Codes.SubBase.Code
    End Sub

End Class

