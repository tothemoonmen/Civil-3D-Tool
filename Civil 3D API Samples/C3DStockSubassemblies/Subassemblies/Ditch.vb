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


Public Class Ditch
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: Ditch
    '
    '   Description: The Ditch subassembly is used to insert a flat or v-shaped ditch with  user defined horizontal and vertical control parameters.  The ditch also can include optional lining material. 
    '
    ' Logical Names: Name                   Type       Optional   Default value    Description
    '                --------------------------------------------------------------
    '                DitchInnerEdgeAlignment    Alignment    yes         none             May be used to override the fixed width of the foreslope buffer.
    '                DitchOuterEdgeAlignment    Alignment    yes         none             May be used to override the fixed width of the backslope buffer.
    '                DitchBottomProfile         Profile      yes         none             May be used to override the fixed foreslope and backslope widths.
    '                TargetSurface              Surface      yes         none             Surface used to check if ditch is in cut or fill
    ' Input Parameters: Name               Type     Optional    Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                               long    no          Utilities.Right         Indicates which side the subassembly is inserted towards.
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
    '                None

    ' --------------------------------------------------------------------------
    Private Enum IncludeDitchTypes ' Include Ditch types supported
        kCutFill = 0
        kCut = 1
        kFill = 2
    End Enum

    ' Default values for input parameters
    Private Const SideDefault = Utilities.Right
    Private Const IncludeDitchDefault = IncludeDitchTypes.kCutFill
    Private Const DitchWidthDefault = 3
    Private Const DitchDepthDefault = 3
    Private Const ForeslopeSlopeDefault = 0.25
    Private Const ForeslopeBufferWidthDefault = 3
    Private Const ForeslopeBufferSlopeDefault = -0.1667
    Private Const BackslopeSlopeDefault = 0.25
    Private Const BackslopeBufferWidthDefault = 3
    Private Const BackslopeBufferSlopeDefault = 0.1667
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

        oParamLong = oParamsLong.Add("DitchInnerEdgeAlignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10590"

        oParamLong = oParamsLong.Add("DitchOuterEdgeAlignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10591"

        oParamLong = oParamsLong.Add("DitchBottomProfile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "10592"

        oParamLong = oParamsLong.Add("TargetSurface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "10593"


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
        oParamsLong.Add("IncludeDitch", IncludeDitchDefault)
        oParamsDouble.Add("DitchWidth", DitchWidthDefault)
        oParamsDouble.Add("DitchDepth", DitchDepthDefault)
        oParamsDouble.Add("ForeslopeSlope", ForeslopeSlopeDefault)
        oParamsDouble.Add("ForeslopeBufferWidth", ForeslopeBufferWidthDefault)
        oParamsDouble.Add("ForeslopeBufferSlope", ForeslopeBufferSlopeDefault)
        oParamsDouble.Add("BackslopeSlope", BackslopeSlopeDefault)
        oParamsDouble.Add("BackslopeBufferWidth", BackslopeBufferWidthDefault)
        oParamsDouble.Add("BackslopeBufferSlope", BackslopeBufferSlopeDefault)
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

        Dim vIncludeDitch As Integer
        Try
            vIncludeDitch = oParamsLong.Value("IncludeDitch")
        Catch
            vIncludeDitch = IncludeDitchDefault
        End Try

        Dim vDitchWidth As Double
        Try
            vDitchWidth = oParamsDouble.Value("DitchWidth")
        Catch
            vDitchWidth = DitchWidthDefault
        End Try

        Dim vDitchDepth As Double
        Try
            vDitchDepth = oParamsDouble.Value("DitchDepth")
        Catch
            vDitchDepth = DitchDepthDefault
        End Try

        Dim vForeslopeSlope As Double
        Try
            vForeslopeSlope = oParamsDouble.Value("ForeslopeSlope")
        Catch
            vForeslopeSlope = ForeslopeSlopeDefault
        End Try

        Dim vForeslopeBufferWidth As Double
        Try
            vForeslopeBufferWidth = oParamsDouble.Value("ForeslopeBufferWidth")
        Catch
            vForeslopeBufferWidth = ForeslopeBufferWidthDefault
        End Try

        Dim vForeslopeBufferSlope As Double
        Try
            vForeslopeBufferSlope = oParamsDouble.Value("ForeslopeBufferSlope")
        Catch
            vForeslopeBufferSlope = ForeslopeBufferSlopeDefault
        End Try

        Dim vBackslopeSlope As Double
        Try
            vBackslopeSlope = oParamsDouble.Value("BackslopeSlope")
        Catch
            vBackslopeSlope = BackslopeSlopeDefault
        End Try

        Dim vBackslopeBufferWidth As Double
        Try
            vBackslopeBufferWidth = oParamsDouble.Value("BackslopeBufferWidth")
        Catch
            vBackslopeBufferWidth = BackslopeBufferWidthDefault
        End Try

        Dim vBackslopeBufferSlope As Double
        Try
            vBackslopeBufferSlope = oParamsDouble.Value("BackslopeBufferSlope")
        Catch
            vBackslopeBufferSlope = BackslopeBufferSlopeDefault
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "Ditch")
            vSlopeLimit3 = SlopeLimit3Default
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "Ditch")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "Ditch")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "Ditch")
            vMaterialThickness1 = MaterialThickness1Default
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "Ditch")
            vMaterialThickness2 = MaterialThickness2Default
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "Ditch")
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
        If vDitchWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vDitchWidth", "Ditch")
            vDitchWidth = DitchWidthDefault
        End If

        If vDitchDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vDitchDepth", "Ditch")
            vDitchDepth = DitchDepthDefault
        End If

        If vForeslopeSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vForeslopeSlope", "Ditch")
            vForeslopeSlope = ForeslopeSlopeDefault
        End If

        If vForeslopeBufferWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vForeslopeBufferWidth", "Ditch")
            vForeslopeBufferWidth = ForeslopeBufferWidthDefault
        End If

        'Foreslope buffer slope type is numeric, it can be positive or negative
        If vForeslopeBufferSlope = 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "vForeslopeBufferSlope", "Ditch")
            vForeslopeBufferSlope = ForeslopeBufferSlopeDefault
        End If

        If vBackslopeSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vBackslopeSlope", "Ditch")
            vBackslopeSlope = BackslopeSlopeDefault
        End If

        If vBackslopeBufferWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vBackslopeBufferWidth", "Ditch")
            vBackslopeBufferWidth = BackslopeBufferWidthDefault
        End If

        'Backslope buffer slope type is numeric, it can be positive or negative
        If vBackslopeBufferSlope = 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "vBackslopeBufferSlope", "Ditch")
            vBackslopeBufferSlope = BackslopeBufferSlopeDefault
        End If

        If vSlopeLimit1 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit1", "Ditch")
            vSlopeLimit1 = SlopeLimit1Default
        End If

        If vMaterialThickness1 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness1", "Ditch")
            vMaterialThickness1 = MaterialThickness1Default
        End If

        If vSlopeLimit2 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit2", "Ditch")
            vSlopeLimit2 = SlopeLimit2Default
        End If

        If vMaterialThickness2 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness2", "Ditch")
            vMaterialThickness2 = MaterialThickness2Default
        End If

        If vSlopeLimit3 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vSlopeLimit3", "Ditch")
            vSlopeLimit3 = SlopeLimit3Default
        End If

        If vMaterialThickness3 <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "vMaterialThickness3", "Ditch")
            vMaterialThickness3 = MaterialThickness3Default
        End If
        '*********************************************************
        'On Error GoTo ErrorHandler


        '---------------------------------------------------------
        ' Get alignment we're currently working from
        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

        '---------------------------------------------------------
        ' Get surface 
        Dim oTargetSurfaceId As ObjectId
        If corridorState.Mode <> CorridorMode.Layout Then

            Try
                oTargetSurfaceId = paramsSurface.Value("TargetSurface")
            Catch
                'Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetSurface", "Ditch")
                oTargetSurfaceId = Nothing
            End Try
        End If

        Dim offsetTarget As WidthOffsetTarget 'width or offset target
        offsetTarget = Nothing
        Dim outerEdgeoffsetTarget As WidthOffsetTarget
        outerEdgeoffsetTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double
        Dim bNumericWidth As Boolean
        bNumericWidth = True
        Dim dTempOffset As Double
        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                offsetTarget = oParamsOffsetTarget.Value("DitchInnerEdgeAlignment")
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, _
                                                             oOrigin.Station, _
                                                             offsetTarget, _
                                                             Utilities.GetSide(vSide), _
                                                             dTempOffset, _
                                                             dXOnTarget, dYOnTarget) Then
                    Dim dInnerEdgeWidth As Double
                    If ((vSide = Utilities.Right And dTempOffset > oOrigin.Offset) Or (vSide = Utilities.Left And dTempOffset < oOrigin.Offset)) Then
                        dInnerEdgeWidth = dTempOffset - oOrigin.Offset
                        If dInnerEdgeWidth > 0 Then
                            vForeslopeBufferWidth = dInnerEdgeWidth
                        Else
                            ' if given alignment is in bad position, report warning information.
                            Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "DitchInnerEdgeAlignment", "Ditch")
                        End If
                    Else
                        ' given alignment is in bad position
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "DitchInnerEdgeAlignment", "Ditch")
                    End If
                End If
            Catch
            End Try
            Try
                outerEdgeoffsetTarget = oParamsOffsetTarget.Value("DitchOuterEdgeAlignment")
                bNumericWidth = False
            Catch
            End Try
        End If

        ' -------------------------------------------------------------------------------
        ' see if a profile was given for the Ditch Elevation

        Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
        Dim dDitchElevation As Double
        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                elevationTarget = oParamsElevationTarget.Value("DitchBottomProfile")
            Catch
                elevationTarget = Nothing
            End Try

            If Not elevationTarget Is Nothing Then
                Try
                    dDitchElevation = elevationTarget.GetElevation(oCurrentAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    Dim dDitchDepth As Double
                    'here, vForeslopeBufferSlope has sign, positive means upward and negative means downward
                    dDitchDepth = oOrigin.Elevation - dDitchElevation + vForeslopeBufferWidth * vForeslopeBufferSlope
                    If dDitchDepth > 0 Then
                        vDitchDepth = dDitchDepth
                    Else
                        ' if given profile is in bad position, report warning information.
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "DitchBottomProfile", "Ditch")
                    End If

                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "DitchBottomProfile", "Ditch")
                End Try
            End If
        End If

        If Not bNumericWidth Then
            If True = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, _
                                                         oOrigin.Station, _
                                                         outerEdgeoffsetTarget, _
                                                         Utilities.GetSide(vSide), _
                                                         dTempOffset, _
                                                         dXOnTarget, dYOnTarget) Then
                If ((vSide = Utilities.Right And dTempOffset > oOrigin.Offset) Or (vSide = Utilities.Left And dTempOffset < oOrigin.Offset)) Then
                    Dim dOuterEdgeWidth As Double
                    dOuterEdgeWidth = dTempOffset - oOrigin.Offset - vForeslopeBufferWidth - vDitchDepth / vForeslopeSlope - vDitchDepth / vBackslopeSlope - vDitchWidth
                    If dOuterEdgeWidth > 0 Then
                        vBackslopeBufferWidth = dOuterEdgeWidth
                    Else
                        ' if given alignment is in bad position, report warning information.
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "DitchOuterEdgeAlignment", "Ditch")
                    End If
                Else
                    ' if given alignment is in bad position, report warning information.
                    Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "DitchOuterEdgeAlignment", "Ditch")
                End If
            End If
        End If

        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        Dim testPoint As New PointInMem
        testPoint.Station = oOrigin.Station
        testPoint.Offset = dFlip * (vForeslopeBufferWidth + vDitchDepth / vForeslopeSlope) + oOrigin.Offset
        testPoint.Elevation = vForeslopeBufferWidth * vForeslopeBufferSlope - vDitchDepth + oOrigin.Elevation
        Dim eFilOrCut As Utilities.FillOrCut
        eFilOrCut = Utilities.FillOrCut.UndefinedSituation
        If corridorState.Mode <> CorridorMode.Layout Then
            If Not (oTargetSurfaceId = Nothing) Then
                Try
                    If (True = corridorState.IsAboveSurface(oTargetSurfaceId, oCurrentAlignmentId, testPoint)) Then
                        eFilOrCut = Utilities.FillOrCut.FillSituation
                    Else
                        eFilOrCut = Utilities.FillOrCut.CutSituation
                    End If
                Catch
                End Try
            End If

            Dim bIncludeDitch As Boolean = True
            If (eFilOrCut = Utilities.FillOrCut.CutSituation And vIncludeDitch = IncludeDitchTypes.kFill) Or (eFilOrCut = Utilities.FillOrCut.FillSituation And vIncludeDitch = IncludeDitchTypes.kCut) Then
                bIncludeDitch = False
            End If
            If Not bIncludeDitch Then
                ' in this case, we should omit the ditch, so every points are arranged on one point
                vForeslopeBufferWidth = 0
                vDitchDepth = 0
                vDitchWidth = 0
                vBackslopeBufferWidth = 0
            End If
        End If
        '---------------------------------------------------------
        ' Create the subassembly points & links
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

        dHorzArray(1) = 0.0
        dVertArray(1) = 0.0
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        dHorzArray(2) = dHorzArray(1) + dFlip * vForeslopeBufferWidth
        'According to spec, vForeSlopeBufferSlope is always downwards
        dVertArray(2) = dVertArray(1) - vForeslopeBufferWidth * Abs(vForeslopeBufferSlope)
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.Hinge.Code)
        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        If corridorState.Mode <> CorridorMode.Layout And vPlaceMaterial = 0 And vForeslopeBufferWidth > 0 Then
            If Math.Abs(vForeslopeBufferSlope) + 0.000001 > vSlopeLimit1 Then
                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vForeslopeBufferSlope))
                If Utilities.GetVersionInt(corridorState) < 2011 Then
                    dMaterialThick = vMaterialThickness1
                End If
                strMaterialName = vMaterialName1
            ElseIf Math.Abs(vForeslopeBufferSlope) + 0.000001 > vSlopeLimit2 Then
                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vForeslopeBufferSlope))
                If Utilities.GetVersionInt(corridorState) < 2011 Then
                    dMaterialThick = vMaterialThickness2
                End If
                strMaterialName = vMaterialName2
            ElseIf Math.Abs(vForeslopeBufferSlope) + 0.000001 > vSlopeLimit3 Then
                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vForeslopeBufferSlope))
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
        dHorzArray(3) = dHorzArray(2) + dFlip * vDitchDepth / vForeslopeSlope
        dVertArray(3) = dVertArray(2) - vDitchDepth
        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.DitchIn.Code)

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLinkArray(1).Codes.TryAdd(Codes.Slope_Link.Code)
        If corridorState.Mode <> CorridorMode.Layout And vPlaceMaterial = 0 And vDitchDepth > 0 Then
            If Math.Abs(vForeslopeSlope) + 0.000001 > vSlopeLimit1 Then
                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vForeslopeSlope))
                If Utilities.GetVersionInt(corridorState) < 2011 Then
                    dMaterialThick = vMaterialThickness1
                End If
                strMaterialName = vMaterialName1
            ElseIf Math.Abs(vForeslopeSlope) + 0.000001 > vSlopeLimit2 Then
                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vForeslopeSlope))
                If Utilities.GetVersionInt(corridorState) < 2011 Then
                    dMaterialThick = vMaterialThickness2
                End If
                strMaterialName = vMaterialName2
            ElseIf Math.Abs(vForeslopeSlope) + 0.000001 > vSlopeLimit3 Then
                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vForeslopeSlope))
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

        dHorzArray(4) = dHorzArray(3) + dFlip * vDitchWidth
        dVertArray(4) = dVertArray(3)
        oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.DitchOut.Code)
        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
        oLinkArray(2).Codes.TryAdd(Codes.Ditch.Code)

        dHorzArray(5) = dHorzArray(4) + dFlip * vDitchDepth / vBackslopeSlope
        dVertArray(5) = dVertArray(4) + vDitchDepth
        oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.Hinge.Code)
        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLinkArray(3).Codes.TryAdd(Codes.Slope_Link.Code)
        If corridorState.Mode <> CorridorMode.Layout And vPlaceMaterial = 0 And vDitchDepth > 0 Then
            If Math.Abs(vBackslopeSlope) + 0.000001 > vSlopeLimit1 Then
                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vBackslopeSlope))
                If Utilities.GetVersionInt(corridorState) < 2011 Then
                    dMaterialThick = vMaterialThickness1
                End If
                strMaterialName = vMaterialName1
            ElseIf Math.Abs(vBackslopeSlope) + 0.000001 > vSlopeLimit2 Then
                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vBackslopeSlope))
                If Utilities.GetVersionInt(corridorState) < 2011 Then
                    dMaterialThick = vMaterialThickness2
                End If
                strMaterialName = vMaterialName2
            ElseIf Math.Abs(vBackslopeSlope) + 0.000001 > vSlopeLimit3 Then
                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vBackslopeSlope))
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
        dHorzArray(6) = dHorzArray(5) + dFlip * vBackslopeBufferWidth
        'According to spec, the backslope buffer slope is always upwards
        dVertArray(6) = dVertArray(5) + vBackslopeBufferWidth * Abs(vBackslopeBufferSlope)
        oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")
        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        If corridorState.Mode <> CorridorMode.Layout And vPlaceMaterial = 0 And vBackslopeBufferWidth > 0 Then
            If Math.Abs(vBackslopeBufferSlope) + 0.000001 > vSlopeLimit1 Then
                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vBackslopeBufferSlope))
                If Utilities.GetVersionInt(corridorState) < 2011 Then
                    dMaterialThick = vMaterialThickness1
                End If
                strMaterialName = vMaterialName1
            ElseIf Math.Abs(vBackslopeBufferSlope) + 0.000001 > vSlopeLimit2 Then
                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vBackslopeBufferSlope))
                If Utilities.GetVersionInt(corridorState) < 2011 Then
                    dMaterialThick = vMaterialThickness2
                End If
                strMaterialName = vMaterialName2
            ElseIf Math.Abs(vBackslopeBufferSlope) + 0.000001 > vSlopeLimit3 Then
                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vBackslopeBufferSlope))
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

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsLong.Add("IncludeDitch", vIncludeDitch)
        oParamsDouble.Add("DitchWidth", vDitchWidth)
        oParamsDouble.Add("DitchDepth", vDitchDepth)
        oParamsDouble.Add("ForeslopeSlope", vForeslopeSlope)
        oParamsDouble.Add("ForeslopeBufferWidth", vForeslopeBufferWidth)
        oParamsDouble.Add("ForeslopeBufferSlope", vForeslopeBufferSlope)
        oParamsDouble.Add("BackslopeSlope", vBackslopeSlope)
        oParamsDouble.Add("BackslopeBufferWidth", vBackslopeBufferWidth)
        oParamsDouble.Add("BackslopeBufferSlope", vBackslopeBufferSlope)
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


