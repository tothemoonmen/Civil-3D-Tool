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

Public Class DaylightGeneral
    Inherits SATemplate
    ' *************************************************************************
    '          Name: DaylightGeneral
    '
    ' Description: The DaylightGeneral subassembly is a generalized solution to
    '              closing the sections from the outside edge of corridor to cut or fill intercept point.
    '              It provides a variety of solutions for cut and fill conditions, as described below.
    '              Based on the input parameters provided, it first attempts to build a cut section.
    '              If unable to do this it builds a fill section instead.
    '
    ' Logical Names: Name          Type      Optional   Default value  Description
    '                ----------------------------------------------------------------
    '                TargetDTM     Surface   no         none           Name of the daylighting surface
    '
    ' Parameters:    Name           Type     Optional    Default Value Description
    '                --------------------------------------------------------------
    '                Side           long     no          g_iright       Indicates which side the subassembly is inserted towards.
    '                OmitDaylightLink long   no          g_iFalse       Select whether to omit the Daylight link.
    '                CutTestPoint   long     no           3             Number of the Cut Link whose outside end is the test point for determining if the section is in cut or fill
    '                Cut1Width      double   no           0             Width of link Cut 1
    '                Cut1Slope      double   no           0             Slope (x : 1) of link Cut 1
    '                Cut2Width      double   no           0             Width of link Cut 2
    '                Cut2Slope      double   no           0             Slope (x : 1) of link Cut 2
    '                Cut3Width      double   no           0             Width of link Cut 3
    '                Cut3Slope      double   no           0             Slope (x : 1) of link Cut 3
    '                Cut4Width      double   no           0             Width of link Cut 4
    '                Cut4Slope      double   no           0             Slope (x : 1) of link Cut 4
    '                Cut5Width      double   no           0             Width of link Cut 5
    '                Cut5Slope      double   no           0             Slope (x : 1) of link Cut 5
    '                Cut6Width      double   no           0             Width of link Cut 6
    '                Cut6Slope      double   no           0             Slope (x : 1) of link Cut 6
    '                Cut7Width      double   no           0             Width of link Cut 7
    '                Cut7Slope      double   no           0             Slope (x : 1) of link Cut 7
    '                Cut8Width      double   no           0             Width of link Cut 8
    '                Cut8Slope      double   no           0             Slope (x : 1) of link Cut 8
    '                FlatCutSlope      double   no        6             First, flattest, catch slope to attempt. (x : 1)
    '                FlatCutMaxHeight  double   no        5             Maximum allowable height of the closing link using the Flat Cut Slope
    '                MediumCutSlope    double   no        4             Cut slope to attempt if the Flat Cut Slope link exceeds the Flat Cut Max Height
    '                MediumCutMaxHeight double   no       10            Maximum allowable height of the closing link using the Medium Cut Slope.
    '                SteepCutSlope      double   no       2             Cut slope to use if the Medium Cut Slope link exceeds the Medium Cut Max Height.
    '                Fill1Width      double   no          0             Width of link Fill 1
    '                Fill1Slope      double   no         0             Slope (x : 1) of link Fill 1
    '                Fill2Width      double   no         0             Width of link Fill 2
    '                Fill2Slope      double   no         0             Slope (x : 1) of link Fill 2
    '                Fill3Width      double   no         0             Width of link Fill 3
    '                Fill3Slope      double   no         0             Slope (x : 1) of link Fill 3
    '                FlatFillSlope       double   no     6             First, flattest, catch slope to attempt. (x : 1)
    '                FlatFillMaxHeight   double   no     5             Maximum allowable height of the closing link using the Flat Fill Slope
    '                MediumFillSlope     double   no     4             Fill slope to attempt if the Flat Fill Slope link exceeds the Flat Fill Max Height
    '                MediumFillMaxHeight double   no     10            Maximum allowable height of the closing link using the Medium Fill Slope.
    '                SteepFillSlope      double   no     2             Fill slope to use if the Medium Fill Slope link exceeds the Medium Fill Max Height.
    '                GuardrailWidth      double   no     2             Width of the guardrail widening link for fill slopes using Steep Fill Slope.  Use zero for no guardrail widening.
    '                GuardrailProcSlope  double   no     -2            % slope of the guardrail widening link.
    '                IncludeGuardrail                   long    no          g_iFalse         Select whether to insert the guardrail structure when guardrail widening occurs.
    '                WidthToPost                        double  no          1                When the guardrail is included, the width from the attachment point to the inside edge of the guardrail post.
    '                RoundingOption  Rounding_Option yes NoneType         Specifies to round off the daylight link at the catch point
    '                RoundingBy      Rounding_By     yes ByLength         specifies what  parameter is used for rounding
    '                RoundingParameter double yes        1.5(must be positive) Spectifies value for length or radius
    '                RoundingTesselation long yes        6(must between 1 and 10) specifies number of intermittant points on rounding links
    '                PlaceMaterial   long     yes        3(None)          specifies to place optional material lining along daylight links
    '                SlopeLimit1     double   yes        1.0(1 : 1)       specifies slope limit until which the associated material lining is placed
    '                MaterialThickness1 double yes       12"=1'(positive) specifies thickness of lined material
    '                MaterialName1   String   yes        "Rip Rap"        Spceifies name of the material applied for lining along garding links
    '                SlopeLimit2     double   yes        0.5(2 : 1)       specifies slope limit until which the associated material lining is placed
    '                MaterialThickness2 double yes       6"=0.5'(positive)specifies thickness of lined material
    '                MaterialName2   String   yes        "Rip Rap"        Spceifies name of the material applied for lining along garding links
    '                SlopeLimit3     double   yes        0.25(4 : 1)      specifies slope limit until which the associated material lining is placed
    '                MaterialThickness3 double yes       4"=0.3333'(positive)     specifies thickness of lined material
    '                MaterialName3   String   yes        "Seeded Grass"   Spceifies name of the material applied for lining along garding links

    '*******************************************************************************


    '-----------------------------------------------
    ' default value of input parameters
    Private Const SideDefault = Utilities.Right
    Private Const OmitDaylightLinkDefault = Utilities.IFalse
    Private Const CutTestPointDefault = 3.0#
    Private Const Cut1WidthDefault = 0.0#
    Private Const Cut1SlopeDefault = 0.0#
    Private Const Cut2WidthDefault = 0.0#
    Private Const Cut2SlopeDefault = 0.0#
    Private Const Cut3WidthDefault = 0.0#
    Private Const Cut3SlopeDefault = 0.0#
    Private Const Cut4WidthDefault = 0.0#
    Private Const Cut4SlopeDefault = 0.0#
    Private Const Cut5WidthDefault = 0.0#
    Private Const Cut5SlopeDefault = 0.0#
    Private Const Cut6WidthDefault = 0.0#
    Private Const Cut6SlopeDefault = 0.0#
    Private Const Cut7WidthDefault = 0.0#
    Private Const Cut7SlopeDefault = 0.0#
    Private Const Cut8WidthDefault = 0.0#
    Private Const Cut8SlopeDefault = 0.0#
    Private Const FlatCutSlopeDefault = 0.166667
    Private Const FlatCutMaxHeightDefault = 5.0#
    Private Const MediumCutSlopeDefault = 0.25
    Private Const MediumCutMaxHeightDefault = 10.0#
    Private Const SteepCutSlopeDefault = 0.5
    Private Const Fill1WidthDefault = 0.0#
    Private Const Fill1SlopeDefault = 0.0#
    Private Const Fill2WidthDefault = 0.0#
    Private Const Fill2SlopeDefault = 0.0#
    Private Const Fill3WidthDefault = 0.0#
    Private Const Fill3SlopeDefault = 0.0#
    Private Const FlatFillSlopeDefault = 0.166667
    Private Const FlatFillMaxHeightDefault = 5.0#
    Private Const MediumFillSlopeDefault = 0.25
    Private Const MediumFillMaxHeightDefault = 10.0#
    Private Const SteepFillSlopeDefault = 0.5
    Private Const GuardrailWidthDefault = 2
    Private Const GuardrailProcSlopeDefault = -0.02
    Private Const IncludeGuardrailDefault = Utilities.IFalse
    Private Const WidthToPostDefault = 1

    '--------------------------------------
    ' under Layout Mode
    Private Const LayoutModeFixedWidth = 10.0#

    ' used for Guardrail
    Private Const GRTopWidth1Feet = 5.0# / 12.0#
    Private Const GRTopWidth2Feet = 8.0# / 12.0#
    Private Const GRLeftHeightFeet = 1.0#
    Private Const GRHeightFeet = 2.5
    Private Const GRTopWidth1Meters = 0.125
    Private Const GRTopWidth2Meters = 0.2
    Private Const GRLeftHeightMeters = 0.3
    Private Const GRHeightMeters = 0.75

    '----------------------------------------
    ' indicate it's cut condition or fill condition
    Private FillorCut As Utilities.FillOrCut
    Private LayoutMode As Boolean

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

    Dim vPlaceMaterial As Long
    Dim vSlopeLimit1 As Double
    Dim vSlopeLimit2 As Double
    Dim vSlopeLimit3 As Double
    Dim vMaterialThickness1 As Double
    Dim vMaterialThickness2 As Double
    Dim vMaterialThickness3 As Double
    Dim vMaterialName1 As String
    Dim vMaterialName2 As String
    Dim vMaterialName3 As String

    Dim vRoundingOption As Long
    Dim vRoundingBy As Long
    Dim vRoundingTesselation As Long
    Dim vRoundingParameter As Double

    ' the Intersect Point with the TargetDTM Surface
    Dim oIntersectPoint As IPoint
    Dim vSide As Integer
    Dim oTargetDTMId As ObjectId
    'Dim oRwyState As AeccCorridorState
    ' set up current alignment
    Dim oOrigin As PointInMem
    Dim oCurrentAlignmentId As ObjectId
    Dim oShapes As ShapeCollection
    Dim nVersion As Integer

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong
        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "1490"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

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

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsLong.Add("OmitDaylightLink", OmitDaylightLinkDefault)
        oParamsLong.Add("CutTestPoint", CutTestPointDefault)
        oParamsDouble.Add("Cut1Width", Cut1WidthDefault)
        oParamsDouble.Add("Cut1Slope", Cut1SlopeDefault)
        oParamsDouble.Add("Cut2Width", Cut2WidthDefault)
        oParamsDouble.Add("Cut2Slope", Cut2SlopeDefault)
        oParamsDouble.Add("Cut3Width", Cut3WidthDefault)
        oParamsDouble.Add("Cut3Slope", Cut3SlopeDefault)
        oParamsDouble.Add("Cut4Width", Cut4WidthDefault)
        oParamsDouble.Add("Cut4Slope", Cut4SlopeDefault)
        oParamsDouble.Add("Cut5Width", Cut5WidthDefault)
        oParamsDouble.Add("Cut5Slope", Cut5SlopeDefault)
        oParamsDouble.Add("Cut6Width", Cut6WidthDefault)
        oParamsDouble.Add("Cut6Slope", Cut6SlopeDefault)
        oParamsDouble.Add("Cut7Width", Cut7WidthDefault)
        oParamsDouble.Add("Cut7Slope", Cut7SlopeDefault)
        oParamsDouble.Add("Cut8Width", Cut8WidthDefault)
        oParamsDouble.Add("Cut8Slope", Cut8SlopeDefault)
        oParamsDouble.Add("FlatCutSlope", FlatCutSlopeDefault)
        oParamsDouble.Add("FlatCutMaxHeight", FlatCutMaxHeightDefault)
        oParamsDouble.Add("MediumCutSlope", MediumCutSlopeDefault)
        oParamsDouble.Add("MediumCutMaxHeight", MediumCutMaxHeightDefault)
        oParamsDouble.Add("SteepCutSlope", SteepCutSlopeDefault)
        oParamsDouble.Add("Fill1Width", Fill1WidthDefault)
        oParamsDouble.Add("Fill1Slope", Fill1SlopeDefault)
        oParamsDouble.Add("Fill2Width", Fill2WidthDefault)
        oParamsDouble.Add("Fill2Slope", Fill2SlopeDefault)
        oParamsDouble.Add("Fill3Width", Fill3WidthDefault)
        oParamsDouble.Add("Fill3Slope", Fill3SlopeDefault)
        oParamsDouble.Add("FlatFillSlope", FlatFillSlopeDefault)
        oParamsDouble.Add("FlatFillMaxHeight", FlatFillMaxHeightDefault)
        oParamsDouble.Add("MediumFillSlope", MediumFillSlopeDefault)
        oParamsDouble.Add("MediumFillMaxHeight", MediumFillMaxHeightDefault)
        oParamsDouble.Add("SteepFillSlope", SteepFillSlopeDefault)
        oParamsDouble.Add("GuardrailWidth", GuardrailWidthDefault)
        oParamsDouble.Add("GuardrailProcSlope", GuardrailProcSlopeDefault)
        oParamsLong.Add("IncludeGuardrail", IncludeGuardrailDefault)
        oParamsDouble.Add("WidthToPost", WidthToPostDefault)

    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "1498"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "1499"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        '---------------------------------------------------------
        ' Get the corridor stateobject

        'oRwyState = GetCorridorState()
        nVersion = Utilities.GetVersionInt(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next


        'Get Rounding values:
        Try
            vRoundingOption = oParamsLong.Value("RoundingOption")
        Catch
            vRoundingOption = RoundingOption
        End Try

        Try
            vRoundingBy = oParamsLong.Value("RoundingBy")
        Catch
            vRoundingBy = RoundingBy
        End Try

        Try
            vRoundingTesselation = oParamsLong.Value("RoundingTesselation")
        Catch
            vRoundingTesselation = RoundingTesselation
        End Try
        If vRoundingTesselation <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingTesselation", "DaylightGeneral")
            vRoundingTesselation = RoundingTesselation
        ElseIf vRoundingTesselation > 10 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "RoundingTesselation", "DaylightGeneral")
            vRoundingTesselation = RoundingTesselation
        End If

        Try
            vRoundingParameter = oParamsDouble.Value("RoundingParameter")
        Catch
            vRoundingParameter = RoundingParameter
        End Try
        If vRoundingParameter <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingParameter", "DaylightGeneral")
            vRoundingParameter = RoundingParameter
        End If

        'Get Material Values:
        Try
            vPlaceMaterial = oParamsLong.Value("PlaceMaterial")
        Catch
            vPlaceMaterial = PlaceMaterial
        End Try

        Try
            vSlopeLimit1 = oParamsDouble.Value("SlopeLimit1")
        Catch
            vSlopeLimit1 = SlopeLimit1
        End Try

        Try
            vSlopeLimit2 = oParamsDouble.Value("SlopeLimit2")
        Catch
            vSlopeLimit2 = SlopeLimit2
        End Try

        Try
            vSlopeLimit3 = oParamsDouble.Value("SlopeLimit3")
        Catch
            vSlopeLimit3 = SlopeLimit3
        End Try

        If vSlopeLimit3 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightGeneral")
            vSlopeLimit3 = SlopeLimit3
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightGeneral")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightGeneral")
            vSlopeLimit1 = vSlopeLimit2
        End If

        Try
            vMaterialThickness1 = oParamsDouble.Value("MaterialThickness1")
        Catch
            vMaterialThickness1 = MaterialThickness1
        End Try

        Try
            vMaterialThickness2 = oParamsDouble.Value("MaterialThickness2")
        Catch
            vMaterialThickness2 = MaterialThickness2
        End Try

        Try
            vMaterialThickness3 = oParamsDouble.Value("MaterialThickness3")
        Catch
            vMaterialThickness3 = MaterialThickness3
        End Try
        If vMaterialThickness1 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightGeneral")
            vMaterialThickness1 = MaterialThickness1
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightGeneral")
            vMaterialThickness2 = MaterialThickness2
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightGeneral")
            vMaterialThickness3 = MaterialThickness3
        End If

        Try
            vMaterialName1 = oParamsString.Value("MaterialName1")
        Catch
            vMaterialName1 = MaterialName1
        End Try

        Try
            vMaterialName2 = oParamsString.Value("MaterialName2")
        Catch
            vMaterialName2 = MaterialName2
        End Try

        Try
            vMaterialName3 = oParamsString.Value("MaterialName3")
        Catch
            vMaterialName3 = MaterialName3
        End Try


        Dim dCutWidthArray(0 To 8) As Double
        Dim dCutSlopeArray(0 To 8) As Double

        Dim dFillWidthArray(0 To 3) As Double
        Dim dFillSlopeArray(0 To 3) As Double

        '---------------------------------------------------------
        ' flip about Y-axis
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

        Dim bOmitDaylightLink As Boolean
        If vOmitDaylightLink = Utilities.ITrue Then
            bOmitDaylightLink = True
        Else
            bOmitDaylightLink = False
        End If

        Dim vCutTestPoint As Long
        Try
            vCutTestPoint = oParamsLong.Value("CutTestPoint")
        Catch
            vCutTestPoint = Nothing
        End Try

        If Nothing = vCutTestPoint Then
            vCutTestPoint = CutTestPointDefault
        ElseIf vCutTestPoint > 8 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "CutTestPoint", "DaylightGeneral")
            vCutTestPoint = CutTestPointDefault
        ElseIf vCutTestPoint <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "CutTestPonit", "DaylightGeneral")
        End If

        ' get Cut 1 Width and Cut 1 Slope
        Dim vCut1Width As Double
        Try
            vCut1Width = oParamsDouble.Value("Cut1Width")
            If vCut1Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Cut1Width", "DaylightGeneral")
                vCut1Width = Cut1WidthDefault
            End If
        Catch
            vCut1Width = Cut1WidthDefault
        End Try

        dCutWidthArray(1) = vCut1Width

        Dim vCut1Slope As Double
        Try
            vCut1Slope = oParamsDouble.Value("Cut1Slope")
        Catch
            vCut1Slope = Cut1SlopeDefault
        End Try
        dCutSlopeArray(1) = vCut1Slope

        ' get Cut 2 Width and Cut 2 Slope
        Dim vCut2Width As Double
        Try
            vCut2Width = oParamsDouble.Value("Cut2Width")
            If vCut2Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Cut2Width", "DaylightGeneral")
                vCut2Width = Cut2WidthDefault
            End If
        Catch
            vCut2Width = Cut2WidthDefault
        End Try
        dCutWidthArray(2) = vCut2Width

        Dim vCut2Slope As Double
        Try
            vCut2Slope = oParamsDouble.Value("Cut2Slope")
        Catch
            vCut2Slope = Cut2SlopeDefault
        End Try
        dCutSlopeArray(2) = vCut2Slope

        ' get Cut 3 Width and Cut 3 Slope
        Dim vCut3Width As Double
        Try
            vCut3Width = oParamsDouble.Value("Cut3Width")
            If vCut3Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Cut3Width", "DaylightGeneral")
                vCut3Width = Cut3WidthDefault
            End If
        Catch
            vCut3Width = Cut3WidthDefault
        End Try

        dCutWidthArray(3) = vCut3Width

        Dim vCut3Slope As Double
        Try
            vCut3Slope = oParamsDouble.Value("Cut3Slope")
        Catch
            vCut3Slope = Cut3SlopeDefault
        End Try
        dCutSlopeArray(3) = vCut3Slope

        ' get Cut 4 Width and Cut 4 Slope
        Dim vCut4Width As Double
        Try
            vCut4Width = oParamsDouble.Value("Cut4Width")
            If vCut4Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Cut4Width", "DaylightGeneral")
                vCut4Width = Cut4WidthDefault
            End If
        Catch
            vCut4Width = Cut4WidthDefault
        End Try
        dCutWidthArray(4) = vCut4Width

        Dim vCut4Slope As Double
        Try
            vCut4Slope = oParamsDouble.Value("Cut4Slope")
        Catch
            vCut4Slope = Cut4SlopeDefault
        End Try
        dCutSlopeArray(4) = vCut4Slope

        ' get Cut 5 Width and Cut 5 Slope
        Dim vCut5Width As Double
        Try
            vCut5Width = oParamsDouble.Value("Cut5Width")
            If vCut5Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Cut5Width", "DaylightGeneral")
                vCut5Width = Cut5WidthDefault
            End If
        Catch
            vCut5Width = Cut5WidthDefault
        End Try

        dCutWidthArray(5) = vCut5Width

        Dim vCut5Slope As Double
        Try
            vCut5Slope = oParamsDouble.Value("Cut5Slope")
        Catch
            vCut5Slope = Cut5SlopeDefault
        End Try
        dCutSlopeArray(5) = vCut5Slope

        ' get Cut 6 Width and Cut 6 Slope
        Dim vCut6Width As Double
        Try
            vCut6Width = oParamsDouble.Value("Cut6Width")
            If vCut6Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Cut6Width", "DaylightGeneral")
                vCut6Width = Cut6WidthDefault
            End If
        Catch
            vCut6Width = Cut6WidthDefault
        End Try

        dCutWidthArray(6) = vCut6Width

        Dim vCut6Slope As Double
        Try
            vCut6Slope = oParamsDouble.Value("Cut6Slope")
        Catch
            vCut6Slope = Cut6SlopeDefault
        End Try
        dCutSlopeArray(6) = vCut6Slope

        ' get Cut 7 Width and Cut 7 Slope
        Dim vCut7Width As Double
        Try
            vCut7Width = oParamsDouble.Value("Cut7Width")
        Catch
            vCut7Width = Nothing
        End Try
        If Nothing = vCut7Width Then
            vCut7Width = Cut7WidthDefault
        ElseIf vCut7Width < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Cut7Width", "DaylightGeneral")
            vCut7Width = Cut7WidthDefault
        End If
        dCutWidthArray(7) = vCut7Width

        Dim vCut7Slope As Double
        Try
            vCut7Slope = oParamsDouble.Value("Cut7Slope")
        Catch
            vCut7Slope = Cut7SlopeDefault
        End Try
        dCutSlopeArray(7) = vCut7Slope

        ' get Cut 8 Width and Cut 8 Slope
        Dim vCut8Width As Object
        Try
            vCut8Width = oParamsDouble.Value("Cut8Width")
            If vCut8Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Cut8Width", "DaylightGeneral")
                vCut8Width = Cut8WidthDefault
            End If
        Catch
            vCut8Width = Cut8WidthDefault
        End Try

        dCutWidthArray(8) = vCut8Width

        Dim vCut8Slope As Double
        Try
            vCut8Slope = oParamsDouble.Value("Cut8Slope")
        Catch
            vCut8Slope = Cut8SlopeDefault
        End Try
        dCutSlopeArray(8) = vCut8Slope

        ' get Flat Cut Slope
        Dim vFlatCutSlope As Double
        Try
            vFlatCutSlope = oParamsDouble.Value("FlatCutSlope")
            If vFlatCutSlope <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FlatCutSlope", "DaylightGeneral")
                vFlatCutSlope = FlatCutSlopeDefault
            End If
        Catch
            vFlatCutSlope = FlatCutSlopeDefault
        End Try

        ' get Flat Cut Max Height
        Dim vFlatCutMaxHeight As Double
        Try
            vFlatCutMaxHeight = oParamsDouble.Value("FlatCutMaxHeight")
            If vFlatCutMaxHeight <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FlatCutMaxHeight", "DaylightGeneral")
                vFlatCutMaxHeight = FlatCutMaxHeightDefault
            End If
        Catch
            vFlatCutMaxHeight = FlatCutMaxHeightDefault
        End Try

        ' get Medium Cut Slope
        Dim vMediumCutSlope As Double
        Try
            vMediumCutSlope = oParamsDouble.Value("MediumCutSlope")
            If vMediumCutSlope <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MediumCutSlope", "DaylightGeneral")
                vMediumCutSlope = MediumCutSlopeDefault
            End If
        Catch
            vMediumCutSlope = MediumCutSlopeDefault
        End Try

        ' get Medium Cut Max Height
        Dim vMediumCutMaxHeight As Double
        Try
            vMediumCutMaxHeight = oParamsDouble.Value("MediumCutMaxHeight")
            If vMediumCutMaxHeight <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MediumCutMaxHeight", "DaylightGeneral")
                vMediumCutMaxHeight = MediumCutMaxHeightDefault
            End If
        Catch
            vMediumCutMaxHeight = MediumCutMaxHeightDefault
        End Try

        ' get Steep Cut Slop
        Dim vSteepCutSlope As Double
        Try
            vSteepCutSlope = oParamsDouble.Value("SteepCutSlope")
            If vSteepCutSlope <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "SteepCutSlope", "DaylightGeneral")
                vSteepCutSlope = SteepCutSlopeDefault
            End If
        Catch
            vSteepCutSlope = SteepCutSlopeDefault
        End Try

        ' get Fill 1 Width and Fill 1 Slope
        Dim vFill1Width As Double
        Try
            vFill1Width = oParamsDouble.Value("Fill1Width")
            If vFill1Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Fill1Width", "DaylightGeneral")
                vFill1Width = Fill1WidthDefault
            End If
        Catch
            vFill1Width = Fill1WidthDefault
        End Try

        dFillWidthArray(1) = vFill1Width

        Dim vFill1Slope As Double
        Try
            vFill1Slope = oParamsDouble.Value("Fill1Slope")
        Catch
            vFill1Slope = Fill1SlopeDefault
        End Try
        dFillSlopeArray(1) = vFill1Slope

        ' get Fill 2 Width and Fill 2 Slope
        Dim vFill2Width As Double
        Try
            vFill2Width = oParamsDouble.Value("Fill2Width")
            If vFill2Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Fill2Width", "DaylightGeneral")
                vFill2Width = Fill2WidthDefault
            End If
        Catch
            vFill2Width = Fill2WidthDefault
        End Try

        dFillWidthArray(2) = vFill2Width

        Dim vFill2Slope As Double
        Try
            vFill2Slope = oParamsDouble.Value("Fill2Slope")
        Catch
            vFill2Slope = Fill2SlopeDefault
        End Try
        dFillSlopeArray(2) = vFill2Slope

        'get Fill 3 Width and Fill 3 Slope
        Dim vFill3Width As Double
        Try
            vFill3Width = oParamsDouble.Value("Fill3Width")
            If vFill3Width < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Fill3Width", "DaylightGeneral")
                vFill3Width = Fill3WidthDefault
            End If
        Catch
            vFill3Width = Fill3WidthDefault
        End Try
        dFillWidthArray(3) = vFill3Width

        Dim vFill3Slope As Double
        Try
            vFill3Slope = oParamsDouble.Value("Fill3Slope")
        Catch
            vFill3Slope = Fill3SlopeDefault
        End Try
        dFillSlopeArray(3) = vFill3Slope

        ' get Flat Fill Slope
        Dim vFlatFillSlope As Double
        Try
            vFlatFillSlope = oParamsDouble.Value("FlatFillSlope")
            If vFlatFillSlope <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FlatFillSlope", "DaylightGeneral")
                vFlatFillSlope = FlatFillSlopeDefault
            End If
        Catch
            vFlatFillSlope = FlatFillSlopeDefault
        End Try

        ' get Flat Fill Max Height
        Dim vFlatFillMaxHeight As Double
        Try
            vFlatFillMaxHeight = oParamsDouble.Value("FlatFillMaxHeight")
            If vFlatFillMaxHeight <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FlatFillMaxHeight", "DaylightGeneral")
                vFlatFillMaxHeight = FlatFillMaxHeightDefault
            End If
        Catch
            vFlatFillMaxHeight = FlatFillMaxHeightDefault
        End Try

        ' get Medium Fill Slope
        Dim vMediumFillSlope As Double
        Try
            vMediumFillSlope = oParamsDouble.Value("MediumFillSlope")
            If vMediumFillSlope <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MediumFillSlope", "DaylightGeneral")
                vMediumFillSlope = MediumFillSlopeDefault
            End If
        Catch
            vMediumFillSlope = MediumFillSlopeDefault
        End Try

        ' get Medium Fill Max Height
        Dim vMediumFillMaxHeight As Double
        Try
            vMediumFillMaxHeight = oParamsDouble.Value("MediumFillMaxHeight")
            If vMediumFillMaxHeight <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MediumFillMaxHeight", "DaylightGeneral")
                vMediumFillMaxHeight = MediumFillMaxHeightDefault
            End If
        Catch
            vMediumFillMaxHeight = MediumFillMaxHeightDefault
        End Try

        ' get Steep Fill Slope
        Dim vSteepFillSlope As Double
        Try
            vSteepFillSlope = oParamsDouble.Value("SteepFillSlope")
            If vSteepFillSlope <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "SteepFillSlope", "DaylightGeneral")
                vSteepFillSlope = SteepFillSlopeDefault
            End If
        Catch
            vSteepFillSlope = SteepFillSlopeDefault
        End Try
        ' get Guardrail Width
        Dim vGuardrailWidth As Double
        Try
            vGuardrailWidth = oParamsDouble.Value("GuardrailWidth")
            If vGuardrailWidth < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "GuardrailWidth", "DaylightGeneral")
                vGuardrailWidth = GuardrailWidthDefault
            End If
        Catch
            vGuardrailWidth = GuardrailWidthDefault
        End Try

        ' get Guardrail %Slope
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

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then

        Else
            'convert to grades
            Dim iCount As Integer
            For iCount = 1 To 8
                If dCutSlopeArray(iCount) <> 0 Then dCutSlopeArray(iCount) = 1 / dCutSlopeArray(iCount)
            Next
            For iCount = 1 To 3
                If dFillSlopeArray(iCount) <> 0 Then dFillSlopeArray(iCount) = 1 / dFillSlopeArray(iCount)
            Next
            If vFlatCutSlope <> 0 Then vFlatCutSlope = 1 / vFlatCutSlope
            If vMediumCutSlope <> 0 Then vMediumCutSlope = 1 / vMediumCutSlope
            If vSteepCutSlope <> 0 Then vSteepCutSlope = 1 / vSteepCutSlope
            If vFlatFillSlope <> 0 Then vFlatFillSlope = 1 / vFlatFillSlope
            If vMediumFillSlope <> 0 Then vMediumFillSlope = 1 / vMediumFillSlope
            If vSteepFillSlope <> 0 Then vSteepFillSlope = 1 / vSteepFillSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If

        'for
        '------------------------ got all input parameters and check integrity---------------------
        'added for defect 1022916
        '-------------------------------------------------------------------------------
        ' Check user input
        If vMediumCutSlope - vSteepCutSlope > 0.00001 Or vFlatCutSlope - vMediumCutSlope > 0.00001 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Steep Cut Slope should be larger than Medium Cut Slope and Medium Cut Slope should  be larger than Flat Cut Slope. Use default value.", "DaylightGeneral")
            vFlatCutSlope = FlatCutSlopeDefault
            vMediumCutSlope = MediumCutSlopeDefault
            vSteepCutSlope = SteepCutSlopeDefault
        End If

        If vMediumFillSlope - vSteepFillSlope > 0.00001 Or vFlatFillSlope - vMediumFillSlope > 0.00001 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Steep Fill Slope should be larger than Medium Fill Slope and Medium Fill Slope should  be larger than Flat Fill Slope. Use default value.", "DaylightGeneral")
            vFlatFillSlope = FlatFillSlopeDefault
            vMediumFillSlope = MediumFillSlopeDefault
            vSteepFillSlope = SteepFillSlopeDefault
        End If

        If vFlatCutMaxHeight > vMediumCutMaxHeight Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Medium Cut Max Height should  be larger than Flat Cut Max Height. Use default value.", "DaylightGeneral")
            vFlatCutMaxHeight = FlatCutMaxHeightDefault
            vMediumCutMaxHeight = MediumCutMaxHeightDefault
        End If

        If vFlatFillMaxHeight > vMediumFillMaxHeight Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Medium Fill Max Height should  be larger than Flat Fill Max Height. Use default value.", "DaylightGeneral")
            vFlatFillMaxHeight = FlatFillMaxHeightDefault
            vMediumFillMaxHeight = MediumFillMaxHeightDefault
        End If

        If vFlatCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FlatCutSlope", "DaylightGeneral")
            vFlatCutSlope = FlatCutSlopeDefault
        End If

        If vMediumCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MediumCutSlope", "DaylightGeneral")
            vMediumCutSlope = MediumCutSlopeDefault
        End If

        If vSteepCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "SteepCutSlope", "DaylightGeneral")
            vSteepCutSlope = SteepCutSlopeDefault
        End If

        If vFlatFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Flat Fill Slope", "DaylightGeneral")
            vFlatFillSlope = FlatFillSlopeDefault
        End If

        If vMediumFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Medium Fill Slope", "DaylightGeneral")
            vMediumFillSlope = MediumFillSlopeDefault
        End If

        If vSteepFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Steep Fill Slope", "DaylightGeneral")
            vSteepFillSlope = SteepFillSlopeDefault
        End If

        If vGuardrailWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Guardrail Width", "DaylightGeneral")
            vGuardrailWidth = GuardrailWidthDefault
        End If

        If vFlatCutMaxHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Flat Cut Max Height", "DaylightGeneral")
            vFlatCutMaxHeight = FlatCutMaxHeightDefault
        End If

        If vMediumCutMaxHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "MediumCutMaxHeight", "DaylightGeneral")
            vMediumCutMaxHeight = MediumCutMaxHeightDefault
        End If


        If vFlatFillMaxHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "FlatFillMaxHeight", "DaylightGeneral")
            vFlatFillMaxHeight = FlatFillMaxHeightDefault
        End If

        If vMediumFillMaxHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "MediumFillMaxHeight", "DaylightGeneral")
            vMediumFillMaxHeight = MediumFillMaxHeightDefault
        End If
        'On Error GoTo ErrorHandler

        '--------------------------------------------------------

        '---------------------------------------------------------
        ' Set up projection ray origin
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

        Dim oPointArray(1) As Point
        Dim oLink As Link
        Dim i As Integer

        'sLinkCodeArray moved here
        '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$
        Dim sLinkCodeArray(0 To 3, 1) As String

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        oShapes = corridorState.Shapes

        LayoutMode = False
        FillorCut = Utilities.FillOrCut.UndefinedSituation
        '---------------------------------------------------------
        ' new Layout Mode's implementation
        If (corridorState.Mode = CorridorMode.Layout) Then

            Dim sPointCodeArray(0 To 5, 1) As String
            'Dim sLinkCodeArray(0 To 3, 1) As String

            LayoutMode = True
            FillCodesFromTable(sPointCodeArray, sLinkCodeArray)

            Dim oOriginPoint As Point
            oOriginPoint = corridorPoints.Add(0, 0, "")

            Dim dPreviousHorz As Double
            Dim dPreviousVert As Double
            Dim oPreviousPoint As Point

            '-------------------------------------------------------------
            ' draw fill links
            dPreviousHorz = 0
            dPreviousVert = 0
            oPreviousPoint = oOriginPoint
            For i = 1 To 3
                If dFillWidthArray(i) <> 0 Then ' only add link when two point are not at the same position
                    ' Fix DID#803798. FP(1 to n) should be coded.
                    oPreviousPoint.Codes.TryAdd(sPointCodeArray(4, 0))
                    oPreviousPoint.Codes.TryAdd(sPointCodeArray(4, 1))

                    dPreviousHorz = dPreviousHorz + dFillWidthArray(i) * dFlip
                    If dFillSlopeArray(i) <> 0 Then dPreviousVert = dPreviousVert + dFillWidthArray(i) * dFillSlopeArray(i)
                    oPointArray(0) = oPreviousPoint
                    oPointArray(1) = corridorPoints.Add(dPreviousHorz, dPreviousVert, "")
                    oPreviousPoint = oPointArray(1)
                    If Not bOmitDaylightLink Then
                        oLink = oCorridorLinks.Add(oPointArray, "", CorridorLinkDisplay.Dashed)
                        ' Add Code to Links
                        Utilities.AddCodeToLink(1, oCorridorLinks, oLink.Index, sLinkCodeArray)
                        oLink.Codes.TryAdd(Codes.Slope_Link.Code)
                    End If
                End If
            Next i
            ' ----- comments these codes,
            ' ------------- because we should deal the condition when Hinge_Fill and Hinge_Cut conincide.
            ' Add code to Hinge Point
            ' AddCodeToPoint 4, corridorPoints, oPreviousPoint.Index, sPointCodeArray
            ' store the Hinge_Fill point, and used to compare with Hinge_Cut point
            Dim oHingeFillPoint As IPoint
            oHingeFillPoint = oPreviousPoint

            dPreviousHorz = dPreviousHorz + LayoutModeFixedWidth * dFlip
            dPreviousVert = dPreviousVert + LayoutModeFixedWidth * (-vFlatFillSlope) ' because Flat Fill Slope always > 0
            oPointArray(0) = oPreviousPoint
            oPointArray(1) = corridorPoints.Add(dPreviousHorz, dPreviousVert, "")
            ' Add Code to Daylight Point
            Utilities.AddCodeToPoint(5, corridorPoints, oPointArray(1).Index, sPointCodeArray)
            If Not bOmitDaylightLink Then
                oLink = oCorridorLinks.Add(oPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)
                ' Add code to link
                Utilities.AddCodeToLink(1, oCorridorLinks, oLink.Index, sLinkCodeArray)
                oLink.Codes.TryAdd(Codes.Slope_Link.Code)
                'defect 1020329
                oLink.Codes.TryAdd(sLinkCodeArray(3, 0))
                oLink.Codes.TryAdd(sLinkCodeArray(3, 1)) 'fill
            End If


            ' draw cut links
            dPreviousHorz = 0
            dPreviousVert = 0
            oPreviousPoint = oOriginPoint
            For i = 1 To 8
                If dCutWidthArray(i) <> 0 Then ' only add link when two point are not at the same position
                    ' Fix DID#803798. CP(1 to n) should be coded.
                    oPreviousPoint.Codes.TryAdd(sPointCodeArray(2, 0))
                    oPreviousPoint.Codes.TryAdd(sPointCodeArray(2, 1))

                    dPreviousHorz = dPreviousHorz + dCutWidthArray(i) * dFlip
                    If dCutSlopeArray(i) <> 0 Then dPreviousVert = dPreviousVert + dCutWidthArray(i) * dCutSlopeArray(i)
                    oPointArray(0) = oPreviousPoint
                    oPointArray(1) = corridorPoints.Add(dPreviousHorz, dPreviousVert, "")
                    oPreviousPoint = oPointArray(1)
                    If Not bOmitDaylightLink Then
                        oLink = oCorridorLinks.Add(oPointArray, "", CorridorLinkDisplay.Dashed)
                        ' Add Code to Link
                        Utilities.AddCodeToLink(1, oCorridorLinks, oLink.Index, sLinkCodeArray)
                        oLink.Codes.TryAdd(Codes.Slope_Link.Code)
                    End If
                End If
                ' Add Code to Cut Test Point
                If i = vCutTestPoint Then Utilities.AddCodeToPoint(1, corridorPoints, oPreviousPoint.Index, sPointCodeArray)
            Next i

            ' ------- comments these codes,
            ' --------------- because we should deal the condition when Hinge_Fill and Hinge_Cut conincide.
            ' Add Code to Hinge Point
            ' AddCodeToPoint 2, corridorPoints, oPreviousPoint.Index, sPointCodeArray
            ' store Hinge_Cut point, then compare with the Hinge_Fill Point.
            Dim oHingeCutPoint As IPoint
            oHingeCutPoint = oPreviousPoint

            ' --------------------------------------------------------------------
            ' compare oHingeFillPoint and oHingeCutPoint
            If oHingeFillPoint.Index = oHingeCutPoint.Index Then
                ' the two point conincide, only add "Hinge" to the point
                oHingeFillPoint.Codes.TryAdd(sPointCodeArray(2, 0)) ' only add one code ("Hinge")
            Else
                Utilities.AddCodeToPoint(2, corridorPoints, oHingeCutPoint.Index, sPointCodeArray)
                Utilities.AddCodeToPoint(4, corridorPoints, oHingeFillPoint.Index, sPointCodeArray)
            End If

            dPreviousHorz = dPreviousHorz + LayoutModeFixedWidth * dFlip
            dPreviousVert = dPreviousVert + LayoutModeFixedWidth * vFlatCutSlope ' because Flat Cut Slope always > 0
            oPointArray(0) = oPreviousPoint
            oPointArray(1) = corridorPoints.Add(dPreviousHorz, dPreviousVert, "")
            ' Add Code to Daylight Point
            Utilities.AddCodeToPoint(3, corridorPoints, oPointArray(1).Index, sPointCodeArray)
            If Not bOmitDaylightLink Then
                oLink = oCorridorLinks.Add(oPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)
                ' Add Code to Link
                Utilities.AddCodeToLink(1, oCorridorLinks, oLink.Index, sLinkCodeArray)
                'defect 1020329
                oLink.Codes.TryAdd(sLinkCodeArray(2, 0))
                oLink.Codes.TryAdd(sLinkCodeArray(2, 1)) 'cut
                oLink.Codes.TryAdd(Codes.Slope_Link.Code)
            End If

            Exit Sub

        End If

        '---------------------------------------------------------
        'On Error Resume Next
        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Try
            oTargetDTMId = oParamsSurface.Value("TargetDTM")
        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'TargetDTM'", "DaylightGeneral")
            Exit Sub
        End Try
        'On Error GoTo ErrorHandler
        '--------------------------------------------------------

        Dim iLastBelowPoint As Integer ' the last below point index
        iLastBelowPoint = -1

        Dim dPointHorzVertArray(8, 1) As Double

        ' test the Origin Point is Above Surface.
        dPointHorzVertArray(0, 0) = oOrigin.Offset
        dPointHorzVertArray(0, 1) = oOrigin.Elevation
        If IsAboveSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, 0) Then
            FillorCut = Utilities.FillOrCut.FillSituation
        Else
            iLastBelowPoint = 0
            FillorCut = Utilities.FillOrCut.CutSituation
        End If

        For i = 1 To vCutTestPoint
            ' calculated Ith point's offset and elevation
            dPointHorzVertArray(i, 0) = dPointHorzVertArray(i - 1, 0) + dCutWidthArray(i) * dFlip
            If dCutSlopeArray(i) = 0 Then
                dPointHorzVertArray(i, 1) = dPointHorzVertArray(i - 1, 1)
            Else
                dPointHorzVertArray(i, 1) = dPointHorzVertArray(i - 1, 1) + dCutWidthArray(i) * dCutSlopeArray(i)
            End If
            If Not IsAboveSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, i) Then
                iLastBelowPoint = i
                FillorCut = Utilities.FillOrCut.CutSituation
            End If
        Next i

        If FillorCut = Utilities.FillOrCut.FillSituation Then
            ' fill condition
            ' reset dPointHorzVertArray's size
            dPointHorzVertArray(0, 0) = oOrigin.Offset
            dPointHorzVertArray(0, 1) = oOrigin.Elevation
            For i = 1 To 3
                ' reset dPointHorzVertArray's values
                dPointHorzVertArray(i, 0) = dPointHorzVertArray(i - 1, 0) + dFillWidthArray(i) * dFlip
                If dFillSlopeArray(i) = 0 Then
                    dPointHorzVertArray(i, 1) = dPointHorzVertArray(i - 1, 1)
                Else
                    dPointHorzVertArray(i, 1) = dPointHorzVertArray(i - 1, 1) + dFillWidthArray(i) * dFillSlopeArray(i)
                End If
                ' the point is under surface, then the Intersection Point is terminal point.
                If Not IsAboveSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, i) Then
                    ' check the fill slope is zero or not.
                    If dFillSlopeArray(i) = 0 Then
                        oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, i - 1, vSide = Utilities.Right, 0)
                    Else
                        oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, i - 1, vSide = Utilities.Right, dFillSlopeArray(i))
                    End If
                    If oIntersectPoint Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "No intersection was found with the daylight surface on the" & IIf(vSide = Utilities.Right, " right ", " left ") & "side", "DaylightGeneral")
                        AddLinks(corridorState, dPointHorzVertArray, i - 1, oIntersectPoint, bOmitDaylightLink)
                        Exit Sub ' haven't daylight point
                    Else
                        AddLinks(corridorState, dPointHorzVertArray, i - 1, oIntersectPoint, bOmitDaylightLink)
                        GoTo AddOutputParameters
                    End If
                End If
            Next i
            '  check the Max Height value from 3th point to intersection point.
            oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, 3, vSide = Utilities.Right, -vFlatFillSlope)
            ' if Intersection Point doesn't exist  or height > flat fill height,
            '   continue to test medium fill slope
            ' ------------------------------------------------------
            ' VB calculated the two expressions, so use function instead of them.
            'If (oIntersectPoint Is Nothing) _
            '    Or ((dPointHorzVertArray(3, 1) - oIntersectPoint.Elevation) > vFlatFillMaxHeight) Then
            If CheckIntersectPoint(oIntersectPoint, dPointHorzVertArray, 3, CDbl(vFlatFillMaxHeight)) Then
                oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, 3, vSide = Utilities.Right, -vMediumFillSlope)
                ' if Intersection Point doesn't exist, or height > medium fill height
                '   continue to test guardrail
                'If (oIntersectPoint Is Nothing) _
                '    Or ((dPointHorzVertArray(3, 1) - oIntersectPoint.Elevation) > vMediumFillMaxHeight) Then
                If CheckIntersectPoint(oIntersectPoint, dPointHorzVertArray, 3, CDbl(vMediumFillMaxHeight)) Then
                    ' used Guardrail and GuardrailSlope
                    dPointHorzVertArray(1, 0) = dPointHorzVertArray(0, 0) + vGuardrailWidth * dFlip
                    dPointHorzVertArray(1, 1) = dPointHorzVertArray(0, 1) + vGuardrailWidth * vGuardrailProcSlope
                    ' draw guardrail
                    If vGuardrailWidth <> 0 And vIncludeGuardrail = Utilities.ITrue Then
                        Dim dX_GR As Double
                        Dim dY_GR As Double
                        Dim dGuardrailProcSlope As Double
                        dGuardrailProcSlope = vGuardrailProcSlope
                        dX_GR = 0 + vWidthToPost * dFlip
                        dY_GR = 0 + vWidthToPost * dGuardrailProcSlope
                        DrawGuardrail(corridorState, dX_GR, dY_GR, dGuardrailProcSlope, dFlip, "", sLinkCodeArray(2 - 1, 0))
                    End If

                    ' if the Guardrail point is below surface, then the intersect point is the terminal point.
                    If Not IsAboveSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, 1) Then
                        oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, 0, vSide = Utilities.Right, vGuardrailProcSlope * 1.0#)
                        If oIntersectPoint Is Nothing Then
                            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "No intersection was found with the daylight surface on the" & IIf(vSide = Utilities.Right, " right ", " left ") & "side", "DaylightGeneral")
                            ' because there is no link. so needn't invoke AddLinks.
                            Exit Sub
                        Else
                            AddLinks(corridorState, dPointHorzVertArray, 0, oIntersectPoint, bOmitDaylightLink)
                            GoTo AddOutputParameters
                        End If
                    End If

                    oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, 1, vSide = Utilities.Right, -vSteepFillSlope)
                    '-------------------------------------------------------
                    ' If this intersection point doesn't exist too,
                    '     then report error, add links, and exit sub
                    If oIntersectPoint Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "No intersection was found with the daylight surface on the" & IIf(vSide = Utilities.Right, " right ", " left ") & "side", "DaylightGeneral")
                        AddLinks(corridorState, dPointHorzVertArray, 1, oIntersectPoint, bOmitDaylightLink)
                        Exit Sub
                    End If

                    ' use this Intersect Point to terminate Link.
                    AddLinks(corridorState, dPointHorzVertArray, 1, oIntersectPoint, bOmitDaylightLink)
                Else
                    ' used Medium Fill Slope
                    AddLinks(corridorState, dPointHorzVertArray, 3, oIntersectPoint, bOmitDaylightLink)
                End If
            Else
                ' used Flat Fill Slope
                AddLinks(corridorState, dPointHorzVertArray, 3, oIntersectPoint, bOmitDaylightLink)
            End If

        ElseIf FillorCut = Utilities.FillOrCut.CutSituation Then

            If iLastBelowPoint = vCutTestPoint Then
                ' Cut Test Point is Below Surface
                For i = vCutTestPoint + 1 To 8
                    dPointHorzVertArray(i, 0) = dPointHorzVertArray(i - 1, 0) + dCutWidthArray(i) * dFlip
                    If dCutSlopeArray(i) = 0 Then
                        dPointHorzVertArray(i, 1) = dPointHorzVertArray(i - 1, 1)
                    Else
                        dPointHorzVertArray(i, 1) = dPointHorzVertArray(i - 1, 1) + dCutWidthArray(i) * dCutSlopeArray(i)
                    End If
                    ' if the ith point is above surface, then the intersect point is the terminal point.
                    If IsAboveSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, i) Then
                        'check the cut slope.
                        If dCutSlopeArray(i) = 0 Then
                            oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, i - 1, vSide = Utilities.Right, 0)
                        Else
                            oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, i - 1, vSide = Utilities.Right, dCutSlopeArray(i))
                        End If
                        If oIntersectPoint Is Nothing Then
                            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "No intersection was found with the daylight surface on the" & IIf(vSide = Utilities.Right, " right ", " left ") & "side", "DaylightGeneral")
                            AddLinks(corridorState, dPointHorzVertArray, i - 1, oIntersectPoint, bOmitDaylightLink, CInt(vCutTestPoint))
                            Exit Sub
                        Else
                            AddLinks(corridorState, dPointHorzVertArray, i - 1, oIntersectPoint, bOmitDaylightLink, CInt(vCutTestPoint))
                            GoTo AddOutputParameters
                        End If
                    End If
                Next i
                oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, 8, vSide = Utilities.Right, CDbl(vFlatCutSlope))
                '------------------------------------------------------------------------
                ' because VB calcuated the two expressions, so use a function instead of them.
                'If (oIntersectPoint Is Nothing) _
                '    Or ((oIntersectPoint.Elevation - dPointHorzVertArray(8, 1)) > vFlatCutMaxHeight) Then
                If CheckIntersectPoint(oIntersectPoint, dPointHorzVertArray, 8, CDbl(vFlatCutMaxHeight)) Then
                    oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, 8, vSide = Utilities.Right, CDbl(vMediumCutSlope))
                    'If (oIntersectPoint Is Nothing) _
                    '    Or ((oIntersectPoint.Elevation - dPointHorzVertArray(8, 1)) > vMediumCutMaxHeight) Then
                    If CheckIntersectPoint(oIntersectPoint, dPointHorzVertArray, 8, CDbl(vMediumCutMaxHeight)) Then
                        oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, 8, vSide = Utilities.Right, CDbl(vSteepCutSlope))
                        '-------------------------------------------------------
                        ' if the intersect point doesn't exist, too.
                        '   then report error, add links, and exit sub
                        If oIntersectPoint Is Nothing Then
                            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "No intersection was found with the daylight surface on the" & IIf(vSide = Utilities.Right, " right ", " left ") & "side", "DaylightGeneral")
                            AddLinks(corridorState, dPointHorzVertArray, 8, oIntersectPoint, bOmitDaylightLink, CInt(vCutTestPoint))
                            Exit Sub
                        End If

                        ' used Steep Cut Slope
                    Else
                        ' used Medium Cut Slope
                    End If
                Else
                    ' used Flat Cut Slope
                End If
                AddLinks(corridorState, dPointHorzVertArray, 8, oIntersectPoint, bOmitDaylightLink, CInt(vCutTestPoint))
            Else
                ' Cut Test Point is Above Surface
                ' find the final point which is between (I)th Point and (I+1)th Point
                i = iLastBelowPoint
                If dCutSlopeArray(i + 1) = 0 Then  ' check the cut slope.
                    oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, i, vSide = Utilities.Right, 0)
                Else
                    oIntersectPoint = IntersectSurface(corridorState, oTargetDTMId, oCurrentAlignmentId, dPointHorzVertArray, i, vSide = Utilities.Right, dCutSlopeArray(i + 1))
                End If

                '-------------------------------------------------------
                ' if the intersect point doesn't exist, too.
                '   then report error , add links , and exit sub
                If oIntersectPoint Is Nothing Then
                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "No intersection was found with the daylight surface on the" & IIf(vSide = Utilities.Right, " right ", " left ") & "side", "DaylightGeneral")
                    AddLinks(corridorState, dPointHorzVertArray, i, oIntersectPoint, bOmitDaylightLink, CInt(vCutTestPoint)) ' just indicate it's under cut condition
                    Exit Sub
                End If

                ' the oIntersectPoint is the terminal point.
                ' from I  ---> oIntersectPoint
                AddLinks(corridorState, dPointHorzVertArray, i, oIntersectPoint, bOmitDaylightLink, CInt(vCutTestPoint)) ' just indicate it's under cut condition
            End If

        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsLong.Add("OmitDaylightLink", vOmitDaylightLink)
        oParamsLong.Add("CutTestPoint", vCutTestPoint)
        oParamsLong.Add("RoundingOption", vRoundingOption)
        oParamsLong.Add("RoundingBy", vRoundingBy)
        oParamsLong.Add("RoundingTesselation", vRoundingTesselation)
        oParamsLong.Add("PlaceMaterial", vPlaceMaterial)
        oParamsLong.Add("IncludeGuardrail", vIncludeGuardrail)
        oParamsDouble.Add("RoundingParameter", vRoundingParameter)
        oParamsDouble.Add("MaterialThickness1", vMaterialThickness1)
        oParamsDouble.Add("MaterialThickness2", vMaterialThickness2)
        oParamsDouble.Add("MaterialThickness3", vMaterialThickness3)
        oParamsString.Add("MaterialName1", vMaterialName1)
        oParamsString.Add("MaterialName2", vMaterialName2)
        oParamsString.Add("MaterialName3", vMaterialName3)
        oParamsDouble.Add("Cut1Width", Math.Abs(vCut1Width))
        oParamsDouble.Add("Cut2Width", Math.Abs(vCut2Width))
        oParamsDouble.Add("Cut3Width", Math.Abs(vCut3Width))
        oParamsDouble.Add("Cut4Width", Math.Abs(vCut4Width))
        oParamsDouble.Add("Cut5Width", Math.Abs(vCut5Width))
        oParamsDouble.Add("Cut6Width", Math.Abs(vCut6Width))
        oParamsDouble.Add("Cut7Width", Math.Abs(vCut7Width))
        oParamsDouble.Add("Cut8Width", Math.Abs(vCut8Width))
        oParamsDouble.Add("FlatCutMaxHeight", Math.Abs(vFlatCutMaxHeight))
        oParamsDouble.Add("MediumCutMaxHeight", Math.Abs(vMediumCutMaxHeight))
        oParamsDouble.Add("Fill1Width", Math.Abs(vFill1Width))
        oParamsDouble.Add("Fill2Width", Math.Abs(vFill2Width))
        oParamsDouble.Add("Fill3Width", Math.Abs(vFill3Width))
        oParamsDouble.Add("FlatFillMaxHeight", Math.Abs(vFlatFillMaxHeight))
        oParamsDouble.Add("MediumFillMaxHeight", Math.Abs(vMediumFillMaxHeight))
        oParamsDouble.Add("GuardrailWidth", Math.Abs(vGuardrailWidth))
        oParamsDouble.Add("WidthToPost", Math.Abs(vWidthToPost))
        oParamsDouble.Add("GuardrailProcSlope", vGuardrailProcSlope)

        If sVersion <> Utilities.R2005 Then

        Else
            'convert from grades
            Dim iCount As Integer
            For iCount = 1 To 8
                If dCutSlopeArray(iCount) <> 0 Then dCutSlopeArray(iCount) = 1 / dCutSlopeArray(iCount)
            Next
            For iCount = 1 To 3
                If dFillSlopeArray(iCount) <> 0 Then dFillSlopeArray(iCount) = 1 / dFillSlopeArray(iCount)
            Next
            If vFlatCutSlope <> 0 Then vFlatCutSlope = 1 / vFlatCutSlope
            If vMediumCutSlope <> 0 Then vMediumCutSlope = 1 / vMediumCutSlope
            If vSteepCutSlope <> 0 Then vSteepCutSlope = 1 / vSteepCutSlope
            If vFlatFillSlope <> 0 Then vFlatFillSlope = 1 / vFlatFillSlope
            If vMediumFillSlope <> 0 Then vMediumFillSlope = 1 / vMediumFillSlope
            If vSteepFillSlope <> 0 Then vSteepFillSlope = 1 / vSteepFillSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If
        oParamsDouble.Add("Cut1Slope", dCutSlopeArray(1))
        oParamsDouble.Add("Cut2Slope", dCutSlopeArray(2))
        oParamsDouble.Add("Cut3Slope", dCutSlopeArray(3))
        oParamsDouble.Add("Cut4Slope", dCutSlopeArray(4))
        oParamsDouble.Add("Cut5Slope", dCutSlopeArray(5))
        oParamsDouble.Add("Cut6Slope", dCutSlopeArray(6))
        oParamsDouble.Add("Cut7Slope", dCutSlopeArray(7))
        oParamsDouble.Add("Cut8Slope", dCutSlopeArray(8))
        oParamsDouble.Add("Fill1Slope", dFillSlopeArray(1))
        oParamsDouble.Add("Fill2Slope", dFillSlopeArray(2))
        oParamsDouble.Add("Fill3Slope", dFillSlopeArray(3))
        oParamsDouble.Add("FlatCutSlope", vFlatCutSlope)
        oParamsDouble.Add("MediumCutSlope", vMediumCutSlope)
        oParamsDouble.Add("SteepCutSlope", vSteepCutSlope)
        oParamsDouble.Add("FlatFillSlope", vFlatFillSlope)
        oParamsDouble.Add("MediumFillSlope", vMediumFillSlope)
        oParamsDouble.Add("SteepFillSlope", vSteepFillSlope)
        oParamsDouble.Add("SlopeLimit1", vSlopeLimit1)
        oParamsDouble.Add("SlopeLimit2", vSlopeLimit2)
        oParamsDouble.Add("SlopeLimit3", vSlopeLimit3)

