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



Public Class DaylightBench
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: DaylightBench
    '
    '   Description: The DaylightBench subassembly inserts links to create cut or fill
    '                catch slopes with repeating benches as needed.
    '
    ' Logical Names: Name          Type      Optional   Default value  Description
    '                ----------------------------------------------------------------
    '                TargetDTM     Surface   no         none           Name of the daylighting surface
    '
    '    Parameters: Name                               Type    Optional    Default Value    Description
    '                -------------------------------------------------------------------------------------
    '                Side                               long    no          g_iRight         Indicates which side the subassembly is inserted towards.
    '                CutSlope                           double  no          2                The x : 1 slope for normal daylighting in cut conditions.
    '                MaxCutHeight                       double  no          10               The maximum allowable height for the cut daylight link without benching.
    '                FillSlope                          double  no          2                The x : 1 slope for normal daylighting in fill conditions.
    '                MaxFillHeight                      double  no          10               The maximum allowable height for the fill daylight link without benching
    '                BenchWidth                         double  no          5                The width of the bench.
    '                BenchSlope                         double  no          2                The +/- % slope of the bench.  Positive slopes are upward in the direction of increasing offset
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
    Private Const CutSlopeDefault = 0.5
    Private Const MaxCutHeightDefault = 10.0#
    Private Const FillSlopeDefault = 0.5
    Private Const MaxFillHeightDefault = 10.0#
    Private Const BenchWidthDefault = 5.0#
    Private Const BenchSlopeDefault = 0.02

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
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong
        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "1390"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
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
        oParamsDouble.Add("MaxCutHeight", MaxCutHeightDefault)
        oParamsDouble.Add("FillSlope", FillSlopeDefault)
        oParamsDouble.Add("MaxFillHeight", MaxFillHeightDefault)
        oParamsDouble.Add("BenchWidth", BenchWidthDefault)
        oParamsDouble.Add("BenchSlope", BenchSlopeDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "1381"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "1382"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the DaylightBench
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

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
        ' DaylightBench dimensions
        Dim vCutSlope As Double
        Try
            vCutSlope = oParamsDouble.Value("CutSlope")
        Catch
            vCutSlope = CutSlopeDefault
        End Try


        Dim vMaxCutHeight As Double
        Try
            vMaxCutHeight = oParamsDouble.Value("MaxCutHeight")
        Catch
            vMaxCutHeight = MaxCutHeightDefault
        End Try


        Dim vFillSlope As Double
        Try
            vFillSlope = oParamsDouble.Value("FillSlope")
        Catch
            vFillSlope = FillSlopeDefault
        End Try


        Dim vMaxFillHeight As Double
        Try
            vMaxFillHeight = oParamsDouble.Value("MaxFillHeight")
        Catch
            vMaxFillHeight = MaxFillHeightDefault
        End Try


        Dim vBenchWidth As Double
        Try
            vBenchWidth = oParamsDouble.Value("BenchWidth")
        Catch
            vBenchWidth = BenchWidthDefault
        End Try


        Dim vBenchSlope As Double
        Try
            vBenchSlope = oParamsDouble.Value("BenchSlope")
        Catch
            vBenchSlope = BenchSlopeDefault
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingTesselation", "DaylightBench")
            vRoundingTesselation = RoundingTesselation
        ElseIf vRoundingTesselation > 10 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "RoundingTesselation", "DaylightBench")
            vRoundingTesselation = RoundingTesselation
        End If

        Dim vRoundingParameter As Double
        Try
            vRoundingParameter = oParamsDouble.Value("RoundingParameter")
        Catch
            vRoundingParameter = RoundingParameter
        End Try

        If vRoundingParameter <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "RoundingParameter", "DaylightBench")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SlopeLimit3", "DaylightBench")
            vSlopeLimit3 = SlopeLimit3
        End If
        If vSlopeLimit2 < vSlopeLimit3 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit2", "DaylightBench")
            vSlopeLimit2 = vSlopeLimit3
        End If
        If vSlopeLimit1 < vSlopeLimit2 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "SlopeLimit1", "DaylightBench")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness1", "DaylightBench")
            vMaterialThickness1 = MaterialThickness1
        End If
        If vMaterialThickness2 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness2", "DaylightBench")
            vMaterialThickness2 = MaterialThickness2
        End If
        If vMaterialThickness3 - 0.00001 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaterialThickness3", "DaylightBench")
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
            'don't convert
        Else
            'R2005
            vCutSlope = 1 / vCutSlope
            vFillSlope = 1 / vFillSlope
            vBenchSlope = 1 / vBenchSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If

        '---------------------------------------------------------
        ' Check user input
        If vCutSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "CutSlope", "DaylightBench")
            vCutSlope = CutSlopeDefault
        End If

        If vMaxCutHeight <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaxCutHeight", "DaylightBench")
            vMaxCutHeight = MaxCutHeightDefault
        End If

        If vFillSlope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FillSlope", "DaylightBench")
            vFillSlope = FillSlopeDefault
        End If

        If vMaxFillHeight <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "MaxFillHeight", "DaylightBench")
            vMaxFillHeight = MaxFillHeightDefault
        End If

        If vBenchWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "BenchWidth", "DaylightBench")
            vBenchWidth = BenchWidthDefault
        End If

        Dim oOrigin As New PointInMem
        Dim oTestPoint As New PointInMem
        '*********************************************************
        'Dim oIntersectionPointWithSurface As Point
        Dim oIntersectionPointWithSurface As IPoint = Nothing

        Dim oPrevTestPoint As New PointInMem
        Dim i As Integer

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

        Dim dHorzArray() As Double
        Dim dVertArray() As Double

        'define codes for points and links
        Dim sPointCodeArray(0 To 9, 0 To 1) As String
        Dim sLinkCodeArray(0 To 7, 0 To 1) As String

        FillCodesFromTable(sPointCodeArray, sLinkCodeArray)

        '---------------------------------------------------------
        ' Get alignment we're currently working from

        Dim oAlignmentId As ObjectId

        '---------------------------------------------------------
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        oTestPoint.Station = oOrigin.Station
        oTestPoint.Offset = oOrigin.Offset
        oTestPoint.Elevation = oOrigin.Elevation

        oPrevTestPoint.Station = oOrigin.Station
        oPrevTestPoint.Offset = oOrigin.Offset
        oPrevTestPoint.Elevation = oOrigin.Elevation

        '---------------------------------------------------------
        ' In layout mode
        If (corridorState.Mode = CorridorMode.Layout) Then

            corridorState.LayoutModeDisplayType = CorridorLayoutModeDisplay.DaylightBench
            corridorState.RecordError(CorridorError.CouldNotSolveInLayoutMode, CorridorErrorLevel.Informational, "", "", False)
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
            corridorState.RecordError(CorridorError.LogicalNameNotFound, CorridorErrorLevel.AsWarning, "Logical Name: 'TargetDTM'", "DaylightBench", True)
            Exit Sub
        End Try

        '*********************************************************
        'On Error GoTo ErrorHandler


        '---------------------------------------------------------
        ' Determine if in cut or fill situation
        Dim eFilOrCut As Utilities.FillOrCut
        eFilOrCut = Utilities.FillOrCut.UndefinedSituation

        If corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oOrigin) Then
            eFilOrCut = Utilities.FillOrCut.FillSituation
        Else
            eFilOrCut = Utilities.FillOrCut.CutSituation
        End If

        'make sure oOrigin is in the surface range
        Dim oCurrentAlignment As Alignment
        Dim oTargetDTM As Autodesk.Civil.DatabaseServices.Surface
        Dim dX, dY As Double
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
        oCurrentAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)
        oTargetDTM = tm.GetObject(oTargetDTMId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)

        Try
            oCurrentAlignment.PointLocation(oOrigin.Station, oOrigin.Offset, dX, dY)
            oTargetDTM.FindElevationAtXY(dX, dY)
        Catch
            corridorState.RecordError(CorridorError.ElevationAtStationNotFound, CorridorErrorLevel.AsWarning, "Origin Point", "DaylightBench", True)
            Exit Sub
        End Try


        ReDim dHorzArray(1)
        dHorzArray(1) = 0

        ReDim dVertArray(1)
        dVertArray(1) = 0

        'define variable for output parameters
        Dim dDaylightOffset As Double
        Dim dDaylightElevation As Double

        Dim iAddFromCutToFill As Integer
        If eFilOrCut = Utilities.FillOrCut.CutSituation Then
            iAddFromCutToFill = 0
        Else
            iAddFromCutToFill = 3
        End If

        'judge if need to rounding.
        'if daylight intersect with surface, need to rounding.
        Dim needRounding As Boolean
        needRounding = False

        'fix DID919850: nLoopLimit is used to prevent dead lock of the loop. Is the number 20 enough big for this SA?
        Dim nLoopLimit As Integer
        nLoopLimit = 50
        Dim nLoopCounter As Integer
        nLoopCounter = 0

        If eFilOrCut = Utilities.FillOrCut.CutSituation Then
            Do Until corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oTestPoint) 'Or
                '(corridorState.IntersectSurface(oTargetDTM, oAlignment, oTestPoint, Not (vSide = g_iLeft), 10000000000000#) Is Nothing)
                oPrevTestPoint.Elevation = oTestPoint.Elevation
                oPrevTestPoint.Offset = oTestPoint.Offset

                oTestPoint.Elevation = oTestPoint.Elevation + vMaxCutHeight
                oTestPoint.Offset = oTestPoint.Offset + dFlip * vMaxCutHeight / vCutSlope

                ReDim Preserve dHorzArray(UBound(dHorzArray) + 1)
                ReDim Preserve dVertArray(UBound(dVertArray) + 1)

                'test if oTestPoint is in the bound of target surface
                Try
                    oCurrentAlignment.PointLocation(oOrigin.Station, oTestPoint.Offset, dX, dY)
                    oTargetDTM.FindElevationAtXY(dX, dY)
                Catch
                    'oTestPoint is out of boundary, try to find the intersection point with target surface
                    Try
                        oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oPrevTestPoint, Not (vSide = Utilities.Left), vCutSlope)
                        dHorzArray(UBound(dHorzArray)) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(UBound(dVertArray)) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                        needRounding = True
                    Catch
                        oIntersectionPointWithSurface = Nothing
                        corridorState.RecordError(CorridorError.NoLinkIntersectFound, CorridorErrorLevel.AsWarning, "", "DaylightBench", True)
                        needRounding = False
                    End Try
                    Exit Do
                End Try

                '*********************************************************
                'On Error Resume Next
                Try
                    oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oPrevTestPoint, Not (vSide = Utilities.Left), vCutSlope)
                Catch
                    oIntersectionPointWithSurface = Nothing
                End Try
                '*********************************************************
                'On Error GoTo ErrorHandler

                Dim stopHere As Boolean
                stopHere = False
                Dim dtolerance As Double
                dtolerance = 0.0000001
                If Not oIntersectionPointWithSurface Is Nothing Then
                    ' we should stop if the intersection point is in the middle of the two test points.
                    If oPrevTestPoint.Offset < oTestPoint.Offset Then
                        stopHere = oIntersectionPointWithSurface.Offset < oTestPoint.Offset + dtolerance And oIntersectionPointWithSurface.Offset > oPrevTestPoint.Offset - dtolerance
                    Else
                        stopHere = oIntersectionPointWithSurface.Offset < oPrevTestPoint.Offset + dtolerance And oIntersectionPointWithSurface.Offset > oTestPoint.Offset - dtolerance
                    End If
                End If

                If stopHere Or corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oTestPoint) Then
                    If Not oIntersectionPointWithSurface Is Nothing Then
                        dHorzArray(UBound(dHorzArray)) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(UBound(dVertArray)) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                        needRounding = True
                    Else
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBench")
                        Exit Sub
                    End If

                    Exit Do
                Else
                    'add the bench
                    oPrevTestPoint.Elevation = oTestPoint.Elevation
                    oPrevTestPoint.Offset = oTestPoint.Offset

                    dHorzArray(UBound(dHorzArray)) = oTestPoint.Offset - oOrigin.Offset
                    dVertArray(UBound(dVertArray)) = oTestPoint.Elevation - oOrigin.Elevation

                    oTestPoint.Elevation = oTestPoint.Elevation + vBenchWidth * vBenchSlope
                    oTestPoint.Offset = oTestPoint.Offset + dFlip * vBenchWidth
                    'test the bench
                    ReDim Preserve dHorzArray(UBound(dHorzArray) + 1)
                    ReDim Preserve dVertArray(UBound(dVertArray) + 1)

                    'test if oTestPoint is in the bound of target surface
                    Try
                        oCurrentAlignment.PointLocation(oOrigin.Station, oTestPoint.Offset, dX, dY)
                        oTargetDTM.FindElevationAtXY(dX, dY)
                    Catch
                        'oTestPoint is out of boundary, try to find the intersection point with target surface
                        Try
                            oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oPrevTestPoint, Not (vSide = Utilities.Left), vCutSlope)
                            dHorzArray(UBound(dHorzArray)) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                            dVertArray(UBound(dVertArray)) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                            needRounding = False
                        Catch
                            oIntersectionPointWithSurface = Nothing
                            corridorState.RecordError(CorridorError.NoLinkIntersectFound, CorridorErrorLevel.AsWarning, "", "DaylightBench", True)
                            needRounding = False
                        End Try
                        Exit Do
                    End Try

                    If corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oTestPoint) Then
                        '*********************************************************
                        'On Error Resume Next
                        Try
                            oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oPrevTestPoint, Not (vSide = Utilities.Left), vBenchSlope)
                        Catch
                            oIntersectionPointWithSurface = Nothing
                        End Try
                        '*********************************************************
                        'On Error GoTo ErrorHandler

                        If Not oIntersectionPointWithSurface Is Nothing Then
                            dHorzArray(UBound(dHorzArray)) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                            dVertArray(UBound(dVertArray)) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                            needRounding = False
                        Else
                            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBench")
                            Exit Sub
                        End If
                        Exit Do
                    Else
                        'continue the loop
                        dHorzArray(UBound(dHorzArray)) = oTestPoint.Offset - oOrigin.Offset
                        dVertArray(UBound(dVertArray)) = oTestPoint.Elevation - oOrigin.Elevation
                    End If
                End If
                nLoopCounter = nLoopCounter + 1
                If nLoopCounter > nLoopLimit Then
                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBench")
                    Exit Sub
                End If
            Loop
        ElseIf eFilOrCut = Utilities.FillOrCut.FillSituation Then
            Do Until Not (corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oTestPoint)) 'Or
                '(corridorState.IntersectSurface(oTargetDTM, oAlignment, oTestPoint, Not (vSide = g_iLeft), -10000000000000#) Is Nothing)
                oPrevTestPoint.Elevation = oTestPoint.Elevation
                oPrevTestPoint.Offset = oTestPoint.Offset

                oTestPoint.Elevation = oTestPoint.Elevation - vMaxFillHeight
                oTestPoint.Offset = oTestPoint.Offset + dFlip * vMaxFillHeight / vFillSlope
                'retest
                ReDim Preserve dHorzArray(UBound(dHorzArray) + 1)
                ReDim Preserve dVertArray(UBound(dVertArray) + 1)

                'test if oTestPoint is in the bound of target surface
                Try
                    oCurrentAlignment.PointLocation(oOrigin.Station, oTestPoint.Offset, dX, dY)
                    oTargetDTM.FindElevationAtXY(dX, dY)
                Catch
                    'oTestPoint is out of boundary, try to find the intersection point with target surface
                    Try
                        oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oPrevTestPoint, Not (vSide = Utilities.Left), -vFillSlope)
                        dHorzArray(UBound(dHorzArray)) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(UBound(dVertArray)) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                        needRounding = True
                    Catch
                        oIntersectionPointWithSurface = Nothing
                        corridorState.RecordError(CorridorError.NoLinkIntersectFound, CorridorErrorLevel.AsWarning, "", "DaylightBench", True)
                        needRounding = False
                    End Try
                    Exit Do
                End Try

                '*********************************************************
                'On Error Resume Next
                Try
                    oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oPrevTestPoint, Not (vSide = Utilities.Left), -vFillSlope)
                Catch
                    oIntersectionPointWithSurface = Nothing
                End Try
                '*********************************************************
                'On Error GoTo ErrorHandler

                Dim stopHere As Boolean
                stopHere = False
                Dim dtolerance As Double
                dtolerance = 0.0000001
                If Not oIntersectionPointWithSurface Is Nothing Then
                    ' we should stop if the intersection point is in the middle of the two test points.
                    If oPrevTestPoint.Offset < oTestPoint.Offset Then
                        stopHere = oIntersectionPointWithSurface.Offset < oTestPoint.Offset + dtolerance And oIntersectionPointWithSurface.Offset > oPrevTestPoint.Offset - dtolerance
                    Else
                        stopHere = oIntersectionPointWithSurface.Offset < oPrevTestPoint.Offset + dtolerance And oIntersectionPointWithSurface.Offset > oTestPoint.Offset - dtolerance
                    End If
                End If

                If stopHere Or (Not corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oTestPoint)) Then

                    If Not oIntersectionPointWithSurface Is Nothing Then
                        dHorzArray(UBound(dHorzArray)) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(UBound(dVertArray)) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                        needRounding = True
                    Else
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBench")
                        Exit Sub
                    End If

                    Exit Do
                Else
                    'add the bench
                    oPrevTestPoint.Elevation = oTestPoint.Elevation
                    oPrevTestPoint.Offset = oTestPoint.Offset

                    dHorzArray(UBound(dHorzArray)) = oTestPoint.Offset - oOrigin.Offset
                    dVertArray(UBound(dVertArray)) = oTestPoint.Elevation - oOrigin.Elevation

                    oTestPoint.Elevation = oTestPoint.Elevation + vBenchWidth * vBenchSlope
                    oTestPoint.Offset = oTestPoint.Offset + dFlip * vBenchWidth
                    'test the bench
                    ReDim Preserve dHorzArray(UBound(dHorzArray) + 1)
                    ReDim Preserve dVertArray(UBound(dVertArray) + 1)

                    'test if oTestPoint is in the bound of target surface
                    Try
                        oCurrentAlignment.PointLocation(oOrigin.Station, oTestPoint.Offset, dX, dY)
                        oTargetDTM.FindElevationAtXY(dX, dY)
                    Catch
                        'oTestPoint is out of boundary, try to find the intersection point with target surface
                        Try
                            oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oPrevTestPoint, Not (vSide = Utilities.Left), -vFillSlope)
                            dHorzArray(UBound(dHorzArray)) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                            dVertArray(UBound(dVertArray)) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                            needRounding = False
                        Catch
                            oIntersectionPointWithSurface = Nothing
                            corridorState.RecordError(CorridorError.NoLinkIntersectFound, CorridorErrorLevel.AsWarning, "", "DaylightBench", True)
                            needRounding = False
                        End Try
                        Exit Do
                    End Try

                    If Not corridorState.IsAboveSurface(oTargetDTMId, oAlignmentId, oTestPoint) Then
                        '*********************************************************
                        'On Error Resume Next
                        Try
                            oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oPrevTestPoint, Not (vSide = Utilities.Left), vBenchSlope)
                        Catch
                            oIntersectionPointWithSurface = Nothing
                        End Try
                        '*********************************************************
                        'On Error GoTo ErrorHandler

                        If Not oIntersectionPointWithSurface Is Nothing Then
                            dHorzArray(UBound(dHorzArray)) = oIntersectionPointWithSurface.Offset - oOrigin.Offset
                            dVertArray(UBound(dVertArray)) = oIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                            needRounding = False
                        Else
                            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBench")
                            Exit Sub
                        End If

                        Exit Do
                    Else
                        'continue the loop
                        dHorzArray(UBound(dHorzArray)) = oTestPoint.Offset - oOrigin.Offset
                        dVertArray(UBound(dVertArray)) = oTestPoint.Elevation - oOrigin.Elevation
                    End If
                End If
            Loop
            nLoopCounter = nLoopCounter + 1
            If nLoopCounter > nLoopLimit Then
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "DaylightBench")
                Exit Sub
            End If
        End If

        Dim j As Integer

        Dim dMaterialThick As Double
        Dim strMaterialName As String
        Dim dCutMaterialThick As Double
        Dim strCutMaterialName As String = ""
        Dim dFillMaterialThick As Double
        Dim strFillMaterialName As String = ""
        Dim dBenchMaterialThick As Double
        Dim strBenchMaterialName As String = ""

        If Abs(vFillSlope) + 0.000001 > vSlopeLimit1 Then
            dFillMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vFillSlope))
            If Utilities.GetVersionInt(corridorState) < 2011 Then
                dFillMaterialThick = vMaterialThickness1
            End If
            strFillMaterialName = vMaterialName1
        ElseIf Abs(vFillSlope) + 0.000001 > vSlopeLimit2 Then
            dFillMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vFillSlope))
            If Utilities.GetVersionInt(corridorState) < 2011 Then
                dFillMaterialThick = vMaterialThickness2
            End If
            strFillMaterialName = vMaterialName2
        ElseIf Abs(vFillSlope) + 0.000001 > vSlopeLimit3 Then
            dFillMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vFillSlope))
            If Utilities.GetVersionInt(corridorState) < 2011 Then
                dFillMaterialThick = vMaterialThickness3
            End If
            strFillMaterialName = vMaterialName3
        Else
            dFillMaterialThick = -1.0#
        End If
        If Abs(vCutSlope) + 0.000001 > vSlopeLimit1 Then
            dCutMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vCutSlope))
            If Utilities.GetVersionInt(corridorState) < 2011 Then
                dCutMaterialThick = vMaterialThickness1
            End If
            strCutMaterialName = vMaterialName1
        ElseIf Abs(vCutSlope) + 0.000001 > vSlopeLimit2 Then
            dCutMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vCutSlope))
            If Utilities.GetVersionInt(corridorState) < 2011 Then
                dCutMaterialThick = vMaterialThickness2
            End If
            strCutMaterialName = vMaterialName2
        ElseIf Abs(vCutSlope) + 0.000001 > vSlopeLimit3 Then
            dCutMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vCutSlope))
            If Utilities.GetVersionInt(corridorState) < 2011 Then
                dCutMaterialThick = vMaterialThickness3
            End If
            strCutMaterialName = vMaterialName3
        Else
            dCutMaterialThick = -1.0#
        End If
        If Abs(vBenchSlope) + 0.000001 > vSlopeLimit1 Then
            dBenchMaterialThick = vMaterialThickness1 / Math.Cos(Math.Atan(vBenchSlope))
            If Utilities.GetVersionInt(corridorState) < 2011 Then
                dBenchMaterialThick = vMaterialThickness1
            End If
            strBenchMaterialName = vMaterialName1
        ElseIf Abs(vBenchSlope) + 0.000001 > vSlopeLimit2 Then
            dBenchMaterialThick = vMaterialThickness2 / Math.Cos(Math.Atan(vBenchSlope))
            If Utilities.GetVersionInt(corridorState) < 2011 Then
                dBenchMaterialThick = vMaterialThickness2
            End If
            strBenchMaterialName = vMaterialName2
        ElseIf Abs(vBenchSlope) + 0.000001 > vSlopeLimit3 Then
            dBenchMaterialThick = vMaterialThickness3 / Math.Cos(Math.Atan(vBenchSlope))
            If Utilities.GetVersionInt(corridorState) < 2011 Then
                dBenchMaterialThick = vMaterialThickness3
            End If
            strBenchMaterialName = vMaterialName3
        Else
            dBenchMaterialThick = -1.0#
        End If

        Dim oMaterialPt1 As Point
        Dim oMaterialPt2 As Point
        'Dim oShapeLinkArray(1 To 4) As Link
        Dim oShapeLinkArray(0 To 3) As Link

        'add points, links and codes
        Dim tempRoadPt As Point
        oLinkPointArray(0) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        tempRoadPt = oLinkPointArray(0)
        For i = 1 To UBound(dHorzArray) - 1

            If (i Mod 2) = 0 Then
                j = 2 'P2
            ElseIf i = 1 Then
                j = 1 'P1
            Else
                j = 3 'P3
            End If

            oLinkPointArray(0) = tempRoadPt
            Utilities.AddCodeToPoint(j + iAddFromCutToFill, corridorPoints, oLinkPointArray(0).Index, sPointCodeArray)

            If i <> UBound(dHorzArray) - 1 Then
                oLinkPointArray(1) = corridorPoints.Add(dHorzArray(i + 1), dVertArray(i + 1), "")
                tempRoadPt = oLinkPointArray(1)
                oLink1 = oCorridorLinks.Add(oLinkPointArray, "")
                Utilities.AddCodeToLink(1, oCorridorLinks, oLink1.Index, sLinkCodeArray)
                ' add new code "Daylight" to P1-P2, P3-P2 links (but not the end link)
                If (i Mod 2) = 1 Then
                    oLink1.Codes.TryAdd(sLinkCodeArray(4, 0))
                    oLink1.Codes.TryAdd(sLinkCodeArray(6, 0))
                Else
                    oLink1.Codes.TryAdd(sLinkCodeArray(7, 0))
                End If

                If (j = 2 And vPlaceMaterial = 0) Or (j <> 2 And eFilOrCut = Utilities.FillOrCut.CutSituation And (vPlaceMaterial = 0 Or vPlaceMaterial = 1)) Or _
                                                 (j <> 2 And eFilOrCut = Utilities.FillOrCut.FillSituation And vPlaceMaterial <> 3) Then
                    If j = 2 Then
                        dMaterialThick = dBenchMaterialThick
                        strMaterialName = strBenchMaterialName
                    ElseIf eFilOrCut = Utilities.FillOrCut.CutSituation Then
                        dMaterialThick = dCutMaterialThick
                        strMaterialName = strCutMaterialName
                    Else
                        dMaterialThick = dFillMaterialThick
                        strMaterialName = strFillMaterialName
                    End If
                    If dMaterialThick > 0 Then
                        oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                        oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                        oShapeLinkArray(0) = oLink1
                        oLinkPointArray(0) = oLink1.Points.Item(1)
                        oLinkPointArray(1) = oMaterialPt2
                        oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                        oLinkPointArray(0) = oMaterialPt2
                        oLinkPointArray(1) = oMaterialPt1
                        oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(5, 0))
                        oLinkPointArray(0) = oMaterialPt1
                        oLinkPointArray(1) = oLink1.Points.Item(0)
                        oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                        oShapes.Add(oShapeLinkArray, strMaterialName)
                    Else
                        oLink1.Codes.TryAdd(sLinkCodeArray(5, 0))
                    End If
                Else
                    oLink1.Codes.TryAdd(sLinkCodeArray(5, 0))
                End If
            End If

        Next i

        'now begin rounding the last link
        'Modify the type of tesselatedPts from Point to IPoint for defect 997863
        Dim tesselatedPts() As IPoint
        Dim nIndex As Integer
        Dim dTangentLength1 As Double
        Dim dTangentLength2 As Double
        Dim dSlope2 As Double
        Dim dblOffset As Double
        Dim dblHeightDifference As Double
        Dim oLink As Link
        Dim oSampleBeginPoint As New PointInMem
        Dim oSampleEndPoint As New PointInMem
        Dim arrSampledSectionLinks As SampledSectionLinkCollection
        Dim oSampledSectionLink As SampledSectionLink
        Dim bSuccedd As Boolean

        If needRounding And vRoundingOption <> Utilities.RoundingOption.NoneType Then
            ReDim tesselatedPts(vRoundingTesselation + 2)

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
            Dim dSlope As Double
            If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                dSlope = vCutSlope
            Else
                dSlope = -1.0# * vFillSlope
            End If
            dTangentLength1 = Abs(dHorzArray(UBound(dHorzArray)) - dHorzArray(UBound(dHorzArray) - 1)) * Abs(Cos(Atan(dSlope)))
            bSuccedd = Utilities.GetRoundingCurve(oIntersectionPointWithSurface, dSlope, dSlope2, vRoundingOption, vRoundingBy, _
                            vRoundingParameter, vRoundingTesselation, dTangentLength1, dTangentLength2, Not (vSide = Utilities.Left), tesselatedPts)
            If bSuccedd = False Then
                Utilities.RecordError(corridorState, CorridorError.Success, "Utilities.GetRoundingCurve", "DaylightBench")
                Exit Sub
            Else
                corridorPoints.Add(dHorzArray(UBound(dHorzArray)), dVertArray(UBound(dVertArray)), sPointCodeArray(9, 0))
                tesselatedPts(0) = oLinkPointArray(0)
                For nIndex = 1 To vRoundingTesselation + 1
                    dblOffset = tesselatedPts(nIndex).Offset - oOrigin.Offset
                    dblHeightDifference = tesselatedPts(nIndex).Elevation - oOrigin.Elevation
                    If nIndex < vRoundingTesselation + 1 Then
                        tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, "")
                    Else
                        tesselatedPts(nIndex) = corridorPoints.Add(dblOffset, dblHeightDifference, sPointCodeArray(2, 0))
                        If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                            Utilities.AddCodeToPoint(7, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                        Else
                            Utilities.AddCodeToPoint(8, corridorPoints, tesselatedPts(nIndex).Index, sPointCodeArray)
                        End If
                    End If
                    oLinkPointArray(0) = tesselatedPts(nIndex - 1)
                    oLinkPointArray(1) = tesselatedPts(nIndex)
                    oLink = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
                    If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                        oLink.Codes.TryAdd(sLinkCodeArray(2, 0))
                        oLink.Codes.TryAdd(sLinkCodeArray(2, 1)) 'cut
                    Else
                        oLink.Codes.TryAdd(sLinkCodeArray(3, 0))
                        oLink.Codes.TryAdd(sLinkCodeArray(3, 1)) 'fill
                    End If
                    If (eFilOrCut = Utilities.FillOrCut.CutSituation And (vPlaceMaterial = 0 Or vPlaceMaterial = 1)) Or _
                        (eFilOrCut = Utilities.FillOrCut.FillSituation And vPlaceMaterial <> 3) Then
                        If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                            dMaterialThick = dCutMaterialThick
                            strMaterialName = strCutMaterialName
                        Else
                            dMaterialThick = dFillMaterialThick
                            strMaterialName = strFillMaterialName
                        End If
                        If dMaterialThick > 0.0# Then
                            oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                            oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                            oShapeLinkArray(0) = oLink
                            oLinkPointArray(0) = oLink.Points.Item(1)
                            oLinkPointArray(1) = oMaterialPt2
                            oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                            oLinkPointArray(0) = oMaterialPt2
                            oLinkPointArray(1) = oMaterialPt1
                            oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(5, 0))
                            oLinkPointArray(0) = oMaterialPt1
                            oLinkPointArray(1) = oLink.Points.Item(0)
                            oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                            oShapes.Add(oShapeLinkArray, strMaterialName)
                        Else
                            oLink.Codes.TryAdd(sLinkCodeArray(5, 0))
                        End If
                    Else
                        oLink.Codes.TryAdd(sLinkCodeArray(5, 0))
                    End If

                Next nIndex
                dDaylightOffset = tesselatedPts(UBound(tesselatedPts) - 1).Offset
                dDaylightElevation = tesselatedPts(UBound(tesselatedPts) - 1).Elevation
            End If
        Else
            oLinkPointArray(1) = corridorPoints.Add(dHorzArray(UBound(dHorzArray)), dVertArray(UBound(dVertArray)), "")
            oLink1 = oCorridorLinks.Add(oLinkPointArray, "")
            oLink1.Codes.TryAdd(sLinkCodeArray(1, 0))
            If eFilOrCut = Utilities.FillOrCut.CutSituation Then
                Utilities.AddCodeToPoint(7, corridorPoints, oLinkPointArray(1).Index, sPointCodeArray)
                oLink1.Codes.TryAdd(sLinkCodeArray(2, 0))
                oLink1.Codes.TryAdd(sLinkCodeArray(2, 1)) 'cut
            Else
                Utilities.AddCodeToPoint(8, corridorPoints, oLinkPointArray(1).Index, sPointCodeArray)
                oLink1.Codes.TryAdd(sLinkCodeArray(3, 0))
                oLink1.Codes.TryAdd(sLinkCodeArray(3, 1)) 'fill
            End If
            If (eFilOrCut = Utilities.FillOrCut.CutSituation And (vPlaceMaterial = 0 Or vPlaceMaterial = 1)) Or _
                (eFilOrCut = Utilities.FillOrCut.FillSituation And vPlaceMaterial <> 3) Then
                If Not needRounding Then
                    dMaterialThick = dBenchMaterialThick
                    strMaterialName = strBenchMaterialName
                ElseIf eFilOrCut = Utilities.FillOrCut.CutSituation Then
                    dMaterialThick = dCutMaterialThick
                    strMaterialName = strCutMaterialName
                Else
                    dMaterialThick = dFillMaterialThick
                    strMaterialName = strFillMaterialName
                End If
                If dMaterialThick > 0 Then
                    oMaterialPt1 = corridorPoints.Add(oLinkPointArray(0).Offset, oLinkPointArray(0).Elevation - dMaterialThick, "")
                    oMaterialPt2 = corridorPoints.Add(oLinkPointArray(1).Offset, oLinkPointArray(1).Elevation - dMaterialThick, "")
                    oShapeLinkArray(0) = oLink1
                    oLinkPointArray(0) = oLink1.Points.Item(1)
                    oLinkPointArray(1) = oMaterialPt2
                    oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oMaterialPt2
                    oLinkPointArray(1) = oMaterialPt1
                    oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(5, 0))
                    oLinkPointArray(0) = oMaterialPt1
                    oLinkPointArray(1) = oLink1.Points.Item(0)
                    oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oShapes.Add(oShapeLinkArray, strMaterialName)
                Else
                    oLink1.Codes.TryAdd(sLinkCodeArray(5, 0))
                End If
            Else
                oLink1.Codes.TryAdd(sLinkCodeArray(5, 0))
            End If
            dDaylightOffset = dHorzArray(UBound(dHorzArray)) + oOrigin.Offset
            dDaylightElevation = dVertArray(UBound(dVertArray)) + oOrigin.Elevation
        End If

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        If corridorState.Mode <> CorridorMode.Layout Then
            oParam = oParamsDouble.Add("Daylight Offset", dDaylightOffset)
            If Not oParam Is Nothing Then
                oParam.DisplayName = "1381"
                oParam.Access = ParamAccessType.Output
            End If

            oParam = oParamsDouble.Add("Daylight Elevation", dDaylightElevation)
            If Not oParam Is Nothing Then
                oParam.DisplayName = "1382"
                oParam.Access = ParamAccessType.Output
            End If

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
        oParamsDouble.Add("MaxCutHeight", Math.Abs(vMaxCutHeight))
        oParamsDouble.Add("MaxFillHeight", Math.Abs(vMaxFillHeight))
        oParamsDouble.Add("BenchWidth", Math.Abs(vBenchWidth))

        If sVersion <> Utilities.R2005 Then
            'don't convert
        Else
            'R2005
            vCutSlope = 1 / vCutSlope
            vFillSlope = 1 / vFillSlope
            vBenchSlope = 1 / vBenchSlope
            vSlopeLimit1 = 1 / vSlopeLimit1
            vSlopeLimit2 = 1 / vSlopeLimit2
            vSlopeLimit3 = 1 / vSlopeLimit3
        End If
        oParamsDouble.Add("CutSlope", vCutSlope)
        oParamsDouble.Add("FillSlope", vFillSlope)
        oParamsDouble.Add("BenchSlope", vBenchSlope)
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
        '    sPointCodeArray(2, 0) = g_AllCodes.g_sDaylight.sCode
        '    sPointCodeArray(2, 1) = g_AllCodes.g_sDaylight_Cut.sCode
        sPointCodeArray(2, 0) = Codes.BenchIn.Code
        'P3 in cut
        sPointCodeArray(3, 0) = Codes.BenchOut.Code
        'P1 in fill
        sPointCodeArray(4, 0) = Codes.HingeFill.Code
        sPointCodeArray(4, 1) = Codes.Hinge.Code
        'P2 in fill
        '    sPointCodeArray(5, 0) = g_AllCodes.g_sDaylight.sCode
        '    sPointCodeArray(5, 1) = g_AllCodes.g_sDaylight_Fill.sCode
        sPointCodeArray(5, 0) = Codes.BenchIn.Code
        'P3 in fill
        sPointCodeArray(6, 0) = Codes.BenchOut.Code
        'P4 in cut (the point where the daylight slope intercepts the existing ground surface)
        sPointCodeArray(7, 0) = Codes.Daylight.Code
        sPointCodeArray(7, 1) = Codes.DaylightCut.Code
        'P4 in fill (the point where the daylight slope intercepts the existing ground surface)
        sPointCodeArray(8, 0) = Codes.Daylight.Code
        sPointCodeArray(8, 1) = Codes.DaylightFill.Code

        sPointCodeArray(9, 0) = "Before_Rounding"

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(2, 0) = Codes.Daylight.Code
        sLinkCodeArray(2, 1) = Codes.DaylightCut.Code
        sLinkCodeArray(3, 0) = Codes.Daylight.Code
        sLinkCodeArray(3, 1) = Codes.DaylightFill.Code
        sLinkCodeArray(4, 0) = Codes.Daylight.Code ' new code for P1-P2, P3-P2 links
        sLinkCodeArray(5, 0) = Codes.Datum.Code
        sLinkCodeArray(6, 0) = Codes.Slope_Link.Code 'fill/cut slope links
        sLinkCodeArray(7, 0) = Codes.Bench.Code  'bench slope links

    End Sub

End Class
