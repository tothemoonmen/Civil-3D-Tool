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



Public Class BasicSideSlopeCutDitch
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: BasicSideSlopeCutDitch
    '
    '   Description: Creates a cross-sectional representation of a corridor
    '                side slope with optional ditches at the bottom
    '                position of the cut slope.  Attachment origin is at
    '                the most inside portion of the side slope.
    '
    ' Logical Names: Name            Type     Optional   Default value    Description
    '                ------------------------------------------------------------------
    '                TargetDTM       Surface  no         none             Terrain to intersect side slope with
    '
    '    Parameters: Name            Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Side            long     yes        Right         specifies side to place SA on
    '                OmitDaylightLink long    yes        g_iFalse         Select whether to omit daylight link
    '                CutGrade        double   yes        0.50 (2 : 1)     cut condition grade
    '                FillGrade       double   yes        0.25 (4 : 1)     (-) fill condition grade
    '                ForeSlopeGrade  double   yes        0.25 (4 : 1)     (-) fore slope grade
    '                ForeSlopeWidth  double   yes        4.0              fore slope width
    '                BottomWidth     double   yes        2.0              ditch bottom width
    '                BackSlopeGrade  double   yes        0.25 (4 : 1)     back slope grade
    '                BackSlopeWidth  double   yes        4.0              back slope width
    '                RoundingOption  RoundingOption yes NoneType         Specifies to round off the daylight link at the catch point
    '                RoundingBy      RoundingBy     yes ByLength         specifies what  parameter is used for rounding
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
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const Side = Utilities.Right                          'Right
    Private Const OmitDaylightLink = 0               'False
    Private Const CutGradeDefault = 0.5
    Private Const FillGradeDefault = 0.25
    Private Const ForeSlopeGradeDefault = 0.25      '4:1 grade
    Private Const ForeslopeWidthDefault = 4.0#       '4 feet
    Private Const BottomWidthDefault = 2.0#          '2 feet
    Private Const BackSlopeGradeDefault = 0.25       '4:1 grade
    Private Const BackSlopeWidthDefault = 4.0#       '4 feet

    Private Const SumOfPoints = 5
    Private Const SumOfLinks = 4
    Private Const SumOfShapes = 0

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

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim paramLong As ParamLong
        paramLong = paramsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        paramLong.DisplayName = "890"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        ' Add the input parameters we use in this script
        paramsLong.Add(Utilities.Side, Side)
        paramsLong.Add("OmitDaylightLink", OmitDaylightLink)
        paramsDouble.Add("CutGrade", CutGradeDefault)
        paramsDouble.Add("FillGrade", FillGradeDefault)
        paramsDouble.Add("ForeSlopeGrade", ForeSlopeGradeDefault)
        paramsDouble.Add("ForeSlopeWidth", ForeslopeWidthDefault)
        paramsDouble.Add("BottomWidth", BottomWidthDefault)
        paramsDouble.Add("BackSlopeGrade", BackSlopeGradeDefault)
        paramsDouble.Add("BackSlopeWidth", BackSlopeWidthDefault)

        paramsLong.Add("RoundingOption", RoundingOption)
        paramsLong.Add("RoundingBy", RoundingBy)
        paramsLong.Add("RoundingTesselation", RoundingTesselation)
        paramsLong.Add("PlaceMaterial", PlaceMaterial)
        paramsDouble.Add("RoundingParameter", RoundingParameter)
        paramsDouble.Add("SlopeLimit1", SlopeLimit1)
        paramsDouble.Add("MaterialThickness1", MaterialThickness1)
        paramsDouble.Add("SlopeLimit2", SlopeLimit2)
        paramsDouble.Add("MaterialThickness2", MaterialThickness2)
        paramsDouble.Add("SlopeLimit3", SlopeLimit3)
        paramsDouble.Add("MaterialThickness3", MaterialThickness3)
        paramsString.Add("MaterialName1", MaterialName1)
        paramsString.Add("MaterialName2", MaterialName2)
        paramsString.Add("MaterialName3", MaterialName3)

    End Sub


    ' --------------------------------------------------------------------------
    ' Computes the SideSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsSurface As ParamSurfaceCollection
        paramsSurface = corridorState.ParamsSurface

        Dim paramsPoint As ParamPointCollection
        paramsPoint = corridorState.ParamsPoint

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString
        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim nSide As Long
        Try
            nSide = paramsLong.Value(Utilities.Side)
        Catch
            nSide = Side
        End Try
        Dim dFlip As Double
        dFlip = 1.0#
        If nSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        Dim nOmitDaylightLink As Long
        Try
            nOmitDaylightLink = paramsLong.Value("OmitDaylightLink")
        Catch
            nOmitDaylightLink = OmitDaylightLink
        End Try
        '---------------------------------------------------------
        ' SideSlope dimensions

        Dim vCutGrade As Double
        Try
            vCutGrade = paramsDouble.Value("CutGrade")
        Catch
            vCutGrade = CutGradeDefault
        End Try



        If vCutGrade < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "CutGrade", "BasicSideSlopeCutDitch")
            vCutGrade = CutGradeDefault
        End If

        Dim vFillGrade As Double
        Try
            vFillGrade = paramsDouble.Value("FillGrade")
        Catch
            vFillGrade = FillGradeDefault
        End Try


        If vFillGrade < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "FillGrade", "BasicSideSlopeCutDitch")
            vFillGrade = FillGradeDefault
        End If

        '---------------------------------------------------------
        ' Ditch dimensions

        Dim vForeSlopeGrade As Double
        Try
            vForeSlopeGrade = paramsDouble.Value("ForeSlopeGrade")
        Catch
            vForeSlopeGrade = ForeSlopeGradeDefault
        End Try


        If vForeSlopeGrade < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ForeSlopeGrade", "BasicSideSlopeCutDitch")
            vForeSlopeGrade = ForeSlopeGradeDefault
        End If

        Dim vForeSlopeWidth As Double
        Try
            vForeSlopeWidth = paramsDouble.Value("ForeSlopeWidth")
        Catch
            vForeSlopeWidth = ForeslopeWidthDefault
        End Try

        If vForeSlopeWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ForeSlopeWidth", "BasicSideSlopeCutDitch")
            vForeSlopeWidth = ForeslopeWidthDefault
        End If
        vForeSlopeWidth = dFlip * vForeSlopeWidth

        Dim vBottomWidth As Double
        Try
            vBottomWidth = paramsDouble.Value("BottomWidth")
        Catch
            vBottomWidth = BottomWidthDefault
        End Try

        If vBottomWidth < 0.0# Then
            Utilities.RecordError(corridorState, 0, "BottomWidth", "BasicSideSlopeCutDitch")
            vBottomWidth = BottomWidthDefault
        End If
        vBottomWidth = dFlip * vBottomWidth

        Dim vBackSlopeGrade As Double
        Try
            vBackSlopeGrade = paramsDouble.Value("BackSlopeGrade")
        Catch
            vBackSlopeGrade = BackSlopeGradeDefault
        End Try

        If vBackSlopeGrade < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BackSlopeGrade", "BasicSideSlopeCutDitch")
            vBackSlopeGrade = BackSlopeGradeDefault
        End If

        Dim vBackSlopeWidth As Double
        Try
            vBackSlopeWidth = paramsDouble.Value("BackSlopeWidth")
        Catch
            vBackSlopeWidth = BackSlopeWidthDefault
        End Try



        If vBackSlopeWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BackSlopeWidth", "BasicSideSlopeCutDitch")
            vBackSlopeWidth = BackSlopeWidthDefault
        End If
        vBackSlopeWidth = dFlip * vBackSlopeWidth

        If vForeSlopeGrade > 0.0# Then vForeSlopeGrade = -vForeSlopeGrade
        If vFillGrade > 0.0# Then vFillGrade = -vFillGrade

        'Get Rounding values:
        Dim vRoundingOption As Long
        Try
            vRoundingOption = paramsLong.Value("RoundingOption")
        Catch
            vRoundingOption = RoundingOption
        End Try

        Dim vRoundingBy As Long
        Try
            vRoundingBy = paramsLong.Value("RoundingBy")
        Catch
            vRoundingBy = RoundingBy
        End Try

        Dim vRoundingTesselation As Long
        Try
            vRoundingTesselation = paramsLong.Value("RoundingTesselation")
        Catch
            vRoundingTesselation = RoundingTesselation
        End Try


        If vRoundingTesselation <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingTesselation", "BasicSideSlopeCutDitch")
            vRoundingTesselation = RoundingTesselation
        ElseIf vRoundingTesselation > 10 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "RoundingTesselation", "BasicSideSlopeCutDitch")
            vRoundingTesselation = RoundingTesselation
        End If

        Dim vRoundingParameter As Double
        Try
            vRoundingParameter = paramsDouble.Value("RoundingParameter")
        Catch
            vRoundingParameter = RoundingParameter
        End Try
        If vRoundingParameter <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingParameter", "BasicSideSlopeCutDitch")
            vRoundingParameter = RoundingParameter
        End If

        'Get Material Values:
        Dim vPlaceMaterial As Long
        Try
            vPlaceMaterial = paramsLong.Value("PlaceMaterial")
        Catch
            vPlaceMaterial = PlaceMaterial
        End Try

        Dim vSlopeLimit1 As Double
        Try
            vSlopeLimit1 = paramsDouble.Value("SlopeLimit1")
        Catch
            vSlopeLimit1 = SlopeLimit1
        End Try

        Dim vSlopeLimit2 As Double
        Try
            vSlopeLimit2 = paramsDouble.Value("SlopeLimit2")
        Catch
            vSlopeLimit2 = SlopeLimit2
        End Try


        Dim vSlopeLimit3 As Double
        Try
            vSlopeLimit3 = paramsDouble.Value("SlopeLimit3")
        Catch
            vSlopeLimit3 = SlopeLimit3
        End Try



        If vSlopeLimit3 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "BasicSideSlopeCutDitch")
            vSlopeLimit3 = SlopeLimit3
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "BasicSideSlopeCutDitch")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "BasicSideSlopeCutDitch")
            vSlopeLimit1 = vSlopeLimit2
        End If

        Dim vMaterialThickness1 As Double
        Try
            vMaterialThickness1 = paramsDouble.Value("MaterialThickness1")
        Catch
            vMaterialThickness1 = MaterialThickness1
        End Try

        Dim vMaterialThickness2 As Double
        Try
            vMaterialThickness2 = paramsDouble.Value("MaterialThickness2")
        Catch
            vMaterialThickness2 = MaterialThickness2
        End Try


        Dim vMaterialThickness3 As Double
        Try
            vMaterialThickness3 = paramsDouble.Value("MaterialThickness3")
        Catch
            vMaterialThickness3 = MaterialThickness3
        End Try


        If vMaterialThickness1 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "BasicSideSlopeCutDitch")
            vMaterialThickness1 = MaterialThickness1
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "BasicSideSlopeCutDitch")
            vMaterialThickness2 = MaterialThickness2
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "BasicSideSlopeCutDitch")
            vMaterialThickness3 = MaterialThickness3
        End If

        Dim vMaterialName1 As String
        Try
            vMaterialName1 = paramsString.Value("MaterialName1")
        Catch
            vMaterialName1 = MaterialName1
        End Try


        Dim vMaterialName2 As String
        Try
            vMaterialName2 = paramsString.Value("MaterialName2")
        Catch
            vMaterialName2 = MaterialName2
        End Try


        Dim vMaterialName3 As String
        Try
            vMaterialName3 = paramsString.Value("MaterialName3")
        Catch
            vMaterialName3 = MaterialName3
        End Try

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert grade to tangent value
            vForeSlopeGrade = 1 / vForeSlopeGrade
            vBackSlopeGrade = 1 / vBackSlopeGrade
            vFillGrade = 1 / vFillGrade
            vCutGrade = 1 / vCutGrade

            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If

        '---------------------------------------------------------
        ' In layout mode, don't compute sideslope
        If (corridorState.Mode = CorridorMode.Layout) Then
            corridorState.LayoutModeDisplayType = CorridorLayoutModeDisplay.Sideslope
            corridorState.RecordError(CorridorError.CouldNotSolveInLayoutMode, CorridorErrorLevel.Informational, "", "", False)
            Exit Sub
        End If

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Dim oTargetDTMId As ObjectId
        Try
            oTargetDTMId = paramsSurface.Value("TargetDTM")
        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetDTM", "BasicSideSlopeCutDitch")
            Exit Sub
        End Try




        '---------------------------------------------------------
        ' pick up elevation from previously marked edge of
        ' pavement point, if one is there
        Dim dblElevationOffset As Double
        dblElevationOffset = 0.0#
        If Not paramsPoint Is Nothing Then
            Dim rwyPoint As ParamPoint
            Try
                rwyPoint = paramsPoint.Item("EDGEOFPAVEMENT")
                oOrigin.Elevation = rwyPoint.Elevation
                dblElevationOffset = oOrigin.Elevation - corridorState.CurrentElevation
            Catch
            End Try
        End If


        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        Dim bFillSituation As Boolean
        Try
            bFillSituation = corridorState.IsAboveSurface(oTargetDTMId, oCurrentAlignmentId, oOrigin)
        Catch
            bFillSituation = False
        End Try



        '---------------------------------------------------------
        ' Create the subassembly points and links

        '       On Error GoTo ErrorHandler

        Dim oPoints As PointCollection
        oPoints = corridorState.Points
        Dim oLinks As LinkCollection
        oLinks = corridorState.Links
        Dim oShapes As ShapeCollection
        oShapes = corridorState.Shapes
        Dim oPoint1 As Point = Nothing
        Dim oPoint2 As Point = Nothing
        Dim oPoint3 As Point = Nothing
        Dim oPoint4 As Point = Nothing
        Dim oPoint5 As Point = Nothing
        Dim oPoint6 As Point = Nothing
        Dim oLink As Link
        Dim oLink1 As Link
        Dim oLink2 As Link
        Dim oLink3 As Link
        Dim oPoint(1) As IPoint
        Dim oAnotherPoint(1) As IPoint

        Dim dX As Double
        Dim dy As Double
        dX = 0.0#
        dy = dblElevationOffset

        '        On Error GoTo ErrorHandler
        '---------------------------------------------------------
        ' Create the ditch if cut situation
        Dim dMaterialThick As Double
        Dim strMaterialName As String = ""
        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point
        Dim oLinkArray(0 To 3) As Link
        If Not bFillSituation Then

            ' fore slope
            oPoint1 = oPoints.Add(dX, dy, "")

            dX = dX + vForeSlopeWidth
            dy = dy + Abs(vForeSlopeWidth) * vForeSlopeGrade
            oPoint2 = oPoints.Add(dX, dy, Codes.DitchIn.Code)

            ' ditch bottom
            dX = dX + vBottomWidth
            oPoint3 = oPoints.Add(dX, dy, Codes.DitchOut.Code)

            ' back slope
            dX = dX + vBackSlopeWidth
            dy = dy + Abs(vBackSlopeWidth) * vBackSlopeGrade
            oPoint4 = oPoints.Add(dX, dy, Codes.HingeCut.Code)

            oPoint(0) = oPoint1
            oPoint(1) = oPoint2
            oLink1 = oLinks.Add(oPoint, Codes.Top.Code)
            oLink1.Codes.TryAdd(Codes.Slope_Link.Code)

            oPoint(0) = oPoint2
            oPoint(1) = oPoint3
            oLink2 = oLinks.Add(oPoint, Codes.Top.Code)
            oLink2.Codes.TryAdd(Codes.Datum.Code)
            oLink2.Codes.TryAdd(Codes.Ditch.Code)

            oPoint(0) = oPoint3
            oPoint(1) = oPoint4
            oLink3 = oLinks.Add(oPoint, Codes.Top.Code)
            oLink3.Codes.TryAdd(Codes.Slope_Link.Code)

            '---------------------------------------------------------
            ' Reset up projection ray origin
            oOrigin.Station = corridorState.CurrentStation
            oOrigin.Offset = oOrigin.Offset + dX
            oOrigin.Elevation = oOrigin.Elevation + dy

            '---------------------------------------------------------
            ' Recheck at outside of ditch to determine if in cut or fill situation
            Try
                bFillSituation = corridorState.IsAboveSurface(oTargetDTMId, oCurrentAlignmentId, oOrigin)
            Catch
                bFillSituation = False
            End Try

            If vPlaceMaterial = 0 Then 'all links need to be set material
                If Abs(vForeSlopeGrade) > vSlopeLimit1 Then
                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vForeSlopeGrade))
                    If nVersion < 2011 Then
                        dMaterialThick = vMaterialThickness1
                    End If
                    strMaterialName = vMaterialName1
                ElseIf Abs(vForeSlopeGrade) > vSlopeLimit2 Then
                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vForeSlopeGrade))
                    If nVersion < 2011 Then
                        dMaterialThick = vMaterialThickness2
                    End If
                    strMaterialName = vMaterialName2
                ElseIf Abs(vForeSlopeGrade) > vSlopeLimit3 Then
                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vForeSlopeGrade))
                    If nVersion < 2011 Then
                        dMaterialThick = vMaterialThickness3
                    End If
                    strMaterialName = vMaterialName3
                Else
                    dMaterialThick = -1.0#
                End If
                If dMaterialThick > 0.0# Then
                    oMaterialPt1 = oPoints.Add(oPoint1.Offset, oPoint1.Elevation - dMaterialThick, "")
                    oMaterialPt2 = oPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                    oLinkArray(0) = oLink1
                    oPoint(0) = oPoint2
                    oPoint(1) = oMaterialPt2
                    oLinkArray(1) = oLinks.Add(oPoint, "")
                    oPoint(0) = oMaterialPt2
                    oPoint(1) = oMaterialPt1
                    oLinkArray(2) = oLinks.Add(oPoint, Codes.Datum.Code)
                    oPoint(0) = oMaterialPt1
                    oPoint(1) = oPoint1
                    oLinkArray(3) = oLinks.Add(oPoint, "")
                    oShapes.Add(oLinkArray, strMaterialName)
                Else
                    oLink1.Codes.TryAdd(Codes.Datum.Code)
                End If

                If Abs(vBackSlopeGrade) > vSlopeLimit1 Then
                    dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vBackSlopeGrade))
                    If nVersion < 2011 Then
                        dMaterialThick = vMaterialThickness1
                    End If
                    strMaterialName = vMaterialName1
                ElseIf Abs(vBackSlopeGrade) > vSlopeLimit2 Then
                    dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vBackSlopeGrade))
                    If nVersion < 2011 Then
                        dMaterialThick = vMaterialThickness2
                    End If
                    strMaterialName = vMaterialName2
                ElseIf Abs(vBackSlopeGrade) > vSlopeLimit3 Then
                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vBackSlopeGrade))
                    If nVersion < 2011 Then
                        dMaterialThick = vMaterialThickness3
                    End If
                    strMaterialName = vMaterialName3
                Else
                    dMaterialThick = -1.0#
                End If
                If dMaterialThick > 0.0# Then
                    oMaterialPt1 = oPoints.Add(oPoint3.Offset, oPoint3.Elevation - dMaterialThick, "")
                    oMaterialPt2 = oPoints.Add(oPoint4.Offset, oPoint4.Elevation - dMaterialThick, "")
                    oLinkArray(0) = oLink3
                    oPoint(0) = oPoint4
                    oPoint(1) = oMaterialPt2
                    oLinkArray(1) = oLinks.Add(oPoint, "")
                    oPoint(0) = oMaterialPt2
                    oPoint(1) = oMaterialPt1
                    oLinkArray(2) = oLinks.Add(oPoint, Codes.Datum.Code)
                    oPoint(0) = oMaterialPt1
                    oPoint(1) = oPoint3
                    oLinkArray(3) = oLinks.Add(oPoint, "")
                    oShapes.Add(oLinkArray, strMaterialName)
                Else
                    oLink3.Codes.TryAdd(Codes.Datum.Code)
                End If
            Else
                oLink1.Codes.TryAdd(Codes.Datum.Code)
                oLink3.Codes.TryAdd(Codes.Datum.Code)
            End If
        End If

        '---------------------------------------------------------
        ' situation and set up projection ray slope
        Dim dSlope As Double
        If bFillSituation Then
            dSlope = 1.0# * vFillGrade
        Else
            dSlope = 1.0# * vCutGrade
        End If

        '---------------------------------------------------------
        ' Set up projection direction
        Dim bLookRight As Boolean
        If nSide = Utilities.Right Then
            bLookRight = True
        Else
            bLookRight = False
        End If

        '---------------------------------------------------------
        ' Compute the intersection with the surface
        Dim oLocation As IPoint
        Try
            oLocation = corridorState.IntersectSurface(oTargetDTMId, oCurrentAlignmentId, oOrigin, bLookRight, dSlope)
        Catch
            corridorState.RecordError(CorridorError.NoSideslopeIntersectFound, CorridorErrorLevel.AsWarning, "", "", True)
            Exit Sub
        End Try



        '---------------------------------------------------------
        ' Convert to subassembly local coordinates
        Dim dblOffset As Double
        dblOffset = oLocation.Offset - oOrigin.Offset + dX

        Dim dblHeightDifference As Double
        dblHeightDifference = oLocation.Elevation - oOrigin.Elevation + dy

        If bFillSituation Then
            oPoint1 = oPoints.Add(dX, dy, Codes.Hinge.Code)
            oPoint1.Codes.TryAdd(Codes.HingeFill.Code)
            ' if not omit daylight link, add daylight link.
            If nOmitDaylightLink = Utilities.IFalse Then
                If vRoundingOption = Utilities.RoundingOption.NoneType Then
                    oPoint2 = oPoints.Add(dblOffset, dblHeightDifference, Codes.Daylight.Code)
                    oPoint2.Codes.TryAdd(Codes.DaylightFill.Code)
                Else
                    oPoint3 = oPoints.Add(dblOffset, dblHeightDifference, "Before_Rounding")
                End If
            End If
        Else
            ' if not omit daylight link, add point.
            If nOmitDaylightLink = Utilities.IFalse Then
                If vRoundingOption = Utilities.RoundingOption.NoneType Then
                    oPoint5 = oPoints.Add(dblOffset, dblHeightDifference, Codes.Daylight.Code)
                    oPoint5.Codes.TryAdd(Codes.DaylightCut.Code)
                Else
                    oPoint6 = oPoints.Add(dblOffset, dblHeightDifference, "Before_Rounding")
                End If
            End If
        End If

        ' if not omit daylight link, add daylight link.
        Dim tesselatedPts() As IPoint
        ReDim tesselatedPts(vRoundingTesselation + 2)
        Dim nIndex As Integer
        Dim dTangentLength1 As Double
        Dim dSlope2 As Double
        Dim dTangentLength2 As Double

        If nOmitDaylightLink = Utilities.IFalse Then
            If Abs(dSlope) > vSlopeLimit1 Then
                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(dSlope))
                If nVersion < 2011 Then
                    dMaterialThick = vMaterialThickness1
                End If
                strMaterialName = vMaterialName1
            ElseIf Abs(dSlope) > vSlopeLimit2 Then
                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(dSlope))
                If nVersion < 2011 Then
                    dMaterialThick = vMaterialThickness2
                End If
                strMaterialName = vMaterialName2
            ElseIf Abs(dSlope) > vSlopeLimit3 Then
                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
                If nVersion < 2011 Then
                    dMaterialThick = vMaterialThickness3
                End If
                strMaterialName = vMaterialName3
            Else
                dMaterialThick = -1.0#
            End If

            If vRoundingOption <> Utilities.RoundingOption.NoneType Then
                'calculate dSlope2 and dTangentLength2 which is on the ground
                If bFillSituation Then
                    dTangentLength1 = Abs(oPoint3.Offset - oPoint1.Offset) * Abs(Cos(Atan(dSlope)))
                Else
                    dTangentLength1 = Abs(oPoint6.Offset - oPoint4.Offset) * Abs(Cos(Atan(dSlope)))
                End If

                Dim oSampleBeginPoint As New PointInMem
                Dim oSampleEndPoint As New PointInMem

                oSampleBeginPoint.Offset = oLocation.Offset
                oSampleBeginPoint.Elevation = oLocation.Elevation
                oSampleBeginPoint.Station = corridorState.CurrentStation

                oSampleEndPoint.Station = oSampleBeginPoint.Station
                If bLookRight Then
                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset + dTangentLength1
                Else
                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset - dTangentLength1
                End If
                Dim dEndSampleElevation As Double
                Utilities.CalcElevationOnSurface(oTargetDTMId, oCurrentAlignmentId, corridorState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                oSampleEndPoint.Elevation = dEndSampleElevation

                Dim arrSampledSectionLinks As SampledSectionLinkCollection
                arrSampledSectionLinks = corridorState.SampleSection(oTargetDTMId, oCurrentAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                Dim oSampledSectionLink As SampledSectionLink
                For Each oSampledSectionLink In arrSampledSectionLinks
                    oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                    oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                    Exit For
                Next

                dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

            End If

            If bFillSituation Then
                If vRoundingOption = Utilities.RoundingOption.NoneType Then
                    oPoint(0) = oPoint1
                    oPoint(1) = oPoint2
                    oLink = oLinks.Add(oPoint, Codes.Top.Code)
                    oLink.Codes.TryAdd(Codes.Daylight.Code) 'daylight
                    oLink.Codes.TryAdd(Codes.DaylightFill.Code) 'fill

                    If vPlaceMaterial <> 3 Then
                        If dMaterialThick > 0.0# Then
                            oMaterialPt1 = oPoints.Add(oPoint1.Offset, oPoint1.Elevation - dMaterialThick, "")
                            oMaterialPt2 = oPoints.Add(oPoint2.Offset, oPoint2.Elevation - dMaterialThick, "")
                            oLinkArray(0) = oLink
                            oPoint(0) = oPoint2
                            oPoint(1) = oMaterialPt2
                            oLinkArray(1) = oLinks.Add(oPoint, "")
                            oPoint(0) = oMaterialPt2
                            oPoint(1) = oMaterialPt1
                            oLinkArray(2) = oLinks.Add(oPoint, Codes.Datum.Code)
                            oPoint(0) = oMaterialPt1
                            oPoint(1) = oPoint1
                            oLinkArray(3) = oLinks.Add(oPoint, "")
                            oShapes.Add(oLinkArray, strMaterialName)
                        Else
                            oLink.Codes.TryAdd(Codes.Datum.Code)
                        End If
                    Else
                        oLink.Codes.TryAdd(Codes.Datum.Code)
                    End If

                Else 'begin rounding
                    Dim bSuccedd As Boolean
                    dTangentLength1 = Abs(oPoint3.Offset - oPoint1.Offset) * Abs(Cos(Atan(dSlope)))

                    bSuccedd = Utilities.GetRoundingCurve(oLocation, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                    CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, bLookRight, tesselatedPts)
                    If bSuccedd = False Then
                        Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "BasicSideSlopeCutDitch")
                        Exit Sub
                    Else
                        For nIndex = 0 To vRoundingTesselation + 1
                            dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset + dX
                            dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation + dy
                            If nIndex < vRoundingTesselation + 1 Then
                                tesselatedPts(nIndex) = oPoints.Add(dblOffset, dblHeightDifference, "")
                            Else
                                tesselatedPts(nIndex) = oPoints.Add(dblOffset, dblHeightDifference, Codes.Daylight.Code)
                                tesselatedPts(nIndex).Codes.TryAdd(Codes.DaylightFill.Code)
                            End If
                            If nIndex = 0 Then
                                oPoint(0) = oPoint1
                                oPoint(1) = tesselatedPts(0)
                            Else
                                oPoint(0) = tesselatedPts(nIndex - 1)
                                oPoint(1) = tesselatedPts(nIndex)
                            End If
                            oLink = oLinks.Add(oPoint, Codes.Top.Code)
                            oLink.Codes.TryAdd(Codes.Daylight.Code) 'daylight
                            oLink.Codes.TryAdd(Codes.DaylightFill.Code) 'fill
                            If vPlaceMaterial <> 3 Then
                                If dMaterialThick > 0.0# Then
                                    oMaterialPt1 = oPoints.Add(oPoint(0).Offset, oPoint(0).Elevation - dMaterialThick, "")
                                    oMaterialPt2 = oPoints.Add(oPoint(1).Offset, oPoint(1).Elevation - dMaterialThick, "")
                                    oLinkArray(0) = oLink
                                    oAnotherPoint(0) = oPoint(1)
                                    oAnotherPoint(1) = oMaterialPt2
                                    oLinkArray(1) = oLinks.Add(oAnotherPoint, "")
                                    oAnotherPoint(0) = oMaterialPt2
                                    oAnotherPoint(1) = oMaterialPt1
                                    oLinkArray(2) = oLinks.Add(oAnotherPoint, Codes.Datum.Code)
                                    oAnotherPoint(0) = oMaterialPt1
                                    oAnotherPoint(1) = oPoint(0)
                                    oLinkArray(3) = oLinks.Add(oAnotherPoint, "")
                                    oShapes.Add(oLinkArray, strMaterialName)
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
                If vRoundingOption = Utilities.RoundingOption.NoneType Then
                    oPoint(0) = oPoint4
                    oPoint(1) = oPoint5
                    oLink = oLinks.Add(oPoint, Codes.Top.Code)
                    oLink.Codes.TryAdd(Codes.Datum.Code)
                    oLink.Codes.TryAdd(Codes.Daylight.Code) 'daylight
                    oLink.Codes.TryAdd(Codes.DaylightCut.Code) 'cut

                    If (vPlaceMaterial = 0 Or vPlaceMaterial = 1) Then
                        If dMaterialThick > 0.0# Then
                            oMaterialPt1 = oPoints.Add(oPoint4.Offset, oPoint4.Elevation - dMaterialThick, "")
                            oMaterialPt2 = oPoints.Add(oPoint5.Offset, oPoint5.Elevation - dMaterialThick, "")
                            oLinkArray(0) = oLink
                            oPoint(0) = oPoint5
                            oPoint(1) = oMaterialPt2
                            oLinkArray(1) = oLinks.Add(oPoint, "")
                            oPoint(0) = oMaterialPt2
                            oPoint(1) = oMaterialPt1
                            oLinkArray(2) = oLinks.Add(oPoint, Codes.Datum.Code)
                            oPoint(0) = oMaterialPt1
                            oPoint(1) = oPoint4
                            oLinkArray(3) = oLinks.Add(oPoint, "")
                            oShapes.Add(oLinkArray, strMaterialName)
                        Else
                            oLink.Codes.TryAdd(Codes.Datum.Code)
                        End If
                    Else
                        oLink.Codes.TryAdd(Codes.Datum.Code)
                    End If

                Else 'begin rounding
                    Dim bSuccedd As Boolean
                    dTangentLength1 = Abs(oPoint6.Offset - oPoint4.Offset) * Abs(Cos(Atan(dSlope)))
                    bSuccedd = Utilities.GetRoundingCurve(oLocation, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                    CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, bLookRight, tesselatedPts)
                    If bSuccedd = False Then
                        Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "BasicSideSlopeCutDitch")
                        Exit Sub
                    Else
                        For nIndex = 0 To vRoundingTesselation + 1
                            dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset + dX
                            dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation + dy
                            If nIndex < vRoundingTesselation + 1 Then
                                tesselatedPts(nIndex) = oPoints.Add(dblOffset, dblHeightDifference, "")
                            Else
                                tesselatedPts(nIndex) = oPoints.Add(dblOffset, dblHeightDifference, Codes.Daylight.Code)
                                tesselatedPts(nIndex).Codes.TryAdd(Codes.DaylightCut.Code)
                            End If
                            If nIndex = 0 Then
                                oPoint(0) = oPoint4
                                oPoint(1) = tesselatedPts(0)
                            Else
                                oPoint(0) = tesselatedPts(nIndex - 1)
                                oPoint(1) = tesselatedPts(nIndex)
                            End If
                            oLink = oLinks.Add(oPoint, Codes.Top.Code)
                            oLink.Codes.TryAdd(Codes.Daylight.Code) 'daylight
                            oLink.Codes.TryAdd(Codes.DaylightCut.Code) 'cut

                            If (vPlaceMaterial = 0 Or vPlaceMaterial = 1) Then
                                If dMaterialThick > 0.0# Then
                                    oMaterialPt1 = oPoints.Add(oPoint(0).Offset, oPoint(0).Elevation - dMaterialThick, "")
                                    oMaterialPt2 = oPoints.Add(oPoint(1).Offset, oPoint(1).Elevation - dMaterialThick, "")
                                    oLinkArray(0) = oLink
                                    oAnotherPoint(0) = oPoint(1)
                                    oAnotherPoint(1) = oMaterialPt2
                                    oLinkArray(1) = oLinks.Add(oAnotherPoint, "")
                                    oAnotherPoint(0) = oMaterialPt2
                                    oAnotherPoint(1) = oMaterialPt1
                                    oLinkArray(2) = oLinks.Add(oAnotherPoint, Codes.Datum.Code)
                                    oAnotherPoint(0) = oMaterialPt1
                                    oAnotherPoint(1) = oPoint(0)
                                    oLinkArray(3) = oLinks.Add(oAnotherPoint, "")
                                    oShapes.Add(oLinkArray, strMaterialName)
                                Else
                                    oLink.Codes.TryAdd(Codes.Datum.Code)
                                End If
                            Else
                                oLink.Codes.TryAdd(Codes.Datum.Code)
                            End If

                        Next nIndex
                    End If
                End If
            End If
        End If

        '---------------------------------------------------------
        ' Create the subassembly shapes

        ' There are no closed shapes for this subassembly

        '---------------------------------------------------------
        ' If fill situation we don't want to process any further
        ' subassemblies in this group.  If it is a cut situation
        ' we may want to process more subassemblies as the user
        ' might want to put a ditch in at the top of a fill slope
        '    If bFillSituation Then
        '        corridorState.RecordError AeccCorridorError.aeccCorridorErrorStopProcessingGroup
        '    End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsLong.Add(Utilities.Side, nSide)
        paramsLong.Add("OmitDaylightLink", nOmitDaylightLink)
        paramsDouble.Add("ForeSlopeWidth", Math.Abs(vForeSlopeWidth))
        paramsDouble.Add("BottomWidth", Math.Abs(vBottomWidth))
        paramsDouble.Add("BackSlopeWidth", Math.Abs(vBackSlopeWidth))
        paramsLong.Add("RoundingOption", vRoundingOption)
        paramsLong.Add("RoundingBy", vRoundingBy)
        paramsLong.Add("RoundingTesselation", vRoundingTesselation)
        paramsLong.Add("PlaceMaterial", vPlaceMaterial)
        paramsDouble.Add("RoundingParameter", vRoundingParameter)
        paramsDouble.Add("MaterialThickness1", vMaterialThickness1)
        paramsDouble.Add("MaterialThickness2", vMaterialThickness2)
        paramsDouble.Add("MaterialThickness3", vMaterialThickness3)
        paramsString.Add("MaterialName1", vMaterialName1)
        paramsString.Add("MaterialName2", vMaterialName2)
        paramsString.Add("MaterialName3", vMaterialName3)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert tangent value to grade
            vForeSlopeGrade = 1 / vForeSlopeGrade
            vBackSlopeGrade = 1 / vBackSlopeGrade
            vFillGrade = 1 / vFillGrade
            vCutGrade = 1 / vCutGrade
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If
        paramsDouble.Add("ForeSlopeGrade", -vForeSlopeGrade)
        paramsDouble.Add("BackSlopeGrade", vBackSlopeGrade)
        paramsDouble.Add("CutGrade", vCutGrade)
        paramsDouble.Add("FillGrade", -vFillGrade)
        paramsDouble.Add("SlopeLimit1", vSlopeLimit1)
        paramsDouble.Add("SlopeLimit2", vSlopeLimit2)
        paramsDouble.Add("SlopeLimit3", vSlopeLimit3)

    End Sub
End Class
