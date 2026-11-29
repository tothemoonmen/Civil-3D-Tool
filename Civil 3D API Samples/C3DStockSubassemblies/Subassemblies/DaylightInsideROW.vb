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


Public Class DaylightInsideROW
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: DaylightInsideROW
    '
    '   Description: The DaylightInsideROW subassembly is used to insert a daylight solution that will 
    '   use a typical slope as long as the daylight is within the ROW limits. If the typical slope does 
    '   not fall within the ROW then a steeper slope is used.  If the steeper slope still does not fall within the ROW, the user has options for controlling behavior.. 
    '
    ' Logical Names: Name                   Type       Optional   Default value    Description
    '                --------------------------------------------------------------
    '                ROWOffset              Alignment    yes         none             May be used to override the fixed ROW Offset and tie the ROW offset to an offset alignment
    '                DaylightSurfaceSurface Surface      no          none             Name of the daylighting surface
    ' 
    ' Input Parameters: Name               Type     Optional    Default Value    Description
    '                ------------------------------------------------------------------
    '                ROWOffset                          doulbe  no          10         +/- offset of the right-of-way limit from the baseline
    '                TypicalFillSlope                   doulbe  no          0.25        Fill Slope to be used normally
    '                MaximumFillSlope                   double  no          0.5                       Fill Slope to be used if the daylight is beyond
    '                TypicalCutSlope                    double  no          0.25                       Cut Slope to be used normally
    '                MaximumCutSlope                    double  no          0.5                Cut Slope to be used if the daylight is beyond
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
    '                Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None
    Private Enum HoldSlope
        HoldMaximumSlope
        OverrideMaximumSlope
    End Enum
    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const ROWOffsetDefault = 10
    Private Const TypicalFillSlopeDefault = 0.25
    Private Const MaximumFillSlopeDefault = 0.5
    Private Const TypicalCutSlopeDefault = 0.25
    Private Const MaximumCutSlopeDefault = 0.5
    Private Const HoldSlopeDefault = HoldSlope.HoldMaximumSlope
    Private Const RoundingOptionDefault = Utilities.RoundingOption.NoneType
    Private Const RoundingByDefault = Utilities.RoundingBy.ByLength
    Private Const RoundingParameterDefault = 1.5
    Private Const RoundingTesselationDefault = 6
    ' Modified by Joe, 4-FEB-2010, fix for defect #1205099, the default value for "Place Material"
    ' should be "None"(corresponding to 1)
    Private Const PlaceMaterialDefault = 1
    Private Const SlopeLimit1Default = 1.0#
    Private Const MaterialThickness1Default = 1.0#
    Private Const sMaterialName1Default = "Rip Rap"
    Private Const SlopeLimit2Default = 0.5
    Private Const MaterialThickness2Default = 0.5
    Private Const MaterialName2Default = "Rip Rap"
    Private Const SlopeLimit3Default = 0.25
    Private Const MaterialThickness3Default = 1.0# / 3.0#
    Private Const MaterialName3Default = "Seeded Grass"

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ' On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("ROWOffsetAlignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10890"

        oParamLong = oParamsLong.Add("DaylightSurface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "10891"
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        ' Add the input parameters we use in this script
        oParamsDouble.Add("ROWOffset", ROWOffsetDefault)
        oParamsDouble.Add("TypicalFillSlope", TypicalFillSlopeDefault)
        oParamsDouble.Add("MaximumFillSlope", MaximumFillSlopeDefault)
        oParamsDouble.Add("TypicalCutSlope", TypicalCutSlopeDefault)
        oParamsDouble.Add("MaximumCutSlope", MaximumCutSlopeDefault)
        oParamsLong.Add("HoldSlope", HoldSlopeDefault)
        oParamsLong.Add("RoundingOption", RoundingOptionDefault)
        oParamsLong.Add("RoundingBy", RoundingByDefault)
        oParamsLong.Add("RoundingTesselation", RoundingTesselationDefault)
        oParamsDouble.Add("RoundingParameter", RoundingParameterDefault)
        oParamsLong.Add("PlaceMaterial", PlaceMaterialDefault)
        oParamsDouble.Add("SlopeLimit1", SlopeLimit1Default)
        oParamsDouble.Add("MaterialThickness1", MaterialThickness1Default)
        oParamsDouble.Add("SlopeLimit2", SlopeLimit2Default)
        oParamsDouble.Add("MaterialThickness2", MaterialThickness2Default)
        oParamsDouble.Add("SlopeLimit3", SlopeLimit3Default)
        oParamsDouble.Add("MaterialThickness3", MaterialThickness3Default)
        oParamsString.Add("MaterialName1", sMaterialName1Default)
        oParamsString.Add("MaterialName2", MaterialName2Default)
        oParamsString.Add("MaterialName3", MaterialName3Default)


    End Sub

    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim param As IParam


        param = paramsDouble.Add("Daylight Offset", 0)
        param.DisplayName = "10854"
        If Not param Is Nothing Then param.Access = ParamAccessType.Output

        param = paramsDouble.Add("Daylight Elevation", 0)
        param.DisplayName = "10855"
        If Not param Is Nothing Then param.Access = ParamAccessType.Output


    End Sub
    ' --------------------------------------------------------------------------
    ' Computes the Lane
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim paramsSurface As ParamSurfaceCollection
        paramsSurface = corridorState.ParamsSurface

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in
        '*******************************************************
        'On Error Resume Next
        '-------------------------------------------------------

        '---------------------------------------------------------


        Dim vROWOffset As Double
        Try
            vROWOffset = oParamsDouble.Value("ROWOffset")
        Catch
            vROWOffset = ROWOffsetDefault
        End Try

        Dim vTypicalFillSlope As Double
        Try
            vTypicalFillSlope = oParamsDouble.Value("TypicalFillSlope")
        Catch
            vTypicalFillSlope = TypicalFillSlopeDefault
        End Try

        Dim vMaximumFillSlope As Double
        Try
            vMaximumFillSlope = oParamsDouble.Value("MaximumFillSlope")
        Catch
            vMaximumFillSlope = MaximumFillSlopeDefault
        End Try

        Dim vTypicalCutSlope As Double
        Try
            vTypicalCutSlope = oParamsDouble.Value("TypicalCutSlope")
        Catch
            vTypicalCutSlope = TypicalCutSlopeDefault
        End Try

        Dim vMaximumCutSlope As Double
        Try
            vMaximumCutSlope = oParamsDouble.Value("MaximumCutSlope")
        Catch
            vMaximumCutSlope = MaximumCutSlopeDefault
        End Try

        Dim vHoldSlope As Integer
        Try
            vHoldSlope = oParamsLong.Value("HoldSlope")
        Catch
            vHoldSlope = HoldSlopeDefault
        End Try
        'Get Rounding values:
        Dim vRoundingOption As Integer
        Try
            vRoundingOption = oParamsLong.Value("RoundingOption")
        Catch
            vRoundingOption = RoundingOptionDefault
        End Try

        Dim vRoundingBy As Integer
        Try
            vRoundingBy = oParamsLong.Value("RoundingBy")
        Catch
            vRoundingBy = RoundingByDefault
        End Try

        Dim vRoundingTesselation As Integer
        Try
            vRoundingTesselation = oParamsLong.Value("RoundingTesselation")
        Catch
            vRoundingTesselation = RoundingTesselationDefault
        End Try
        If vRoundingTesselation <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingTesselation", "DaylightInsideROW")
            vRoundingTesselation = RoundingTesselationDefault
        ElseIf vRoundingTesselation > 10 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "RoundingTesselation", "DaylightInsideROW")
            vRoundingTesselation = RoundingTesselationDefault
        End If

        Dim vRoundingParameter As Double
        Try
            vRoundingParameter = oParamsDouble.Value("RoundingParameter")
        Catch
            vRoundingParameter = RoundingParameterDefault
        End Try
        If vRoundingParameter <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingParameter", "DaylightInsideROW")
            vRoundingParameter = RoundingParameterDefault
        End If

        'Get Material Values:
        Dim vPlaceMaterial As Integer
        Try
            vPlaceMaterial = oParamsLong.Value("PlaceMaterial")
        Catch
            vPlaceMaterial = PlaceMaterialDefault
        End Try

        Dim vSlopeLimit1 As Double
        Try
            vSlopeLimit1 = oParamsDouble.Value("SlopeLimit1")
        Catch
            vSlopeLimit1 = SlopeLimit1Default
        End Try

        Dim vSlopeLimit2 As Double
        Try
            vSlopeLimit2 = oParamsDouble.Value("SlopeLimit2")
        Catch
            vSlopeLimit2 = SlopeLimit2Default
        End Try

        Dim vSlopeLimit3 As Double
        Try
            vSlopeLimit3 = oParamsDouble.Value("SlopeLimit3")
        Catch
            vSlopeLimit3 = SlopeLimit3Default
        End Try
        If vSlopeLimit3 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightInsideROW")
            vSlopeLimit3 = SlopeLimit3Default
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightInsideROW")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightInsideROW")
            vSlopeLimit1 = vSlopeLimit2
        End If

        Dim vMaterialThickness1 As Double
        Try
            vMaterialThickness1 = oParamsDouble.Value("MaterialThickness1")
        Catch
            vMaterialThickness1 = MaterialThickness1Default
        End Try

        Dim vMaterialThickness2 As Double
        Try
            vMaterialThickness2 = oParamsDouble.Value("MaterialThickness2")
        Catch
            vMaterialThickness2 = MaterialThickness2Default
        End Try

        Dim vMaterialThickness3 As Double
        Try
            vMaterialThickness3 = oParamsDouble.Value("MaterialThickness3")
        Catch
            vMaterialThickness3 = MaterialThickness3Default
        End Try

        If vMaterialThickness1 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightInsideROW")
            vMaterialThickness1 = MaterialThickness1Default
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightInsideROW")
            vMaterialThickness2 = MaterialThickness2Default
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightInsideROW")
            vMaterialThickness3 = MaterialThickness3Default
        End If

        Dim vMaterialName1 As String
        Try
            vMaterialName1 = oParamsString.Value("MaterialName1")
        Catch
            vMaterialName1 = sMaterialName1Default
        End Try

        Dim vMaterialName2 As String
        Try
            vMaterialName2 = oParamsString.Value("MaterialName2")
        Catch
            vMaterialName2 = MaterialName2Default
        End Try

        Dim vMaterialName3 As String
        Try
            vMaterialName3 = oParamsString.Value("MaterialName3")
        Catch
            vMaterialName3 = MaterialName3Default
        End Try

        '---------------------------------------------------------
        ' Check user input

        If vROWOffset = 0 Then
            'Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "vROWOffset", "DaylightInsideROW")
            vROWOffset = ROWOffsetDefault
        End If

        If vTypicalFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vTypicalFillSlope", "DaylightInsideROW")
            vTypicalFillSlope = TypicalFillSlopeDefault
        End If

        If vMaximumFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaximumFillSlope", "DaylightInsideROW")
            vMaximumFillSlope = MaximumFillSlopeDefault
        End If

        If vMaximumFillSlope < vTypicalFillSlope Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "vMaximumFillSlope", "DaylightInsideROW")
            vMaximumFillSlope = Max(MaximumFillSlopeDefault, TypicalFillSlopeDefault)
        End If

        If vTypicalCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vTypicalCutSlope", "DaylightInsideROW")
            vTypicalCutSlope = TypicalCutSlopeDefault
        End If

        If vMaximumCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vMaximumCutSlope", "DaylightInsideROW")
            vMaximumCutSlope = MaximumCutSlopeDefault
        End If

        If vMaximumCutSlope < vTypicalCutSlope Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "vMaximumCutSlope", "DaylightInsideROW")
            vMaximumCutSlope = Max(MaximumCutSlopeDefault, TypicalCutSlopeDefault)
        End If

        If vSlopeLimit1 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit1", "DaylightRockCut")
            vSlopeLimit1 = SlopeLimit1Default
        End If

        If vMaterialThickness1 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness1", "DaylightRockCut")
            vMaterialThickness1 = MaterialThickness1Default
        End If

        If vSlopeLimit2 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit2", "DaylightRockCut")
            vSlopeLimit2 = SlopeLimit2Default
        End If

        If vMaterialThickness2 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness2", "DaylightRockCut")
            vMaterialThickness2 = MaterialThickness2Default
        End If

        If vSlopeLimit3 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit3", "DaylightRockCut")
            vSlopeLimit3 = SlopeLimit3Default
        End If

        If vMaterialThickness3 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness3", "DaylightRockCut")
            vMaterialThickness3 = MaterialThickness3Default
        End If
        '*********************************************************
        'On Error GoTo ErrorHandler
        '*********************************************************
        'On Error GoTo ErrorHandler
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points
        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links
        Dim oShapes As ShapeCollection
        oShapes = corridorState.Shapes

        Dim oLinkPointArray(1) As IPoint
        'for convenience, takes the end point on RockSurface as P7, and intersection point on EGSurface as P8
        Dim oPointArray(0 To 3) As Point
        'for convenience, takes the last daylightlink as L6
        Dim oLinkArray(1) As Link
        Dim oLink As Link
        Dim oShapeLinkArray(0 To 3) As Link


        Dim dHorzArray(0 To 3) As Double
        Dim dVertArray(0 To 3) As Double

        Dim dMaterialThick As Double
        Dim strMaterialName As String = Nothing
        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point
        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        Dim eFilOrCut As Utilities.FillOrCut
        eFilOrCut = Utilities.FillOrCut.UndefinedSituation

        '---------------------------------------------------------
        ' Define codes for points, links
        Dim sPointCodeArray(0 To 3, 0 To 1) As String
        Dim sLinkCodeArray(0 To 3, 0 To 1) As String

        If corridorState.Mode = CorridorMode.Layout Then
            dHorzArray(1) = 0.0
            dVertArray(1) = 0.0
            oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            oPointArray(1).Codes.TryAdd(Codes.Hinge.Code)
            oPointArray(1).Codes.TryAdd(Codes.HingeCut.Code)
            oPointArray(1).Codes.TryAdd(Codes.HingeFill.Code)

            Dim dOffsetToAttachPoint As Double ' offset to the attachment point
            dOffsetToAttachPoint = vROWOffset - corridorState.CurrentOffset
            dHorzArray(2) = dHorzArray(1) + dOffsetToAttachPoint
            dVertArray(2) = dVertArray(1) + Abs(dOffsetToAttachPoint) * vTypicalCutSlope
            oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
            oPointArray(2).Codes.TryAdd(Codes.Daylight.Code)
            oPointArray(2).Codes.TryAdd(Codes.DaylightCut.Code)
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(2)
            oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
            eFilOrCut = Utilities.FillOrCut.CutSituation
            FillCodesFromTable(sPointCodeArray, sLinkCodeArray, eFilOrCut)
            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(2, 0))
            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkArray(0).Codes.TryAdd(sLinkCodeArray(3, 0))
            dHorzArray(3) = dHorzArray(1) + dOffsetToAttachPoint
            dVertArray(3) = dVertArray(1) - Abs(dOffsetToAttachPoint) * vTypicalFillSlope
            oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
            oPointArray(3).Codes.TryAdd(Codes.Daylight.Code)
            oPointArray(3).Codes.TryAdd(Codes.DaylightFill.Code)
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(3)
            oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            eFilOrCut = Utilities.FillOrCut.FillSituation
            FillCodesFromTable(sPointCodeArray, sLinkCodeArray, eFilOrCut)
            oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 0))
            oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 1))
            oLinkArray(1).Codes.TryAdd(sLinkCodeArray(2, 0))
            oLinkArray(1).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkArray(1).Codes.TryAdd(sLinkCodeArray(3, 0))
            Exit Sub
        End If
        '---------------------------------------------------------
        ' Get alignment we're currently working from
        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)
        ' adjust row offset
        vROWOffset = Utilities.AdjustOffset(corridorState, vROWOffset)
        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Dim oTargetSurfaceId As ObjectId
        Try
            oTargetSurfaceId = paramsSurface.Value("DaylightSurface")
        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "DaylightSurface", "DaylightInsideROW")
            Exit Sub
        End Try

        Dim offsetTarget As WidthOffsetTarget 'width or offset target
        offsetTarget = Nothing
        Dim outerEdgeoffsetTarget As WidthOffsetTarget
        outerEdgeoffsetTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double
        Dim bNumericWidth As Boolean
        bNumericWidth = True
        Dim dOffsetToTargetHA As Double
        ' Determine if in cut or fill situation
        Dim bFillSituation As Boolean
        Try
            bFillSituation = corridorState.IsAboveSurface(oTargetSurfaceId, oCurrentAlignmentId, oOrigin)
        Catch
            bFillSituation = False
        End Try

        If bFillSituation Then
            eFilOrCut = Utilities.FillOrCut.FillSituation
        Else
            eFilOrCut = Utilities.FillOrCut.CutSituation
        End If

        FillCodesFromTable(sPointCodeArray, sLinkCodeArray, eFilOrCut)

        If corridorState.Mode <> CorridorMode.Layout Then
            Try

                offsetTarget = oParamsOffsetTarget.Value("ROWOffsetAlignment")
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, _
                                                             oOrigin.Station, _
                                                             offsetTarget, _
                                                             dOffsetToTargetHA, _
                                                             dXOnTarget, dYOnTarget) Then
                    vROWOffset = dOffsetToTargetHA
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "ROWOffsetAlignment", "DaylightInsideROW")
                End If
            Catch
            End Try
        End If

        'According to spec, the sign of ROW offset is used to determine the side of this subassemebly
        Dim vSide As Object = Utilities.Right
        If Abs(vROWOffset) < 0.001 Then
            Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "vROWOffset", "DaylightInsideROW")
        ElseIf vROWOffset < 0.0# Then
            vSide = Utilities.Left
        End If

        Dim dSlope As Double
        Dim dMaxSlope As Double

        If bFillSituation Then
            dSlope = -vTypicalFillSlope
            dMaxSlope = -vMaximumFillSlope
        Else
            dSlope = vTypicalCutSlope
            dMaxSlope = vMaximumCutSlope
        End If

        Dim oIntersectionPointWithSurface As IPoint = Nothing
        Try
            oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oCurrentAlignmentId, oOrigin, Not (vSide = Utilities.Left), dSlope)
        Catch
            oIntersectionPointWithSurface = Nothing
        End Try

        'Fix defect 1320202: if no intersection using typical slope, try to use maxSlope
        Dim bUsingMaxSlope As Boolean = False
        If oIntersectionPointWithSurface Is Nothing Then
            bUsingMaxSlope = True
            Try
                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oCurrentAlignmentId, oOrigin, Not (vSide = Utilities.Left), dMaxSlope)
            Catch
                oIntersectionPointWithSurface = Nothing
            End Try
        End If

        If Not oIntersectionPointWithSurface Is Nothing Then
            If Not bUsingMaxSlope Then
                Dim dChoosedSlope As Double = dSlope
                If Abs(oIntersectionPointWithSurface.Offset) > Abs(vROWOffset) Then
                    '----------------------------------------------------------
                    ' get the elevation of the point on the surface
                    Dim oEndPoint As New PointInMem
                    oEndPoint.Station = corridorState.CurrentStation
                    oEndPoint.Offset = vROWOffset
                    oEndPoint.Elevation = corridorState.CurrentElevation
                    Try
                        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oEndPoint.Offset, oEndPoint.Elevation)
                    Catch
                        Utilities.RecordWarning(corridorState, CorridorError.Failure, "Utilities.CalcElevationOnSurface", "DaylightInsideRow")
                        Exit Sub
                    End Try
                    Dim dTempSlope As Double
                    dTempSlope = (oEndPoint.Elevation - oOrigin.Elevation) / (oEndPoint.Offset - oOrigin.Offset)
                    If Abs(dTempSlope) > Abs(dMaxSlope) Then
                        If vHoldSlope = HoldSlope.HoldMaximumSlope Then
                            Try
                                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oCurrentAlignmentId, oOrigin, Not (vSide = Utilities.Left), dMaxSlope)
                                dHorzArray(2) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                                dVertArray(2) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                            Catch
                                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightInsideROW")
                                Exit Sub
                            End Try
                        Else
                            dHorzArray(2) = oEndPoint.Offset - oOrigin.Offset
                            dVertArray(2) = oEndPoint.Elevation - oOrigin.Elevation
                        End If
                    Else
                        dHorzArray(2) = oEndPoint.Offset - oOrigin.Offset
                        dVertArray(2) = oEndPoint.Elevation - oOrigin.Elevation
                    End If 'If Abs(dSlope) > vMaximumFillSlope
                Else 'If oIntersectionPointWithSurface.Offset > vROWOffset
                    dHorzArray(2) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                    dVertArray(2) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                End If
            Else 'Using maxSlope
                Dim dChoosedSlope As Double = dMaxSlope
                If Abs(oIntersectionPointWithSurface.Offset) > Abs(vROWOffset) Then
                    '----------------------------------------------------------
                    ' get the elevation of the point on the surface
                    Dim oEndPoint As New PointInMem
                    oEndPoint.Station = corridorState.CurrentStation
                    oEndPoint.Offset = vROWOffset
                    oEndPoint.Elevation = corridorState.CurrentElevation
                    Try
                        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oEndPoint.Offset, oEndPoint.Elevation)
                    Catch
                        Utilities.RecordWarning(corridorState, CorridorError.Failure, "Utilities.CalcElevationOnSurface", "DaylightInsideRow")
                        Exit Sub
                    End Try
                    Dim dTempSlope As Double
                    dTempSlope = (oEndPoint.Elevation - oOrigin.Elevation) / (oEndPoint.Offset - oOrigin.Offset)
                    If Abs(dTempSlope) > Abs(dMaxSlope) Then
                        If vHoldSlope = HoldSlope.HoldMaximumSlope Then
                            dHorzArray(2) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                            dVertArray(2) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                        Else
                            dHorzArray(2) = oEndPoint.Offset - oOrigin.Offset
                            dVertArray(2) = oEndPoint.Elevation - oOrigin.Elevation
                        End If
                    Else
                        dHorzArray(2) = oEndPoint.Offset - oOrigin.Offset
                        dVertArray(2) = oEndPoint.Elevation - oOrigin.Elevation
                    End If 'If Abs(dSlope) > vMaximumFillSlope
                Else 'If oIntersectionPointWithSurface.Offset > vROWOffset
                    dHorzArray(2) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                    dVertArray(2) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                End If
            End If

            '----------------------------------------
            If vRoundingOption <> Utilities.RoundingOption.NoneType Then
                Dim tesselatedPts() As IPoint
                Dim nIndex As Integer
                Dim dTangentLength1 As Double
                Dim dTangentLength2 As Double
                Dim dSlope2 As Double
                Dim dblOffset As Double
                Dim dblHeightDifference As Double
                Dim oSampleBeginPoint As New PointInMem
                Dim oSampleEndPoint As New PointInMem
                Dim arrSampledSectionLinks As SampledSectionLinkCollection
                Dim oSampledSectionLink As SampledSectionLink
                Dim bSuccedd As Boolean

                'calculate dSlope2 and dTangentLength2 which is on the ground
                Dim oEndPoint As New PointInMem
                oEndPoint.Station = corridorState.CurrentStation
                oEndPoint.Offset = dHorzArray(2) + oOrigin.Offset
                oEndPoint.Elevation = dVertArray(2) + oOrigin.Elevation

                oSampleBeginPoint.Offset = dHorzArray(2) + oOrigin.Offset
                oSampleBeginPoint.Elevation = dVertArray(2) + oOrigin.Elevation
                oSampleBeginPoint.Station = corridorState.CurrentStation

                oSampleEndPoint.Station = oSampleBeginPoint.Station
                If dHorzArray(2) > 0.0# Then
                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
                Else
                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
                End If
                Dim dEndSampleElevation As Double
                Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                oSampleEndPoint.Elevation = dEndSampleElevation

                arrSampledSectionLinks = corridorState.SampleSection(oTargetSurfaceId, oCurrentAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                For Each oSampledSectionLink In arrSampledSectionLinks
                    oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                    oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                    Exit For
                Next

                dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

                'begin rounding
                'Dim dSlope As Double
                dSlope = dVertArray(2) / dHorzArray(2)
                If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                    dSlope = Abs(dSlope)
                Else
                    dSlope = -1.0# * Abs(dSlope)
                End If
                dTangentLength1 = Abs(dHorzArray(2)) * Abs(Cos(Atan(dSlope)))
                ReDim tesselatedPts(vRoundingTesselation + 2)
                bSuccedd = Utilities.GetRoundingCurve(oEndPoint, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, dHorzArray(2) > 0.0#, tesselatedPts)
                If bSuccedd = False Then
                    Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightInsideROW")
                    Exit Sub
                Else
                    Dim RoundingRoadPt As Point
                    RoundingRoadPt = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                    RoundingRoadPt.Codes.TryAdd(sPointCodeArray(3, 0))
                    Dim FirstRoadPt As Point
                    FirstRoadPt = corridorPoints.Add(0, 0, "")
                    Utilities.AddCodeToPoint(1, corridorPoints, FirstRoadPt.Index, sPointCodeArray)
                    For nIndex = 0 To vRoundingTesselation + 1
                        dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                        dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                        If nIndex < vRoundingTesselation + 1 Then
                            tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                        Else
                            tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, sPointCodeArray(2, 0))
                            Utilities.AddCodeToPoint(2, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                        End If
                        If nIndex = 0 Then
                            oLinkPointArray(0) = FirstRoadPt
                            oLinkPointArray(1) = tesselatedPts(0)
                        Else
                            oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                            oLinkPointArray(1) = tesselatedPts(nIndex)
                        End If

                        oLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                        oLink.Codes.TryAdd(sLinkCodeArray(2, 0))
                        oLink.Codes.TryAdd(sLinkCodeArray(2, 1))
                        oLink.Codes.TryAdd(sLinkCodeArray(3, 0))
                        If vPlaceMaterial = 0 Then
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
                                oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                            End If
                        Else
                            oLink.Codes.TryAdd(sLinkCodeArray(1, 1))
                        End If

                    Next nIndex
                    oEndPoint.Offset = tesselatedPts(UBound(tesselatedPts) - 1).Offset
                    oEndPoint.Elevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation
                End If
            Else
                oPointArray(0) = corridorPoints.Add(0, 0, "")
                Utilities.AddCodeToPoint(1, corridorPoints, oPointArray(0).Index, sPointCodeArray)

                oPointArray(1) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                Utilities.AddCodeToPoint(2, corridorPoints, oPointArray(1).Index, sPointCodeArray)
                oLinkPointArray(0) = oPointArray(0)
                oLinkPointArray(1) = oPointArray(1)

                oLink = oCorridorLinks.Add(oLinkPointArray, "")
                oLink.Codes.TryAdd(sLinkCodeArray(1, 0))
                oLink.Codes.TryAdd(sLinkCodeArray(2, 0))
                oLink.Codes.TryAdd(sLinkCodeArray(2, 1))
                oLink.Codes.TryAdd(sLinkCodeArray(3, 0))

                If vPlaceMaterial = 0 Then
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
                        oMaterialPt1 = corridorPoints.Add(oLink.Points.Item(0).Offset, oLink.Points.Item(0).Elevation - dMaterialThick, "")
                        oMaterialPt2 = corridorPoints.Add(oLink.Points.Item(1).Offset, oLink.Points.Item(1).Elevation - dMaterialThick, "")
                        oShapeLinkArray(0) = oLink
                        oPointArray(0) = oLink.Points.Item(1)
                        oPointArray(1) = oMaterialPt2
                        oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                        oPointArray(0) = oMaterialPt2
                        oPointArray(1) = oMaterialPt1
                        oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                        oPointArray(0) = oMaterialPt1
                        oPointArray(1) = oLink.Points.Item(0)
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
            End If
            '----------------------------------------
        Else
            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightInsideROW")

            'Fix defect 1320202: if No link intersection using both typical slope and max slope, Use default value to generate the link 
            'In this way, rounding and lined material are not considered...
            dHorzArray(1) = 0.0
            dVertArray(1) = 0.0
            Dim dOffsetToAttachPoint As Double ' offset to the attachment point
            dOffsetToAttachPoint = vROWOffset - corridorState.CurrentOffset
            If bFillSituation Then
                oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
                oPointArray(1).Codes.TryAdd(Codes.Hinge.Code)
                oPointArray(1).Codes.TryAdd(Codes.HingeFill.Code)

                dHorzArray(2) = dHorzArray(1) + dOffsetToAttachPoint
                dVertArray(2) = dVertArray(1) + Abs(dOffsetToAttachPoint) * vTypicalFillSlope
                oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                oPointArray(2).Codes.TryAdd(Codes.Daylight.Code)
                oPointArray(2).Codes.TryAdd(Codes.DaylightFill.Code)

                oLinkPointArray(0) = oPointArray(1)
                oLinkPointArray(1) = oPointArray(2)
                oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                FillCodesFromTable(sPointCodeArray, sLinkCodeArray, Utilities.FillOrCut.FillSituation)
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(2, 0))
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(2, 1))
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(3, 0))
            Else
                oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
                oPointArray(1).Codes.TryAdd(Codes.Hinge.Code)
                oPointArray(1).Codes.TryAdd(Codes.HingeCut.Code)

                dHorzArray(2) = dHorzArray(1) + dOffsetToAttachPoint
                dVertArray(2) = dVertArray(1) - Abs(dOffsetToAttachPoint) * vTypicalCutSlope
                oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
                oPointArray(2).Codes.TryAdd(Codes.Daylight.Code)
                oPointArray(2).Codes.TryAdd(Codes.DaylightCut.Code)

                oLinkPointArray(0) = oPointArray(1)
                oLinkPointArray(1) = oPointArray(2)
                oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
                FillCodesFromTable(sPointCodeArray, sLinkCodeArray, Utilities.FillOrCut.CutSituation)
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 0))
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(1, 1))
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(2, 0))
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(2, 1))
                oLinkArray(0).Codes.TryAdd(sLinkCodeArray(3, 0))
            End If
        End If

        'Fill the output paramters
        Dim param As IParam
        param = oParamsDouble.Add("Daylight Offset", dHorzArray(2) + oOrigin.Offset)
        If Not param Is Nothing Then
            param.DisplayName = "10854"
            param.Access = ParamAccessType.Output
        End If

        param = oParamsDouble.Add("Daylight Elevation", dVertArray(2) + oOrigin.Elevation)
        If Not param Is Nothing Then
            param.DisplayName = "10855"
            param.Access = ParamAccessType.Output
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("ROWOffset", vROWOffset)
        oParamsDouble.Add("TypicalFillSlope", vTypicalFillSlope)
        oParamsDouble.Add("MaximumFillSlope", vMaximumFillSlope)
        oParamsDouble.Add("TypicalCutSlope", vTypicalCutSlope)
        oParamsDouble.Add("MaximumCutSlope", vMaximumCutSlope)
        oParamsLong.Add("HoldSlope", vHoldSlope)
        oParamsLong.Add("RoundingOption", vRoundingOption)
        oParamsLong.Add("RoundingBy", vRoundingBy)
        oParamsLong.Add("RoundingTesselation", vRoundingTesselation)
        oParamsDouble.Add("RoundingParameter", vRoundingParameter)
        ' Modified by Joe, 4-FEB-2010, fix for defect #1205099, should write back actual value
        ' instead of default value to param collection
        oParamsLong.Add("PlaceMaterial", vPlaceMaterial)
        oParamsDouble.Add("SlopeLimit1", vSlopeLimit1)
        oParamsDouble.Add("MaterialThickness1", vMaterialThickness1)
        oParamsDouble.Add("SlopeLimit2", vSlopeLimit2)
        oParamsDouble.Add("MaterialThickness2", vMaterialThickness2)
        oParamsDouble.Add("SlopeLimit3", vSlopeLimit3)
        oParamsDouble.Add("MaterialThickness3", vMaterialThickness3)
        oParamsString.Add("MaterialName1", vMaterialName1)
        oParamsString.Add("MaterialName2", vMaterialName2)
        oParamsString.Add("MaterialName3", vMaterialName3)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal bFillorCut As Utilities.FillOrCut)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If


        sPointCodeArray(1, 0) = Codes.Hinge.Code
        sPointCodeArray(2, 0) = Codes.Daylight.Code
        If bFillorCut = Utilities.FillOrCut.CutSituation Then
            sPointCodeArray(1, 1) = Codes.HingeCut.Code
            sPointCodeArray(2, 1) = Codes.DaylightCut.Code
        ElseIf bFillorCut = Utilities.FillOrCut.FillSituation Then
            sPointCodeArray(1, 1) = Codes.HingeFill.Code
            sPointCodeArray(2, 1) = Codes.DaylightFill.Code
        Else
            'error
        End If
        sPointCodeArray(3, 0) = "Before_Rounding"

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Datum.Code
        If bFillorCut = Utilities.FillOrCut.CutSituation Then
            sLinkCodeArray(2, 0) = Codes.Daylight.Code
            sLinkCodeArray(2, 1) = Codes.DaylightCut.Code
        Else
            sLinkCodeArray(2, 0) = Codes.Daylight.Code
            sLinkCodeArray(2, 1) = Codes.DaylightFill.Code
        End If
        sLinkCodeArray(3, 0) = Codes.Slope_Link.Code

    End Sub

End Class

