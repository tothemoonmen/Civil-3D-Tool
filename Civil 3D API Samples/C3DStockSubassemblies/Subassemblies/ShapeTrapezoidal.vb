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



Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager
' *************************************************************************
' *************************************************************************
' *************************************************************************
'          Name: ShapeTrapezoidal
'
'    Description:    The ShapeTrapezoidal subassembly is used to insert a
'                    trapezoidal shape with flexible parameters and codes.



'Logical Names: Name                    Type            Optional    Default value       Description
'                -----------------------------------------------------------------------------------
'               Width                   Alignment       Yes         none                May be used to override the fixed Width and tie the edge-of-shape to an offset alignment.
'               OutsideElevation        Profile         Yes         none                May be used to override the normal lane slope and tie the outer edge of the travel lane to the elevation of a profile.


'   Parameters: Name                Type    Optional    Default Value   Description
'                ---------------------------------------------------------------
'               Side                Long    no          k_iRight        Right=0, Left=1
'               Width               Double  no          8               Width from the attachment point to outside point
'               DefaultCrossSlope   Double  no          -0.02(-2%)      % slope of the lanes.  The slope can be a numeric value, or can use the following codes to match pre-defined superelevation specifications of the baseline alignment:
'               UseSuperelevationSlope  long            No              Specifies to use slope from superelevation specification defined on the baseline alignment. List of options (a) No (b) Outside lane slope (c) Inside lane slope (d) Outside shoulder  slope (e) Inside shoulder slope
'               InsideDepth         Double  no          1               Depth at the attachment point
'               OutsideDepth        Double  no          0.5             Depth oppisite the attachement point
'               InsideTopCode       String  no                          User defined point code
'               OutsideTopCode      String  no                          User defined point code
'               InsideBottomCode    String  no                          User defined point code
'               OutsideBottomCode   String  no                          User defined point code
'               TopLinkCode         String  no                          User defined link code
'               BottomLinkCode      String  no                          User defined link code
'               ShapeCode           String  no                          User defined shape code

