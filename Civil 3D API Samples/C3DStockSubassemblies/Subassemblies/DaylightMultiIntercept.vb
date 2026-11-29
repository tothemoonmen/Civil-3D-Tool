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



Public Class DaylightMultiIntercept
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: DaylightMultiIntercept
    '
    '   Description: The DaylightMultiIntercept subassembly is used when a cut or
    '                fill daylight slope may have more than one intersection with
    '                the target surface.  An input parameter controls which intercept is used.
    '
    ' Logical Names: Name          Type      Optional   Default value  Description
    '                ----------------------------------------------------------------
    '                TargetDTM     Surface   no         none           Name of the daylighting surface
    '
    '    Parameters: Name                               Type    Optional    Default Value    Description
    '                -------------------------------------------------------------------------------------
    '                Side                               long    no          g_iRight         Indicates which side the subassembly is inserted towards.
    '                CutSlope                           double  no          4                The x : 1 slope for normal daylighting in cut conditions.
    '                FillSlope                          double  no          4                The x : 1 slope for normal daylighting in fill conditions.
    '                InterceptNumber                    long    no          10               The number of the intercept to save.  If the Intercept Number value is greater than the actual number of intercepts, the highest intercept found is used.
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

    '
    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const SideDefault = Utilities.Right
    Private Const CutSlopeDefault = 0.25
    Private Const FillSlopeDefault = 0.25
    Private Const InterceptNumberDefault = 10

    ' only used for layout mode's implementation
    Private Const LayoutModeDistanceFeet = 10.0#
    Private Const LayoutModeDistanceMeters = 3.0#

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
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "1990"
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
        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("CutSlope", CutSlopeDefault)
        oParamsDouble.Add("FillSlope", FillSlopeDefault)
        oParamsLong.Add("InterceptNumber", InterceptNumberDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "1980"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "1981"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the DaylightMultiIntercept
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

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
        '*********************************************************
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
        ' DaylightMultiIntercept dimensions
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


        Dim vInterceptNumber As Long
        Try
            vInterceptNumber = oParamsLong.Value("InterceptNumber")
        Catch
            vInterceptNumber = InterceptNumberDefault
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingTesselation", "DaylightMultiIntercept")
            vRoundingTesselation = RoundingTesselation
        ElseIf vRoundingTesselation > 10 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "RoundingTesselation", "DaylightMultiIntercept")
            vRoundingTesselation = RoundingTesselation
        End If

        Dim vRoundingParameter As Double
        Try
            vRoundingParameter = oParamsDouble.Value("RoundingParameter")
        Catch
            vRoundingParameter = RoundingParameter
        End Try

        If vRoundingParameter <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingParameter", "DaylightMultiIntercept")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightMultiIntercept")
            vSlopeLimit3 = SlopeLimit3
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightMultiIntercept")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightMultiIntercept")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightMultiIntercept")
            vMaterialThickness1 = MaterialThickness1
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightMultiIntercept")
            vMaterialThickness2 = MaterialThickness2
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightMultiIntercept")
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
            vCutSlope = 1 / vCutSlope
            vFillSlope = 1 / vFillSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If

        '---------------------------------------------------------
        ' Check user input
        If vCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "CutSlope", "DaylightMultiIntercept")
            vCutSlope = CutSlopeDefault
        End If

        If vFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FillSlope", "DaylightMultiIntercept")
            vFillSlope = FillSlopeDefault
        End If

        If vInterceptNumber <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "InterceptNumber", "DaylightMultiIntercept")
            vInterceptNumber = InterceptNumberDefault
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler
        '---------------------------------------------------------
        ' Create the points and links

        Dim oLinkPointArray(1) As Point
        Dim oLink1 As Link

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oShapes As ShapeCollection
        oShapes = corridorState.Shapes

        'define codes for points and links
        Dim sPointCodeArray(0 To 5, 0 To 1) As String
        Dim sLinkCodeArray(0 To 3, 0 To 1) As String
        FillCodesFromTable(sPointCodeArray, sLinkCodeArray)

        '---------------------------------------------------------
        ' In layout mode
        If (corridorState.Mode = CorridorMode.Layout) Then
            Dim dTempWidth As Double
            If Utilities.IsProjectUnitsFeet() = True Then
                dTempWidth = LayoutModeDistanceFeet
            Else
                dTempWidth = LayoutModeDistanceMeters
            End If

            oLinkPointArray(0) = corridorPoints.Add(0, 0, "")
            Try
                oLinkPointArray(0).Codes.TryAdd(sPointCodeArray(1, 1))
            Catch
            End Try

            oLinkPointArray(1) = corridorPoints.Add(dFlip * dTempWidth, dTempWidth * vCutSlope, "")
            Try
                oLinkPointArray(1).Codes.TryAdd(sPointCodeArray(2, 0))
            Catch
            End Try
            Try
                oLinkPointArray(1).Codes.TryAdd(sPointCodeArray(2, 1))
            Catch
            End Try

            oLink1 = oCorridorLinks.Add(oLinkPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)
            Try
                oLink1.Codes.TryAdd(sLinkCodeArray(1, 0))
            Catch
            End Try
            Try
                oLink1.Codes.TryAdd(sLinkCodeArray(1, 1))
            Catch
            End Try
            Try
                oLink1.Codes.TryAdd(sLinkCodeArray(2, 0))
            Catch
            End Try
            Try
                oLink1.Codes.TryAdd(sLinkCodeArray(2, 1)) 'cut
            Catch
            End Try


            oLinkPointArray(1) = corridorPoints.Add(dFlip * dTempWidth, 0 - dTempWidth * vFillSlope, "")
            Try
                oLinkPointArray(1).Codes.TryAdd(sPointCodeArray(4, 0))
            Catch
            End Try
            Try
                oLinkPointArray(1).Codes.TryAdd(sPointCodeArray(4, 1))
            Catch
            End Try

            oLink1 = oCorridorLinks.Add(oLinkPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)
            Try
                oLink1.Codes.TryAdd(sLinkCodeArray(1, 0))
            Catch
            End Try
            Try
                oLink1.Codes.TryAdd(sLinkCodeArray(1, 1))
            Catch
            End Try
            Try
                oLink1.Codes.TryAdd(sLinkCodeArray(3, 0))
            Catch
            End Try
            Try
                oLink1.Codes.TryAdd(sLinkCodeArray(3, 1)) 'fill
            Catch
            End Try

            Exit Sub
        End If

        '*********************************************************
        'On Error Resume Next
        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        'Dim oTargetDTM As IAeccSurface
        Dim oTargetDTMId As ObjectId

        Try
            oTargetDTMId = oParamsSurface.Value("TargetDTM")
        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetDTM", "DaylightMultiIntercept")
            Exit Sub
        End Try


        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        'Dim oAlignment As AeccAlignment
        Dim oAlignmentId As ObjectId

        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        Dim eFilOrCut As Utilities.FillOrCut
        eFilOrCut = Utilities.FillOrCut.UndefinedSituation

        If corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oOrigin) Then
            eFilOrCut = Utilities.FillOrCut.FillSituation
        Else
            eFilOrCut = Utilities.FillOrCut.CutSituation
        End If

        Dim dSlope As Double

        If eFilOrCut = Utilities.FillOrCut.CutSituation Then
            dSlope = vCutSlope
        ElseIf eFilOrCut = Utilities.FillOrCut.FillSituation Then
            '**********************************************************
            'On Error Resume Next

            dSlope = vCutSlope
            Dim oTempCorridorPt As IPoint = Nothing
            Dim bException As Boolean = False
            Try
                oTempCorridorPt = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), dSlope)
            Catch
                bException = True
            End Try
            If bException Or oTempCorridorPt Is Nothing Then
                dSlope = -vFillSlope
            Else
                eFilOrCut = Utilities.FillOrCut.CutSituation
            End If

            '**********************************************************
            'On Error GoTo ErrorHandler

        End If

        'define variable for output parameters
        Dim dDaylightOffset As Double
        Dim dDaylightElevation As Double

        oLinkPointArray(0) = corridorPoints.Add(0, 0, "")
        If eFilOrCut = Utilities.FillOrCut.CutSituation Then
            Try
                oLinkPointArray(0).Codes.TryAdd(sPointCodeArray(1, 0))
            Catch
            End Try
            Try
                oLinkPointArray(0).Codes.TryAdd(sPointCodeArray(1, 1))
            Catch
            End Try

        ElseIf eFilOrCut = Utilities.FillOrCut.FillSituation Then
            Try
                oLinkPointArray(0).Codes.TryAdd(sPointCodeArray(3, 0))
            Catch
            End Try
            Try
                oLinkPointArray(0).Codes.TryAdd(sPointCodeArray(3, 1))
            Catch
            End Try

        End If

        Dim oIntersectionPointWithSurfaceArray() As IPoint = Nothing

        Try
            oIntersectionPointWithSurfaceArray = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), dSlope, CInt(vInterceptNumber))
        Catch
        End Try

        If oIntersectionPointWithSurfaceArray Is Nothing OrElse oIntersectionPointWithSurfaceArray.Length <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightMultiIntercept")
            Exit Sub
        End If

        For Each point In oIntersectionPointWithSurfaceArray
            oLinkPointArray(1) = corridorPoints.Add(point.Offset - oOrigin.Offset, point.Elevation - oOrigin.Elevation, "")
            If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                Try
                    oLinkPointArray(1).Codes.TryAdd(sPointCodeArray(2, 0))
                Catch
                End Try
                Try
                    oLinkPointArray(1).Codes.TryAdd(sPointCodeArray(2, 1))
                Catch
                End Try

            ElseIf eFilOrCut = Utilities.FillOrCut.FillSituation Then
                Try
                    oLinkPointArray(1).Codes.TryAdd(sPointCodeArray(4, 0))
                Catch
                End Try
                Try
                    oLinkPointArray(1).Codes.TryAdd(sPointCodeArray(4, 1))
                Catch
                End Try

            End If
        Next

        dDaylightOffset = oIntersectionPointWithSurfaceArray(UBound(oIntersectionPointWithSurfaceArray)).Offset
        dDaylightElevation = oIntersectionPointWithSurfaceArray(UBound(oIntersectionPointWithSurfaceArray)).Elevation

        'add link and link code
        oLinkPointArray(0) = corridorPoints.Item(0)
        oLinkPointArray(1) = corridorPoints.Item(UBound(oIntersectionPointWithSurfaceArray) + 1)

        'begin rounding
        Dim dMaterialThick As Double
        Dim strMaterialName As String = ""
        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point
        Dim oShapeLinkArray(0 To 3) As Link
        Dim oIntersectionPointWithSurface As Point = Nothing
        Dim oPointArray(1) As Point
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
            Dim bSuccedd As Boolean
            'Dim dMaterialThick As Double
            'Dim strMaterialName As String
            'Dim oMaterialPt1 As Point
            'Dim oMaterialPt2 As Point
            'Dim oShapeLinkArray(0 To 4) As Link
            'Dim oShape As Autodesk.Civil.DatabaseServices.Shape
            'Dim oIntersectionPointWithSurface As New PointInMem
            'Dim oPointArray(1) As Point

            oIntersectionPointWithSurface.Station = corridorState.CurrentStation
            oIntersectionPointWithSurface.Offset = oLinkPointArray(1).Offset + oOrigin.Offset
            oIntersectionPointWithSurface.Elevation = oLinkPointArray(1).Elevation + oOrigin.Elevation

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
            dTangentLength1 = Abs(dDaylightOffset - oOrigin.Offset) * Abs(Cos(Atan(dSlope)))
            ReDim tesselatedPts(vRoundingTesselation + 2)
            bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, dSlope, dSlope2, CInt(vRoundingOption), CInt(vRoundingBy), _
                            CDbl(vRoundingParameter), CInt(vRoundingTesselation), dTangentLength1, dTangentLength2, Not (vSide = Utilities.Left), tesselatedPts)
            If bSuccedd = False Then
                Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightMultiIntercept")
                Exit Sub
            Else
                If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                    oLinkPointArray(1).Codes.Remove(sPointCodeArray(2, 0))
                    oLinkPointArray(1).Codes.Remove(sPointCodeArray(2, 1))
                ElseIf eFilOrCut = Utilities.FillOrCut.FillSituation Then
                    oLinkPointArray(1).Codes.Remove(sPointCodeArray(4, 0))
                    oLinkPointArray(1).Codes.Remove(sPointCodeArray(4, 1))
                End If
                oLinkPointArray(1).Codes.TryAdd(sPointCodeArray(5, 0))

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
                        oLinkPointArray(0) = oLinkPointArray(0)
                        oLinkPointArray(1) = tesselatedPts(0)
                    Else
                        oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                        oLinkPointArray(1) = tesselatedPts(nIndex)
                    End If

                    oLink1 = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                    If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                        Try
                            oLink1.Codes.TryAdd(sLinkCodeArray(2, 0))
                        Catch
                        End Try
                        Try
                            oLink1.Codes.TryAdd(sLinkCodeArray(2, 1))
                        Catch
                        End Try

                    Else
                        Try
                            oLink1.Codes.TryAdd(sLinkCodeArray(3, 0))
                        Catch
                        End Try
                        Try
                            oLink1.Codes.TryAdd(sLinkCodeArray(3, 1))
                        Catch
                        End Try

                    End If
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
                            oShapeLinkArray(0) = oLink1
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
                                oLink1.Codes.TryAdd(sLinkCodeArray(1, 1))
                            Catch
                            End Try

                        End If
                    Else
                        Try
                            oLink1.Codes.TryAdd(sLinkCodeArray(1, 1))
                        Catch
                        End Try

                    End If

                Next nIndex
                dDaylightOffset = tesselatedPts(UBound(tesselatedPts) - 1).Offset
                dDaylightElevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation
            End If
        Else
            oLink1 = oCorridorLinks.Add(oLinkPointArray, "")
            oLink1.Codes.TryAdd(sLinkCodeArray(1, 0))
            If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                Try
                    oLink1.Codes.TryAdd(sLinkCodeArray(2, 0))
                Catch
                End Try
                Try
                    oLink1.Codes.TryAdd(sLinkCodeArray(2, 1))
                Catch
                End Try

            Else
                Try
                    oLink1.Codes.TryAdd(sLinkCodeArray(3, 0))
                Catch
                End Try
                Try
                    oLink1.Codes.TryAdd(sLinkCodeArray(3, 1))
                Catch
                End Try

            End If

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
                    oMaterialPt1 = corridorPoints.Add(oLink1.Points.Item(0).Offset, oLink1.Points.Item(0).Elevation - dMaterialThick, "")
                    oMaterialPt2 = corridorPoints.Add(oLink1.Points.Item(1).Offset, oLink1.Points.Item(1).Elevation - dMaterialThick, "")
                    oShapeLinkArray(0) = oLink1
                    oPointArray(0) = oLink1.Points.Item(1)
                    oPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oPointArray, "")
                    oPointArray(0) = oMaterialPt2
                    oPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oPointArray, sLinkCodeArray(1, 1))
                    oPointArray(0) = oMaterialPt1
                    oPointArray(1) = oLink1.Points.Item(0)
                    oShapeLinkArray(3) = oCorridorLinks.Add(oPointArray, "")
                    oShapes.Add(oShapeLinkArray, strMaterialName)
                Else
                    Try
                        oLink1.Codes.TryAdd(sLinkCodeArray(1, 1))
                    Catch
                    End Try

                End If
            Else
                Try
                    oLink1.Codes.TryAdd(sLinkCodeArray(1, 1))
                Catch
                End Try

            End If
        End If

        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", dDaylightOffset)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "1980"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Daylight Elevation", dDaylightElevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "1981"
            oParam.Access = ParamAccessType.Output
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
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
        oParamsLong.Add("InterceptNumber", vInterceptNumber)
        If sVersion <> Utilities.R2005 Then

        Else
            'convert from grades
            vCutSlope = 1 / vCutSlope
            vFillSlope = 1 / vFillSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If
        oParamsDouble.Add("CutSlope", vCutSlope)
        oParamsDouble.Add("FillSlope", vFillSlope)
        oParamsDouble.Add("SlopeLimit1", vSlopeLimit1)
        oParamsDouble.Add("SlopeLimit2", vSlopeLimit2)
        oParamsDouble.Add("SlopeLimit3", vSlopeLimit3)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String)
        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)
        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If
        'P1 in cut
        sPointCodeArray(1, 0) = Codes.HingeCut.Code
        sPointCodeArray(1, 1) = Codes.Hinge.Code
        'P2 in cut
        sPointCodeArray(2, 0) = Codes.DaylightCut.Code
        sPointCodeArray(2, 1) = Codes.Daylight.Code
        'P1 in fill
        sPointCodeArray(3, 0) = Codes.HingeFill.Code
        sPointCodeArray(3, 1) = Codes.Hinge.Code
        'P2 in fill
        sPointCodeArray(4, 0) = Codes.DaylightFill.Code
        sPointCodeArray(4, 1) = Codes.Daylight.Code

        sPointCodeArray(5, 0) = "Before_Rounding"

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Datum.Code

        ' new daylight links' codes
        sLinkCodeArray(2, 0) = Codes.Daylight.Code
        sLinkCodeArray(2, 1) = Codes.DaylightCut.Code
        sLinkCodeArray(3, 0) = Codes.Daylight.Code
        sLinkCodeArray(3, 1) = Codes.DaylightFill.Code

        Exit Sub
    End Sub
End Class
