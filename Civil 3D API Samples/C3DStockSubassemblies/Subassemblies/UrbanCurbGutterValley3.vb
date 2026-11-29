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


Public Class UrbanCurbGutterValley3
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: UrbanCurbGutterValley3
    '
    '    Description: Inserts links for a slope-bottomed valley curb and gutter
    '                 with subbase. The bottom surface of the curve flatterns to
    '                 a horizontal link at the gutter flowline. Dimensions of the
    '                 shape are controlled by user-defined input parameters.
    '
    '    Logical Names: <none>
    '
    '    Parameters: Name           Type        Optional    Default Value   Description
    '                --------------------------------------------------------------
    '                Side           long        yes         Right           Specifies which wide the subassembly is inserted towards.
    '                SubbaseDepth   double      yes         1.5             Depth to subbase at the flange point. Use zero if no subbase.
    '                SubbaseExt     double      yes         1.0             Distance the subbase is extended beyond the back-of-curb.  Use zero to terminate the subbase at the back-of-curb.
    '                SubbaseSlope   string      yes         -0.02(%)           % slope of the subbase layer.
    '                DimensionA     double      yes         6(mm/in)        Depth of the gutter at the flange point.
    '                DimensionB     double      yes         24(mm/in)       Width from the flange point to the gutter flowline.
    '                DimensionC     double      yes         2(mm/in)        Depth from the gutter flange point to the gutter flowline, and from the gutter flowline to the top-of-curb.
    '                DimensionD     double      yes         1.5(mm/in)      Width from the gutter flowline to the top-of-curb.
    '                DimensionE     double      yes         6(mm/in)        Width from the top-of-curb to back-of-curb.
    '                DimensionF     double      yes         12(mm/in)       Height of the top-of-curb.
    '                InsertionPoint long        no          g_iTrue(Gutter Edge)  Specifies insertion point of the SA:Gutter Edge, Back of the Curb
    '                SlopeMethod    long        no          LO              Use outside lane superelevation slope; Fixed slope; Use depth of flow line from flange point; Inside Lane Slope
    '                GutterSlope    double      no          -0.02(%)        Specifies fixed gutter slope

    ' --------------------------------------------------------------------------
    ' Default values for input parameters.

    Private Const SideDefault = Utilities.Right
    Private Const SubbaseDepthDefault = 1.5
    Private Const SubbaseExtDefault = 1.0#
    Private Const UseSEDefault = Utilities.ITrue
    Private Const SubbaseSlopeDefault = -0.02
    Private Const sSubbaseSlopeDefault = "-0.02"
    Private Const DimensionADefault = 6.0#
    Private Const DimensionBDefault = 24.0#
    Private Const DimensionCDefault = 2.0#
    Private Const DimensionDDefault = 1.5
    Private Const DimensionEDefault = 6.0#
    Private Const DimensionFDefault = 12.0#
    Private Const GutterEdge = Utilities.ITrue           'Gutter Edge
    Private Const SlopeMethod = 0  '0-outside lane superelevation slope; 1-Fixed slope; 2-Use depth of flow line from flange point; 3-Inside Lane Slope
    Private Const GutterSlopeDefault = -0.02

    Private Const VerticalSlopeDefault = 100 ' Vertical links have to be made slighly non vertical (10000% slope)


    ' --------------------------------------------------------------------------
    ' Return input parameters required by this script.
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------


        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' Add the input parameters we use in this script.

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)
        oParamsDouble.Add("SubbaseExt", SubbaseExtDefault)
        oParamsDouble.Add("SubbaseSlope", SubbaseSlopeDefault)

        oParamsDouble.Add("DimensionA", DimensionADefault)
        oParamsDouble.Add("DimensionB", DimensionBDefault)
        oParamsDouble.Add("DimensionC", DimensionCDefault)
        oParamsDouble.Add("DimensionD", DimensionDDefault)
        oParamsDouble.Add("DimensionE", DimensionEDefault)
        oParamsDouble.Add("DimensionF", DimensionFDefault)

        oParamsLong.Add("InsertionPoint", GutterEdge)
        oParamsLong.Add("SlopeMethod", SlopeMethod)
        oParamsDouble.Add("GutterSlope", GutterSlopeDefault)
        oParamsLong.Add("SubbaseSlopeMethod", 0)  '0 means "Outside Lane Slope"
        oParamsLong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
    End Sub

    ' --------------------------------------------------------------------------
    ' Compute the UrbanCurbGutterValley3.
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)

        ' Get alignment we're currently working from.
        Dim oAlignment As Alignment
        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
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
        ' UrbanCurbGutterValley3 dimensions.

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "UrbanCurbGutterValley3")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        Dim vSubbaseExt As Double
        Try
            vSubbaseExt = oParamsDouble.Value("SubbaseExt")
        Catch
            vSubbaseExt = SubbaseExtDefault
        End Try

        If vSubbaseExt < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseExt", "UrbanCurbGutterValley3")
            vSubbaseExt = SubbaseDepthDefault
        End If
        'defect 907024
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

        Dim vSubbaseSlope As Object
        If nVersion >= 2009 Then
            'Dim vSubbaseSlope As Double
            Try
                vSubbaseSlope = oParamsDouble.Value("SubbaseSlope")
            Catch ex As Exception
                vSubbaseSlope = SubbaseSlopeDefault
            End Try
            '--------------------------------------------------------------------
            ' If use the outside lane superelevation slope for the subbase layer.
            'defect 907024
            If nVersion < 2012 Then
                Try
                    vUseSE = oParamsLong.Value("UseSE")
                Catch
                    vUseSE = UseSEDefault
                End Try

                If vUseSE = Utilities.ITrue Then
                    If corridorState.Mode = CorridorMode.Layout Then
                        vSubbaseSlope = -0.02
                    Else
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
        Else
            'Dim vSubbaseSlope As String
            Try
                vSubbaseSlope = oParamsString.Value("SubbaseSlope")
            Catch ex As Exception
                vSubbaseSlope = SubbaseSlopeDefault
            End Try
        End If

        Dim vDimensionA As Double
        Try
            vDimensionA = oParamsDouble.Value("DimensionA")
        Catch
            vDimensionA = DimensionADefault
        End Try

        If vDimensionA <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionA", "UrbanCurbGutterValley3")
            vDimensionA = DimensionADefault
        End If

        Dim vDimensionB As Double
        Try
            vDimensionB = oParamsDouble.Value("DimensionB")
        Catch
            vDimensionB = DimensionBDefault
        End Try

        If vDimensionB <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionB", "UrbanCurbGutterValley3")
            vDimensionB = DimensionBDefault
        End If

        Dim vDimensionC As Double
        Try
            vDimensionC = oParamsDouble.Value("DimensionC")
        Catch
            vDimensionC = DimensionCDefault
        End Try

        If vDimensionC <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionC", "UrbanCurbGutterValley3")
            vDimensionC = DimensionCDefault
        End If

        Dim vDimensionD As Double
        Try
            vDimensionD = oParamsDouble.Value("DimensionD")
        Catch
            vDimensionD = DimensionDDefault
        End Try

        If vDimensionD <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionD", "UrbanCurbGutterValley3")
            vDimensionD = DimensionDDefault
        End If

        Dim vDimensionE As Double
        Try
            vDimensionE = oParamsDouble.Value("DimensionE")
        Catch
            vDimensionE = DimensionEDefault
        End Try

        If vDimensionE <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionE", "UrbanCurbGutterValley3")
            vDimensionE = DimensionEDefault
        End If

        Dim vDimensionF As Double
        Try
            vDimensionF = oParamsDouble.Value("DimensionF")
        Catch
            vDimensionF = DimensionFDefault
        End Try

        If vDimensionF <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DimensionF", "UrbanCurbGutterValley3")
            vDimensionF = DimensionFDefault
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary

        If nVersion <> 2005 Then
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
            'change %slope to tangent value
            vSubbaseSlope = vSubbaseSlope / 100
        End If

        '---------------------------------------------------------


        '---------------------------------------------------------
        ' Set up projection ray origin.

        If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            vSubbaseSlope = -vSubbaseSlope
        End If

        'vSlopeMethod
        '0-outside lane superelevation slope; 1-Fixed slope; 2-Use depth of flow line from flange point; Inside Lane Slope
        If vSlopeMethod = 0 Then
            If corridorState.Mode = CorridorMode.Design Then
                oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                Try
                    If vSide = Utilities.Left Then
                        vGutterSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                    Else
                        vGutterSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                    End If
                Catch
                End Try
            End If
            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vGutterSlope = -vGutterSlope
            End If
            vDimensionC = -1.0# * vDimensionB * vGutterSlope
        ElseIf vSlopeMethod = 3 Then
            If corridorState.Mode = CorridorMode.Design Then
                oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                Try
                    If vSide = Utilities.Left Then
                        vGutterSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                    Else
                        vGutterSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                    End If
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



        'Get the value of slope
        Dim dSubbaseSlope As Double
        If nVersion < 2009 Then
            If corridorState.Mode = CorridorMode.Layout Then
                If IsNumeric(vSubbaseSlope) Then
                    dSubbaseSlope = Val(vSubbaseSlope) ' / 100 (no need to divide as the defaults are decimal slopes and not %s)
                    If nVersion <> 2005 Then
                        'need not change
                    Else
                        dSubbaseSlope = dSubbaseSlope / 100
                    End If
                Else
                    dSubbaseSlope = -0.02
                End If
            Else
                If IsNumeric(vSubbaseSlope) Then
                    dSubbaseSlope = Val(vSubbaseSlope)
                Else
                    dSubbaseSlope = Utilities.GetSlope(CStr(vSubbaseSlope), corridorState, Utilities.ShoulderSubbaseType.Subbase, vSide = Utilities.Left)
                End If
            End If
        Else
            dSubbaseSlope = vSubbaseSlope
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Create the subassembly points.

        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(0 To 10) As Double
        Dim dVertArray(0 To 10) As Double

        If isGutterEdge Then
            dHorzArray(1) = 0.0#
            dVertArray(1) = 0.0#
            dHorzArray(2) = dFlip * vDimensionB
            dVertArray(2) = -vDimensionC
            dHorzArray(3) = dFlip * (vDimensionB + vDimensionD)
            dVertArray(3) = 0.0#
            dHorzArray(4) = dFlip * (vDimensionB + vDimensionD + vDimensionE)
            dVertArray(4) = dVertArray(3)
            dHorzArray(5) = dHorzArray(4)
            dVertArray(5) = dVertArray(4) - vDimensionF
            dHorzArray(6) = dHorzArray(5) - dFlip * (vDimensionD + vDimensionE)
            dVertArray(6) = dVertArray(5)
            dHorzArray(7) = 0.0#
            dVertArray(7) = -vDimensionA
        Else
            dHorzArray(4) = 0.0#
            dVertArray(4) = 0.0#
            dHorzArray(3) = dFlip * vDimensionE
            dVertArray(3) = 0.0#
            dHorzArray(2) = dFlip * (vDimensionD + vDimensionE)
            dVertArray(2) = -vDimensionC
            dHorzArray(1) = dFlip * (vDimensionB + vDimensionD + vDimensionE)
            dVertArray(1) = 0.0#
            dHorzArray(7) = dHorzArray(1)
            dVertArray(7) = dVertArray(1) - vDimensionA
            dHorzArray(5) = 0.0#
            dVertArray(5) = -vDimensionF
            dHorzArray(6) = dHorzArray(2)
            dVertArray(6) = dVertArray(5)
        End If

        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point
        Dim oPoint5 As Point
        Dim oPoint6 As Point
        Dim oPoint7 As Point
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Flange.Code)
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.Flowline_Gutter.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.TopCurb.Code)
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.BackCurb.Code)
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), "")
        oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), "")
        '---------------------------------------------------------
        ' Create the subassembly links.

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oPointArray(1) As Point
        Dim oLinkArray1(0 To 7) As Link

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
        oPointArray(1) = oPoint7
        oLinkArray1(6) = oCorridorLinks.Add(oPointArray, "") 'L6
        Try
            oLinkArray1(6).Codes.TryAdd("")
        Catch
        End Try

        oPointArray(0) = oPoint7
        oPointArray(1) = oPoint1
        oLinkArray1(7) = oCorridorLinks.Add(oPointArray, "") 'L7
        Try
            oLinkArray1(7).Codes.TryAdd("")
        Catch
        End Try

        '---------------------------------------------------------
        ' Create the subassembly shapes.

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oAddLinkArray1(7) As Link


        Dim i As Integer

        For i = 0 To 6
            oAddLinkArray1(i) = oLinkArray1(i + 1)
        Next

        corridorShapes.Add(oAddLinkArray1, Codes.Curb.Code)

        '---------------------------------------------------------
        ' With subbase.

        If vSubbaseDepth > vDimensionA Then

            If isGutterEdge Then
                dHorzArray(8) = 0.0#
                dVertArray(8) = -vSubbaseDepth
                dHorzArray(9) = dHorzArray(5) + dFlip * vSubbaseExt
                dVertArray(9) = dVertArray(8) + Abs(dHorzArray(5) + dFlip * vSubbaseExt) * dSubbaseSlope
                dHorzArray(10) = dHorzArray(5) + dFlip * vSubbaseExt
                dVertArray(10) = dVertArray(5)
            Else
                dHorzArray(8) = dHorzArray(1)
                dVertArray(8) = dVertArray(1) - vSubbaseDepth
                dHorzArray(9) = -(dFlip * vSubbaseExt)
                dVertArray(9) = dVertArray(8) + Abs(vDimensionB + vDimensionE + vDimensionD + vSubbaseExt) * dSubbaseSlope
                dHorzArray(10) = dHorzArray(5) - dFlip * vSubbaseExt
                dVertArray(10) = dVertArray(5)
            End If

            Dim oPoint8 As Point
            Dim oPoint9 As Point
            Dim oPoint10 As Point
            oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), "")
            oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), "")
            oPoint10 = corridorPoints.Add(dHorzArray(10), dVertArray(10), "")

            '-------------------------------------------------------------------------------
            ' Subbase links.

            Dim oLinkArray2(0 To 6) As Link

            oPointArray(0) = oPoint7
            oPointArray(1) = oPoint6
            oLinkArray2(1) = oCorridorLinks.Add(oPointArray, "") 'L6

            oPointArray(0) = oPoint6
            oPointArray(1) = oPoint5
            oLinkArray2(2) = oCorridorLinks.Add(oPointArray, "") 'L5

            oPointArray(0) = oPoint5
            oPointArray(1) = oPoint10
            oLinkArray2(3) = oCorridorLinks.Add(oPointArray, "") 'L10

            oPointArray(0) = oPoint10
            oPointArray(1) = oPoint9
            oLinkArray2(4) = oCorridorLinks.Add(oPointArray, "") 'L9

            oPointArray(0) = oPoint9
            oPointArray(1) = oPoint8
            oLinkArray2(5) = oCorridorLinks.Add(oPointArray, Codes.SubBase.Code) 'L8
            oLinkArray2(5).Codes.TryAdd(Codes.Datum.Code)

            oPointArray(0) = oPoint8
            oPointArray(1) = oPoint7
            oLinkArray2(6) = oCorridorLinks.Add(oPointArray, "") 'L11

            '-------------------------------------------------------------------------------
            ' Subbase shape.

            Dim oAddLinkArray2(6) As Link


            For i = 0 To 5
                oAddLinkArray2(i) = oLinkArray2(i + 1)
            Next

            corridorShapes.Add(oAddLinkArray2, Codes.SubBase.Code)

        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        If nVersion >= 2009 Then
            oParamsDouble.Add("SubbaseSlope", dSubbaseSlope)
        Else
            oParamsString.Add("SubbaseSlope", CStr(dSubbaseSlope))
        End If

        If nVersion >= 2009 And nVersion < 2012 Then
            oParamsLong.Add("UseSE", vUseSE)
        End If

        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)
        oParamsDouble.Add("SubbaseExt", vSubbaseExt)
        oParamsLong.Add("InsertionPoint", vInsertionPt)
        oParamsLong.Add("SlopeMethod", vSlopeMethod)
        oParamsDouble.Add("GutterSlope", vGutterSlope)
        If nVersion <> 2005 Then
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
            'change tangent value to %slope
            vSubbaseSlope = vSubbaseSlope * 100
        End If
        oParamsDouble.Add("DimensionA", vDimensionA)
        oParamsDouble.Add("DimensionB", vDimensionB)
        oParamsDouble.Add("DimensionC", vDimensionC)
        oParamsDouble.Add("DimensionD", vDimensionD)
        oParamsDouble.Add("DimensionE", vDimensionE)
        oParamsDouble.Add("DimensionF", vDimensionF)


    End Sub

End Class
