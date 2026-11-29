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

Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager
Imports System.Math


Public Class DaylightBasin2
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: DaylightBasin2
    '
    '   Description: The DaylightBasin subassembly inserts links to create a basin and
    '                cut daylight slope for a cut condition, or a basin, berm, and fill
    '                slope for a fill condition.
    '
    ' Logical Names: Name                  Type      Optional   Default value  Description
    '                ----------------------------------------------------------------
    '                TargetDTM             Surface   no         none           Name of the daylighting surface
    '                TargetHA              Alignment yes        none           May be used to override the fixed Basin Depth and tie the elevation of the basin to a profile.
    '                BasinWidthAlignment   Alignment yes        none           May be used to override the fixed Basin Width
    '                BermWidthAlignment    Alignment yes        none           May be used to override the fixed Berm Width
    '                BermHeightProfile     Profile   yes        none           Allows the height of the berm to be overridden
    '
    '    Parameters: Name                               Type    Optional    Default Value    Description
    '                -------------------------------------------------------------------------------------
    '                Side                               long    no          Utilities.Right         Indicates which side the subassembly is inserted towards.
    '                OmitDaylightLink                   long    yes         Utilities.IFalse        Select whether to omit daylight link
    '                OmitBerm                           long    no          Utilities.ITrue         Includes or Omits Berm in fill 
    '                ForeSlopeSlope                     double  no          3                The x : 1 slope for the basin foreslope link
    '                ForeSlopeWidth                     double  no          4                The width of the foreslope.
    '                BasinElevation                     double  no          0                The elevation of the bottom of the basin.
    '                BasinDepth                         double  yes         0                The depth of the bottom of the basin from the bottom of the foreslope link.
    '                BasinSlope                         double  no          4                The x : 1 slope of the sides of the basin
    '                BasinWidth                         double  no          6                The witdh of the basin
    '                BermWidth                          double  no          6                Width of the berm used in fill conditions.
    '                CutSlope                           double  no          3                The x : 1 slope of the daylight link in cut conditions.
    '                ClearZoneWidth                     double  no          20               Width of the clear zone before Fill link is added
    '                ClearZoneSlope                     double  no          6                Slope for the clear zone
    '                FillSlope                          double  no          3                The x : 1 slope of the daylight link in fill conditions.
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
    '                MaterialThickness4 double yes       6"=0.4995'(positive)     Specifies thickness of material to be applied in flat slope situations
    '                MaterialName4   String   yes        "Gravel"   Specifies the material name to be used in flat slope situations

    '
    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const SideDefault = Utilities.Right
    Private Const OmitDaylightLinkDefault = Utilities.IFalse
    Private Const ForeslopeSlopeDefault = 0.333333
    Private Const ForeslopeWidthDefault = 4.0#
    Private Const BasinDepthDefault = 0.0#
    Private Const BasinSlopeDefault = 0.25
    Private Const BasinWidthDefault = 6.0#
    Private Const BermWidthDefault = 6.0#
    Private Const CutSlopeDefault = 0.333333
    Private Const FillSlopeDefault = 0.333333

    Private Const RoundingOption = Utilities.RoundingOption.NoneType
    Private Const RoundingBy = Utilities.RoundingBy.ByLength
    Private Const RoundingParameter = 1.5
    Private Const RoundingTesselation = 6
    Private Const PlaceMaterial = 3
    Private Const SlopeLimit1 = 1.0#
    Private Const MaterialThickness1 = 1.0#
    Private Const sMaterialName1 = "Rip Rap"
    Private Const SlopeLimit2 = 0.5
    Private Const MaterialThickness2 = 0.5
    Private Const MaterialName2 = "Rip Rap"
    Private Const SlopeLimit3 = 0.25
    Private Const MaterialThickness3 = 1.0# / 3.0#
    Private Const MaterialName3 = "Seeded Grass"
    Private Const MaterialThickness4 = 0.5
    Private Const MaterialName4 = "Gravel"

    Private Const OmitBermDefault = Utilities.ITrue
    Private Const ClearZoneWidthDefault = 20.0#
    Private Const ClearZoneSlopeDefault = 0.166666

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong
        'addtional target parameters for DaylightBasin2
        oParamLong = oParamsLong.Add("BasinWidthAlignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10292"

        oParamLong = oParamsLong.Add("BermWidthAlignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10293"

        oParamLong = oParamsLong.Add("BermHeightProfile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "10294"
        '-----------------------------------------------


        oParamLong = oParamsLong.Add("TargetVA", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "10290"

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "10291"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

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
        oParamsDouble.Add("MaterialThickness4", MaterialThickness4)
        oParamsString.Add("MaterialName1", sMaterialName1)
        oParamsString.Add("MaterialName2", MaterialName2)
        oParamsString.Add("MaterialName3", MaterialName3)
        oParamsString.Add("MaterialName4", MaterialName4)
        ' Add the input parameters we use in this script
        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsLong.Add("OmitDaylightLink", OmitDaylightLinkDefault)
        oParamsDouble.Add("ForeSlope", ForeslopeSlopeDefault)
        oParamsDouble.Add("ForeslopeWidth", ForeslopeWidthDefault)
        oParamsDouble.Add("BasinDepth", BasinDepthDefault)
        oParamsDouble.Add("BasinSlope", BasinSlopeDefault)
        oParamsDouble.Add("BasinWidth", BasinWidthDefault)
        oParamsDouble.Add("BermWidth", BermWidthDefault)
        oParamsDouble.Add("CutSlope", CutSlopeDefault)
        oParamsDouble.Add("FillSlope", FillSlopeDefault)

        'Added for DaylightBasin2
        oParamsLong.Add("OmitBerm", OmitBermDefault)
        oParamsDouble.Add("ClearZoneWidth", ClearZoneWidthDefault)
        oParamsDouble.Add("ClearZoneSlope", ClearZoneSlopeDefault)


    End Sub

    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        'On Error GoTo ErrorHandler

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        Dim vSide As Object
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try

        '---------------------------------------------------------
        ' flip about Y-axis
        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '---------------------------------------------------------
        ' DaylightBasin2 dimensions
        Dim vOmitDaylightLink As Integer
        Try
            vOmitDaylightLink = oParamsLong.Value("OmitDaylightLink")
        Catch
            vOmitDaylightLink = OmitDaylightLinkDefault
        End Try

        Dim vForeSlopeSlope As Double
        Try
            vForeSlopeSlope = oParamsDouble.Value("ForeSlope")
        Catch
            vForeSlopeSlope = ForeslopeSlopeDefault
        End Try

        Dim vForeSlopeWidth As Double
        Try
            vForeSlopeWidth = oParamsDouble.Value("ForeslopeWidth")
        Catch
            vForeSlopeWidth = ForeslopeWidthDefault
        End Try

        Dim vBasinDepth As Double
        Try
            vBasinDepth = oParamsDouble.Value("BasinDepth")
        Catch
            vBasinDepth = BasinDepthDefault
        End Try

        Dim vBasinSlope As Double
        Try
            vBasinSlope = oParamsDouble.Value("BasinSlope")
        Catch
            vBasinSlope = BasinSlopeDefault
        End Try


        Dim vBasinWidth As Double
        Try
            vBasinWidth = oParamsDouble.Value("BasinWidth")
        Catch
            vBasinWidth = BasinWidthDefault
        End Try

        Dim vBermWidth As Double
        Try
            vBermWidth = oParamsDouble.Value("BermWidth")
        Catch
            vBermWidth = BermWidthDefault
        End Try


        Dim vCutSlope As Double
        Try
            vCutSlope = oParamsDouble.Value("CutSlope")
        Catch
            vCutSlope = CutSlopeDefault
        End Try

        Dim vFillSlope As Double
        Try
            vFillSlope = oParamsDouble.Value("FillSlope")
        Catch
            vFillSlope = FillSlopeDefault
        End Try

        'Get Rounding values:
        Dim vRoundingOption As Integer
        Try
            vRoundingOption = oParamsLong.Value("RoundingOption")
        Catch
            vRoundingOption = RoundingOption
        End Try

        Dim vRoundingBy As Integer
        Try
            vRoundingBy = oParamsLong.Value("RoundingBy")
        Catch
            vRoundingBy = RoundingBy
        End Try

        Dim vRoundingTesselation As Integer
        Try
            vRoundingTesselation = oParamsLong.Value("RoundingTesselation")
        Catch
            vRoundingTesselation = RoundingTesselation
        End Try
        If vRoundingTesselation <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingTesselation", "DaylightBasin2")
            vRoundingTesselation = RoundingTesselation
        ElseIf vRoundingTesselation > 10 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "RoundingTesselation", "DaylightBasin2")
            vRoundingTesselation = RoundingTesselation
        End If

        Dim vRoundingParameter As Double
        Try
            vRoundingParameter = oParamsDouble.Value("RoundingParameter")
        Catch
            vRoundingParameter = RoundingParameter
        End Try
        If vRoundingParameter <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingParameter", "DaylightBasin2")
            vRoundingParameter = RoundingParameter
        End If

        'Get Material Values:
        Dim vPlaceMaterial As Integer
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightBasin2")
            vSlopeLimit3 = SlopeLimit3
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightBasin2")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightBasin2")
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

        Dim vMaterialThickness4 As Double
        Try
            vMaterialThickness4 = oParamsDouble.Value("MaterialThickness4")
        Catch
            vMaterialThickness4 = MaterialThickness4
        End Try

        If vMaterialThickness1 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightBasin2")
            vMaterialThickness1 = MaterialThickness1
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightBasin2")
            vMaterialThickness2 = MaterialThickness2
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightBasin2")
            vMaterialThickness3 = MaterialThickness3
        End If

        If vMaterialThickness4 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness4", "DaylightBasin2")
            vMaterialThickness4 = MaterialThickness4
        End If

        Dim vMaterialName1 As String
        Try
            vMaterialName1 = oParamsString.Value("MaterialName1")
        Catch
            vMaterialName1 = sMaterialName1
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

        Dim vMaterialName4 As String
        Try
            vMaterialName4 = oParamsString.Value("MaterialName4")
        Catch
            vMaterialName4 = MaterialName4
        End Try
        '-------------------------------------------------------
        '  Get addtional parameter values for DaylightBasin2

        Dim vOmitBerm As Integer
        Try
            vOmitBerm = oParamsLong.Value("OmitBerm")
        Catch
            vOmitBerm = OmitBermDefault
        End Try

        Dim vClearZoneWidth As Double
        Try
            vClearZoneWidth = oParamsDouble.Value("ClearZoneWidth")
        Catch
            vClearZoneWidth = ClearZoneWidthDefault
        End Try

        Dim vClearZoneSlope As Double
        Try
            vClearZoneSlope = oParamsDouble.Value("ClearZoneSlope")
        Catch
            vClearZoneSlope = ClearZoneSlopeDefault
        End Try

        '---------------------------------------------------------
        ' Check user input
        If vForeSlopeSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "ForeSlope", "DaylightBasin2")
            vForeSlopeSlope = ForeslopeSlopeDefault
        End If

        If vForeSlopeWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "ForeSlopeWidth", "DaylightBasin2")
            vForeSlopeWidth = ForeslopeWidthDefault
        End If

        If vBasinDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BasinDepth", "DaylightBasin2")
            vBasinDepth = BasinDepthDefault
        End If

        If vBasinSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "BasinSlope", "DaylightBasin2")
            vBasinSlope = BasinSlopeDefault
        End If

        If vBasinWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BasinWidth", "DaylightBasin2")
            vBasinWidth = BasinWidthDefault
        End If

        If vBermWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BermWidth", "DaylightBasin2")
            vBermWidth = BermWidthDefault
        End If

        If vBermWidth = 0 Then
            vOmitBerm = Utilities.ITrue
        End If

        If vCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "CutSlope", "DaylightBasin2")
            vCutSlope = CutSlopeDefault
        End If

        If vFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FillSlope", "DaylightBasin2")
            vFillSlope = FillSlopeDefault
        End If

        'add check for addtional check for values of DaylightBasin2

        If vClearZoneWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "ClearZoneWidth", "DaylightBasin2")
            vForeSlopeWidth = ClearZoneWidthDefault
        End If

        If vClearZoneSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "ClearZoneSlope", "DaylightBasin2")
            vFillSlope = ClearZoneSlopeDefault
        End If

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point
        Dim oAlignment As Alignment
        Dim oAlignmentId As ObjectId
        Dim oOrigin As PointInMem
        ' get current alignment and adjusted origin point
        oOrigin = Nothing
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        '---------------------------------------------------------
        ' In layout mode
        Dim bLayout As Boolean
        bLayout = False
        If (corridorState.Mode = CorridorMode.Layout) Then
            bLayout = True
        End If

        Dim oBermCutTestPoint As New PointInMem
        Dim oIntersectionPointWithSurface As IPoint
        Dim oEndBermPoint As New PointInMem
        Dim bNumericBasinElevation As Boolean
        Dim elevationTarget As SlopeElevationTarget
        Dim oTargetDTMId As ObjectId
        Dim dOffsetToTargetHA As Double

        Dim eFilOrCut As Utilities.FillOrCut
        'addtional for DaylightBasin2
        Dim oBasinTargetAlignment As WidthOffsetTarget
        oBasinTargetAlignment = Nothing
        Dim oBermTargetAlignment As WidthOffsetTarget 'berm target alignment Id
        oBermTargetAlignment = Nothing
        Dim oBermTargetProfile As SlopeElevationTarget ' basin target profile id
        oBermTargetProfile = Nothing

        Dim bNumericBermElevation As Boolean
        Dim dBermElevation As Double
        'set default value for layout mode

        Dim dBermHeight As Double
        dBermHeight = vBasinDepth
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        If Not bLayout Then
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            bNumericBasinElevation = True
            bNumericBermElevation = True

            '---------------------------------------------------------
            ' Get profile we're currently working from
            'On Error Resume Next
            Try
                elevationTarget = oParamsElevationTarget.Value("TargetVA")

            Catch
                elevationTarget = Nothing
            End Try
            If Not elevationTarget Is Nothing Then
                bNumericBasinElevation = False
            End If

            '---------------------------------------------------------
            ' Get surface we'll be intersecting with
            Try
                oTargetDTMId = oParamsSurface.Value("TargetDTM")
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetDTM", "DaylightBasin2")
                Exit Sub
            End Try
            'On Error GoTo ErrorHandler

            '---------------------------------------------------------
            ' Get addtional target Alignments and profile
            ' Get profile we're currently working from
            'On Error Resume Next
            Try
                oBermTargetProfile = oParamsElevationTarget.Value("BermHeightProfile")

            Catch
                oBermTargetProfile = Nothing
            End Try
            If Not oBermTargetProfile Is Nothing Then
                bNumericBermElevation = False
            End If


            '---------------------------------------------------------
            ' try to compute the distance from the current station on the baseline
            ' (with zero-offset) to that on the TargetHA
            Dim dBasinElevation As Double
            If Not bNumericBasinElevation Then
                Try
                    dBasinElevation = elevationTarget.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    
                    ' Paul: After fixing DE100178, the behavior of this SA has been changed.
                    ' old behavior: the basin depth is based on target profile and fore slope depth is hard coded.
                    ' new behavior: the fore slope depth is based on target profile and basin depth is hard coded.
                    ' Defect link: https://rally1.rallydev.com/#/10336368845d/detail/defect/17662902663                    
                    Dim dForeSlopeWidth As Double
                    dForeSlopeWidth = (oOrigin.Elevation - dBasinElevation - vBasinDepth) / vForeSlopeSlope
                    If dForeSlopeWidth > 0 Then
                        vForeSlopeWidth = dForeSlopeWidth
                    Else
                        ' ------------------------------------------------------------------------------
                        ' if given profile is in bad position, report warning information.
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "TargetVA", "DaylightBasin2")
                    End If
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetVA", "DaylightBasin2")
                End Try
            Else
                'just keep it
            End If

            'added here, the vBasinWidth must be determinated after vBasinDepth
            Try
                oBasinTargetAlignment = oParamsOffsetTarget.Value("BasinWidthAlignment")
                If (Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oBasinTargetAlignment, Utilities.GetSide(vSide), dOffsetToTargetHA, dXOnTarget, dYOnTarget)) Then
                    'dOffsetToTargetHA = Utilities.AdjustOffset(corridorState, dOffsetToTargetHA)
                    If ((vSide = Utilities.Right And dOffsetToTargetHA > oOrigin.Offset) Or (vSide = Utilities.Left And dOffsetToTargetHA < oOrigin.Offset)) Then
                        Dim dBasinWidth As Double
                        dBasinWidth = Abs(dOffsetToTargetHA - oOrigin.Offset) - vForeSlopeWidth - vBasinDepth / vBasinSlope
                        If dBasinWidth > 0 Then
                            vBasinWidth = dBasinWidth
                        Else
                            ' if given alignment is in bad position, report warning information.
                            Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "BasinWidthAlignment", "DaylightBasin2")
                        End If
                    Else
                        ' if given alignment is in bad position, report warning information.
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "BasinWidthAlignment", "DaylightBasin2")
                    End If
                End If
            Catch
            End Try

            '---------------------------------------------------------
            ' try to determine Berm elevation
            ' try to compute the distance from the current station on the baseline
            ' (with zero-offset) to that on the BermHeightProfile
            If Not bNumericBermElevation Then
                Try
                    dBermElevation = oBermTargetProfile.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    Dim dTempHeight As Double
                    dTempHeight = vForeSlopeWidth * vForeSlopeSlope + vBasinDepth - (oOrigin.Elevation - dBermElevation)
                    If dTempHeight > 0 Then
                        dBermHeight = dTempHeight
                    Else
                        ' if given profile is in bad position, report warning information.
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "BermHeightProfile", "DaylightBasin2")
                    End If
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "BermHeightProfile", "DaylightBasin2")
                End Try
            Else
                'just keep it
                dBermHeight = vBasinDepth
            End If

            ' try to determine Berm width
            Try
                oBermTargetAlignment = oParamsOffsetTarget.Value("BermWidthAlignment")
                'get offset to oBermTargetAlignment
                If (Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oBermTargetAlignment, Utilities.GetSide(vSide), dOffsetToTargetHA, dXOnTarget, dYOnTarget)) Then
                    'dOffsetToTargetHA = Utilities.AdjustOffset(corridorState, dOffsetToTargetHA)
                    If ((vSide = Utilities.Right And dOffsetToTargetHA > oOrigin.Offset) Or (vSide = Utilities.Left And dOffsetToTargetHA < oOrigin.Offset)) Then
                        Dim dBermWidth As Double
                        dBermWidth = Abs(dOffsetToTargetHA - oOrigin.Offset) - vForeSlopeWidth - vBasinDepth / vBasinSlope - dBermHeight / vBasinSlope - vBasinWidth
                        If dBermWidth > 0 Then
                            vBermWidth = dBermWidth
                        Else
                            ' if given alignment is in bad position, report warning information.
                            Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "BermWidthAlignment", "DaylightBasin2")
                        End If
                    Else
                        ' if given alignment is in bad position, report warning information.
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "BermWidthAlignment", "DaylightBasin2")
                    End If
                End If
            Catch
            End Try



            With oBermCutTestPoint
                .Station = oOrigin.Station
                '.Offset = dFlip * (vForeSlopeWidth + 2 * vBasinDepth / vBasinSlope + vBasinWidth)
                .Offset = dFlip * (vForeSlopeWidth + vBasinDepth / vBasinSlope + dBermHeight / vBasinSlope + vBasinWidth)
                '.Elevation = 0 - vForeSlopeWidth * vForeSlopeSlope
                .Elevation = 0 - vForeSlopeWidth * vForeSlopeSlope - vBasinDepth + dBermHeight
            End With

            '---------------------------------------------------------
            ' Determine if in cut or fill situation
            eFilOrCut = Utilities.FillOrCut.UndefinedSituation

            oBermCutTestPoint.Station = oOrigin.Station
            oBermCutTestPoint.Offset = oBermCutTestPoint.Offset + oOrigin.Offset
            oBermCutTestPoint.Elevation = oBermCutTestPoint.Elevation + oOrigin.Elevation

            If corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oBermCutTestPoint) Then
                eFilOrCut = Utilities.FillOrCut.FillSituation
            Else
                eFilOrCut = Utilities.FillOrCut.CutSituation
            End If

            oBermCutTestPoint.Station = oOrigin.Station
            oBermCutTestPoint.Offset = oBermCutTestPoint.Offset - oOrigin.Offset
            oBermCutTestPoint.Elevation = oBermCutTestPoint.Elevation - oOrigin.Elevation
        Else
            '------------------------------------------------------
            ' in layout mode
            With oBermCutTestPoint
                .Station = oOrigin.Station
                .Offset = dFlip * (vForeSlopeWidth + 2 * vBasinDepth / vBasinSlope + vBasinWidth)
                .Elevation = 0 - vForeSlopeWidth * vForeSlopeSlope
            End With
        End If

        'On Error GoTo ErrorHandler
        '---------------------------------------------------------
        ' Create the points and links
        Dim oLinkPointArray(1) As Point
        Dim oPointArray(0 To 8) As Point
        Dim oLinkArray(0 To 6) As Link

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oShapes As ShapeCollection
        oShapes = corridorState.Shapes

        Dim dHorzArray(0 To 8) As Double
        Dim dVertArray(0 To 8) As Double


        'from 1 to 7 corresponding to P1 to P7
        dHorzArray(1) = 0
        dVertArray(1) = 0
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        ' For not Layout, we should consider whether omit berm or not
        If bLayout Or eFilOrCut = Utilities.FillOrCut.CutSituation Or (eFilOrCut = Utilities.FillOrCut.FillSituation And vOmitBerm = 0) Then

            dHorzArray(2) = dFlip * vForeSlopeWidth
            dVertArray(2) = 0 - vForeSlopeWidth * vForeSlopeSlope

            dHorzArray(3) = dHorzArray(2) + dFlip * vBasinDepth / vBasinSlope
            dVertArray(3) = dVertArray(2) - vBasinDepth

            dHorzArray(4) = dHorzArray(3) + dFlip * vBasinWidth
            dVertArray(4) = dVertArray(3)

            'dHorzArray(5) = dHorzArray(4) + dFlip * vBasinDepth / vBasinSlope
            'dVertArray(5) = dVertArray(2)
            dHorzArray(5) = dHorzArray(4) + dFlip * dBermHeight / vBasinSlope
            dVertArray(5) = 0 - vForeSlopeWidth * vForeSlopeSlope - vBasinDepth + dBermHeight

            oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
            oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
            oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
            oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")

            ' bottom of basin (Ditch_In, Ditch_Out)
            oPointArray(3).Codes.TryAdd(Codes.DitchIn.Code)
            oPointArray(4).Codes.TryAdd(Codes.DitchOut.Code)

            If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                oPointArray(5).Codes.TryAdd(Codes.HingeCut.Code)
                oPointArray(5).Codes.TryAdd(Codes.Hinge.Code)
            Else
            End If

            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(2)
            oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(0).Codes.TryAdd(Codes.Top.Code)
            oLinkArray(0).Codes.TryAdd(Codes.Slope_Link.Code)

            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(3)
            oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(1).Codes.TryAdd(Codes.Top.Code)
            oLinkArray(1).Codes.TryAdd(Codes.Slope_Link.Code)

            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(4)
            oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(2).Codes.TryAdd(Codes.Top.Code)
            'oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(2).Codes.TryAdd(Codes.Ditch.Code)

            oLinkPointArray(0) = oPointArray(4)
            oLinkPointArray(1) = oPointArray(5)
            oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkArray(3).Codes.TryAdd(Codes.Top.Code)
            oLinkArray(3).Codes.TryAdd(Codes.Slope_Link.Code)

        End If

        Dim dMaterialThick As Double
        Dim strMaterialName As String = Nothing
        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point
        Dim oShapeLinkArray(0 To 3) As Link
        If (Not (eFilOrCut = Utilities.FillOrCut.FillSituation And vOmitBerm = Utilities.ITrue)) Then
            If vPlaceMaterial = 0 And Not bLayout Then 'all links need to be set material
                If Math.Abs(vForeSlopeSlope) + 0.000001 > vSlopeLimit1 Then
                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vForeSlopeSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness1
                    End If
                    strMaterialName = vMaterialName1
                ElseIf Math.Abs(vForeSlopeSlope) + 0.000001 > vSlopeLimit2 Then
                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vForeSlopeSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness2
                    End If
                    strMaterialName = vMaterialName2
                ElseIf Math.Abs(vForeSlopeSlope) + 0.000001 > vSlopeLimit3 Then
                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vForeSlopeSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness3
                    End If
                    strMaterialName = vMaterialName3
                Else
                    dMaterialThick = -1.0#
                End If
                If dMaterialThick > 0.0# Then
                    oMaterialPt1 = corridorPoints.Add(oPointArray(1).Offset, oPointArray(1).Elevation - dMaterialThick, "")
                    oMaterialPt2 = corridorPoints.Add(oPointArray(2).Offset, oPointArray(2).Elevation - dMaterialThick, "")
                    oShapeLinkArray(0) = oLinkArray(0)
                    oLinkPointArray(0) = oPointArray(2)
                    oLinkPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oMaterialPt2
                    oLinkPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                    oLinkPointArray(0) = oMaterialPt1
                    oLinkPointArray(1) = oPointArray(1)
                    oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oShapes.Add(oShapeLinkArray, strMaterialName)
                Else
                    oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
                End If
                'Add material for link2 according to spec
                If vMaterialThickness4 > 0.0# Then
                    oMaterialPt1 = corridorPoints.Add(oPointArray(3).Offset, oPointArray(3).Elevation - vMaterialThickness4, "")
                    oMaterialPt2 = corridorPoints.Add(oPointArray(4).Offset, oPointArray(4).Elevation - vMaterialThickness4, "")
                    oShapeLinkArray(0) = oLinkArray(2)
                    oLinkPointArray(0) = oPointArray(4)
                    oLinkPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oMaterialPt2
                    oLinkPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                    oLinkPointArray(0) = oMaterialPt1
                    oLinkPointArray(1) = oPointArray(3)
                    oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oShapes.Add(oShapeLinkArray, vMaterialName4)
                Else
                    oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
                End If

                If Math.Abs(vBasinSlope) > vSlopeLimit1 Then
                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vBasinSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness1
                    End If
                    strMaterialName = vMaterialName1
                ElseIf Math.Abs(vBasinSlope) > vSlopeLimit2 Then
                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vBasinSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness2
                    End If
                    strMaterialName = vMaterialName2
                ElseIf Math.Abs(vBasinSlope) > vSlopeLimit3 Then
                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vBasinSlope))
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness3
                    End If
                    strMaterialName = vMaterialName3
                Else
                    dMaterialThick = -1.0#
                End If
                If dMaterialThick > 0.0# And vBasinDepth > 0 Then
                    oMaterialPt1 = corridorPoints.Add(oPointArray(2).Offset, oPointArray(2).Elevation - dMaterialThick, "")
                    oMaterialPt2 = corridorPoints.Add(oPointArray(3).Offset, oPointArray(3).Elevation - dMaterialThick, "")
                    oShapeLinkArray(0) = oLinkArray(1)
                    oLinkPointArray(0) = oPointArray(3)
                    oLinkPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oMaterialPt2
                    oLinkPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                    oLinkPointArray(0) = oMaterialPt1
                    oLinkPointArray(1) = oPointArray(2)
                    oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oShapes.Add(oShapeLinkArray, strMaterialName)

                    oMaterialPt1 = corridorPoints.Add(oPointArray(4).Offset, oPointArray(4).Elevation - dMaterialThick, "")
                    oMaterialPt2 = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation - dMaterialThick, "")
                    oShapeLinkArray(0) = oLinkArray(3)
                    oLinkPointArray(0) = oPointArray(5)
                    oLinkPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oMaterialPt2
                    oLinkPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                    oLinkPointArray(0) = oMaterialPt1
                    oLinkPointArray(1) = oPointArray(4)
                    oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oShapes.Add(oShapeLinkArray, strMaterialName)
                Else
                    oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                    oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
                End If
            Else
                oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
            End If
        End If
        'Modify the type of tesselatedPts from Point to IPoint for defect 997863
        Dim tesselatedPts() As IPoint
        ReDim tesselatedPts(vRoundingTesselation + 2)
        Dim nIndex As Integer
        Dim dTangentLength1 As Double
        Dim dblOffset As Double
        Dim dblHeightDifference As Double
        Dim oLink As Link
        Dim oAnotherPoint(1) As Point
        Dim oSampleBeginPoint As New PointInMem
        Dim oSampleEndPoint As New PointInMem
        Dim dEndSampleElevation As Double
        Dim arrSampledSectionLinks As SampledSectionLinkCollection
        Dim oSampledSectionLink As SampledSectionLink
        Dim dSlope2 As Double
        Dim dTangentLength2 As Double
        Dim bSuccedd As Boolean

        If Not bLayout Then
            If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                ' check whether to omit the daylight link
                If vOmitDaylightLink = Utilities.IFalse Then
                    oBermCutTestPoint.Station = oOrigin.Station
                    oBermCutTestPoint.Offset = oBermCutTestPoint.Offset + oOrigin.Offset
                    oBermCutTestPoint.Elevation = oBermCutTestPoint.Elevation + oOrigin.Elevation


                    'On Error Resume Next
                    Try
                        oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oBermCutTestPoint, Not (vSide = Utilities.Left), vCutSlope)
                    Catch
                        oIntersectionPointWithSurface = Nothing
                    End Try
                    'On Error GoTo ErrorHandler

                    If Not oIntersectionPointWithSurface Is Nothing Then
                        If vRoundingOption = Utilities.RoundingOption.NoneType Then
                            oPointArray(7) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                            oPointArray(7).Codes.TryAdd(Codes.Daylight.Code)
                            oPointArray(7).Codes.TryAdd(Codes.DaylightCut.Code)
                            oLinkPointArray(0) = oPointArray(5)
                            oLinkPointArray(1) = oPointArray(7)
                            oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
                            oLinkArray(4).Codes.TryAdd(Codes.Top.Code)
                            oLinkArray(4).Codes.TryAdd(Codes.Daylight.Code) 'Daylight
                            oLinkArray(4).Codes.TryAdd(Codes.DaylightCut.Code) 'Daylight_Cut

                            If vPlaceMaterial = 0 Then 'all links need to be set material
                                If Math.Abs(vCutSlope) + 0.000001 > vSlopeLimit1 Then
                                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vCutSlope))
                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                        dMaterialThick = vMaterialThickness1
                                    End If
                                    strMaterialName = vMaterialName1
                                ElseIf Math.Abs(vCutSlope) + 0.000001 > vSlopeLimit2 Then
                                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vCutSlope))
                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                        dMaterialThick = vMaterialThickness2
                                    End If
                                    strMaterialName = vMaterialName2
                                ElseIf Math.Abs(vCutSlope) + 0.000001 > vSlopeLimit3 Then
                                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vCutSlope))
                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                        dMaterialThick = vMaterialThickness3
                                    End If
                                    strMaterialName = vMaterialName3
                                Else
                                    dMaterialThick = -1.0#
                                End If
                                If dMaterialThick > 0.0# Then
                                    oMaterialPt1 = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation - dMaterialThick, "")
                                    oMaterialPt2 = corridorPoints.Add(oPointArray(7).Offset, oPointArray(7).Elevation - dMaterialThick, "")
                                    oShapeLinkArray(0) = oLinkArray(4)
                                    oLinkPointArray(0) = oPointArray(7)
                                    oLinkPointArray(1) = oMaterialPt2
                                    oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                    oLinkPointArray(0) = oMaterialPt2
                                    oLinkPointArray(1) = oMaterialPt1
                                    oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                    oLinkPointArray(0) = oMaterialPt1
                                    oLinkPointArray(1) = oPointArray(5)
                                    oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                    oShapes.Add(oShapeLinkArray, strMaterialName)
                                Else
                                    oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                                End If
                            Else
                                oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                            End If
                        Else
                            oPointArray(7) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                            oPointArray(7).Codes.TryAdd("Before_Rounding")

                            'calculate dSlope2 and dTangentLength2 which is on the ground

                            oSampleBeginPoint.Offset = oIntersectionPointWithSurface.Offset
                            oSampleBeginPoint.Elevation = oIntersectionPointWithSurface.Elevation
                            oSampleBeginPoint.Station = corridorState.CurrentStation

                            oSampleEndPoint.Station = oSampleBeginPoint.Station
                            If Not (vSide = Utilities.Left) Then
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

                            dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Math.Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                            dTangentLength2 = Math.Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Math.Abs(Math.Cos(Math.Atan(dSlope2)))

                            'begin rounding
                            dTangentLength1 = Math.Abs(oPointArray(7).Offset - oPointArray(5).Offset) * Math.Abs(Math.Cos(Math.Atan(vCutSlope)))
                            bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, CDbl(vCutSlope), dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                            CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, Not (vSide = Utilities.Left), tesselatedPts)
                            If bSuccedd = False Then
                                Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightBasin2")
                                Exit Sub
                            Else
                                For nIndex = 0 To vRoundingTesselation + 1
                                    dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                    dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                    If nIndex < vRoundingTesselation + 1 Then
                                        tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                    Else
                                        tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, Codes.Daylight.Code)
                                        tesselatedPts(nIndex).Codes.TryAdd(Codes.DaylightCut.Code)
                                    End If
                                    If nIndex = 0 Then
                                        oLinkPointArray(0) = oPointArray(5)
                                        oLinkPointArray(1) = tesselatedPts(0)
                                    Else
                                        oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                        oLinkPointArray(1) = tesselatedPts(nIndex)
                                    End If

                                    oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                                    oLink.Codes.TryAdd(Codes.Daylight.Code)
                                    oLink.Codes.TryAdd(Codes.DaylightCut.Code)
                                    If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                                        If Math.Abs(vCutSlope) + 0.000001 > vSlopeLimit1 Then
                                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vCutSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness1
                                            End If
                                            strMaterialName = vMaterialName1
                                        ElseIf Math.Abs(vCutSlope) + 0.000001 > vSlopeLimit2 Then
                                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vCutSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness2
                                            End If
                                            strMaterialName = vMaterialName2
                                        ElseIf Math.Abs(vCutSlope) + 0.000001 > vSlopeLimit3 Then
                                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vCutSlope))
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
                                            oAnotherPoint(0) = oLinkPointArray(1)
                                            oAnotherPoint(1) = oMaterialPt2
                                            oShapeLinkArray(1) = oCorridorLinks.Add(oAnotherPoint, "")
                                            oAnotherPoint(0) = oMaterialPt2
                                            oAnotherPoint(1) = oMaterialPt1
                                            oShapeLinkArray(2) = oCorridorLinks.Add(oAnotherPoint, Codes.Datum.Code)
                                            oAnotherPoint(0) = oMaterialPt1
                                            oAnotherPoint(1) = oLinkPointArray(0)
                                            oShapeLinkArray(3) = oCorridorLinks.Add(oAnotherPoint, "")
                                            oShapes.Add(oShapeLinkArray, strMaterialName)
                                        Else
                                            oLink.Codes.TryAdd(Codes.Datum.Code)
                                        End If
                                    Else
                                        oLink.Codes.TryAdd(Codes.Datum.Code)
                                    End If

                                Next nIndex
                            End If
                        End If
                    Else
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBasin2")
                        Exit Sub
                    End If
                Else
                    'Even in omit daylight case, we should add the points to Corridor Points collection
                    oPointArray(7) = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation, "")
                    oPointArray(7).Codes.TryAdd(Codes.Daylight.Code)
                    oPointArray(7).Codes.TryAdd(Codes.DaylightCut.Code)
                End If
            ElseIf eFilOrCut = Utilities.FillOrCut.FillSituation Then

                If vOmitBerm = Utilities.IFalse Then
                    oBermCutTestPoint.Station = oOrigin.Station
                    oBermCutTestPoint.Offset = oBermCutTestPoint.Offset + oOrigin.Offset
                    oBermCutTestPoint.Elevation = oBermCutTestPoint.Elevation + oOrigin.Elevation

                    'safe to add the entire berm and fill
                    oEndBermPoint.Offset = oBermCutTestPoint.Offset + dFlip * vBermWidth
                    oEndBermPoint.Elevation = oBermCutTestPoint.Elevation
                    oEndBermPoint.Station = oBermCutTestPoint.Station

                    'check whether P6 is above surface
                    If Not corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oEndBermPoint) Then
                        ' if not above surface, get the intersect point as the end point
                        'According to the spec, the last link should also be consider as daylight link
                        'So we also need to check whether to omit it
                        If vOmitDaylightLink = Utilities.IFalse Then
                            'On Error Resume Next
                            Try
                                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oBermCutTestPoint, Not (vSide = Utilities.Left), 0)
                            Catch
                                oIntersectionPointWithSurface = Nothing
                            End Try
                            'On Error GoTo ErrorHandler

                            If Not oIntersectionPointWithSurface Is Nothing Then
                                oPointArray(7) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                                oPointArray(7).Codes.TryAdd(Codes.Daylight.Code)
                                oPointArray(7).Codes.TryAdd(Codes.DaylightFill.Code)
                                'oPointArray(5).Codes.TryAdd(Codes.HingeFill.Code)
                                'oPointArray(5).Codes.TryAdd(Codes.Hinge.Code)
                                oLinkPointArray(0) = oPointArray(5)
                                oLinkPointArray(1) = oPointArray(7)
                                oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
                                oLinkArray(4).Codes.TryAdd(Codes.Top.Code)
                                'oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                                oLinkArray(4).Codes.TryAdd(Codes.Daylight.Code) 'Daylight
                                oLinkArray(4).Codes.TryAdd(Codes.DaylightFill.Code) 'Daylight_Fill
                                'According to spec, in this case, the link is also considered as daylight link
                                If ((vMaterialThickness4 > 0.0) And ((vPlaceMaterial = 0) Or (vPlaceMaterial = 1))) Then
                                    oMaterialPt1 = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation - vMaterialThickness4, "")
                                    oMaterialPt2 = corridorPoints.Add(oPointArray(7).Offset, oPointArray(7).Elevation - vMaterialThickness4, "")
                                    oShapeLinkArray(0) = oLinkArray(4)
                                    oLinkPointArray(0) = oPointArray(7)
                                    oLinkPointArray(1) = oMaterialPt2
                                    oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                    oLinkPointArray(0) = oMaterialPt2
                                    oLinkPointArray(1) = oMaterialPt1
                                    oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                    oLinkPointArray(0) = oMaterialPt1
                                    oLinkPointArray(1) = oPointArray(5)
                                    oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                    oShapes.Add(oShapeLinkArray, vMaterialName4)
                                Else
                                    oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                                End If
                            Else
                                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBasin2")
                                Exit Sub
                            End If
                        Else
                            'Even in omit daylight case, we should add the points to Corridor Points collection
                            oPointArray(7) = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation, "")
                            oPointArray(7).Codes.TryAdd(Codes.Daylight.Code)
                            oPointArray(7).Codes.TryAdd(Codes.DaylightFill.Code)
                        End If
                    Else
                        'P6 is above surface, draw a berm link and an end link
                        dHorzArray(6) = dHorzArray(5) + dFlip * vBermWidth
                        dVertArray(6) = dVertArray(5)
                        oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")
                        oPointArray(6).Codes.TryAdd(Codes.HingeFill.Code)
                        oPointArray(6).Codes.TryAdd(Codes.Hinge.Code)
                        oLinkPointArray(0) = oPointArray(5)
                        oLinkPointArray(1) = oPointArray(6)
                        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
                        oLinkArray(4).Codes.TryAdd(Codes.Top.Code)
                        'oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                        oLinkArray(4).Codes.TryAdd(Codes.Bench.Code)
                        If ((vMaterialThickness4 > 0.0) And (vPlaceMaterial = 0)) Then
                            oMaterialPt1 = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation - vMaterialThickness4, "")
                            oMaterialPt2 = corridorPoints.Add(oPointArray(6).Offset, oPointArray(6).Elevation - vMaterialThickness4, "")
                            oShapeLinkArray(0) = oLinkArray(4)
                            oLinkPointArray(0) = oPointArray(6)
                            oLinkPointArray(1) = oMaterialPt2
                            oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                            oLinkPointArray(0) = oMaterialPt2
                            oLinkPointArray(1) = oMaterialPt1
                            oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                            oLinkPointArray(0) = oMaterialPt1
                            oLinkPointArray(1) = oPointArray(5)
                            oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                            oShapes.Add(oShapeLinkArray, vMaterialName4)
                        Else
                            oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                        End If

                        ' check whether to omit the daylight link
                        If vOmitDaylightLink = Utilities.IFalse Then
                            'On Error Resume Next
                            Try
                                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oEndBermPoint, Not (vSide = Utilities.Left), -vFillSlope)
                            Catch
                                oIntersectionPointWithSurface = Nothing
                            End Try
                            'On Error GoTo ErrorHandler

                            If Not oIntersectionPointWithSurface Is Nothing Then 'then we can close with the fill slope
                                If vRoundingOption = Utilities.RoundingOption.NoneType Then
                                    dHorzArray(7) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                                    dVertArray(7) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                                    oPointArray(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
                                    oPointArray(7).Codes.TryAdd(Codes.Daylight.Code)
                                    oPointArray(7).Codes.TryAdd(Codes.DaylightFill.Code)
                                    oLinkPointArray(0) = oPointArray(6)
                                    oLinkPointArray(1) = oPointArray(7)
                                    oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")
                                    oLinkArray(5).Codes.TryAdd(Codes.Top.Code)
                                    oLinkArray(5).Codes.TryAdd(Codes.Daylight.Code) 'Daylight
                                    oLinkArray(5).Codes.TryAdd(Codes.DaylightFill.Code) 'Daylight_Fill

                                    If vPlaceMaterial <> 3 Then 'all links need to be set material
                                        If Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit1 Then
                                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vFillSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness1
                                            End If
                                            strMaterialName = vMaterialName1
                                        ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit2 Then
                                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vFillSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness2
                                            End If
                                            strMaterialName = vMaterialName2
                                        ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit3 Then
                                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vFillSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness3
                                            End If
                                            strMaterialName = vMaterialName3
                                        Else
                                            dMaterialThick = -1.0#
                                        End If
                                        If dMaterialThick > 0.0# Then
                                            oMaterialPt1 = corridorPoints.Add(oPointArray(6).Offset, oPointArray(6).Elevation - dMaterialThick, "")
                                            oMaterialPt2 = corridorPoints.Add(oPointArray(7).Offset, oPointArray(7).Elevation - dMaterialThick, "")
                                            oShapeLinkArray(0) = oLinkArray(5)
                                            oLinkPointArray(0) = oPointArray(7)
                                            oLinkPointArray(1) = oMaterialPt2
                                            oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                            oLinkPointArray(0) = oMaterialPt2
                                            oLinkPointArray(1) = oMaterialPt1
                                            oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                            oLinkPointArray(0) = oMaterialPt1
                                            oLinkPointArray(1) = oPointArray(6)
                                            oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                            oShapes.Add(oShapeLinkArray, strMaterialName)
                                        Else
                                            oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
                                        End If
                                    Else
                                        oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
                                    End If
                                Else
                                    oPointArray(7) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                                    oPointArray(7).Codes.TryAdd("Before_Rounding")

                                    'calculate dSlope2 and dTangentLength2 which is on the ground
                                    oSampleBeginPoint.Offset = oIntersectionPointWithSurface.Offset
                                    oSampleBeginPoint.Elevation = oIntersectionPointWithSurface.Elevation
                                    oSampleBeginPoint.Station = corridorState.CurrentStation

                                    oSampleEndPoint.Station = oSampleBeginPoint.Station
                                    If Not (vSide = Utilities.Left) Then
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

                                    dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Math.Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                                    dTangentLength2 = Math.Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Math.Abs(Math.Cos(Math.Atan(dSlope2)))

                                    'begin rounding
                                    dTangentLength1 = Math.Abs(oPointArray(7).Offset - oPointArray(5).Offset) * Math.Abs(Math.Cos(Math.Atan(vCutSlope)))
                                    bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, -1.0# * CDbl(vFillSlope), dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                                    CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, Not (vSide = Utilities.Left), tesselatedPts)
                                    If bSuccedd = False Then
                                        Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightBasin2")
                                        Exit Sub
                                    Else
                                        For nIndex = 0 To vRoundingTesselation + 1
                                            dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                            dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                            If nIndex < vRoundingTesselation + 1 Then
                                                tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                            Else
                                                tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, Codes.Daylight.Code)
                                                tesselatedPts(nIndex).Codes.TryAdd(Codes.DaylightFill.Code)
                                            End If
                                            If nIndex = 0 Then
                                                oLinkPointArray(0) = oPointArray(6)
                                                oLinkPointArray(1) = tesselatedPts(0)
                                            Else
                                                oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                                oLinkPointArray(1) = tesselatedPts(nIndex)
                                            End If
                                            oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                                            oLink.Codes.TryAdd(Codes.Daylight.Code)
                                            oLink.Codes.TryAdd(Codes.DaylightFill.Code)
                                            If vPlaceMaterial <> 3 Then
                                                If Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit1 Then
                                                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vFillSlope))
                                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                        dMaterialThick = vMaterialThickness1
                                                    End If
                                                    strMaterialName = vMaterialName1
                                                ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit2 Then
                                                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vFillSlope))
                                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                        dMaterialThick = vMaterialThickness2
                                                    End If
                                                    strMaterialName = vMaterialName2
                                                ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit3 Then
                                                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vFillSlope))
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
                                                    oAnotherPoint(0) = oLinkPointArray(1)
                                                    oAnotherPoint(1) = oMaterialPt2
                                                    oShapeLinkArray(1) = oCorridorLinks.Add(oAnotherPoint, "")
                                                    oAnotherPoint(0) = oMaterialPt2
                                                    oAnotherPoint(1) = oMaterialPt1
                                                    oShapeLinkArray(2) = oCorridorLinks.Add(oAnotherPoint, Codes.Datum.Code)
                                                    oAnotherPoint(0) = oMaterialPt1
                                                    oAnotherPoint(1) = oLinkPointArray(0)
                                                    oShapeLinkArray(3) = oCorridorLinks.Add(oAnotherPoint, "")
                                                    oShapes.Add(oShapeLinkArray, strMaterialName)
                                                Else
                                                    oLink.Codes.TryAdd(Codes.Datum.Code)
                                                End If
                                            Else
                                                oLink.Codes.TryAdd(Codes.Datum.Code)
                                            End If

                                        Next nIndex
                                    End If
                                End If
                            Else
                                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBasin2")
                                Exit Sub
                            End If
                        Else
                            'Even in omit daylight case, we should add the points to Corridor Points collection
                            oPointArray(7) = corridorPoints.Add(oPointArray(6).Offset, oPointArray(6).Elevation, "")
                            oPointArray(7).Codes.TryAdd(Codes.Daylight.Code)
                            oPointArray(7).Codes.TryAdd(Codes.DaylightFill.Code)

                        End If 'If vOmitDaylightLink = Utilities.IFalse
                    End If
                    'End If 'If Not corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oEndBermPoint)

                Else ' If OmitBerm=Utilities.IFalse, then the Clear Zone will be added
                    'If Berm is omitted, then the Clear Zone will be added
                    'Check whether P6 is above target surface
                    Dim oClearZoneEndPoint As New PointInMem
                    oClearZoneEndPoint.Offset = oOrigin.Offset + dFlip * vClearZoneWidth
                    oClearZoneEndPoint.Elevation = oOrigin.Elevation - vClearZoneWidth * vClearZoneSlope
                    oClearZoneEndPoint.Station = oOrigin.Station
                    'oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                    '----------------------------------
                    If Not corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oClearZoneEndPoint) Then
                        ' if not above surface, get the intersect point as the end point
                        ' According to spec, the last link should also be considered as daylight link,so we also need to check whether to omit it
                        If vOmitDaylightLink = Utilities.IFalse Then
                            'On Error Resume Next
                            Try
                                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), -vClearZoneSlope)
                            Catch
                                oIntersectionPointWithSurface = Nothing
                            End Try
                            'On Error GoTo ErrorHandler

                            If Not oIntersectionPointWithSurface Is Nothing Then
                                If vRoundingOption = Utilities.RoundingOption.NoneType Then
                                    oPointArray(7) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                                    oPointArray(7).Codes.TryAdd(Codes.Daylight.Code)
                                    oPointArray(7).Codes.TryAdd(Codes.DaylightFill.Code)
                                    oLinkPointArray(0) = oPointArray(1)
                                    oLinkPointArray(1) = oPointArray(7)
                                    oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                    oLinkArray(1).Codes.TryAdd(Codes.Top.Code)
                                    'according to spec, daylight and daylightFill codes should be added
                                    oLinkArray(1).Codes.TryAdd(Codes.Daylight.Code)
                                    oLinkArray(1).Codes.TryAdd(Codes.DaylightFill.Code)
                                    If vPlaceMaterial <> 3 Then
                                        If Math.Abs(vClearZoneSlope) + 0.000001 > vSlopeLimit1 Then
                                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vClearZoneSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness1
                                            End If
                                            strMaterialName = vMaterialName1
                                        ElseIf Math.Abs(vClearZoneSlope) + 0.000001 > vSlopeLimit2 Then
                                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vClearZoneSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness2
                                            End If
                                            strMaterialName = vMaterialName2
                                        ElseIf Math.Abs(vClearZoneSlope) + 0.000001 > vSlopeLimit3 Then
                                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vClearZoneSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness3
                                            End If
                                            strMaterialName = vMaterialName3
                                        Else
                                            dMaterialThick = -1.0#
                                        End If
                                        If dMaterialThick > 0.0# Then
                                            oMaterialPt1 = corridorPoints.Add(oPointArray(1).Offset, oPointArray(1).Elevation - dMaterialThick, "")
                                            oMaterialPt2 = corridorPoints.Add(oPointArray(7).Offset, oPointArray(7).Elevation - dMaterialThick, "")
                                            oShapeLinkArray(0) = oLinkArray(1)
                                            oLinkPointArray(0) = oPointArray(7)
                                            oLinkPointArray(1) = oMaterialPt2
                                            oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                            oLinkPointArray(0) = oMaterialPt2
                                            oLinkPointArray(1) = oMaterialPt1
                                            oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                            oLinkPointArray(0) = oMaterialPt1
                                            oLinkPointArray(1) = oPointArray(1)
                                            oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                            oShapes.Add(oShapeLinkArray, strMaterialName)
                                        Else
                                            oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                                        End If
                                    Else
                                        oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                                    End If
                                Else 'If vRoundingOption = Utilities.RoundingOption.NoneType
                                    oPointArray(7) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                                    oPointArray(7).Codes.TryAdd("Before_Rounding")

                                    'calculate dSlope2 and dTangentLength2 which is on the ground
                                    oSampleBeginPoint.Offset = oIntersectionPointWithSurface.Offset
                                    oSampleBeginPoint.Elevation = oIntersectionPointWithSurface.Elevation
                                    oSampleBeginPoint.Station = corridorState.CurrentStation

                                    oSampleEndPoint.Station = oSampleBeginPoint.Station
                                    If Not (vSide = Utilities.Left) Then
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

                                    dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Math.Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                                    dTangentLength2 = Math.Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Math.Abs(Math.Cos(Math.Atan(dSlope2)))

                                    'begin rounding
                                    dTangentLength1 = Math.Abs(oPointArray(7).Offset - oPointArray(1).Offset) * Math.Abs(Math.Cos(Math.Atan(vCutSlope)))
                                    bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, -1.0# * CDbl(vFillSlope), dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                                    CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, Not (vSide = Utilities.Left), tesselatedPts)
                                    If bSuccedd = False Then
                                        Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightBasin2")
                                        Exit Sub
                                    Else
                                        For nIndex = 0 To vRoundingTesselation + 1
                                            dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                            dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                            If nIndex < vRoundingTesselation + 1 Then
                                                tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                            Else
                                                tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, Codes.Daylight.Code)
                                                tesselatedPts(nIndex).Codes.TryAdd(Codes.DaylightFill.Code)
                                            End If
                                            If nIndex = 0 Then
                                                oLinkPointArray(0) = oPointArray(1)
                                                oLinkPointArray(1) = tesselatedPts(0)
                                            Else
                                                oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                                oLinkPointArray(1) = tesselatedPts(nIndex)
                                            End If
                                            oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                                            oLink.Codes.TryAdd(Codes.Daylight.Code)
                                            oLink.Codes.TryAdd(Codes.DaylightFill.Code)
                                            If vPlaceMaterial <> 3 Then
                                                If Math.Abs(vClearZoneSlope) + 0.000001 > vSlopeLimit1 Then
                                                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vClearZoneSlope))
                                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                        dMaterialThick = vMaterialThickness1
                                                    End If
                                                    strMaterialName = vMaterialName1
                                                ElseIf Math.Abs(vClearZoneSlope) + 0.000001 > vSlopeLimit2 Then
                                                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vClearZoneSlope))
                                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                        dMaterialThick = vMaterialThickness2
                                                    End If
                                                    strMaterialName = vMaterialName2
                                                ElseIf Math.Abs(vClearZoneSlope) + 0.000001 > vSlopeLimit3 Then
                                                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vClearZoneSlope))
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
                                                    oAnotherPoint(0) = oLinkPointArray(1)
                                                    oAnotherPoint(1) = oMaterialPt2
                                                    oShapeLinkArray(1) = oCorridorLinks.Add(oAnotherPoint, "")
                                                    oAnotherPoint(0) = oMaterialPt2
                                                    oAnotherPoint(1) = oMaterialPt1
                                                    oShapeLinkArray(2) = oCorridorLinks.Add(oAnotherPoint, Codes.Datum.Code)
                                                    oAnotherPoint(0) = oMaterialPt1
                                                    oAnotherPoint(1) = oLinkPointArray(0)
                                                    oShapeLinkArray(3) = oCorridorLinks.Add(oAnotherPoint, "")
                                                    oShapes.Add(oShapeLinkArray, strMaterialName)
                                                Else
                                                    oLink.Codes.TryAdd(Codes.Datum.Code)
                                                End If
                                            Else
                                                oLink.Codes.TryAdd(Codes.Datum.Code)
                                            End If
                                        Next nIndex
                                    End If
                                End If
                            Else
                                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBasin2")
                                Exit Sub
                            End If
                        End If
                    Else 'If Not corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oClearZoneEndPoint)
                        'P6 is above the surface
                        dHorzArray(6) = dFlip * vClearZoneWidth
                        dVertArray(6) = 0 - vClearZoneWidth * vClearZoneSlope
                        oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")
                        'DID 1046064
                        oPointArray(6).Codes.TryAdd(Codes.Hinge.Code)
                        oPointArray(6).Codes.TryAdd(Codes.HingeFill.Code)
                        oLinkPointArray(0) = oPointArray(1)
                        oLinkPointArray(1) = oPointArray(6)
                        oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                        oLinkArray(0).Codes.TryAdd(Codes.Top.Code)
                        oLinkArray(0).Codes.TryAdd(Codes.Daylight.Code)
                        oLinkArray(0).Codes.TryAdd(Codes.DaylightFill.Code)
                        If vPlaceMaterial <> 3 Then 'all links need to be set material
                            If Math.Abs(vClearZoneSlope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vClearZoneSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Math.Abs(vClearZoneSlope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vClearZoneSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Math.Abs(vClearZoneSlope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vClearZoneSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
                                oMaterialPt1 = corridorPoints.Add(oPointArray(1).Offset, oPointArray(1).Elevation - dMaterialThick, "")
                                oMaterialPt2 = corridorPoints.Add(oPointArray(6).Offset, oPointArray(6).Elevation - dMaterialThick, "")
                                oShapeLinkArray(0) = oLinkArray(0)
                                oLinkPointArray(0) = oPointArray(6)
                                oLinkPointArray(1) = oMaterialPt2
                                oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                oLinkPointArray(0) = oMaterialPt2
                                oLinkPointArray(1) = oMaterialPt1
                                oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                oLinkPointArray(0) = oMaterialPt1
                                oLinkPointArray(1) = oPointArray(1)
                                oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                oShapes.Add(oShapeLinkArray, strMaterialName)
                            Else
                                oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
                            End If
                        Else
                            oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
                        End If
                        'get the oIntersectionPoint with surface,P7
                        '-----------------------for P7
                        If vOmitDaylightLink = Utilities.IFalse Then
                            Try
                                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oClearZoneEndPoint, Not (vSide = Utilities.Left), -vFillSlope)
                            Catch
                                oIntersectionPointWithSurface = Nothing
                            End Try
                            If Not oIntersectionPointWithSurface Is Nothing Then 'then we can close with the fill slope
                                If vRoundingOption = Utilities.RoundingOption.NoneType Then
                                    dHorzArray(7) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                                    dVertArray(7) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                                    oPointArray(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
                                    oPointArray(7).Codes.TryAdd(Codes.Daylight.Code)
                                    oPointArray(7).Codes.TryAdd(Codes.DaylightFill.Code)
                                    oLinkPointArray(0) = oPointArray(6)
                                    oLinkPointArray(1) = oPointArray(7)
                                    oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                    oLinkArray(1).Codes.TryAdd(Codes.Top.Code)
                                    oLinkArray(1).Codes.TryAdd(Codes.Daylight.Code) 'Daylight
                                    oLinkArray(1).Codes.TryAdd(Codes.DaylightFill.Code) 'Daylight_Fill
                                    If vPlaceMaterial <> 3 Then 'all links need to be set material
                                        If Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit1 Then
                                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vFillSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness1
                                            End If
                                            strMaterialName = vMaterialName1
                                        ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit2 Then
                                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vFillSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness2
                                            End If
                                            strMaterialName = vMaterialName2
                                        ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit3 Then
                                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vFillSlope))
                                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                dMaterialThick = vMaterialThickness3
                                            End If
                                            strMaterialName = vMaterialName3
                                        Else
                                            dMaterialThick = -1.0#
                                        End If
                                        If dMaterialThick > 0.0# Then
                                            oMaterialPt1 = corridorPoints.Add(oPointArray(6).Offset, oPointArray(6).Elevation - dMaterialThick, "")
                                            oMaterialPt2 = corridorPoints.Add(oPointArray(7).Offset, oPointArray(7).Elevation - dMaterialThick, "")
                                            oShapeLinkArray(0) = oLinkArray(1)
                                            oLinkPointArray(0) = oPointArray(7)
                                            oLinkPointArray(1) = oMaterialPt2
                                            oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                                            oLinkPointArray(0) = oMaterialPt2
                                            oLinkPointArray(1) = oMaterialPt1
                                            oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
                                            oLinkPointArray(0) = oMaterialPt1
                                            oLinkPointArray(1) = oPointArray(6)
                                            oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                                            oShapes.Add(oShapeLinkArray, strMaterialName)
                                        Else
                                            oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                                        End If
                                    Else
                                        oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                                    End If
                                Else
                                    oPointArray(7) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                                    oPointArray(7).Codes.TryAdd("Before_Rounding")

                                    'calculate dSlope2 and dTangentLength2 which is on the ground
                                    oSampleBeginPoint.Offset = oIntersectionPointWithSurface.Offset
                                    oSampleBeginPoint.Elevation = oIntersectionPointWithSurface.Elevation
                                    oSampleBeginPoint.Station = corridorState.CurrentStation

                                    oSampleEndPoint.Station = oSampleBeginPoint.Station
                                    If Not (vSide = Utilities.Left) Then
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

                                    dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Math.Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                                    dTangentLength2 = Math.Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Math.Abs(Math.Cos(Math.Atan(dSlope2)))

                                    'begin rounding
                                    dTangentLength1 = Math.Abs(oPointArray(7).Offset - oPointArray(6).Offset) * Math.Abs(Math.Cos(Math.Atan(vCutSlope)))
                                    bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, -1.0# * CDbl(vFillSlope), dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                                    CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, Not (vSide = Utilities.Left), tesselatedPts)
                                    If bSuccedd = False Then
                                        Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightBasin2")
                                        Exit Sub
                                    Else
                                        For nIndex = 0 To vRoundingTesselation + 1
                                            dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                                            dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                                            If nIndex < vRoundingTesselation + 1 Then
                                                tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                                            Else
                                                tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, Codes.Daylight.Code)
                                                tesselatedPts(nIndex).Codes.TryAdd(Codes.DaylightFill.Code)
                                            End If
                                            If nIndex = 0 Then
                                                oLinkPointArray(0) = oPointArray(6)
                                                oLinkPointArray(1) = tesselatedPts(0)
                                            Else
                                                oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                                                oLinkPointArray(1) = tesselatedPts(nIndex)
                                            End If
                                            oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                                            oLink.Codes.TryAdd(Codes.Daylight.Code)
                                            oLink.Codes.TryAdd(Codes.DaylightFill.Code)
                                            If vPlaceMaterial <> 3 Then
                                                If Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit1 Then
                                                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vFillSlope))
                                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                        dMaterialThick = vMaterialThickness1
                                                    End If
                                                    strMaterialName = vMaterialName1
                                                ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit2 Then
                                                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vFillSlope))
                                                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                                                        dMaterialThick = vMaterialThickness2
                                                    End If
                                                    strMaterialName = vMaterialName2
                                                ElseIf Math.Abs(vFillSlope) + 0.000001 > vSlopeLimit3 Then
                                                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vFillSlope))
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
                                                    oAnotherPoint(0) = oLinkPointArray(1)
                                                    oAnotherPoint(1) = oMaterialPt2
                                                    oShapeLinkArray(1) = oCorridorLinks.Add(oAnotherPoint, "")
                                                    oAnotherPoint(0) = oMaterialPt2
                                                    oAnotherPoint(1) = oMaterialPt1
                                                    oShapeLinkArray(2) = oCorridorLinks.Add(oAnotherPoint, Codes.Datum.Code)
                                                    oAnotherPoint(0) = oMaterialPt1
                                                    oAnotherPoint(1) = oLinkPointArray(0)
                                                    oShapeLinkArray(3) = oCorridorLinks.Add(oAnotherPoint, "")
                                                    oShapes.Add(oShapeLinkArray, strMaterialName)
                                                Else
                                                    oLink.Codes.TryAdd(Codes.Datum.Code)
                                                End If
                                            Else
                                                oLink.Codes.TryAdd(Codes.Datum.Code)
                                            End If

                                        Next nIndex
                                    End If
                                End If
                            Else
                                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBasin2")
                                Exit Sub
                            End If
                        Else
                            'Even in omit daylight case, we should add the points to Corridor Points collection
                            oPointArray(7) = corridorPoints.Add(oPointArray(6).Offset, oPointArray(6).Elevation, "")
                            oPointArray(7).Codes.TryAdd(Codes.Daylight.Code)
                            oPointArray(7).Codes.TryAdd(Codes.DaylightFill.Code)

                        End If
                        '-----------------------End for P7
                    End If
                End If
            End If ' If eFilOrCut = Utilities.FillOrCut.CutSituation

        Else
            '--------------------------------------------------
            ' in layout mode

            'cut

            Dim dDaylightWidth As Double
            If Utilities.IsProjectUnitsFeet() = True Then
                dDaylightWidth = 10.0#
            Else
                dDaylightWidth = 3.0#
            End If

            dHorzArray(6) = oBermCutTestPoint.Offset + dFlip * dDaylightWidth
            dVertArray(6) = oBermCutTestPoint.Elevation + dDaylightWidth * vCutSlope
            oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")
            oPointArray(6).Codes.TryAdd(Codes.Daylight.Code)
            oPointArray(6).Codes.TryAdd(Codes.DaylightCut.Code)

            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(6)
            If vOmitDaylightLink = Utilities.IFalse Then
                oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)
                oLinkArray(4).Codes.TryAdd(Codes.Top.Code)
                oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(4).Codes.TryAdd(Codes.Daylight.Code)
                oLinkArray(4).Codes.TryAdd(Codes.DaylightCut.Code)
            End If
            'fill
            oEndBermPoint.Offset = oBermCutTestPoint.Offset + dFlip * vBermWidth
            oEndBermPoint.Elevation = oBermCutTestPoint.Elevation
            oEndBermPoint.Station = oBermCutTestPoint.Station

            dHorzArray(7) = oEndBermPoint.Offset
            dVertArray(7) = oEndBermPoint.Elevation

            oPointArray(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
            oPointArray(7).Codes.TryAdd(Codes.HingeFill.Code)
            oPointArray(7).Codes.TryAdd(Codes.Hinge.Code)

            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(7)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "", CorridorLinkDisplay.Dashed)
            oLinkArray(5).Codes.TryAdd(Codes.Top.Code)
            oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(5).Codes.TryAdd(Codes.Bench.Code)

            dHorzArray(8) = oEndBermPoint.Offset + dDaylightWidth * dFlip
            dVertArray(8) = oEndBermPoint.Elevation - dDaylightWidth * vFillSlope

            oPointArray(8) = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")
            oPointArray(8).Codes.TryAdd(Codes.Daylight.Code)
            oPointArray(8).Codes.TryAdd(Codes.DaylightFill.Code)

            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(8)
            If vOmitDaylightLink = Utilities.IFalse Then
                oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)
                oLinkArray(6).Codes.TryAdd(Codes.Top.Code)
                oLinkArray(6).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(6).Codes.TryAdd(Codes.Daylight.Code)
                oLinkArray(6).Codes.TryAdd(Codes.DaylightFill.Code)
            End If
        End If 'If Not bLayout

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsLong.Add("OmitDaylightLink", vOmitDaylightLink)
        oParamsLong.Add("OmitBerm", vOmitBerm)
        oParamsLong.Add("RoundingOption", vRoundingOption)
        oParamsLong.Add("RoundingBy", vRoundingBy)
        oParamsLong.Add("RoundingTesselation", vRoundingTesselation)
        oParamsLong.Add("PlaceMaterial", vPlaceMaterial)
        oParamsDouble.Add("RoundingParameter", vRoundingParameter)
        oParamsDouble.Add("MaterialThickness1", vMaterialThickness1)
        oParamsDouble.Add("MaterialThickness2", vMaterialThickness2)
        oParamsDouble.Add("MaterialThickness3", vMaterialThickness3)
        oParamsDouble.Add("MaterialThickness4", vMaterialThickness4)
        oParamsString.Add("MaterialName1", vMaterialName1)
        oParamsString.Add("MaterialName2", vMaterialName2)
        oParamsString.Add("MaterialName3", vMaterialName3)
        oParamsString.Add("MaterialName4", vMaterialName4)
        oParamsDouble.Add("ForeslopeWidth", Math.Abs(vForeSlopeWidth))
        oParamsDouble.Add("BasinDepth", Math.Abs(vBasinDepth))
        oParamsDouble.Add("BasinWidth", Math.Abs(vBasinWidth))
        oParamsDouble.Add("BermWidth", Math.Abs(vBermWidth))
        oParamsDouble.Add("ClearZoneWidth", Math.Abs(vClearZoneWidth))
        oParamsDouble.Add("ForeSlope", vForeSlopeSlope)
        oParamsDouble.Add("BasinSlope", vBasinSlope)
        oParamsDouble.Add("CutSlope", vCutSlope)
        oParamsDouble.Add("FillSlope", vFillSlope)
        oParamsDouble.Add("SlopeLimit1", vSlopeLimit1)
        oParamsDouble.Add("SlopeLimit2", vSlopeLimit2)
        oParamsDouble.Add("SlopeLimit3", vSlopeLimit3)
        oParamsDouble.Add("ClearZoneSlope", vClearZoneSlope)


    End Sub

End Class