AddOutputParameters:
        ' set output parameter
        Dim oParam As IParam
        'Try
        oParam = oParamsDouble.Add("Daylight Offset", oIntersectPoint.Offset)
        'Catch
        'oParam = Nothing
        'End Try
        If Not oParam Is Nothing Then
            oParam.DisplayName = "1498"
            oParam.Access = ParamAccessType.Output
        End If

        ' Try
        oParam = oParamsDouble.Add("Daylight Elevation", oIntersectPoint.Elevation)
        'Catch
        'oParam = Nothing
        'End Try
        If Not oParam Is Nothing Then
            oParam.DisplayName = "1499"
            oParam.Access = ParamAccessType.Output
        End If

        Exit Sub
    End Sub

    ' delegate to AeccCorridorState.IsAboveSurface method
    Private Function IsAboveSurface(ByVal oRwyState As CorridorState, ByVal oSurfaceId As ObjectId, ByVal oAlignmentId As ObjectId, ByVal dPointHorzVertArray(,) As Double, ByVal iIndex As Integer) As Boolean
        Dim oTestingPoint As PointInMem
        oTestingPoint = New PointInMem
        oTestingPoint.Station = oRwyState.CurrentStation
        oTestingPoint.Offset = dPointHorzVertArray(iIndex, 0)
        oTestingPoint.Elevation = dPointHorzVertArray(iIndex, 1)
        IsAboveSurface = oRwyState.IsAboveSurface(oSurfaceId, oAlignmentId, oTestingPoint)
    End Function

    ' delegate to AeccCorridorState.IntersectSurface method
    Private Function IntersectSurface(ByVal oRwyState As CorridorState, ByVal oSurfaceId As ObjectId, ByVal oAlignmentId As ObjectId, ByVal dPointHorzVertArray(,) As Double, ByVal iIndex As Integer, ByVal bRight As Boolean, ByVal dSlope As Double) As IPoint


        Dim oTestingPoint As PointInMem
        oTestingPoint = New PointInMem
        oTestingPoint.Station = oRwyState.CurrentStation
        oTestingPoint.Offset = dPointHorzVertArray(iIndex, 0)
        oTestingPoint.Elevation = dPointHorzVertArray(iIndex, 1)
        Dim retVal As IPoint = Nothing
        Try
            retVal = oRwyState.IntersectSurface(oSurfaceId, oAlignmentId, oTestingPoint, bRight, dSlope)
        Catch
        End Try
        Return retVal
    End Function

    ' add multi-links one time.
    Private Sub AddLinks(ByVal oRwyState As CorridorState, ByVal dPointHorzVertArray(,) As Double, ByVal iEndIndex As Integer, ByVal oTerminalPoint As IPoint, ByVal bOmitDaylightLink As Boolean, Optional ByVal iCutIndex As Integer = -1)
        Dim i As Integer

        Dim corridorPoints As PointCollection
        Dim oCorridorLinks As LinkCollection
        corridorPoints = oRwyState.Points
        oCorridorLinks = oRwyState.Links

        Dim sPointCodeArray(0 To 4, 1) As String
        Dim sLinkCodeArray(0 To 3, 1) As String
        FillCodesFromTable(sPointCodeArray, sLinkCodeArray)

        '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$
        Dim tesselatedPts() As IPoint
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
        Dim oLinkPointArray(1) As Point
        Dim bSuccedd As Boolean
        Dim dMaterialThick As Double
        Dim strMaterialName As String = ""
        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point
        Dim oShapeLinkArray(0 To 3) As Link

        ' moved here
        Dim oPointArray(1) As Point

        ' add Origin Point
        Dim oLink As Link = Nothing
        Dim oPreviousPoint As Point
        oPreviousPoint = corridorPoints.Add(0, 0, "")
        For i = 1 To iEndIndex

            If (dPointHorzVertArray(i, 0) <> dPointHorzVertArray(i - 1, 0)) Or (dPointHorzVertArray(i, 1) <> dPointHorzVertArray(i - 1, 1)) Then
                ' Fix DID#803798. CP/FP(1 to n) should be coded.
                oPreviousPoint.Codes.TryAdd(sPointCodeArray(2, 0))
                oPreviousPoint.Codes.TryAdd(sPointCodeArray(2, 1))

                'Dim oPointArray(1) As Point
                oPointArray(0) = oPreviousPoint
                oPointArray(1) = corridorPoints.Add(dPointHorzVertArray(i, 0) - dPointHorzVertArray(0, 0), dPointHorzVertArray(i, 1) - dPointHorzVertArray(0, 1), "")
                ' if EndIndex point is the last point, and if omit daylight link, then omit
                If (i = iEndIndex And oTerminalPoint Is Nothing And bOmitDaylightLink = True) Then
                Else
                    oLink = oCorridorLinks.Add(oPointArray, "")
                    Utilities.AddCodeToLink(1, oCorridorLinks, oLink.Index, sLinkCodeArray) ' always be Top Datum
                    oLink.Codes.TryAdd(Codes.Slope_Link.Code)
                End If
                oPreviousPoint = oPointArray(1)

                'add material shape
                If vPlaceMaterial = 0 Then
                    dSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / (oPointArray(1).Offset - oPointArray(0).Offset)

                    If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                        If nVersion < 2011 Then
                            dMaterialThick = vMaterialThickness1
                        End If
                        strMaterialName = vMaterialName1
                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                        If nVersion < 2011 Then
                            dMaterialThick = vMaterialThickness2
                        End If
                        strMaterialName = vMaterialName2
                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                        If nVersion < 2011 Then
                            dMaterialThick = vMaterialThickness3
                        End If
                        strMaterialName = vMaterialName3
                    Else
                        dMaterialThick = -1.0#
                    End If
                    If dMaterialThick > 0.0# Then
                        oMaterialPt1 = corridorPoints.Add(oLink.Points.Item(0).Offset, oLink.Points.Item(0).Elevation - dMaterialThick, "")
                        oMaterialPt2 = corridorPoints.Add(oLink.Points.Item(1).Offset, oLink.Points.Item(1).Elevation - dMaterialThick, "")
                        oShapeLinkArray(1 - 1) = oLink
                        oPointArray(0) = oLink.Points.Item(1)
                        oPointArray(1) = oMaterialPt2
                        oShapeLinkArray(2 - 1) = oCorridorLinks.Add(oPointArray, "")
                        oPointArray(0) = oMaterialPt2
                        oPointArray(1) = oMaterialPt1
                        oShapeLinkArray(3 - 1) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                        oPointArray(0) = oMaterialPt1
                        oPointArray(1) = oLink.Points.Item(0)
                        oShapeLinkArray(4 - 1) = oCorridorLinks.Add(oPointArray, "")
                        oShapes.Add(oShapeLinkArray, strMaterialName)

                        oLink.Codes.Remove(sLinkCodeArray(1, 1))
                    End If
                End If
            End If
            ' if under cut condition, add code to cut test point
            If (i = iCutIndex) Then
                Utilities.AddCodeToPoint(1, corridorPoints, oPreviousPoint.Index, sPointCodeArray) ' code must be Ditch_Out
            End If

        Next i
        ' add code to the last non-zero point
        Utilities.AddCodeToPoint(2, corridorPoints, oPreviousPoint.Index, sPointCodeArray)

        If Not oTerminalPoint Is Nothing And bOmitDaylightLink = False Then
            oPointArray(0) = oPreviousPoint
            oPointArray(1) = corridorPoints.Add(oTerminalPoint.Offset - dPointHorzVertArray(0, 0), oTerminalPoint.Elevation - dPointHorzVertArray(0, 1), "")

            'begin rounding
            If vRoundingOption <> Utilities.RoundingOption.NoneType Then

                'calculate dSlope2 and dTangentLength2 which is on the ground

                oSampleBeginPoint.Offset = oTerminalPoint.Offset
                oSampleBeginPoint.Elevation = oTerminalPoint.Elevation
                oSampleBeginPoint.Station = oTerminalPoint.Station

                oSampleEndPoint.Station = oSampleBeginPoint.Station
                If vSide <> Utilities.Left Then
                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
                Else
                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
                End If
                Dim dEndSampleElevation As Double
                Utilities.CalcElevationOnSurface(oTargetDTMId, oCurrentAlignmentId, oRwyState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                oSampleEndPoint.Elevation = dEndSampleElevation

                arrSampledSectionLinks = oRwyState.SampleSection(oTargetDTMId, oCurrentAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                For Each oSampledSectionLink In arrSampledSectionLinks
                    oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                    oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                    Exit For
                Next

                dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

                'begin rounding
                dSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / (oPointArray(1).Offset - oPointArray(0).Offset)
                If vSide = Utilities.Left Then
                    dSlope = -dSlope
                End If
                dTangentLength1 = Abs(oPointArray(1).Offset - oPointArray(0).Offset) * Abs(Cos(Atan(dSlope)))
                ReDim tesselatedPts(vRoundingTesselation + 2)
                bSuccedd = Utilities.GetRoundingCurve(oTerminalPoint, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, vSide <> Utilities.Left, tesselatedPts)
                If bSuccedd = False Then
                    Utilities.RecordError(oRwyState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightGeneral")
                    Exit Sub
                Else
                    Utilities.AddCodeToPoint(4, corridorPoints, oPointArray(1).Index, sPointCodeArray)
                    For nIndex = 0 To vRoundingTesselation + 1
                        dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                        dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                        If nIndex < vRoundingTesselation + 1 Then
                            tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                        Else
                            tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, sPointCodeArray(2, 0))
                            Utilities.AddCodeToPoint(3, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                        End If
                        If nIndex = 0 Then
                            oLinkPointArray(0) = oPointArray(0)
                            oLinkPointArray(1) = tesselatedPts(0)
                        Else
                            oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                            oLinkPointArray(1) = tesselatedPts(nIndex)
                        End If

                        oLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                        oLink.Codes.TryAdd(sLinkCodeArray(3, 0))
                        oLink.Codes.TryAdd(sLinkCodeArray(3, 1))
                        oLink.Codes.TryAdd(Codes.Slope_Link.Code)
                        If (FillorCut = Utilities.FillOrCut.CutSituation And (vPlaceMaterial = 0 Or vPlaceMaterial = 1)) Or _
                            (FillorCut = Utilities.FillOrCut.FillSituation And vPlaceMaterial <> 3) Then
                            If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                                If nVersion < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                                If nVersion < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                                If nVersion < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
                                oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                                oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                                oShapeLinkArray(1 - 1) = oLink
                                oPointArray(0) = oLinkPointArray(1)
                                oPointArray(1) = oMaterialPt2
                                oShapeLinkArray(2 - 1) = oCorridorLinks.Add(oPointArray, "")
                                oPointArray(0) = oMaterialPt2
                                oPointArray(1) = oMaterialPt1
                                oShapeLinkArray(3 - 1) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                                oPointArray(0) = oMaterialPt1
                                oPointArray(1) = oLinkPointArray(0)
                                oShapeLinkArray(4 - 1) = oCorridorLinks.Add(oPointArray, "")
                                oShapes.Add(oShapeLinkArray, strMaterialName)
                            Else
                                oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                            End If
                        Else
                            oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                        End If

                    Next nIndex
                    oIntersectPoint.Offset = tesselatedPts(UBound(tesselatedPts) - 1).Offset
                    oIntersectPoint.Elevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation
                End If
            Else
                ' add code to Daylight Point
                Utilities.AddCodeToPoint(3, corridorPoints, oPointArray(1).Index, sPointCodeArray)
                oLink = oCorridorLinks.Add(oPointArray, "")
                Utilities.AddCodeToLink(1, oCorridorLinks, oLink.Index, sLinkCodeArray)
                oLink.Codes.TryAdd(Codes.Slope_Link.Code)
                oLink.Codes.TryAdd(sLinkCodeArray(3, 0))
                oLink.Codes.TryAdd(sLinkCodeArray(3, 1))

                If (FillorCut = Utilities.FillOrCut.CutSituation And (vPlaceMaterial = 0 Or vPlaceMaterial = 1)) Or _
                      (FillorCut = Utilities.FillOrCut.FillSituation And vPlaceMaterial <> 3) Then
                    dSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / (oPointArray(1).Offset - oPointArray(0).Offset)
                    If Abs(dSlope) + 0.000001 > vSlopeLimit1 Then
                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                        If nVersion < 2011 Then
                            dMaterialThick = vMaterialThickness1
                        End If
                        strMaterialName = vMaterialName1
                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit2 Then
                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                        If nVersion < 2011 Then
                            dMaterialThick = vMaterialThickness2
                        End If
                        strMaterialName = vMaterialName2
                    ElseIf Abs(dSlope) + 0.000001 > vSlopeLimit3 Then
                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                        If nVersion < 2011 Then
                            dMaterialThick = vMaterialThickness3
                        End If
                        strMaterialName = vMaterialName3
                    Else
                        dMaterialThick = -1.0#
                    End If
                    If dMaterialThick > 0.0# Then
                        oMaterialPt1 = corridorPoints.Add(oLink.Points.Item(0).Offset, oLink.Points.Item(0).Elevation - dMaterialThick, "")
                        oMaterialPt2 = corridorPoints.Add(oLink.Points.Item(1).Offset, oLink.Points.Item(1).Elevation - dMaterialThick, "")
                        oShapeLinkArray(1 - 1) = oLink
                        oPointArray(0) = oLink.Points.Item(1)
                        oPointArray(1) = oMaterialPt2
                        oShapeLinkArray(2 - 1) = oCorridorLinks.Add(oPointArray, "")
                        oPointArray(0) = oMaterialPt2
                        oPointArray(1) = oMaterialPt1
                        oShapeLinkArray(3 - 1) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                        oPointArray(0) = oMaterialPt1
                        oPointArray(1) = oLink.Points.Item(0)
                        oShapeLinkArray(4 - 1) = oCorridorLinks.Add(oPointArray, "")
                        oShapes.Add(oShapeLinkArray, strMaterialName)

                        oLink.Codes.Remove(sLinkCodeArray(1, 1))
                    End If
                End If
            End If

        End If

    End Sub

    ' check the oIntersectPoint, if it's null or the ditance is less than MaxDistance, return true
    Private Function CheckIntersectPoint(ByVal intersectPoint As IPoint, ByVal dPointHorzVertArray(,) As Double, ByVal iIndex As Integer, ByVal dMaxDistance As Double) As Boolean
        If intersectPoint Is Nothing Then
            CheckIntersectPoint = True
        Else
            CheckIntersectPoint = (Abs(intersectPoint.Elevation - dPointHorzVertArray(iIndex, 1)) > dMaxDistance)
        End If
    End Function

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

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String) ', ByVal sShapeCodeArray() As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)


        If LayoutMode Then
            sPointCodeArray(1, 0) = Codes.DitchOut.Code
            sPointCodeArray(1, 1) = ""
            sPointCodeArray(2, 0) = Codes.Hinge.Code
            sPointCodeArray(2, 1) = Codes.HingeCut.Code
            sPointCodeArray(3, 0) = Codes.Daylight.Code
            sPointCodeArray(3, 1) = Codes.DaylightCut.Code
            sPointCodeArray(4, 0) = Codes.Hinge.Code
            sPointCodeArray(4, 1) = Codes.HingeFill.Code
            sPointCodeArray(5, 0) = Codes.Daylight.Code
            sPointCodeArray(5, 1) = Codes.DaylightFill.Code

            sLinkCodeArray(1, 0) = Codes.Top.Code
            sLinkCodeArray(1, 1) = Codes.Datum.Code
            ' new daylight links' codes
            sLinkCodeArray(2, 0) = Codes.Daylight.Code
            sLinkCodeArray(2, 1) = Codes.DaylightCut.Code
            sLinkCodeArray(3, 0) = Codes.Daylight.Code
            sLinkCodeArray(3, 1) = Codes.DaylightFill.Code

            Exit Sub
        End If

        If FillorCut = Utilities.FillOrCut.CutSituation Then
            sPointCodeArray(1, 0) = Codes.DitchOut.Code
            sPointCodeArray(1, 1) = ""
            sPointCodeArray(2, 0) = Codes.Hinge.Code
            sPointCodeArray(2, 1) = Codes.HingeCut.Code
            sPointCodeArray(3, 0) = Codes.Daylight.Code
            sPointCodeArray(3, 1) = Codes.DaylightCut.Code
        ElseIf FillorCut = Utilities.FillOrCut.FillSituation Then
            sPointCodeArray(1, 0) = ""
            sPointCodeArray(1, 1) = ""
            sPointCodeArray(2, 0) = Codes.Hinge.Code
            sPointCodeArray(2, 1) = Codes.HingeFill.Code
            sPointCodeArray(3, 0) = Codes.Daylight.Code
            sPointCodeArray(3, 1) = Codes.DaylightFill.Code
        End If

        sPointCodeArray(4, 0) = "Before_Rounding"

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Datum.Code
        'Guardrail link
        sLinkCodeArray(2, 0) = Codes.Guardrail.Code

        ' new daylight links' codes
        If FillorCut = Utilities.FillOrCut.CutSituation Then
            sLinkCodeArray(3, 0) = Codes.Daylight.Code
            sLinkCodeArray(3, 1) = Codes.DaylightCut.Code
        Else
            sLinkCodeArray(3, 0) = Codes.Daylight.Code
            sLinkCodeArray(3, 1) = Codes.DaylightFill.Code
        End If

    End Sub
End Class
