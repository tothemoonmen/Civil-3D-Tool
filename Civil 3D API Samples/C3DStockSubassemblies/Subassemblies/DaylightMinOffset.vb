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
Imports System.Math




Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager


Public Class DaylightMinOffset
    Inherits SATemplate

    ' *************************************************************************
    '          Name: DaylightMinOffset
    '
    ' Description: The DaylightMinOffset subassembly inserts a link that daylights to a target surface at
    '              a user-defined cut or fill slope.  If necessary, the slope is adjusted to keep the daylight point
    '              beyond a minimum offset from the baseline.
    '
    ' Logical Names: Name          Type      Optional   Default value  Description
    '                ----------------------------------------------------------------
    '                TargetDTM     Surface   no         none           Name of the daylighting surface
    '                TargetHA      Alignment yes        none           May be used to override the fixed Min Offset and tie the minimum offset to an offset alignment.
    '
    ' Parameters:    Name           Type     Optional    Default Value Description
    '                --------------------------------------------------------------
    '                Side           long     no          g_iRight        Indicates which side the subassembly is inserted towards.
    '                CutSlope       double   no          4.0           The x : 1 slope for normal daylighting in cut conditions.
    '                FillSlope      double   no          4.0           The x : 1 slope for normal daylighting in fill conditions.
    '                MinOffset      double   yes         10.0           The minimum allowable offset for the daylight point.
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
    ' input parameters' default value
    Private Const SideDefault = Utilities.Right
    Private Const CutSlopeDefault = 0.25
    Private Const FillSlopeDefault = 0.25
    Private Const MinOffsetDefault = 10.0#

    ' only used for layout mode's implementation
    Private Const LayoutModeDistanceFeet = 10.0#
    Private Const LayoutModeDistanceMeters = 3.0#

    '---------------------------------------------------------
    ' Determine if in cut or fill situation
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


    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)

        Try
            ' Retrieve parameter buckets from the corridor state
            Dim paramsLong As ParamLongCollection
            paramsLong = corridorState.ParamsLong

            ' Add the logical names we use in this script
            Dim paramLong As ParamLong
            paramLong = ParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
            paramLong.DisplayName = "1790"

            paramLong = paramsLong.Add("TargetHA", ParamLogicalNameType.OffsetTarget)
            ParamLong.DisplayName = "1791"

        Catch e As Exception
            Utilities.RecordError(corridorState, e)
        End Try

    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        Try
            ' Retrieve parameter buckets from the corridor state
            Dim paramsDouble As ParamDoubleCollection
            paramsDouble = corridorState.ParamsDouble

            ' Add the input parameters we use in this script
            Dim paramsLong As ParamLongCollection
            paramsLong = corridorState.ParamsLong

            Dim paramsString As ParamStringCollection
            paramsString = corridorState.ParamsString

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

            paramsLong.Add(Utilities.Side, SideDefault)
            paramsDouble.Add("CutSlope", CutSlopeDefault)
            paramsDouble.Add("FillSlope", FillSlopeDefault)
            paramsDouble.Add("MinOffset", MinOffsetDefault)

        Catch e As Exception
            Utilities.RecordError(corridorState, e)
        End Try

    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        Try
            ' This macro does not provide any output parameters

            ' Retrieve parameter buckets from the corridor state
            Dim paramsDouble As ParamDoubleCollection
            paramsDouble = corridorState.ParamsDouble

            ' Add the output parameters we use in this script
            Dim param As IParam

            param = paramsDouble.Add("Daylight Offset", 0)
            param.DisplayName = "1780"
            If Not param Is Nothing Then param.Access = ParamAccessType.Output

            param = paramsDouble.Add("Daylight Elevation", 0)
            param.DisplayName = "1781"
            If Not param Is Nothing Then param.Access = ParamAccessType.Output

        Catch e As Exception
            Utilities.RecordError(corridorState, e)
        End Try

    End Sub

    ' main entry function, find Daylight Point, generate link.
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsSurface As ParamSurfaceCollection
        paramsSurface = corridorState.ParamsSurface

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString
        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim side As Object
        Try
            side = paramsLong.Value(Utilities.Side)
        Catch
            side = SideDefault
        End Try


        Dim flip As Double
        flip = 1.0#
        If side = Utilities.Left Then
            flip = -1.0#
        End If

        '---------------------------------------------------------
        ' SideSlope dimensions

        Dim cutSlope As Object
        Try
            cutSlope = paramsDouble.Value("CutSlope")
        Catch
            cutSlope = CutSlopeDefault
        End Try

        If cutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "CutSlope", "DaylightMinOffset")
            cutSlope = CutSlopeDefault
        End If

        Dim fillSlope As Object
        Try
            fillSlope = paramsDouble.Value("FillSlope")
        Catch
            fillSlope = FillSlopeDefault
        End Try

        If fillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FillSlope", "DaylightMinOffset")
            fillSlope = FillSlopeDefault
        End If

        Dim minOffset As Object
        Try
            minOffset = paramsDouble.Value("MinOffset")
        Catch
            minOffset = MinOffsetDefault * flip
        End Try
        minOffset = Abs(minOffset) * flip ' minOffset > 0

        'Get Rounding values:
        Dim vRoundingOption As Object
        Try
            vRoundingOption = paramsLong.Value("RoundingOption")
        Catch
            vRoundingOption = RoundingOption
        End Try


        Dim vRoundingBy As Object
        Try
            vRoundingBy = paramsLong.Value("RoundingBy")
        Catch
            vRoundingBy = RoundingBy
        End Try


        Dim vRoundingTesselation As Object
        Try
            vRoundingTesselation = paramsLong.Value("RoundingTesselation")
        Catch
            vRoundingTesselation = RoundingTesselation
        End Try

        If vRoundingTesselation <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingTesselation", "DaylightMinOffset")
            vRoundingTesselation = RoundingTesselation
        ElseIf vRoundingTesselation > 10 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "RoundingTesselation", "DaylightMinOffset")
            vRoundingTesselation = RoundingTesselation
        End If

        Dim vRoundingParameter As Object
        Try
            vRoundingParameter = paramsDouble.Value("RoundingParameter")
        Catch
            vRoundingParameter = RoundingParameter
        End Try

        If vRoundingParameter <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingParameter", "DaylightMinOffset")
            vRoundingParameter = RoundingParameter
        End If

        'Get Material Values:
        Dim vPlaceMaterial As Object
        Try
            vPlaceMaterial = paramsLong.Value("PlaceMaterial")
        Catch
            vPlaceMaterial = PlaceMaterial
        End Try


        Dim vSlopeLimit1 As Object
        Try
            vSlopeLimit1 = paramsDouble.Value("SlopeLimit1")
        Catch
            vSlopeLimit1 = SlopeLimit1
        End Try

        Dim vSlopeLimit2 As Object
        Try
            vSlopeLimit2 = paramsDouble.Value("SlopeLimit2")
        Catch
            vSlopeLimit2 = SlopeLimit2
        End Try

        Dim vSlopeLimit3 As Object
        Try
            vSlopeLimit3 = paramsDouble.Value("SlopeLimit3")
        Catch
            vSlopeLimit3 = SlopeLimit3
        End Try


        If vSlopeLimit3 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightMinOffset")
            vSlopeLimit3 = SlopeLimit3
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightMinOffset")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightMinOffset")
            vSlopeLimit1 = vSlopeLimit2
        End If

        Dim vMaterialThickness1 As Object
        Try
            vMaterialThickness1 = paramsDouble.Value("MaterialThickness1")
        Catch
            vMaterialThickness1 = MaterialThickness1
        End Try

        Dim vMaterialThickness2 As Object
        Try
            vMaterialThickness2 = paramsDouble.Value("MaterialThickness2")
        Catch
            vMaterialThickness2 = MaterialThickness2
        End Try

        Dim vMaterialThickness3 As Object
        Try
            vMaterialThickness3 = paramsDouble.Value("MaterialThickness3")
        Catch
            vMaterialThickness3 = MaterialThickness3
        End Try

        If vMaterialThickness1 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightMinOffset")
            vMaterialThickness1 = MaterialThickness1
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightMinOffset")
            vMaterialThickness2 = MaterialThickness2
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightMinOffset")
            vMaterialThickness3 = MaterialThickness3
        End If

        Dim vMaterialName1 As Object
        Try
            vMaterialName1 = paramsString.Value("MaterialName1")
        Catch
            vMaterialName1 = MaterialName1
        End Try

        Dim vMaterialName2 As Object
        Try
            vMaterialName2 = paramsString.Value("MaterialName2")
        Catch
            vMaterialName2 = MaterialName2
        End Try

        Dim vMaterialName3 As Object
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

        Else
            'convert to grades
            cutSlope = 1 / cutSlope
            fillSlope = 1 / fillSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim currentAlignmentId As ObjectId
        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim origin As PointInMem = Nothing
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, currentAlignmentId, origin)
        ' adjust offset if SA is on fixed offset baseline
        minOffset = Utilities.AdjustOffset(corridorState, CDbl(minOffset))

        FillorCut = Utilities.FillOrCut.UndefinedSituation
        LayoutMode = False

        Dim link As Link

        Dim points As PointCollection
        points = corridorState.Points

        Dim links As LinkCollection
        links = corridorState.Links

        Dim shapes As ShapeCollection
        shapes = corridorState.Shapes

        'define codes for points and links
        Dim pointCodeArray(0 To 3, 0 To 1) As String
        Dim linkCodeArray(0 To 3, 0 To 1) As String

        Dim originPointHorz As Double
        Dim originPointVert As Double
        Dim cutDaylightPointHorz As Double
        Dim cutDaylightPointVert As Double
        Dim fillDaylightPointHorz As Double
        Dim fillDaylightPointVert As Double

        Dim originPoint As Point
        Dim cutDaylightPoint As Point
        Dim fillDaylightPoint As Point

        Dim pointArray(1) As Point
        Dim cutLink As Link
        Dim fillLink As Link

        '---------------------------------------------------------
        ' new Layout Mode's implementation
        If (corridorState.Mode = CorridorMode.Layout) Then

            LayoutMode = True
            FillCodesFromTable(pointCodeArray, linkCodeArray)

            originPointHorz = 0
            originPointVert = 0

            If Utilities.IsProjectUnitsFeet() = True Then
                cutDaylightPointHorz = LayoutModeDistanceFeet * flip
            Else
                cutDaylightPointHorz = LayoutModeDistanceMeters * flip
            End If
            cutDaylightPointVert = Abs(cutDaylightPointHorz) * cutSlope

            fillDaylightPointHorz = cutDaylightPointHorz
            fillDaylightPointVert = -Abs(fillDaylightPointHorz) * fillSlope

            originPoint = points.Add(originPointHorz, originPointVert, "")
            cutDaylightPoint = points.Add(cutDaylightPointHorz, cutDaylightPointVert, "")
            fillDaylightPoint = points.Add(fillDaylightPointHorz, fillDaylightPointVert, "")

            pointArray(0) = originPoint
            pointArray(1) = cutDaylightPoint
            cutLink = links.Add(pointArray, "", CorridorLinkDisplay.DashedWithArrowhead)

            pointArray(0) = originPoint
            pointArray(1) = fillDaylightPoint
            fillLink = links.Add(pointArray, "", CorridorLinkDisplay.DashedWithArrowhead)

            Utilities.AddCodeToPoint(1, points, originPoint.Index, pointCodeArray)
            Utilities.AddCodeToPoint(2, points, cutDaylightPoint.Index, pointCodeArray)
            Utilities.AddCodeToPoint(3, points, fillDaylightPoint.Index, pointCodeArray)
            Utilities.AddCodeToLink(1, links, cutLink.Index, linkCodeArray)
            Utilities.AddCodeToLink(1, links, fillLink.Index, linkCodeArray)
            cutLink.Codes.TryAdd(linkCodeArray(2, 0))
            cutLink.Codes.TryAdd(linkCodeArray(2, 1))
            fillLink.Codes.TryAdd(linkCodeArray(3, 0))
            fillLink.Codes.TryAdd(linkCodeArray(3, 1))

            Exit Sub

        End If

        LayoutMode = False

        Dim numericMinOffset As Boolean
        numericMinOffset = True

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim minOffsetOffsetTarget As WidthOffsetTarget
        minOffsetOffsetTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        Try
            minOffsetOffsetTarget = oParamsOffsetTarget.Value("TargetHA")
            numericMinOffset = False
        Catch
            numericMinOffset = True
        End Try

        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Dim targetDTMId As ObjectId
        targetDTMId = paramsSurface.Value("TargetDTM")
        If targetDTMId = Nothing Then
            ' changet error level from Warning to Error.
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'TargetDTM'", "DaylightMinOffset")
            Exit Sub
        End If

        '---------------------------------------------------------

        '---------------------------------------------------------
        ' try to compute the distance from the current station on the baseline
        ' (with zero-offset) to that on the TargetHA
        Dim distance As Double
        Dim east As Double
        Dim north As Double

        If Not numericMinOffset Then
            If True = Utilities.CalcAlignmentOffsetToThisAlignment(currentAlignmentId, origin.Station, minOffsetOffsetTarget, Utilities.GetSide(side), distance, dXOnTarget, dYOnTarget) Then
                minOffset = distance
            Else
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA", "DaylightMinOffset")
                'leave the default value
                'recordwarning
            End If
        Else
            'leave the current value
        End If

        Dim intersectionPointWithSurface As IPoint = Nothing

        If corridorState.IsAboveSurface(targetDTMId, currentAlignmentId, origin) Then
            FillorCut = Utilities.FillOrCut.FillSituation
        Else
            FillorCut = Utilities.FillOrCut.CutSituation
        End If

        FillCodesFromTable(pointCodeArray, linkCodeArray)

        '-------------------------------------------------------------
        ' before invoke IntersectSurface, Exception was forbidden to throw
        Try
            If FillorCut = Utilities.FillOrCut.CutSituation Then
                intersectionPointWithSurface = corridorState.IntersectSurface(targetDTMId, currentAlignmentId, origin, Not (side = Utilities.Left), cutSlope)
            ElseIf FillorCut = Utilities.FillOrCut.FillSituation Then
                intersectionPointWithSurface = corridorState.IntersectSurface(targetDTMId, currentAlignmentId, origin, Not (side = Utilities.Left), -fillSlope)
            End If
        Catch
        End Try

        '--------------------------------------------------------------

        Dim daylightPointOffset As Double
        Dim daylightPointElevation As Double
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        If Not intersectionPointWithSurface Is Nothing Then
            If Abs(intersectionPointWithSurface.Offset) < Abs(minOffset) Then
                daylightPointOffset = minOffset
                Dim currentAlignment As Alignment
                currentAlignment = tm.GetObject(currentAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)
                currentAlignment.PointLocation(origin.Station, daylightPointOffset, east, north)

                Dim targetDTM As Autodesk.Civil.DatabaseServices.Surface
                targetDTM = tm.GetObject(targetDTMId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)
                daylightPointElevation = targetDTM.FindElevationAtXY(east, north)
            Else
                daylightPointOffset = intersectionPointWithSurface.Offset
                daylightPointElevation = intersectionPointWithSurface.Elevation
            End If

            Dim slope As Double
            slope = (daylightPointElevation - origin.Elevation) / (daylightPointOffset - origin.Offset)
            If FillorCut = Utilities.FillOrCut.CutSituation Then
                slope = Abs(slope)
            Else
                slope = -1.0# * Abs(slope)
            End If

            'begin rounding
            'Modify the type of tesselatedPts from Point to IPoint for defect 997863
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
            Dim oLinkPointArray(1) As Point
            Dim bSuccedd As Boolean
            Dim dMaterialThick As Double
            Dim strMaterialName As String = ""
            Dim oMaterialPt1 As Point
            Dim oMaterialPt2 As Point
            Dim oShapeLinkArray(0 To 3) As Link
            If vRoundingOption <> Utilities.RoundingOption.NoneType Then

                intersectionPointWithSurface.Offset = daylightPointOffset
                intersectionPointWithSurface.Elevation = daylightPointElevation

                'calculate dSlope2 and dTangentLength2 which is on the ground

                oSampleBeginPoint.Offset = intersectionPointWithSurface.Offset
                oSampleBeginPoint.Elevation = intersectionPointWithSurface.Elevation
                oSampleBeginPoint.Station = corridorState.CurrentStation

                oSampleEndPoint.Station = oSampleBeginPoint.Station
                If Not (side = Utilities.Left) Then
                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
                Else
                    oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
                End If
                Dim dEndSampleElevation As Double
                Utilities.CalcElevationOnSurface(targetDTMId, currentAlignmentId, corridorState.CurrentStation, oSampleEndPoint.Offset, dEndSampleElevation)
                oSampleEndPoint.Elevation = dEndSampleElevation

                arrSampledSectionLinks = corridorState.SampleSection(targetDTMId, currentAlignmentId, oSampleBeginPoint, oSampleEndPoint)
                For Each oSampledSectionLink In arrSampledSectionLinks
                    oSampleEndPoint.Offset = oSampledSectionLink.EndPointOffset
                    oSampleEndPoint.Elevation = oSampledSectionLink.EndPointElevation
                    Exit For
                Next

                dSlope2 = (oSampleEndPoint.Elevation - oSampleBeginPoint.Elevation) / Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset)
                dTangentLength2 = Abs(oSampleEndPoint.Offset - oSampleBeginPoint.Offset) * Abs(Cos(Atan(dSlope2)))

                'begin rounding
                dTangentLength1 = Abs(daylightPointOffset - origin.Offset) * Abs(Cos(Atan(slope)))
                ReDim tesselatedPts(vRoundingTesselation + 2)
                bSuccedd = Utilities.GetRoundingCurve(intersectionPointWithSurface, slope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                                CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, Not (side = Utilities.Left), tesselatedPts)
                If bSuccedd = False Then
                    Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightMinOffset")
                    Exit Sub
                Else
                    Dim RoundingRoadPt As Point
                    RoundingRoadPt = points.Add(daylightPointOffset - origin.Offset, _
                                                    daylightPointElevation - origin.Elevation, "")
                    RoundingRoadPt.Codes.TryAdd(pointCodeArray(3, 0))
                    Dim FirstRoadPt As Point
                    FirstRoadPt = points.Add(0, 0, "")
                    Utilities.AddCodeToPoint(1, points, FirstRoadPt.Index, pointCodeArray)
                    For nIndex = 0 To vRoundingTesselation + 1
                        dblOffset = tesselatedPts(nIndex).Offset - origin.Offset
                        dblHeightDifference = tesselatedPts(nIndex).Elevation - origin.Elevation
                        If nIndex < vRoundingTesselation + 1 Then
                            tesselatedPts(nIndex) = points.Add(dblOffset, dblHeightDifference, "")
                        Else
                            tesselatedPts(nIndex) = points.Add(dblOffset, dblHeightDifference, pointCodeArray(2, 0))
                            Utilities.AddCodeToPoint(2, points, tesselatedPts(nIndex).Index, pointCodeArray)
                        End If
                        If nIndex = 0 Then
                            oLinkPointArray(0) = FirstRoadPt
                            oLinkPointArray(1) = tesselatedPts(0)
                        Else
                            oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                            oLinkPointArray(1) = tesselatedPts(nIndex)
                        End If

                        link = links.Add(oLinkPointArray, linkCodeArray(1, 0))
                        link.Codes.TryAdd(linkCodeArray(2, 0))
                        link.Codes.TryAdd(linkCodeArray(2, 1))
                        If (FillorCut = Utilities.FillOrCut.CutSituation And (vPlaceMaterial = 0 Or vPlaceMaterial = 1)) Or _
                            (FillorCut = Utilities.FillOrCut.FillSituation And vPlaceMaterial <> 3) Then
                            If Abs(slope) + 0.000001 > vSlopeLimit1 Then
                                dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(slope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness1
                                End If
                                strMaterialName = vMaterialName1
                            ElseIf Abs(slope) + 0.000001 > vSlopeLimit2 Then
                                dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(slope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness2
                                End If
                                strMaterialName = vMaterialName2
                            ElseIf Abs(slope) + 0.000001 > vSlopeLimit3 Then
                                dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(slope))
                                If Utilities.GetVersionInt(corridorState) < 2011 Then
                                    dMaterialThick = vMaterialThickness3
                                End If
                                strMaterialName = vMaterialName3
                            Else
                                dMaterialThick = -1.0#
                            End If
                            If dMaterialThick > 0.0# Then
                                oMaterialPt1 = points.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                                oMaterialPt2 = points.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                                oShapeLinkArray(0) = link
                                pointArray(0) = oLinkPointArray(1)
                                pointArray(1) = oMaterialPt2
                                oShapeLinkArray(1) = links.Add(pointArray, "")
                                pointArray(0) = oMaterialPt2
                                pointArray(1) = oMaterialPt1
                                oShapeLinkArray(2) = links.Add(pointArray, linkCodeArray(1, 1))
                                pointArray(0) = oMaterialPt1
                                pointArray(1) = oLinkPointArray(0)
                                oShapeLinkArray(3) = links.Add(pointArray, "")
                                shapes.Add(oShapeLinkArray, strMaterialName)
                            Else
                                link.Codes.TryAdd(linkCodeArray(1, 1))
                            End If
                        Else
                            link.Codes.TryAdd(linkCodeArray(1, 1))
                        End If

                    Next nIndex
                    daylightPointOffset = tesselatedPts(UBound(tesselatedPts) - 1).Offset
                    daylightPointElevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation
                End If
            Else
                pointArray(0) = points.Add(0, 0, "")
                Utilities.AddCodeToPoint(1, points, pointArray(0).Index, pointCodeArray)

                pointArray(1) = points.Add(daylightPointOffset - origin.Offset, _
                                                        daylightPointElevation - origin.Elevation, "")
                Utilities.AddCodeToPoint(2, points, pointArray(1).Index, pointCodeArray)

                link = links.Add(pointArray, "")
                link.Codes.TryAdd(linkCodeArray(1, 0))
                link.Codes.TryAdd(linkCodeArray(2, 0))
                link.Codes.TryAdd(linkCodeArray(2, 1))

                If (FillorCut = Utilities.FillOrCut.CutSituation And (vPlaceMaterial = 0 Or vPlaceMaterial = 1)) Or _
                      (FillorCut = Utilities.FillOrCut.FillSituation And vPlaceMaterial <> 3) Then
                    If Abs(slope) + 0.000001 > vSlopeLimit1 Then
                        dMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(slope))
                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                            dMaterialThick = vMaterialThickness1
                        End If
                        strMaterialName = vMaterialName1
                    ElseIf Abs(slope) + 0.000001 > vSlopeLimit2 Then
                        dMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(slope))
                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                            dMaterialThick = vMaterialThickness2
                        End If
                        strMaterialName = vMaterialName2
                    ElseIf Abs(slope) + 0.000001 > vSlopeLimit3 Then
                        dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(slope))
                        If Utilities.GetVersionInt(corridorState) < 2011 Then
                            dMaterialThick = vMaterialThickness3
                        End If
                        strMaterialName = vMaterialName3
                    Else
                        dMaterialThick = -1.0#
                    End If
                    If dMaterialThick > 0.0# Then
                        oMaterialPt1 = points.Add(link.Points.Item(0).Offset, link.Points.Item(0).Elevation - dMaterialThick, "")
                        oMaterialPt2 = points.Add(link.Points.Item(1).Offset, link.Points.Item(1).Elevation - dMaterialThick, "")
                        oShapeLinkArray(0) = link
                        pointArray(0) = link.Points.Item(1)
                        pointArray(1) = oMaterialPt2
                        oShapeLinkArray(1) = links.Add(pointArray, "")
                        pointArray(0) = oMaterialPt2
                        pointArray(1) = oMaterialPt1
                        oShapeLinkArray(2) = links.Add(pointArray, linkCodeArray(1, 1))
                        pointArray(0) = oMaterialPt1
                        pointArray(1) = link.Points.Item(0)
                        oShapeLinkArray(3) = links.Add(pointArray, "")
                        shapes.Add(oShapeLinkArray, strMaterialName)
                    Else
                        link.Codes.TryAdd(linkCodeArray(1, 1))
                    End If
                Else
                    link.Codes.TryAdd(linkCodeArray(1, 1))
                End If
            End If

            Dim param As IParam
            ' set output parameter
            param = paramsDouble.Add("Daylight Offset", daylightPointOffset)
            If Not param Is Nothing Then
                param.DisplayName = "1780"
                param.Access = ParamAccessType.Output
            End If

            param = paramsDouble.Add("Daylight Elevation", daylightPointElevation)
            If Not param Is Nothing Then
                param.DisplayName = "1781"
                param.Access = ParamAccessType.Output
            End If

        Else
            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "Intersection Point doesn't exist", "DaylightMinOffset")

        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsLong.Add(Utilities.Side, side)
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
        paramsDouble.Add("MinOffset", Math.Abs(minOffset))
        If sVersion <> Utilities.R2005 Then

        Else
            'convert from grades
            cutSlope = 1 / cutSlope
            fillSlope = 1 / fillSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If
        paramsDouble.Add("CutSlope", cutSlope)
        paramsDouble.Add("FillSlope", fillSlope)
        paramsDouble.Add("SlopeLimit1", vSlopeLimit1)
        paramsDouble.Add("SlopeLimit2", vSlopeLimit2)
        paramsDouble.Add("SlopeLimit3", vSlopeLimit3)

    End Sub

    Private Sub FillCodesFromTable(ByVal pointCodeArray(,) As String, ByVal linkCodeArray(,) As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

        If LayoutMode Then

            pointCodeArray(1, 0) = Codes.Hinge.Code
            pointCodeArray(1, 1) = ""
            pointCodeArray(2, 0) = Codes.Daylight.Code
            pointCodeArray(2, 1) = Codes.DaylightCut.Code
            pointCodeArray(3, 0) = Codes.Daylight.Code
            pointCodeArray(3, 1) = Codes.DaylightFill.Code

            linkCodeArray(1, 0) = Codes.Top.Code
            linkCodeArray(1, 1) = Codes.Datum.Code

            ' new daylight links' codes
            linkCodeArray(2, 0) = Codes.Daylight.Code
            linkCodeArray(2, 1) = Codes.DaylightCut.Code
            linkCodeArray(3, 0) = Codes.Daylight.Code
            linkCodeArray(3, 1) = Codes.DaylightFill.Code

            Exit Sub

        End If

        pointCodeArray(1, 0) = Codes.Hinge.Code
        pointCodeArray(1, 1) = IIf(FillorCut = Utilities.FillOrCut.CutSituation, Codes.HingeCut.Code, Codes.HingeFill.Code)
        pointCodeArray(2, 0) = Codes.Daylight.Code
        pointCodeArray(2, 1) = IIf(FillorCut = Utilities.FillOrCut.CutSituation, Codes.DaylightCut.Code, Codes.DaylightFill.Code)

        pointCodeArray(3, 0) = "Before_Rounding"

        linkCodeArray(1, 0) = Codes.Top.Code
        linkCodeArray(1, 1) = Codes.Datum.Code

        ' new daylight links' codes
        If FillorCut = Utilities.FillOrCut.CutSituation Then
            linkCodeArray(2, 0) = Codes.Daylight.Code
            linkCodeArray(2, 1) = Codes.DaylightCut.Code
        Else
            linkCodeArray(2, 0) = Codes.Daylight.Code
            linkCodeArray(2, 1) = Codes.DaylightFill.Code
        End If

    End Sub
End Class

