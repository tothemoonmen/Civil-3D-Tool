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

Option Explicit On
Option Strict Off





Imports System.Math

Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager

Public Class OverlayMillAndLevel1
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: OverlayMillAndLevel1
    '
    '   Description: The OverlayMillAndLevel1 subassembly is used to add an overlay
    '                layer on an existing uncrowned corridor or ramp, with either a
    '                leveling and milling layer added as required.
    '
    ' Logical Names: Name                    Type           Optional   Default value    Description
    '                ------------------------------------------------------------------------
    '                TargetHA_InsideTrim     Alignment      yes        none             Name of the alignment defining the offset of the inside trim point at each station along the corridor
    '                TargetHA_InsideSample   Alignment      yes        none             Name of the alignment defining the offset of the inside sample point at each station along the corridor
    '                TargetHA_OutsideSample  Alignment      yes        none             Name of the alignment defining the offset of the outside sample point at each station along the corridor
    '                TargetHA_OutsideTrim    Alignment      yes        none             Name of the alignment defining the offset of the outside trim point at each station along the corridor
    '                TargetDTM               Surface        no         none             The existing road surface
    '
    '    Parameters: Name                          Type     Optional   Default Value    Description
    '                -------------------------------------------------------------------------
    '                InsideTrimPoint               double   yes        0.0              Offset of the inside trim point
    '                InsideSamplePoint             double   yes        0.0              Offset of the inside sample point
    '                OutsideTrimPoint              double   yes        0.0              Offset of the outside trim point
    '                OutsideSamplePoint            double   yes        0.0              Offset of the outside sample point
    '                OverlaySlopeOptions           long     no         1                Specifies (a) to match slope from inside samle point to outside sample point or (b) outside lane superelevation slope of the baseline alignment. If thinside points are left of the outside points then left side superelevation specification is used; otherwise right side    Selection list (a) User Defined (b) Match slope (c) Outside  lane superelevation
    '                DefaultSlope                  double   no         -0.02            Specifies user defined slope. Also can be used if match points or superelevation slope isn’t returned appropriate value
    '                SlopeTolerance                double   yes        0.005            The value that the Overlay Slope is allowed vary from its design value
    '                UseProfile                    boolean  yes        false            True to hold the top of overlay at the inside trim point to the corridor profile elevation
    '                MinimumClearance              double   yes        0.3              The minimum vertical clearance between the existing surface and the bottom of the overlay layer
    '                OverlayDepth                  double   yes        0.3              The thickness of the overlay layer
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const UseProfile = Utilities.IFalse
    Private Const InsideTrimOffsetDefault = 0.0#
    Private Const InsideSampleOffsetDefault = 0.0#
    Private Const OutsideSampleOffsetDefault = 0.0#
    Private Const OutsideTrimOffsetDefault = 0.0#
    Private Const SlopeToleranceDefault = 0.005
    Private Const MinimumClearanceDefault = 0.3
    Private Const OverlayDepthDefault = 0.3
    Private Const OverlaySlopeOptionsDefault = 1
    Private Const SlopeDefault = -0.02

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler


        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '----------------------------------------------------------------------------
        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "5490"

        oParamLong = oParamsLong.Add("TargetHA_InsideTrim", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5491"

        oParamLong = oParamsLong.Add("TargetHA_InsideSample", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5492"

        oParamLong = oParamsLong.Add("TargetHA_OutsideSample", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5493"

        oParamLong = oParamsLong.Add("TargetHA_OutsideTrim", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5494"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler


        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '----------------------------------------------------------------------------
        ' Add the input parameters we use in this script
        oParamsLong.Add("UseProfile", UseProfile)
        oParamsDouble.Add("InsideTrimPoint", InsideTrimOffsetDefault)
        oParamsDouble.Add("InsideSamplePoint", InsideSampleOffsetDefault)
        oParamsDouble.Add("OutsideSamplePoint", OutsideSampleOffsetDefault)
        oParamsDouble.Add("OutsideTrimPoint", OutsideTrimOffsetDefault)
        oParamsDouble.Add("SlopeTolerance", SlopeToleranceDefault)
        oParamsDouble.Add("MinimumClearance", MinimumClearanceDefault)
        oParamsDouble.Add("OverlayDepth", OverlayDepthDefault)
        oParamsLong.Add("OverlaySlopeOptions", OverlaySlopeOptionsDefault)
        oParamsDouble.Add("DefaultSlope", SlopeDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ''*********************************************************
        'On Error GoTo ErrorHandler


        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '----------------------------------------------------------------------------
        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Slope", SlopeDefault)
        oParam.DisplayName = "5480"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the OverlayMillAndLevel1
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '----------------------------------------------------------------------------
        'now fetch a few parameters we're interested in
        '*********************************************************
        'On Error Resume Next

        '----------------------------------------------------------------------------
        ' OverlayMillAndLevel1 dimensions
        Dim vUseProfile As Long
        Try
            vUseProfile = oParamsLong.Value("UseProfile")
        Catch
            vUseProfile = UseProfile
        End Try


        Dim vInsideTrimPoint As Double
        Dim dInsideTrimOffset As Double
        Try
            vInsideTrimPoint = oParamsDouble.Value("InsideTrimPoint")
        Catch
            vInsideTrimPoint = InsideTrimOffsetDefault
        End Try

        dInsideTrimOffset = vInsideTrimPoint

        Dim vInsideSamplePoint As Double
        Dim dInsideSampleOffset As Double
        Try
            vInsideSamplePoint = oParamsDouble.Value("InsideSamplePoint")
        Catch
            vInsideSamplePoint = InsideSampleOffsetDefault
        End Try

        dInsideSampleOffset = vInsideSamplePoint

        Dim vOutsideTrimPoint As Double
        Dim dOutsideTrimOffset As Double
        Try
            vOutsideTrimPoint = oParamsDouble.Value("OutsideTrimPoint")
        Catch
            vOutsideTrimPoint = OutsideTrimOffsetDefault
        End Try

        dOutsideTrimOffset = vOutsideTrimPoint

        Dim vOutsideSamplePoint As Double
        Dim dOutsideSampleOffset As Double
        Try
            vOutsideSamplePoint = oParamsDouble.Value("OutsideSamplePoint")
        Catch
            vOutsideSamplePoint = OutsideSampleOffsetDefault
        End Try

        dOutsideSampleOffset = vOutsideSamplePoint

        Dim vSlopeTolerance As Double
        Dim dSlopeTolerance As Double
        Try
            vSlopeTolerance = oParamsDouble.Value("SlopeTolerance")
        Catch
            vSlopeTolerance = SlopeToleranceDefault
        End Try


        If (vSlopeTolerance < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Slope Tolerance", "OverlayMillAndLevel1")
            vSlopeTolerance = SlopeToleranceDefault
        End If
        dSlopeTolerance = vSlopeTolerance

        'dSlopeTolerance = dSlopeTolerance / 100 (not needed anymore)

        Dim vMinimumClearance As Double
        Dim dMinimumClearance As Double
        Try
            vMinimumClearance = oParamsDouble.Value("MinimumClearance")
        Catch
            vMinimumClearance = MinimumClearanceDefault
        End Try

        dMinimumClearance = vMinimumClearance
        If (dMinimumClearance = 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "Minimum Clearance", "OverlayMillAndLevel1")
            dMinimumClearance = MinimumClearanceDefault
        End If


        Dim vOverlayDepth As Double
        Dim dOverlayDepth As Double
        Try
            vOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            vOverlayDepth = OverlayDepthDefault
        End Try

        dOverlayDepth = vOverlayDepth

        If (dOverlayDepth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Overlay Depth", "OverlayMillAndLevel1")
            dOverlayDepth = OverlayDepthDefault
        End If

        Dim vOverlaySlopeOptions As Long
        Try
            vOverlaySlopeOptions = oParamsLong.Value("OverlaySlopeOptions")
        Catch
            vOverlaySlopeOptions = OverlaySlopeOptionsDefault
        End Try


        Dim vDefaultSlope As Double
        Try
            vDefaultSlope = oParamsDouble.Value("DefaultSlope")
        Catch
            vDefaultSlope = SlopeDefault
        End Try


        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim bOverlaySE As Boolean
        Dim bOverlayMatch As Boolean
        Dim dOverlaySlope As Double
        bOverlaySE = False
        bOverlayMatch = False

        dOverlaySlope = vDefaultSlope
        If vOverlaySlopeOptions = 2 Then
            bOverlaySE = True
        ElseIf vOverlaySlopeOptions = 1 Then
            bOverlayMatch = True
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
            dOverlaySlope = dOverlaySlope / 100
        End If

        '----------------------------------------------------------------------------
        ' Point's horizontal offset and vertical elevation from the subassembly original
        ' P1 - P6
        Dim dHorzArray(0 To 6) As Double
        Dim dVertArray(0 To 6) As Double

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
        Dim sPointCodesArray(0 To 2) As String
        Dim sLinkCodesArray(0 To 3, 0 To 1) As String
        Dim sShapeCodesArray(0 To 2) As String

        FillCodesFromTable(sPointCodesArray, sLinkCodesArray, sLevelOrMill, sShapeCodesArray)

        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point
        'Dim oPoint5 As Point
        'Dim oPoint6 As Point

        Dim oLink1 As Link
        Dim oLink2 As Link
        Dim oLink3 As Link
        Dim oLink4 As Link
        'Dim oLink5 As Link
        'Dim oLink6 As Link
        'Dim oLink7 As Link
        'Dim oLink8 As Link

        Dim oLinkPointArray(1) As Point
        Dim oShapeLinkArray(3) As Link

        'some dynamic array
        Dim oPointArray() As Point
        Dim oLinkArray() As Link


        Dim dDynamicPointHorzArray() As Double
        Dim dDynamicPointVertArray() As Double


        Dim iIndex As Integer
        iIndex = 0

        Dim dDesignSlope As Double

        '----------------------------------------------------------------------------
        'In layout mode, don't compute dDesignSlope
        If (corridorState.Mode = CorridorMode.Layout) Then
            'in layout model,default dDesignSlope
            dDesignSlope = vDefaultSlope

            dHorzArray(1) = 0
            dVertArray(1) = 0

            dHorzArray(2) = dOutsideTrimOffset - dInsideTrimOffset
            dVertArray(2) = dVertArray(1) + dDesignSlope * Abs(dHorzArray(2) - dHorzArray(1))

            dHorzArray(3) = dHorzArray(1)
            dVertArray(3) = dVertArray(1) - dOverlayDepth

            dHorzArray(4) = dHorzArray(2)
            dVertArray(4) = dVertArray(2) - dOverlayDepth

            dHorzArray(5) = dHorzArray(3)
            dVertArray(5) = dVertArray(3) - dMinimumClearance

            dHorzArray(6) = dHorzArray(4)
            dVertArray(6) = dVertArray(4) - dMinimumClearance

            '----------------------------------------------------------------------------
            'reallocate the array for dynamic create points and links
            ReDim oPointArray(0 To 3)
            ReDim oLinkArray(0 To 3)
            ReDim dDynamicPointHorzArray(0 To 1)
            ReDim dDynamicPointVertArray(0 To 1)

            dDynamicPointHorzArray(0) = dHorzArray(5)
            dDynamicPointVertArray(0) = dVertArray(5)
            dDynamicPointHorzArray(1) = dHorzArray(6)
            dDynamicPointVertArray(1) = dVertArray(6)

            'in layout model, the number of point on Sample link is 2
            iIndex = 2

        Else
            ' Get alignment we're currently working from
            Dim oAlignment As Alignment
            Dim oAlignmentId As ObjectId

            Dim oOrigin As New PointInMem
            Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

            '----------------------------------------------------------------------------
            ' adjust offset to main baseline if it is in fixed offset baseline
            vInsideSamplePoint = Utilities.AdjustOffset(corridorState, vInsideSamplePoint)
            vInsideTrimPoint = Utilities.AdjustOffset(corridorState, vInsideTrimPoint)
            vOutsideSamplePoint = Utilities.AdjustOffset(corridorState, vOutsideSamplePoint)
            vOutsideTrimPoint = Utilities.AdjustOffset(corridorState, vOutsideTrimPoint)
            dInsideSampleOffset = vInsideSamplePoint
            dInsideTrimOffset = vInsideTrimPoint
            dOutsideSampleOffset = vOutsideSamplePoint
            dOutsideTrimOffset = vOutsideTrimPoint
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            '----------------------------------------------------------------------------
            ' Get surface we'll be Mill or Level with
            '*********************************************************
            'On Error Resume Next
            'Dim oSurface As IAeccSurface
            Dim oSurfaceId As ObjectId

            Try
                oSurfaceId = oParamsSurface.Value("TargetDTM")
            Catch
                oSurfaceId = Nothing
            End Try

            If oSurfaceId = Nothing Then
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetDTM", "OverlayMillAndLevel1")
                Exit Sub
            End If

            Dim bLeft As Boolean

            ' Get Inside Trim alignment and calculate dInsideTrimOffset
            'Dim oTargetHA_InsideTrim As IAeccAlignment
            Dim oInsideTrimOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oInsideTrimOffsetTarget = oParamsOffsetTarget.Value("TargetHA_InsideTrim")
            Catch
                oInsideTrimOffsetTarget = Nothing
            End Try

            If Not oInsideTrimOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oInsideTrimOffsetTarget, dInsideTrimOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_InsideTrim", "OverlayMillAndLevel1")
                    dInsideTrimOffset = vInsideTrimPoint
                End If
            End If

            ' Get Inside Sample alignment and calculate dInsideSampleOffset
            'Dim oTargetHA_InsideSample As IAeccAlignment
            Dim oInsideSampleOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oInsideSampleOffsetTarget = oParamsOffsetTarget.Value("TargetHA_InsideSample")
            Catch
                oInsideSampleOffsetTarget = Nothing
            End Try

            If Not oInsideSampleOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oInsideSampleOffsetTarget, dInsideSampleOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_InsideSample", "OverlayMillAndLevel1")
                    dInsideSampleOffset = vInsideSamplePoint
                End If
            End If

            ' Get Outside Trim alignment and calculate dOutsideTrimOffset
            'Dim oTargetHA_OutsideTrim As IAeccAlignment
            Dim oOutsideTrimOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oOutsideTrimOffsetTarget = oParamsOffsetTarget.Value("TargetHA_OutsideTrim")
            Catch
                oOutsideTrimOffsetTarget = Nothing
            End Try

            If Not oOutsideTrimOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oOutsideTrimOffsetTarget, dOutsideTrimOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_OutsideTrim", "OverlayMillAndLevel1")
                    dOutsideTrimOffset = vOutsideTrimPoint
                End If
            End If

            ' Get Outside Sample alignment and calculate dOutsideSampleOffset
            'Dim oTargetHA_OutsideSample As IAeccAlignment
            Dim oOutsideSampleOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oOutsideSampleOffsetTarget = oParamsOffsetTarget.Value("TargetHA_OutsideSample")
            Catch
                oOutsideSampleOffsetTarget = Nothing
            End Try

            If Not oOutsideSampleOffsetTarget Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oOutsideSampleOffsetTarget, dOutsideSampleOffset, dXOnTarget, dYOnTarget) Then
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_OutsideSample", "OverlayMillAndLevel1")
                    dOutsideSampleOffset = vOutsideSamplePoint
                End If
            End If


            Dim dFlip As Double
            If (dInsideSampleOffset > dOutsideSampleOffset) Then
                bLeft = True
                dFlip = -1.0#
            Else
                bLeft = False
                dFlip = 1.0#
            End If

            If (dFlip * (dInsideSampleOffset - dInsideTrimOffset) < 0 Or dFlip * (dOutsideSampleOffset - dInsideSampleOffset) < 0 Or dFlip * (dOutsideTrimOffset - dOutsideSampleOffset) < 0) Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "InsideTrimPoint, InsideSamplePoint, OutsideSamplePoint, OutsideTrimPoint", "OverlayMillAndLevel1")

            End If
            '*********************************************************
            'On Error GoTo ErrorHandler

            '----------------------------------------------------------------------------
            'Get Elevation of InsideTrimPoint, InsideSamplePoint, OutsideTrimPoint, OutsideSamplePoint
            Dim dInsideTrimElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dInsideTrimOffset, dInsideTrimElevation)
            dInsideTrimOffset = dInsideTrimOffset - oOrigin.Offset
            dInsideTrimElevation = dInsideTrimElevation - oOrigin.Elevation

            Dim dInsideSampleElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dInsideSampleOffset, dInsideSampleElevation)
            dInsideSampleOffset = dInsideSampleOffset - oOrigin.Offset
            dInsideSampleElevation = dInsideSampleElevation - oOrigin.Elevation

            Dim dOutsideTrimElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dOutsideTrimOffset, dOutsideTrimElevation)
            dOutsideTrimOffset = dOutsideTrimOffset - oOrigin.Offset
            dOutsideTrimElevation = dOutsideTrimElevation - oOrigin.Elevation

            Dim dOutsideSampleElevation As Double
            Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dOutsideSampleOffset, dOutsideSampleElevation)
            dOutsideSampleOffset = dOutsideSampleOffset - oOrigin.Offset
            dOutsideSampleElevation = dOutsideSampleElevation - oOrigin.Elevation

            '----------------------------------------------------------------------------
            ' Determine the Design slope
            Dim dExistSlope As Double

            If (Abs(dOverlayDepth) < 0.01) Then
                Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Overlay Depth", "OverlayMillAndLevel1")

            End If

            If (Abs(dOutsideSampleOffset - dInsideSampleOffset) < 0.01) Then
                Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "OutsideSamplePointOffset - InsideSamplePoint Offset", "OverlayMillAndLevel1")

            End If

            If (Abs(dOutsideSampleOffset - dInsideSampleOffset) > 0.00001) Then
                dExistSlope = (dOutsideSampleElevation - dInsideSampleElevation) / (dOutsideSampleOffset - dInsideSampleOffset) * dFlip
            End If

            Dim dSuperLeft As Double
            Dim dSuperRight As Double

            '*********************************************************
            'On Error Resume Next
            '----------------------------------------------------------------------------
            'Determine the value of dDesignSlope based on the value Overlay %Slope(val/M/S)
            If (bOverlayMatch) Then  'Overlay %Slope = "M"
                dDesignSlope = dExistSlope
            ElseIf (bOverlaySE) Then 'Overlay %Slope = "S"
                If (bLeft) Then
                    Try
                        dSuperLeft = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                    Catch
                    End Try
                    dDesignSlope = dSuperLeft
                Else
                    Try
                        dSuperRight = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                    Catch
                    End Try
                    dDesignSlope = dSuperRight
                End If
            Else
                dDesignSlope = dOverlaySlope
            End If
            '*********************************************************
            'On Error GoTo ErrorHandler

            If (Abs(dDesignSlope - dExistSlope) > dSlopeTolerance And Not bOverlayMatch) Then
                If (dExistSlope < dDesignSlope) Then
                    dDesignSlope = dDesignSlope - dSlopeTolerance
                Else
                    dDesignSlope = dDesignSlope + dSlopeTolerance
                End If
            End If

            '----------------------------------------------------------------------------
            'Calculate initial position of overlay surface points (p1 - p6)
            Dim oInsideProfile As Profile
            Dim oInsideProfileId As ObjectId

            Dim dInsideProfileElev As Double

            dHorzArray(1) = dInsideTrimOffset
            dHorzArray(2) = dOutsideTrimOffset
            dHorzArray(3) = dHorzArray(1)
            dHorzArray(4) = dHorzArray(2)
            dHorzArray(5) = dInsideTrimOffset
            dHorzArray(6) = dOutsideTrimOffset
            dVertArray(5) = dInsideTrimElevation
            dVertArray(6) = dOutsideTrimElevation

            Dim iNumLinksOnSurface As Integer
            iNumLinksOnSurface = 0

            Dim oSampleBeginPoint As New PointInMem
            Dim oSampleEndPoint As New PointInMem

            oSampleBeginPoint.Offset = dHorzArray(5) + oOrigin.Offset
            oSampleBeginPoint.Elevation = dVertArray(5) + oOrigin.Elevation
            oSampleBeginPoint.Station = corridorState.CurrentStation

            oSampleEndPoint.Offset = dHorzArray(6) + oOrigin.Offset
            oSampleEndPoint.Elevation = dVertArray(6) + oOrigin.Elevation
            oSampleEndPoint.Station = corridorState.CurrentStation

            Dim arrSampledSectionLinks As SampledSectionLinkCollection
            arrSampledSectionLinks = corridorState.SampleSection(oSurfaceId, oAlignmentId, oSampleBeginPoint, oSampleEndPoint)
            Dim oSampledSectionLink As SampledSectionLink

            '----------------------------------------------------------------------------
            'get the number of link on the existing surface between inside trim point and outside trim point
            For Each oSampledSectionLink In arrSampledSectionLinks
                iNumLinksOnSurface = iNumLinksOnSurface + 1
            Next

            ReDim dDynamicPointHorzArray(0 To iNumLinksOnSurface)
            ReDim dDynamicPointVertArray(0 To iNumLinksOnSurface)

            ReDim oPointArray(0 To iNumLinksOnSurface + 2)
            ReDim oLinkArray(0 To iNumLinksOnSurface + 2)

            If (vUseProfile = Utilities.ITrue) Then
                oInsideProfileId = corridorState.CurrentProfileId
                'if UseProfile is true, don't use dMinimumClearance to calculate elvation for p1, p2, p3, p4, p5, p6
                'Because it's under the scope of "On Error GoTo ErrorHandler", don't use try...catch
                oInsideProfile = tm.GetObject(oInsideProfileId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

                dInsideProfileElev = oInsideProfile.ElevationAt(corridorState.CurrentStation)
                dInsideProfileElev = dInsideProfileElev - oOrigin.Elevation
                dVertArray(1) = dInsideProfileElev

                dVertArray(2) = dVertArray(1) + Abs(dHorzArray(2) - dHorzArray(1)) * dDesignSlope
                dVertArray(3) = dVertArray(1) - dOverlayDepth
                dVertArray(4) = dVertArray(2) - dOverlayDepth
            Else
                Dim oPointMini As New PointInMem

                dHorzArray(3) = dHorzArray(5)
                dVertArray(3) = dVertArray(5) + 100 * dMinimumClearance

                oPointMini.Offset = dHorzArray(5)
                oPointMini.Elevation = dVertArray(5)
                oPointMini.Station = corridorState.CurrentStation

                Dim MiniClearance As Double

                'set MiniClearance to a large double
                MiniClearance = 99999.0#

                Dim oPointBegin As New PointInMem
                Dim oPointEnd As New PointInMem

                'detemine which point is the control point
                For Each oSampledSectionLink In arrSampledSectionLinks
                    oPointBegin.Offset = oSampledSectionLink.StartPointOffset - oOrigin.Offset
                    oPointBegin.Elevation = oSampledSectionLink.StartPointElevation - oOrigin.Elevation
                    oPointEnd.Offset = oSampledSectionLink.EndPointOffset - oOrigin.Offset
                    oPointEnd.Elevation = oSampledSectionLink.EndPointElevation - oOrigin.Elevation
                    If (Abs(dVertArray(3) + Abs(oPointBegin.Offset - dHorzArray(3)) * dDesignSlope - oPointBegin.Elevation) < Abs(MiniClearance)) Then
                        oPointMini.Offset = oPointBegin.Offset
                        oPointMini.Elevation = oPointBegin.Elevation
                        MiniClearance = dVertArray(3) + Abs(oPointBegin.Offset - dHorzArray(3)) * dDesignSlope - oPointBegin.Elevation
                    End If
                Next

                If (Abs(dVertArray(3) + Abs(oPointEnd.Offset - dHorzArray(3)) * dDesignSlope - oPointEnd.Elevation) < Abs(MiniClearance)) Then
                    oPointMini.Offset = oPointEnd.Offset
                    oPointMini.Elevation = oPointEnd.Elevation
                End If

                dVertArray(3) = oPointMini.Elevation + dMinimumClearance - Abs(oPointMini.Offset - dHorzArray(5)) * dDesignSlope
                dVertArray(4) = dVertArray(3) + Abs(dHorzArray(3) - dHorzArray(4)) * dDesignSlope

                dVertArray(1) = dVertArray(3) + dOverlayDepth
                dVertArray(2) = dVertArray(4) + dOverlayDepth

            End If
            dDynamicPointHorzArray(0) = dHorzArray(5)
            dDynamicPointVertArray(0) = dVertArray(5)

            iIndex = 1

            '----------------------------------------------------------------------------
            'stroe all points' offset and elevation of links on sample section to dDynamicPointHorzArray and dDynamicPointVertArray
            For Each oSampledSectionLink In arrSampledSectionLinks
                dDynamicPointHorzArray(iIndex) = oSampledSectionLink.EndPointOffset - oOrigin.Offset
                dDynamicPointVertArray(iIndex) = oSampledSectionLink.EndPointElevation - oOrigin.Elevation
                iIndex = iIndex + 1
            Next
        End If

        'Add output parameter
        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Slope", dDesignSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "5480"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), sPointCodesArray(1))
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), sPointCodesArray(1))
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), sPointCodesArray(2))
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), sPointCodesArray(2))

        Dim iLoop As Integer
        For iLoop = 0 To iIndex - 1
            oPointArray(iLoop) = corridorPoints.Add(dDynamicPointHorzArray(iLoop), dDynamicPointVertArray(iLoop), "")
        Next

        oPointArray(iIndex) = oPoint4
        oPointArray(iIndex + 1) = oPoint3


        'add shape S1
        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLink1 = oCorridorLinks.Add(oLinkPointArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset Then
        Else
            oLink1.Codes.TryAdd(sLinkCodesArray(1, 0))
            oLink1.Codes.TryAdd(sLinkCodesArray(1, 1))
        End If

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint1
        oLink3 = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0))


        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint3
        oLink2 = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0))


        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint4
        oLink4 = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(2, 0))


        oShapeLinkArray(0) = oLink1
        oShapeLinkArray(1) = oLink4
        oShapeLinkArray(2) = oLink2
        oShapeLinkArray(3) = oLink3

        corridorShapes.Add(oShapeLinkArray, sShapeCodesArray(1))

        Dim pointArray(0 To iIndex - 1) As Point
        For iLoop = 0 To iIndex - 1
            pointArray(iLoop) = oPointArray(iLoop)
        Next

        'add L5
        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPointArray(0)
        Dim l5 = oCorridorLinks.Add(oLinkPointArray, "")
        If Not (oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset) Then
            If ((corridorState.Mode = CorridorMode.Layout) And (vUseProfile = Utilities.ITrue)) Then
                Try
                    l5.Codes.TryAdd(Codes.Level.Code)
                    l5.Codes.TryAdd(Codes.Mill.Code)
                Catch
                End Try
            Else
                Try
                    Dim millLevelCode As String
                    If oLinkPointArray(0).Elevation > oLinkPointArray(1).Elevation Then
                        millLevelCode = Codes.Level.Code
                    Else
                        millLevelCode = Codes.Mill.Code
                    End If
                    l5.Codes.TryAdd(millLevelCode)
                Catch
                End Try
            End If
        End If

        'add L6
        oLinkPointArray(0) = oPointArray(iIndex - 1)
        oLinkPointArray(1) = oPoint4
        Dim l6 = oCorridorLinks.Add(oLinkPointArray, "")
        If Not (oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation And oLinkPointArray(0).Offset = oLinkPointArray(1).Offset) Then
            If ((corridorState.Mode = CorridorMode.Layout) And (vUseProfile = Utilities.ITrue)) Then
                Try
                    l6.Codes.TryAdd(Codes.Level.Code)
                    l6.Codes.TryAdd(Codes.Mill.Code)
                Catch
                End Try
            Else
                Try
                    Dim millLevelCode As String
                    If oLinkPointArray(0).Elevation > oLinkPointArray(1).Elevation Then
                        millLevelCode = Codes.Mill.Code
                    Else
                        millLevelCode = Codes.Level.Code
                    End If
                    l6.Codes.TryAdd(millLevelCode)
                Catch
                End Try
            End If
        End If

            '----------------------------------------------------------------------------
            'Add Mill and Level shape
            If ((corridorState.Mode = CorridorMode.Layout) And (vUseProfile = Utilities.ITrue)) Then
                CreateMillLevelShape(pointArray, oPoint3, oPoint4, oLink2, corridorPoints, oCorridorLinks, corridorShapes, True)
            Else
                CreateMillLevelShape(pointArray, oPoint3, oPoint4, oLink2, corridorPoints, oCorridorLinks, corridorShapes, False)
            End If

            ''add shape S2 or S3
            'For iLoop = 0 To iIndex - 2
            '    oLinkPointArray(0) = oPointArray(iLoop)
            '    oLinkPointArray(1) = oPointArray(iLoop + 1)
            '    oLinkArray(iLoop) = oCorridorLinks.Add(oLinkPointArray, "")
            'Next

            ''add L5
            'oLinkPointArray(0) = oPointArray(iLoop)
            'oLinkPointArray(1) = oPointArray(iLoop + 1)
            'oLinkArray(iLoop) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

            'iLoop = iLoop + 1
            'oLinkPointArray(0) = oPointArray(iLoop)
            'oLinkPointArray(1) = oPointArray(iLoop + 1)
            'oLinkArray(iLoop) = oCorridorLinks.Add(oLinkPointArray, "")

            ''add L6
            'iLoop = iLoop + 1
            'oLinkPointArray(0) = oPointArray(iLoop)
            'oLinkPointArray(1) = oPointArray(0)
            'oLinkArray(iLoop) = oCorridorLinks.Add(oLinkPointArray, sLinkCodesArray(3, 0))

            'corridorShapes.Add(oLinkArray, sShapeCodesArray(2))

            'to indicate that this SA is using SE but doesn't support AOR calculation
            Utilities.SetSEAORUnsupportedTag(corridorState)

            '---------------------------------------------------------
            '---------------------------------------------------------
            ' Write back all the Calculated values of the input parameters into the RoadwayState object.
            ' Because they may be different from the default design values,
            ' we should write them back to make sure that the RoadwayState object
            ' contains the Actual information of the parameters.
            oParamsLong.Add("UseProfile", vUseProfile)
            oParamsDouble.Add("InsideTrimPoint", dInsideTrimOffset) ' Not "vInsideTrimPoint"
            oParamsDouble.Add("InsideSamplePoint", dInsideSampleOffset) ' Not "vInsideSamplePoint"
            oParamsDouble.Add("OutsideSamplePoint", dOutsideSampleOffset) ' Not "vOutsideSamplePoint"
            oParamsDouble.Add("OutsideTrimPoint", dOutsideTrimOffset) ' Not "vOutsideTrimPoint"
            oParamsDouble.Add("SlopeTolerance", dSlopeTolerance)
            oParamsDouble.Add("MinimumClearance", dMinimumClearance)
            oParamsDouble.Add("OverlayDepth", dOverlayDepth)
            oParamsLong.Add("OverlaySlopeOptions", vOverlaySlopeOptions)
            oParamsDouble.Add("DefaultSlope", vDefaultSlope)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodesArray() As String, ByVal sLinkCodesArray(,) As String, ByVal sLevelOrMill As String, ByVal sShapeCodesArray() As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If

        sPointCodesArray(1) = Codes.EOV.Code
        sPointCodesArray(2) = Codes.EOVOverlay.Code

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

        Exit Sub

    End Sub

    Private Enum Position
        Above
        Below
        CrossL2
    End Enum

    Private Function isPointBelowL2(ByVal xPt As Double, ByVal yPt As Double, ByRef l2 As Link) As Boolean
        Dim yOnl2 = l2.Points(1).Elevation + (l2.Points(0).Elevation - l2.Points(1).Elevation) / (l2.Points(0).Offset - l2.Points(1).Offset) * (xPt - l2.Points(1).Offset)

        If yPt > yOnl2 Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Function LinkPositionToL2(ByVal pt1OnLink As Point, ByVal pt2OnLink As Point, ByRef l2 As Link, ByRef xCrossPoint As Double, ByRef yCrossPoint As Double) As Position

        Dim tanLink = (pt2OnLink.Elevation - pt1OnLink.Elevation) / (pt2OnLink.Offset - pt1OnLink.Offset)
        Dim tanL2 = (l2.Points(0).Elevation - l2.Points(1).Elevation) / (l2.Points(0).Offset - l2.Points(1).Offset)

        Dim isPt1BelowL2 = isPointBelowL2(pt1OnLink.Offset, pt1OnLink.Elevation, l2)
        Dim isPt2BelowL2 = isPointBelowL2(pt2OnLink.Offset, pt2OnLink.Elevation, l2)

        If (isPt1BelowL2 = isPt2BelowL2) Then
            If (isPt1BelowL2 = True) Then
                Return Position.Below
            Else
                Return Position.Above
            End If
        Else
            'compute cross point
            'xCrossPoint is root of pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink = l2.Points(1).Elevation + (xCrossPoint - l2.Points(1).Offset) * tanL2
            xCrossPoint = (pt1OnLink.Elevation - pt1OnLink.Offset * tanLink - l2.Points(1).Elevation + l2.Points(1).Offset * tanL2) / (tanL2 - tanLink)
            yCrossPoint = pt1OnLink.Elevation + (xCrossPoint - pt1OnLink.Offset) * tanLink
            Return Position.CrossL2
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

    Private Sub CreateMillLevelShape(ByRef pointArray() As Point, ByRef p3 As Point, ByRef p4 As Point, ByRef l2 As Link, ByRef corridorPoints As PointCollection, ByRef corridorLinks As LinkCollection, ByRef corridorShapes As ShapeCollection, isLayoutModeAndUseProfile As Boolean)
        Dim pointList = New List(Of Point)
        Dim p3Temp = p3
        Dim p4Temp = p4

        Dim index = 0
        Dim isMill = True
        Dim isMillLevelHasBeenDecided = False
        While index < pointArray.Length
            Dim xCrossPoint As Double
            Dim yCrossPoint As Double
            Dim pos As Position

            If (index < pointArray.Length - 1) Then
                pos = LinkPositionToL2(pointArray(index), pointArray(index + 1), l2, xCrossPoint, yCrossPoint)
            Else
                'We find final point loop to create a shape
                pointList.Add(pointArray(index))
                pointList.Add(p4Temp)
                pointList.Add(p3Temp)
                If (isPointBelowL2(pointArray(index).Offset, pointArray(index).Elevation, l2) = True) Then
                    CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                Else
                    CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                End If
            End If

            If (index = pointArray.Length - 2 And (pos = Position.Above Or pos = Position.Below)) Then
                'We find final point loop to create a shape
                pointList.Add(pointArray(index))
                pointList.Add(pointArray(index + 1))
                pointList.Add(p4Temp)
                pointList.Add(p3Temp)

                If (isMillLevelHasBeenDecided = True) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL2(pointArray(index).Offset, pointArray(index).Elevation, l2) = True) Then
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

            If (pos = Position.CrossL2) Then
                'We find a point loop to create a shape
                pointList.Add(pointArray(index))
                Dim newPt = corridorPoints.Add(xCrossPoint, yCrossPoint, "")
                pointList.Add(newPt)
                pointList.Add(p3Temp)

                If (isMillLevelHasBeenDecided) Then
                    If isMill Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    End If
                Else
                    If (isPointBelowL2(pointArray(index).Offset, pointArray(index).Elevation, l2) = True) Then
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Level.Code, isLayoutModeAndUseProfile)
                    Else
                        CreateMillLevelShape(pointList, corridorLinks, corridorShapes, Codes.Mill.Code, isLayoutModeAndUseProfile)
                    End If
                End If

                p3Temp = newPt
                pointList.clear()
                index = index + 1
                isMillLevelHasBeenDecided = False
                Continue While
            End If

        End While
    End Sub

End Class
