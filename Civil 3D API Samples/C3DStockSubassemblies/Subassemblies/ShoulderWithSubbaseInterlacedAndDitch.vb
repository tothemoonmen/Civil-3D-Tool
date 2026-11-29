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
Imports Autodesk.AutoCAD.Geometry


Public Class ShoulderWithSubbaseInterlacedAndDitch
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ShoulderWithSubbaseInterlacedAndDitch
    '
    '   Description: The ShoulderWithSubbaseInterlacedAndDitch subassembly is used to insert a paved shoulder, with all layers including subbase that extends and wraps around a lined parabolic ditch.
    '
    ' Logical Names: Name                 Type       Optional   Default value    Description
    '                -------------------------------------------------------------------------------------
    '                ShoulderWidth       Alignment  yes        none             Alignment to define Shoulder Width
    '
    '    Parameters: Name               Type    Optional    Default Value    Description
    '                -----------------------------------------------------------------------
    '                InsertLeft         long    yes         kRight          Side of Shoulder
    '                ShoulderWidth      double  yes         8.0             Shoulder Width
    '                UseSuperelevationSlope  long No        0               Specifies to use slope from superelevation specification defined on the baseline alignment.
    '                                                                       List of options (a) No (b) Left Outside Shoulder (c) Left Inside Shoulder (d) Right Inside Shoulder (e) Right Outside Shoulder
    '                ShoulderSlope      double  yes         -0.06           Default cross slope of the shape surface. This value is used if superelevation slope is not used or is not specified for the baseline alignment.
    '                DitchWidth         double  yes         9.0             Specifies width of the ditch from shoulder hinge point.
    '                DitchDepth         double  yes         1.2             Specifies depth of the ditch.
    '                CurveTessellationPoints   long    yes  10              Number of tessellation points on parabolic curve
    '                SubbaseForeSlope   double  yes         0.5(2:1)        The value of the subbase forelsope to tie in the ditch top.
    '                SubbaseSuperelevation  long  yes       0               Specifies to use slope from superelevation specification defined on the baseline alignment.
    '                                                                       List of options (a) No (b) Outside shoulder slope (c) Inside shoulder slope
    '                SubbaseSlope       double  yes         -0.04           Default cross slope of the subbase surface. This value is used if superelevation slope is not used, or is not specified for the baseline alignment.
    '                Pave1Depth         double  yes         0.083           Depth between finish grade and Pave1
    '                GapBetweenPave1Pave2  double  yes      0.000           Depth reduction of Pave1 to interlace subbase material  between Pave1 and Pave2
    '                Pave2Depth         double  yes         0.083           Depth second level pavement material
    '                Pave2Trim          double  yes         1.32            Reduced width of Pave 2 material to enable subbase interlacing. Side edge of the material layer will have same slope as shoulder daylight slope.
    '                GapBetweenPave2Base   double  yes      0.000           Depth reduction of pave2 to interlace subbase material  between Pave2 and Base Course
    '                BaseDepth          double  yes         0.333           Depth of base course (between Pave2 and Base)
    '                BaseTrim           double  yes         1.32            Reduced width of Base course material to enable subbase interlacing. Side edge of the material layer will have same slope as shoulder daylight slope.
    '                SubbaseDepth       double  yes         1.0             Depth of the subbase layer at the attachment point from bottom of base course
    '                TopSoilThickness   double  yes         0.0             Specifies depth of material lining along daylight link. If a value of ZERO is entered ?then no lining material is added. (PD Note: This is “Thickness?type attribute not Distance type).
    '                TopSoilShapeCode   string  yes         "Topsoil"       Specifies shape code for the topsoil material
    '                Pave1ShapeCode   string  yes           "Pave1"         Specifies shape code for the top layer (below topsoil if enabled) material
    '                Pave2ShapeCode   string  yes           "Pave2"         Specifies shape code for the second layer material (above base course)
    '
    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const SideDefault = Utilities.Right
    Private Const ShoulderWidthDefault = 8.0
    Private Const UseSuperelevationSlopeDefault = 0
    Private Const DefaultShoulderSlopeDefault = -0.06
    Private Const DitchWidthDefault = 9.0
    Private Const DitchDepthDefault = 1.2
    Private Const CurveTessellationPointsDefault = 10
    Private Const SubbaseForeSlopeDefault = 0.5
    Private Const SubbaseSuperelevationDefault = 0
    Private Const DefaultSubbaseSlopeDefault = -0.04
    Private Const Pave1DepthDefault = 0.083
    Private Const GapPave1Pave2Default = 0.0
    Private Const Pave2DepthDefault = 0.083
    Private Const Pave2TrimDefault = 1.32
    Private Const GapPave2BaseDefault = 0.033
    Private Const BaseDepthDefault = 0.333
    Private Const BaseTrimDefault = 1.32
    Private Const SubbaseDepthDefault = 1.0
    Private Const TopsoilThicknessDefault = 0.0
    Private Const TopsoilShapeCodeDefault = "Topsoil"
    Private Const Pave1ShapeCodeDefault = "Pave1"
    Private Const Pave2ShapeCodeDefault = "Pave2"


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
        oParamLong.DisplayName = "9890"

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

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("ShoulderWidth", ShoulderWidthDefault)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDefault)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("DefaultShoulderSlope", DefaultShoulderSlopeDefault)
        oParamsDouble.Add("DitchWidth", DitchWidthDefault)
        oParamsDouble.Add("DitchDepth", DitchDepthDefault)
        oParamsLong.Add("CurveTessellationPoints", CurveTessellationPointsDefault)
        oParamsDouble.Add("SubbaseForeSlope", SubbaseForeSlopeDefault)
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
        paramsString.Add("TopsoilShapeCode", TopsoilShapeCodeDefault)
        paramsString.Add("Pave1ShapeCode", Pave1ShapeCodeDefault)
        paramsString.Add("Pave2ShapeCode", Pave2ShapeCodeDefault)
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
        oParam.DisplayName = "9809"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Shoulder Slope", DefaultShoulderSlopeDefault)
        oParam.DisplayName = "9854"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Ditch End Slope", 0)
        oParam.DisplayName = "9880"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Ditch End Offset", 0)
        oParam.DisplayName = "9881"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Ditch End Elevation", 0)
        oParam.DisplayName = "9882"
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ShoulderWidth", "ShoulderWithSubbaseInterlacedAndDitch")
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

        Dim vDitchWidth As Double
        Try
            vDitchWidth = oParamsDouble.Value("DitchWidth")
        Catch
            vDitchWidth = DitchWidthDefault
        End Try

        If vDitchWidth - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchWidth", "ShoulderWithSubbaseInterlacedAndDitch")
            vDitchWidth = DitchWidthDefault
        End If

        Dim vDitchDepth As Double
        Try
            vDitchDepth = oParamsDouble.Value("DitchDepth")
        Catch
            vDitchDepth = DitchDepthDefault
        End Try

        If vDitchDepth - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DitchDepth", "ShoulderWithSubbaseInterlacedAndDitch")
            vDitchDepth = DitchDepthDefault
        End If

        Dim vCurveTessellationPoints As Long
        Try
            vCurveTessellationPoints = oParamsLong.Value("CurveTessellationPoints")
        Catch
            vCurveTessellationPoints = CurveTessellationPointsDefault
        End Try

        If vCurveTessellationPoints < 2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "CurveTessellationPoints", "ShoulderWithSubbaseInterlacedAndDitch")
            vCurveTessellationPoints = CurveTessellationPointsDefault
        End If

        Dim vSubbaseForeSlope As Double
        Try
            vSubbaseForeSlope = oParamsDouble.Value("SubbaseForeSlope")
        Catch
            vSubbaseForeSlope = SubbaseForeSlopeDefault
        End Try

        If vSubbaseForeSlope - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "SubbaseForeSlope", "ShoulderWithSubbaseInterlacedAndDitch")
            vSubbaseForeSlope = SubbaseForeSlopeDefault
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "ShoulderWithSubbaseInterlacedAndDitch")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vGapPave1Pave2 As Double
        Try
            vGapPave1Pave2 = oParamsDouble.Value("GapPave1Pave2")
        Catch
            vGapPave1Pave2 = GapPave1Pave2Default
        End Try

        If vGapPave1Pave2 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "GapPave1Pave2", "ShoulderWithSubbaseInterlacedAndDitch")
            vGapPave1Pave2 = GapPave1Pave2Default
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try

        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "ShoulderWithSubbaseInterlacedAndDitch")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vPave2Trim As Double
        Try
            vPave2Trim = oParamsDouble.Value("Pave2Trim")
        Catch
            vPave2Trim = Pave2TrimDefault
        End Try

        If vPave2Trim < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Trim", "ShoulderWithSubbaseInterlacedAndDitch")
            vPave2Trim = Pave2TrimDefault
        End If

        Dim vGapPave2Base As Double
        Try
            vGapPave2Base = oParamsDouble.Value("GapPave2Base")
        Catch
            vGapPave2Base = GapPave2BaseDefault
        End Try

        If vGapPave2Base < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "GapPave2Base", "ShoulderWithSubbaseInterlacedAndDitch")
            vGapPave2Base = GapPave2BaseDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try

        If vBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "ShoulderWithSubbaseInterlacedAndDitch")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vBaseTrim As Double
        Try
            vBaseTrim = oParamsDouble.Value("BaseTrim")
        Catch
            vBaseTrim = BaseTrimDefault
        End Try

        If vBaseTrim < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseTrim", "ShoulderWithSubbaseInterlacedAndDitch")
            vBaseTrim = BaseTrimDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "ShoulderWithSubbaseInterlacedAndDitch")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        Dim vTopsoilThickness As Double
        Try
            vTopsoilThickness = oParamsDouble.Value("TopsoilThickness")
        Catch
            vTopsoilThickness = TopsoilThicknessDefault
        End Try

        If vTopsoilThickness < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "TopsoilThickness", "ShoulderWithSubbaseInterlacedAndDitch")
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
            ' Get offsetTarget we're currently working from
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
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "ShoulderWidth", "ShoulderWithSubbaseInterlacedAndDitch")
                    dOffsetToThisAlignment = dFlip * vShoulderWidth + oOrigin.Offset
                End If

                If vSide = Utilities.Left Then
                    vShoulderWidth = oOrigin.Offset - dOffsetToThisAlignment
                    ' Judge whether or not the left alignment is left to the base alignment
                    If dOffsetToThisAlignment > oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "ShoulderWidth", "ShoulderWithSubbaseInterlacedAndDitch")
                        Exit Sub
                    End If
                Else
                    vShoulderWidth = dOffsetToThisAlignment - oOrigin.Offset
                    ' Judge whether or not the right alignment is right to the base alignment
                    If dOffsetToThisAlignment < oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "ShoulderWidth", "ShoulderWithSubbaseInterlacedAndDitch")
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
            dSubbaseSlope = -dSubbaseSlope
            dShoulderSlope = -dShoulderSlope
        End If

        ' Define codes for points and links
        Dim sPointCodeArray(0 To 4) As String
        Dim sLinkCodeArray(0 To 7) As String
        Dim sShapeCodeArray(0 To 1) As String
        FillCodesFromTable(sPointCodeArray, sLinkCodeArray, sShapeCodeArray)

        '---------------------------------------------------------
        ' Create the subassembly points

        ' Define point array

        'SumOfPoints is the sum of points, not including the points on the parabolic ditch
        Dim SumOfPoints As Integer
        SumOfPoints = 17
        Dim dHorzArray(0 To SumOfPoints) As Double
        Dim dVertArray(0 To SumOfPoints) As Double

        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        dHorzArray(2) = dHorzArray(1)
        dVertArray(2) = dVertArray(1) - vPave1Depth

        dHorzArray(3) = dHorzArray(2)
        dVertArray(3) = dVertArray(2) - vGapPave1Pave2

        dHorzArray(4) = dHorzArray(3)
        dVertArray(4) = dVertArray(3) - vPave2Depth

        dHorzArray(5) = dHorzArray(4)
        dVertArray(5) = dVertArray(4) - vGapPave2Base

        dHorzArray(6) = dHorzArray(5)
        dVertArray(6) = dVertArray(5) - vBaseDepth

        dHorzArray(7) = dHorzArray(6)
        dVertArray(7) = dVertArray(6) - vSubbaseDepth

        dHorzArray(8) = dHorzArray(1) + dFlip * vShoulderWidth
        dVertArray(8) = dVertArray(1) + vShoulderWidth * dShoulderSlope

        dHorzArray(9) = dHorzArray(8) + dFlip * vDitchWidth
        dVertArray(9) = dVertArray(8)

        dHorzArray(10) = dHorzArray(9)
        dVertArray(10) = dVertArray(9)
        Dim dDeltaW As Double
        dDeltaW = 0.0
        If vTopsoilThickness > 0.0 Then
            dDeltaW = vDitchWidth / 2.0 * (Sqrt(vTopsoilThickness / vDitchDepth + 1.0) - 1.0)
            dHorzArray(10) = dHorzArray(9) + dFlip * dDeltaW
        End If

        Dim dTempX As Double
        dTempX = (Abs(dVertArray(7) - dVertArray(10)) - Abs(dHorzArray(10) * vSubbaseForeSlope)) / (dSubbaseSlope - vSubbaseForeSlope)
        If dTempX - 0.00001 < 0.0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "SubbaseForeSlope", "ShoulderWithSubbaseInterlacedAndDitch")
        End If
        'this is the right bottom corner point
        dHorzArray(11) = dFlip * dTempX
        dVertArray(11) = dVertArray(7) + dSubbaseSlope * dTempX

        dHorzArray(12) = dHorzArray(8)
        dVertArray(12) = dVertArray(8)

        Dim dInR As Double = (vDitchDepth * vDitchDepth + vDitchWidth * vDitchWidth / 4) / (2 * vDitchDepth)
        Dim dOutR As Double = dInR + vTopsoilThickness

        Dim circleCent As Point2d = New Point2d(dHorzArray(8) + dFlip * (vDitchWidth / 2.0), dVertArray(8) - vDitchDepth + dInR)
        Dim pt12 As Point2d
        Dim hasIntPt As Boolean = GetRayAndCircleIntPt(New Point2d(0.0, 0.0), New Point2d(dHorzArray(8), dVertArray(8)), circleCent, dOutR, pt12)
        dHorzArray(12) = pt12.X
        dVertArray(12) = pt12.Y

        'computer the parabolic ditch
        Dim dInDitchHorzArray(0 To vCurveTessellationPoints) As Double
        Dim dInDitchVertArray(0 To vCurveTessellationPoints) As Double
        Dim dOutDitchHorzArray(0 To vCurveTessellationPoints) As Double
        Dim dOutDitchVertArray(0 To vCurveTessellationPoints) As Double

        Dim pt8 As Point2d = New Point2d(dHorzArray(8), dVertArray(8))
        Dim pt9 As Point2d = New Point2d(dHorzArray(9), dVertArray(9))
        Dim startInVect As Vector2d = pt8 - circleCent
        startInVect = startInVect.GetNormal()
        Dim endInVect As Vector2d = pt9 - circleCent
        endInVect = endInVect.GetNormal()
        Dim deltaInAngle As Double = startInVect.GetAngleTo(endInVect) / (vCurveTessellationPoints + 1)
        deltaInAngle = dFlip * deltaInAngle

        Dim pt10 As Point2d = New Point2d(dHorzArray(10), dVertArray(10))
        Dim startOutVect As Vector2d = pt12 - circleCent
        startOutVect = startOutVect.GetNormal()
        Dim endOutVect As Vector2d = pt10 - circleCent
        endOutVect = endOutVect.GetNormal()
        Dim deltaOutAngle As Double = startOutVect.GetAngleTo(endOutVect) / (vCurveTessellationPoints + 1)
        deltaOutAngle = dFlip * deltaOutAngle

        Dim iIndex As Integer
        Dim currentInVect As Vector2d = startInVect
        Dim currentOutVect As Vector2d = startOutVect
        For iIndex = 1 To vCurveTessellationPoints
            currentInVect = currentInVect.RotateBy(deltaInAngle)
            currentOutVect = currentOutVect.RotateBy(deltaOutAngle)
            Dim ditchInPt As Point2d = circleCent + currentInVect * dInR
            Dim ditchOutPt As Point2d = circleCent + currentOutVect * dOutR

            dInDitchHorzArray(iIndex) = ditchInPt.X
            dInDitchVertArray(iIndex) = ditchInPt.Y
            dOutDitchHorzArray(iIndex) = ditchOutPt.X
            dOutDitchVertArray(iIndex) = ditchOutPt.Y
        Next iIndex

        Dim pt13 As Point2d
        hasIntPt = GetRayAndCircleIntPt(New Point2d(0.0, 0.0), New Point2d(dHorzArray(2) + dFlip * vShoulderWidth, dVertArray(2) + vShoulderWidth * dShoulderSlope), circleCent, dOutR, pt13)
        If hasIntPt = False Then
            pt13 = New Point2d(dHorzArray(12), dVertArray(12) - vPave1Depth)
        End If
        dHorzArray(13) = pt13.X
        dVertArray(13) = pt13.Y

        Dim dInDitchSlope As Double
        Dim dOutDitchSlope As Double
        dInDitchSlope = 8.0 * vDitchDepth / vDitchWidth / vDitchWidth * (vDitchWidth / 2.0)
        If vTopsoilThickness > 0.0 Then
            dOutDitchSlope = 8.0 * vDitchDepth / vDitchWidth / vDitchWidth * (vDitchWidth / 2.0 + Abs(dHorzArray(12) - dHorzArray(8)))
        Else
            dOutDitchSlope = dInDitchSlope
        End If

        If vPave2Trim > 0.0 Then
            dHorzArray(14) = dHorzArray(8) - dFlip * vPave2Trim
            dVertArray(14) = dVertArray(3) + dShoulderSlope * Abs(dHorzArray(3) - dHorzArray(14))
        Else
            dHorzArray(14) = dHorzArray(13)
            dVertArray(14) = dVertArray(3) + dShoulderSlope * Abs(dHorzArray(3) - dHorzArray(14))
        End If

        dTempX = ((dVertArray(14) - dVertArray(4)) + dOutDitchSlope * Abs(dHorzArray(14) - dHorzArray(4))) / (dShoulderSlope + dOutDitchSlope)
        Dim dTempY As Double = dShoulderSlope * dTempX
        dHorzArray(15) = dHorzArray(4) + dFlip * dTempX
        dVertArray(15) = dVertArray(4) + dTempY

        If vBaseTrim > 0.0 Then
            dHorzArray(16) = dHorzArray(8) - dFlip * vBaseTrim
            dVertArray(16) = dVertArray(5) + dShoulderSlope * Abs(dHorzArray(5) - dHorzArray(16))
        Else
            dHorzArray(16) = dHorzArray(15)
            dVertArray(16) = dVertArray(5) + dShoulderSlope * Abs(dHorzArray(5) - dHorzArray(16))
        End If

        dTempX = ((dVertArray(16) - dVertArray(6)) + dOutDitchSlope * Abs(dHorzArray(16) - dHorzArray(6))) / (dShoulderSlope + dOutDitchSlope)
        dTempY = dShoulderSlope * dTempX
        dHorzArray(17) = dHorzArray(6) + dFlip * dTempX
        dVertArray(17) = dVertArray(6) + dTempY

        ' Set Outputparameters
        Dim oParamDouble As ParamDouble
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Width", vShoulderWidth)
            oParamDouble.DisplayName = "9809"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        Catch
        End Try
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Slope", dShoulderSlope)
            oParamDouble.DisplayName = "9854"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        Try
            ' Fix defect#892209. The value of "Slope" should not be inversed.
            oParamDouble = oParamsDouble.Add("Ditch End Slope", Abs(dInDitchSlope))
            oParamDouble.DisplayName = "9880"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        Dim oParam As IParam

        oParam = oParamsDouble.Add("Ditch End Offset", dHorzArray(9) + oOrigin.Offset)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "9881"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Ditch End Elevation", dVertArray(9) + oOrigin.Elevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "9882"
            oParam.Access = ParamAccessType.Output
        End If


        ' Add points to corridorState.Points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        '----------------------------------------------------------------
        ' Add points with codes
        Dim oPointArray(0 To SumOfPoints) As Point
        'Dim i As Integer
        For iIndex = 1 To SumOfPoints
            oPointArray(iIndex) = corridorPoints.Add(dHorzArray(iIndex), dVertArray(iIndex), "")
        Next

        oPointArray(8).Codes.TryAdd(sPointCodeArray(0))
        oPointArray(9).Codes.TryAdd(sPointCodeArray(1))
        oPointArray(13).Codes.TryAdd(sPointCodeArray(2))
        oPointArray(15).Codes.TryAdd(sPointCodeArray(3))
        oPointArray(17).Codes.TryAdd(sPointCodeArray(4))

        'set the parabolic ditch's points
        Dim oInDitchPointArray() As Point
        Dim oOutDitchPointArray() As Point
        Dim iPoint13Index As Integer
        iPoint13Index = -1
        Dim iPointPos As Integer

        If vTopsoilThickness > 0.0 Then
            ReDim oInDitchPointArray(vCurveTessellationPoints)
            For iIndex = 1 To vCurveTessellationPoints
                oInDitchPointArray(iIndex) = corridorPoints.Add(dInDitchHorzArray(iIndex), dInDitchVertArray(iIndex), "")
            Next iIndex

            ReDim oOutDitchPointArray(vCurveTessellationPoints + 1)  'insert oPointArray(13)
            iPointPos = 0
            For iIndex = 0 To vCurveTessellationPoints - 1
                If iPoint13Index < 0 Then
                    If Abs(dOutDitchHorzArray(iIndex + 1) - dHorzArray(13)) < 0.000001 Then
                        ReDim Preserve oOutDitchPointArray(vCurveTessellationPoints)
                        iPoint13Index = iIndex
                    ElseIf Abs(dOutDitchHorzArray(iIndex + 1)) > Abs(dHorzArray(13)) Then
                        iPoint13Index = iIndex
                        oOutDitchPointArray(iPointPos) = oPointArray(13)
                        iPointPos = iPointPos + 1
                    End If
                End If

                oOutDitchPointArray(iPointPos) = corridorPoints.Add(dOutDitchHorzArray(iIndex + 1), dOutDitchVertArray(iIndex + 1), "")
                iPointPos = iPointPos + 1
            Next iIndex
        Else
            ReDim oInDitchPointArray(vCurveTessellationPoints + 1)  'insert oPointArray(13)
            ReDim oOutDitchPointArray(0)
            iPointPos = 0
            For iIndex = 0 To vCurveTessellationPoints - 1
                If iPoint13Index < 0 Then
                    If Abs(dInDitchHorzArray(iIndex + 1) - dHorzArray(13)) < 0.000001 Then
                        ReDim Preserve oInDitchPointArray(vCurveTessellationPoints)
                        iPoint13Index = iIndex
                    ElseIf Abs(dInDitchHorzArray(iIndex + 1)) > Abs(dHorzArray(13)) Then
                        iPoint13Index = iIndex
                        oInDitchPointArray(iPointPos) = oPointArray(13)
                        iPointPos = iPointPos + 1
                    End If
                End If

                oInDitchPointArray(iPointPos) = corridorPoints.Add(dInDitchHorzArray(iIndex + 1), dInDitchVertArray(iIndex + 1), "")
                iPointPos = iPointPos + 1
            Next iIndex
        End If

        '---------------------------------------------------------
        ' Create the subassembly links and shapes
        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oShape1Links(3 + iPoint13Index) As Link
        Dim oShape2Links(3) As Link
        Dim oShape3Links(3) As Link
        Dim oShape4Links() As Link
        Dim oShape5Links() As Link

        Dim oTempLink As Link

        If vTopsoilThickness > 0.0 Then
            ReDim oShape4Links(13 + UBound(oOutDitchPointArray))
            ReDim oShape5Links(UBound(oOutDitchPointArray) + UBound(oInDitchPointArray) + 10)
        Else
            ReDim oShape4Links(13 + UBound(oInDitchPointArray) + 1)
            ReDim oShape5Links(0)
        End If

        Dim oLinkPointArray(1) As Point
        Dim iShape1LinkPos As Integer
        Dim iShape4LinkPos As Integer
        Dim iShape5LinkPos As Integer
        iShape1LinkPos = 0
        iShape4LinkPos = 0
        iShape5LinkPos = 0

        'Dicth pabalic links and shape
        If vTopsoilThickness > 0.0 Then

            oLinkPointArray(0) = oPointArray(10)
            oLinkPointArray(1) = oPointArray(9)
            oShape5Links(iShape5LinkPos) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(0))
            oShape5Links(iShape5LinkPos).Codes.TryAdd(sLinkCodeArray(7))
            iShape5LinkPos = iShape5LinkPos + 1

            For iIndex = vCurveTessellationPoints + 1 To 1 Step -1
                If iIndex = vCurveTessellationPoints + 1 Then
                    oLinkPointArray(0) = oPointArray(9)
                Else
                    oLinkPointArray(0) = oInDitchPointArray(iIndex)
                End If
                If iIndex = 1 Then
                    oLinkPointArray(1) = oPointArray(8)
                Else
                    oLinkPointArray(1) = oInDitchPointArray(iIndex - 1)
                End If

                oShape5Links(iShape5LinkPos) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(0))
                oShape5Links(iShape5LinkPos).Codes.TryAdd(sLinkCodeArray(7))
                iShape5LinkPos = iShape5LinkPos + 1
            Next iIndex

            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(12)
            oShape5Links(iShape5LinkPos) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(0))
            oShape5Links(iShape5LinkPos).Codes.TryAdd(sLinkCodeArray(7))
            iShape5LinkPos = iShape5LinkPos + 1

            For iIndex = -1 To oOutDitchPointArray.Length - 1 - 1
                If iIndex = -1 Then
                    oLinkPointArray(0) = oPointArray(12)
                Else
                    oLinkPointArray(0) = oOutDitchPointArray(iIndex)
                End If
                If iIndex = oOutDitchPointArray.Length - 1 - 1 Then
                    oLinkPointArray(1) = oPointArray(10)
                Else
                    oLinkPointArray(1) = oOutDitchPointArray(iIndex + 1)
                End If

                oShape5Links(iShape5LinkPos) = oCorridorLinks.Add(oLinkPointArray, "")
                iShape5LinkPos = iShape5LinkPos + 1

                If iIndex < iPoint13Index Then
                    oShape1Links(iShape1LinkPos) = oShape5Links(iShape5LinkPos - 1)
                    iShape1LinkPos = iShape1LinkPos + 1
                Else
                    oShape4Links(iShape4LinkPos) = oShape5Links(iShape5LinkPos - 1)
                    iShape4LinkPos = iShape4LinkPos + 1
                End If
            Next iIndex

            ReDim Preserve oShape5Links(iShape5LinkPos - 1)
            corridorShapes.Add(oShape5Links, vTopsoilShapeCode)

        Else
            For iIndex = -1 To oInDitchPointArray.Length - 1 - 1
                If iIndex = -1 Then
                    oLinkPointArray(0) = oPointArray(12)
                Else
                    oLinkPointArray(0) = oInDitchPointArray(iIndex)
                End If
                If iIndex = oInDitchPointArray.Length - 1 - 1 Then
                    oLinkPointArray(1) = oPointArray(10)
                Else
                    oLinkPointArray(1) = oInDitchPointArray(iIndex + 1)
                End If

                oTempLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(0))
                oTempLink.Codes.TryAdd(sLinkCodeArray(7))

                If iIndex < iPoint13Index Then
                    oShape1Links(iShape1LinkPos) = oTempLink
                    iShape1LinkPos = iShape1LinkPos + 1
                Else
                    oShape4Links(iShape4LinkPos) = oTempLink
                    iShape4LinkPos = iShape4LinkPos + 1
                End If
            Next iIndex
        End If

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(2)
        If vPave1Depth > 0 Then
            oShape1Links(iShape1LinkPos) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(3))
            iShape1LinkPos = iShape1LinkPos + 1
        End If

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(1)
        If vPave1Depth > 0 Then
            oShape1Links(iShape1LinkPos) = oCorridorLinks.Add(oLinkPointArray, "")
            iShape1LinkPos = iShape1LinkPos + 1
        End If

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(12)
        Dim topLink As Link = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(0))
        oShape1Links(iShape1LinkPos) = topLink
        oShape1Links(iShape1LinkPos).Codes.TryAdd(sLinkCodeArray(6))
        iShape1LinkPos = iShape1LinkPos + 1

        If vPave1Depth > 0 Then
            corridorShapes.Add(oShape1Links, vPave1ShapeCode)
        End If

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(11)
        oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2))
        iShape4LinkPos = iShape4LinkPos + 1

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(7)
        oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1))
        iShape4LinkPos = iShape4LinkPos + 1

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(6)
        oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, "")
        iShape4LinkPos = iShape4LinkPos + 1

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(17)
        If vBaseDepth > 0 Then
            oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(5))
            oShape3Links(0) = oShape4Links(iShape4LinkPos)
        End If
        iShape4LinkPos = iShape4LinkPos + 1

        oLinkPointArray(0) = oPointArray(17)
        oLinkPointArray(1) = oPointArray(16)
        If vBaseDepth > 0 Then
            oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, "")
            oShape3Links(1) = oShape4Links(iShape4LinkPos)
        End If
        iShape4LinkPos = iShape4LinkPos + 1

        oLinkPointArray(0) = oPointArray(16)
        oLinkPointArray(1) = oPointArray(5)
        If vBaseDepth > 0 Then
            oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, "")
            oShape3Links(2) = oShape4Links(iShape4LinkPos)
        End If
        iShape4LinkPos = iShape4LinkPos + 1

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        If vBaseDepth > 0 Then
            oShape3Links(3) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        If vBaseDepth > 0 Then
            corridorShapes.Add(oShape3Links, sShapeCodeArray(0))
        End If

        If vGapPave2Base - 0.000001 > 0.0 Then
            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(4)
            oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, "")
            iShape4LinkPos = iShape4LinkPos + 1
        End If

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(15)
        If vPave2Depth > 0 Then
            oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(4))
            oShape2Links(0) = oShape4Links(iShape4LinkPos)
        End If
        iShape4LinkPos = iShape4LinkPos + 1

        oLinkPointArray(0) = oPointArray(15)
        oLinkPointArray(1) = oPointArray(14)
        If vPave2Depth > 0 Then
            oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, "")
            oShape2Links(1) = oShape4Links(iShape4LinkPos)
        End If
        iShape4LinkPos = iShape4LinkPos + 1

        oLinkPointArray(0) = oPointArray(14)
        oLinkPointArray(1) = oPointArray(3)
        If vPave2Depth > 0 Then
            oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, "")
            oShape2Links(2) = oShape4Links(iShape4LinkPos)
        End If
        iShape4LinkPos = iShape4LinkPos + 1

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(4)
        If vPave2Depth > 0 Then
            oShape2Links(3) = oCorridorLinks.Add(oLinkPointArray, "")

            corridorShapes.Add(oShape2Links, vPave2ShapeCode)
        End If

        If vGapPave1Pave2 - 0.000001 > 0.0 Then
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(2)
            oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, "")
            iShape4LinkPos = iShape4LinkPos + 1
        End If

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(13)
        If vPave1Depth > 0 Then
            oShape4Links(iShape4LinkPos) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(3))
        Else
            oShape4Links(iShape4LinkPos) = topLink
        End If

        ReDim Preserve oShape4Links(iShape4LinkPos)
        corridorShapes.Add(oShape4Links, sShapeCodeArray(1))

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
        oParamsDouble.Add("DitchWidth", vDitchWidth)
        oParamsDouble.Add("DitchDepth", vDitchDepth)
        oParamsLong.Add("CurveTessellationPoints", vCurveTessellationPoints)
        oParamsDouble.Add("SubbaseForeSlope", vSubbaseForeSlope)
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

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray() As String, ByVal sLinkCodeArray() As String, ByVal sShapeCodeArray() As String)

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

        sPointCodeArray(0) = Codes.EPS.Code
        sPointCodeArray(1) = Codes.DaylightSub.Code
        sPointCodeArray(2) = Codes.EPSPave1.Code
        sPointCodeArray(3) = Codes.EPSPave2.Code
        sPointCodeArray(4) = Codes.EPSBase.Code

        sLinkCodeArray(0) = Codes.Top.Code
        sLinkCodeArray(1) = Codes.Datum.Code
        sLinkCodeArray(2) = Codes.SubBase.Code
        sLinkCodeArray(3) = Codes.Pave1.Code
        sLinkCodeArray(4) = Codes.Pave2.Code
        sLinkCodeArray(5) = Codes.Base.Code
        sLinkCodeArray(6) = Codes.Pave.Code
        sLinkCodeArray(7) = Codes.Ditch.Code

        sShapeCodeArray(0) = Codes.Base.Code
        sShapeCodeArray(1) = Codes.SubBase.Code
    End Sub

    Private Function GetRayAndCircleIntPt(ByVal rayStartPt As Point2d, ByVal rayEndPt As Point2d, ByVal circleCentPt As Point2d, ByVal circleRadius As Double, ByRef intPt As Point2d) As Boolean
        Dim ray As Ray2d = New Ray2d(rayStartPt, rayEndPt)
        Dim circle As CircularArc2d = New CircularArc2d(circleCentPt, circleRadius)
        Dim intPts As Point2d() = circle.IntersectWith(ray)
        If intPts.Length < 1 Then
            Return False
        Else
            'get the nearest point
            Dim dMinDis = rayStartPt.GetDistanceTo(intPts.GetValue(0))
            intPt = intPts.GetValue(0)
            Dim iIndex As Integer = 0
            For iIndex = 1 To intPts.Length - 1
                Dim dCurDis = rayStartPt.GetDistanceTo(intPts.GetValue(iIndex))
                If dCurDis < dMinDis Then
                    dMinDis = dCurDis
                    intPt = intPts.GetValue(iIndex)
                End If
            Next iIndex
            GetRayAndCircleIntPt = True
            Return True
        End If
    End Function

End Class

