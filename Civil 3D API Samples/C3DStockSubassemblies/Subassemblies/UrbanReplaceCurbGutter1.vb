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



Public Class UrbanReplaceCurbGutter1
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: UrbanReplaceCurbGutter1
    '
    '    Description: Inserts links for a standard shape concrete curb-and-gutter
    '                 with subbase. Dimensions of the shape are controlled by
    '                 user-defined input parameters.
    '
    '    Logical Names: <none>
    '
    '    Parameters: Name           Type        Optional    Default Value   Description
    '                --------------------------------------------------------------
    '                Side           long        yes         Right           Specifies which wide the subassembly is inserted towards.
    '                FlangePointOffset double   yes         10
    '                SidewalkPoint  string      yes         none
    '                MaxMilling     double      yes         0.20833
    '                DesirableLift  double      yes         0.29167
    '                MinSodSlope    double      yes         2(%)
    '                MaxSodSlope    double      yes         6(%)
    '                MarkInsidePoint string     yes         none
    '                SubbaseDepth   double      yes         1.5             Depth to subbase at the flange point. Use zero if no subbase.
    '                SubbaseExt     double      yes         1.0             Distance the subbase is extended beyond the back-of-curb.  Use zero to terminate the subbase at the back-of-curb.
    '                UseSE          long        yes         True            True to use the outside lane superelevation slope for the subbase layer False to specify a numeric %slope
    '                SubbaseSlope   double      yes         -2(%)           % slope of the subbase layer.  Not used if Use SE is set to True.
    '                DimensionA     double      yes         7(in)           Depth of the gutter at the flange point.
    '                DimensionB     double      yes         16(in)          Width from the flange point to the gutter flowline.
    '                DimensionC     double      yes         1(in)           Depth from the flange point to the gutter flowline.
    '                DimensionD     double      yes         6(in)           Height of curb from the gutter flowline to the top-of-curb.
    '                DimensionE     double      yes         8(in)           Width from the gutter flowline to the back-of-curb.
    '                DimensionF     double      yes         6(in)           Width of the top-of-curb.
    '                DimensionG     double      yes         13(in)          Height of the back-of-curb.


    ' --------------------------------------------------------------------------
    ' Default values for input parameters.

    Private Const SideDefault = Utilities.Right
    Private Const FlangePointOffsetDefault = 10
    Private Const SidewalkPointDefault = "none"
    Private Const MaxMillingDefault = 0.20833
    Private Const DesirableLiftDefault = 0.29167
    Private Const MinSodSlopeDefault = 0.02
    Private Const MaxSodSlopeDefault = 0.06
    Private Const MarkInsidePointDefault = "none"
    Private Const SubbaseDepthDefault = 1.5
    Private Const SubbaseExtDefault = 1.0#
    Private Const UseSEDefault = Utilities.ITrue
    Private Const SubbaseSlopeDefault = -0.02
    Private Const DimensionADefault = 0.58333
    Private Const DimensionBDefault = 1.33333
    Private Const DimensionCDefault = 0.08333
    Private Const DimensionDDefault = 0.5
    Private Const DimensionEDefault = 0.66667
    Private Const DimensionFDefault = 0.5
    Private Const DimensionGDefault = 1.08333

    Private Const VerticalSlopeDefault = 300 ' Vertical links have to be made slighly non vertical (30000% slope)


    ' --------------------------------------------------------------------------
    ' Return logical names used by this script.
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Inside Edge of Sidewalk Alignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "6890"

        oParamLong = oParamsLong.Add("Flange Point", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "6891"

        oParamLong = oParamsLong.Add("Inside Edge of Sidewalk Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "6892"

        oParamLong = oParamsLong.Add("EGTopSurf", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "6893"

    End Sub

    ' --------------------------------------------------------------------------
    ' Return input parameters required by this script.
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)
        '---------------------------------------------------------

        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString


        '---------------------------------------------------------
        ' Add the input parameters we use in this script.

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("FlangePointOffset", FlangePointOffsetDefault)
        oParamsString.Add("SidewalkPoint", SidewalkPointDefault)
        oParamsDouble.Add("MaxMilling", MaxMillingDefault)
        oParamsDouble.Add("DesirableLift", DesirableLiftDefault)
        oParamsDouble.Add("MinSodSlope", MinSodSlopeDefault)
        oParamsDouble.Add("MaxSodSlope", MaxSodSlopeDefault)
        oParamsString.Add("MarkInsidePoint", MarkInsidePointDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)
        oParamsDouble.Add("SubbaseExt", SubbaseExtDefault)
        oParamsDouble.Add("SubbaseSlope", SubbaseSlopeDefault)
        oParamsLong.Add("SubbaseSlopeMethod", 2)  '2 means "Fixed Slope"
        oParamsDouble.Add("DimensionA", DimensionADefault)
        oParamsDouble.Add("DimensionB", DimensionBDefault)
        oParamsDouble.Add("DimensionC", DimensionCDefault)
        oParamsDouble.Add("DimensionD", DimensionDDefault)
        oParamsDouble.Add("DimensionE", DimensionEDefault)
        oParamsDouble.Add("DimensionF", DimensionFDefault)
        oParamsDouble.Add("DimensionG", DimensionGDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Return output parameters returned by this script.
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Sod Strip Slope", 0)
        oParam.DisplayName = "6880"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Gutter Slope", 0)
        oParam.DisplayName = "6881"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Compute the UrbanReplaceCurbGutter1.
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)
        '---------------------------------------------------------

        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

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
        ' Now fetch a few parameters we're interested in.

        '*********************************************************
        'On Error Resume Next


        '---------------------------------------------------------
        ' Flip about Y-axis.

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
        ' UrbanReplaceCurbGutter1 dimensions.

        Dim vFlangePointOffset As Double
        Try
            vFlangePointOffset = oParamsDouble.Value("FlangePointOffset")
        Catch
            vFlangePointOffset = FlangePointOffsetDefault
        End Try

        If vFlangePointOffset < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "FlangePointOffset", "UrbanReplaceCurbGutter1")
            vFlangePointOffset = FlangePointOffsetDefault
        End If

        vFlangePointOffset = Abs(vFlangePointOffset) * dFlip

        Dim vSidewalkPoint As String
        Try
            vSidewalkPoint = oParamsString.Value("SidewalkPoint")
        Catch
            vSidewalkPoint = SidewalkPointDefault
        End Try

        vSidewalkPoint = UCase(vSidewalkPoint)

        Dim vMaxMilling As Double
        Try
            vMaxMilling = oParamsDouble.Value("MaxMilling")
        Catch
            vMaxMilling = MaxMillingDefault
        End Try

        If vMaxMilling < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "MaxMilling", "UrbanReplaceCurbGutter1")
            vMaxMilling = MaxMillingDefault
        End If

        Dim vDesirableLift As Double
        Try
            vDesirableLift = oParamsDouble.Value("DesirableLift")
        Catch
            vDesirableLift = DesirableLiftDefault
        End Try

        If vDesirableLift < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DesirableLift", "UrbanReplaceCurbGutter1")
            vDesirableLift = DesirableLiftDefault
        End If

        Dim vMinSodSlope As Double
        Try
            vMinSodSlope = oParamsDouble.Value("MinSodSlope")
        Catch
            vMinSodSlope = MinSodSlopeDefault
        End Try


        Dim vMaxSodSlope As Double
        Try
            vMaxSodSlope = oParamsDouble.Value("MaxSodSlope")
        Catch
            vMaxSodSlope = MaxSodSlopeDefault
        End Try


        Dim vMarkInsidePoint As String
        Try
            vMarkInsidePoint = oParamsString.Value("MarkInsidePoint")
        Catch
            vMarkInsidePoint = MarkInsidePointDefault
        End Try

        vMarkInsidePoint = UCase(vMarkInsidePoint)

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "UrbanReplaceCurbGutter1")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        Dim vSubbaseExt As Double
        Try
            vSubbaseExt = oParamsDouble.Value("SubbaseExt")
        Catch
            vSubbaseExt = SubbaseExtDefault
        End Try

        If vSubbaseExt < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseExt", "UrbanReplaceCurbGutter1")
            vSubbaseExt = SubbaseDepthDefault
        End If

        Dim vUseSE As Long

        Dim vSubbaseSlope As Double
        Try
            vSubbaseSlope = oParamsDouble.Value("SubbaseSlope")
        Catch
            vSubbaseSlope = SubbaseSlopeDefault
        End Try

        Dim vSubbaseSlopeMethod As Long
        Try
            vSubbaseSlopeMethod = oParamsLong.Value("SubbaseSlopeMethod")
        Catch
            vSubbaseSlopeMethod = 2 '2 means "Fixed Slope"
        End Try

        Dim vDimensionA As Double
        Try
            vDimensionA = oParamsDouble.Value("DimensionA")
        Catch
            vDimensionA = DimensionADefault
        End Try

        If vDimensionA <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionA", "UrbanReplaceCurbGutter1")
            vDimensionA = DimensionADefault
        End If

        Dim vDimensionB As Double
        Try
            vDimensionB = oParamsDouble.Value("DimensionB")
        Catch
            vDimensionB = DimensionBDefault
        End Try

        If vDimensionB <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionB", "UrbanReplaceCurbGutter1")
            vDimensionB = DimensionBDefault
        End If

        Dim vDimensionC As Double
        Try
            vDimensionC = oParamsDouble.Value("DimensionC")
        Catch
            vDimensionC = DimensionCDefault
        End Try

        If vDimensionC <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionC", "UrbanReplaceCurbGutter1")
            vDimensionC = DimensionCDefault
        End If

        Dim vDimensionD As Double
        Try
            vDimensionD = oParamsDouble.Value("DimensionD")
        Catch
            vDimensionD = DimensionDDefault
        End Try

        If vDimensionD <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionD", "UrbanReplaceCurbGutter1")
            vDimensionD = DimensionDDefault
        End If

        Dim vDimensionE As Double
        Try
            vDimensionE = oParamsDouble.Value("DimensionE")
        Catch
            vDimensionE = DimensionEDefault
        End Try

        If vDimensionE <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionE", "UrbanReplaceCurbGutter1")
            vDimensionE = DimensionEDefault
        End If

        Dim vDimensionF As Double
        Try
            vDimensionF = oParamsDouble.Value("DimensionF")
        Catch
            vDimensionF = DimensionFDefault
        End Try

        If vDimensionF <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionF", "UrbanReplaceCurbGutter1")
            vDimensionF = DimensionFDefault
        End If

        Dim vDimensionG As Double
        Try
            vDimensionG = oParamsDouble.Value("DimensionG")
        Catch
            vDimensionG = DimensionGDefault
        End Try

        If vDimensionG <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionG", "UrbanReplaceCurbGutter1")
            vDimensionG = DimensionGDefault
        End If

        '-----------------------------------------------------------
        ' Change units to foot or meter.

        '    Dim dDivisor As Double
        '    dDivisor = GetProjectUnitsDivisor()
        '    vDimensionA = vDimensionA / dDivisor
        '    vDimensionB = vDimensionB / dDivisor
        '    vDimensionC = vDimensionC / dDivisor
        '    vDimensionD = vDimensionD / dDivisor
        '    vDimensionE = vDimensionE / dDivisor
        '    vDimensionF = vDimensionF / dDivisor
        '    vDimensionG = vDimensionG / dDivisor

        '---------------------------------------------------------
        ' Get alignment we're currently working from.
        Dim oAlignment As Alignment
        Dim oAlignmentId As ObjectId

        '---------------------------------------------------------
        ' Set up projection ray origin.
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        '---------------------------------------------------------
        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim dSidewalkPointX As Double
        Dim dSidewalkPointY As Double
        Dim dP1X As Double
        Dim dP1Y As Double
        Dim dP4X As Double
        Dim dP4Y As Double

        Dim dSodWidth As Double

        ' key steps:
        ' 1. calculate SidewalkPoint
        ' 2. calculate P4. Sometimes we have to calculate P1 (FlangePoint) first.
        ' 3. adjust P4 and P1
        ' 4. calculate other points based on SidewalkPoint and P4

        If corridorState.Mode = CorridorMode.Layout Then
            dSidewalkPointX = 0
            dSidewalkPointY = 0
            dP1X = vFlangePointOffset - oOrigin.Offset
            dSodWidth = Abs(dP1X - dSidewalkPointX) - vDimensionB - vDimensionE

            dP4X = dSidewalkPointX + dFlip * dSodWidth
            dP4Y = dSidewalkPointY - vMinSodSlope * dSodWidth

            dP1Y = dP4Y - vDimensionD + vDimensionC

        Else
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            ' If in corridor mode, use the outside lane superelevation slope for the subbase layer.

            If nVersion < 2012 Then
                Try
                    vUseSE = oParamsLong.Value("UseSE")
                Catch
                    vUseSE = UseSEDefault
                End Try

                If vUseSE = Utilities.ITrue Then
                    If vSide = Utilities.Left Then
                        Try
                            vSubbaseSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                        Catch
                        End Try
                    Else
                        Try
                            vSubbaseSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                        Catch
                        End Try
                    End If
                End If
            Else
                'from C3D 2012, "UseSE" is replaced by "SubbaseSlopeMethod" 0 - LO, 1 - LI, 2 - fixed slope
                If corridorState.Mode = CorridorMode.Design And vSubbaseSlopeMethod <> 2 Then
                    oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                    Try
                        If vSide = Utilities.Left Then
                            If vSubbaseSlopeMethod = 0 Then
                                vSubbaseSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                            Else
                                vSubbaseSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                            End If
                        Else
                            If vSubbaseSlopeMethod = 0 Then
                                vSubbaseSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                            Else
                                vSubbaseSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                            End If
                        End If
                    Catch
                    End Try
                End If
            End If

            ' Get existing surface
            'Dim oSurface As IAeccSurface
            Dim oSurfaceId As ObjectId

            ' surface is mandatory
            Try
                oSurfaceId = oParamsSurface.Value("EGTopSurf")
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "UrbanReplaceCurbGutter1")
                Exit Sub
            End Try

            ' temp variables
            Dim dTempElevation As Double
            Dim dTempOffset As Double
            Dim dMarkStation As Double 'markpoint's station, offset, elevation
            Dim dMarkOffset As Double
            Dim dMarkElevation As Double

            '------------------------------------------------------------------------
            ' calculate SidewalkPointX
            Dim oHA_SidewalkPoint As WidthOffsetTarget = Nothing

            Dim oMP_SidewalkPoint As ParamPoint = Nothing

            Try
                oHA_SidewalkPoint = oParamsOffsetTarget.Value("Inside Edge of Sidewalk Alignment")
            Catch
                oHA_SidewalkPoint = Nothing
            End Try

            If Not oHA_SidewalkPoint Is Nothing Then
                Dim dXOnSidewalkPoint As Double
                Dim dYOnSidewalkPoint As Double
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oHA_SidewalkPoint, Utilities.GetSide(vSide), dTempOffset, dXOnSidewalkPoint, dYOnSidewalkPoint) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Inside Edge of Sidewalk Alignment", "UrbanReplaceCurbGutter1")
                    dSidewalkPointX = 0 ' use default value if failed to get alignment
                Else
                    dSidewalkPointX = dTempOffset - oOrigin.Offset
                End If
            Else
                ' if no alignment provided, get the marked point(to Left Flange)
                ' Dim oMP_SidewalkPoint As ParamPoint
                Try
                    oMP_SidewalkPoint = Utilities.GetMarkedPoint(vSidewalkPoint, corridorState)
                Catch
                    oMP_SidewalkPoint = Nothing
                End Try
                If Not oMP_SidewalkPoint Is Nothing Then
                    'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
                    Try
                        oAlignment.StationOffset(oMP_SidewalkPoint.Station, oMP_SidewalkPoint.Offset, dMarkStation, dMarkOffset)
                    Catch
                    End Try

                    dMarkElevation = oMP_SidewalkPoint.Elevation

                    dSidewalkPointX = dMarkOffset - oOrigin.Offset
                    dSidewalkPointY = dMarkElevation - oOrigin.Elevation
                Else
                    ' if no alignment and no marked point, use the default value
                    dSidewalkPointX = 0
                End If

            End If

            '------------------------------------------------------------------------
            ' calculate SidewalkPointY
            Dim oVA_SidewalkPoint As SlopeElevationTarget

            Dim dSidewalkPointElevation As Double

            'Err.Clear()
            Try
                oVA_SidewalkPoint = oParamsElevationTarget.Value("Outside Edge of Sidewalk Profile")
            Catch
                oVA_SidewalkPoint = Nothing
            End Try

            If Not oVA_SidewalkPoint Is Nothing Then
                Try
                    dSidewalkPointElevation = oVA_SidewalkPoint.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))

                    dSidewalkPointY = dSidewalkPointElevation - oOrigin.Elevation
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Edge of Sidewalk Profile", "UrbanReplaceCurbGutter1")
                End Try
            Else
                ' if no profile, find out the surface elevation.
                If Not oSurfaceId = Nothing And oMP_SidewalkPoint Is Nothing Then
                    Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dSidewalkPointX + oOrigin.Offset, dTempElevation)
                    dSidewalkPointY = dTempElevation - oOrigin.Elevation
                Else
                    ' no profile, no surface, no marked point, throws error message
                    If oMP_SidewalkPoint Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "UrbanReplaceCurbGutter1")
                        Exit Sub
                    Else
                        ' dSidewalkPointY has been set
                    End If
                End If
            End If

            '---------------------------------------------------------------------------------------
            ' Get existing pavement elevation at the flange point offset
            ' Set flange point elevation based on the desirable lift value

            ' calculate P1X
            Dim oHA_FlangePoint As WidthOffsetTarget

            Try
                oHA_FlangePoint = oParamsOffsetTarget.Value("Flange Point")
            Catch
                oHA_FlangePoint = Nothing
            End Try

            If Not oHA_FlangePoint Is Nothing Then
                Dim dXOnFlangePoint As Double
                Dim dYOnFlangePoint As Double
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oHA_FlangePoint, Utilities.GetSide(vSide), dTempOffset, dXOnFlangePoint, dYOnFlangePoint) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Flange Point", "UrbanReplaceCurbGutter1")
                    dP1X = vFlangePointOffset - oOrigin.Offset ' use the input value if failed to get alignment
                Else
                    dP1X = dTempOffset - oOrigin.Offset
                End If
            Else
                ' if no alignment provided, use the input value
                dP1X = vFlangePointOffset - oOrigin.Offset
            End If

            ' calculate P11
            Dim dP11X As Double
            Dim dP11Y As Double
            dP11X = dP1X
            Try
                Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dP11X + oOrigin.Offset, dTempElevation)
            Catch
            End Try

            dP11Y = dTempElevation - oOrigin.Elevation
            'calculate P1Y
            dP1Y = dP11Y + vDesirableLift

            '------------------------------------------------------------------------------
            ' calculate P4, then check the sod slope to adjust P4 if necessary

            ' calculate P4
            dP4X = dP1X - dFlip * (vDimensionB + vDimensionE)
            dP4Y = dP1Y - vDimensionC + vDimensionD

            ' adjust P4
            Dim dMaxP4Y As Double, dMinP4Y As Double
            dSodWidth = Abs(dP4X - dSidewalkPointX)
            dMaxP4Y = dSidewalkPointY - dSodWidth * vMinSodSlope
            dMinP4Y = dSidewalkPointY - dSodWidth * vMaxSodSlope

            If dP4Y > dMaxP4Y Then
                dP4Y = dMaxP4Y
            ElseIf dP4Y < dMinP4Y Then
                dP4Y = dMinP4Y
            End If

            '-----------------------------------------------------------------------------------
            ' re-calculate P1Y to Check wether elevation difference between P1 and P11 is within
            ' tolarable limits of max milling. If  P is below P11 and difference is more than
            ' max milling then abort throwing an error through event viewer.
            dP1Y = dP4Y + vDimensionC - vDimensionD
            If dP1Y < dP11Y And dP11Y - dP1Y > vMaxMilling Then
                Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "MaxMilling", "UrbanReplaceCurbGutter1")
                Exit Sub
            End If

            '---------------------------------------------------------------------
            ' Mark inside Point
            If vMarkInsidePoint <> "NONE" Then
                Dim oParamsPoint As ParamPointCollection
                oParamsPoint = corridorState.ParamsPoint
                Dim oParamPoint As ParamPoint = Nothing
                Try
                    oParamPoint = oParamsPoint.Add(vMarkInsidePoint)
                Catch
                End Try

                'to get origin point's world coordinate values and store into point's content (station, offset, elevation)
                Dim dx As Double
                Dim dy As Double
                Dim dZ As Double

                Try
                    oAlignment.PointLocation(oOrigin.Station, dP1X + oOrigin.Offset, dx, dy)
                Catch
                End Try

                dZ = oOrigin.Elevation + dP1Y

                oParamPoint.SetPoint(dx, dy, dZ)
            End If

        End If


        '---------------------------------------------------------
        ' Create the subassembly points.

        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim dHorzArray(0 To 10) As Double
        Dim dVertArray(0 To 10) As Double

        dHorzArray(1) = dP1X
        dVertArray(1) = dP1Y
        dHorzArray(2) = dHorzArray(1) - dFlip * vDimensionB
        dVertArray(2) = dVertArray(1) - vDimensionC
        dHorzArray(3) = dHorzArray(2) - dFlip * (vDimensionE - vDimensionF)
        dVertArray(3) = dVertArray(2) + vDimensionD
        dHorzArray(4) = dHorzArray(2) - dFlip * vDimensionE
        dVertArray(4) = dVertArray(3)
        'If subBaseExtend parameter is a NON-ZERO C then keep L7 and L8 as Datum (L8 to be near vertical with large %)
        'If subBaseExtend is ZERO C then add L7, L8 and L4 as Datum (L4 and L8 have to be corrected for near vertical case)
        If vSubbaseExt = 0 Then
            dHorzArray(5) = dHorzArray(4) + dFlip * vDimensionG / VerticalSlopeDefault 'slightly non-vertical
        Else
            dHorzArray(5) = dHorzArray(4)
        End If
        dVertArray(5) = dVertArray(4) - vDimensionG
        dHorzArray(6) = dHorzArray(1)
        dVertArray(6) = dVertArray(1) - vDimensionA
        dHorzArray(7) = dHorzArray(1)
        dVertArray(7) = dVertArray(1) - vSubbaseDepth
        dHorzArray(9) = dHorzArray(5) - dFlip * vSubbaseExt
        dVertArray(9) = dVertArray(6) + _
                        (dHorzArray(9) - dHorzArray(6)) * _
                        (dVertArray(5) - dVertArray(6)) / (dHorzArray(5) - dHorzArray(6))
        dHorzArray(8) = dHorzArray(9) + dFlip * (dVertArray(9) - dVertArray(8)) / VerticalSlopeDefault 'slightly non-vertical
        dVertArray(8) = dVertArray(7) + Abs(dHorzArray(8) - dHorzArray(7)) * vSubbaseSlope
        dHorzArray(10) = dSidewalkPointX
        dVertArray(10) = dSidewalkPointY

        Dim oPointArray(0 To 10) As Point
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Flange.Code)
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.Flowline_Gutter.Code)
        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.TopCurb.Code)
        oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.BackCurb.Code)
        oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")
        oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")
        oPointArray(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
        oPointArray(8) = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")
        oPointArray(9) = corridorPoints.Add(dHorzArray(9), dVertArray(9), "")
        oPointArray(10) = corridorPoints.Add(dHorzArray(10), dVertArray(10), "")

        '---------------------------------------------------------
        ' Create the subassembly links.

        Dim oTempPointArray(1) As Point
        Dim oLinkArray1(0 To 6) As Link

        '-------------------------------------------------------
        ' Curb-and-gutter links.

        oTempPointArray(0) = oPointArray(1)
        oTempPointArray(1) = oPointArray(2)
        oLinkArray1(1) = oCorridorLinks.Add(oTempPointArray, Codes.Curb.Code) 'L1
        oLinkArray1(1).Codes.TryAdd(Codes.Top.Code)

        oTempPointArray(0) = oPointArray(2)
        oTempPointArray(1) = oPointArray(3)
        oLinkArray1(2) = oCorridorLinks.Add(oTempPointArray, Codes.Curb.Code) 'L2
        oLinkArray1(2).Codes.TryAdd(Codes.Top.Code)

        oTempPointArray(0) = oPointArray(3)
        oTempPointArray(1) = oPointArray(4)
        oLinkArray1(3) = oCorridorLinks.Add(oTempPointArray, Codes.Curb.Code) 'L3
        oLinkArray1(3).Codes.TryAdd(Codes.Top.Code)

        oTempPointArray(0) = oPointArray(4)
        oTempPointArray(1) = oPointArray(5)
        oLinkArray1(4) = oCorridorLinks.Add(oTempPointArray, Codes.Curb.Code) 'L4
        'if subbaseExt is 0, add "Datum" to L4
        If vSubbaseExt = 0 Then oLinkArray1(4).Codes.TryAdd(Codes.Datum.Code)

        oTempPointArray(0) = oPointArray(5)
        oTempPointArray(1) = oPointArray(6)
        oLinkArray1(5) = oCorridorLinks.Add(oTempPointArray, Codes.Curb.Code) 'L5

        oTempPointArray(0) = oPointArray(6)
        oTempPointArray(1) = oPointArray(1)
        oLinkArray1(6) = oCorridorLinks.Add(oTempPointArray, Codes.Curb.Code) 'L6

        '---------------------------------------------------------
        ' Create the subassembly shapes.

        Dim oAddLinkArray1(6) As Link


        Dim i As Integer

        For i = 0 To 5
            oAddLinkArray1(i) = oLinkArray1(i + 1)
        Next

        corridorShapes.Add(oAddLinkArray1, Codes.Curb.Code)

        '-------------------------------------------------------------------------------
        ' Subbase links.

        Dim oLinkArray2(0 To 5) As Link

        oTempPointArray(0) = oPointArray(6)
        oTempPointArray(1) = oPointArray(5)
        oLinkArray2(1) = oCorridorLinks.Add(oTempPointArray, Codes.Curb.Code) 'L5

        oTempPointArray(0) = oPointArray(5)
        oTempPointArray(1) = oPointArray(9)
        'if subbaseExt is 0, add "Datum" to L9
        If vSubbaseExt = 0 Then
            oLinkArray2(2) = oCorridorLinks.Add(oTempPointArray, Codes.Datum.Code) 'L9
        Else
            oLinkArray2(2) = oCorridorLinks.Add(oTempPointArray, "") 'L9
        End If

        oTempPointArray(0) = oPointArray(9)
        oTempPointArray(1) = oPointArray(8)
        oLinkArray2(3) = oCorridorLinks.Add(oTempPointArray, Codes.Datum.Code) 'L8

        oTempPointArray(0) = oPointArray(8)
        oTempPointArray(1) = oPointArray(7)
        oLinkArray2(4) = oCorridorLinks.Add(oTempPointArray, Codes.Datum.Code) 'L7
        oLinkArray2(4).Codes.TryAdd(Codes.SubBase.Code)

        oTempPointArray(0) = oPointArray(7)
        oTempPointArray(1) = oPointArray(6)
        oLinkArray2(5) = oCorridorLinks.Add(oTempPointArray, "") 'L10

        '-------------------------------------------------------------------------------
        ' Subbase shape.

        Dim oAddLinkArray2(5) As Link


        For i = 0 To 4
            oAddLinkArray2(i) = oLinkArray2(i + 1)
        Next

        corridorShapes.Add(oAddLinkArray2, Codes.SubBase.Code)

        Dim oSodLink As Link
        oTempPointArray(0) = oPointArray(4)
        oTempPointArray(1) = oPointArray(10)
        oSodLink = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L11
        oSodLink.Codes.TryAdd(Codes.Datum.Code)
        oSodLink.Codes.TryAdd(Codes.Sod.Code)

        ' output params
        Dim oParamDouble As ParamDouble

        Dim dSodSlope As Double
        Dim dGutterSlope As Double
        dSodSlope = dFlip * (dP4Y - dSidewalkPointY) / (dP4X - dSidewalkPointX)
        dGutterSlope = dFlip * (dP1Y - dVertArray(2)) / (dP1X - dHorzArray(2))

        oParamDouble = oParamsDouble.Add("Sod Strip Slope", dSodSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "6880"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If
        oParamDouble = oParamsDouble.Add("Gutter Slope", dGutterSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "6881"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        'to indicate that this SA is using SE but doesn't support AOR calculation
        Utilities.SetSEAORUnsupportedTag(corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("FlangePointOffset", dP1X) ' Not "vFlangePointOffset"
        oParamsString.Add("SidewalkPoint", vSidewalkPoint)
        oParamsDouble.Add("MaxMilling", vMaxMilling)
        oParamsDouble.Add("DesirableLift", vDesirableLift)
        oParamsDouble.Add("MinSodSlope", vMinSodSlope)
        oParamsDouble.Add("MaxSodSlope", vMaxSodSlope)
        oParamsString.Add("MarkInsidePoint", vMarkInsidePoint)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)
        oParamsDouble.Add("SubbaseExt", vSubbaseExt)
        If nVersion < 2012 Then
            oParamsLong.Add("UseSE", vUseSE)
        End If
        oParamsDouble.Add("SubbaseSlope", vSubbaseSlope)
        oParamsDouble.Add("DimensionA", vDimensionA)
        oParamsDouble.Add("DimensionB", vDimensionB)
        oParamsDouble.Add("DimensionC", vDimensionC)
        oParamsDouble.Add("DimensionD", vDimensionD)
        oParamsDouble.Add("DimensionE", vDimensionE)
        oParamsDouble.Add("DimensionF", vDimensionF)
        oParamsDouble.Add("DimensionG", vDimensionG)

    End Sub

End Class
