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

Public Class OverlayMillAndLevel2
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: OverlayWidenWithSuper2
    '
    '   Description: The OverlayMillAndLevel2 subassembly is used to add an overlay
    '                layer on an existing crowned corridor, with either a leveling and milling layer
    '                added as required.
    ' Logical Names: Name                    Type           Optional   Default value    Description
    '                ------------------------------------------------------------------------------------------------------------
    '                TargetHA_LeftTrim       Alignment      yes        none             Name of the alignment defining the offset of the left trim point at each station along the corridor
    '                TargetHA_LeftSample     Alignment      yes        none             Name of the alignment defining the offset of the left sample point at each station along the corridor
    '                TargetHA_RightSample    Alignment      yes        none             Name of the alignment defining the offset of the right sample point at each station along the corridor
    '                TargetHA_RightTrim      Alignment      yes        none             Name of the alignment defining the offset of the right trim point at each station along the corridor
    '                TargetHA_Crown          Alignment      yes        none             Name of the alignment defining the offset of the crown point at each station along the corridor
    '                TargetDTM               Surface        no         none             The existing road surface
    '
    '    Parameters: Name                          Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------------------------------------------------
    '                LeftTrimPoint                 double   yes        0.0              Offset of the left trim point
    '                LeftSamplePoint               double   yes        0.0              Offset of the left sample point
    '                RightTrimPoint                double   yes        0.0              Offset of the right trim point
    '                RightSamplePoint              double   yes        0.0              Offset of the right sample point
    '                LeftOverlaySlopeOptions       long     no         1                Specifies left overlay slope (a) to match slope from inside samle point to outside sample point or (b) outside lane superelevation slope of the baseline alignment,Selection list (a) User Defined (b) Match slope (c) Outside  lane superelevation
    '                LeftDefaultSlope              double   no         -0.02            Specifies user defined slope. Also can be used if match points or superelevation slope isn’t returned appropriate value
    '                RightOverlaySlopeOptions      long     no         1                Specifies right overlay slope (a) to match slope from inside samle point to outside sample point or (b) outside lane superelevation slope of the baseline alignment,Selection list (a) User Defined (b) Match slope (c) Outside  lane superelevation
    '                RightDefaultSlope             double   no         -0.02            Specifies user defined slope. Also can be used if match points or superelevation slope isn’t returned appropriate value
    '                SlopeTolerance                double   yes        0.005              The value that the Overlay Slope is allowed vary from its design value
    '                UseProfile                    boolean  yes        false            True to hold the top of overlay at the crown point to the corridor profile elevation
    '                MinimumClearance              double   yes        0.3              The minimum vertical clearance between the existing surface and the bottom of the overlay layer
    '                OverlayDepth                  double   yes        0.3              The thickness of the overlay layer
    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const UseProfile = Utilities.IFalse
    Private Const LeftTrimOffsetDefault = 0.0#
    Private Const LeftSampleOffsetDefault = 0.0#
    Private Const CrownOffsetDefault = 0.0#
    Private Const RightSampleOffsetDefault = 0.0#
    Private Const RightTrimOffsetDefault = 0.0#
    Private Const SlopeToleranceDefault = 0.005
    Private Const MinimumClearanceDefault = 0.3
    Private Const OverlayDepthDefault = 0.3
    Private Const LeftOverlaySlopeOptionsDefault = 1
    Private Const LeftDefaultSlope = -0.02
    Private Const RightOverlaySlopeOptionsDefault = 1
    Private Const RightDefaultSlope = -0.02

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        '----------------------------------------------------------------------------
        ' Get the corridor stateobject
        'Dim oRwyState As AeccCorridorState
        'oRwyState = GetCorridorState()

        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '----------------------------------------------------------------------------
        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "5590"

        oParamLong = oParamsLong.Add("TargetHA_LeftTrim", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5591"

        oParamLong = oParamsLong.Add("TargetHA_LeftSample", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5592"

        oParamLong = oParamsLong.Add("TargetHA_Crown", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5593"

        oParamLong = oParamsLong.Add("TargetHA_RightSample", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5594"

        oParamLong = oParamsLong.Add("TargetHA_RightTrim", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5595"

    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '----------------------------------------------------------------------------
        ' Add the input parameters we use in this script
        oParamsLong.Add("UseProfile", UseProfile)
        oParamsDouble.Add("LeftTrimPoint", LeftTrimOffsetDefault)
        oParamsDouble.Add("LeftSamplePoint", LeftSampleOffsetDefault)
        oParamsDouble.Add("CrownPoint", CrownOffsetDefault)
        oParamsDouble.Add("RightSamplePoint", RightSampleOffsetDefault)
        oParamsDouble.Add("RightTrimPoint", RightTrimOffsetDefault)
        oParamsDouble.Add("SlopeTolerance", SlopeToleranceDefault)
        oParamsDouble.Add("MinimumClearance", MinimumClearanceDefault)
        oParamsDouble.Add("OverlayDepth", OverlayDepthDefault)
        oParamsLong.Add("LeftOverlaySlopeOptions", LeftOverlaySlopeOptionsDefault)
        oParamsDouble.Add("LeftDefaultSlope", LeftDefaultSlope)
        oParamsLong.Add("RightOverlaySlopeOptions", RightOverlaySlopeOptionsDefault)
        oParamsDouble.Add("RightDefaultSlope", RightDefaultSlope)

    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '----------------------------------------------------------------------------
        ' Add the output parameters we use in this script
        '~~~~~$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$
        Dim oParam As IParam

        '~~~~~~~~~~~~~~~~~~~$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$
        'Try
        oParam = oParamsDouble.Add("Left Overlay Slope", LeftDefaultSlope)
        oParam.DisplayName = "5580"
        'Catch
        'oParam = Nothing
        'End Try
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        'Try
        oParam = oParamsDouble.Add("Right Overlay Slope", RightDefaultSlope)
        oParam.DisplayName = "5581"
        'Catch
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
        'End Try

    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim tm As DBTransactionManager
        tm = HostApplicationServices.WorkingDatabase.TransactionManager

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '----------------------------------------------------------------------------
        ' now fetch a few parameters we're interested in
        'On Error Resume Next

        '----------------------------------------------------------------------------
        ' OverlayMillAndLevel2 dimensions
        Dim vUseProfile As Long
        Try
            vUseProfile = oParamsLong.Value("UseProfile")
        Catch
            vUseProfile = UseProfile
        End Try
        Dim iUseProfile As Long
        iUseProfile = vUseProfile

        Dim vLeftTrimOffset As Double
        Try
            vLeftTrimOffset = oParamsDouble.Value("LeftTrimPoint")
        Catch
            vLeftTrimOffset = LeftTrimOffsetDefault
        End Try
        Dim dLeftTrimOffset As Double
        dLeftTrimOffset = vLeftTrimOffset

        Dim vLeftSampleOffset As Double
        Try
            vLeftSampleOffset = oParamsDouble.Value("LeftSamplePoint")
        Catch
            vLeftSampleOffset = LeftSampleOffsetDefault
        End Try
        Dim dLeftSampleOffset As Double
        dLeftSampleOffset = vLeftSampleOffset

        Dim vCrownOffset As Double
        Dim dCrownOffset As Double
        Try
            vCrownOffset = oParamsDouble.Value("CrownPoint")
        Catch
            vCrownOffset = CrownOffsetDefault
        End Try
        dCrownOffset = vCrownOffset

        Dim vRightSampleOffset As Double
        Dim dRightSampleOffset As Double
        Try
            vRightSampleOffset = oParamsDouble.Value("RightSamplePoint")
        Catch
            vRightSampleOffset = RightSampleOffsetDefault
        End Try
        dRightSampleOffset = vRightSampleOffset

        Dim vRightTrimOffset As Double
        Dim dRightTrimOffset As Double
        Try
            vRightTrimOffset = oParamsDouble.Value("RightTrimPoint")
        Catch
            vRightTrimOffset = RightTrimOffsetDefault
        End Try
        dRightTrimOffset = vRightTrimOffset

        Dim vSlopeTolerance As Double
        Dim dSlopeTolerance As Double
        Try
            vSlopeTolerance = oParamsDouble.Value("SlopeTolerance")
        Catch
            vSlopeTolerance = SlopeToleranceDefault
        End Try
        dSlopeTolerance = vSlopeTolerance
        If (dSlopeTolerance < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Slope Tolerance", "OverlayMillAndLevel2")
            dSlopeTolerance = SlopeToleranceDefault
        End If

        ' dSlopeTolerance = dSlopeTolerance / 100 (don't need this! Defaults are already as fractions not %s)

        Dim vMinimumClearance As Double
        Dim dMinimumClearance As Double
        Try
            vMinimumClearance = oParamsDouble.Value("MinimumClearance")
        Catch
            vMinimumClearance = MinimumClearanceDefault
        End Try
        dMinimumClearance = vMinimumClearance

        Dim vOverlayDepth As Double
        Dim dOverlayDepth As Double
        Try
            vOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            vOverlayDepth = OverlayDepthDefault
        End Try
        dOverlayDepth = vOverlayDepth

        If (dOverlayDepth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Overlay Depth", "OverlayMillAndLevel2")
            dOverlayDepth = OverlayDepthDefault
        End If

        Dim vLeftOverlaySlopeOptions As Long
        Try
            vLeftOverlaySlopeOptions = oParamsLong.Value("LeftOverlaySlopeOptions")
        Catch
            vLeftOverlaySlopeOptions = LeftOverlaySlopeOptionsDefault
        End Try

        Dim vLeftDefaultSlope As Double
        Try
            vLeftDefaultSlope = oParamsDouble.Value("LeftDefaultSlope")
        Catch
            vLeftDefaultSlope = LeftDefaultSlope
        End Try

        Dim vRightOverlaySlopeOptions As Long
        Try
            vRightOverlaySlopeOptions = oParamsLong.Value("RightOverlaySlopeOptions")
        Catch
            vRightOverlaySlopeOptions = RightOverlaySlopeOptionsDefault
        End Try

        Dim vRightDefaultSlope As Double
        Try
            vRightDefaultSlope = oParamsDouble.Value("RightDefaultSlope")
        Catch
            vRightDefaultSlope = RightDefaultSlope
        End Try

        'On Error GoTo ErrorHandler

        Dim bLeftOverlaySE As Boolean
        Dim bLeftOverlayMatch As Boolean
        Dim dLeftOverlaySlope As Double
        bLeftOverlaySE = False
        bLeftOverlayMatch = False

        Dim bRightOverlaySE As Boolean
        Dim bRightOverlayMatch As Boolean
        Dim dRightOverlaySlope As Double
        bRightOverlaySE = False
        bRightOverlayMatch = False

        '----------------------------------------------------------------------------
        'compute the LeftOverlaySlope and RightOverlaySlope
        dLeftOverlaySlope = vLeftDefaultSlope
        If vLeftOverlaySlopeOptions = 2 Then
            bLeftOverlaySE = True
        ElseIf vLeftOverlaySlopeOptions = 1 Then
            bLeftOverlayMatch = True
        End If

        dRightOverlaySlope = vRightDefaultSlope
        If vRightOverlaySlopeOptions = 2 Then
            bRightOverlaySE = True
        ElseIf vRightOverlaySlopeOptions = 1 Then
            bRightOverlayMatch = True
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert %Slope to tangent value
            dSlopeTolerance = dSlopeTolerance / 100
            dLeftOverlaySlope = dLeftOverlaySlope / 100
            dRightOverlaySlope = dRightOverlaySlope / 100
        End If

        '----------------------------------------------------------------------------
        ' Point's horizontal offset and vertical elevation from the subassembly original
        ' P1 - P8
        Dim dHorzArray(0 To 8) As Double
        Dim dVertArray(0 To 8) As Double

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes


        '----------------------------------------------------------------------------
        'detemine codes for L5, L6 based on the value of dMinimumClearance
        Dim sLevelOrMill As String
        If (dMinimumClearance > 0) Then
            sLevelOrMill = "Level"
        Else
            sLevelOrMill = "Mill"
        End If

        'define codes for points and links
        Dim sPointCodesArray(0 To 4) As String
        Dim sLinkCodesArray(0 To 3, 0 To 1) As String
        Dim sShapeCodesArray(0 To 2) As String

        FillCodesFromTable(sPointCodesArray, sLinkCodesArray, sLevelOrMill, sShapeCodesArray)

        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point
        Dim oPoint5 As Point
        Dim oPoint6 As Point
        'Dim oPoint7 As Point
        'Dim oPoint8 As Point

        Dim oLink1 As Link
        Dim oLink2 As Link
        Dim oLink3 As Link
        Dim oLink4 As Link
        Dim oLink5 As Link
        Dim oLink6 As Link
        'Dim oLink7 As Link
        'Dim oLink8 As Link
        'Dim oLink9 As Link
        'Dim oLink10 As Link
        'Dim oLink11 As Link

        Dim oLinkPointArray(1) As Point
        Dim oShapeLinkArray(5) As Link

        '----------------------------------------------------------------------------
        'some dynamic array
        Dim oPointArray() As Point 'store all point
        Dim oLinkArray() As Link 'store all link
        Dim dDynamicPointHorzArray() As Double
        Dim dDynamicPointVertArray() As Double
        Dim iIndex As Integer 'count the number of SampleSectionLink on given surface
        iIndex = 0

        Dim dLeftDesignSlope As Double
        Dim dRightDesignSlope As Double
        '---------------------------------------------------------
        'In layout mode, don't compute dLeftDesignSlope and dRightDesignSlope
        If (corridorState.Mode = CorridorMode.Layout) Then

            'in layout model,using default leftdesignslope and rightdesignslope
            dLeftDesignSlope = vLeftDefaultSlope
            dRightDesignSlope = vRightDefaultSlope

            dHorzArray(1) = 0.0#
            dHorzArray(4) = 0.0#

            dHorzArray(2) = dLeftTrimOffset - dCrownOffset
            dHorzArray(5) = dHorzArray(2)
            dHorzArray(7) = dHorzArray(2)

            dHorzArray(3) = dRightTrimOffset - dCrownOffset
            dHorzArray(6) = dHorzArray(3)
            dHorzArray(8) = dHorzArray(6)

            dVertArray(1) = 0.0#
            dVertArray(4) = dVertArray(1) - dOverlayDepth

            dVertArray(2) = dVertArray(1) + dLeftDesignSlope * Abs(dHorzArray(2) - dHorzArray(1))
            dVertArray(5) = dVertArray(2) - dOverlayDepth
            dVertArray(7) = dVertArray(5) - dMinimumClearance

            dVertArray(3) = dVertArray(1) + dRightDesignSlope * Abs(dHorzArray(3) - dHorzArray(1))
            dVertArray(6) = dVertArray(3) - dOverlayDepth
            dVertArray(8) = dVertArray(6) - dMinimumClearance

            'reallocate the array for dynamic create points and links
            ReDim oPointArray(0 To 4) 'As Point
            ReDim oLinkArray(0 To 4) 'As Link
            ReDim dDynamicPointHorzArray(0 To 1) 'As Double
            ReDim dDynamicPointVertArray(0 To 1) 'As Double

            dDynamicPointHorzArray(0) = dHorzArray(7)
            dDynamicPointVertArray(0) = dVertArray(7)
            dDynamicPointHorzArray(1) = dHorzArray(8)
            dDynamicPointVertArray(1) = dVertArray(8)

            'in layout model, the number of point on Sample link is 2
            iIndex = 2
        Else
            ' Get alignment we're currently working from
            Dim oAlignmentId As ObjectId
            Dim oAlignment As Alignment = Nothing

            '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$
            Dim oOrigin As New PointInMem
            Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)
            '----------------------------------------------------------------------------
            ' adjust offset to main baseline if it is in fixed offset baseline
            vLeftTrimOffset = Utilities.AdjustOffset(corridorState, CDbl(vLeftTrimOffset))
            vLeftSampleOffset = Utilities.AdjustOffset(corridorState, CDbl(vLeftSampleOffset))
            vCrownOffset = Utilities.AdjustOffset(corridorState, CDbl(vCrownOffset))
            vRightSampleOffset = Utilities.AdjustOffset(corridorState, CDbl(vRightSampleOffset))
            vRightTrimOffset = Utilities.AdjustOffset(corridorState, CDbl(vRightTrimOffset))
            dLeftTrimOffset = vLeftTrimOffset
            dLeftSampleOffset = vLeftSampleOffset
            dCrownOffset = vCrownOffset
            dRightSampleOffset = vRightSampleOffset
            dRightTrimOffset = vRightTrimOffset
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            'On Error Resume Next
            ' Get surface we'll be Mill or Level with
            Dim oSurfaceId As ObjectId
            Try
                oSurfaceId = oParamsSurface.Value("TargetDTM")
            Catch
                '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetDTM", "OverlayMillAndLevel2")
                Exit Sub
            End Try

            ' Get Left Trim alignment and calculate dLeftTrimOffset
            Dim oLeftTrimOffsetTarget As WidthOffsetTarget = Nothing
            Try
                oLeftTrimOffsetTarget = oParamsOffsetTarget.Value("TargetHA_LeftTrim")
            Catch
            End Try
            If Not oLeftTrimOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftTrimOffsetTarget, dLeftTrimOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_LeftTrim", "OverlayWidenWithSuper2")
                    dLeftTrimOffset = vLeftTrimOffset
                End If
            End If


            ' Get Left Sample alignment and calculate dLeftSampleOffset
            Dim oLeftSampleOffsetTarget As WidthOffsetTarget = Nothing
            Try
                oLeftSampleOffsetTarget = oParamsOffsetTarget.Value("TargetHA_LeftSample")
            Catch
            End Try
            If Not oLeftSampleOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftSampleOffsetTarget, dLeftSampleOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_LeftSample", "OverlayWidenWithSuper2")
                    dLeftSampleOffset = vLeftSampleOffset
                End If
            End If


            ' Get Right Trim alignment and calculate dRightTrimOffset
            Dim oRightTrimOffsetTarget As WidthOffsetTarget = Nothing
            Try
                oRightTrimOffsetTarget = oParamsOffsetTarget.Value("TargetHA_RightTrim")
            Catch
            End Try
            If Not oRightTrimOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightTrimOffsetTarget, dRightTrimOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_RightTrim", "OverlayWidenWithSuper2")
                    dRightTrimOffset = vRightTrimOffset
                End If
            End If


            ' Get Right Sample alignment and calculate dRightSampleOffset
            Dim oRightSampleOffsetTarget As WidthOffsetTarget = Nothing
            Try
                oRightSampleOffsetTarget = oParamsOffsetTarget.Value("TargetHA_RightSample")
            Catch
            End Try
            If Not oRightSampleOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightSampleOffsetTarget, dRightSampleOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_RightSample", "OverlayWidenWithSuper2")
                    dRightSampleOffset = vRightSampleOffset
                End If
            End If

            ' Get Crown alignment and calculate dCrownOffset
            Dim oCrownOffsetTarget As WidthOffsetTarget = Nothing
            Try
                oCrownOffsetTarget = oParamsOffsetTarget.Value("TargetHA_Crown")
            Catch
            End Try
            If Not oCrownOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oCrownOffsetTarget, dCrownOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_Crown", "OverlayWidenWithSuper2")
                    dCrownOffset = vCrownOffset
                End If
            End If
            '----------------------------------------------------------------------------
            ' Check for zero widths
            If (Abs(dOverlayDepth) < 0.01) Then
                Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Overlay Depth", "OverlayMillAndLevel2")

            End If

            If ((dCrownOffset - dLeftTrimOffset) <= 0.0#) Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Left Trim Offset", "OverlayMillAndLevel2")
                Exit Sub
            End If

            If ((dCrownOffset - dLeftSampleOffset) <= 0.0#) Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Left Sample Offset", "OverlayMillAndLevel2")

            End If

            If ((dRightTrimOffset - dCrownOffset) <= 0.0#) Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Right Trim Offset", "OverlayMillAndLevel2")

            End If

            If ((dRightSampleOffset - dCrownOffset) <= 0.0#) Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Right Sample Offset", "OverlayMillAndLevel2")

            End If

            'On Error GoTo ErrorHandler
            '----------------------------------------------------------------------------
            ' Get Elevations for Left Trim, Left Sample, Crown Point, Right Sample, and Right Trim points
            Dim dLeftTrimElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLeftTrimOffset, dLeftTrimElevation)
            dLeftTrimOffset = dLeftTrimOffset - oOrigin.Offset
            dLeftTrimElevation = dLeftTrimElevation - oOrigin.Elevation

            Dim dLeftSampleElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLeftSampleOffset, dLeftSampleElevation)
            dLeftSampleOffset = dLeftSampleOffset - oOrigin.Offset
            dLeftSampleElevation = dLeftSampleElevation - oOrigin.Elevation

            Dim dRightTrimElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRightTrimOffset, dRightTrimElevation)
            dRightTrimOffset = dRightTrimOffset - oOrigin.Offset
            dRightTrimElevation = dRightTrimElevation - oOrigin.Elevation

            Dim dRightSampleElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRightSampleOffset, dRightSampleElevation)
            dRightSampleOffset = dRightSampleOffset - oOrigin.Offset
            dRightSampleElevation = dRightSampleElevation - oOrigin.Elevation

            Dim dCrownElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dCrownOffset, dCrownElevation)
            dCrownOffset = dCrownOffset - oOrigin.Offset
            dCrownElevation = dCrownElevation - oOrigin.Elevation

            'Calculate the Design slope
            Dim dLeftExistSlope As Double
            Dim dRightExistSlope As Double

            dLeftExistSlope = (dLeftSampleElevation - dCrownElevation) / Abs(dCrownOffset - dLeftSampleOffset)
            dRightExistSlope = (dRightSampleElevation - dCrownElevation) / Abs(dCrownOffset - dRightSampleOffset)

            Dim dSuperLeft As Double
            Dim dSuperRight As Double

            'On Error Resume Next
            'Calculate LeftOverlaySlope
            If (bLeftOverlayMatch) Then
                dLeftDesignSlope = dLeftExistSlope
            ElseIf (bLeftOverlaySE) Then
                Try
                    dSuperLeft = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                Catch
                End Try
                dLeftDesignSlope = dSuperLeft
            Else
                dLeftDesignSlope = dLeftOverlaySlope
            End If
            'On Error GoTo ErrorHandler

            If (Abs(dLeftDesignSlope - dLeftExistSlope) > dSlopeTolerance And Not bLeftOverlayMatch) Then
                If (dLeftExistSlope < dLeftDesignSlope) Then
                    dLeftDesignSlope = dLeftDesignSlope - dSlopeTolerance
                Else
                    dLeftDesignSlope = dLeftDesignSlope + dSlopeTolerance
                End If
            End If

            'On Error Resume Next
            '----------------------------------------------------------------------------
            'Calculate RightOverlaySlope
            If (bRightOverlayMatch) Then
                dRightDesignSlope = dRightExistSlope
            ElseIf (bRightOverlaySE) Then
                Try
                    dSuperRight = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                Catch
                End Try
                dRightDesignSlope = dSuperRight
            Else
                dRightDesignSlope = dRightOverlaySlope
            End If
            'On Error GoTo ErrorHandler

            If (Abs(dRightDesignSlope - dRightExistSlope) > dSlopeTolerance And Not bRightOverlayMatch) Then
                If (dRightExistSlope < dRightDesignSlope) Then
                    dRightDesignSlope = dRightDesignSlope - dSlopeTolerance
                Else
                    dRightDesignSlope = dRightDesignSlope + dSlopeTolerance
                End If
            End If

            '----------------------------------------------------------------------------
            'Calculate initial position of overlay surface points (p1 - p8)
            Dim oProfileId As ObjectId
            Dim oProfile As Profile = Nothing
            Dim dProfileElev As Double

            dHorzArray(1) = dCrownOffset
            dHorzArray(4) = dHorzArray(1)

            dHorzArray(2) = dLeftTrimOffset
            dHorzArray(5) = dHorzArray(2)
            dHorzArray(7) = dHorzArray(2)

            dHorzArray(3) = dRightTrimOffset
            dHorzArray(6) = dHorzArray(3)
            dHorzArray(8) = dHorzArray(3)

            dVertArray(7) = dLeftTrimElevation
            dVertArray(8) = dRightTrimElevation

            '----------------------------------------------------------------------------
            'using dMinimumClearance to calculate elvation for p1, p2, p3, p4, p5, p6, p7, p8
            Dim oCrownPoint As New PointInMem
            oCrownPoint.Offset = dCrownOffset + oOrigin.Offset
            oCrownPoint.Elevation = dCrownElevation + oOrigin.Elevation
            oCrownPoint.Station = corridorState.CurrentStation

            Dim oSampleBeginPoint As New PointInMem
            Dim oSampleEndPoint As New PointInMem

            oSampleBeginPoint.Offset = dHorzArray(7) + oOrigin.Offset
            oSampleBeginPoint.Elevation = dVertArray(7) + oOrigin.Elevation
            oSampleBeginPoint.Station = corridorState.CurrentStation

            oSampleEndPoint.Offset = dHorzArray(8) + oOrigin.Offset
            oSampleEndPoint.Elevation = dVertArray(8) + oOrigin.Elevation
            oSampleEndPoint.Station = corridorState.CurrentStation

            Dim arrLeftSampledSectionLinks As SampledSectionLinkCollection ' AeccSampledSectionLinks
            arrLeftSampledSectionLinks = corridorState.SampleSection(oSurfaceId, oAlignmentId, oCrownPoint, oSampleBeginPoint)
            Dim oLeftSampledSectionLink As SampledSectionLink 'AeccSampledSectionLink

            Dim arrRightSampledSectionLinks As SampledSectionLinkCollection 'AeccSampledSectionLinks
            arrRightSampledSectionLinks = corridorState.SampleSection(oSurfaceId, oAlignmentId, oCrownPoint, oSampleEndPoint)
            Dim oRightSampledSectionLink As SampledSectionLink 'AeccSampledSectionLink

            If (iUseProfile = Utilities.ITrue) Then

                oProfileId = corridorState.CurrentProfileId()
                oProfile = tm.GetObject(oProfileId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)
                '----------------------------------------------------------------------------
                'if UseProfile is true, don't use dMinimumClearance to calculate elvation for p1, p2, p3, p4, p5, p6, p7, p8
                dProfileElev = oProfile.ElevationAt(corridorState.CurrentStation)
                dProfileElev = dProfileElev - oOrigin.Elevation
                dVertArray(1) = dProfileElev
                dVertArray(4) = dVertArray(1) - dOverlayDepth

                dVertArray(2) = dVertArray(1) + Abs(dHorzArray(2) - dHorzArray(1)) * dLeftDesignSlope
                dVertArray(5) = dVertArray(2) - dOverlayDepth

                dVertArray(3) = dVertArray(1) + Abs(dHorzArray(3) - dHorzArray(1)) * dRightDesignSlope
                dVertArray(6) = dVertArray(3) - dOverlayDepth
            Else
                dHorzArray(4) = dCrownOffset
                dVertArray(4) = dCrownElevation

                Dim oPointBegin As New PointInMem
                Dim oPointEnd As New PointInMem

                '----------------------------------------------------------------------------
                'detemine which point is the control point
                'check the left part of crown point
                Dim dCrownOverlayElevetion As Double
                If dMinimumClearance > 0 Then
                    ' Level
                    ' The P4(Crown_Overlay) calculated by control point has the max elevation
                    dCrownOverlayElevetion = Double.MinValue
                    For Each oLeftSampledSectionLink In arrLeftSampledSectionLinks
                        oPointBegin.Offset = oLeftSampledSectionLink.StartPointOffset - oOrigin.Offset
                        oPointBegin.Elevation = oLeftSampledSectionLink.StartPointElevation - oOrigin.Elevation
                        oPointEnd.Offset = oLeftSampledSectionLink.EndPointOffset - oOrigin.Offset
                        oPointEnd.Elevation = oLeftSampledSectionLink.EndPointElevation - oOrigin.Elevation

                        Dim dElevation As Double
                        dElevation = oPointBegin.Elevation - Abs(oPointBegin.Offset - dHorzArray(4)) * dLeftDesignSlope
                        If dElevation > dCrownOverlayElevetion Then
                            dCrownOverlayElevetion = dElevation
                        End If
                    Next
                    If oPointEnd.Elevation - Abs(oPointEnd.Offset - dHorzArray(4)) * dLeftDesignSlope > dCrownOverlayElevetion Then
                        dCrownOverlayElevetion = oPointEnd.Elevation - Abs(oPointEnd.Offset - dHorzArray(4)) * dLeftDesignSlope
                    End If
                    'check the right part of crown point
                    For Each oRightSampledSectionLink In arrRightSampledSectionLinks
                        oPointBegin.Offset = oRightSampledSectionLink.StartPointOffset - oOrigin.Offset
                        oPointBegin.Elevation = oRightSampledSectionLink.StartPointElevation - oOrigin.Elevation
                        oPointEnd.Offset = oRightSampledSectionLink.EndPointOffset - oOrigin.Offset
                        oPointEnd.Elevation = oRightSampledSectionLink.EndPointElevation - oOrigin.Elevation

                        Dim dElevation As Double
                        dElevation = oPointBegin.Elevation - Abs(oPointBegin.Offset - dHorzArray(4)) * dRightDesignSlope
                        If dElevation > dCrownOverlayElevetion Then
                            dCrownOverlayElevetion = dElevation
                        End If
                    Next
                    If oPointEnd.Elevation - Abs(oPointEnd.Offset - dHorzArray(4)) * dRightDesignSlope > dCrownOverlayElevetion Then
                        dCrownOverlayElevetion = oPointEnd.Elevation - Abs(oPointEnd.Offset - dHorzArray(4)) * dRightDesignSlope
                    End If
                Else
                    'Mill
                    ' The The P4(Crown_Overlay) calculated by control point has the min elevation
                    dCrownOverlayElevetion = Double.MaxValue
                    For Each oLeftSampledSectionLink In arrLeftSampledSectionLinks
                        oPointBegin.Offset = oLeftSampledSectionLink.StartPointOffset - oOrigin.Offset
                        oPointBegin.Elevation = oLeftSampledSectionLink.StartPointElevation - oOrigin.Elevation
                        oPointEnd.Offset = oLeftSampledSectionLink.EndPointOffset - oOrigin.Offset
                        oPointEnd.Elevation = oLeftSampledSectionLink.EndPointElevation - oOrigin.Elevation

                        Dim dElevation As Double
                        dElevation = oPointBegin.Elevation - Abs(oPointBegin.Offset - dHorzArray(4)) * dLeftDesignSlope
                        If dElevation < dCrownOverlayElevetion Then
                            dCrownOverlayElevetion = dElevation
                        End If
                    Next
                    If oPointEnd.Elevation - Abs(oPointEnd.Offset - dHorzArray(4)) * dLeftDesignSlope < dCrownOverlayElevetion Then
                        dCrownOverlayElevetion = oPointEnd.Elevation - Abs(oPointEnd.Offset - dHorzArray(4)) * dLeftDesignSlope
                    End If
                    'check the right part of crown point
                    For Each oRightSampledSectionLink In arrRightSampledSectionLinks
                        oPointBegin.Offset = oRightSampledSectionLink.StartPointOffset - oOrigin.Offset
                        oPointBegin.Elevation = oRightSampledSectionLink.StartPointElevation - oOrigin.Elevation
                        oPointEnd.Offset = oRightSampledSectionLink.EndPointOffset - oOrigin.Offset
                        oPointEnd.Elevation = oRightSampledSectionLink.EndPointElevation - oOrigin.Elevation

                        Dim dElevation As Double
                        dElevation = oPointBegin.Elevation - Abs(oPointBegin.Offset - dHorzArray(4)) * dRightDesignSlope
                        If dElevation < dCrownOverlayElevetion Then
                            dCrownOverlayElevetion = dElevation
                        End If
                    Next
                    If oPointEnd.Elevation - Abs(oPointEnd.Offset - dHorzArray(4)) * dRightDesignSlope < dCrownOverlayElevetion Then
                        dCrownOverlayElevetion = oPointEnd.Elevation - Abs(oPointEnd.Offset - dHorzArray(4)) * dRightDesignSlope
                    End If
                End If


                '----------------------------------------------------------------------------
                dVertArray(4) = dCrownOverlayElevetion + dMinimumClearance
                dVertArray(5) = dVertArray(4) + Abs(dHorzArray(4) - dHorzArray(5)) * dLeftDesignSlope
                dVertArray(6) = dVertArray(4) + Abs(dHorzArray(4) - dHorzArray(6)) * dRightDesignSlope

                dVertArray(1) = dVertArray(4) + dOverlayDepth
                dVertArray(2) = dVertArray(5) + dOverlayDepth
                dVertArray(3) = dVertArray(6) + dOverlayDepth

            End If 'iUseProfile
            Dim arrSampledSectionLinks As SampledSectionLinkCollection
            Dim oSampledSectionLink As SampledSectionLink
            arrSampledSectionLinks = corridorState.SampleSection(oSurfaceId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)

            Dim iNumLinksOnSurface As Integer
            iNumLinksOnSurface = 0
            For Each oSampledSectionLink In arrSampledSectionLinks
                iNumLinksOnSurface = iNumLinksOnSurface + 1
            Next

            ReDim oPointArray(0 To iNumLinksOnSurface + 3) ' As IAeccCorridorPoint
            ReDim oLinkArray(0 To iNumLinksOnSurface + 3) ' As IAeccCorridorLink

            ReDim dDynamicPointHorzArray(0 To iNumLinksOnSurface) 'As Double
            ReDim dDynamicPointVertArray(0 To iNumLinksOnSurface) 'As Double

            dDynamicPointHorzArray(0) = dHorzArray(7)
            dDynamicPointVertArray(0) = dVertArray(7)
            iIndex = 1
            'stroe all points of links on sample section to oDynamicPointArray
            For Each oSampledSectionLink In arrSampledSectionLinks
                dDynamicPointHorzArray(iIndex) = oSampledSectionLink.EndPointOffset - oOrigin.Offset
                dDynamicPointVertArray(iIndex) = oSampledSectionLink.EndPointElevation - oOrigin.Elevation
                iIndex = iIndex + 1
            Next
        End If 'oRwyState.Mode = aeccCorridorModeLayout

        'Add output parameter
        Dim oParamDouble As ParamDouble
        ' Try
        oParamDouble = oParamsDouble.Add("Left Overlay Slope", dLeftDesignSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "5580"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If
        oParamDouble = oParamsDouble.Add("Right Overlay Slope", dRightDesignSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "5581"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If


        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), sPointCodesArray(1))
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), sPointCodesArray(2))
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), sPointCodesArray(2))
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), sPointCodesArray(3))
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), sPointCodesArray(4))
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), sPointCodesArray(4))

        '----------------------------------------------------------------------------

        Dim iLoop As Integer
        For iLoop = 0 To iIndex - 1
            oPointArray(iLoop) = corridorPoints.Add(dDynamicPointHorzArray(iLoop), dDynamicPointVertArray(iLoop), "")
        Next

        oPointArray(iIndex) = oPoint6
        oPointArray(iIndex + 1) = oPoint4
        oPointArray(iIndex + 2) = oPoint5

        '----------------------------------------------------------------------------
        'add shape S1
        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint1
        oLink1 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            Try
                oLink1.Codes.TryAdd(sLinkCodesArray(1, 0))
            Catch
            End Try
            Try
                oLink1.Codes.TryAdd(sLinkCodesArray(1, 1))
            Catch
            End Try
        End If

        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint3
        oLink2 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            Try
                oLink2.Codes.TryAdd(sLinkCodesArray(1, 0))
            Catch
            End Try
            Try
                oLink2.Codes.TryAdd(sLinkCodesArray(1, 1))
            Catch
            End Try
        End If

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint6
        oLink6 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            Try
                oLink6.Codes.TryAdd(sLinkCodesArray(2, 0))
            Catch
            End Try
        End If

        oLinkPointArray(0) = oPoint6
        oLinkPointArray(1) = oPoint4
        oLink4 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            Try
                oLink4.Codes.TryAdd(sLinkCodesArray(2, 0))
            Catch
            End Try
        End If

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint5
        oLink3 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            Try
                oLink3.Codes.TryAdd(sLinkCodesArray(2, 0))
            Catch
            End Try
        End If

        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint2
        oLink5 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            Try
                oLink5.Codes.TryAdd(sLinkCodesArray(2, 0))
            Catch
            End Try
        End If

        oShapeLinkArray(0) = oLink1
        oShapeLinkArray(1) = oLink2
        oShapeLinkArray(2) = oLink6
        oShapeLinkArray(3) = oLink4
        oShapeLinkArray(4) = oLink3
        oShapeLinkArray(5) = oLink5
        corridorShapes.Add(oShapeLinkArray, sShapeCodesArray(1))

        Dim pointArray(0 To iIndex - 1) As Point
        For iLoop = 0 To iIndex - 1
            pointArray(iLoop) = oPointArray(iLoop)
        Next

        'Add L7
        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = pointArray(0)
        Dim l7 = oCorridorLinks.Add(oLinkPointArray, "")
        If Not (oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset) Then
            If ((corridorState.Mode = CorridorMode.Layout) And (iUseProfile = Utilities.ITrue)) Then
                l7.Codes.TryAdd(Codes.Level.Code)
                l7.Codes.TryAdd(Codes.Mill.Code)
            Else
                Try
                    Dim millLevelCode As String
                    If oLinkPointArray(0).Elevation > oLinkPointArray(1).Elevation Then
                        millLevelCode = Codes.Level.Code
                    Else
                        millLevelCode = Codes.Mill.Code
                    End If
                    l7.Codes.TryAdd(millLevelCode)
                Catch
                End Try
            End If
        End If

        'Add L8
        oLinkPointArray(0) = pointArray(iIndex - 1)
        oLinkPointArray(1) = oPoint6
        Dim l8 = oCorridorLinks.Add(oLinkPointArray, "")
        If Not (oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset) Then
            If ((corridorState.Mode = CorridorMode.Layout) And (iUseProfile = Utilities.ITrue)) Then
                l8.Codes.TryAdd(Codes.Level.Code)
                l8.Codes.TryAdd(Codes.Mill.Code)
            Else
                Try
                    Dim millLevelCode As String
                    If oLinkPointArray(0).Elevation > oLinkPointArray(1).Elevation Then
                        millLevelCode = Codes.Mill.Code
                    Else
                        millLevelCode = Codes.Level.Code
                    End If
                    l8.Codes.TryAdd(millLevelCode)
                Catch
                End Try
            End If
        End If

        '----------------------------------------------------------------------------
        'Add Mill and Level shape
        If ((corridorState.Mode = CorridorMode.Layout) And (iUseProfile = Utilities.ITrue)) Then
            CreateMillLevelShape(pointArray, oPoint5, oPoint4, oPoint6, oLink3, oLink4, corridorPoints, oCorridorLinks, corridorShapes, True)
        Else
            CreateMillLevelShape(pointArray, oPoint5, oPoint4, oPoint6, oLink3, oLink4, corridorPoints, oCorridorLinks, corridorShapes, False)
        End If

        'to indicate that this SA is using SE but doesn't support AOR calculation
        Utilities.SetSEAORUnsupportedTag(corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("UseProfile", iUseProfile)
        oParamsDouble.Add("LeftTrimPoint", dLeftTrimOffset) ' Not "vLeftTrimOffset"
        oParamsDouble.Add("LeftSamplePoint", dLeftSampleOffset) ' Not "vLeftSampleOffset"
        oParamsDouble.Add("CrownPoint", dCrownOffset) ' Not "vCrownOffset"
        oParamsDouble.Add("RightSamplePoint", dRightSampleOffset) ' Not "vRightSampleOffset"
        oParamsDouble.Add("RightTrimPoint", dRightTrimOffset) ' Not "vRightTrimOffset"
        oParamsDouble.Add("SlopeTolerance", dSlopeTolerance)
        oParamsDouble.Add("MinimumClearance", dMinimumClearance)
        oParamsDouble.Add("OverlayDepth", dOverlayDepth)
        oParamsLong.Add("LeftOverlaySlopeOptions", vLeftOverlaySlopeOptions)
        oParamsDouble.Add("LeftDefaultSlope", vLeftDefaultSlope)
        oParamsLong.Add("RightOverlaySlopeOptions", vRightOverlaySlopeOptions)
        oParamsDouble.Add("RightDefaultSlope", vRightDefaultSlope)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodesArray() As String, ByVal sLinkCodesArray(,) As String, ByVal sLevelOrMill As String, ByVal sShapeCodesArray() As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

        '#####$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$
        sPointCodesArray(1) = Codes.Crown.Code
        sPointCodesArray(2) = Codes.EOV.Code
        sPointCodesArray(3) = Codes.CrownOverlay.Code
        sPointCodesArray(4) = Codes.EOVOverlay.Code

        sLinkCodesArray(1, 0) = Codes.Top.Code
        sLinkCodesArray(1, 1) = Codes.Pave.Code
        sLinkCodesArray(2, 0) = Codes.Overlay.Code

        If (sLevelOrMill = "Level") Then
            sLinkCodesArray(3, 0) = Codes.Level.Code
        Else
            sLinkCodesArray(3, 0) = Codes.Mill.Code
        End If

        sShapeCodesArray(1) = Codes.Overlay.Code
        If (sLevelOrMill = "Level") Then
            sShapeCodesArray(2) = Codes.Level.Code
        Else
            sShapeCodesArray(2) = Codes.Mill.Code
        End If
        'Exit Sub

    End Sub

    Private Enum Position
        Above
        Below
        CrossL3
        CrossL4
    End Enum

    Private Function LinkPositionToL3L4(ByVal pt1OnLink As Point, ByVal pt2OnLink As Point, ByRef l3 As Link, ByRef l4 As Link, ByRef xCrossPoint As Double, ByRef yCrossPoint As Double) As Position

        Dim tanLink = (pt2OnLink.Elevation - pt1OnLink.Elevation) / (pt2OnLink.Offset - pt1OnLink.Offset)
        Dim tanL3 = (l3.Points(0).Elevation - l3.Points(1).Elevation) / (l3.Points(0).Offset - l3.Points(1).Offset)
        Dim tanL4 = (l4.Points(0).Elevation - l4.Points(1).Elevation) / (l4.Points(0).Offset - l4.Points(1).Offset)

        If (pt2OnLink.Offset <= l3.Points(0).Offset) Then
            'Only Check with l3
            Dim isPt1BelowL3 = isPointBelowL3(pt1OnLink.Offset, pt1OnLink.Elevation, l3)
            Dim isPt2BelowL3 = isPointBelowL3(pt2OnLink.Offset, pt2OnLink.Elevation, l3)

            If (isPt1BelowL3 = isPt2BelowL3) Then
                If (isPt1BelowL3 = True) Then
                    Return Position.Below
                Else
                    Return Position.Above
                End If
            Else
                'compute cross point
                'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l3.Points(1).Elevation + (xCrossPoint - l3.Points(1).Offset) * tanL3
                xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l3.Points(1).Elevation + l3.Points(1).Offset * tanL3) / (tanL3 - tanLink)
                yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
                Return Position.CrossL3
            End If
        End If

        If (pt1OnLink.Offset >= l3.Points(0).Offset) Then
            'Only Check with l4
            Dim isPt1BelowL4 = isPointBelowL4(pt1OnLink.Offset, pt1OnLink.Elevation, l4)
            Dim isPt2BelowL4 = isPointBelowL4(pt2OnLink.Offset, pt2OnLink.Elevation, l4)

            If (isPt1BelowL4 = isPt2BelowL4) Then
                If (isPt1BelowL4 = True) Then
                    Return Position.Below
                Else
                    Return Position.Above
                End If
            Else
                'compute cross point
                'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l4.Points(1).Elevation + (xCrossPoint - l4.Points(1).Offset) * tanL4
                xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l4.Points(1).Elevation + l4.Points(1).Offset * tanL4) / (tanL4 - tanLink)
                yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
                Return Position.CrossL4
            End If
        End If

        '----------------------------------------------------------------------------------------------
        'check with l3 and l4
        Dim yOnLinkAtl3End = pt1OnLink.Elevation + (l3.Points(0).Offset - pt1OnLink.Offset) * tanLink
        'check pt1 and (l3.Points(0).Offset, yOnLinkAtl3End) with l3
        Dim isPt1OnLinkBelowL3 = isPointBelowL3(pt1OnLink.Offset, pt1OnLink.Elevation, l3)
        Dim isPtOnLinkBelowl3 = isPointBelowL3(l3.Points(0).Offset, yOnLinkAtl3End, l3)
        If (isPt1OnLinkBelowL3 = isPtOnLinkBelowl3) Then
            'check (l3.Points(0).Offset, yOnLinkAtl3End) and pt2 with l4
            Dim isPt2OnLinkBelowL4 = isPointBelowL4(pt2OnLink.Offset, pt2OnLink.Elevation, l4)
            Dim isPtOnLinkBelowL4 = isPointBelowL4(l3.Points(0).Offset, yOnLinkAtl3End, l4)

            If (isPtOnLinkBelowL4 = isPt2OnLinkBelowL4) Then
                If (isPtOnLinkBelowL4 = True) Then
                    Return Position.Below
                Else
                    Return Position.Above
                End If
            Else
                'compute cross point
                'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l4.Points(1).Elevation + (xCrossPoint - l4.Points(1).Offset) * tanL4
                xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l4.Points(1).Elevation + l4.Points(1).Offset * tanL4) / (tanL4 - tanLink)
                yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
                Return Position.CrossL4
            End If
        Else
            'compute cross point
            'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l3.Points(1).Elevation + (xCrossPoint - l3.Points(1).Offset) * tanL3
            xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l3.Points(1).Elevation + l3.Points(1).Offset * tanL3) / (tanL3 - tanLink)
            yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
            Return Position.CrossL3
        End If
        '----------------------------------------------------------------------------------------------

    End Function

    Private Function isPointBelowL3(ByVal xPt As Double, ByVal yPt As Double, ByRef l3 As Link) As Boolean
        Dim yOnl3 = l3.Points(1).Elevation + (l3.Points(0).Elevation - l3.Points(1).Elevation) / (l3.Points(0).Offset - l3.Points(1).Offset) * (xPt - l3.Points(1).Offset)

        If yPt > yOnl3 Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Function isPointBelowL4(ByVal xPt As Double, ByVal yPt As Double, ByRef l4 As Link) As Boolean
        Dim yOnl4 = l4.Points(1).Elevation + (l4.Points(0).Elevation - l4.Points(1).Elevation) / (l4.Points(0).Offset - l4.Points(1).Offset) * (xPt - l4.Points(1).Offset)

        If yPt > yOnl4 Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Sub CreateMillLevelShape(ByRef pointList As List(Of Point), ByRef corridorLinks As LinkCollection, ByRef corridorShapes As ShapeCollection, code As String, isLayoutModeAndUseProfile As Boolean)
        Dim links(0 To pointList.Count - 1) As Link
        Dim index = 0
        Dim pointsOfLink(1) As Point

        While (index < pointList.Count - 1)
            pointsOfLink(0) = pointList(index)
            pointsOfLink(1) = pointList(index + 1)
            links(index) = corridorLinks.Add(pointsOfLink, "")
            index = index + 1
        End While

        pointsOfLink(0) = pointList(index)
        pointsOfLink(1) = pointList(0)
        links(index) = corridorLinks.Add(pointsOfLink, "")

        Dim millLevelShape As Autodesk.Civil.DatabaseServices.Shape = corridorShapes.Add(links, "")
        If (isLayoutModeAndUseProfile) Then
            millLevelShape.Codes.TryAdd(Codes.Mill.Code)
            millLevelShape.Codes.TryAdd(Codes.Level.Code)
        Else
            millLevelShape.Codes.TryAdd(code)
        End If
    End Sub

    Private Sub CreateMillLevelShape(ByRef pointArray() As Point, ByRef p5 As Point, ByRef p4 As Point, ByRef p6 As Point, ByRef l3 As Link, ByRef l4 As Link, ByRef corridorPoints As PointCollection, ByRef corridorLinks As LinkCollection, ByRef corridorShapes As ShapeCollection, isLayoutModeAndUseProfile As Boolean)
        Dim pointList = New List(Of Point)
        Dim p5Temp = p5
        Dim p4Temp = p4
        Dim p6Temp = p6

        Dim index = 0
        Dim isMill = True
        Dim isMillLevelHasBeenDecided = False
        Dim p5TempFlag = True 'Use to track whether we should include p5 into the point loop
        While index < pointArray.Length
            Dim xCrossPoint As Double
            Dim yCrossPoint As Double
            Dim pos As Position

            If (index < pointArray.Length - 1) Then
                pos = LinkPositionToL3L4(pointArray(index), pointArray(index + 1), l3, l4, xCrossPoint, yCrossPoint)
            Else
                'We find final point loop to create a shape
                pointList.Add(pointArray(index))
                pointList.Add(p6Temp)
                pointList.Add(p4Temp)
                If (p5TempFlag = True) Then
                    pointList.Add(p5Temp)
                    p5TempFlag = False
                End If
                If (isPointBelowL4(pointArray(index).Offset, pointArray(index).Elevation, l4) = True) Then
                    CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                Else
                    CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                End If
            End If

            If (index = pointArray.Length - 2 And (pos = Position.Above Or pos = Position.Below)) Then
                'We find final point loop to create a shape
                pointList.Add(pointArray(index))
                pointList.Add(pointArray(index + 1))
                pointList.Add(p6Temp)
                pointList.Add(p4Temp)
                If (p5TempFlag = True) Then
                    pointList.Add(p5Temp)
                    p5TempFlag = False
                End If

                If (isMillLevelHasBeenDecided = True) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL4(pointArray(index).Offset, pointArray(index).Elevation, l4) = True) Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    End If
                End If
                Exit While
            End If

            If (pos = Position.Above) Then
                If (Not isMillLevelHasBeenDecided) Then
                    isMill = False
                End If
                pointList.Add(pointArray(index))
                index = index + 1
                Continue While
            End If

            If (pos = Position.Below) Then
                If (Not isMillLevelHasBeenDecided) Then
                    isMill = True
                End If
                pointList.Add(pointArray(index))
                index = index + 1
                Continue While
            End If

            If (pos = Position.CrossL3) Then
                'We find a point loop to create a shape
                pointList.Add(pointArray(index))
                Dim newPt = corridorPoints.Add(xCrossPoint, yCrossPoint, "")
                pointList.Add(newPt)
                pointList.Add(p5Temp)

                If (isMillLevelHasBeenDecided) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL3(pointArray(index).Offset, pointArray(index).Elevation, l3) = True) Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    End If
                End If

                p5Temp = newPt
                pointList.clear()
                index = index + 1
                isMillLevelHasBeenDecided = False
                Continue While
            End If

            If (pos = Position.CrossL4) Then
                'We find a point loop to create a shape
                pointList.Add(pointArray(index))
                Dim newPt = corridorPoints.Add(xCrossPoint, yCrossPoint, "")
                pointList.Add(newPt)
                pointList.Add(p4Temp)
                If (p5TempFlag = True) Then
                    pointList.Add(p5Temp)
                    p5TempFlag = False
                End If
                If (isMillLevelHasBeenDecided) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL4(pointArray(index).Offset, pointArray(index).Elevation, l4) = True) Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    End If
                End If

                p4Temp = newPt
                pointList.clear()
                index = index + 1
                isMillLevelHasBeenDecided = False
                Continue While
            End If

        End While
    End Sub

End Class
