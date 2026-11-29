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


Public Class DaylightToROW
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: DaylightToROW
    '
    '   Description: The DaylightToROW subassemby inserts a daylight link from
    '                the attachment point to a given offset from the right-of-way limit on a target surface.
    '
    '
    ' Logical Names: Name                       Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '                TargetDTM                  Surface  no         none             Name of the daylighting surface
    '                TargetHA_ROWOffset_ROWOffset         Alg      yes        none             May be used to override the fixed ROW Offset and tie the ROW offset to an offset alignment.
    '
    '    Parameters: Name              Type     Optional    Default Value    Description
    '                ------------------------------------------------------------------
    '                ROWOffset         double   yes         0                +/- offset of the right-of-way limit from the baseline.
    '                OffsetAdjustment  double   no          0                +/- value added to the ROW Limit Offset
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



    Private Const ROWOffsetDefault = 10.0#
    Private Const OffsetAdjustmentDefault = 0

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

        MyBase.GetLogicalNamesImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "2290"

        oParamLong = oParamsLong.Add("TargetHA_ROWOffset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "2291"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler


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
        oParamsString.Add("MaterialName1", MaterialName1)
        oParamsString.Add("MaterialName2", MaterialName2)
        oParamsString.Add("MaterialName3", MaterialName3)

        ' Add the input parameters we use in this script

        oParamsDouble.Add("ROWOffset", ROWOffsetDefault)
        oParamsDouble.Add("OffsetAdjustment", OffsetAdjustmentDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler


        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "2280"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "2281"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the SideSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        ' Retrieve parameter buckets from the corridor state  
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString
        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next


        '---------------------------------------------------------
        ' DaylightToROW dimensions
        Dim vROWOffset As Double
        Try
            vROWOffset = oParamsDouble.Value("ROWOffset")
        Catch
            vROWOffset = ROWOffsetDefault
        End Try



        Dim vOffsetAdjustment As Double
        Try
            vOffsetAdjustment = oParamsDouble.Value("OffsetAdjustment")
        Catch
            vOffsetAdjustment = OffsetAdjustmentDefault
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingTesselation", "DaylightToRow")
            vRoundingTesselation = RoundingTesselation
        ElseIf vRoundingTesselation > 10 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "RoundingTesselation", "DaylightToRow")
            vRoundingTesselation = RoundingTesselation
        End If

        Dim vRoundingParameter As Double
        Try
            vRoundingParameter = oParamsDouble.Value("RoundingParameter")
        Catch
            vRoundingParameter = RoundingParameter
        End Try

        If vRoundingParameter <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingParameter", "DaylightToRow")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightToRow")
            vSlopeLimit3 = SlopeLimit3
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightToRow")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightToRow")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightToRow")
            vMaterialThickness1 = MaterialThickness1
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightToRow")
            vMaterialThickness2 = MaterialThickness2
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightToRow")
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
            'convert to grades
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler


        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oShapes As ShapeCollection
        oShapes = corridorState.Shapes

        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        Dim eFilOrCut As Utilities.FillOrCut
        eFilOrCut = Utilities.FillOrCut.UndefinedSituation

        '---------------------------------------------------------
        ' Define codes for points, links
        Dim sPointCodeArray(0 To 3, 0 To 1) As String
        Dim sLinkCodeArray(0 To 2, 0 To 1) As String

        Dim oPointArray(1) As Point
        Dim oLink As Link

        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' In layout mode the subassembly displays a link extending outwards at a -4 : 1 slope to the specified offset.
            ' The daylight link is terminated with an arrowhead pointing outwards.

            eFilOrCut = Utilities.FillOrCut.FillSituation
            FillCodesFromTable(sPointCodeArray, sLinkCodeArray, eFilOrCut)

            Dim dOffsetToAttachPoint As Double ' offset to the attachment point
            If vROWOffset > 0 Then
                dOffsetToAttachPoint = vROWOffset - corridorState.CurrentOffset + vOffsetAdjustment
            Else
                dOffsetToAttachPoint = vROWOffset - corridorState.CurrentOffset - vOffsetAdjustment
            End If

            Dim dTempSlope As Double ' slope in layout mode
            dTempSlope = -0.25       ' -4:1

            '---------------------------------------------------------
            ' Create the daylight points
            Dim dHorzArray(0 To 2) As Double
            Dim dVertArray(0 To 2) As Double

            dHorzArray(1) = 0.0#
            dVertArray(1) = 0.0#
            Dim oPoint1 As Point
            oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            Utilities.AddCodeToPoint(1, corridorPoints, oPoint1.Index, sPointCodeArray)

            dHorzArray(2) = dHorzArray(1) + dOffsetToAttachPoint
            dVertArray(2) = dVertArray(1) + Abs(dOffsetToAttachPoint) * dTempSlope
            Dim oPoint2 As Point
            oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
            Utilities.AddCodeToPoint(2, corridorPoints, oPoint2.Index, sPointCodeArray)

            '---------------------------------------------------------
            ' Create the daylight link

            oPointArray(0) = oPoint1
            oPointArray(1) = oPoint2
            ' The daylight link is terminated with an arrowhead pointing outwards.
            oLink = oCorridorLinks.Add(oPointArray, "", CorridorLinkDisplay.NormalWithArrowhead)
            Utilities.AddCodeToLink(1, oCorridorLinks, oLink.Index, sLinkCodeArray)
            Try
                oLink.Codes.TryAdd(sLinkCodeArray(2, 0)) 'Daylight
            Catch
            End Try
            Try
                oLink.Codes.TryAdd(sLinkCodeArray(2, 1)) 'Daylight_Cut or Fill
            Catch
            End Try

            Exit Sub
        End If

        '*********************************************************
        'On Error Resume Next

        Dim bNumericROW As Boolean
        bNumericROW = True

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        'Dim oHA As AeccAlignment
        Dim offsetTarget As WidthOffsetTarget
        offsetTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double
        Try
            offsetTarget = oParamsOffsetTarget.Value("TargetHA_ROWOffset")
            bNumericROW = False
        Catch
        End Try


        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Dim oTargetDTMId As ObjectId
        Try
            oTargetDTMId = oParamsSurface.Value("TargetDTM")
        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'TargetDTM'", "DaylightToROW")
            Exit Sub
        End Try

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignmentId As ObjectId

        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
        ' adjust row offset
        vROWOffset = Utilities.AdjustOffset(corridorState, vROWOffset)

        '---------------------------------------------------------
        ' try to compute the distance from the current station on the baseline
        ' (with zero-offset) to that on the TargetHA_ROWOffset
        Dim dOffsetToTargetHA As Double
        'Dim dOffsetHoriz As Double


        If Not bNumericROW Then
            'Let the error flow down to the handler, in case these two statements are not solved
            If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, offsetTarget, dOffsetToTargetHA, dXOnTarget, dYOnTarget) Then
                vROWOffset = dOffsetToTargetHA
            Else
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_ROWOffset", "DaylightToRow")
                'recordwarning
                'leave the current value
            End If
        Else
            'leave the current value
        End If

        Dim dOriginalROWOffset As Double
        dOriginalROWOffset = vROWOffset
        If vROWOffset > 0 Then
            vROWOffset = vROWOffset + vOffsetAdjustment
        Else
            vROWOffset = vROWOffset - vOffsetAdjustment
        End If


        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        Dim b As Boolean

        b = corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oOrigin)

        'If b = False Then
        '          Utilities.RecordWarning(corridorState, CorridorError.Failure, "corridorState.IsAboveSurface", "DaylightToRow")
        'End If

        If b Then
            eFilOrCut = Utilities.FillOrCut.FillSituation
        Else
            eFilOrCut = Utilities.FillOrCut.CutSituation
        End If

        FillCodesFromTable(sPointCodeArray, sLinkCodeArray, eFilOrCut)

        'Dim oLink1 As Link


        Dim oEndPoint As New PointInMem
        oEndPoint.Station = corridorState.CurrentStation
        oEndPoint.Offset = vROWOffset '(was adjusted already)
        oEndPoint.Elevation = corridorState.CurrentElevation

        '----------------------------------------------------------
        ' get the elevation of the point on the surface

        ' this function doesn't work
        'corridorState.SoeToXyz oAlignment, dX, dY, dZ, corridorState.CurrentStation, oEndPoint.Offset, oEndPoint.Elevation
        ' using this function to get the elevation
        Try
            Utilities.CalcElevationOnSurface(oTargetDTMId, oAlignmentId, corridorState.CurrentStation, oEndPoint.Offset, oEndPoint.Elevation)
        Catch
            Utilities.RecordWarning(corridorState, CorridorError.Failure, "Utilities.CalcElevationOnSurface", "DaylightToRow")
            Exit Sub
        End Try

        Dim dTempOffset As Double
        dTempOffset = oEndPoint.Offset - oOrigin.Offset
        Dim dTempElev As Double
        dTempElev = oEndPoint.Elevation - oOrigin.Elevation

        Dim dSlope As Double
        Dim dMaterialThick As Double
        Dim strMaterialName As String = ""
        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point
        'Dim oShapeLinkArray(1 To 4) As Link
        Dim oShapeLinkArray(0 To 3) As Link
        'defect 1022852,dSlope is not assigned with value
        'Dim dSlope As Double
        dSlope = dTempElev / dTempOffset
        If eFilOrCut = Utilities.FillOrCut.CutSituation Then
            dSlope = Abs(dSlope)
        Else
            dSlope = -1.0# * Abs(dSlope)
        End If
        'begin rounding
        If vRoundingOption <> Utilities.RoundingOption.NoneType Then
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
            'Dim dMaterialThick As Double
            'Dim strMaterialName As String
            'Dim oMaterialPt1 As Point
            'Dim oMaterialPt2 As Point
            'Dim oShapeLinkArray(1 To 4) As Link
            'Dim oShape As Autodesk.Civil.DatabaseServices.Shape

            'calculate dSlope2 and dTangentLength2 which is on the ground

            oSampleBeginPoint.Offset = oEndPoint.Offset
            oSampleBeginPoint.Elevation = oEndPoint.Elevation
            oSampleBeginPoint.Station = corridorState.CurrentStation

            oSampleEndPoint.Station = oSampleBeginPoint.Station
            If dTempOffset > 0.0# Then
                oSampleEndPoint.Offset = oSampleBeginPoint.Offset + 30.0#
            Else
                oSampleEndPoint.Offset = oSampleBeginPoint.Offset - 30.0#
            End If
            Dim dEndSampleElevation As Double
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

            dTangentLength1 = Abs(dTempOffset) * Abs(Cos(Atan(dSlope)))
            ReDim tesselatedPts(vRoundingTesselation + 2)
            bSuccedd = Utilities.GetRoundingCurve(oEndPoint, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                            CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, dTempOffset > 0.0#, tesselatedPts)
            If bSuccedd = False Then
                Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightToRow")
                Exit Sub
            Else
                Dim RoundingRoadPt As Point
                RoundingRoadPt = corridorPoints.Add(dTempOffset, dTempElev, "")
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
                    If (eFilOrCut = Utilities.FillOrCut.CutSituation And (vPlaceMaterial = 0 Or vPlaceMaterial = 1)) Or _
                        (eFilOrCut = Utilities.FillOrCut.FillSituation And vPlaceMaterial <> 3) Then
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

            oPointArray(1) = corridorPoints.Add(dTempOffset, dTempElev, "")
            Utilities.AddCodeToPoint(2, corridorPoints, oPointArray(1).Index, sPointCodeArray)

            oLink = oCorridorLinks.Add(oPointArray, "")
            oLink.Codes.TryAdd(sLinkCodeArray(1, 0))
            oLink.Codes.TryAdd(sLinkCodeArray(2, 0))
            oLink.Codes.TryAdd(sLinkCodeArray(2, 1))

            If (eFilOrCut = Utilities.FillOrCut.CutSituation And (vPlaceMaterial = 0 Or vPlaceMaterial = 1)) Or _
                  (eFilOrCut = Utilities.FillOrCut.FillSituation And vPlaceMaterial <> 3) Then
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
                    If Utilities.GetVersionInt(corridorState) < 2011 Then
                        dMaterialThick = vMaterialThickness3
                    End If
                    dMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(dSlope))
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


        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", oEndPoint.Offset)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "2280"
            oParam.Access = ParamAccessType.Output
        End If


        oParam = oParamsDouble.Add("Daylight Elevation", oEndPoint.Elevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "2281"
            oParam.Access = ParamAccessType.Output
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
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
        oParamsDouble.Add("ROWOffset", dOriginalROWOffset)
        oParamsDouble.Add("OffsetAdjustment", vOffsetAdjustment)
        If sVersion <> Utilities.R2005 Then

        Else
            'convert to grades
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If
        oParamsDouble.Add("SlopeLimit1", vSlopeLimit1)
        oParamsDouble.Add("SlopeLimit2", vSlopeLimit2)
        oParamsDouble.Add("SlopeLimit3", vSlopeLimit3)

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

    End Sub
End Class
