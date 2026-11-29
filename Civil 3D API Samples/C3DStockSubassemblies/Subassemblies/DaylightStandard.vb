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

Public Class DaylightStandard
    Inherits SATemplate
    Private Const SideDefault = Utilities.Right
    Private Const OmitDaylightLinkDefault = Utilities.IFalse
    Private Const FlatCutSlopeDefault = 0.166667
    Private Const FlatCutMaxHeightDefault = 5.0#
    Private Const MediumCutSlopeDefault = 0.25
    Private Const MediumCutMaxHeightDefault = 10.0#
    Private Const SteepCutSlopeDefault = 0.5
    Private Const ForeslopeWidthDefault = 12.0#
    Private Const ForeslopeSlopeDefault = 0.25
    Private Const DitchWidthDefault = 3.0#
    Private Const FlatFillSlopeDefault = 0.166667
    Private Const FlatFillMaxHeightDefault = 5.0#
    Private Const MediumFillSlopeDefault = 0.25
    Private Const MediumFillMaxHeightDefault = 10.0#
    Private Const SteepFillSlopeDefault = 0.5
    Private Const GuardrailWidthDefault = 2.0#
    Private Const GuardrailProcSlopeDefault = -0.02
    Private Const IncludeGuardrailDefault = Utilities.IFalse
    Private Const WidthToPostDefault = 1.0#

    ' only used for layout mode's implementation
    Private Const LayoutModeDistanceFeet = 10.0#
    Private Const LayoutModeDistanceMeters = 3.0#

    ' used for Guardrail
    Private Const GRTopWidth1Feet = 5.0# / 12.0#
    Private Const GRTopWidth2Feet = 8.0# / 12.0#
    Private Const GRLeftHeightFeet = 1.0#
    Private Const GRHeightFeet = 2.5
    Private Const GRTopWidth1Meters = 0.125
    Private Const GRTopWidth2Meters = 0.2
    Private Const GRLeftHeightMeters = 0.3
    Private Const GRHeightMeters = 0.75

    Private Const RoundingOption = Utilities.RoundingOption.NoneType
    Private Const RoundingBy = Utilities.RoundingBy.ByLength
    Private Const RoundingParameter = 1.5
    Private Const RoundingTesselation = 6
    Private Const PlaceMaterial = 3
    Private Const SlopeLimit1 = 1.0#
    Private Const MaterialThickness1 = 1.0#
    Private Const MaterialName1 = "Rip Rap"
    Private Const SlopeLimit2 = 0.5
    Private Const MaterialThickness2 = 0.5
    Private Const MaterialName2 = "Rip Rap"
    Private Const SlopeLimit3 = 0.25
    Private Const MaterialThickness3 = 1.0# / 3.0#
    Private Const MaterialName3 = "Seeded Grass"

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong
        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "2090"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        ' Add the input parameters we use in this script
        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsLong.Add("OmitDaylightLink", OmitDaylightLinkDefault)
        oParamsDouble.Add("FlatCutSlope", FlatCutSlopeDefault)
        oParamsDouble.Add("FlatCutMaxHeight", FlatCutMaxHeightDefault)
        oParamsDouble.Add("MediumCutSlope", MediumCutSlopeDefault)
        oParamsDouble.Add("MediumCutMaxHeight", MediumCutMaxHeightDefault)
        oParamsDouble.Add("SteepCutSlope", SteepCutSlopeDefault)
        oParamsDouble.Add("ForeslopeWidth", ForeslopeWidthDefault)
        oParamsDouble.Add("ForeslopeSlope", ForeslopeSlopeDefault)
        oParamsDouble.Add("DitchWidth", DitchWidthDefault)
        oParamsDouble.Add("FlatFillSlope", FlatFillSlopeDefault)
        oParamsDouble.Add("FlatFillMaxHeight", FlatFillMaxHeightDefault)
        oParamsDouble.Add("MediumFillSlope", MediumFillSlopeDefault)
        oParamsDouble.Add("MediumFillMaxHeight", MediumFillMaxHeightDefault)
        oParamsDouble.Add("SteepFillSlope", SteepFillSlopeDefault)
        oParamsDouble.Add("GuardrailWidth", GuardrailWidthDefault)
        oParamsDouble.Add("GuardrailProcSlope", GuardrailProcSlopeDefault)
        oParamsLong.Add("IncludeGuardrail", IncludeGuardrailDefault)
        oParamsDouble.Add("WidthToPost", WidthToPostDefault)

        oParamsLong.Add("RoundingOption", RoundingOption)
        oParamsLong.Add("RoundingBy", RoundingBy)
        oParamsLong.Add("RoundingTesselation", RoundingTesselation)
        oParamsLong.Add("PlaceMaterial", PlaceMaterial)
        oParamsDouble.Add("RoundingParameter", RoundingParameter)
        oParamsDouble.Add("SlopeLimit1", SlopeLimit1)
        oParamsDouble.Add("MaterialThickness1", MaterialThickness1)
        oParamsDouble.Add("SlopeLimit2", SlopeLimit2)
        oParamsDouble.Add("MaterialThickness2", MaterialThickness2)
        oParamsDouble.Add("SlopeLimit3", SlopeLimit3)
        oParamsDouble.Add("MaterialThickness3", MaterialThickness3)
        oParamsString.Add("MaterialName1", MaterialName1)
        oParamsString.Add("MaterialName2", MaterialName2)
        oParamsString.Add("MaterialName3", MaterialName3)
    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "2098"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "2099"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString
        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next


        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If


        '---------------------------------------------------------
        ' SideSlope dimensions
        Dim vOmitDaylightLink As Long
        Try
            vOmitDaylightLink = oParamsLong.Value("OmitDaylightLink")
        Catch
            vOmitDaylightLink = OmitDaylightLinkDefault
        End Try


        Dim vFlatCutSlope As Double
        Try
            vFlatCutSlope = oParamsDouble.Value("FlatCutSlope")
        Catch
            vFlatCutSlope = FlatCutSlopeDefault
        End Try


        Dim vFlatCutMaxHeight As Double
        Try
            vFlatCutMaxHeight = oParamsDouble.Value("FlatCutMaxHeight")
        Catch
            vFlatCutMaxHeight = FlatCutMaxHeightDefault
        End Try


        Dim vMediumCutSlope As Double
        Try
            vMediumCutSlope = oParamsDouble.Value("MediumCutSlope")
        Catch
            vMediumCutSlope = MediumCutSlopeDefault
        End Try


        Dim vMediumCutMaxHeight As Double
        Try
            vMediumCutMaxHeight = oParamsDouble.Value("MediumCutMaxHeight")
        Catch
            vMediumCutMaxHeight = MediumCutMaxHeightDefault
        End Try


        Dim vSteepCutSlope As Double
        Try
            vSteepCutSlope = oParamsDouble.Value("SteepCutSlope")
        Catch
            vSteepCutSlope = SteepCutSlopeDefault
        End Try


        Dim vForeSlopeWidth As Double
        Try
            vForeSlopeWidth = oParamsDouble.Value("ForeslopeWidth")
        Catch
            vForeSlopeWidth = ForeslopeWidthDefault
        End Try


        Dim vForeSlopeSlope As Double
        Try
            vForeSlopeSlope = oParamsDouble.Value("ForeslopeSlope")
        Catch
            vForeSlopeSlope = ForeslopeSlopeDefault
        End Try


        Dim vDitchWidth As Double
        Try
            vDitchWidth = oParamsDouble.Value("DitchWidth")
        Catch
            vDitchWidth = DitchWidthDefault
        End Try


        Dim vFlatFillSlope As Double
        Try
            vFlatFillSlope = oParamsDouble.Value("FlatFillSlope")
        Catch
            vFlatFillSlope = FlatFillSlopeDefault
        End Try


        Dim vFlatFillMaxHeight As Double
        Try
            vFlatFillMaxHeight = oParamsDouble.Value("FlatFillMaxHeight")
        Catch
            vFlatFillMaxHeight = FlatFillMaxHeightDefault
        End Try


        Dim vMediumFillSlope As Double
        Try
            vMediumFillSlope = oParamsDouble.Value("MediumFillSlope")
        Catch
            vMediumFillSlope = MediumFillSlopeDefault
        End Try


        Dim vMediumFillMaxHeight As Double
        Try
            vMediumFillMaxHeight = oParamsDouble.Value("MediumFillMaxHeight")
        Catch
            vMediumFillMaxHeight = MediumFillMaxHeightDefault
        End Try


        Dim vSteepFillSlope As Double
        Try
            vSteepFillSlope = oParamsDouble.Value("SteepFillSlope")
        Catch
            vSteepFillSlope = SteepFillSlopeDefault
        End Try


        Dim vGuardrailWidth As Double
        Try
            vGuardrailWidth = oParamsDouble.Value("GuardrailWidth")
        Catch
            vGuardrailWidth = GuardrailWidthDefault
        End Try


        Dim vGuardrailProcSlope As Double
        Try
            vGuardrailProcSlope = oParamsDouble.Value("GuardrailProcSlope")
        Catch
            vGuardrailProcSlope = GuardrailProcSlopeDefault
        End Try


        Dim vIncludeGuardrail As Long
        Try
            vIncludeGuardrail = oParamsLong.Value("IncludeGuardrail")
        Catch
            vIncludeGuardrail = IncludeGuardrailDefault
        End Try


        Dim vWidthToPost As Double
        Try
            vWidthToPost = oParamsDouble.Value("WidthToPost")
        Catch
            vWidthToPost = WidthToPostDefault
        End Try


        'Get Rounding values:
        Dim vRoundingOption As Long
        Try
            vRoundingOption = oParamsLong.Value("RoundingOption")
        Catch
            vRoundingOption = RoundingOption
        End Try

        Dim vRoundingBy As Long
        Try
            vRoundingBy = oParamsLong.Value("RoundingBy")
        Catch
            vRoundingBy = RoundingBy
        End Try


        Dim vRoundingTesselation As Long
        Try
            vRoundingTesselation = oParamsLong.Value("RoundingTesselation")
        Catch
            vRoundingTesselation = RoundingTesselation
        End Try

        If vRoundingTesselation <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingTesselation", "DaylightStandard")
            vRoundingTesselation = RoundingTesselation
        ElseIf vRoundingTesselation > 10 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "RoundingTesselation", "DaylightStandard")
            vRoundingTesselation = RoundingTesselation
        End If

        Dim vRoundingParameter As Double
        Try
            vRoundingParameter = oParamsDouble.Value("RoundingParameter")
        Catch
            vRoundingParameter = RoundingParameter
        End Try

        If vRoundingParameter <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingParameter", "DaylightStandard")
            vRoundingParameter = RoundingParameter
        End If

        'Get Material Values:
        Dim vPlaceMaterial As Long
        Try
            vPlaceMaterial = oParamsLong.Value("PlaceMaterial")
        Catch
            vPlaceMaterial = PlaceMaterial
        End Try


        Dim vSlopeLimit1 As Double
        Try
            vSlopeLimit1 = oParamsDouble.Value("SlopeLimit1")
        Catch
            vSlopeLimit1 = SlopeLimit1
        End Try

        Dim vSlopeLimit2 As Double
        Try
            vSlopeLimit2 = oParamsDouble.Value("SlopeLimit2")
        Catch
            vSlopeLimit2 = SlopeLimit2
        End Try

        Dim vSlopeLimit3 As Double
        Try
            vSlopeLimit3 = oParamsDouble.Value("SlopeLimit3")
        Catch
            vSlopeLimit3 = SlopeLimit3
        End Try


        If vSlopeLimit3 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightStandard")
            vSlopeLimit3 = SlopeLimit3
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightStandard")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightStandard")
            vSlopeLimit1 = vSlopeLimit2
        End If

        Dim vMaterialThickness1 As Double
        Try
            vMaterialThickness1 = oParamsDouble.Value("MaterialThickness1")
        Catch
            vMaterialThickness1 = MaterialThickness1
        End Try

        Dim vMaterialThickness2 As Double
        Try
            vMaterialThickness2 = oParamsDouble.Value("MaterialThickness2")
        Catch
            vMaterialThickness2 = MaterialThickness2
        End Try

        Dim vMaterialThickness3 As Double
        Try
            vMaterialThickness3 = oParamsDouble.Value("MaterialThickness3")
        Catch
            vMaterialThickness3 = MaterialThickness3
        End Try

        If vMaterialThickness1 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightStandard")
            vMaterialThickness1 = MaterialThickness1
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightStandard")
            vMaterialThickness2 = MaterialThickness2
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightStandard")
            vMaterialThickness3 = MaterialThickness3
        End If

        Dim vMaterialName1 As String
        Try
            vMaterialName1 = oParamsString.Value("MaterialName1")
        Catch
            vMaterialName1 = MaterialName1
        End Try

        Dim vMaterialName2 As String
        Try
            vMaterialName2 = oParamsString.Value("MaterialName2")
        Catch
            vMaterialName2 = MaterialName2
        End Try

        Dim vMaterialName3 As String
        Try
            vMaterialName3 = oParamsString.Value("MaterialName3")
        Catch
            vMaterialName3 = MaterialName3
        End Try


        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then

        Else
            'convert to grades (x:1 format)
            If vFlatCutSlope <> 0 Then vFlatCutSlope = 1 / vFlatCutSlope
            If vMediumCutSlope <> 0 Then vMediumCutSlope = 1 / vMediumCutSlope
            If vSteepCutSlope <> 0 Then vSteepCutSlope = 1 / vSteepCutSlope
            If vFlatFillSlope <> 0 Then vFlatFillSlope = 1 / vFlatFillSlope
            If vMediumFillSlope <> 0 Then vMediumFillSlope = 1 / vMediumFillSlope
            If vSteepFillSlope <> 0 Then vSteepFillSlope = 1 / vSteepFillSlope
            If vForeSlopeSlope <> 0 Then vForeSlopeSlope = 1 / vForeSlopeSlope
            If vGuardrailProcSlope <> 0 Then vGuardrailProcSlope = 1 / vGuardrailProcSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If

        '-------------------------------------------------------------------------------
        ' Check user input
        If vMediumCutSlope - vSteepCutSlope > 0.00001 Or vFlatCutSlope - vMediumCutSlope > 0.00001 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Steep Cut Slope should be larger than Medium Cut Slope and Medium Cut Slope should  be larger than Flat Cut Slope. Use default value.", "DaylightStandard")
            vFlatCutSlope = FlatCutSlopeDefault
            vMediumCutSlope = MediumCutSlopeDefault
            vSteepCutSlope = SteepCutSlopeDefault
        End If

        If vMediumFillSlope - vSteepFillSlope > 0.00001 Or vFlatFillSlope - vMediumFillSlope > 0.00001 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Steep Fill Slope should be larger than Medium Fill Slope and Medium Fill Slope should  be larger than Flat Fill Slope. Use default value.", "DaylightStandard")
            vFlatFillSlope = FlatFillSlopeDefault
            vMediumFillSlope = MediumFillSlopeDefault
            vSteepFillSlope = SteepFillSlopeDefault
        End If

        If vFlatCutMaxHeight > vMediumCutMaxHeight Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Medium Cut Max Height should  be larger than Flat Cut Max Height. Use default value.", "DaylightStandard")
            vFlatCutMaxHeight = FlatCutMaxHeightDefault
            vMediumCutMaxHeight = MediumCutMaxHeightDefault
        End If

        If vFlatFillMaxHeight > vMediumFillMaxHeight Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Medium Fill Max Height should  be larger than Flat Fill Max Height. Use default value.", "DaylightStandard")
            vFlatFillMaxHeight = FlatFillMaxHeightDefault
            vMediumFillMaxHeight = MediumFillMaxHeightDefault
        End If

        If vFlatCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FlatCutSlope", "DaylightStandard")
            vFlatCutSlope = FlatCutSlopeDefault
        End If

        If vMediumCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MediumCutSlope", "DaylightStandard")
            vMediumCutSlope = MediumCutSlopeDefault
        End If

        If vSteepCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "SteepCutSlope", "DaylightStandard")
            vSteepCutSlope = SteepCutSlopeDefault
        End If

        If vForeSlopeSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Foreslope Slope", "DaylightStandard")
            vForeSlopeSlope = ForeslopeSlopeDefault
        End If

        If vFlatFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Flat Fill Slope", "DaylightStandard")
            vFlatFillSlope = FlatFillSlopeDefault
        End If

        If vMediumFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Medium Fill Slope", "DaylightStandard")
            vMediumFillSlope = MediumFillSlopeDefault
        End If

        If vSteepFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Steep Fill Slope", "DaylightStandard")
            vSteepFillSlope = SteepFillSlopeDefault
        End If

        If vGuardrailWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Guardrail Width", "DaylightStandard")
            vGuardrailWidth = GuardrailWidthDefault
        End If

        If vFlatCutMaxHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Flat Cut Max Height", "DaylightStandard")
            vFlatCutMaxHeight = FlatCutMaxHeightDefault
        End If

        If vMediumCutMaxHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "MediumCutMaxHeight", "DaylightStandard")
            vMediumCutMaxHeight = MediumCutMaxHeightDefault
        End If

        If vForeSlopeWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ForeslopeWidth", "DaylightStandard")
            vForeSlopeWidth = ForeslopeWidthDefault
        End If

        If vDitchWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DitchWidth", "DaylightStandard")
            vDitchWidth = DitchWidthDefault
        End If

        If vFlatFillMaxHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "FlatFillMaxHeight", "DaylightStandard")
            vFlatFillMaxHeight = FlatFillMaxHeightDefault
        End If

        If vMediumFillMaxHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "MediumFillMaxHeight", "DaylightStandard")
            vMediumFillMaxHeight = MediumFillMaxHeightDefault
        End If

        'On Error GoTo ErrorHandler
        '---------------------------------------------------------
        ' Define codes for points, links
        Dim sPointCodeArray(0 To 8, 0 To 2) As String
        Dim sLinkCodeArray(0 To 4, 0 To 1) As String

        FillCodesFromTable(sPointCodeArray, sLinkCodeArray)

        Dim dHorzArray(0 To 5) As Double
        Dim dVertArray(0 To 5) As Double

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oShapes As ShapeCollection
        oShapes = corridorState.Shapes

        Dim oLinkPointArray(1) As Point
        Dim oLinkArray(0 To 3) As Link

        Dim oPoint1 As Point
        Dim oPoint2 As Point = Nothing
        Dim oPoint3 As Point = Nothing
        Dim oPoint4 As Point = Nothing
        Dim oPoint5 As Point

        '---------------------------------------------------------
        ' In layout mode, don't compute sideslope
        If (corridorState.Mode = CorridorMode.Layout) Then

            Dim dTempWidth As Double
            If Utilities.IsProjectUnitsFeet() = True Then
                dTempWidth = LayoutModeDistanceFeet
            Else
                dTempWidth = LayoutModeDistanceMeters
            End If

            dHorzArray(1) = 0
            dVertArray(1) = 0
            oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            Try
                oPoint1.Codes.TryAdd(sPointCodeArray(2, 0))
            Catch
            End Try

            dHorzArray(2) = dTempWidth * dFlip
            dVertArray(2) = 0 - dTempWidth * vFlatFillSlope
            oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
            Try
                oPoint2.Codes.TryAdd(sPointCodeArray(6, 0))
            Catch
            End Try
            Try
                oPoint2.Codes.TryAdd(sPointCodeArray(6, 1)) 'fill
            Catch
            End Try

            dHorzArray(3) = dFlip * vForeSlopeWidth
            dVertArray(3) = 0 - vForeSlopeWidth * vForeSlopeSlope
            oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
            Try
                oPoint3.Codes.TryAdd(sPointCodeArray(3, 0))
            Catch
            End Try
            Try
                oPoint3.Codes.TryAdd(sPointCodeArray(3, 1))
            Catch
            End Try

            dHorzArray(4) = dHorzArray(3) + dFlip * vDitchWidth
            dVertArray(4) = dVertArray(3)
            oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
            Try
                oPoint4.Codes.TryAdd(sPointCodeArray(5, 0))
            Catch
            End Try
            Try
                oPoint4.Codes.TryAdd(sPointCodeArray(5, 1))
            Catch
            End Try
            Try
                oPoint4.Codes.TryAdd(sPointCodeArray(5, 2))
            Catch
            End Try

            dHorzArray(5) = dHorzArray(4) + dFlip * dTempWidth
            dVertArray(5) = dVertArray(4) + dTempWidth * vFlatCutSlope
            oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")
            Try
                oPoint5.Codes.TryAdd(sPointCodeArray(7, 0))
            Catch
            End Try
            Try
                oPoint5.Codes.TryAdd(sPointCodeArray(7, 1)) 'cut
            Catch
            End Try

            '-------------------------------------------------------
            ' Link array
            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint2
            If vOmitDaylightLink = Utilities.IFalse Then
                oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)

                Try
                    oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                Catch
                End Try
                Try
                    oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
                Catch
                End Try
                Try
                    oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 0))
                Catch
                End Try
                Try
                    oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 1)) 'fill
                Catch
                End Try
            End If
            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint3
            oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            Try
                oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 0))
                oLinkArray(1).Codes.TryAdd(Codes.Slope_Link.Code)
            Catch
            End Try
            Try
                oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 1))
            Catch
            End Try

            oLinkPointArray(0) = oPoint3
            oLinkPointArray(1) = oPoint4
            oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
            Try
                oLinkArray(2).Codes.TryAdd(sLinkCodeArray(1, 0))
                oLinkArray(2).Codes.TryAdd(Codes.Ditch.Code)
            Catch
            End Try
            Try
                oLinkArray(2).Codes.TryAdd(sLinkCodeArray(1, 1))
            Catch
            End Try

            oLinkPointArray(0) = oPoint4
            oLinkPointArray(1) = oPoint5
            If vOmitDaylightLink = Utilities.IFalse Then
                oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)
                Try
                    oLinkArray(3).Codes.TryAdd(sLinkCodeArray(1, 0))
                Catch
                End Try
                Try
                    oLinkArray(3).Codes.TryAdd(sLinkCodeArray(1, 1))
                Catch
                End Try
                Try
                    oLinkArray(3).Codes.TryAdd(sLinkCodeArray(3, 0))
                Catch
                End Try
                Try
                    oLinkArray(3).Codes.TryAdd(sLinkCodeArray(3, 1)) 'cut
                Catch
                End Try

            End If
            Exit Sub

        End If

        ' On Error Resume Next
        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Dim oTargetDTMId As ObjectId
        Try
            oTargetDTMId = oParamsSurface.Value("TargetDTM")
        Catch
            oTargetDTMId = Nothing
        End Try
        If Nothing = oTargetDTMId Then
            corridorState.RecordError(CorridorError.LogicalNameNotFound, CorridorErrorLevel.AsWarning, "Logical Name: 'TargetDTM'", "DaylightStandard", True)
            Exit Sub
        End If
        ' On Error GoTo ErrorHandler

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignmentId As ObjectId 'AeccAlignment
        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        Dim oCutTestPoint As New PointInMem
        With oCutTestPoint
            .Station = oOrigin.Station
            .Offset = oOrigin.Offset + dFlip * (vForeSlopeWidth + vDitchWidth)
            .Elevation = oOrigin.Elevation - vForeSlopeWidth * vForeSlopeSlope
        End With


        Dim oFrontSlopeEnd As New PointInMem
        With oFrontSlopeEnd
            .Station = oOrigin.Station
            .Offset = oOrigin.Offset + dFlip * vForeSlopeWidth
            .Elevation = oOrigin.Elevation - vForeSlopeWidth * vForeSlopeSlope
        End With

        Dim oIntersectionPointWithSurface As IPoint = Nothing
        'intersection with flat slope
        Dim oFlatIntersectionPointWithSurface As IPoint = Nothing
        'intersection with medium slope
        Dim oMediumIntersectionPointWithSurface As IPoint = Nothing
        'intersection with steep slope
        Dim oSteepIntersectionPointWithSurface As IPoint = Nothing
        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        ' Dim bFill_Cut_TestPoint As Boolean
        Dim eFilOrCut As Utilities.FillOrCut 'Fill_Or_Cut
        eFilOrCut = Utilities.FillOrCut.UndefinedSituation

        If corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oOrigin) Then
            eFilOrCut = Utilities.FillOrCut.FillSituation
        Else
            eFilOrCut = Utilities.FillOrCut.CutSituation
        End If

        'determine whether the cut condition can change to the fill condition
        Dim bChanged As Boolean
        bChanged = False
        'check whether need guardrail widening or not


        'check whether the cut condition need to be changed to the fill condition
        Dim oFrontIntersectionPointWithSurface As IPoint 'Cut section truncated on the Front link
        Dim oDitchIntersectionPointWithSurface As IPoint 'Cut section truncated on the Ditch link
        ' On Error Resume Next

        Try
            oFrontIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), -vForeSlopeSlope)
        Catch
            oFrontIntersectionPointWithSurface = Nothing
        End Try
        If Not oFrontIntersectionPointWithSurface Is Nothing Then
            If Abs(oFrontIntersectionPointWithSurface.Offset) > Abs(oFrontSlopeEnd.Offset) Then
                oFrontIntersectionPointWithSurface = Nothing
            End If
        End If
        Try
            oDitchIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oFrontSlopeEnd, Not (vSide = Utilities.Left), 0)
        Catch
            oDitchIntersectionPointWithSurface = Nothing
        End Try
        If Not oDitchIntersectionPointWithSurface Is Nothing Then
            If Abs(oDitchIntersectionPointWithSurface.Offset) > Abs(oCutTestPoint.Offset) Then
                oDitchIntersectionPointWithSurface = Nothing
            End If
        End If

        If (Not oFrontIntersectionPointWithSurface Is Nothing) Or (Not oDitchIntersectionPointWithSurface Is Nothing) Then
            eFilOrCut = Utilities.FillOrCut.FillSituation
            bChanged = True
        End If

        'On Error GoTo ErrorHandler

        'define variable for output parameters
        Dim dDaylightOffset As Double
        Dim dDaylightElevation As Double

        'determine whether has found the best intersection
        Dim bFindIntersection As Boolean
        bFindIntersection = False

        '$$$$$$$$$$$
        'Modify the type of tesselatedPts from Point to IPoint for defect 997863
        Dim tesselatedPts() As IPoint  'PointInMem
        Dim nIndex As Integer
        Dim dTangentLength1 As Double
        Dim dTangentLength2 As Double
        Dim dSlope As Double
        Dim dSlope2 As Double
        Dim dblOffset As Double
        Dim dblHeightDifference As Double
        Dim oSampleBeginPoint As New PointInMem
        Dim oSampleEndPoint As New PointInMem
        Dim arrSampledSectionLinks As SampledSectionLinkCollection
        Dim oSampledSectionLink As SampledSectionLink
        Dim bSuccedd As Boolean
        Dim dMaterialThick As Double
        Dim strMaterialName As String = Nothing
        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point
        'Dim oShapeLinkArray(1 To 4) As Link
        Dim oShapeLinkArray(0 To 3) As Link

        Dim oPointArray(1) As Point
        Dim oLink As Link
        Dim dEndSampleElevation As Double

        '**********************************************************************
        'Fix hook point related defect.
        Dim oHookPoint2 As Point
        Dim oHookPoint3 As Point
        Dim oHookPoint4 As Point
        Dim oHookPoint5 As Point

        Dim oLastPoint As New PointInMem
        '**********************************************************************

        If eFilOrCut = Utilities.FillOrCut.CutSituation Then
            dHorzArray(1) = 0
            dVertArray(1) = 0
            oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            Try
                oPoint1.Codes.TryAdd(sPointCodeArray(1, 0))
            Catch
            End Try

            '**********************************************************************
            'Fix hook point related defect.
            'Point Index 2,3,4,5 should be reserved for the Hook point. 
            'The coordinate used here(oPoint1) is just a placeholder, after finishing calculation:
            'Point Index 2,5: Fill in it the "Last Point" both in Fill and Cut Condition.
            'Point Index 3  : Fill in it the "Second Point" in Cut Condition or the "Last Point" in Fill Condition.
            'Point Index 4  : Fill in it the "Third Point" in Cut Condition or the "Last Point" in Fill Condition.
            oHookPoint2 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation, "")   'Point Index 2
            oHookPoint3 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation, "")   'Point Index 3
            oHookPoint4 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation, "")   'Point Index 4
            oHookPoint5 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation, "")   'Point Index 5
            '**********************************************************************

            dHorzArray(2) = dFlip * vForeSlopeWidth
            dVertArray(2) = 0 - vForeSlopeWidth * vForeSlopeSlope
            oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
            Try
                oPoint2.Codes.TryAdd(sPointCodeArray(3, 0))
            Catch
            End Try
            Try
                oPoint2.Codes.TryAdd(sPointCodeArray(3, 1))
            Catch
            End Try

            '**********************************************************************
            'Fix hook point related defect.
            'Point Index 3  : Fill in it the "Second Point" in Cut Condition
            With oHookPoint3
                .Offset = oPoint2.Offset
                .Elevation = oPoint2.Elevation
            End With
            '**********************************************************************

            dHorzArray(3) = dHorzArray(2) + dFlip * vDitchWidth
            dVertArray(3) = dVertArray(2)
            oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
            Try
                oPoint3.Codes.TryAdd(sPointCodeArray(5, 0))
            Catch
            End Try
            Try
                oPoint3.Codes.TryAdd(sPointCodeArray(5, 1))
            Catch
            End Try
            Try
                oPoint3.Codes.TryAdd(sPointCodeArray(5, 2))
            Catch
            End Try

            '**********************************************************************
            'Fix hook point related defect.
            'Point Index 4  : Fill in it the "Third Point" in Cut Condition
            With oHookPoint4
                .Offset = oPoint3.Offset
                .Elevation = oPoint3.Elevation
            End With
            '**********************************************************************

            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint2
            oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
            Try
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                oLinkArray(0).Codes.TryAdd(Codes.Slope_Link.Code)
            Catch
            End Try
            Try
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
            Catch
            End Try

            'add material shape
            If vPlaceMaterial = 0 Then
                dSlope = (oPoint2.Elevation - oPoint1.Elevation) / (oPoint2.Offset - oPoint1.Offset)

                If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness1
                    End If
                    strMaterialName = vMaterialName1
                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness2
                    End If
                    strMaterialName = vMaterialName2
                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness3
                    End If
                    strMaterialName = vMaterialName3
                Else
                    dMaterialThick = -1.0#
                End If
                If dMaterialThick > 0.0# Then
                    oMaterialPt1 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation - dMaterialThick, "")
                    oMaterialPt2 = corridorPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                    oShapeLinkArray(0) = oLinkArray(0)
                    oPointArray(0) = oPoint2
                    oPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                    oPointArray(0) = oMaterialPt2
                    oPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                    oPointArray(0) = oMaterialPt1
                    oPointArray(1) = oPoint1
                    oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                    oShapes.Add(oShapeLinkArray, strMaterialName)
                    Try
                        oLinkArray(0).Codes.Remove(sLinkCodeArray(1, 1))
                    Catch
                    End Try
                End If
            End If

            oLinkPointArray(0) = oPoint2
            oLinkPointArray(1) = oPoint3
            oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            Try
                oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 0))
                oLinkArray(1).Codes.TryAdd(Codes.Ditch.Code)
            Catch
            End Try
            Try
                oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 1))
            Catch
            End Try

            If vPlaceMaterial = 0 Then
                dSlope = 0.0#

                If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness1
                    End If
                    strMaterialName = vMaterialName1
                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness2
                    End If
                    strMaterialName = vMaterialName2
                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness3
                    End If
                    strMaterialName = vMaterialName3
                Else
                    dMaterialThick = -1.0#
                End If
                If dMaterialThick > 0.0# Then
                    oMaterialPt1 = corridorPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                    oMaterialPt2 = corridorPoints.Add(oPoint3.Offset, oPoint3.Elevation - dMaterialThick, "")
                    oShapeLinkArray(0) = oLinkArray(1)
                    oPointArray(0) = oPoint3
                    oPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                    oPointArray(0) = oMaterialPt2
                    oPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                    oPointArray(0) = oMaterialPt1
                    oPointArray(1) = oPoint2
                    oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                    oShapes.Add(oShapeLinkArray, strMaterialName)
                    Try
                        oLinkArray(1).Codes.Remove(sLinkCodeArray(1, 1))
                    Catch
                    End Try
                End If
            End If

            'On Error Resume Next
            Try
                oFlatIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oCutTestPoint, Not (vSide = Utilities.Left), vFlatCutSlope)
            Catch
                oFlatIntersectionPointWithSurface = Nothing
            End Try

            Try
                oMediumIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oCutTestPoint, Not (vSide = Utilities.Left), vMediumCutSlope)
            Catch
                oMediumIntersectionPointWithSurface = Nothing
            End Try

            Try
                oSteepIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oCutTestPoint, Not (vSide = Utilities.Left), vSteepCutSlope)
            Catch
                oSteepIntersectionPointWithSurface = Nothing
            End Try

            'On Error GoTo ErrorHandler
            If Not oSteepIntersectionPointWithSurface Is Nothing Then
                bFindIntersection = False
                If Not oFlatIntersectionPointWithSurface Is Nothing Then
                    If oFlatIntersectionPointWithSurface.Elevation - oCutTestPoint.Elevation <= vFlatCutMaxHeight Then
                        oIntersectionPointWithSurface = oFlatIntersectionPointWithSurface
                        'find the best intersection
                        bFindIntersection = True
                    End If
                End If
                If bFindIntersection = False Then
                    If Not oMediumIntersectionPointWithSurface Is Nothing Then
                        If oMediumIntersectionPointWithSurface.Elevation - oCutTestPoint.Elevation <= vMediumCutMaxHeight Then
                            oIntersectionPointWithSurface = oMediumIntersectionPointWithSurface
                            bFindIntersection = True
                        End If
                    End If
                End If
                If bFindIntersection = False Then
                    oIntersectionPointWithSurface = oSteepIntersectionPointWithSurface
                    bFindIntersection = True
                End If
                dHorzArray(4) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                dVertArray(4) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation

                ' if not omit link, add the last point and link
                If vOmitDaylightLink = Utilities.IFalse Then
                    oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
                    Try
                        oPoint4.Codes.TryAdd(sPointCodeArray(7, 0))
                    Catch
                    End Try
                    Try
                        oPoint4.Codes.TryAdd(sPointCodeArray(7, 1))
                    Catch
                    End Try
                End If

                dDaylightOffset = dHorzArray(4)
                dDaylightElevation = dVertArray(4)

                ' if not omit link, add the last point and link
                If vOmitDaylightLink = Utilities.IFalse Then
                    'begin rounding
                    If vRoundingOption <> Utilities.RoundingOption.NoneType Then

                        'calculate dSlope2 and dTangentLength2 which is on the ground

                        oSampleBeginPoint.Offset = oIntersectionPointWithSurface.Offset
                        oSampleBeginPoint.Elevation = oIntersectionPointWithSurface.Elevation
                        oSampleBeginPoint.Station = oIntersectionPointWithSurface.Station

                        oSampleEndPoint.Station = oSampleBeginPoint.Station
                        If vSide <> Utilities.Left Then
                            oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
                        Else
                            oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
                        End If
                        'Dim dEndSampleElevation As Double
                        Utilities.CalcElevationOnSurface(oTargetDTMId, oAlignmentId, corridorState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                        oSampleEndPoint.Elevation = dEndSampleElevation

                        arrSampledSectionLinks = corridorState.SampleSection(oTargetDTMId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                        For Each oSampledSectionLink In arrSampledSectionLinks
                            oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                            oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                            Exit For
                        Next

                        dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                        dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

                        'begin rounding
                        dSlope = (oPoint4.Elevation - oPoint3.Elevation) / (oPoint4.Offset - oPoint3.Offset)
                        If vSide = Utilities.Left Then
                            dSlope = -dSlope
                        End If
                        dTangentLength1 = Abs(oPoint4.Offset - oPoint3.Offset) * Abs(Cos(Atan(dSlope)))
                        ReDim tesselatedPts(vRoundingTesselation + 2)

                        bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, dSlope, dSlope2, vRoundingOption, vRoundingBy, _
                                        vRoundingParameter, vRoundingTesselation, dTangentLength1, dTangentLength2, vSide <> Utilities.Left, tesselatedPts)
                        If bSuccedd = False Then
                            Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightStandard")
                            Exit Sub
                        Else
                            Try
                                oPoint4.Codes.TryAdd(sPointCodeArray(8, 0))
                            Catch
                            End Try
                            Try
                                oPoint4.Codes.Remove(sPointCodeArray(7, 0))
                            Catch
                            End Try
                            Try
                                oPoint4.Codes.Remove(sPointCodeArray(7, 1))
                            Catch
                            End Try
                            For nIndex = 0 To vRoundingTesselation + 1
                                dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                If nIndex < vRoundingTesselation + 1 Then
                                    tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                Else
                                    tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, sPointCodeArray(2, 0))
                                    Utilities.AddCodeToPoint(7, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                                End If
                                If nIndex = 0 Then
                                    oLinkPointArray(0) = oPoint3
                                    oLinkPointArray(1) = tesselatedPts(0)
                                Else
                                    oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                    oLinkPointArray(1) = tesselatedPts(nIndex)
                                End If

                                oLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                                Try
                                    oLink.Codes.TryAdd(sLinkCodeArray(3, 0))
                                Catch
                                End Try
                                Try
                                    oLink.Codes.TryAdd(sLinkCodeArray(3, 1))
                                Catch
                                End Try
                                If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                                    If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness1
                                        End If
                                        strMaterialName = vMaterialName1
                                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness2
                                        End If
                                        strMaterialName = vMaterialName2
                                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness3
                                        End If
                                        strMaterialName = vMaterialName3
                                    Else
                                        dMaterialThick = -1.0#
                                    End If
                                    If dMaterialThick > 0.0# Then
                                        oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                                        oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                                        oShapeLinkArray(0) = oLink
                                        oPointArray(0) = oLinkPointArray(1)
                                        oPointArray(1) = oMaterialPt2
                                        oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                        oPointArray(0) = oMaterialPt2
                                        oPointArray(1) = oMaterialPt1
                                        oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                        oPointArray(0) = oMaterialPt1
                                        oPointArray(1) = oLinkPointArray(0)
                                        oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                        oShapes.Add(oShapeLinkArray, strMaterialName)
                                    Else
                                        Try
                                            oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                        Catch
                                        End Try
                                    End If
                                Else
                                    Try
                                        oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                    Catch
                                    End Try
                                End If

                            Next nIndex
                            dDaylightOffset = tesselatedPts(UBound(tesselatedPts) - 1).Offset - oOrigin.Offset
                            dDaylightElevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation - oOrigin.Elevation
                        End If
                    Else
                        oLinkPointArray(0) = oPoint3
                        oLinkPointArray(1) = oPoint4
                        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
                        Try
                            oLinkArray(2).Codes.TryAdd(sLinkCodeArray(1, 0))
                        Catch
                        End Try
                        Try
                            oLinkArray(2).Codes.TryAdd(sLinkCodeArray(1, 1))
                        Catch
                        End Try
                        Try
                            oLinkArray(2).Codes.TryAdd(sLinkCodeArray(3, 0))
                        Catch
                        End Try
                        Try
                            oLinkArray(2).Codes.TryAdd(sLinkCodeArray(3, 1)) 'cut
                        Catch
                        End Try

                        If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                            dSlope = (oPoint4.Elevation - oPoint3.Elevation) / (oPoint4.Offset - oPoint3.Offset)
                            If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
                                oMaterialPt1 = corridorPoints.Add(oPoint3.Offset, oPoint3.Elevation - dMaterialThick, "")
                                oMaterialPt2 = corridorPoints.Add(oPoint4.Offset, oPoint4.Elevation - dMaterialThick, "")
                                oShapeLinkArray(0) = oLinkArray(2)
                                oPointArray(0) = oPoint4
                                oPointArray(1) = oMaterialPt2
                                oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                oPointArray(0) = oMaterialPt2
                                oPointArray(1) = oMaterialPt1
                                oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                oPointArray(0) = oMaterialPt1
                                oPointArray(1) = oPoint3
                                oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                oShapes.Add(oShapeLinkArray, strMaterialName)
                                Try
                                    oLinkArray(2).Codes.Remove(sLinkCodeArray(1, 1))
                                Catch
                                End Try
                            End If
                        End If
                    End If

                    ' If NOT omit the daylight link:
                    '**********************************************************************
                    'Fix hook point related defect.
                    With oLastPoint
                        .Offset = dDaylightOffset
                        .Elevation = dDaylightElevation
                    End With
                    '**********************************************************************
                Else
                    ' If omit the daylight link, the "Last Point" should be the oPoint3
                    '**********************************************************************
                    'Fix hook point related defect.
                    With oLastPoint
                        .Offset = oPoint3.Offset
                        .Elevation = oPoint3.Elevation
                    End With
                    '**********************************************************************

                End If
            Else
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightStandard")
                Exit Sub
            End If


            '**********************************************************************
            'Fix hook point related defect.
            'Point Index 2, 5  : Fill in it the "Last Point" in Cut Condition
            With oHookPoint2
                .Offset = oLastPoint.Offset
                .Elevation = oLastPoint.Elevation
            End With

            With oHookPoint5
                .Offset = oLastPoint.Offset
                .Elevation = oLastPoint.Elevation
            End With
            '**********************************************************************
        ElseIf eFilOrCut = Utilities.FillOrCut.FillSituation Then


            dHorzArray(1) = 0
            dVertArray(1) = 0
            oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            Try
                oPoint1.Codes.TryAdd(sPointCodeArray(2, 0))
            Catch
            End Try
            Try
                oPoint1.Codes.TryAdd(sPointCodeArray(2, 1))
            Catch
            End Try

            '**********************************************************************
            'Fix hook point related defect.
            'Point Index 2,3,4,5 should be reserved for the Hook point. 
            'The coordinate used here(oPoint1) is just a placeholder, we would change it after finishing calculation:
            'Point Index 2,5: Fill in it the "Last Point" both in Fill and Cut Condition.
            'Point Index 3  : Fill in it the "Third Point" in Cut Condition or the "Last Point" in Fill Condition.
            'Point Index 4  : Fill in it the "Inverse Second Point" in Cut Condition or the "Last Point" in Fill Condition.
            oHookPoint2 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation, "")   'Point Index 2
            oHookPoint3 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation, "")   'Point Index 3
            oHookPoint4 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation, "")   'Point Index 4
            oHookPoint5 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation, "")   'Point Index 5
            '**********************************************************************

            Dim oEndGuardrail As New PointInMem 'the end point of guardrail
            Dim oStartGuardrail As New PointInMem 'the start point of guardrail
            If bChanged = False Then
                bFindIntersection = False
                ' On Error Resume Next
                Try
                    oFlatIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), -vFlatFillSlope)
                Catch
                    oFlatIntersectionPointWithSurface = Nothing
                End Try

                Try
                    oMediumIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), -vMediumFillSlope)
                Catch
                    oMediumIntersectionPointWithSurface = Nothing
                End Try
                'On Error GoTo ErrorHandler
                'do not need guardrail widening
                If Not oMediumIntersectionPointWithSurface Is Nothing Then
                    If Not oFlatIntersectionPointWithSurface Is Nothing Then
                        If oOrigin.Elevation - oFlatIntersectionPointWithSurface.Elevation <= vFlatFillMaxHeight Then
                            oIntersectionPointWithSurface = oFlatIntersectionPointWithSurface
                            'find the best intersection
                            bFindIntersection = True
                        End If
                    End If
                    If bFindIntersection = False Then
                        If oOrigin.Elevation - oMediumIntersectionPointWithSurface.Elevation <= vMediumFillMaxHeight Then
                            oIntersectionPointWithSurface = oMediumIntersectionPointWithSurface
                            bFindIntersection = True
                        Else
                            'need guardrail widen
                            GoTo AddGuardrail
                        End If
                    End If
                    dHorzArray(2) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                    dVertArray(2) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                    ' if not omit link, add the last point and link
                    If vOmitDaylightLink = Utilities.IFalse Then
                        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                        Try
                            oPoint2.Codes.TryAdd(sPointCodeArray(6, 0))
                        Catch
                        End Try
                        Try
                            oPoint2.Codes.TryAdd(sPointCodeArray(6, 1))
                        Catch
                        End Try

                        'begin rounding
                        If vRoundingOption <> Utilities.RoundingOption.NoneType Then

                            'calculate dSlope2 and dTangentLength2 which is on the ground

                            oSampleBeginPoint.Offset = oIntersectionPointWithSurface.Offset
                            oSampleBeginPoint.Elevation = oIntersectionPointWithSurface.Elevation
                            oSampleBeginPoint.Station = oIntersectionPointWithSurface.Station

                            oSampleEndPoint.Station = oSampleBeginPoint.Station
                            If vSide <> Utilities.Left Then
                                oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
                            Else
                                oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
                            End If
                            Utilities.CalcElevationOnSurface(oTargetDTMId, oAlignmentId, corridorState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                            oSampleEndPoint.Elevation = dEndSampleElevation

                            arrSampledSectionLinks = corridorState.SampleSection(oTargetDTMId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                            For Each oSampledSectionLink In arrSampledSectionLinks
                                oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                                oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                                Exit For
                            Next

                            dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                            dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

                            'begin rounding
                            dSlope = (oPoint2.Elevation - oPoint1.Elevation) / (oPoint2.Offset - oPoint1.Offset)
                            If vSide = Utilities.Left Then
                                dSlope = -dSlope
                            End If
                            dTangentLength1 = Abs(oPoint2.Offset - oPoint1.Offset) * Abs(Cos(Atan(dSlope)))
                            ReDim tesselatedPts(vRoundingTesselation + 2)
                            bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                            CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, vSide <> Utilities.Left, tesselatedPts)
                            If bSuccedd = False Then
                                Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightStandard")
                                Exit Sub
                            Else
                                Try
                                    oPoint2.Codes.TryAdd(sPointCodeArray(8, 0))
                                Catch
                                End Try
                                Try
                                    oPoint2.Codes.Remove(sPointCodeArray(6, 0))
                                Catch
                                End Try
                                Try
                                    oPoint2.Codes.Remove(sPointCodeArray(6, 1))
                                Catch
                                End Try
                                For nIndex = 0 To vRoundingTesselation + 1
                                    dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                    dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                    If nIndex < vRoundingTesselation + 1 Then
                                        tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                    Else
                                        tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, sPointCodeArray(2, 0))
                                        Utilities.AddCodeToPoint(6, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                                    End If
                                    If nIndex = 0 Then
                                        oLinkPointArray(0) = oPoint1
                                        oLinkPointArray(1) = tesselatedPts(0)
                                    Else
                                        oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                        oLinkPointArray(1) = tesselatedPts(nIndex)
                                    End If

                                    oLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                                    Try
                                        oLink.Codes.TryAdd(sLinkCodeArray(4, 0))
                                    Catch
                                    End Try
                                    Try
                                        oLink.Codes.TryAdd(sLinkCodeArray(4, 1))
                                    Catch
                                    End Try
                                    If vPlaceMaterial <> 3 Then
                                        If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness1
                                            End If
                                            strMaterialName = vMaterialName1
                                        ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness2
                                            End If
                                            strMaterialName = vMaterialName2
                                        ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness3
                                            End If
                                            strMaterialName = vMaterialName3
                                        Else
                                            dMaterialThick = -1.0#
                                        End If
                                        If dMaterialThick > 0.0# Then
                                            oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                                            oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                                            oShapeLinkArray(0) = oLink
                                            oPointArray(0) = oLinkPointArray(1)
                                            oPointArray(1) = oMaterialPt2
                                            oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                            oPointArray(0) = oMaterialPt2
                                            oPointArray(1) = oMaterialPt1
                                            oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                            oPointArray(0) = oMaterialPt1
                                            oPointArray(1) = oLinkPointArray(0)
                                            oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                            oShapes.Add(oShapeLinkArray, strMaterialName)
                                        Else
                                            Try
                                                oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                            Catch
                                            End Try
                                        End If
                                    Else
                                        Try
                                            oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                        Catch
                                        End Try
                                    End If

                                Next nIndex
                                dDaylightOffset = tesselatedPts(UBound(tesselatedPts) - 1).Offset - oOrigin.Offset
                                dDaylightElevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation - oOrigin.Elevation
                            End If
                        Else
                            oLinkPointArray(0) = oPoint1
                            oLinkPointArray(1) = oPoint2
                            oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                            Try
                                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                            Catch
                            End Try
                            Try
                                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
                            Catch
                            End Try
                            Try
                                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 0))
                            Catch
                            End Try
                            Try
                                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 1)) 'cut
                            Catch
                            End Try

                            If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                                dSlope = (oPoint2.Elevation - oPoint1.Elevation) / (oPoint2.Offset - oPoint1.Offset)
                                If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                        dMaterialThick = vMaterialThickness1
                                    End If
                                    strMaterialName = vMaterialName1
                                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                        dMaterialThick = vMaterialThickness2
                                    End If
                                    strMaterialName = vMaterialName2
                                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                        dMaterialThick = vMaterialThickness3
                                    End If
                                    strMaterialName = vMaterialName3
                                Else
                                    dMaterialThick = -1.0#
                                End If
                                If dMaterialThick > 0.0# Then
                                    oMaterialPt1 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation - dMaterialThick, "")
                                    oMaterialPt2 = corridorPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                                    oShapeLinkArray(0) = oLinkArray(0)
                                    oPointArray(0) = oPoint2
                                    oPointArray(1) = oMaterialPt2
                                    oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                    oPointArray(0) = oMaterialPt2
                                    oPointArray(1) = oMaterialPt1
                                    oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                    oPointArray(0) = oMaterialPt1
                                    oPointArray(1) = oPoint1
                                    oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                    oShapes.Add(oShapeLinkArray, strMaterialName)
                                    Try
                                        oLinkArray(0).Codes.Remove(sLinkCodeArray(1, 1))
                                    Catch
                                    End Try
                                End If
                            End If
                            dDaylightOffset = dHorzArray(2)
                            dDaylightElevation = dVertArray(2)
                        End If

                        'If NOT omit the daylight link:
                        '**********************************************************************
                        'Fix hook point related defect.
                        With oLastPoint
                            .Offset = dDaylightOffset
                            .Elevation = dDaylightElevation
                        End With
                        '**********************************************************************
                    Else
                        'If omit the daylight link:
                        '**********************************************************************
                        'Fix hook point related defect.
                        With oLastPoint
                            .Offset = oPoint1.Offset
                            .Elevation = oPoint1.Elevation
                        End With
                        '**********************************************************************
                    End If

                    'need guardrail widening
                Else