Public Class ShapeTrapezoidal
    Inherits SATemplate

    Private Const SideDefault = Utilities.Right
    Private Const WidthDefault = 8.0#
    Private Const SlopeDefault = -0.02
    Private Const UseSuperelevationSlope = 0
    Private Const InsideDepthDefault = 1.0#
    Private Const OutsideDepthDefault = 0.5
    Private Const InsideTopCodeDefault = ""
    Private Const OutsideTopCodeDefault = ""
    Private Const InsideBottomCodeDefault = ""
    Private Const OutsideBottomCodeDefault = ""
    Private Const TopLinkCodeDefault = ""
    Private Const BottomLinkCodeDefault = ""
    Private Const ShapeCodeDefault = ""
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong
        oParamLong = oParamsLong.Add("Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "7390"

        oParamLong = oParamsLong.Add("Outside Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "7391"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("Width", WidthDefault)
        oParamsDouble.Add("DefaultCrossSlope", SlopeDefault)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlope)
        oParamsLong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("InsideDepth", InsideDepthDefault)
        oParamsDouble.Add("OutsideDepth", OutsideDepthDefault)
        oParamsString.Add("InsideTopCode", InsideTopCodeDefault)
        oParamsString.Add("OutsideTopCode", OutsideTopCodeDefault)
        oParamsString.Add("InsideBottomCode", InsideBottomCodeDefault)
        oParamsString.Add("OutsideBottomCode", OutsideBottomCodeDefault)
        oParamsString.Add("TopLinkCode", TopLinkCodeDefault)
        oParamsString.Add("BottomLinkCode", BottomLinkCodeDefault)
        oParamsString.Add("ShapeCode", ShapeCodeDefault)
    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Top Slope", 0)
        oParam.DisplayName = "7380"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Bottom Slope", 0)
        oParam.DisplayName = "7381"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Width", WidthDefault)
        oParam.DisplayName = "7382"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Outside Depth", OutsideDepthDefault)
        oParam.DisplayName = "7383"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong
        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString


        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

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

        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try


        Dim vSlope As Double
        Try
            vSlope = oParamsDouble.Value("DefaultCrossSlope")
        Catch
            vSlope = SlopeDefault
        End Try
        Dim dDefaultSlope As Double
        dDefaultSlope = vSlope


        Dim vUseSuperelevationSlope As Double
        Try
            vUseSuperelevationSlope = oParamsLong.Value("UseSuperelevationSlope")
        Catch
            vUseSuperelevationSlope = UseSuperelevationSlope
        End Try

        Dim vSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vSlopeDirection = oParamsLong.Value("SlopeDirection")
        Catch
            vSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vInsideDepth As Double
        Try
            vInsideDepth = oParamsDouble.Value("InsideDepth")
        Catch
            vInsideDepth = InsideDepthDefault
        End Try


        Dim vOutsideDepth As Double
        Try
            vOutsideDepth = oParamsDouble.Value("OutsideDepth")
        Catch
            vOutsideDepth = OutsideDepthDefault
        End Try


        Dim vInsideTopCode As String
        Try
            vInsideTopCode = oParamsString.Value("InsideTopCode")
        Catch
            vInsideTopCode = InsideTopCodeDefault
        End Try



        Dim vOutsideTopCode As String
        Try
            vOutsideTopCode = oParamsString.Value("OutsideTopCode")
        Catch ex As Exception
            vOutsideTopCode = OutsideTopCodeDefault
        End Try



        Dim vInsideBottomCode As String
        Try
            vInsideBottomCode = oParamsString.Value("InsideBottomCode")
        Catch
            vInsideBottomCode = InsideBottomCodeDefault
        End Try

        Dim vOutsideBottomCode As String
        Try
            vOutsideBottomCode = oParamsString.Value("OutsideBottomCode")
        Catch
            vOutsideBottomCode = OutsideBottomCodeDefault
        End Try

        Dim vTopLinkCode As String
        Try
            vTopLinkCode = oParamsString.Value("TopLinkCode")
        Catch
            vTopLinkCode = TopLinkCodeDefault
        End Try

        Dim vBottomLinkCode As String
        Try
            vBottomLinkCode = oParamsString.Value("BottomLinkCode")
        Catch
            vBottomLinkCode = BottomLinkCodeDefault
        End Try

        Dim vShapeCode As String
        Try
            vShapeCode = oParamsString.Value("ShapeCode")
        Catch
            vShapeCode = ShapeCodeDefault
        End Try

        '------------------------------------------------------------------------
        'Check user input

        If vWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Width", "ShapeTrapezoidal")
            vWidth = WidthDefault
        End If

        If vInsideDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideDepth", "ShapeTrapezoidal")
            vInsideDepth = InsideDepthDefault
        End If

        If vOutsideDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideDepth", "ShapeTrapezoidal")
            vOutsideDepth = OutsideDepthDefault
        End If

        '------------------------------------------------------------------
        ' get other dimensions
        Dim dTopOutsideOffset As Double       ' the offset of width alignment(TopOutsidePoint) to attachment point, +/-
        ' default value of Width
        ' it will be changed if it is an alignment.
        dTopOutsideOffset = vWidth * dFlip

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignmentId As ObjectId
        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        Dim dSlope As Double
        dSlope = vSlope
        Dim oAlignment As Alignment

        If (corridorState.Mode <> CorridorMode.Layout) Then
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            If vUseSuperelevationSlope <> 0 Then
                Try
                    Dim nVersion As Integer
                    nVersion = Utilities.GetVersionInt(corridorState)

                    If nVersion < 2012 Then
                        If (vSide = Utilities.Left) Then
                            Select Case vUseSuperelevationSlope
                                Case 1
                                    vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                                Case 2
                                    vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                                Case 3
                                    vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope
                                Case 4
                                    vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.LeftInShoulderCrossSlope
                            End Select
                        Else
                            Select Case vUseSuperelevationSlope
                                Case 1
                                    vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                                Case 2
                                    vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                                Case 3
                                    vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.RightOutShoulderCrossSlope
                                Case 4
                                    vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.RightInShoulderCrossSlope
                            End Select
                        End If
                        slopeForAOR = vSlope
                        supportAOR = True
                    Else
                        ' 0 - No; 1 - Left Inside Lane; 2 - Left Outside Lane; 3 - Right Inside Lane; 4 - Right Outside Lane; 5 - Left Inside Shoulder; 6 - Left Outside Shoulder; 7 - Right Inside Shoulder; 8 - Right Outside Shoulder
                        Select Case vUseSuperelevationSlope
                            Case 1
                                vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                            Case 2
                                vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                            Case 3
                                vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                            Case 4
                                vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                            Case 5
                                vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.LeftInShoulderCrossSlope
                            Case 6
                                vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope
                            Case 7
                                vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.RightInShoulderCrossSlope
                            Case 8
                                vSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.RightOutShoulderCrossSlope
                        End Select
                        slopeForAOR = vSlope
                        supportAOR = True
                    End If

                Catch
                End Try

                dSlope = CDbl(vSlope)
            End If

            '---------------------------------------------------------
            ' Get alignment we're currently working from
            Dim oHA_Width As WidthOffsetTarget
            'If Not oHA_Width Is Nothing Then
            '    ' calculate dLaneOffset
            '    Dim dTempOffset As Double
            '    Dim dTempStation As Double
            '    If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignment, _
            '                                                 oOrigin.Station, _
            '                                                 oHA_Width, _
            '                                                 dTempOffset, _
            '                                                 dTempStation) Then
            '        ' adjust the offset
            '        dTopOutsideOffset = dTempOffset - oOrigin.Offset
            '    Else
            '        'recordwarning
            '        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Width", "ShapeTrapezoidal")
            '        'leave the current value
            '    End If
            'End If
            Try
                oHA_Width = oParamsOffsetTarget.Value("Width")
                Dim dTempOffset As Double
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                             oOrigin.Station, _
                                                             oHA_Width, _
                                                             Utilities.GetSide(vSide), _
                                                             dTempOffset, _
                                                             dXOnTarget, _
                                                             dYOnTarget) Then
                    ' adjust the offset
                    dTopOutsideOffset = dTempOffset - oOrigin.Offset
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Width", "ShapeTrapezoidal")
                End If
            Catch

            End Try



        End If

        If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            vSlope = -vSlope
            dSlope = -dSlope
        End If

        ' if Outside Elevation profile is set,
        ' dSlope should be re-calculated according to the profile elevation
        If corridorState.Mode <> CorridorMode.Layout Then
            'Dim oProfileVA As IAeccProfile
            'Dim oAlignmentParent As AeccAlignment
            'Dim dOutsideElevation As Double
            'Dim dOffsetToParentHA As Double
            'Dim dStationOnParentHA As Double
            ''On Error Resume Next
            'Err.Clear()
            'oProfileVA = oParamsProfile.Value("Outside Elevation")
            'If Not oProfileVA Is Nothing Then
            '    oAlignmentParent = oProfileVA.Alignment
            '    oAlignment.DistanceToAlignment(oOrigin.Station, oAlignmentParent, dOffsetToParentHA, dStationOnParentHA)
            '    If Err.Number = 0 Then
            '        dOutsideElevation = oProfileVA.ElevationAt(dStationOnParentHA)
            '        ' re-calculate slope
            '        dSlope = (dOutsideElevation - oOrigin.Elevation) / dTopOutsideOffset * dFlip
            '    Else
            '        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Elevation", "ShapeTrapezoidal")
            '    End If
            'End If
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Dim oProfileVA As SlopeElevationTarget
            Dim dOutsideElevation As Double
            Try
                oProfileVA = oParamsElevationTarget.Value("Outside Elevation")
            Catch
                oProfileVA = Nothing
            End Try

            If Not oProfileVA Is Nothing Then
                Try
                    dOutsideElevation = oProfileVA.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))

                    ' re-calculate slope
                    ' Fix Defect#820552. Denominator should not be Zero, otherwise, "Overflow" exception will be thrown out.
                    If dTopOutsideOffset = 0 Then
                        Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "Width", "ShapeTrapezoidal")
                        Exit Sub
                    End If
                    dSlope = (dOutsideElevation - oOrigin.Elevation) / dTopOutsideOffset * dFlip
                    supportAOR = False
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Elevation", "ShapeTrapezoidal")
                End Try
            End If
        Else
            dSlope = vSlope
        End If

        Dim oParam As IParam

        'On Error GoTo ErrorHandler

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '---------------------------------------------------------------------
        ' compute all points' coordinate

        Dim dHorzArray(0 To 4) As Double
        Dim dVertArray(0 To 4) As Double
        Dim oPoint(0 To 4) As Point

        dHorzArray(1) = 0
        dVertArray(1) = 0

        dHorzArray(2) = dTopOutsideOffset
        dVertArray(2) = dTopOutsideOffset * dSlope * dFlip

        dHorzArray(3) = dHorzArray(1)
        dVertArray(3) = dVertArray(1) - vInsideDepth

        dHorzArray(4) = dHorzArray(2)
        dVertArray(4) = dVertArray(2) - vOutsideDepth

        oPoint(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        oPoint(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        oPoint(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        oPoint(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")

        Dim sInsideTopCodeArray() As String
        Dim sOutsideTopCodeArray() As String
        Dim sInsideBottomCodeArray() As String
        Dim sOutsideBottomCodeArray() As String
        Dim n As Integer
        If vInsideTopCode <> "NONE" Then
            sInsideTopCodeArray = Split(vInsideTopCode, ",")
            For n = 0 To UBound(sInsideTopCodeArray)
                oPoint(1).Codes.TryAdd(sInsideTopCodeArray(n))
            Next
        End If

        If vOutsideTopCode <> "NONE" Then
            sOutsideTopCodeArray = Split(vOutsideTopCode, ",")
            For n = 0 To UBound(sOutsideTopCodeArray)
                oPoint(2).Codes.TryAdd(sOutsideTopCodeArray(n))
            Next
        End If

        If vInsideBottomCode <> "NONE" Then
            sInsideBottomCodeArray = Split(vInsideBottomCode, ",")
            For n = 0 To UBound(sInsideBottomCodeArray)
                oPoint(3).Codes.TryAdd(sInsideBottomCodeArray(n))
            Next
        End If

        If vOutsideBottomCode <> "NONE" Then
            sOutsideBottomCodeArray = Split(vOutsideBottomCode, ",")
            For n = 0 To UBound(sOutsideBottomCodeArray)
                oPoint(4).Codes.TryAdd(sOutsideBottomCodeArray(n))
            Next
        End If


        Dim oPointArray(1) As Point
        Dim oLinkArray(0 To 13) As Link
        Dim sTopLinkCodeArray() As String
        Dim sBottomLinkCodeArray() As String
        '-------------------------------------------------------
        ' Link array
        oPointArray(0) = oPoint(2)
        oPointArray(1) = oPoint(1)
        oLinkArray(1) = oCorridorLinks.Add(oPointArray, "") 'L1
        If vTopLinkCode <> "NONE" Then
            ' if the length of the link is 0, do not add codes to it.
            If oPointArray(0).Elevation = oPointArray(1).Elevation And oPointArray(0).Offset = oPointArray(1).Offset Then
            Else
                sTopLinkCodeArray = Split(vTopLinkCode, ",")
                For n = 0 To UBound(sTopLinkCodeArray)
                    oLinkArray(1).Codes.TryAdd(sTopLinkCodeArray(n))
                Next
            End If
        End If

        oPointArray(0) = oPoint(1)
        oPointArray(1) = oPoint(3)
        oLinkArray(2) = oCorridorLinks.Add(oPointArray, "") 'L2

        oPointArray(0) = oPoint(4)
        oPointArray(1) = oPoint(2)
        oLinkArray(3) = oCorridorLinks.Add(oPointArray, "") 'L3

        oPointArray(0) = oPoint(3)
        oPointArray(1) = oPoint(4)
        oLinkArray(4) = oCorridorLinks.Add(oPointArray, "") 'L4
        If vBottomLinkCode <> "NONE" Then
            ' if the length of the link is 0, do not add codes to it.
            If oPointArray(0).Elevation = oPointArray(1).Elevation And oPointArray(0).Offset = oPointArray(1).Offset Then
            Else
                sBottomLinkCodeArray = Split(vBottomLinkCode, ",")
                For n = 0 To UBound(sBottomLinkCodeArray)
                    oLinkArray(4).Codes.TryAdd(sBottomLinkCodeArray(n))
                Next
            End If
        End If

        Dim oS1LinkArray(0 To 3) As Link
        oS1LinkArray(0) = oLinkArray(1)
        oS1LinkArray(1) = oLinkArray(2)
        oS1LinkArray(2) = oLinkArray(4)
        oS1LinkArray(3) = oLinkArray(3)

        Dim oS1 As Autodesk.Civil.DatabaseServices.Shape
        Dim sShapeCodeArray() As String
        oS1 = corridorShapes.Add(oS1LinkArray, "")
        If vShapeCode <> "NONE" Then
            sShapeCodeArray = Split(vShapeCode, ",")
            For n = 0 To UBound(sShapeCodeArray)
                oS1.Codes.TryAdd(sShapeCodeArray(n))
            Next
        End If

        Dim dBottomSlope As Double
        dBottomSlope = (dVertArray(4) - dVertArray(3)) / (dHorzArray(4) - dHorzArray(3)) * dFlip

        'If corridorState.Mode <> aeccCorridorModeLayout Then
        oParam = oParamsDouble.Add("Top Slope", dSlope)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7380"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Bottom Slope", dBottomSlope)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7381"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Width", dTopOutsideOffset * dFlip)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7382"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Outside Depth", vOutsideDepth)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7383"
            oParam.Access = ParamAccessType.Output
        End If

        'save AOR(Axis of Rotation) information to CorridorState
        If (supportAOR) Then

            Dim vReverseSE As Boolean = False
            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vReverseSE = True
            End If

            corridorState.SetAxisOfRotationInformation(False, slopeForAOR, slopeType, vReverseSE)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("Width", dTopOutsideOffset * dFlip) ' Not "vWidth"
        oParamsDouble.Add("DefaultCrossSlope", dDefaultSlope) ' Not "vSlope"
        oParamsLong.Add("UseSuperelevationSlope", vUseSuperelevationSlope)
        oParamsDouble.Add("InsideDepth", vInsideDepth)
        oParamsDouble.Add("OutsideDepth", vOutsideDepth)
        oParamsString.Add("InsideTopCode", vInsideTopCode)
        oParamsString.Add("OutsideTopCode", vOutsideTopCode)
        oParamsString.Add("InsideBottomCode", vInsideBottomCode)
        oParamsString.Add("OutsideBottomCode", vOutsideBottomCode)
        oParamsString.Add("TopLinkCode", vTopLinkCode)
        oParamsString.Add("BottomLinkCode", vBottomLinkCode)
        oParamsString.Add("ShapeCode", vShapeCode)

    End Sub
End Class
