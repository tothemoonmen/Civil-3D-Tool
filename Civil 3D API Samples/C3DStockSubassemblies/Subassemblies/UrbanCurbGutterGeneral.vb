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


Public Class UrbanCurbGutterGeneral
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: UrbanCurbGutterGeneral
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
    '                SubbaseDepth   double      yes         1.5             Depth to subbase at the flange point. Use zero if no subbase.
    '                SubbaseExt     double      yes         1.0             Distance the subbase is extended beyond the back-of-curb.  Use zero to terminate the subbase at the back-of-curb.
    '                UseSE          long        yes         True            True to use the outside lane superelevation slope for the subbase layer False to specify a numeric %slope
    '                SubbaseSlope   double      yes         -0.02(%)           % slope of the subbase layer.  Not used if Use SE is set to True.
    '                DimensionA     double      yes         7(in)           Depth of the gutter at the flange point.
    '                DimensionB     double      yes         16(in)          Width from the flange point to the gutter flowline.
    '                DimensionC     double      yes         1(in)           Depth from the flange point to the gutter flowline.
    '                DimensionD     double      yes         6(in)           Height of curb from the gutter flowline to the top-of-curb.
    '                DimensionE     double      yes         8(in)           Width from the gutter flowline to the back-of-curb.
    '                DimensionF     double      yes         6(in)           Width of the top-of-curb.
    '                DimensionG     double      yes         13(in)          Height of the back-of-curb.
    '                InsertionPoint long        no          g_iTrue(Gutter Edge)  Specifies insertion point of the SA:Gutter Edge, Back of the Curb
    '                SlopeMethod    long        no          LO              Use outside lane superelevation slope; Fixed slope; Use depth of flow line from flange point; Inside Lane Slope
    '                GutterSlope    double      no          -0.02(%)        Specifies fixed gutter slope
    ' --------------------------------------------------------------------------
    ' Default values for input parameters.

    Private Const SideDefault = Utilities.Right
    Private Const SubbaseDepthDefault = 1.5
    Private Const c_dSubbaseExtDefault = 1.0#
    Private Const UseSEDefault = Utilities.ITrue
    Private Const SubbaseSlopeDefault = -0.02
    Private Const DimensionADefault = 7.0#
    Private Const DimensionBDefault = 16.0#
    Private Const DimensionCDefault = 1.0#
    Private Const DimensionDDefault = 6.0#
    Private Const DimensionEDefault = 8.0#
    Private Const DimensionFDefault = 6.0#
    Private Const DimensionGDefault = 13.0#
    Private Const GutterEdge = Utilities.ITrue           'Gutter Edge
    Private Const SlopeMethod = 0  '0-outside lane superelevation slope; 1-Fixed slope; 2-Use depth of flow line from flange point; 3-Inside Lane Slope
    Private Const GutterSlopeDefault = -0.02

    Private Const VerticalSlopeDefault = 300 ' Vertical links have to be made slighly non vertical (30000% slope)

    ' --------------------------------------------------------------------------
    ' Return input parameters required by this script.
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble


        '---------------------------------------------------------
        ' Add the input parameters we use in this script.

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)
        oParamsDouble.Add("SubbaseExt", c_dSubbaseExtDefault)
        oParamsDouble.Add("SubbaseSlope", SubbaseSlopeDefault)
        oParamsDouble.Add("DimensionA", DimensionADefault)
        oParamsDouble.Add("DimensionB", DimensionBDefault)
        oParamsDouble.Add("DimensionC", DimensionCDefault)
        oParamsDouble.Add("DimensionD", DimensionDDefault)
        oParamsDouble.Add("DimensionE", DimensionEDefault)
        oParamsDouble.Add("DimensionF", DimensionFDefault)
        oParamsDouble.Add("DimensionG", DimensionGDefault)

        oParamsLong.Add("InsertionPoint", GutterEdge)
        oParamsLong.Add("SlopeMethod", SlopeMethod)
        oParamsDouble.Add("GutterSlope", GutterSlopeDefault)
        oParamsLong.Add("SubbaseSlopeMethod", 0)  '0 means "Outside Lane Slope"
        oParamsLong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)

    End Sub

    ' --------------------------------------------------------------------------
    ' Compute the UrbanCurbGutterGeneral.
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        ' '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' Now fetch a few parameters we're interested in.

        '*********************************************************
        'On Error Resume Next

        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)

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
        ' insertion point
        Dim vInsertionPt As Long
        Try
            vInsertionPt = oParamsLong.Value("InsertionPoint")
        Catch
            vInsertionPt = GutterEdge
        End Try

        Dim isGutterEdge As Boolean
        If vInsertionPt = Utilities.ITrue Then
            isGutterEdge = True
        Else
            isGutterEdge = False
        End If

        ' Slope method
        Dim vSlopeMethod As Long
        Try
            vSlopeMethod = oParamsLong.Value("SlopeMethod")
        Catch
            vSlopeMethod = SlopeMethod
        End Try

        ' Gutter Slope
        Dim vGutterSlope As Double
        Try
            vGutterSlope = oParamsDouble.Value("GutterSlope")
        Catch
            vGutterSlope = GutterSlopeDefault
        End Try


        '---------------------------------------------------------
        ' UrbanCurbGutterGeneral dimensions.

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "UrbanCurbGutterGeneral")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        Dim vSubbaseExt As Double
        Try
            vSubbaseExt = oParamsDouble.Value("SubbaseExt")
        Catch
            vSubbaseExt = c_dSubbaseExtDefault
        End Try

        If vSubbaseExt < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseExt", "UrbanCurbGutterGeneral")
            vSubbaseExt = SubbaseDepthDefault
        End If

        Dim vUseSE As Long

        Dim vSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vSlopeDirection = oParamsLong.Value("SlopeDirection")
        Catch
            vSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vSubbaseSlopeMethod As Long
        Try
            vSubbaseSlopeMethod = oParamsLong.Value("SubbaseSlopeMethod")
        Catch
            vSubbaseSlopeMethod = 0 '0 means "Outside Lane Slope"
        End Try

        Dim vSubbaseSlope As Double

        Try
            vSubbaseSlope = oParamsDouble.Value("SubbaseSlope")
            'vSubbaseSlope = vSubbaseSlope ' / 100 (dont need as te defaults come in as decimal slopes and not %s)
        Catch ex As Exception
            vSubbaseSlope = SubbaseSlopeDefault
        End Try

        Dim vDimensionA As Double
        Try
            vDimensionA = oParamsDouble.Value("DimensionA")
        Catch
            vDimensionA = DimensionADefault
        End Try

        If vDimensionA <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionA", "UrbanCurbGutterGeneral")
            vDimensionA = DimensionADefault
        End If

        Dim vDimensionB As Double
        Try
            vDimensionB = oParamsDouble.Value("DimensionB")
        Catch
            vDimensionB = DimensionBDefault
        End Try

        If vDimensionB <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionB", "UrbanCurbGutterGeneral")
            vDimensionB = DimensionBDefault
        End If

        Dim vDimensionC As Double
        Try
            vDimensionC = oParamsDouble.Value("DimensionC")
        Catch
            vDimensionC = DimensionCDefault
        End Try

        If vDimensionC <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionC", "UrbanCurbGutterGeneral")
            vDimensionC = DimensionCDefault
        End If

        Dim vDimensionD As Double
        Try
            vDimensionD = oParamsDouble.Value("DimensionD")
        Catch
            vDimensionD = DimensionDDefault
        End Try

        If vDimensionD <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionD", "UrbanCurbGutterGeneral")
            vDimensionD = DimensionDDefault
        End If

        Dim vDimensionE As Double
        Try
            vDimensionE = oParamsDouble.Value("DimensionE")
        Catch
            vDimensionE = DimensionEDefault
        End Try

        If vDimensionE <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionE", "UrbanCurbGutterGeneral")
            vDimensionE = DimensionEDefault
        End If

        Dim vDimensionF As Double
        Try
            vDimensionF = oParamsDouble.Value("DimensionF")
        Catch
            vDimensionF = DimensionFDefault
        End Try

        If vDimensionF <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionF", "UrbanCurbGutterGeneral")
            vDimensionF = DimensionFDefault
        End If

        Dim vDimensionG As Double
        Try
            vDimensionG = oParamsDouble.Value("DimensionG")
        Catch
            vDimensionG = DimensionGDefault
        End Try

        If vDimensionG <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionG", "UrbanCurbGutterGeneral")
            vDimensionG = DimensionGDefault
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            ' Change units to foot or meter.
            Dim dDivisor As Double
            dDivisor = Utilities.GetProjectUnitsDivisor()
            vDimensionA = vDimensionA / dDivisor
            vDimensionB = vDimensionB / dDivisor
            vDimensionC = vDimensionC / dDivisor
            vDimensionD = vDimensionD / dDivisor
            vDimensionE = vDimensionE / dDivisor
            vDimensionF = vDimensionF / dDivisor
            vDimensionG = vDimensionG / dDivisor
            'change %slope to tangent value
            vSubbaseSlope = vSubbaseSlope / 100
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from.
        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        '---------------------------------------------------------
        ' Set up projection ray origin.
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        '--------------------------------------------------------------------
        ' If use the outside lane superelevation slope for the subbase layer.

        If nVersion < 2012 Then
            Try
                vUseSE = oParamsLong.Value("UseSE")
            Catch
                vUseSE = UseSEDefault
            End Try

            If vUseSE = Utilities.ITrue Then
                If corridorState.Mode = CorridorMode.Design Then
                    oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                    Try
                        If vSide = Utilities.Left Then
                            vSubbaseSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                        Else
                            vSubbaseSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                        End If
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

        If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            vSubbaseSlope = -vSubbaseSlope
        End If

        'vSlopeMethod
        '0-outside lane superelevation slope; 1-Fixed slope; 2-Use depth of flow line from flange point; 3-Inside Lane Slope
        If vSlopeMethod = 0 Or vSlopeMethod = 3 Then
            If corridorState.Mode = CorridorMode.Design Then
                oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                Try
                    If vSide = Utilities.Left Then
                        If vSlopeMethod = 0 Then
                            vGutterSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                        Else
                            vGutterSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                        End If
                        slopeForAOR = vGutterSlope
                    Else
                        If vSlopeMethod = 0 Then
                            vGutterSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                        Else
                            vGutterSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                        End If
                        slopeForAOR = vGutterSlope
                    End If
                    supportAOR = True
                Catch
                End Try
            End If
            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vGutterSlope = -vGutterSlope
            End If
            vDimensionC = -1.0# * vDimensionB * vGutterSlope
        ElseIf vSlopeMethod = 1 Then
            Dim dGutterSlope As Double = vGutterSlope
            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                dGutterSlope = -dGutterSlope
            End If
            vDimensionC = -1.0# * vDimensionB * dGutterSlope
        Else
            vGutterSlope = -1.0# * Abs(vDimensionC / vDimensionB)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Create the subassembly points.

        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(0 To 9) As Double
        Dim dVertArray(0 To 9) As Double

        If isGutterEdge Then
            dHorzArray(1) = 0.0#
            dVertArray(1) = 0.0#
            dHorzArray(2) = dFlip * vDimensionB
            dVertArray(2) = -vDimensionC
            dHorzArray(3) = dFlip * (vDimensionB + vDimensionE - vDimensionF)
            dVertArray(3) = vDimensionD - vDimensionC
            dHorzArray(4) = dFlip * (vDimensionB + vDimensionE)
            dVertArray(4) = dVertArray(3)
            dHorzArray(5) = dHorzArray(4)
            dVertArray(5) = dVertArray(4) - vDimensionG
            dHorzArray(6) = 0.0#
            dVertArray(6) = -vDimensionA
        Else
            dHorzArray(4) = 0.0#
            dVertArray(4) = 0.0#
            dHorzArray(3) = dFlip * vDimensionF
            dVertArray(3) = 0.0#
            dHorzArray(2) = dFlip * vDimensionE
            dVertArray(2) = -vDimensionD
            dHorzArray(1) = dFlip * (vDimensionB + vDimensionE)
            dVertArray(1) = -(vDimensionD - vDimensionC)
            dHorzArray(6) = dHorzArray(1)
            dVertArray(6) = dVertArray(1) - vDimensionA
            dHorzArray(5) = 0.0#
            dVertArray(5) = -vDimensionG
        End If

        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point
        Dim oPoint5 As Point
        Dim oPoint6 As Point
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Flange.Code)
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.Flowline_Gutter.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.TopCurbNew.Code)
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.BackCurbNew.Code)
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")
        '---------------------------------------------------------
        ' Create the subassembly links.

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oPointArray(1) As Point
        Dim oLinkArray1(0 To 6) As Link

        '-------------------------------------------------------
        ' Curb-and-gutter links.

        oPointArray(0) = oPoint1
        oPointArray(1) = oPoint2
        oLinkArray1(1) = oCorridorLinks.Add(oPointArray, Codes.Curb.Code) 'L1
        Try
            oLinkArray1(1).Codes.TryAdd(Codes.Top.Code)
        Catch
        End Try

        oPointArray(0) = oPoint2
        oPointArray(1) = oPoint3
        oLinkArray1(2) = oCorridorLinks.Add(oPointArray, Codes.Curb.Code) 'L2
        Try
            oLinkArray1(2).Codes.TryAdd(Codes.Top.Code)
        Catch
        End Try

        oPointArray(0) = oPoint3
        oPointArray(1) = oPoint4
        oLinkArray1(3) = oCorridorLinks.Add(oPointArray, Codes.Curb.Code) 'L3
        Try
            oLinkArray1(3).Codes.TryAdd(Codes.Top.Code)
        Catch
        End Try

        oPointArray(0) = oPoint4
        oPointArray(1) = oPoint5
        oLinkArray1(4) = oCorridorLinks.Add(oPointArray, "") 'L4
        Try
            oLinkArray1(4).Codes.TryAdd("")
        Catch
        End Try

        oPointArray(0) = oPoint5
        oPointArray(1) = oPoint6
        oLinkArray1(5) = oCorridorLinks.Add(oPointArray, "") 'L5
        Try
            oLinkArray1(5).Codes.TryAdd("")
        Catch
        End Try

        oPointArray(0) = oPoint6
        oPointArray(1) = oPoint1
        oLinkArray1(6) = oCorridorLinks.Add(oPointArray, "") 'L6
        Try
            oLinkArray1(6).Codes.TryAdd("")
        Catch
        End Try

        '---------------------------------------------------------
        ' Create the subassembly shapes.

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oAddLinkArray1(6) As Link


        Dim i As Integer

        For i = 0 To 5
            oAddLinkArray1(i) = oLinkArray1(i + 1)
        Next

        corridorShapes.Add(oAddLinkArray1, Codes.Curb.Code)

        '---------------------------------------------------------
        ' With subbase.

        If vSubbaseDepth > vDimensionA Then
            If isGutterEdge Then
                dHorzArray(7) = 0.0#
                dVertArray(7) = -vSubbaseDepth
                dHorzArray(8) = dHorzArray(5) + dFlip * vSubbaseExt
                dVertArray(8) = dVertArray(7) + Abs(dHorzArray(8)) * vSubbaseSlope
                dHorzArray(9) = dHorzArray(5) + dFlip * vSubbaseExt
                dVertArray(9) = dVertArray(6) - (vDimensionG - vDimensionA - vDimensionD + vDimensionC) * _
                            (vDimensionB + vDimensionE + vSubbaseExt) / _
                            (vDimensionB + vDimensionE)
            Else
                dHorzArray(7) = dHorzArray(1)
                dVertArray(7) = dVertArray(1) - vSubbaseDepth
                dHorzArray(8) = -(dFlip * vSubbaseExt)
                dVertArray(8) = dVertArray(7) + Abs(vDimensionB + vDimensionE + vSubbaseExt) * vSubbaseSlope
                dHorzArray(9) = dHorzArray(8)
                dVertArray(9) = dVertArray(6) - (vDimensionG - vDimensionA - vDimensionD + vDimensionC) * _
                            (vDimensionB + vDimensionE + vSubbaseExt) / _
                            (vDimensionB + vDimensionE)
            End If
            Dim oPoint7 As Point
            Dim oPoint8 As Point
            Dim oPoint9 As Point
            oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
            oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")
            oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), "")
            '-------------------------------------------------------------------------------
            ' Subbase links.

            Dim oLinkArray2(0 To 5) As Link

            oPointArray(0) = oPoint6
            oPointArray(1) = oPoint5
            oLinkArray2(1) = oCorridorLinks.Add(oPointArray, "") 'L5
            Try
                oLinkArray2(1).Codes.TryAdd("")
            Catch
            End Try

            oPointArray(0) = oPoint5
            oPointArray(1) = oPoint9
            oLinkArray2(2) = oCorridorLinks.Add(oPointArray, "") 'L9
            Try
                oLinkArray2(2).Codes.TryAdd("")
            Catch
            End Try

            oPointArray(0) = oPoint9
            oPointArray(1) = oPoint8
            oLinkArray2(3) = oCorridorLinks.Add(oPointArray, "") 'L8
            Try
                oLinkArray2(3).Codes.TryAdd("")
            Catch
            End Try

            oPointArray(0) = oPoint8
            oPointArray(1) = oPoint7
            oLinkArray2(4) = oCorridorLinks.Add(oPointArray, Codes.Datum.Code) 'L7
            Try
                oLinkArray2(4).Codes.TryAdd(Codes.SubBase.Code)
            Catch
            End Try

            oPointArray(0) = oPoint7
            oPointArray(1) = oPoint6
            oLinkArray2(5) = oCorridorLinks.Add(oPointArray, "") 'L10
            Try
                oLinkArray2(5).Codes.TryAdd("")
            Catch
            End Try

            '-------------------------------------------------------------------------------
            ' Subbase shape.

            Dim oAddLinkArray2(5) As Link


            For i = 0 To 4
                oAddLinkArray2(i) = oLinkArray2(i + 1)
            Next

            corridorShapes.Add(oAddLinkArray2, Codes.SubBase.Code)

        End If

        'to indicate that this SA is using SE but doesn't support AOR calculation
        'Utilities.SetSEAORUnsupportedTag(corridorState)

        If (supportAOR) Then
            ' SE range start must be offset the SE cross-slope is pivoting from, the end is the
            ' offset is stops being applied at.
            ' Therefore becaase this subassembly applies the negated crossslope from start to end point,
            ' we pass in true for the reverse flag
            If (isGutterEdge) Then
                corridorState.SetAxisOfRotationInformation(False, slopeForAOR, slopeType, False)
                corridorState.SetAxisOfRotationSERange(oPoint1.Offset, oPoint2.Offset)
            Else
                corridorState.SetAxisOfRotationInformation(False, slopeForAOR, slopeType, True)
                corridorState.SetAxisOfRotationSERange(oPoint2.Offset, oPoint1.Offset)

            End If
        End If


        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)
        oParamsDouble.Add("SubbaseExt", vSubbaseExt)
        If nVersion < 2012 Then
            oParamsLong.Add("UseSE", vUseSE)
        End If
        oParamsLong.Add("InsertionPoint", vInsertionPt)
        oParamsLong.Add("SlopeMethod", vSlopeMethod)
        oParamsDouble.Add("GutterSlope", vGutterSlope)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            ' Change units to inch or millimeter
            Dim dDivisor As Double
            dDivisor = Utilities.GetProjectUnitsDivisor()
            vDimensionA = vDimensionA * dDivisor
            vDimensionB = vDimensionB * dDivisor
            vDimensionC = vDimensionC * dDivisor
            vDimensionD = vDimensionD * dDivisor
            vDimensionE = vDimensionE * dDivisor
            vDimensionF = vDimensionF * dDivisor
            vDimensionG = vDimensionG * dDivisor
            'change tangent value to %slope
            vSubbaseSlope = vSubbaseSlope * 100
        End If
        oParamsDouble.Add("DimensionA", vDimensionA)
        oParamsDouble.Add("DimensionB", vDimensionB)
        oParamsDouble.Add("DimensionC", vDimensionC)
        oParamsDouble.Add("DimensionD", vDimensionD)
        oParamsDouble.Add("DimensionE", vDimensionE)
        oParamsDouble.Add("DimensionF", vDimensionF)
        oParamsDouble.Add("DimensionG", vDimensionG)
        oParamsDouble.Add("SubbaseSlope", vSubbaseSlope)

    End Sub

End Class