AddGuardrail:
                    ' draw guardrail
                    If vGuardrailWidth <> 0 And vIncludeGuardrail = Utilities.ITrue Then
                        Dim dX_GR As Double
                        Dim dY_GR As Double
                        Dim dGuardrailProcSlope As Double
                        dGuardrailProcSlope = vGuardrailProcSlope
                        dX_GR = oPoint1.Offset + vWidthToPost * dFlip
                        dY_GR = oPoint1.Elevation + vWidthToPost * dGuardrailProcSlope
                        DrawGuardrail(corridorState, dX_GR, dY_GR, dGuardrailProcSlope, dFlip, "", sLinkCodeArray(2, 0))
                    End If

                    'P1
                    oStartGuardrail.Station = oOrigin.Station
                    oStartGuardrail.Offset = oOrigin.Offset
                    oStartGuardrail.Elevation = oOrigin.Elevation
                    'P2
                    oEndGuardrail.Station = oOrigin.Station
                    oEndGuardrail.Offset = oOrigin.Offset + dFlip * vGuardrailWidth
                    oEndGuardrail.Elevation = oOrigin.Elevation + (vGuardrailWidth * vGuardrailProcSlope)

                    'check whether P2 is above the surface
                    If corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oEndGuardrail) Then
                        'On Error Resume Next
                        Try
                            oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oEndGuardrail, Not (vSide = Utilities.Left), -vSteepFillSlope)
                        Catch
                            oIntersectionPointWithSurface = Nothing
                        End Try
                        'On Error GoTo ErrorHandler

                        If Not oIntersectionPointWithSurface Is Nothing Then
                            dHorzArray(2) = oEndGuardrail.Offset - oOrigin.Offset
                            dVertArray(2) = oEndGuardrail.Elevation - oOrigin.Elevation
                            oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                            Try
                                oPoint2.Codes.TryAdd(sPointCodeArray(4, 0))
                            Catch
                            End Try
                            Try
                                oPoint2.Codes.TryAdd(sPointCodeArray(4, 1))
                            Catch
                            End Try

                            ' P3
                            dHorzArray(3) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                            dVertArray(3) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                            ' if not omit link, add the last point and link
                            If vOmitDaylightLink = Utilities.IFalse Then
                                oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
                                Try
                                    oPoint3.Codes.TryAdd(sPointCodeArray(6, 0))
                                Catch
                                End Try
                                Try
                                    oPoint3.Codes.TryAdd(sPointCodeArray(6, 1))
                                Catch
                                End Try
                            End If

                            oLinkPointArray(0) = oPoint1
                            oLinkPointArray(1) = oPoint2
                            oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                            Try
                                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                            Catch
                            End Try
                            Try
                                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
                            Catch
                            End Try

                            If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                                dSlope = (oPoint2.Elevation - oPoint1.Elevation) / (oPoint2.Offset - oPoint1.Offset)
                                If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                        dMaterialThick = vMaterialThickness1
                                    End If
                                    strMaterialName = vMaterialName1
                                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                        dMaterialThick = vMaterialThickness2
                                    End If
                                    strMaterialName = vMaterialName2
                                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                        dMaterialThick = vMaterialThickness3
                                    End If
                                    strMaterialName = vMaterialName3
                                Else
                                    dMaterialThick = -1.0#
                                End If
                                If dMaterialThick > 0.0# Then
                                    oMaterialPt1 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation - dMaterialThick, "")
                                    oMaterialPt2 = corridorPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                                    oShapeLinkArray(0) = oLinkArray(0)
                                    oPointArray(0) = oPoint2
                                    oPointArray(1) = oMaterialPt2
                                    oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                    oPointArray(0) = oMaterialPt2
                                    oPointArray(1) = oMaterialPt1
                                    oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                    oPointArray(0) = oMaterialPt1
                                    oPointArray(1) = oPoint1
                                    oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                    oShapes.Add(oShapeLinkArray, strMaterialName)

                                    oLinkArray(0).Codes.Remove(sLinkCodeArray(1, 1))
                                End If
                            End If

                            ' if not omit link, add the last point and link
                            If vOmitDaylightLink = Utilities.IFalse Then
                                'begin rounding
                                If vRoundingOption <> Utilities.RoundingOption.NoneType Then

                                    'calculate dSlope2 and dTangentLength2 which is on the ground

                                    oSampleBeginPoint.Offset = oIntersectionPointWithSurface.Offset
                                    oSampleBeginPoint.Elevation = oIntersectionPointWithSurface.Elevation
                                    oSampleBeginPoint.Station = oIntersectionPointWithSurface.Station

                                    oSampleEndPoint.Station = oSampleBeginPoint.Station
                                    If vSide <> Utilities.Left Then
                                        oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
                                    Else
                                        oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
                                    End If
                                    Utilities.CalcElevationOnSurface(oTargetDTMId, oAlignmentId, corridorState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                                    oSampleEndPoint.Elevation = dEndSampleElevation

                                    arrSampledSectionLinks = corridorState.SampleSection(oTargetDTMId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                                    For Each oSampledSectionLink In arrSampledSectionLinks
                                        oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                                        oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                                        Exit For
                                    Next

                                    dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                                    dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

                                    'begin rounding
                                    dSlope = (oPoint3.Elevation - oPoint2.Elevation) / (oPoint3.Offset - oPoint2.Offset)
                                    If vSide = Utilities.Left Then
                                        dSlope = -dSlope
                                    End If
                                    dTangentLength1 = Abs(oPoint2.Offset - oPoint3.Offset) * Abs(Cos(Atan(dSlope)))
                                    ReDim tesselatedPts(vRoundingTesselation + 2)
                                    bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                                    CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, vSide <> Utilities.Left, tesselatedPts)
                                    If bSuccedd = False Then
                                        Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightStandard")
                                        Exit Sub
                                    Else
                                        Try
                                            oPoint3.Codes.TryAdd(sPointCodeArray(8, 0))
                                        Catch
                                        End Try
                                        Try
                                            oPoint3.Codes.Remove(sPointCodeArray(6, 0))
                                        Catch
                                        End Try
                                        Try
                                            oPoint3.Codes.Remove(sPointCodeArray(6, 1))
                                        Catch
                                        End Try
                                        For nIndex = 0 To vRoundingTesselation + 1
                                            dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                            dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                            If nIndex < vRoundingTesselation + 1 Then
                                                tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                            Else
                                                tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, sPointCodeArray(2, 0))
                                                Utilities.AddCodeToPoint(6, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                                            End If
                                            If nIndex = 0 Then
                                                oLinkPointArray(0) = oPoint2
                                                oLinkPointArray(1) = tesselatedPts(0)
                                            Else
                                                oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                                oLinkPointArray(1) = tesselatedPts(nIndex)
                                            End If

                                            oLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                                            Try
                                                oLink.Codes.TryAdd(sLinkCodeArray(4, 0))
                                            Catch
                                            End Try
                                            Try
                                                oLink.Codes.TryAdd(sLinkCodeArray(4, 1))
                                            Catch
                                            End Try
                                            If vPlaceMaterial <> 3 Then
                                                If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                        dMaterialThick = vMaterialThickness1
                                                    End If
                                                    strMaterialName = vMaterialName1
                                                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                        dMaterialThick = vMaterialThickness2
                                                    End If
                                                    strMaterialName = vMaterialName2
                                                ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                        dMaterialThick = vMaterialThickness3
                                                    End If
                                                    strMaterialName = vMaterialName3
                                                Else
                                                    dMaterialThick = -1.0#
                                                End If
                                                If dMaterialThick > 0.0# Then
                                                    oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                                                    oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                                                    oShapeLinkArray(0) = oLink
                                                    oPointArray(0) = oLinkPointArray(1)
                                                    oPointArray(1) = oMaterialPt2
                                                    oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                                    oPointArray(0) = oMaterialPt2
                                                    oPointArray(1) = oMaterialPt1
                                                    oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                                    oPointArray(0) = oMaterialPt1
                                                    oPointArray(1) = oLinkPointArray(0)
                                                    oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                                    oShapes.Add(oShapeLinkArray, strMaterialName)
                                                Else
                                                    Try
                                                        oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                                    Catch
                                                    End Try
                                                End If
                                            Else
                                                Try
                                                    oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                                Catch
                                                End Try
                                            End If

                                        Next nIndex
                                        dDaylightOffset = tesselatedPts(UBound(tesselatedPts) - 1).Offset - oOrigin.Offset
                                        dDaylightElevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation - oOrigin.Elevation
                                    End If
                                Else
                                    oLinkPointArray(0) = oPoint2
                                    oLinkPointArray(1) = oPoint3
                                    oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                    Try
                                        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 0))
                                    Catch
                                    End Try
                                    Try
                                        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 1))
                                    Catch
                                    End Try
                                    Try
                                        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(4, 0))
                                    Catch
                                    End Try
                                    Try
                                        oLinkArray(1).Codes.TryAdd(sLinkCodeArray(4, 1)) 'cut
                                    Catch
                                    End Try

                                    If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                                        dSlope = (oPoint3.Elevation - oPoint2.Elevation) / (oPoint3.Offset - oPoint2.Offset)
                                        If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness1
                                            End If
                                            strMaterialName = vMaterialName1
                                        ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness2
                                            End If
                                            strMaterialName = vMaterialName2
                                        ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness3
                                            End If
                                            strMaterialName = vMaterialName3
                                        Else
                                            dMaterialThick = -1.0#
                                        End If
                                        If dMaterialThick > 0.0# Then
                                            oMaterialPt1 = corridorPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                                            oMaterialPt2 = corridorPoints.Add(oPoint3.Offset, oPoint3.Elevation - dMaterialThick, "")
                                            oShapeLinkArray(0) = oLinkArray(1)
                                            oPointArray(0) = oPoint3
                                            oPointArray(1) = oMaterialPt2
                                            oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                            oPointArray(0) = oMaterialPt2
                                            oPointArray(1) = oMaterialPt1
                                            oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                            oPointArray(0) = oMaterialPt1
                                            oPointArray(1) = oPoint2
                                            oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                            oShapes.Add(oShapeLinkArray, strMaterialName)

                                            oLinkArray(1).Codes.Remove(sLinkCodeArray(1, 1))
                                        End If
                                    End If
                                    dDaylightOffset = dHorzArray(3)
                                    dDaylightElevation = dVertArray(3)
                                End If

                                'If NOT omit the daylight link:
                                '**********************************************************************
                                'Fix hook point related defect.
                                With oLastPoint
                                    .Offset = dDaylightOffset
                                    .Elevation = dDaylightElevation
                                End With
                                '**********************************************************************
                            Else
                                'If omit the daylight link:
                                '**********************************************************************
                                'Fix hook point related defect.
                                With oLastPoint
                                    .Offset = oPoint2.Offset
                                    .Elevation = oPoint2.Elevation
                                End With
                                '**********************************************************************
                            End If
                        Else
                            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightStandard")
                            Exit Sub
                        End If

                    Else ' P2 is below the surface (P1 is above the surface)
                        ' just connect P1 and the intersection point

                        'On Error Resume Next
                        Try
                            oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oStartGuardrail, Not (vSide = Utilities.Left), vGuardrailProcSlope / 1.0#)
                        Catch
                            oIntersectionPointWithSurface = Nothing
                        End Try
                        'On Error GoTo ErrorHandler

                        If Not oIntersectionPointWithSurface Is Nothing Then
                            dHorzArray(2) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                            dVertArray(2) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                            oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                            Try
                                oPoint2.Codes.TryAdd(sPointCodeArray(6, 0))
                            Catch
                            End Try
                            Try
                                oPoint2.Codes.TryAdd(sPointCodeArray(6, 1))
                            Catch
                            End Try

                            'begin rounding
                            If vRoundingOption <> Utilities.RoundingOption.NoneType Then

                                'calculate dSlope2 and dTangentLength2 which is on the ground

                                oSampleBeginPoint.Offset = oIntersectionPointWithSurface.Offset
                                oSampleBeginPoint.Elevation = oIntersectionPointWithSurface.Elevation
                                oSampleBeginPoint.Station = oIntersectionPointWithSurface.Station

                                oSampleEndPoint.Station = oSampleBeginPoint.Station
                                If vSide <> Utilities.Left Then
                                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
                                Else
                                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
                                End If
                                Utilities.CalcElevationOnSurface(oTargetDTMId, oAlignmentId, corridorState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                                oSampleEndPoint.Elevation = dEndSampleElevation

                                arrSampledSectionLinks = corridorState.SampleSection(oTargetDTMId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                                For Each oSampledSectionLink In arrSampledSectionLinks
                                    oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                                    oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                                    Exit For
                                Next

                                dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                                dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

                                'begin rounding
                                dSlope = (oPoint2.Elevation - oPoint1.Elevation) / (oPoint2.Offset - oPoint1.Offset)
                                If vSide = Utilities.Left Then
                                    dSlope = -dSlope
                                End If
                                dTangentLength1 = Abs(oPoint2.Offset - oPoint1.Offset) * Abs(Cos(Atan(dSlope)))
                                ReDim tesselatedPts(vRoundingTesselation + 2)
                                bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, dSlope, dSlope2, vRoundingOption, vRoundingBy, _
                                                vRoundingParameter, vRoundingTesselation, dTangentLength1, dTangentLength2, vSide <> Utilities.Left, tesselatedPts)
                                If bSuccedd = False Then
                                    Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightStandard")
                                    Exit Sub
                                Else
                                    Try
                                        oPoint2.Codes.TryAdd(sPointCodeArray(8, 0))
                                    Catch
                                    End Try
                                    Try
                                        oPoint2.Codes.Remove(sPointCodeArray(6, 0))
                                    Catch
                                    End Try
                                    Try
                                        oPoint2.Codes.Remove(sPointCodeArray(6, 1))
                                    Catch
                                    End Try

                                    For nIndex = 0 To vRoundingTesselation + 1
                                        dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                        dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                        If nIndex < vRoundingTesselation + 1 Then
                                            tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                        Else
                                            tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, sPointCodeArray(2, 0))
                                            Utilities.AddCodeToPoint(6, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                                        End If
                                        If nIndex = 0 Then
                                            oLinkPointArray(0) = oPoint1
                                            oLinkPointArray(1) = tesselatedPts(0)
                                        Else
                                            oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                            oLinkPointArray(1) = tesselatedPts(nIndex)
                                        End If

                                        oLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                                        Try
                                            oLink.Codes.TryAdd(sLinkCodeArray(4, 0))
                                        Catch
                                        End Try
                                        Try
                                            oLink.Codes.TryAdd(sLinkCodeArray(4, 1))
                                        Catch
                                        End Try
                                        If vPlaceMaterial <> 3 Then
                                            If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                    dMaterialThick = vMaterialThickness1
                                                End If
                                                strMaterialName = vMaterialName1
                                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                    dMaterialThick = vMaterialThickness2
                                                End If
                                                strMaterialName = vMaterialName2
                                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                    dMaterialThick = vMaterialThickness3
                                                End If
                                                strMaterialName = vMaterialName3
                                            Else
                                                dMaterialThick = -1.0#
                                            End If
                                            If dMaterialThick > 0.0# Then
                                                oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                                                oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                                                oShapeLinkArray(0) = oLink
                                                oPointArray(0) = oLinkPointArray(1)
                                                oPointArray(1) = oMaterialPt2
                                                oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                                oPointArray(0) = oMaterialPt2
                                                oPointArray(1) = oMaterialPt1
                                                oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                                oPointArray(0) = oMaterialPt1
                                                oPointArray(1) = oLinkPointArray(0)
                                                oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                                oShapes.Add(oShapeLinkArray, strMaterialName)
                                            Else
                                                Try
                                                    oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                                Catch
                                                End Try
                                            End If
                                        Else
                                            Try
                                                oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                            Catch
                                            End Try
                                        End If

                                    Next nIndex
                                    dDaylightOffset = tesselatedPts(UBound(tesselatedPts) - 1).Offset - oOrigin.Offset
                                    dDaylightElevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation - oOrigin.Elevation
                                End If
                            Else
                                oLinkPointArray(0) = oPoint1
                                oLinkPointArray(1) = oPoint2
                                oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                                Try
                                    oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                                Catch
                                End Try
                                Try
                                    oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
                                Catch
                                End Try
                                Try
                                    oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 0))
                                Catch
                                End Try
                                Try
                                    oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 1)) 'cut
                                Catch
                                End Try

                                If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                                    dSlope = (oPoint2.Elevation - oPoint1.Elevation) / (oPoint2.Offset - oPoint1.Offset)
                                    If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness1
                                        End If
                                        strMaterialName = vMaterialName1
                                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness2
                                        End If
                                        strMaterialName = vMaterialName2
                                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness3
                                        End If
                                        strMaterialName = vMaterialName3
                                    Else
                                        dMaterialThick = -1.0#
                                    End If
                                    If dMaterialThick > 0.0# Then
                                        oMaterialPt1 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation - dMaterialThick, "")
                                        oMaterialPt2 = corridorPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                                        oShapeLinkArray(0) = oLinkArray(0)
                                        oPointArray(0) = oPoint2
                                        oPointArray(1) = oMaterialPt2
                                        oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                        oPointArray(0) = oMaterialPt2
                                        oPointArray(1) = oMaterialPt1
                                        oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                        oPointArray(0) = oMaterialPt1
                                        oPointArray(1) = oPoint1
                                        oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                        oShapes.Add(oShapeLinkArray, strMaterialName)

                                        oLinkArray(0).Codes.Remove(sLinkCodeArray(1, 1))
                                    End If
                                End If
                                dDaylightOffset = dHorzArray(2)
                                dDaylightElevation = dVertArray(2)
                            End If

                        Else
                            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightStandard")
                            Exit Sub
                        End If

                        '**********************************************************************
                        'Fix hook point related defect.
                        With oLastPoint
                            .Offset = dDaylightOffset
                            .Elevation = dDaylightElevation
                        End With
                        '**********************************************************************

                    End If ' end of if P2 is above the surface
                End If ' end of if need guardrail widening

                'cut has changed to fill
            Else
                If Not oFrontIntersectionPointWithSurface Is Nothing Then
                    dHorzArray(2) = oFrontIntersectionPointWithSurface.Offset - oOrigin.Offset
                    dVertArray(2) = oFrontIntersectionPointWithSurface.Elevation - oOrigin.Elevation

                    oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                    Try
                        oPoint2.Codes.TryAdd(sPointCodeArray(6, 0))
                    Catch
                    End Try
                    Try
                        oPoint2.Codes.TryAdd(sPointCodeArray(6, 1))
                    Catch
                    End Try

                    'begin rounding
                    If vRoundingOption <> Utilities.RoundingOption.NoneType Then

                        'calculate dSlope2 and dTangentLength2 which is on the ground

                        oSampleBeginPoint.Offset = oFrontIntersectionPointWithSurface.Offset
                        oSampleBeginPoint.Elevation = oFrontIntersectionPointWithSurface.Elevation
                        oSampleBeginPoint.Station = oFrontIntersectionPointWithSurface.Station

                        oSampleEndPoint.Station = oSampleBeginPoint.Station
                        If vSide <> Utilities.Left Then
                            oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
                        Else
                            oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
                        End If
                        Utilities.CalcElevationOnSurface(oTargetDTMId, oAlignmentId, corridorState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                        oSampleEndPoint.Elevation = dEndSampleElevation

                        arrSampledSectionLinks = corridorState.SampleSection(oTargetDTMId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                        For Each oSampledSectionLink In arrSampledSectionLinks
                            oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                            oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                            Exit For
                        Next

                        dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                        dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

                        'begin rounding
                        dSlope = (oPoint2.Elevation - oPoint1.Elevation) / (oPoint2.Offset - oPoint1.Offset)
                        If vSide = Utilities.Left Then
                            dSlope = -dSlope
                        End If
                        dTangentLength1 = Abs(oPoint2.Offset - oPoint1.Offset) * Abs(Cos(Atan(dSlope)))
                        ReDim tesselatedPts(vRoundingTesselation + 2)
                        bSuccedd = Utilities.GetRoundingCurve(oFrontIntersectionPointWithSurface, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                        CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, vSide <> Utilities.Left, tesselatedPts)
                        If bSuccedd = False Then
                            Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightStandard")
                            Exit Sub
                        Else
                            Try
                                oPoint2.Codes.TryAdd(sPointCodeArray(8, 0))
                            Catch
                            End Try
                            Try
                                oPoint2.Codes.Remove(sPointCodeArray(6, 0))
                            Catch
                            End Try
                            Try
                                oPoint2.Codes.Remove(sPointCodeArray(6, 1))
                            Catch
                            End Try


                            For nIndex = 0 To vRoundingTesselation + 1
                                dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                If nIndex < vRoundingTesselation + 1 Then
                                    tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                Else
                                    tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, sPointCodeArray(2, 0))
                                    Utilities.AddCodeToPoint(6, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                                End If
                                If nIndex = 0 Then
                                    oLinkPointArray(0) = oPoint1
                                    oLinkPointArray(1) = tesselatedPts(0)
                                Else
                                    oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                    oLinkPointArray(1) = tesselatedPts(nIndex)
                                End If

                                oLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                                Try
                                    oLink.Codes.TryAdd(sLinkCodeArray(4, 0))
                                Catch
                                End Try
                                Try
                                    oLink.Codes.TryAdd(sLinkCodeArray(4, 1))
                                Catch
                                End Try
                                If vPlaceMaterial <> 3 Then
                                    If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness1
                                        End If
                                        strMaterialName = vMaterialName1
                                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness2
                                        End If
                                        strMaterialName = vMaterialName2
                                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness3
                                        End If
                                        strMaterialName = vMaterialName3
                                    Else
                                        dMaterialThick = -1.0#
                                    End If
                                    If dMaterialThick > 0.0# Then
                                        oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                                        oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                                        oShapeLinkArray(0) = oLink
                                        oPointArray(0) = oLinkPointArray(1)
                                        oPointArray(1) = oMaterialPt2
                                        oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                        oPointArray(0) = oMaterialPt2
                                        oPointArray(1) = oMaterialPt1
                                        oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                        oPointArray(0) = oMaterialPt1
                                        oPointArray(1) = oLinkPointArray(0)
                                        oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                        oShapes.Add(oShapeLinkArray, strMaterialName)
                                    Else
                                        Try
                                            oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                        Catch
                                        End Try
                                    End If
                                Else
                                    Try
                                        oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                    Catch
                                    End Try
                                End If

                            Next nIndex
                            dDaylightOffset = tesselatedPts(UBound(tesselatedPts) - 1).Offset - oOrigin.Offset
                            dDaylightElevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation - oOrigin.Elevation
                        End If
                    Else
                        oLinkPointArray(0) = oPoint1
                        oLinkPointArray(1) = oPoint2
                        oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                        Try
                            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                        Catch
                        End Try
                        Try
                            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
                        Catch
                        End Try
                        Try
                            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 0))
                        Catch
                        End Try
                        Try
                            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 1)) 'cut
                        Catch
                        End Try

                        If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                            dSlope = (oPoint2.Elevation - oPoint1.Elevation) / (oPoint2.Offset - oPoint1.Offset)
                            If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
                                oMaterialPt1 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation - dMaterialThick, "")
                                oMaterialPt2 = corridorPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                                oShapeLinkArray(0) = oLinkArray(0)
                                oPointArray(0) = oPoint2
                                oPointArray(1) = oMaterialPt2
                                oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                oPointArray(0) = oMaterialPt2
                                oPointArray(1) = oMaterialPt1
                                oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                oPointArray(0) = oMaterialPt1
                                oPointArray(1) = oPoint1
                                oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                oShapes.Add(oShapeLinkArray, strMaterialName)
                                Try
                                    oLinkArray(0).Codes.Remove(sLinkCodeArray(1, 1))
                                Catch
                                End Try

                            End If
                        End If
                        dDaylightOffset = dHorzArray(2)
                        dDaylightElevation = dVertArray(2)
                    End If

                ElseIf Not oDitchIntersectionPointWithSurface Is Nothing Then
                    dHorzArray(2) = oFrontSlopeEnd.Offset - oOrigin.Offset
                    dVertArray(2) = oFrontSlopeEnd.Elevation - oOrigin.Elevation

                    oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                    Try
                        oPoint2.Codes.TryAdd(sPointCodeArray(4, 0))
                    Catch
                    End Try
                    Try
                        oPoint2.Codes.TryAdd(sPointCodeArray(4, 1))
                    Catch
                    End Try

                    dHorzArray(3) = oDitchIntersectionPointWithSurface.Offset - oOrigin.Offset
                    dVertArray(3) = oDitchIntersectionPointWithSurface.Elevation - oOrigin.Elevation

                    oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
                    Try
                        oPoint3.Codes.TryAdd(sPointCodeArray(6, 0))
                    Catch
                    End Try
                    Try
                        oPoint3.Codes.TryAdd(sPointCodeArray(6, 1))
                    Catch
                    End Try

                    oLinkPointArray(0) = oPoint1
                    oLinkPointArray(1) = oPoint2
                    oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                    Try
                        oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                    Catch
                    End Try
                    Try
                        oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
                    Catch
                    End Try

                    'add material shape
                    If vPlaceMaterial = 0 Then
                        dSlope = (oPoint2.Elevation - oPoint1.Elevation) / (oPoint2.Offset - oPoint1.Offset)

                        If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness1
                            End If
                            strMaterialName = vMaterialName1
                        ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness2
                            End If
                            strMaterialName = vMaterialName2
                        ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness3
                            End If
                            strMaterialName = vMaterialName3
                        Else
                            dMaterialThick = -1.0#
                        End If
                        If dMaterialThick > 0.0# Then
                            oMaterialPt1 = corridorPoints.Add(oPoint1.Offset, oPoint1.Elevation - dMaterialThick, "")
                            oMaterialPt2 = corridorPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                            oShapeLinkArray(0) = oLinkArray(0)
                            oPointArray(0) = oPoint2
                            oPointArray(1) = oMaterialPt2
                            oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                            oPointArray(0) = oMaterialPt2
                            oPointArray(1) = oMaterialPt1
                            oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                            oPointArray(0) = oMaterialPt1
                            oPointArray(1) = oPoint1
                            oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                            oShapes.Add(oShapeLinkArray, strMaterialName)
                            Try
                                oLinkArray(0).Codes.Remove(sLinkCodeArray(1, 1))
                            Catch
                            End Try

                        End If
                    End If

                    'begin rounding
                    If vRoundingOption <> Utilities.RoundingOption.NoneType Then

                        'calculate dSlope2 and dTangentLength2 which is on the ground

                        oSampleBeginPoint.Offset = oDitchIntersectionPointWithSurface.Offset
                        oSampleBeginPoint.Elevation = oDitchIntersectionPointWithSurface.Elevation
                        oSampleBeginPoint.Station = oDitchIntersectionPointWithSurface.Station

                        oSampleEndPoint.Station = oSampleBeginPoint.Station
                        If vSide <> Utilities.Left Then
                            oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
                        Else
                            oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
                        End If
                        Utilities.CalcElevationOnSurface(oTargetDTMId, oAlignmentId, corridorState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                        oSampleEndPoint.Elevation = dEndSampleElevation

                        arrSampledSectionLinks = corridorState.SampleSection(oTargetDTMId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                        For Each oSampledSectionLink In arrSampledSectionLinks
                            oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                            oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                            Exit For
                        Next

                        dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                        dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

                        'begin rounding
                        dSlope = (oPoint3.Elevation - oPoint2.Elevation) / (oPoint3.Offset - oPoint2.Offset)
                        If vSide = Utilities.Left Then
                            dSlope = -dSlope
                        End If
                        dTangentLength1 = Abs(oPoint3.Offset - oPoint2.Offset) * Abs(Cos(Atan(dSlope)))
                        ReDim tesselatedPts(vRoundingTesselation + 2)
                        bSuccedd = Utilities.GetRoundingCurve(oDitchIntersectionPointWithSurface, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                        CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, vSide <> Utilities.Left, tesselatedPts)
                        If bSuccedd = False Then
                            Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightStandard")
                            Exit Sub
                        Else
                            Try
                                oPoint3.Codes.TryAdd(sPointCodeArray(8, 0))
                            Catch
                            End Try
                            Try
                                oPoint3.Codes.Remove(sPointCodeArray(6, 0))
                            Catch
                            End Try
                            Try
                                oPoint3.Codes.Remove(sPointCodeArray(6, 1))
                            Catch
                            End Try


                            For nIndex = 0 To vRoundingTesselation + 1
                                dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                If nIndex < vRoundingTesselation + 1 Then
                                    tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                Else
                                    tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, sPointCodeArray(2, 0))
                                    Utilities.AddCodeToPoint(6, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                                End If
                                If nIndex = 0 Then
                                    oLinkPointArray(0) = oPoint2
                                    oLinkPointArray(1) = tesselatedPts(0)
                                Else
                                    oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                    oLinkPointArray(1) = tesselatedPts(nIndex)
                                End If

                                oLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                                Try
                                    oLink.Codes.TryAdd(sLinkCodeArray(4, 0))
                                Catch
                                End Try
                                Try
                                    oLink.Codes.TryAdd(sLinkCodeArray(4, 1))
                                Catch
                                End Try
                                If vPlaceMaterial <> 3 Then
                                    If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness1
                                        End If
                                        strMaterialName = vMaterialName1
                                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness2
                                        End If
                                        strMaterialName = vMaterialName2
                                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                                            dMaterialThick = vMaterialThickness3
                                        End If
                                        strMaterialName = vMaterialName3
                                    Else
                                        dMaterialThick = -1.0#
                                    End If
                                    If dMaterialThick > 0.0# Then
                                        oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                                        oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                                        oShapeLinkArray(0) = oLink
                                        oPointArray(0) = oLinkPointArray(1)
                                        oPointArray(1) = oMaterialPt2
                                        oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                        oPointArray(0) = oMaterialPt2
                                        oPointArray(1) = oMaterialPt1
                                        oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                        oPointArray(0) = oMaterialPt1
                                        oPointArray(1) = oLinkPointArray(0)
                                        oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                        oShapes.Add(oShapeLinkArray, strMaterialName)
                                    Else
                                        Try
                                            oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                        Catch
                                        End Try
                                    End If
                                Else
                                    Try
                                        oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                                    Catch
                                    End Try
                                End If

                            Next nIndex
                            dDaylightOffset = tesselatedPts(UBound(tesselatedPts) - 1).Offset - oOrigin.Offset
                            dDaylightElevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation - oOrigin.Elevation
                        End If
                    Else
                        oLinkPointArray(0) = oPoint2
                        oLinkPointArray(1) = oPoint3
                        oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                        Try
                            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                        Catch
                        End Try
                        Try
                            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
                        Catch
                        End Try
                        Try
                            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 0))
                        Catch
                        End Try
                        Try
                            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(4, 1)) 'cut
                        Catch
                        End Try

                        If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                            dSlope = (oPoint3.Elevation - oPoint2.Elevation) / (oPoint3.Offset - oPoint2.Offset)
                            If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
                                oMaterialPt1 = corridorPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                                oMaterialPt2 = corridorPoints.Add(oPoint3.Offset, oPoint3.Elevation - dMaterialThick, "")
                                oShapeLinkArray(0) = oLinkArray(0)
                                oPointArray(0) = oPoint3
                                oPointArray(1) = oMaterialPt2
                                oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                                oPointArray(0) = oMaterialPt2
                                oPointArray(1) = oMaterialPt1
                                oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                oPointArray(0) = oMaterialPt1
                                oPointArray(1) = oPoint2
                                oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                                oShapes.Add(oShapeLinkArray, strMaterialName)

                                Try
                                    oLinkArray(0).Codes.Remove(sLinkCodeArray(1, 1))
                                Catch
                                End Try

                            End If
                        End If
                        dDaylightOffset = dHorzArray(3)
                        dDaylightElevation = dVertArray(3)
                    End If


                    'Set oLinkPointArray(0) = oPoint2
                    'Set oLinkPointArray(1) = oPoint3
                    'Set oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    'oLinkArray(1).Codes.TryAdd sLinkCodeArray(1, 0)
                    'oLinkArray(1).Codes.TryAdd sLinkCodeArray(1, 1)
                    'oLinkArray(1).Codes.TryAdd sLinkCodeArray(4, 0)
                    'oLinkArray(1).Codes.TryAdd sLinkCodeArray(4, 1) 'fill

                    'dDaylightOffset = dHorzArray(3)
                    'dDaylightElevation = dVertArray(3)
                Else
                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightStandard")
                    Exit Sub
                End If

                '**********************************************************************
                'Fix hook point related defect.
                With oLastPoint
                    .Offset = dDaylightOffset
                    .Elevation = dDaylightElevation
                End With
                '**********************************************************************
            End If

            '**********************************************************************
            'Fix hook point related defect. 
            'Point Index 2, 4, 5: Fill in it the "Last Point" both in Fill Condition and Cut Changed to Fill Condition
            With oHookPoint2
                .Offset = oLastPoint.Offset
                .Elevation = oLastPoint.Elevation
            End With
            With oHookPoint4
                .Offset = oLastPoint.Offset
                .Elevation = oLastPoint.Elevation
            End With
            With oHookPoint5
                .Offset = oLastPoint.Offset
                .Elevation = oLastPoint.Elevation
            End With

            If bChanged = False Then
                'Point Index 3 : Fill in it the "Last Point" in Fill Condition
                With oHookPoint3
                    .Offset = oLastPoint.Offset
                    .Elevation = oLastPoint.Elevation
                End With
            Else
                'Point Index 3 : Fill in it oPoint2 in Cut changed to Fill Condition
                With oHookPoint3
                    .Offset = oPoint2.Offset
                    .Elevation = oPoint2.Elevation
                End With
            End If
            '**********************************************************************

        End If

        Dim oParam As IParam

        dDaylightOffset = dDaylightOffset + oOrigin.Offset
        oParam = oParamsDouble.Add("Daylight Offset", dDaylightOffset)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "2098"
            oParam.Access = ParamAccessType.Output
        End If

        dDaylightElevation = dDaylightElevation + oOrigin.Elevation
        oParam = oParamsDouble.Add("Daylight Elevation", dDaylightElevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "2099"
            oParam.Access = ParamAccessType.Output
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsLong.Add("OmitDaylightLink", vOmitDaylightLink)
        oParamsDouble.Add("FlatCutMaxHeight", Math.Abs(vFlatCutMaxHeight))
        oParamsDouble.Add("MediumCutMaxHeight", Math.Abs(vMediumCutMaxHeight))
        oParamsDouble.Add("ForeslopeWidth", Math.Abs(vForeSlopeWidth))
        oParamsDouble.Add("DitchWidth", Math.Abs(vDitchWidth))
        oParamsDouble.Add("FlatFillMaxHeight", Math.Abs(vFlatFillMaxHeight))
        oParamsDouble.Add("MediumFillMaxHeight", Math.Abs(vMediumFillMaxHeight))
        oParamsDouble.Add("GuardrailWidth", Math.Abs(vGuardrailWidth))
        oParamsLong.Add("IncludeGuardrail", vIncludeGuardrail)
        oParamsDouble.Add("WidthToPost", vWidthToPost)
        oParamsLong.Add("RoundingOption", vRoundingOption)
        oParamsLong.Add("RoundingBy", vRoundingBy)
        oParamsLong.Add("RoundingTesselation", vRoundingTesselation)
        oParamsLong.Add("PlaceMaterial", vPlaceMaterial)
        oParamsDouble.Add("RoundingParameter", vRoundingParameter)
        oParamsDouble.Add("MaterialThickness1", vMaterialThickness1)
        oParamsDouble.Add("MaterialThickness2", vMaterialThickness2)
        oParamsDouble.Add("MaterialThickness3", vMaterialThickness3)
        oParamsString.Add("MaterialName1", vMaterialName1)
        oParamsString.Add("MaterialName2", vMaterialName2)
        oParamsString.Add("MaterialName3", vMaterialName3)
        If sVersion <> Utilities.R2005 Then

        Else
            'convert from grades (1:x format)
            If vFlatCutSlope <> 0 Then vFlatCutSlope = 1 / vFlatCutSlope
            If vMediumCutSlope <> 0 Then vMediumCutSlope = 1 / vMediumCutSlope
            If vSteepCutSlope <> 0 Then vSteepCutSlope = 1 / vSteepCutSlope
            If vFlatFillSlope <> 0 Then vFlatFillSlope = 1 / vFlatFillSlope
            If vMediumFillSlope <> 0 Then vMediumFillSlope = 1 / vMediumFillSlope
            If vSteepFillSlope <> 0 Then vSteepFillSlope = 1 / vSteepFillSlope
            If vForeSlopeSlope <> 0 Then vForeSlopeSlope = 1 / vForeSlopeSlope
            If vGuardrailProcSlope <> 0 Then vGuardrailProcSlope = 1 / vGuardrailProcSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If
        oParamsDouble.Add("FlatCutSlope", vFlatCutSlope)
        oParamsDouble.Add("MediumCutSlope", vMediumCutSlope)
        oParamsDouble.Add("SteepCutSlope", vSteepCutSlope)
        oParamsDouble.Add("FlatFillSlope", vFlatFillSlope)
        oParamsDouble.Add("MediumFillSlope", vMediumFillSlope)
        oParamsDouble.Add("SteepFillSlope", vSteepFillSlope)
        oParamsDouble.Add("ForeslopeSlope", vForeSlopeSlope)
        oParamsDouble.Add("GuardrailProcSlope", vGuardrailProcSlope)
        oParamsDouble.Add("SlopeLimit1", vSlopeLimit1)
        oParamsDouble.Add("SlopeLimit2", vSlopeLimit2)
        oParamsDouble.Add("SlopeLimit3", vSlopeLimit3)

    End Sub
    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String) ' ByVal sShapeCodeArray() As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

        'P1 in Cut
        sPointCodeArray(1, 0) = ""
        'P1 in Fill
        sPointCodeArray(2, 0) = Codes.Hinge.Code
        sPointCodeArray(2, 1) = Codes.HingeFill.Code

        'P2 In Cut
        sPointCodeArray(3, 0) = ""
        sPointCodeArray(3, 1) = Codes.DitchIn.Code
        'P2 in Fill
        sPointCodeArray(4, 0) = Codes.Hinge.Code
        sPointCodeArray(4, 1) = Codes.HingeFill.Code

        'P3 In Cut
        sPointCodeArray(5, 0) = Codes.DitchOut.Code
        sPointCodeArray(5, 1) = Codes.Hinge.Code
        sPointCodeArray(5, 2) = Codes.HingeCut.Code
        'P3 in Fill
        sPointCodeArray(6, 0) = Codes.Daylight.Code
        sPointCodeArray(6, 1) = Codes.DaylightFill.Code

        'P4
        sPointCodeArray(7, 0) = Codes.Daylight.Code
        sPointCodeArray(7, 1) = Codes.DaylightCut.Code

        sPointCodeArray(8, 0) = "Before_Rounding"

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Datum.Code

        'Guardrail link
        sLinkCodeArray(2, 0) = Codes.Guardrail.Code

        ' new daylight links' codes
        sLinkCodeArray(3, 0) = Codes.Daylight.Code
        sLinkCodeArray(3, 1) = Codes.DaylightCut.Code
        sLinkCodeArray(4, 0) = Codes.Daylight.Code
        sLinkCodeArray(4, 1) = Codes.DaylightFill.Code

        ' Exit Sub
    End Sub


    Private Sub DrawGuardrail(ByVal oRwyState As CorridorState, ByVal dOriginX As Double, ByVal dOriginY As Double, ByVal dSlope As Double, ByVal dFlip As Double, ByVal sPointCode As String, ByVal sLinkCode As String)

        ' The left bottom point is the origin point (P1)
        ' P1 - P10 are clock-wise
        '
        '          P7--P8--P9
        '        P6 |   |   |
        '          P5   |   |
        '        P4 |   |   |
        '          P3--P2   |
        '               |   |
        '               |  P10
        '              P1/
        '

        Dim corridorPoints As PointCollection
        corridorPoints = oRwyState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = oRwyState.Links

        Dim dHorzArray(0 To 10) As Double
        Dim dVertArray(0 To 10) As Double

        Dim oPointArray(0 To 10) As Point

        Dim dTopWidth1, dTopWidth2, dLeftHeight, dHeight As Double
        If Utilities.IsProjectUnitsFeet() = True Then
            dTopWidth1 = GRTopWidth1Feet
            dTopWidth2 = GRTopWidth2Feet
            dLeftHeight = GRLeftHeightFeet
            dHeight = GRHeightFeet
        Else
            dTopWidth1 = GRTopWidth1Meters
            dTopWidth2 = GRTopWidth2Meters
            dLeftHeight = GRLeftHeightMeters
            dHeight = GRHeightMeters
        End If

        dHorzArray(1) = dOriginX
        dVertArray(1) = dOriginY
        dHorzArray(2) = dHorzArray(1)
        dVertArray(2) = dVertArray(1) + dHeight - dLeftHeight
        dHorzArray(3) = dHorzArray(1) - dTopWidth2 * dFlip
        dVertArray(3) = dVertArray(2)
        dHorzArray(4) = dHorzArray(3) - dTopWidth1 * dFlip
        dVertArray(4) = dVertArray(3) + dLeftHeight / 4
        dHorzArray(5) = dHorzArray(3)
        dVertArray(5) = dVertArray(4) + dLeftHeight / 4
        dHorzArray(6) = dHorzArray(4)
        dVertArray(6) = dVertArray(5) + dLeftHeight / 4
        dHorzArray(7) = dHorzArray(3)
        dVertArray(7) = dVertArray(1) + dHeight
        dHorzArray(8) = dHorzArray(1)
        dVertArray(8) = dVertArray(7)
        dHorzArray(9) = dHorzArray(8) + dTopWidth2 * dFlip
        dVertArray(9) = dVertArray(8)
        dHorzArray(10) = dHorzArray(9)
        dVertArray(10) = dVertArray(1) + dTopWidth2 * dSlope

        Dim i As Integer
        ' add points
        For i = 1 To 10
            oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCode)
        Next

        Dim oLinkArray(0 To 13) As Link
        Dim oLinkPointArray(1) As Point

        ' add links clickwise, add 10 outside links first.
        Dim j As Integer
        For j = 1 To 10
            oLinkPointArray(0) = oPointArray(j)
            If j = 10 Then
                oLinkPointArray(1) = oPointArray(1)
            Else
                oLinkPointArray(1) = oPointArray(j + 1)
            End If
            oLinkArray(j) = oCorridorLinks.Add(oLinkPointArray, sLinkCode)
        Next

        ' then add 3 inner links
        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, sLinkCode)

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, sLinkCode)

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, sLinkCode)


    End Sub
End Class
