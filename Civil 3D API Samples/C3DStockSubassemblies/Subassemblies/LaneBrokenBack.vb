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

Public Class LaneBrokenBack
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LaneBrokenBack
    '
    '   Description:    The LaneBrokenBack subassembly creates a cross-sectional
    '                   representation of travel lanes for a broken-back corridor,
    '                   where the inside and outside lanes have different downward slopes.



    '
    'Logical Names: Name                    Type            Optional    Default value       Description
    '                -----------------------------------------------------------------------------------
    '               Inside Width            Alignment       Yes         none                Name of the alignment defining the offset of the inside trim point at each station along the corridor
    '               Outside Width           Alignment       Yes         none                Name of the alignment defining the offset of the outside trim point at each station along the corridor

    '   Parameters: Name            Type    Optional    Default Value   Description
    '                ---------------------------------------------------------------


    '               Side            Long    no          k_iRight        Right=0, Left=1
    '               InsideWidth     Double  no          12.0
    '               InsideSlope     Double  no          -0.02           default inside slope value if superelevation not defined
    '               OutsideWidth    Double  no          12.0
    '               OutsideSlope    Double  no          -0.025          default outside slope value if superelevation not defined
    '               Pave1Depth      Double  no          0.083           zero to omit this layer
    '               Pave2Depth      Double  no          0.083           zero to omit this layer
    '               BaseDepth       Double  no          0.33
    '               SubbaseDepth    Double  no          1.0
    '               CrownPtOnInside Long    no          g_iTrue         Specifies that inside edge of travelway to be coded as Crown

    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const SideDefault = Utilities.Right
    Private Const InsideWidthDefault = 12.0#
    Private Const InsideSlopeDefault = -0.02
    Private Const OutsideWidthDefault = 12.0#
    Private Const OutsideSlopeDefault = -0.025
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.333
    Private Const SubbaseDepthDefault = 1.0#
    Private Const CrownPtOnInside = Utilities.IFalse

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamslong.Add("Inside Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "2390"

        oParamLong = oParamslong.Add("Outside Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "2391"

        oParamLong = oParamslong.Add("Inside Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "2392"

        oParamLong = oParamslong.Add("Outside Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "2393"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong
        ' Add the input parameters we use in this script

        oParamslong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("InsideWidth", InsideWidthDefault)
        oParamsDouble.Add("InsideSlope", InsideSlopeDefault)
        oParamsDouble.Add("OutsideWidth", OutsideWidthDefault)
        oParamsDouble.Add("OutsideSlope", OutsideSlopeDefault)

        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubBaseDepth", SubbaseDepthDefault)

        oParamslong.Add("CrownPtOnInside", CrownPtOnInside)
    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam
        oParam = oParamsDouble.Add("Inside Lane Width", InsideWidthDefault)
        oParam.DisplayName = "2329"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Outside Lane Width", OutsideWidthDefault)
        oParam.DisplayName = "2330"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Inside Slope", InsideWidthDefault)
        oParam.DisplayName = "2380"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Outside Slope", OutsideWidthDefault)
        oParam.DisplayName = "2381"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        Dim tm As DBTransactionManager
        tm = HostApplicationServices.WorkingDatabase.TransactionManager

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

        Dim vInsideWidth As Double
        Try
            vInsideWidth = oParamsDouble.Value("InsideWidth")
        Catch
            vInsideWidth = InsideWidthDefault
        End Try


        Dim vInsideDefaultSlope As Double
        Try
            vInsideDefaultSlope = oParamsDouble.Value("InsideSlope")
        Catch
            vInsideDefaultSlope = InsideSlopeDefault
        End Try


        Dim vOutsideWidth As Double
        Try
            vOutsideWidth = oParamsDouble.Value("OutsideWidth")
        Catch
            vOutsideWidth = OutsideWidthDefault
        End Try


        Dim vOutsideDefaultSlope As Double
        Try
            vOutsideDefaultSlope = oParamsDouble.Value("OutsideSlope")
        Catch
            vOutsideDefaultSlope = OutsideSlopeDefault
        End Try


        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try



        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try



        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubBaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try


        Dim vCrownPtOnInside As Long
        Try
            vCrownPtOnInside = oParamslong.Value("CrownPtOnInside")
        Catch
            vCrownPtOnInside = CrownPtOnInside
        End Try


        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert %slope to tangent value
            vInsideDefaultSlope = vInsideDefaultSlope / 100
            vOutsideDefaultSlope = vOutsideDefaultSlope / 100
        End If


        '------------------------------------------------------------------------
        'Check user input
        If vInsideWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "InsideWidth", "LaneBrokenBack")
            vInsideWidth = InsideWidthDefault
        End If

        If vOutsideWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "OutsideWidth", "LaneBrokenBack")
            vOutsideWidth = OutsideWidthDefault
        End If

        If vPave1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "LaneBrokenBack")
            vPave1Depth = Pave1DepthDefault
        End If

        If vPave2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "LaneBrokenBack")
            vPave2Depth = Pave2DepthDefault
        End If

        If vBaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "LaneBrokenBack")
            vBaseDepth = BaseDepthDefault
        End If

        If vSubbaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubBaseDepth", "LaneBrokenBack")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        'user input check finished
        '------------------------------------------------------------------------


        ' Dim oParam As IParam
        Dim bInsideNumericWidth As Boolean
        Dim oInsideOffsetTarget As WidthOffsetTarget = Nothing
        Dim bOutsideNumericWidth As Boolean
        Dim oOutsideOffsetTarget As WidthOffsetTarget = Nothing

        If (corridorState.Mode <> CorridorMode.Layout) Then
            'Dim bInsideNumericWidth As Boolean
            bInsideNumericWidth = True

            '---------------------------------------------------------
            ' Get inside alignment we're currently working from
            'Dim oInsideHAId As ObjectId
            Try
                oInsideOffsetTarget = oParamsOffsetTarget.Value("Inside Width")
                bInsideNumericWidth = False
            Catch
            End Try

            'Dim bOutsideNumericWidth As Boolean
            bOutsideNumericWidth = True
            '---------------------------------------------------------
            ' Get outside alignment we're currently working from
            'Dim oOutsideHAId As ObjectId
            Try
                oOutsideOffsetTarget = oParamsOffsetTarget.Value("Outside Width")
                bOutsideNumericWidth = False
            Catch
            End Try
        End If


        Dim vSide As Long
        Try
            vSide = oParamslong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If



        '-------------------------------------------------------

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignmentId As ObjectId
        Dim oAlignment As Alignment = Nothing
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        Dim dTempInsideOffset As Double
        Dim dInsideSlope As Double
        Dim dOutsideSlope As Double
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)



        If (corridorState.Mode <> CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' try to compute the distance from the current station on the current alignment


            ' calculate the width between current alignment and inside width alignment
            '       and the width between inside alignment and outside width alignment
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)
            If Not bInsideNumericWidth Then

                'Dim dTempInsideOffset As Double
                ' change oRwyState.CurrentAlignment --> oAlignment
                ' change oRwyState.CurrentStation   --> oOrigin.Station
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, oOrigin.Station, oInsideOffsetTarget, Utilities.GetSide(vSide), dTempInsideOffset, dXOnTarget, dYOnTarget) Then
                    ' remain vInsidewidth unchanged
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Inside Width", "LaneBrokenBack")
                Else
                    ' the inside width alignment is not legal, now report error
                    If ((dTempInsideOffset > oOrigin.Offset) And (vSide = Utilities.Left)) Or ((dTempInsideOffset < oOrigin.Offset) And (vSide = Utilities.Right)) Then

                        ' here deal with input outside width alignment error
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "InsideWidth alignment", "LaneBrokenBack")
                        Exit Sub
                    ElseIf (dTempInsideOffset = oOrigin.Offset) Then
                        Exit Sub
                    Else    ' get width from alignment
                        vInsideWidth = Abs(dTempInsideOffset - oOrigin.Offset)
                    End If
                End If


            End If


            If Not bOutsideNumericWidth Then
                Dim dTempOutsideOffset As Double
                ' change oRwyState.CurrentAlignment --> oAlignment
                ' change oRwyState.CurrentStation   --> oOrigin.Station
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, oOrigin.Station, oOutsideOffsetTarget, Utilities.GetSide(vSide), dTempOutsideOffset, dXOnTarget, dYOnTarget) Then
                    ' remain vOutsideWidth unchanged
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Width", "LaneBrokenBack")
                Else
                    If (dTempOutsideOffset = oOrigin.Offset) Or _
                            ((dTempOutsideOffset > oOrigin.Offset) And (vSide = Utilities.Left)) Or _
                            ((dTempInsideOffset < oOrigin.Offset) And (vSide = Utilities.Right)) Or _
                            (Abs(dTempOutsideOffset) <= Abs(dTempInsideOffset)) Or _
                            ((dTempOutsideOffset > oOrigin.Offset) And (dTempInsideOffset < oOrigin.Offset)) Or _
                            ((dTempOutsideOffset < oOrigin.Offset) And (dTempInsideOffset > oOrigin.Offset)) Then

                        ' here deal with input outside width alignment error
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "OutsideWidth alignment", "LaneBrokenBack")
                        Exit Sub
                    Else    ' the width alignment is legal
                        vOutsideWidth = Abs(Abs(dTempOutsideOffset) - vInsideWidth)
                    End If
                End If

            End If


            ' to compute the slope value from current alignment superelevation or use default value if not define
            'Dim dInsideSlope As Double
            'Dim dOutsideSlope As Double

            dInsideSlope = vInsideDefaultSlope
            dOutsideSlope = vOutsideDefaultSlope

            If (vSide = Utilities.Left) Then
                Try
                    dInsideSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                Catch
                End Try
                Try
                    dOutsideSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                Catch
                End Try
            Else
                Try
                    dInsideSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                Catch
                End Try
                Try
                    dOutsideSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                Catch
                End Try
            End If

        Else    'for layout mode
            dInsideSlope = vInsideDefaultSlope
            dOutsideSlope = vOutsideDefaultSlope
        End If


        ' ----------------------------------------------------------------------------
        ' see if a profile was given for the Inside Elevation and/or Outside Elevation

        Dim bUseNumericInsideSlope As Boolean
        bUseNumericInsideSlope = True
        Dim elevationTarget As SlopeElevationTarget 'slope or elevation target
        elevationTarget = Nothing
        Dim oAlignmentParent As Alignment = Nothing
        Dim dInsideElevation As Double
        Dim bUseNumericOutsideSlope As Boolean
        bUseNumericOutsideSlope = True
        Dim dOutsideElevation As Double

        If corridorState.Mode <> CorridorMode.Layout Then
            'On Error Resume Next
            'Err.Clear()
            Try
                elevationTarget = oParamsElevationTarget.Value("Inside Elevation")
            Catch
                elevationTarget = Nothing
            End Try

            If Not elevationTarget Is Nothing Then

                Try
                    dInsideElevation = elevationTarget.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    bUseNumericInsideSlope = False
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Inside Elevation", "LaneBrokenBack")
                End Try
            End If

            ' ----------------------------------------------------------------------------
            ' see if a profile was given for the Outside Elevation

            Try
                elevationTarget = oParamsElevationTarget.Value("Outside Elevation")
            Catch
                elevationTarget = Nothing
            End Try
            If Not elevationTarget Is Nothing Then

                Try
                    dOutsideElevation = elevationTarget.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    bUseNumericOutsideSlope = False
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Elevation", "LaneBrokenBack")
                End Try
            End If
        End If


        'On Error GoTo ErrorHandler
        '-----------------------------------------------------------------------------
        'now to get coordinates of 15 points

        Dim dPointOffsetHorizontalArray(0 To 15) As Double
        Dim dPointOffsetVerticalArray(0 To 15) As Double

        ' vertical link points have to be offset to provide a 0.001 separation between finish and subbase

        Dim vTotalDepth As Double, vLayerDepth As Double
        Dim vOffsetForVerticalFace As Double, vLayerOffsetForVertical As Double

        vTotalDepth = vPave1Depth + vPave2Depth + vBaseDepth + vSubbaseDepth
        vOffsetForVerticalFace = 0


        'from 1 to 15 corresponding to P1 to P15
        dPointOffsetHorizontalArray(1) = oOrigin.Offset - oOrigin.Offset
        dPointOffsetVerticalArray(1) = oOrigin.Elevation - oOrigin.Elevation

        dPointOffsetHorizontalArray(2) = dFlip * vInsideWidth
        If bUseNumericInsideSlope Then
            ' use numeric or superelevation slope
            dPointOffsetVerticalArray(2) = vInsideWidth * dInsideSlope
        Else
            ' tie to Inside Elevation profile
            dPointOffsetVerticalArray(2) = dInsideElevation - oOrigin.Elevation
        End If

        dPointOffsetHorizontalArray(3) = dPointOffsetHorizontalArray(2) + dFlip * vOutsideWidth
        If bUseNumericOutsideSlope Then
            ' use numeric or superelevation slope
            dPointOffsetVerticalArray(3) = dPointOffsetVerticalArray(2) + vOutsideWidth * dOutsideSlope
        Else
            ' tie to Outside Elevation profile
            dPointOffsetVerticalArray(3) = dOutsideElevation - oOrigin.Elevation
        End If


        dPointOffsetHorizontalArray(5) = dPointOffsetHorizontalArray(2)
        dPointOffsetVerticalArray(5) = dPointOffsetVerticalArray(2) - vPave1Depth

        vLayerDepth = vTotalDepth - vPave1Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dPointOffsetHorizontalArray(4) = dPointOffsetHorizontalArray(1) + dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(4) = dPointOffsetVerticalArray(1) - vPave1Depth

        dPointOffsetHorizontalArray(6) = dPointOffsetHorizontalArray(3) - dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(6) = dPointOffsetVerticalArray(3) - vPave1Depth

        dPointOffsetHorizontalArray(8) = dPointOffsetHorizontalArray(5)
        dPointOffsetVerticalArray(8) = dPointOffsetVerticalArray(5) - vPave2Depth

        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dPointOffsetHorizontalArray(7) = dPointOffsetHorizontalArray(1) + dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(7) = dPointOffsetVerticalArray(4) - vPave2Depth

        dPointOffsetHorizontalArray(9) = dPointOffsetHorizontalArray(3) - dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(9) = dPointOffsetVerticalArray(6) - vPave2Depth

        dPointOffsetHorizontalArray(11) = dPointOffsetHorizontalArray(8)
        dPointOffsetVerticalArray(11) = dPointOffsetVerticalArray(8) - vBaseDepth

        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth - vBaseDepth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dPointOffsetHorizontalArray(10) = dPointOffsetHorizontalArray(1) + dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(10) = dPointOffsetVerticalArray(7) - vBaseDepth

        dPointOffsetHorizontalArray(12) = dPointOffsetHorizontalArray(3) - dFlip * vLayerOffsetForVertical
        dPointOffsetVerticalArray(12) = dPointOffsetVerticalArray(9) - vBaseDepth

        dPointOffsetHorizontalArray(13) = dPointOffsetHorizontalArray(1) + dFlip * vOffsetForVerticalFace
        dPointOffsetVerticalArray(13) = dPointOffsetVerticalArray(10) - vSubbaseDepth

        dPointOffsetHorizontalArray(14) = dPointOffsetHorizontalArray(11)
        dPointOffsetVerticalArray(14) = dPointOffsetVerticalArray(11) - vSubbaseDepth

        dPointOffsetHorizontalArray(15) = dPointOffsetHorizontalArray(3) - dFlip * vOffsetForVerticalFace
        dPointOffsetVerticalArray(15) = dPointOffsetVerticalArray(12) - vSubbaseDepth


        '-----------------------------------------------------------------------------
        'Get Collection of points, links, shapes from oRwyState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '-----------------------------------------------------------------------------
        'declare arrays to keep new points, links and shapes
        Dim oCorridorPointArray(15) As Point
        Dim oCorridorLinkArray(22) As Link
        Dim oCorridorShapeArray(8) As Autodesk.Civil.DatabaseServices.Shape


        '-----------------------------------------------------------------------------
        'all the points
        oCorridorPointArray(1) = corridorPoints.Add(dPointOffsetHorizontalArray(1), dPointOffsetVerticalArray(1), Codes.ETW.Code)
        If vCrownPtOnInside = Utilities.ITrue Then
            Try
                oCorridorPointArray(1).Codes.TryAdd(Codes.Crown.Code)
            Catch
            End Try
        End If
        oCorridorPointArray(2) = corridorPoints.Add(dPointOffsetHorizontalArray(2), dPointOffsetVerticalArray(2), Codes.Lane.Code)
        oCorridorPointArray(3) = corridorPoints.Add(dPointOffsetHorizontalArray(3), dPointOffsetVerticalArray(3), Codes.ETW.Code)

        ' to omit related points if pave1 of pave2 depth is 0
        If vPave1Depth > 0.0# Then
            oCorridorPointArray(4) = corridorPoints.Add(dPointOffsetHorizontalArray(4), dPointOffsetVerticalArray(4), Codes.ETWPave1.Code)
            If vCrownPtOnInside = Utilities.ITrue Then
                Try
                    oCorridorPointArray(4).Codes.TryAdd(Codes.CrownPave1.Code)
                Catch
                End Try
            End If
            oCorridorPointArray(5) = corridorPoints.Add(dPointOffsetHorizontalArray(5), dPointOffsetVerticalArray(5), Codes.LanePave1.Code)
            oCorridorPointArray(6) = corridorPoints.Add(dPointOffsetHorizontalArray(6), dPointOffsetVerticalArray(6), Codes.ETWPave1.Code)
        End If

        If vPave2Depth > 0.0# Then
            oCorridorPointArray(7) = corridorPoints.Add(dPointOffsetHorizontalArray(7), dPointOffsetVerticalArray(7), Codes.ETWPave2.Code)
            If vCrownPtOnInside = Utilities.ITrue Then
                Try
                    oCorridorPointArray(7).Codes.TryAdd(Codes.CrownPave2.Code)
                Catch
                End Try
            End If
            oCorridorPointArray(8) = corridorPoints.Add(dPointOffsetHorizontalArray(8), dPointOffsetVerticalArray(8), Codes.LanePave2.Code)
            oCorridorPointArray(9) = corridorPoints.Add(dPointOffsetHorizontalArray(9), dPointOffsetVerticalArray(9), Codes.ETWPave2.Code)
        End If

        oCorridorPointArray(10) = corridorPoints.Add(dPointOffsetHorizontalArray(10), dPointOffsetVerticalArray(10), Codes.ETWBase.Code)
        If vCrownPtOnInside = Utilities.ITrue Then
            Try
                oCorridorPointArray(10).Codes.TryAdd(Codes.CrownBase.Code)
            Catch
            End Try
        End If
        oCorridorPointArray(11) = corridorPoints.Add(dPointOffsetHorizontalArray(11), dPointOffsetVerticalArray(11), Codes.LaneBase.Code)
        oCorridorPointArray(12) = corridorPoints.Add(dPointOffsetHorizontalArray(12), dPointOffsetVerticalArray(12), Codes.ETWBase.Code)

        oCorridorPointArray(13) = corridorPoints.Add(dPointOffsetHorizontalArray(13), dPointOffsetVerticalArray(13), Codes.ETWSub.Code)
        If vCrownPtOnInside = Utilities.ITrue Then
            Try
                oCorridorPointArray(13).Codes.TryAdd(Codes.CrownSub.Code)
            Catch
            End Try
        End If
        oCorridorPointArray(14) = corridorPoints.Add(dPointOffsetHorizontalArray(14), dPointOffsetVerticalArray(14), Codes.LaneSub.Code)
        oCorridorPointArray(15) = corridorPoints.Add(dPointOffsetHorizontalArray(15), dPointOffsetVerticalArray(15), Codes.ETWSub.Code)


        '-----------------------------------------------------------------------------
        ' all the links

        ' under certain conditions, the direction of some horizontal links need to be counter-direction, or to be dual-directions.
        ' then with these conditions, we define a XXXCounterArray link name to help to fulfil.
        '   if depth1 > 0 and depth2 <= 0 , link3, link4 need dual directions
        '   if depth1 < 0 and depth2 > 0 , link1, link2 need counter direction

        Dim oCorridorLinkCounterArray(0 To 4) As Link ' the counter direction links array

        Dim oTempCorridorPointArray(1) As Point

        oTempCorridorPointArray(0) = oCorridorPointArray(1)
        oTempCorridorPointArray(1) = oCorridorPointArray(2)
        oCorridorLinkArray(1) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Top.Code)
        Try
            oCorridorLinkArray(1).Codes.TryAdd(Codes.Pave.Code)
        Catch
        End Try
        oTempCorridorPointArray(0) = oCorridorPointArray(3)
        oTempCorridorPointArray(1) = oCorridorPointArray(2)
        oCorridorLinkArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Top.Code)
        Try
            oCorridorLinkArray(2).Codes.TryAdd(Codes.Pave.Code)
        Catch
        End Try

        If vPave1Depth > 0 And vPave2Depth > 0 Then

            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)

            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(4) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)


            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(5) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)

            oTempCorridorPointArray(0) = oCorridorPointArray(9)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(6) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)

        ElseIf vPave1Depth <= 0 And vPave2Depth <= 0 Then

            ' do not need Link3 to Link6

        ElseIf vPave1Depth <= 0 And vPave2Depth > 0 Then

            ' in this condition, the Link1 and Link2 need counter-direction

            ' Link1 counter direction
            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkCounterArray(1) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            ' Link2 counter direction
            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkCounterArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, "")


            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(5) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)

            oTempCorridorPointArray(0) = oCorridorPointArray(9)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(6) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)
        Else ' if vPave1Depth > 0  And  vPave2Depth <= 0 then

            ' in this condition, the Link3, Link4 need dual-direction

            ' Link3 counter direction
            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkCounterArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            ' Link4 counter direction
            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkCounterArray(4) = oCorridorLinks.Add(oTempCorridorPointArray, "")


            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)

            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(4) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)

        End If

        oTempCorridorPointArray(0) = oCorridorPointArray(11)
        oTempCorridorPointArray(1) = oCorridorPointArray(10)
        oCorridorLinkArray(7) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Base.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(11)
        oTempCorridorPointArray(1) = oCorridorPointArray(12)
        oCorridorLinkArray(8) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Base.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(13)
        oTempCorridorPointArray(1) = oCorridorPointArray(14)
        oCorridorLinkArray(9) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.SubBase.Code)
        Try
            oCorridorLinkArray(9).Codes.TryAdd(Codes.Datum.Code)
        Catch
        End Try

        oTempCorridorPointArray(0) = oCorridorPointArray(15)
        oTempCorridorPointArray(1) = oCorridorPointArray(14)
        oCorridorLinkArray(10) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.SubBase.Code)
        Try
            oCorridorLinkArray(10).Codes.TryAdd(Codes.Datum.Code)
        Catch
        End Try



        ' to omit related links if pave1 or pave2 depth is 0
        If vPave1Depth > 0.0# And vPave2Depth > 0.0# Then
            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(7)
            oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(8)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(15) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(16) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(7)
            oCorridorLinkArray(17) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(8)
            oTempCorridorPointArray(1) = oCorridorPointArray(11)
            oCorridorLinkArray(18) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(12)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(19) = oCorridorLinks.Add(oTempCorridorPointArray, "")


        ElseIf (vPave1Depth <= 0.0#) And (vPave2Depth <= 0.0#) Then
            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(17) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(11)
            oCorridorLinkArray(18) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(12)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(19) = oCorridorLinks.Add(oTempCorridorPointArray, "")


        ElseIf (vPave1Depth <= 0.0#) And (vPave2Depth > 0.0#) Then
            oTempCorridorPointArray(0) = oCorridorPointArray(1)
            oTempCorridorPointArray(1) = oCorridorPointArray(7)
            oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(8)
            oTempCorridorPointArray(1) = oCorridorPointArray(2)
            oCorridorLinkArray(15) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(16) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(7)
            oCorridorLinkArray(17) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(8)
            oTempCorridorPointArray(1) = oCorridorPointArray(11)
            oCorridorLinkArray(18) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(12)
            oTempCorridorPointArray(1) = oCorridorPointArray(9)
            oCorridorLinkArray(19) = oCorridorLinks.Add(oTempCorridorPointArray, "")


        Else '(vPave1Depth > 0#) And (vPave2Depth <= 0#)
            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(10)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(17) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(11)
            oCorridorLinkArray(18) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(12)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(19) = oCorridorLinks.Add(oTempCorridorPointArray, "")
        End If


        oTempCorridorPointArray(0) = oCorridorPointArray(10)
        oTempCorridorPointArray(1) = oCorridorPointArray(13)
        oCorridorLinkArray(20) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(14)
        oTempCorridorPointArray(1) = oCorridorPointArray(11)
        oCorridorLinkArray(21) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(12)
        oTempCorridorPointArray(1) = oCorridorPointArray(15)
        oCorridorLinkArray(22) = oCorridorLinks.Add(oTempCorridorPointArray, "")


        '-----------------------------------------------------------------------------
        'all the shapes

        Dim oTempCorridorLinkArray(0 To 3) As Link

        ' to omit related shapes if pave1 of pave2 depth is 0
        ' shape1 and 5 are of pave1
        ' shape2 and 6 are of pave2
        ' shape3 and 7 are of base layer

        If vPave1Depth > 0.0# And vPave2Depth > 0.0# Then
            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(11)
            oCorridorShapeArray(1) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(13)
            oCorridorShapeArray(5) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(14)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(15)
            oCorridorShapeArray(2) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(16)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(6)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(15)
            oCorridorShapeArray(6) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(18)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(7)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(17)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(6)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(18)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(8)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(19)
            oCorridorShapeArray(7) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

        ElseIf (vPave1Depth <= 0.0#) And (vPave2Depth <= 0.0#) Then
            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(18)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(7)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(17)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(18)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(8)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(19)
            oCorridorShapeArray(7) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

        ElseIf (vPave1Depth <= 0.0#) And (vPave2Depth > 0.0#) Then
            ' use counter-Link1 and counter-Link2

            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(14)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(15)
            oCorridorShapeArray(2) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(16)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(6)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(15)
            oCorridorShapeArray(6) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(5)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(18)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(7)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(17)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(6)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(18)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(8)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(19)
            oCorridorShapeArray(7) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

        Else '(vPave1Depth > 0#) And (vPave2Depth <= 0#)
            ' use dual-Link3 and dual-Link4, need to be very careful!!!

            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(11)
            oCorridorShapeArray(1) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(13)
            oCorridorShapeArray(5) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(3)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(18)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(7)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(17)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(4)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(18)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(8)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(19)
            oCorridorShapeArray(7) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)
        End If

        oTempCorridorLinkArray(0) = oCorridorLinkArray(7)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(20)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(9)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(21)
        oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.SubBase.Code)

        oTempCorridorLinkArray(0) = oCorridorLinkArray(8)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(22)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(10)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(21)
        oCorridorShapeArray(8) = corridorShapes.Add(oTempCorridorLinkArray, Codes.SubBase.Code)

        'to indicate that this SA is using SE but doesn't support AOR calculation
        Utilities.SetSEAORUnsupportedTag(corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamslong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("InsideWidth", Math.Abs(vInsideWidth))
        oParamsDouble.Add("OutsideWidth", Math.Abs(vOutsideWidth))
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubBaseDepth", vSubbaseDepth)
        oParamslong.Add("CrownPtOnInside", vCrownPtOnInside)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert tangent value to %slope
            vInsideDefaultSlope = vInsideDefaultSlope * 100
            vOutsideDefaultSlope = vOutsideDefaultSlope * 100
        End If
        oParamsDouble.Add("InsideSlope", vInsideDefaultSlope) 'Not "dInsideSlope"
        oParamsDouble.Add("OutsideSlope", vOutsideDefaultSlope) 'Not "dOutsideSlope"


        'Fix defect 1190342
        'Write output parameters back to corridor, generally output parameter should be write at last
        'Inside slope might be affected by Elevation Target, so we should calculate it here


        dInsideSlope = dPointOffsetVerticalArray(2) / vInsideWidth
        dOutsideSlope = (dPointOffsetVerticalArray(3) - dPointOffsetVerticalArray(2)) / vOutsideWidth

        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Inside Lane Width", vInsideWidth)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2329"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If
        oParamDouble = oParamsDouble.Add("Outside Lane Width", vOutsideWidth)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2330"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If
        oParamDouble = oParamsDouble.Add("Inside Slope", dInsideSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2380"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If
        oParamDouble = oParamsDouble.Add("Outside Slope", dOutsideSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "2381"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

    End Sub
   
End Class
