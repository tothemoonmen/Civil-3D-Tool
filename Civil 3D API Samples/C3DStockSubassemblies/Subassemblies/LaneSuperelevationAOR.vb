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


Public Class LaneSuperelevationAOR
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LaneSuperelevationAOR
    '
    '    Description:    The LaneSuperelevationAOR subassembly creates a cross-sectional
    '                    representation of a travel lane, applying the Outside Lane
    '                    superelevation slope value for the corridor model's current alignment.
    '                    LaneStandard is used for most undivided roads, or divided roads
    '                    with no lane slope break on either side.  It may also be used for the
    '                    outside lanes of divided crowned or broken-back highways.


    'Logical Names: Name                    Type            Optional    Default value       Description
    '                -----------------------------------------------------------------------------------
    '               Width                   Alignment       Yes         none                May be used to override the fixed lane width and tie the edge of lane to an offset alignment


    '   Parameters: Name            Type    Optional    Default Value   Description
    '                ---------------------------------------------------------------


    '               Side            Long    no          k_iRight               Right=0, Left=1
    '               SE AOR          long    no          1
    '               Width           Double  no          12.0
    '               DefaultSlope    Double  no          -0.02           default inside slope value if superelevation not defined
    '               Pave1Depth      Double  no          0.083           zero to omit this layer
    '               Pave2Depth      Double  no          0.083           zero to omit this layer
    '               BaseDepth       Double  no          0.33
    '               SubBaseDepth    Double  no          1.0

    'const vars to be as parameters' default value
    Private Const SideDefault = Utilities.Right
    Private Const WidthDefault = 12.0#
    Private Const DefaultSlopeDefault = -0.02
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.5
    Private Const SubbaseDepthDefault = 1.0#
    Private Const UseSuperelevationDefault = SEType.kNone
    Private Const SupportAORDefault = Utilities.ITrue
    Private Const InsidePointCodeDefault = edgePointCodeType.kCrown
    Private Const OutsidePointCodeDefault = edgePointCodeType.kETW

    Private Enum edgePointCodeType
        kCrown = 0
        kETW = 1
        kLane = 2
        kNone = 3
    End Enum

    Private Enum SEType
        kLeftLO = 0
        kLeftLI = 1
        kRightLO = 2
        kRightLI = 3
        kNone = 6
    End Enum

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamslong.Add("Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12490"

        oParamLong = oParamslong.Add("Outside Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "12491"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler ''


        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong
        ' Add the input parameters we use in this script

        oParamslong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("Width", WidthDefault)
        oParamsDouble.Add("DefaultSlope", DefaultSlopeDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubBaseDepth", SubbaseDepthDefault)
        oParamslong.Add("UseSuperelevation", UseSuperelevationDefault)
        oParamslong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamslong.Add("SupportAOR", SupportAORDefault)
        oParamslong.Add("InsidePointCode", InsidePointCodeDefault)
        oParamslong.Add("OutsidePointCode", OutsidePointCodeDefault)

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
        oParam = oParamsDouble.Add("Lane Width", WidthDefault)
        oParam.DisplayName = "12480"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Lane Slope", DefaultSlopeDefault)
        oParam.DisplayName = "12481"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub


    ' --------------------------------------------------------------------------
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong
        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsBoolean As ParamBoolCollection
        oParamsBoolean = corridorState.ParamsBool


        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next

        '--------------------------------------------------------
        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try


        Dim vDefaultSlope As Double
        Try
            vDefaultSlope = oParamsDouble.Value("DefaultSlope")
        Catch
            vDefaultSlope = DefaultSlopeDefault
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


        Dim vUseSuperelevation As Long
        Try
            vUseSuperelevation = oParamslong.Value("UseSuperelevation")
        Catch
            vUseSuperelevation = UseSuperelevationDefault
        End Try

        Dim vSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vSlopeDirection = oParamslong.Value("SlopeDirection")
        Catch
            vSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vPotentialPivot As Long
        Try
            vPotentialPivot = oParamslong.Value("SupportAOR")
        Catch
            vPotentialPivot = SupportAORDefault
        End Try

        Dim vInsidePointCode As Long
        Try
            vInsidePointCode = oParamslong.Value("InsidePointCode")
        Catch
            vInsidePointCode = InsidePointCodeDefault
        End Try

        Dim vOutsidePointCode As Long
        Try
            vOutsidePointCode = oParamslong.Value("OutsidePointCode")
        Catch
            vOutsidePointCode = OutsidePointCodeDefault
        End Try

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)

        '------------------------------------------------------------------------
        'Check user input

        If vWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Width", "LaneSuperelevationAOR")
            vWidth = WidthDefault
        End If

        If vPave1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "LaneSuperelevationAOR")
            vPave1Depth = Pave1DepthDefault
        End If

        If vPave2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "LaneSuperelevationAOR")
            vPave2Depth = Pave2DepthDefault
        End If

        If vBaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "LaneSuperelevationAOR")
            vBaseDepth = BaseDepthDefault
        End If

        If vSubbaseDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubBaseDepth", "LaneSuperelevationAOR")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        'user input check finished
        '------------------------------------------------------------------------

        'Dim oParam As IParam
        Dim bNumericWidth As Boolean
        bNumericWidth = True

        'Dim oHA As AeccAlignment
        Dim offsetTarget As WidthOffsetTarget 'width or offset target
        offsetTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        If (corridorState.Mode <> CorridorMode.Layout) Then

            '---------------------------------------------------------
            ' Get alignment we're currently working from
            Try
                offsetTarget = oParamsOffsetTarget.Value("Width")
                bNumericWidth = False
            Catch
            End Try
        End If

        '---------------------------------------------------------
        ' flip about Y-axis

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


        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        Dim dSlope As Double

        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        If (corridorState.Mode <> CorridorMode.Layout) Then

            '---------------------------------------------------------
            ' try to compute the distance from the current station on the current alignment

            If Not bNumericWidth Then

                Dim dTempOffset As Double
                ' change corridorState.CurrentAlignment --> oAlignment
                ' change corridorState.CurrentStation   --> oOrigin.Station
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                                       oOrigin.Station, _
                                                                       offsetTarget, _
                                                                       Utilities.GetSide(vSide), _
                                                                       dTempOffset, _
                                                                       dXOnTarget, _
                                                                       dYOnTarget) Then
                    If ((dTempOffset > oOrigin.Offset) And (vSide = Utilities.Left)) Or _
                            ((dTempOffset < oOrigin.Offset) And (vSide = Utilities.Right)) Then

                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Width alignment", "LaneSuperelevationAOR")
                        Exit Sub
                    ElseIf (dTempOffset = oOrigin.Offset) Then
                        Exit Sub
                    Else
                        vWidth = Abs(dTempOffset - oOrigin.Offset)
                    End If
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Width", "LaneSuperelevationAOR")
                    'leave the current value
                End If
            End If


            'to get the current alignment superelevation slope value, or default value if not define
            'Dim dSlope As Double
            dSlope = vDefaultSlope

            Try
                oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Catch
            End Try

            Try
                Select Case vUseSuperelevation
                    Case SEType.kLeftLO
                        dSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                        slopeForAOR = dSlope
                        slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                    Case SEType.kLeftLI
                        dSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                        slopeForAOR = dSlope
                        slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                    Case SEType.kRightLO
                        dSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                        slopeForAOR = dSlope
                        slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                    Case SEType.kRightLI
                        dSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                        slopeForAOR = dSlope
                        slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                End Select
                If vUseSuperelevation <> SEType.kNone Then
                    supportAOR = True
                End If
            Catch
            End Try
        Else
            dSlope = vDefaultSlope
        End If

        If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dSlope = -dSlope
        End If

        ' -------------------------------------------------------------------------------
        ' see if a profile was given for the Outside Elevation

        Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
        elevationTarget = Nothing
        Dim dOutsideElevation As Double

        If corridorState.Mode <> CorridorMode.Layout Then
            '*********************************************************
            'On Error Resume Next
            'Err.Clear()
            Try
                elevationTarget = oParamsElevationTarget.Value("Outside Elevation")
            Catch
                elevationTarget = Nothing
            End Try

            'get elevation on elevationTarget
            If Not elevationTarget Is Nothing Then
                Try
                    dOutsideElevation = elevationTarget.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    dSlope = (dOutsideElevation - oOrigin.Elevation) / vWidth
                    supportAOR = False
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Elevation", "LaneSuperelevationAOR")
                End Try
            End If
        End If

        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Lane Width", vWidth)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12480"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If

        oParamDouble = oParamsDouble.Add("Lane Slope", dSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "12481"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler
        '---------------------------------------------------------------------------------
        'to compute all points' coordinate

        Dim dPointOffsetHorizontalArray(0 To 10) As Double
        Dim dPointOffsetVerticalArray(0 To 10) As Double

        ' vertical link points have to be offset to provide a 0.001 separation between finish and subbase

        'from 1 to 10 corresponding to P1 to P10
        dPointOffsetHorizontalArray(1) = oOrigin.Offset - oOrigin.Offset
        dPointOffsetVerticalArray(1) = oOrigin.Elevation - oOrigin.Elevation

        dPointOffsetHorizontalArray(2) = dFlip * vWidth
        dPointOffsetVerticalArray(2) = vWidth * dSlope

        dPointOffsetHorizontalArray(3) = dPointOffsetHorizontalArray(1)
        dPointOffsetVerticalArray(3) = dPointOffsetVerticalArray(1) - vPave1Depth

        dPointOffsetHorizontalArray(4) = dPointOffsetHorizontalArray(2)
        dPointOffsetVerticalArray(4) = dPointOffsetVerticalArray(2) - vPave1Depth

        dPointOffsetHorizontalArray(5) = dPointOffsetHorizontalArray(1)
        dPointOffsetVerticalArray(5) = dPointOffsetVerticalArray(3) - vPave2Depth

        dPointOffsetHorizontalArray(6) = dPointOffsetHorizontalArray(2)
        dPointOffsetVerticalArray(6) = dPointOffsetVerticalArray(4) - vPave2Depth

        dPointOffsetHorizontalArray(7) = dPointOffsetHorizontalArray(1)
        dPointOffsetVerticalArray(7) = dPointOffsetVerticalArray(5) - vBaseDepth

        dPointOffsetHorizontalArray(8) = dPointOffsetHorizontalArray(2)
        dPointOffsetVerticalArray(8) = dPointOffsetVerticalArray(6) - vBaseDepth

        dPointOffsetHorizontalArray(9) = dPointOffsetHorizontalArray(1)
        dPointOffsetVerticalArray(9) = dPointOffsetVerticalArray(7) - vSubbaseDepth

        dPointOffsetHorizontalArray(10) = dPointOffsetHorizontalArray(2)
        dPointOffsetVerticalArray(10) = dPointOffsetVerticalArray(8) - vSubbaseDepth

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '-------------------------------------------------------------------------------
        'declare arrays to hold all points, links, shapes

        Dim oCorridorPointArray(10) As Point
        Dim oCorridorLinkArray(13) As Link
        Dim oCorridorShapeArray(4) As Autodesk.Civil.DatabaseServices.Shape

        '-------------------------------------------------------------------------------

        oCorridorPointArray(1) = corridorPoints.Add(dPointOffsetHorizontalArray(1), dPointOffsetVerticalArray(1), "")
        oCorridorPointArray(2) = corridorPoints.Add(dPointOffsetHorizontalArray(2), dPointOffsetVerticalArray(2), "")
        If vInsidePointCode = edgePointCodeType.kCrown Then
            oCorridorPointArray(1).Codes.TryAdd(Codes.Crown.Code)
        ElseIf vInsidePointCode = edgePointCodeType.kETW Then
            oCorridorPointArray(1).Codes.TryAdd(Codes.ETW.Code)
        ElseIf vInsidePointCode = edgePointCodeType.kLane Then
            oCorridorPointArray(1).Codes.TryAdd(Codes.Lane.Code)
        End If
        If vOutsidePointCode = edgePointCodeType.kCrown Then
            oCorridorPointArray(2).Codes.TryAdd(Codes.Crown.Code)
        ElseIf vOutsidePointCode = edgePointCodeType.kETW Then
            oCorridorPointArray(2).Codes.TryAdd(Codes.ETW.Code)
        ElseIf vOutsidePointCode = edgePointCodeType.kLane Then
            oCorridorPointArray(2).Codes.TryAdd(Codes.Lane.Code)
        End If


        oCorridorPointArray(3) = corridorPoints.Add(dPointOffsetHorizontalArray(3), dPointOffsetVerticalArray(3), "")
        oCorridorPointArray(4) = corridorPoints.Add(dPointOffsetHorizontalArray(4), dPointOffsetVerticalArray(4), "")
        If vPave1Depth > 0.0# Then
            If vInsidePointCode = edgePointCodeType.kCrown Then
                oCorridorPointArray(3).Codes.TryAdd(Codes.CrownPave1.Code)
            ElseIf vInsidePointCode = edgePointCodeType.kETW Then
                oCorridorPointArray(3).Codes.TryAdd(Codes.ETWPave1.Code)
            ElseIf vInsidePointCode = edgePointCodeType.kLane Then
                oCorridorPointArray(3).Codes.TryAdd(Codes.LanePave1.Code)
            End If
            If vOutsidePointCode = edgePointCodeType.kCrown Then
                oCorridorPointArray(4).Codes.TryAdd(Codes.CrownPave1.Code)
            ElseIf vOutsidePointCode = edgePointCodeType.kETW Then
                oCorridorPointArray(4).Codes.TryAdd(Codes.ETWPave1.Code)
            ElseIf vOutsidePointCode = edgePointCodeType.kLane Then
                oCorridorPointArray(4).Codes.TryAdd(Codes.LanePave1.Code)
            End If
        End If


        oCorridorPointArray(5) = corridorPoints.Add(dPointOffsetHorizontalArray(5), dPointOffsetVerticalArray(5), "")
        oCorridorPointArray(6) = corridorPoints.Add(dPointOffsetHorizontalArray(6), dPointOffsetVerticalArray(6), "")
        If vPave2Depth > 0.0# Then
            If vInsidePointCode = edgePointCodeType.kCrown Then
                oCorridorPointArray(5).Codes.TryAdd(Codes.CrownPave2.Code)
            ElseIf vInsidePointCode = edgePointCodeType.kETW Then
                oCorridorPointArray(5).Codes.TryAdd(Codes.ETWPave2.Code)
            ElseIf vInsidePointCode = edgePointCodeType.kLane Then
                oCorridorPointArray(5).Codes.TryAdd(Codes.LanePave2.Code)
            End If
            If vOutsidePointCode = edgePointCodeType.kCrown Then
                oCorridorPointArray(6).Codes.TryAdd(Codes.CrownPave2.Code)
            ElseIf vOutsidePointCode = edgePointCodeType.kETW Then
                oCorridorPointArray(6).Codes.TryAdd(Codes.ETWPave2.Code)
            ElseIf vOutsidePointCode = edgePointCodeType.kLane Then
                oCorridorPointArray(6).Codes.TryAdd(Codes.LanePave2.Code)
            End If
        End If


        oCorridorPointArray(7) = corridorPoints.Add(dPointOffsetHorizontalArray(7), dPointOffsetVerticalArray(7), "")
        oCorridorPointArray(8) = corridorPoints.Add(dPointOffsetHorizontalArray(8), dPointOffsetVerticalArray(8), "")
        If vBaseDepth > 0.0# Then
            If vInsidePointCode = edgePointCodeType.kCrown Then
                oCorridorPointArray(7).Codes.TryAdd(Codes.CrownBase.Code)
            ElseIf vInsidePointCode = edgePointCodeType.kETW Then
                oCorridorPointArray(7).Codes.TryAdd(Codes.ETWBase.Code)
            ElseIf vInsidePointCode = edgePointCodeType.kLane Then
                oCorridorPointArray(7).Codes.TryAdd(Codes.LaneBase.Code)
            End If
            If vOutsidePointCode = edgePointCodeType.kCrown Then
                oCorridorPointArray(8).Codes.TryAdd(Codes.CrownBase.Code)
            ElseIf vOutsidePointCode = edgePointCodeType.kETW Then
                oCorridorPointArray(8).Codes.TryAdd(Codes.ETWBase.Code)
            ElseIf vOutsidePointCode = edgePointCodeType.kLane Then
                oCorridorPointArray(8).Codes.TryAdd(Codes.LaneBase.Code)
            End If
        End If


        oCorridorPointArray(9) = corridorPoints.Add(dPointOffsetHorizontalArray(9), dPointOffsetVerticalArray(9), "")
        oCorridorPointArray(10) = corridorPoints.Add(dPointOffsetHorizontalArray(10), dPointOffsetVerticalArray(10), "")
        If vSubbaseDepth > 0.0# Then
            If vInsidePointCode = edgePointCodeType.kCrown Then
                oCorridorPointArray(9).Codes.TryAdd(Codes.CrownSub.Code)
            ElseIf vInsidePointCode = edgePointCodeType.kETW Then
                oCorridorPointArray(9).Codes.TryAdd(Codes.ETWSub.Code)
            ElseIf vInsidePointCode = edgePointCodeType.kLane Then
                oCorridorPointArray(9).Codes.TryAdd(Codes.LaneSub.Code)
            End If
            If vOutsidePointCode = edgePointCodeType.kCrown Then
                oCorridorPointArray(10).Codes.TryAdd(Codes.CrownSub.Code)
            ElseIf vOutsidePointCode = edgePointCodeType.kETW Then
                oCorridorPointArray(10).Codes.TryAdd(Codes.ETWSub.Code)
            ElseIf vOutsidePointCode = edgePointCodeType.kLane Then
                oCorridorPointArray(10).Codes.TryAdd(Codes.LaneSub.Code)
            End If
        End If


        '-----------------------------------------------------------------------------
        ' all the links

        ' under certain conditions, the direction of some horizontal links need to be counter-direction, or to be dual-direction
        ' then with these conditions, we define a XXXCounterArraylink name to help to fulfil
        '   if depth1>0 and depth2=0, link2 need  dual directions
        '   if depth1=0 and depth2>0, link1 need counter direction

        Dim oCorridorLinkCounterArray(0 To 2) As Link

        Dim oTempCorridorPointArray(0 To 1) As Point

        oTempCorridorPointArray(0) = oCorridorPointArray(1)
        oTempCorridorPointArray(1) = oCorridorPointArray(2)
        oCorridorLinkArray(1) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Top.Code)
        oCorridorLinkArray(1).Codes.TryAdd(Codes.Pave.Code)


        If vPave1Depth > 0.0# And vPave2Depth > 0.0# Then

            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)

            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)

        ElseIf vPave1Depth <= 0.0# And vPave2Depth <= 0.0# Then

            'no links shall be added here

        ElseIf vPave1Depth <= 0.0# And vPave2Depth > 0.0# Then

            'in this condition, the link1 should be counter direction

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkCounterArray(1) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(5)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)

        Else 'if dpave1depth > 0# and dpave2depth2 <= 0# then

            'in this condition, the link2 should be dual direction
            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkCounterArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)

        End If

        oTempCorridorPointArray(0) = oCorridorPointArray(8)
        oTempCorridorPointArray(1) = oCorridorPointArray(7)
        oCorridorLinkArray(4) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Base.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(9)
        oTempCorridorPointArray(1) = oCorridorPointArray(10)
        oCorridorLinkArray(5) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.SubBase.Code)
        oCorridorLinkArray(5).Codes.TryAdd(Codes.Datum.Code)


        If vPave1Depth > 0.0# And vPave2Depth > 0.0# Then

            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(6) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(7) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(8) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(6)
            oCorridorLinkArray(9) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(10) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        ElseIf (vPave1Depth <= 0.0#) And (vPave2Depth <= 0.0#) Then
            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(10) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        ElseIf (vPave1Depth <= 0.0#) And (vPave2Depth > 0.0#) Then
            oTempCorridorPointArray(0) = oCorridorPointArray(1)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(8) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(2)
            oCorridorLinkArray(9) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(5)
            oCorridorLinkArray(10) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(6)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        Else '(vPave1Depth > 0#) And (vPave2Depth <= 0#)
            oTempCorridorPointArray(0) = oCorridorPointArray(3)
            oTempCorridorPointArray(1) = oCorridorPointArray(1)
            oCorridorLinkArray(6) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(2)
            oTempCorridorPointArray(1) = oCorridorPointArray(4)
            oCorridorLinkArray(7) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(7)
            oTempCorridorPointArray(1) = oCorridorPointArray(3)
            oCorridorLinkArray(10) = oCorridorLinks.Add(oTempCorridorPointArray, "")

            oTempCorridorPointArray(0) = oCorridorPointArray(4)
            oTempCorridorPointArray(1) = oCorridorPointArray(8)
            oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        End If


        oTempCorridorPointArray(0) = oCorridorPointArray(7)
        oTempCorridorPointArray(1) = oCorridorPointArray(9)
        oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(10)
        oTempCorridorPointArray(1) = oCorridorPointArray(8)
        oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        '-----------------------------------------------------------------------------
        'now deal with all shapes

        Dim oTempCorridorLinkArray(0 To 3) As Link

        If vPave1Depth > 0.0# And vPave2Depth > 0.0# Then
            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(7)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(6)
            oCorridorShapeArray(1) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(8)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(9)
            oCorridorShapeArray(2) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(11)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(10)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

        ElseIf (vPave1Depth <= 0.0#) And (vPave2Depth <= 0.0#) Then

            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(11)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(10)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

        ElseIf (vPave1Depth <= 0.0#) And (vPave2Depth > 0.0#) Then
            ' use counter-Link1 and counter-Link2

            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(8)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(9)
            oCorridorShapeArray(2) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkArray(3)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(11)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(10)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)


        Else '(vPave1Depth > 0#) And (vPave2Depth <= 0#)
            ' use dual-Link3 and dual-Link4, need to be very careful!!!

            oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(7)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(2)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(6)
            oCorridorShapeArray(1) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)


            oTempCorridorLinkArray(0) = oCorridorLinkCounterArray(2)
            oTempCorridorLinkArray(1) = oCorridorLinkArray(11)
            oTempCorridorLinkArray(2) = oCorridorLinkArray(4)
            oTempCorridorLinkArray(3) = oCorridorLinkArray(10)
            oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

        End If

        oTempCorridorLinkArray(0) = oCorridorLinkArray(4)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(12)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(5)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(13)
        oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.SubBase.Code)

        'save AOR(Axis of Rotation) information to CorridorState
        Dim nCrownPointForAOR As Integer

        nCrownPointForAOR = 0

        If Not (vInsidePointCode = edgePointCodeType.kCrown And vOutsidePointCode = edgePointCodeType.kCrown) Then

            If vInsidePointCode = edgePointCodeType.kCrown Then
                nCrownPointForAOR = 1
            End If

            If vOutsidePointCode = edgePointCodeType.kCrown Then
                nCrownPointForAOR = 2
            End If

        End If

        If (supportAOR) Then

            Dim vReverseSE As Boolean = False
            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vReverseSE = True
            End If

            corridorState.SetAxisOfRotationInformation(vPotentialPivot, slopeForAOR, slopeType, vReverseSE)

            If nCrownPointForAOR <> 0 Then
                corridorState.SetAxisOfRotationCrownPoint(nCrownPointForAOR)
            End If

        End If


        If corridorState.Mode = CorridorMode.Layout Then
            Utilities.SetSEAORCrownPointForLayout(corridorState, nCrownPointForAOR)
        End If


        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamslong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("Width", vWidth)
        oParamsDouble.Add("DefaultSlope", vDefaultSlope)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubBaseDepth", vSubbaseDepth)

    End Sub

End Class
