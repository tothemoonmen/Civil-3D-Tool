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


Public Class DaylightMultipleSurface
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: DaylightMultipleSurface
    '
    '   Description: This subassembly allows the user to specify 3 surface layers and cut slopes for each material type.   When transitioning between types a bench can also be inserted.
    '
    ' Logical Names: Name                   Type       Optional   Default value    Description
    '                --------------------------------------------------------------
    '                Surface1              Surface      no          none             Top Existing Ground Surface
    '                Surface2              Surface      yes         none             First subsurface .
    '                Surface3              Surface      yes         none             Second subsurface
    ' Input Parameters: Name               Type     Optional    Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                               long    no          Utilities.Right         Indicates which side the subassembly is inserted towards.
    '                UseSuperelevationSlope             long    no          4        Specifies to use superelevation slope for the foreslope buffer.
    '                IncludeDitch                       long    no          0........Specifies to use the ditch in cut and fill, fill only or cut only
    '                DitchWidth                         double  no          3        Width of the bottom of ditch. Use zero for a V-ditch.
    '                DitchDepth                         double  no          3        Depth of Ditch
    '                ForeslopeSlope                     double  no          4         Slope of the front-of-ditch link (x : 1). This link is always inserted downwards.
    '                ForeslopeBufferWidth               double  no          3              Allows a Buffer to be placed before the Foreslope(zero to omit)
    '                ForeslopeBufferSlope               double  no          -6                Slope of the foreslope buffer
    '                BackslopeSlope                     double  no          4                Slope of the back-of-ditch link (x : 1). This link is always inserted upwards.
    '                BackslopeBufferWidth               double  no          3              Allows a Buffer to be placed backslope the backslope(zero to omit)
    '                BackslopeBufferSlope               double  no          6             Slope of the backslope buffer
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

    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                DaylightOffset         double           Offset of the daylight point
    '                DaylightElevation      double           Elevation of the daylight point
    '            

    ' --------------------------------------------------------------------------


    ' Default values for input parameters
    Private Const SideDefault = Utilities.Right
    Private Const Surface1CutSlopeDefault = 0.25
    Private Const Surface1And2BenchWidthDefault = 0.0
    Private Const Surface1And2BenchSlopeDefault = 0.25
    Private Const Surface2CutSlopeDefault = 0.5
    Private Const Surface2And3BenchWidthDefault = 0
    Private Const Surface2and3BenchSlopeDefault = 0.25
    Private Const Surface3CutSlopeDefault = 1
    Private Const FillSlopeDefault = 0.25
    Private Const PlaceMaterialDefault = 3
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

        oParamLong = oParamsLong.Add("Surface1", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "10690"

        oParamLong = oParamsLong.Add("Surface2", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "10691"

        oParamLong = oParamsLong.Add("Surface3", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "10692"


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
        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("Surface1CutSlope", Surface1CutSlopeDefault)
        oParamsDouble.Add("Surface1And2BenchWidth", Surface1And2BenchWidthDefault)
        oParamsDouble.Add("Surface1And2BenchSlope", Surface1And2BenchSlopeDefault)
        oParamsDouble.Add("Surface2CutSlope", Surface2CutSlopeDefault)
        oParamsDouble.Add("Surface2And3BenchWidth", Surface2And3BenchWidthDefault)
        oParamsDouble.Add("Surface2And3BenchSlope", Surface2and3BenchSlopeDefault)
        oParamsDouble.Add("Surface3CutSlope", Surface3CutSlopeDefault)
        oParamsDouble.Add("FillSlope", FillSlopeDefault)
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
        param.DisplayName = "10649"
        If Not param Is Nothing Then param.Access = ParamAccessType.Output

        param = paramsDouble.Add("Daylight Elevation", 0)
        param.DisplayName = "10650"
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

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in
        '*******************************************************
        'On Error Resume Next
        '-------------------------------------------------------

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Object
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


        Dim vSurface1CutSlope As Double
        Try
            vSurface1CutSlope = oParamsDouble.Value("Surface1CutSlope")
        Catch
            vSurface1CutSlope = Surface1CutSlopeDefault
        End Try

        Dim vSurface1And2BenchWidth As Double
        Try
            vSurface1And2BenchWidth = oParamsDouble.Value("Surface1And2BenchWidth")
        Catch
            vSurface1And2BenchWidth = Surface1And2BenchWidthDefault
        End Try

        'Type of this parameter is numeric, so it can be positive or negative
        Dim vSurface1And2BenchSlope As Double
        Try
            vSurface1And2BenchSlope = oParamsDouble.Value("Surface1And2BenchSlope")
        Catch
            vSurface1And2BenchSlope = Surface1And2BenchSlopeDefault
        End Try

        Dim vSurface2CutSlope As Double
        Try
            vSurface2CutSlope = oParamsDouble.Value("Surface2CutSlope")
        Catch
            vSurface2CutSlope = Surface2CutSlopeDefault
        End Try

        Dim vSurface2And3BenchWidth As Double
        Try
            vSurface2And3BenchWidth = oParamsDouble.Value("Surface2And3BenchWidth")
        Catch
            vSurface2And3BenchWidth = Surface2And3BenchWidthDefault
        End Try

        'Type of this parameter is numeric, so it can be positive or negative
        Dim vSurface2And3BenchSlope As Double
        Try
            vSurface2And3BenchSlope = oParamsDouble.Value("Surface2And3BenchSlope")
        Catch
            vSurface2And3BenchSlope = Surface2and3BenchSlopeDefault
        End Try

        Dim vSurface3CutSlope As Double
        Try
            vSurface3CutSlope = oParamsDouble.Value("Surface3CutSlope")
        Catch
            vSurface3CutSlope = Surface3CutSlopeDefault
        End Try

        Dim vFillSlope As Double
        Try
            vFillSlope = oParamsDouble.Value("FillSlope")
        Catch
            vFillSlope = FillSlopeDefault
        End Try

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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightMultipleSurface")
            vSlopeLimit3 = SlopeLimit3Default
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightMultipleSurface")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightMultipleSurface")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightMultipleSurface")
            vMaterialThickness1 = MaterialThickness1Default
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightMultipleSurface")
            vMaterialThickness2 = MaterialThickness2Default
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightMultipleSurface")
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
        If vSurface1CutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSurface1CutSlope", "DaylightMultipleSurface")
            vSurface1CutSlope = Surface1CutSlopeDefault
        End If

        If vSurface1And2BenchWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vSurface1And2BenchWidth", "DaylightMultipleSurface")
            vSurface1And2BenchWidth = vSurface1And2BenchWidth
        End If


        If vSurface1And2BenchSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vSurface1And2BenchSlope", "DaylightMultipleSurface")
            vSurface1And2BenchSlope = Surface1And2BenchSlopeDefault
        End If

        If vSurface2CutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSurface2CutSlope", "DaylightMultipleSurface")
            vSurface2CutSlope = Surface2CutSlopeDefault
        End If

        If vSurface2And3BenchWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vSurface2And3BenchWidth", "DaylightMultipleSurface")
            vSurface2And3BenchWidth = Surface2And3BenchWidthDefault
        End If

        If vSurface2And3BenchSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSurface2And3BenchSlope", "DaylightMultipleSurface")
            vSurface2And3BenchSlope = Surface2and3BenchSlopeDefault
        End If

        If vSurface3CutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSurface3CutSlope", "DaylightMultipleSurface")
            vSurface3CutSlope = Surface3CutSlopeDefault
        End If

        If vFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vFillSlope", "DaylightMultipleSurface")
            vFillSlope = FillSlopeDefault
        End If

        If vSlopeLimit1 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit1", "DaylightMultipleSurface")
            vSlopeLimit1 = SlopeLimit1Default
        End If

        If vMaterialThickness1 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness1", "DaylightMultipleSurface")
            vMaterialThickness1 = MaterialThickness1Default
        End If

        If vSlopeLimit2 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit2", "DaylightMultipleSurface")
            vSlopeLimit2 = SlopeLimit2Default
        End If

        If vMaterialThickness2 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness2", "DaylightMultipleSurface")
            vMaterialThickness2 = MaterialThickness2Default
        End If

        If vSlopeLimit3 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit3", "DaylightMultipleSurface")
            vSlopeLimit3 = SlopeLimit3Default
        End If

        If vMaterialThickness3 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness3", "DaylightMultipleSurface")
            vMaterialThickness3 = MaterialThickness3Default
        End If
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
        Dim oPointArray(0 To 6) As Point
        'for convenience, takes the last daylightlink as L6
        Dim oLinkArray(0 To 4) As Link
        Dim oShapeLinkArray(0 To 3) As Link


        Dim dHorzArray(0 To 6) As Double
        Dim dVertArray(0 To 6) As Double

        Dim dMaterialThick As Double
        Dim strMaterialName As String = Nothing
        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point

        If corridorState.Mode = CorridorMode.Layout Then
            dHorzArray(1) = 0.0
            dVertArray(1) = 0.0
            oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Hinge.Code)
            oPointArray(1).Codes.TryAdd(Codes.HingeCut.Code)
            oPointArray(1).Codes.TryAdd(Codes.HingeFill.Code)
            dHorzArray(2) = dFlip * 10
            dVertArray(2) = 10 * vSurface1CutSlope
            oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.Daylight.Code)
            oPointArray(2).Codes.TryAdd(Codes.DaylightCut.Code)
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(2)
            oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
            oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(0).Codes.TryAdd(Codes.Slope_Link.Code)
            oLinkArray(0).Codes.TryAdd(Codes.Daylight.Code)
            oLinkArray(0).Codes.TryAdd(Codes.DaylightCut.Code)

            dHorzArray(3) = dFlip * 10
            dVertArray(3) = 0 - 10 * vFillSlope
            oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.Daylight.Code)
            oPointArray(3).Codes.TryAdd(Codes.DaylightFill.Code)
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(3)
            oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Daylight.Code)
            oLinkArray(2).Codes.TryAdd(Codes.DaylightFill.Code)

            Exit Sub
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim oCurrentAlignmentId As ObjectId
        Dim oAlignment As Alignment = Nothing
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)
        If (corridorState.Mode <> CorridorMode.Layout) Then
            oAlignment = tm.GetObject(oCurrentAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
        End If

        '---------------------------------------------------------
        ' Get surfaces 
        Dim oTargetSurface1Id As ObjectId 'required
        Dim oTargetSurface2Id As ObjectId 'optional
        Dim oTargetSurface3Id As ObjectId 'optional

        Try
            oTargetSurface1Id = paramsSurface.Value("Surface1")
        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Surface1", "DaylightMultipleSurface")
            Exit Sub
        End Try

        Try
            oTargetSurface2Id = paramsSurface.Value("Surface2")
        Catch
            oTargetSurface2Id = Nothing
        End Try

        Try
            oTargetSurface3Id = paramsSurface.Value("Surface3")
        Catch
            oTargetSurface3Id = Nothing
        End Try

        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        Dim bFillSituation As Boolean
        Try
            bFillSituation = corridorState.IsAboveSurface(oTargetSurface1Id, oCurrentAlignmentId, oOrigin)
        Catch
            bFillSituation = False
        End Try
        Dim oIntersectionPointWithSurface As IPoint = Nothing
        If bFillSituation Then
            dHorzArray(1) = 0.0
            dVertArray(1) = 0.0
            oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Hinge.Code)
            oPointArray(1).Codes.TryAdd(Codes.HingeFill.Code)
            '-------------

            'On Error Resume Next
            Try
                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetSurface1Id, oCurrentAlignmentId, oOrigin, Not (vSide = Utilities.Left), -vFillSlope)
            Catch
                oIntersectionPointWithSurface = Nothing
            End Try
            'On Error GoTo ErrorHandler

            If Not oIntersectionPointWithSurface Is Nothing Then
                oPointArray(2) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                oPointArray(2).Codes.TryAdd(Codes.Daylight.Code)
                oPointArray(2).Codes.TryAdd(Codes.DaylightFill.Code)
                oLinkPointArray(0) = oPointArray(1)
                oLinkPointArray(1) = oPointArray(2)
                oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                oLinkArray(0).Codes.TryAdd(Codes.Daylight.Code)
                oLinkArray(0).Codes.TryAdd(Codes.DaylightFill.Code)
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
                Else
                    oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
                End If
                GoTo AddOutputParameters
            Else
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightMultipleSurface")
                Exit Sub
            End If
            Exit Sub
        End If

        '---------------------------------------------------------
        ' Create the subassembly points & links
        dHorzArray(1) = 0.0
        dVertArray(1) = 0.0
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Hinge.Code)
        oPointArray(1).Codes.TryAdd(Codes.HingeCut.Code)
        Dim bAbove As Boolean
        Dim oTestPoint As New PointInMem
        oTestPoint.Station = oOrigin.Station
        oTestPoint.Offset = oOrigin.Offset
        oTestPoint.Elevation = oOrigin.Elevation
        If Not (oTargetSurface3Id = Nothing) Then
            Try
                bAbove = corridorState.IsAboveSurface(oTargetSurface3Id, oCurrentAlignmentId, oOrigin)
            Catch
                bAbove = False
            End Try
            If Not bAbove Then
                'P1 is below surface3, so use Surface3 Cut slope
                Try
                    oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetSurface3Id, oCurrentAlignmentId, oTestPoint, Not (vSide = Utilities.Left), vSurface3CutSlope)
                Catch
                    oIntersectionPointWithSurface = Nothing
                End Try
                'On Error GoTo ErrorHandler
                If Not oIntersectionPointWithSurface Is Nothing Then
                    oPointArray(2) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                    oPointArray(2).Codes.TryAdd(Codes.Daylight.Code)
                    oPointArray(2).Codes.TryAdd(Codes.DaylightCut.Code)
                    oLinkPointArray(0) = oPointArray(1)
                    oLinkPointArray(1) = oPointArray(2)
                    oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                    oLinkArray(0).Codes.TryAdd(Codes.Slope_Link.Code)

                    If vPlaceMaterial = 0 Then
                        If Math.Abs(vSurface3CutSlope) + 0.000001 > vSlopeLimit1 Then
                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vSurface3CutSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness1
                            End If
                            strMaterialName = vMaterialName1
                        ElseIf Math.Abs(vSurface3CutSlope) + 0.000001 > vSlopeLimit2 Then
                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vSurface3CutSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness2
                            End If
                            strMaterialName = vMaterialName2
                        ElseIf Math.Abs(vSurface3CutSlope) + 0.000001 > vSlopeLimit3 Then
                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vSurface3CutSlope))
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
                    Else
                        oLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
                    End If

                    If vSurface2And3BenchWidth > 0 Then
                        dHorzArray(3) = oPointArray(2).Offset + dFlip * vSurface2And3BenchWidth
                        dVertArray(3) = oPointArray(2).Elevation + vSurface2And3BenchWidth * vSurface2And3BenchSlope
                        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
                        oLinkPointArray(0) = oPointArray(2)
                        oLinkPointArray(1) = oPointArray(3)
                        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                        oLinkArray(1).Codes.TryAdd(Codes.Slope_Link.Code)
                        If vPlaceMaterial = 0 Then
                            If Math.Abs(vSurface2And3BenchSlope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vSurface2And3BenchSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Math.Abs(vSurface2And3BenchSlope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vSurface2And3BenchSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Math.Abs(vSurface2And3BenchSlope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vSurface2And3BenchSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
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
                            Else
                                oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                            End If
                        Else
                            oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                        End If
                    Else
                        dHorzArray(3) = oPointArray(2).Offset
                        dVertArray(3) = oPointArray(2).Elevation
                        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
                    End If

                    oPointArray(3).Codes.TryAdd(Codes.Daylight.Code)
                    oPointArray(3).Codes.TryAdd(Codes.DaylightCut.Code)
                    oTestPoint.Station = oOrigin.Station
                    oTestPoint.Offset = oPointArray(3).Offset + oOrigin.Offset
                    oTestPoint.Elevation = oPointArray(3).Elevation + oOrigin.Elevation
                Else
                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightMultipleSurface")
                    Exit Sub
                End If
            Else 'If Not bAbove
                oPointArray(2) = corridorPoints.Add(oPointArray(1).Offset, oPointArray(1).Elevation, "")
                oPointArray(2).Codes.TryAdd(Codes.Daylight.Code)
                oPointArray(2).Codes.TryAdd(Codes.DaylightCut.Code)
                oPointArray(3) = corridorPoints.Add(oPointArray(1).Offset, oPointArray(1).Elevation, "")
                oPointArray(3).Codes.TryAdd(Codes.Daylight.Code)
                oPointArray(3).Codes.TryAdd(Codes.DaylightCut.Code)
            End If
        Else 'If Not (oTargetSurface3Id = Nothing)
            oPointArray(2) = corridorPoints.Add(oPointArray(1).Offset, oPointArray(1).Elevation, "")
            oPointArray(2).Codes.TryAdd(Codes.Daylight.Code)
            oPointArray(2).Codes.TryAdd(Codes.DaylightCut.Code)
            oPointArray(3) = corridorPoints.Add(oPointArray(1).Offset, oPointArray(1).Elevation, "")
            oPointArray(3).Codes.TryAdd(Codes.Daylight.Code)
            oPointArray(3).Codes.TryAdd(Codes.DaylightCut.Code)
        End If

        If Not (oTargetSurface2Id = Nothing) Then
            Try
                bAbove = corridorState.IsAboveSurface(oTargetSurface2Id, oCurrentAlignmentId, oTestPoint)
            Catch
                bAbove = False
            End Try
            If Not bAbove Then

                Try
                    oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetSurface2Id, oCurrentAlignmentId, oTestPoint, Not (vSide = Utilities.Left), vSurface2CutSlope)
                Catch
                    oIntersectionPointWithSurface = Nothing
                End Try
                'On Error GoTo ErrorHandler
                If Not oIntersectionPointWithSurface Is Nothing Then
                    oPointArray(4) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                    oPointArray(4).Codes.TryAdd(Codes.Daylight.Code)
                    oPointArray(4).Codes.TryAdd(Codes.DaylightCut.Code)
                    oLinkPointArray(0) = oPointArray(3)
                    oLinkPointArray(1) = oPointArray(4)
                    oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                    oLinkArray(2).Codes.TryAdd(Codes.Slope_Link.Code)
                    If vPlaceMaterial = 0 Then
                        If Math.Abs(vSurface2CutSlope) + 0.000001 > vSlopeLimit1 Then
                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vSurface2CutSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness1
                            End If
                            strMaterialName = vMaterialName1
                        ElseIf Math.Abs(vSurface2CutSlope) + 0.000001 > vSlopeLimit2 Then
                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vSurface2CutSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness2
                            End If
                            strMaterialName = vMaterialName2
                        ElseIf Math.Abs(vSurface2CutSlope) + 0.000001 > vSlopeLimit3 Then
                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vSurface2CutSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness3
                            End If
                            strMaterialName = vMaterialName3
                        Else
                            dMaterialThick = -1.0#
                        End If
                        If dMaterialThick > 0.0# Then
                            oMaterialPt1 = corridorPoints.Add(oPointArray(3).Offset, oPointArray(3).Elevation - dMaterialThick, "")
                            oMaterialPt2 = corridorPoints.Add(oPointArray(4).Offset, oPointArray(4).Elevation - dMaterialThick, "")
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
                            oShapes.Add(oShapeLinkArray, strMaterialName)
                        Else
                            oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
                        End If
                    Else
                        oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
                    End If
                    If vSurface1And2BenchWidth > 0 Then
                        dHorzArray(5) = oPointArray(4).Offset + dFlip * vSurface1And2BenchWidth
                        dVertArray(5) = oPointArray(4).Elevation + vSurface1And2BenchWidth * vSurface1And2BenchSlope
                        oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")
                        oLinkPointArray(0) = oPointArray(4)
                        oLinkPointArray(1) = oPointArray(5)
                        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                        oLinkArray(3).Codes.TryAdd(Codes.Slope_Link.Code)
                        If vPlaceMaterial = 0 Then
                            If Math.Abs(vSurface1And2BenchSlope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vSurface1And2BenchSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Math.Abs(vSurface1And2BenchSlope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vSurface1And2BenchSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Math.Abs(vSurface1And2BenchSlope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vSurface1And2BenchSlope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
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
                                oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
                            End If
                        Else
                            oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
                        End If
                    Else
                        dHorzArray(5) = oPointArray(4).Offset
                        dVertArray(5) = oPointArray(4).Elevation
                        oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")
                    End If
                    oPointArray(5).Codes.TryAdd(Codes.Daylight.Code)
                    oPointArray(5).Codes.TryAdd(Codes.DaylightCut.Code)
                    oTestPoint.Station = oOrigin.Station
                    oTestPoint.Offset = oPointArray(5).Offset + oOrigin.Offset
                    oTestPoint.Elevation = oPointArray(5).Elevation + oOrigin.Elevation
                Else
                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightMultipleSurface")
                    Exit Sub
                End If
            Else
                oPointArray(4) = corridorPoints.Add(oPointArray(3).Offset, oPointArray(3).Elevation, "")
                oPointArray(4).Codes.TryAdd(Codes.Daylight.Code)
                oPointArray(4).Codes.TryAdd(Codes.DaylightCut.Code)
                oPointArray(5) = corridorPoints.Add(oPointArray(3).Offset, oPointArray(3).Elevation, "")
                oPointArray(5).Codes.TryAdd(Codes.Daylight.Code)
                oPointArray(5).Codes.TryAdd(Codes.DaylightCut.Code)
            End If
        Else
            oPointArray(4) = corridorPoints.Add(oPointArray(3).Offset, oPointArray(3).Elevation, "")
            oPointArray(4).Codes.TryAdd(Codes.Daylight.Code)
            oPointArray(4).Codes.TryAdd(Codes.DaylightCut.Code)
            oPointArray(5) = corridorPoints.Add(oPointArray(3).Offset, oPointArray(3).Elevation, "")
            oPointArray(5).Codes.TryAdd(Codes.Daylight.Code)
            oPointArray(5).Codes.TryAdd(Codes.DaylightCut.Code)
        End If

        If Not (oTargetSurface1Id = Nothing) Then
            Try
                bAbove = corridorState.IsAboveSurface(oTargetSurface1Id, oCurrentAlignmentId, oTestPoint)
            Catch
                bAbove = False
            End Try
            If Not bAbove Then

                Try
                    oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetSurface1Id, oCurrentAlignmentId, oTestPoint, Not (vSide = Utilities.Left), vSurface1CutSlope)
                Catch
                    oIntersectionPointWithSurface = Nothing
                End Try
                'On Error GoTo ErrorHandler
                If Not oIntersectionPointWithSurface Is Nothing Then
                    oPointArray(6) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")
                    oPointArray(6).Codes.TryAdd(Codes.Daylight.Code)
                    oPointArray(6).Codes.TryAdd(Codes.DaylightCut.Code)
                    oLinkPointArray(0) = oPointArray(5)
                    oLinkPointArray(1) = oPointArray(6)
                    oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
                    oLinkArray(4).Codes.TryAdd(Codes.Daylight.Code)
                    oLinkArray(4).Codes.TryAdd(Codes.DaylightCut.Code)
                    If vPlaceMaterial = 0 Or vPlaceMaterial = 1 Then
                        If Math.Abs(vSurface1CutSlope) + 0.000001 > vSlopeLimit1 Then
                            dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vSurface1CutSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness1
                            End If
                            strMaterialName = vMaterialName1
                        ElseIf Math.Abs(vSurface1CutSlope) + 0.000001 > vSlopeLimit2 Then
                            dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vSurface1CutSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness2
                            End If
                            strMaterialName = vMaterialName2
                        ElseIf Math.Abs(vSurface1CutSlope) + 0.000001 > vSlopeLimit3 Then
                            dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vSurface1CutSlope))
                            If Utilities.GetVersionInt(corridorState) < 2011 Then
                                dMaterialThick = vMaterialThickness3
                            End If
                            strMaterialName = vMaterialName3
                        Else
                            dMaterialThick = -1.0#
                        End If
                        If dMaterialThick > 0.0# Then
                            oMaterialPt1 = corridorPoints.Add(oPointArray(5).Offset, oPointArray(5).Elevation - dMaterialThick, "")
                            oMaterialPt2 = corridorPoints.Add(oPointArray(6).Offset, oPointArray(6).Elevation - dMaterialThick, "")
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
                            oShapes.Add(oShapeLinkArray, strMaterialName)
                        Else
                            oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                        End If
                    Else
                        oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
                    End If
                Else
                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightMultipleSurface")
                    Exit Sub
                End If
            End If
        End If


AddOutputParameters:
        ' set output parameter
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", oIntersectionPointWithSurface.Offset)

        If Not oParam Is Nothing Then
            oParam.DisplayName = "10649"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Daylight Elevation", oIntersectionPointWithSurface.Elevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "10650"
            oParam.Access = ParamAccessType.Output
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("Surface1CutSlope", vSurface1CutSlope)
        oParamsDouble.Add("Surface1And2BenchWidth", vSurface1And2BenchWidth)
        oParamsDouble.Add("Surface1And2BenchSlope", vSurface1And2BenchSlope)
        oParamsDouble.Add("Surface2CutSlope", vSurface2CutSlope)
        oParamsDouble.Add("Surface2And3BenchWidth", vSurface2And3BenchWidth)
        oParamsDouble.Add("Surface2And3BenchSlope", vSurface2And3BenchSlope)
        oParamsDouble.Add("Surface3CutSlope", vSurface3CutSlope)
        oParamsDouble.Add("FillSlope", vFillSlope)
        oParamsLong.Add("PlaceMaterial", vPlaceMaterial)
        oParamsDouble.Add("MaterialThickness1", vMaterialThickness1)
        oParamsDouble.Add("MaterialThickness2", vMaterialThickness2)
        oParamsDouble.Add("MaterialThickness3", vMaterialThickness3)
        oParamsString.Add("MaterialName1", vMaterialName1)
        oParamsString.Add("MaterialName2", vMaterialName2)
        oParamsString.Add("MaterialName3", vMaterialName3)
        oParamsDouble.Add("SlopeLimit1", vSlopeLimit1)
        oParamsDouble.Add("SlopeLimit2", vSlopeLimit2)
        oParamsDouble.Add("SlopeLimit3", vSlopeLimit3)

    End Sub
End Class



