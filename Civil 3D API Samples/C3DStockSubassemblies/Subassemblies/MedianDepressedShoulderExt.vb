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


Public Class MedianDepressedShoulderExt
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: MedianDepressedShoulderExt
    '
    '   Description: creating a cross-sectional representation of a depressed median with inside shoulders,
    '                using extended termination of shoulder subbase.  It supports superelevation pivoting
    '                about the attachment point at the centerline, or about the attachment point elevation
    '                at the inside edges-of-traveled-way.  The pavement structure on the paved portions of
    '                the shoulder follow the standards described under Pavement Structure of Paved Sections.
    '
    ' Logical Names: Name                 Type       Optional   Default value    Description
    '                -------------------------------------------------------------------------------------
    '                Ditch Slope          Profile    yes         none            Profile of the bottom of ditch
    '                Left Median Width    Alignment  yes         none            Alignment at the left inside edge of traveled way
    '                Right Median Width   Alignment  yes         none            Alignment at the right inside edge of traveled way
    '
    '    Parameters: Name               Type    Optional    Default Value    Description
    '                -----------------------------------------------------------------------
    '                DitchWidth         double  yes         2.0             Ditch Width
    '                DitchSlope         double  yes         0.25             DitchSlope
    '                HoldDitchSlope     long    yes         False           Hold Ditch Slope
    '                CenterlinePivot    long    yes         False           Centerline Pivot
    '                LeftMedianWidth    double  yes         22.0            Left Median Width
    '                RightMedianWidth   double  yes         22.0            Right Median Width
    '                PavedShoulderWidth double  yes         2.0             Paved Shoulder Width
    '                Pave1Extension     double  yes         0.0             Pave1 Extension
    '                Pave2Extension     double  yes         0.0             Pave2 Extension
    '                BaseExtension      double  yes         0.0             Base Extension
    '                Pave1Depth         double  yes         0.083           Pave1 Depth
    '                Pave2Depth         double  yes         0.083           Pave2 Depth
    '                BaseDepth          double  yes         0.333           Base Depth
    '                SubbaseDepth       double  yes         1.0             Subbase Depth
    '                LeftTurnLaneWidth  double  yes         0.0             Left Turn Lane Width
    '                RightTurnLaneWidth double  yes         0.0             Right Turn Lane Width
    '
    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const DitchWidthDefault = 2.0#
    Private Const DitchSlopeDefault = 0.25
    Private Const HoldDitchSlopesDefault = Utilities.IFalse
    Private Const CenterlinePivotDefault = Utilities.IFalse
    Private Const LeftMedianWidthDefault = 22.0#
    Private Const RightMedianWidthDefault = 22.0#
    Private Const PavedShoulderWidthDefault = 2.0#
    Private Const Pave1ExtensionDefault = 0.0#
    Private Const Pave2ExtensionDefault = 0.0#
    Private Const BaseExtensionDefault = 0.0#
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.333
    Private Const SubbaseDepthDefault = 1.0#
    Private Const LeftTurnLaneWidthDefault = 0.0#
    Private Const RightTurnLaneWidthDefault = 0.0#

    Private Const SumOfPoints = 32
    Private Const SumOfLinks = 27
    Private Const SumOfShapes = 12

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

        oParamLong = oParamsLong.Add("Ditch Slope", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "4490"

        oParamLong = oParamsLong.Add("Left Median Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "4491"

        oParamLong = oParamsLong.Add("Right Median Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "4492"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        oParamsDouble.Add("DitchWidth", DitchWidthDefault)
        oParamsDouble.Add("DitchSlope", DitchSlopeDefault)
        oParamsLong.Add("HoldDitchSlopes", HoldDitchSlopesDefault)
        oParamsLong.Add("CenterlinePivot", CenterlinePivotDefault)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("LeftMedianWidth", LeftMedianWidthDefault)
        oParamsDouble.Add("RightMedianWidth", RightMedianWidthDefault)
        oParamsDouble.Add("PavedShoulderWidth", PavedShoulderWidthDefault)
        oParamsDouble.Add("Pave1Extension", Pave1ExtensionDefault)
        oParamsDouble.Add("Pave2Extension", Pave2ExtensionDefault)
        oParamsDouble.Add("BaseExtension", BaseExtensionDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)
        oParamsDouble.Add("LeftTurnLaneWidth", LeftTurnLaneWidthDefault)
        oParamsDouble.Add("RightTurnLaneWidth", RightTurnLaneWidthDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the MedianDepressedShoulderExt
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
        'On Error Resume Next

        '---------------------------------------------------------
        ' MedianDepressedShoulderExt dimensions

        Dim vDitchWidth As Double
        Try
            vDitchWidth = oParamsDouble.Value("DitchWidth")
        Catch
            vDitchWidth = DitchWidthDefault
        End Try


        If vDitchWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DitchWidth", "MedianDepressedShoulderExt")
            vDitchWidth = DitchWidthDefault
        End If

        Dim vDitchSlope As Double
        Try
            vDitchSlope = oParamsDouble.Value("DitchSlope")
        Catch
            vDitchSlope = DitchSlopeDefault
        End Try


        If vDitchSlope < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DitchSlope", "MedianDepressedShoulderExt")
            vDitchSlope = DitchSlopeDefault
        End If

        Dim vHoldDitchSlopes As Long
        Try
            vHoldDitchSlopes = oParamsLong.Value("HoldDitchSlopes")
        Catch
            vHoldDitchSlopes = HoldDitchSlopesDefault
        End Try


        Dim vCenterlinePivot As Long
        Try
            vCenterlinePivot = oParamsLong.Value("CenterlinePivot")
        Catch
            vCenterlinePivot = CenterlinePivotDefault
        End Try

        Dim vShoulderSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vShoulderSlopeDirection = oParamsLong.Value("ShoulderSlopeDirection")
        Catch
            vShoulderSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vLeftMedianWidth As Double
        Try
            vLeftMedianWidth = oParamsDouble.Value("LeftMedianWidth")
        Catch
            vLeftMedianWidth = LeftMedianWidthDefault
        End Try


        If vLeftMedianWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftMedianWidth", "MedianDepressedShoulderExt")
            vLeftMedianWidth = LeftMedianWidthDefault
        End If

        Dim vRightMedianWidth As Double
        Try
            vRightMedianWidth = oParamsDouble.Value("RightMedianWidth")
        Catch
            vRightMedianWidth = RightMedianWidthDefault
        End Try


        If vRightMedianWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightMedianWidth", "MedianDepressedShoulderExt")
            vRightMedianWidth = RightMedianWidthDefault
        End If

        Dim vPavedShoulderWidth As Double
        Try
            vPavedShoulderWidth = oParamsDouble.Value("PavedShoulderWidth")
        Catch
            vPavedShoulderWidth = PavedShoulderWidthDefault
        End Try


        If vPavedShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "PavedShoulderWidth", "MedianDepressedShoulderExt")
            vPavedShoulderWidth = PavedShoulderWidthDefault
        End If

        Dim vPave1Extension As Double
        Try
            vPave1Extension = oParamsDouble.Value("Pave1Extension")
        Catch
            vPave1Extension = Pave1ExtensionDefault
        End Try


        If vPave1Extension < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Extendsion", "MedianDepressedShoulderExt")
            vPave1Extension = Pave1ExtensionDefault
        End If

        Dim vPave2Extension As Double
        Try
            vPave2Extension = oParamsDouble.Value("Pave2Extension")
        Catch
            vPave2Extension = Pave2ExtensionDefault
        End Try


        If vPave2Extension < vPave1Extension Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Pave2Extension", "MedianDepressedShoulderExt")
            vPave2Extension = Pave2ExtensionDefault
        End If

        Dim vBaseExtension As Double
        Try
            vBaseExtension = oParamsDouble.Value("BaseExtension")
        Catch
            vBaseExtension = BaseExtensionDefault
        End Try


        If vBaseExtension < vPave2Extension Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "BaseExtension", "MedianDepressedShoulderExt")
            vBaseExtension = BaseExtensionDefault
        End If

        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1DepthShould", "MedianDepressedShoulderExt")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "MedianDepressedShoulderExt")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try


        If vBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "MedianDepressedShoulderExt")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try


        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "MedianDepressedShoulderExt")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        Dim vLeftTurnLaneWidth As Double
        Try
            vLeftTurnLaneWidth = oParamsDouble.Value("LeftTurnLaneWidth")
        Catch
            vLeftTurnLaneWidth = LeftTurnLaneWidthDefault
        End Try


        If vLeftTurnLaneWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftTurnLaneWidth", "MedianDepressedShoulderExt")
            vLeftTurnLaneWidth = LeftTurnLaneWidthDefault
        End If

        Dim vRightTurnLaneWidth As Double
        Try
            vRightTurnLaneWidth = oParamsDouble.Value("RightTurnLaneWidth")
        Catch
            vRightTurnLaneWidth = RightTurnLaneWidthDefault
        End Try


        If vRightTurnLaneWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightTurnLaneWidth", "MedianDepressedShoulderExt")
            vRightTurnLaneWidth = RightTurnLaneWidthDefault
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert cotangent value(n:1) to tangent value
            vDitchSlope = 1 / vDitchSlope
        End If


        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)



        '---------------------------------------------------------

        ' Get runtime logical assignment ("Left Median Width" & "Right Median Width")
        If corridorState.Mode = CorridorMode.Layout Then
        Else
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            'Dim oLeftLaneAlignment As IAeccAlignment
            Dim leftOffsetTarget As WidthOffsetTarget 'width or offset target
            leftOffsetTarget = Nothing

            'Dim oRightLaneAlignment As IAeccAlignment
            Dim rightOffsetTarget As WidthOffsetTarget 'width or offset target
            rightOffsetTarget = Nothing
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            Try
                leftOffsetTarget = oParamsOffsetTarget.Value("Left Median Width")
            Catch
                leftOffsetTarget = Nothing
            End Try

            Try
                rightOffsetTarget = oParamsOffsetTarget.Value("Right Median Width")
            Catch
                rightOffsetTarget = Nothing
            End Try


            Dim dOffsetToThisAlignment As Double

            ' Get distance between the base alignment and the left alignment

            If leftOffsetTarget Is Nothing Then
            Else
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, leftOffsetTarget, AlignmentSide.Left, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Median Width", "MedianDepressedShoulderExt")
                    dOffsetToThisAlignment = vLeftMedianWidth
                Else
                    dOffsetToThisAlignment = dOffsetToThisAlignment - oOrigin.Offset
                End If


                vLeftMedianWidth = Abs(dOffsetToThisAlignment)
                '           vLeftTurnLaneWidth = vLeftMedianWidth - Abs(dOffsetToThisAlignment)
                ' Judge whether or not the left alignment is left to the base alignment
                If dOffsetToThisAlignment >= 0.0# Then
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftMedianWidth", "MedianDepressedShoulderExt")
                End If
            End If

            ' Get distance between the base alignment and the right alignment
            'TODO:
            If rightOffsetTarget Is Nothing Then
            Else
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, rightOffsetTarget, AlignmentSide.Right, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Median Width", "MedianDepressedShoulderExt")
                    dOffsetToThisAlignment = vRightMedianWidth
                Else
                    dOffsetToThisAlignment = dOffsetToThisAlignment - oOrigin.Offset
                End If


                vRightMedianWidth = Abs(dOffsetToThisAlignment)
                '            vRightTurnLaneWidth = vRightMedianWidth - Abs(dOffsetToThisAlignment)
                ' Judge whether or not the right alignment is right to the base alignment
                If dOffsetToThisAlignment <= 0.0# Then
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightMedianWidth", "MedianDepressedShoulderExt")
                End If
            End If
        End If

        ' Check pave shoulder width value
        If vPavedShoulderWidth + vLeftTurnLaneWidth > vLeftMedianWidth Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "LeftMedianWidth", "MedianDepressedShoulderExt")
        End If

        If vPavedShoulderWidth + vRightTurnLaneWidth > vRightMedianWidth Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "RightMedianWidth", "MedianDepressedShoulderExt")
        End If

        '
        vLeftMedianWidth = vLeftMedianWidth - vLeftTurnLaneWidth
        vRightMedianWidth = vRightMedianWidth - vRightTurnLaneWidth

        ' Get runtime logical assignment ("Ditch Slope")
        Dim bAdjustDitchSlope As Boolean
        bAdjustDitchSlope = False
        Dim dDitchBottomElevation As Double
        Dim elevationTarget As SlopeElevationTarget 'slope or elevation target
        elevationTarget = Nothing


        If Not corridorState.Mode = CorridorMode.Layout Then
            ' When oDitchBottomProfile is not nothing, then Should calculate dDitchBottomElevation by Profile "Ditch Slope"
            'get elevation on elevationTarget
            Try
                elevationTarget = oParamsElevationTarget.Value("Ditch Slope")
            Catch
                elevationTarget = Nothing
            End Try

            If Not elevationTarget Is Nothing Then
                Try
                    dDitchBottomElevation = elevationTarget.GetElevation(oAlignmentId, corridorState.CurrentStation)
                    bAdjustDitchSlope = True
                Catch
                    Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Ditch Slope", "MedianDepressedShoulderExt")
                End Try
            End If
        End If

        ' Get Shoulder Slope
        Dim dSlope1 As Double ' Ditch Foreslope
        Dim dSlope2 As Double ' Left Inside Superelevation Shoulder Slope
        Dim dSlope3 As Double ' Right Inside Superelevation Shoulder Slope
        Dim dSlope4 As Double ' Left Outside Lane Slope
        Dim dSlope5 As Double ' Right Outside Lane Slope

        dSlope1 = -1.0# * vDitchSlope

        If corridorState.Mode = CorridorMode.Layout Then
            dSlope2 = -0.05
            dSlope3 = -0.05
            dSlope4 = -0.02
            dSlope5 = -0.02
        Else
            Try
                dSlope2 = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
            Catch
            End Try

            Try
                dSlope3 = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
            Catch
            End Try

            Try
                dSlope4 = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
            Catch
            End Try

            Try
                dSlope5 = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
            Catch
            End Try

        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dSlope1 = -dSlope1
            dSlope2 = -dSlope2
            dSlope3 = -dSlope3
            dSlope4 = -dSlope4
            dSlope5 = -dSlope5
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler


        ' Define codes for points and links
        Dim sPointCodeArray(0 To SumOfPoints) As String
        Dim sLinkCodeArray(0 To SumOfLinks, 0 To 1) As String
        Dim sShapeCodeArray(0 To SumOfShapes) As String

        FillCodesFromTable(sPointCodeArray, sLinkCodeArray, sShapeCodeArray)

        '---------------------------------------------------------
        ' Create the subassembly points

        ' Define point array
        Dim dHorzArray(0 To SumOfPoints) As Double
        Dim dVertArray(0 To SumOfPoints) As Double

        ' Define boolean parameters to judge whether or not the point exist?
        Dim bExistPoint11 As Boolean ' left side point11
        Dim bExistPoint29 As Boolean ' left side point29
        Dim bExistPoint30 As Boolean ' left side point30
        Dim bExistPoint20 As Boolean ' right side point20
        Dim bExistPoint31 As Boolean ' right side point31
        Dim bExistPoint32 As Boolean ' right side point32

        bExistPoint11 = False
        bExistPoint29 = False
        bExistPoint30 = False
        bExistPoint20 = False
        bExistPoint31 = False
        bExistPoint32 = False

        If vCenterlinePivot = Utilities.ITrue Then
            dHorzArray(1) = -vLeftMedianWidth
            dVertArray(1) = vLeftMedianWidth * dSlope4

            dHorzArray(8) = vRightMedianWidth
            dVertArray(8) = vRightMedianWidth * dSlope5
        Else
            dHorzArray(1) = -vLeftMedianWidth
            dVertArray(1) = 0.0#

            dHorzArray(8) = vRightMedianWidth
            dVertArray(8) = 0.0#
        End If

        dHorzArray(2) = dHorzArray(1) + vPavedShoulderWidth
        dVertArray(2) = dVertArray(1) + dSlope2 * vPavedShoulderWidth

        dHorzArray(7) = dHorzArray(8) - vPavedShoulderWidth
        dVertArray(7) = dVertArray(8) + dSlope3 * vPavedShoulderWidth

        If vHoldDitchSlopes = Utilities.ITrue Then
            If bAdjustDitchSlope = True Then
                ' Calculate dSlope1 by dDitchBottomElevation
                dSlope1 = -(dVertArray(2) + dVertArray(7) - 2.0# * dDitchBottomElevation) / (vLeftMedianWidth + vRightMedianWidth - vDitchWidth - 2.0# * vPavedShoulderWidth)
                If dSlope1 >= 0.0# Then
                    Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Adjusted DitchSlope", "MedianDepressedShoulderExt")
                End If
            Else
                ' Calculate dDitchBottomElevation by dSlope1
                dDitchBottomElevation = (dVertArray(2) + dVertArray(7) + (vLeftMedianWidth + vRightMedianWidth - vDitchWidth - 2.0# * vPavedShoulderWidth) * dSlope1) / 2.0#
            End If
            dHorzArray(4) = dHorzArray(2) + (dDitchBottomElevation - dVertArray(2)) / dSlope1
            dVertArray(4) = dDitchBottomElevation

            dHorzArray(5) = dHorzArray(4) + vDitchWidth
            dVertArray(5) = dDitchBottomElevation
        Else
            If bAdjustDitchSlope = False Then
                ' Judge which side is lower & calculate DitchBottomElevation by using lower side values
                If dVertArray(2) > dVertArray(7) Then
                    dDitchBottomElevation = dVertArray(7) + (vRightMedianWidth - vPavedShoulderWidth - vDitchWidth * 0.5) * dSlope1
                Else
                    dDitchBottomElevation = dVertArray(2) + (vLeftMedianWidth - vPavedShoulderWidth - vDitchWidth * 0.5) * dSlope1
                End If
            End If
            dHorzArray(4) = -vDitchWidth / 2.0#
            dVertArray(4) = dDitchBottomElevation

            dHorzArray(5) = vDitchWidth / 2.0#
            dVertArray(5) = dDitchBottomElevation
        End If

        dHorzArray(9) = dHorzArray(1)
        dVertArray(9) = dVertArray(1) - (vPave1Depth + vPave2Depth + vBaseDepth + vSubbaseDepth)

        dHorzArray(10) = dHorzArray(8)
        dVertArray(10) = dVertArray(8) - (vPave1Depth + vPave2Depth + vBaseDepth + vSubbaseDepth)

        Dim dK1 As Double ' slope from point2 to point4
        Dim dK2 As Double ' slope from point1 to point2

        dK1 = (dVertArray(4) - dVertArray(2)) / (dHorzArray(4) - dHorzArray(2))
        dK2 = dSlope2

        dHorzArray(3) = dHorzArray(2) - (dVertArray(1) - dVertArray(9)) / (dK1 - dK2)
        dVertArray(3) = dVertArray(2) + dK1 * ((dHorzArray(2) - (dVertArray(1) - dVertArray(9)) / (dK1 - dK2)) - dHorzArray(2))

        ' Validate point4
        If dVertArray(3) < dVertArray(4) Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Elevation of ditch", "MedianDepressedShoulderExt")
        End If

        Dim dK8 As Double ' slope from point7 to point5
        Dim dK7 As Double ' slope from point8 to point7

        dK8 = (dVertArray(5) - dVertArray(7)) / (dHorzArray(5) - dHorzArray(7))
        dK7 = -dSlope3

        dHorzArray(6) = dHorzArray(7) - (dVertArray(8) - dVertArray(10)) / (dK8 - dK7)
        dVertArray(6) = dVertArray(7) + dK8 * ((dHorzArray(7) - (dVertArray(8) - dVertArray(10)) / (dK8 - dK7)) - dHorzArray(7))

        ' Validate point6
        If dVertArray(6) < dVertArray(5) Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Elevation of ditch", "MedianDepressedShoulderExt")
        End If

        Dim dS1Left As Double ' left slope1
        Dim dS1Right As Double ' right slope1

        dS1Left = (dVertArray(4) - dVertArray(2)) / (dHorzArray(4) - dHorzArray(2))
        dS1Right = (dVertArray(5) - dVertArray(7)) / (dHorzArray(7) - dHorzArray(5))

        ' Get left side points
        ' pave1
        dHorzArray(12) = dHorzArray(1)
        dVertArray(12) = dVertArray(1) - vPave1Depth

        dHorzArray(13) = dHorzArray(1) + vPavedShoulderWidth + vPave1Extension
        dVertArray(13) = dVertArray(12) + (vPavedShoulderWidth + vPave1Extension) * dSlope2

        ' Judge point11 is exist?
        If dHorzArray(13) >= dHorzArray(2) + vPave1Depth / (dSlope2 - dS1Left) Then
            dHorzArray(13) = dHorzArray(2) + vPave1Depth / (dSlope2 - dS1Left)
            dVertArray(13) = dVertArray(12) + (dHorzArray(13) - dHorzArray(12)) * dSlope2
        Else
            dHorzArray(11) = dHorzArray(1) + vPavedShoulderWidth + vPave1Extension
            dVertArray(11) = dVertArray(2) + (vPave1Extension) * dS1Left
            bExistPoint11 = True
        End If
        ' pave2
        dHorzArray(15) = dHorzArray(12)
        dVertArray(15) = dVertArray(12) - vPave2Depth

        dHorzArray(14) = dHorzArray(12) + vPavedShoulderWidth + vPave2Extension
        dVertArray(14) = dVertArray(12) + (vPavedShoulderWidth + vPave2Extension) * dSlope2

        dHorzArray(16) = dHorzArray(15) + vPavedShoulderWidth + vPave2Extension
        dVertArray(16) = dVertArray(15) + (vPavedShoulderWidth + vPave2Extension) * dSlope2

        If dHorzArray(14) >= dHorzArray(2) + vPave1Depth / (dSlope2 - dS1Left) Then
            dHorzArray(14) = dHorzArray(2) + vPave1Depth / (dSlope2 - dS1Left)
            dVertArray(14) = dVertArray(12) + (dHorzArray(14) - dHorzArray(12)) * dSlope2
        End If
        ' Judge point29 is exist?
        If dHorzArray(16) >= dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dSlope2 - dS1Left) Then
            dHorzArray(16) = dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dSlope2 - dS1Left)
            dVertArray(16) = dVertArray(15) + (dHorzArray(16) - dHorzArray(15)) * dSlope2
            dHorzArray(29) = dHorzArray(16)
            dVertArray(29) = dVertArray(16)
            bExistPoint29 = True
        End If
        If dHorzArray(14) = dHorzArray(2) + vPave1Depth / (dSlope2 - dS1Left) And _
           dHorzArray(16) < dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dSlope2 - dS1Left) Then
            dHorzArray(29) = dHorzArray(16)
            dVertArray(29) = dVertArray(2) + (vPave2Extension) * dS1Left
            bExistPoint29 = True
        End If
        ' base
        dHorzArray(18) = dHorzArray(15)
        dVertArray(18) = dVertArray(15) - vBaseDepth

        dHorzArray(17) = dHorzArray(15) + vPavedShoulderWidth + vBaseExtension
        dVertArray(17) = dVertArray(15) + (vPavedShoulderWidth + vBaseExtension) * dSlope2

        dHorzArray(19) = dHorzArray(18) + vPavedShoulderWidth + vBaseExtension
        dVertArray(19) = dVertArray(18) + (vPavedShoulderWidth + vBaseExtension) * dSlope2

        If dHorzArray(17) >= dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dSlope2 - dS1Left) Then
            dHorzArray(17) = dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dSlope2 - dS1Left)
            dVertArray(17) = dVertArray(15) + (dHorzArray(17) - dHorzArray(15)) * dSlope2
        End If
        ' Judge point30 is exist?
        If dHorzArray(19) >= dHorzArray(2) + (vPave1Depth + vPave2Depth + vBaseDepth) / (dSlope2 - dS1Left) Then
            dHorzArray(19) = dHorzArray(2) + (vPave1Depth + vPave2Depth + vBaseDepth) / (dSlope2 - dS1Left)
            dVertArray(19) = dVertArray(18) + (dHorzArray(19) - dHorzArray(18)) * dSlope2
            dHorzArray(30) = dHorzArray(19)
            dVertArray(30) = dVertArray(19)
            bExistPoint30 = True
        End If
        If dHorzArray(17) = dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dSlope2 - dS1Left) And _
           dHorzArray(19) < dHorzArray(2) + (vPave1Depth + vPave2Depth + vBaseDepth) / (dSlope2 - dS1Left) Then
            dHorzArray(30) = dHorzArray(19)
            dVertArray(30) = dVertArray(2) + (vBaseExtension) * dS1Left
            bExistPoint30 = True
        End If

        ' right
        ' pave1
        dHorzArray(23) = dHorzArray(8)
        dVertArray(23) = dVertArray(8) - vPave1Depth

        dHorzArray(22) = dHorzArray(8) - vPavedShoulderWidth - vPave1Extension
        dVertArray(22) = dVertArray(23) + (vPavedShoulderWidth + vPave1Extension) * dSlope3

        ' Judge point20 is exist?
        If dHorzArray(22) <= dHorzArray(7) - vPave1Depth / (dSlope3 - dS1Right) Then
            dHorzArray(22) = dHorzArray(7) - vPave1Depth / (dSlope3 - dS1Right)
            dVertArray(22) = dVertArray(23) - (dHorzArray(22) - dHorzArray(23)) * dSlope3
        Else
            dHorzArray(20) = dHorzArray(8) - vPavedShoulderWidth - vPave1Extension
            dVertArray(20) = dVertArray(7) + (vPave1Extension) * dS1Right
            bExistPoint20 = True
        End If
        ' pave2
        dHorzArray(26) = dHorzArray(23)
        dVertArray(26) = dVertArray(23) - vPave2Depth

        dHorzArray(21) = dHorzArray(23) - vPavedShoulderWidth - vPave2Extension
        dVertArray(21) = dVertArray(23) + (vPavedShoulderWidth + vPave2Extension) * dSlope3

        dHorzArray(25) = dHorzArray(26) - vPavedShoulderWidth - vPave2Extension
        dVertArray(25) = dVertArray(26) + (vPavedShoulderWidth + vPave2Extension) * dSlope3

        If dHorzArray(21) <= dHorzArray(7) - vPave1Depth / (dSlope3 - dS1Right) Then
            dHorzArray(21) = dHorzArray(7) - vPave1Depth / (dSlope3 - dS1Right)
            dVertArray(21) = dVertArray(23) - (dHorzArray(21) - dHorzArray(23)) * dSlope3
        End If
        ' Judge point31 is exist?
        If dHorzArray(25) <= dHorzArray(7) - (vPave1Depth + vPave2Depth) / (dSlope3 - dS1Right) Then
            dHorzArray(25) = dHorzArray(7) - (vPave1Depth + vPave2Depth) / (dSlope3 - dS1Right)
            dVertArray(25) = dVertArray(26) - (dHorzArray(25) - dHorzArray(26)) * dSlope3
            dHorzArray(31) = dHorzArray(25)
            dVertArray(31) = dVertArray(25)
            bExistPoint31 = True
        End If
        If dHorzArray(21) = dHorzArray(7) - vPave1Depth / (dSlope3 - dS1Right) And _
           dHorzArray(25) > dHorzArray(7) - (vPave1Depth + vPave2Depth) / (dSlope3 - dS1Right) Then
            dHorzArray(31) = dHorzArray(25)
            dVertArray(31) = dVertArray(7) + (vPave2Extension) * dS1Right
            bExistPoint31 = True
        End If
        ' base
        dHorzArray(28) = dHorzArray(26)
        dVertArray(28) = dVertArray(26) - vBaseDepth

        dHorzArray(24) = dHorzArray(26) - vPavedShoulderWidth - vBaseExtension
        dVertArray(24) = dVertArray(26) + (vPavedShoulderWidth + vBaseExtension) * dSlope3

        dHorzArray(27) = dHorzArray(28) - vPavedShoulderWidth - vBaseExtension
        dVertArray(27) = dVertArray(28) + (vPavedShoulderWidth + vBaseExtension) * dSlope3

        If dHorzArray(24) <= dHorzArray(7) - (vPave1Depth + vPave2Depth) / (dSlope3 - dS1Right) Then
            dHorzArray(24) = dHorzArray(7) - (vPave1Depth + vPave2Depth) / (dSlope3 - dS1Right)
            dVertArray(24) = dVertArray(26) - (dHorzArray(24) - dHorzArray(26)) * dSlope3
        End If
        ' Judge point32 is exist?
        If dHorzArray(27) <= dHorzArray(7) - (vPave1Depth + vPave2Depth + vBaseDepth) / (dSlope3 - dS1Right) Then
            dHorzArray(27) = dHorzArray(7) - (vPave1Depth + vPave2Depth + vBaseDepth) / (dSlope3 - dS1Right)
            dVertArray(27) = dVertArray(28) - (dHorzArray(27) - dHorzArray(28)) * dSlope3
            dHorzArray(32) = dHorzArray(27)
            dVertArray(32) = dVertArray(27)
            bExistPoint32 = True
        End If
        If dHorzArray(24) = dHorzArray(7) - (vPave1Depth + vPave2Depth) / (dSlope3 - dS1Right) And _
           dHorzArray(27) > dHorzArray(7) - (vPave1Depth + vPave2Depth + vBaseDepth) / (dSlope3 - dS1Right) Then
            dHorzArray(32) = dHorzArray(27)
            dVertArray(32) = dVertArray(7) + (vBaseExtension) * dS1Right
            bExistPoint32 = True
        End If

        ' Add points to corridorState.Points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        '----------------------------------------------------------------
        ' Add points with codes
        Dim oPointArray(0 To SumOfPoints) As Point
        Dim i As Integer
        For i = 1 To SumOfPoints
            If i = 11 And bExistPoint11 = False Then GoTo Endloop
            If i = 29 And bExistPoint29 = False Then GoTo Endloop
            If i = 30 And bExistPoint30 = False Then GoTo Endloop
            If i = 20 And bExistPoint20 = False Then GoTo Endloop
            If i = 31 And bExistPoint31 = False Then GoTo Endloop
            If i = 32 And bExistPoint32 = False Then GoTo Endloop
            oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i))
Endloop:
        Next

        '---------------------------------------------------------
        ' Create the subassembly links
        ' Fix defect 1322222: short links created overlapped with exist ones will be assigned codes of the exists.  

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkArray(0 To SumOfLinks) As Link
        Dim oLinkPointArray(1) As Point

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0)) : oLinkArray(1).Codes.TryAdd(sLinkCodeArray(1, 1))

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0)) : oLinkArray(2).Codes.TryAdd(sLinkCodeArray(2, 1))

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(3, 0)) : oLinkArray(3).Codes.TryAdd(sLinkCodeArray(3, 1))
        oLinkArray(3).Codes.TryAdd(Codes.Median.Code)

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(4, 0)) : oLinkArray(4).Codes.TryAdd(sLinkCodeArray(4, 1))
        oLinkArray(4).Codes.TryAdd(Codes.Ditch.Code)

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(5, 0)) : oLinkArray(5).Codes.TryAdd(sLinkCodeArray(5, 1))
        oLinkArray(5).Codes.TryAdd(Codes.Median.Code)

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0)) : oLinkArray(6).Codes.TryAdd(sLinkCodeArray(6, 1))

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(7, 0)) : oLinkArray(7).Codes.TryAdd(sLinkCodeArray(7, 1))

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(9)
        oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(9)
        oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(10, 0)) : oLinkArray(10).Codes.TryAdd(sLinkCodeArray(10, 1))

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0)) : oLinkArray(11).Codes.TryAdd(sLinkCodeArray(11, 1))

        ' left
        ' pave1
        oLinkPointArray(0) = oPointArray(12)
        oLinkPointArray(1) = oPointArray(13)
        oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
        ' if point11 exist, need link13
        If bExistPoint11 = True Then
            oLinkPointArray(0) = oPointArray(11)
            oLinkPointArray(1) = oPointArray(13)
            oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        ' pave2
        oLinkPointArray(0) = oPointArray(12)
        oLinkPointArray(1) = oPointArray(14)
        oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
        oLinkPointArray(0) = oPointArray(15)
        oLinkPointArray(1) = oPointArray(16)
        oLinkArray(15) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
        ' if point29 exist, link16 is created  between point16 & point29, else between point14 & point16
        If bExistPoint29 = True Then
            oLinkPointArray(0) = oPointArray(16)
            oLinkPointArray(1) = oPointArray(29)
            oLinkArray(16) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            oLinkPointArray(0) = oPointArray(14)
            oLinkPointArray(1) = oPointArray(16)
            oLinkArray(16) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        ' base
        oLinkPointArray(0) = oPointArray(15)
        oLinkPointArray(1) = oPointArray(17)
        oLinkArray(17) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
        oLinkPointArray(0) = oPointArray(18)
        oLinkPointArray(1) = oPointArray(19)
        oLinkArray(18) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(18, 0))
        ' if point30 exist, link19 is created  between point19 & point30, else between point17 & point19
        If bExistPoint30 = True Then
            oLinkPointArray(0) = oPointArray(19)
            oLinkPointArray(1) = oPointArray(30)
            oLinkArray(19) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            oLinkPointArray(0) = oPointArray(17)
            oLinkPointArray(1) = oPointArray(19)
            oLinkArray(19) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        ' right
        ' pave1
        oLinkPointArray(0) = oPointArray(22)
        oLinkPointArray(1) = oPointArray(23)
        oLinkArray(20) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
        ' if point29 exist, link21 is created  between point20 & point22
        If bExistPoint20 = True Then
            oLinkPointArray(0) = oPointArray(20)
            oLinkPointArray(1) = oPointArray(22)
            oLinkArray(21) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        ' pave2
        oLinkPointArray(0) = oPointArray(21)
        oLinkPointArray(1) = oPointArray(23)
        oLinkArray(22) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
        oLinkPointArray(0) = oPointArray(25)
        oLinkPointArray(1) = oPointArray(26)
        oLinkArray(23) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
        ' if point31 exist, link24 is created  between point25 & point31, else between point21 & point25
        If bExistPoint31 = True Then
            oLinkPointArray(0) = oPointArray(25)
            oLinkPointArray(1) = oPointArray(31)
            oLinkArray(24) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            oLinkPointArray(0) = oPointArray(21)
            oLinkPointArray(1) = oPointArray(25)
            oLinkArray(24) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        ' base
        oLinkPointArray(0) = oPointArray(24)
        oLinkPointArray(1) = oPointArray(26)
        oLinkArray(25) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
        oLinkPointArray(0) = oPointArray(27)
        oLinkPointArray(1) = oPointArray(28)
        oLinkArray(26) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(26, 0))
        ' if point32 exist, link27 is created  between point27 & point32, else between point24 & point27
        If bExistPoint32 = True Then
            oLinkPointArray(0) = oPointArray(27)
            oLinkPointArray(1) = oPointArray(32)
            oLinkArray(27) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            oLinkPointArray(0) = oPointArray(24)
            oLinkPointArray(1) = oPointArray(27)
            oLinkArray(27) = oCorridorLinks.Add(oLinkPointArray, "")
        End If


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes


        ' Shape1 Left
        Dim oLinks1Left() As Link
        ' if point11 does not exist, this shape contains three links, else contain four links
        If bExistPoint11 = False Then
            ReDim oLinks1Left(3)
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(2)
            oLinks1Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
            oLinks1Left(0).Codes.TryAdd(sLinkCodeArray(1, 1))
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(13)
            oLinks1Left(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks1Left(1).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(13)
            oLinkPointArray(1) = oPointArray(12)
            oLinks1Left(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
            oLinkPointArray(0) = oPointArray(12)
            oLinkPointArray(1) = oPointArray(1)
            oLinks1Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            ReDim oLinks1Left(4)
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(2)
            oLinks1Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
            oLinks1Left(0).Codes.TryAdd(sLinkCodeArray(1, 1))
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(11)
            oLinks1Left(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks1Left(1).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(11)
            oLinkPointArray(1) = oPointArray(13)
            oLinks1Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(13)
            oLinkPointArray(1) = oPointArray(12)
            oLinks1Left(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
            oLinkPointArray(0) = oPointArray(12)
            oLinkPointArray(1) = oPointArray(1)
            oLinks1Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        corridorShapes.Add(oLinks1Left, sShapeCodeArray(1))

        ' Shape2 Left
        Dim oLinks2Left() As Link
        ' if point29 does not exist, this shape contains four links, else contain five links
        If bExistPoint29 = False Then
            ReDim oLinks2Left(3)
            oLinkPointArray(0) = oPointArray(12)
            oLinkPointArray(1) = oPointArray(14)
            oLinks2Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
            oLinkPointArray(0) = oPointArray(14)
            oLinkPointArray(1) = oPointArray(16)
            oLinks2Left(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks2Left(1).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(16)
            oLinkPointArray(1) = oPointArray(15)
            oLinks2Left(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
            oLinkPointArray(0) = oPointArray(15)
            oLinkPointArray(1) = oPointArray(12)
            oLinks2Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            ReDim oLinks2Left(4)
            oLinkPointArray(0) = oPointArray(12)
            oLinkPointArray(1) = oPointArray(14)
            oLinks2Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
            oLinkPointArray(0) = oPointArray(14)
            oLinkPointArray(1) = oPointArray(29)
            oLinks2Left(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks2Left(1).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(29)
            oLinkPointArray(1) = oPointArray(16)
            oLinks2Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(16)
            oLinkPointArray(1) = oPointArray(15)
            oLinks2Left(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
            oLinkPointArray(0) = oPointArray(15)
            oLinkPointArray(1) = oPointArray(12)
            oLinks2Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        corridorShapes.Add(oLinks2Left, sShapeCodeArray(2))

        ' Shape3 Left
        Dim oLinks3Left() As Link
        ' if point30 does not exist, this shape contains four links, else contain five links
        If bExistPoint30 = False Then
            ReDim oLinks3Left(3)
            oLinkPointArray(0) = oPointArray(15)
            oLinkPointArray(1) = oPointArray(17)
            oLinks3Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
            oLinkPointArray(0) = oPointArray(17)
            oLinkPointArray(1) = oPointArray(19)
            oLinks3Left(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks3Left(1).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(19)
            oLinkPointArray(1) = oPointArray(18)
            oLinks3Left(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(18, 0))
            oLinkPointArray(0) = oPointArray(18)
            oLinkPointArray(1) = oPointArray(15)
            oLinks3Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            ReDim oLinks3Left(4)
            oLinkPointArray(0) = oPointArray(15)
            oLinkPointArray(1) = oPointArray(17)
            oLinks3Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
            oLinkPointArray(0) = oPointArray(17)
            oLinkPointArray(1) = oPointArray(30)
            oLinks3Left(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks3Left(1).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(30)
            oLinkPointArray(1) = oPointArray(19)
            oLinks3Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(19)
            oLinkPointArray(1) = oPointArray(18)
            oLinks3Left(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(18, 0))
            oLinkPointArray(0) = oPointArray(18)
            oLinkPointArray(1) = oPointArray(15)
            oLinks3Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        corridorShapes.Add(oLinks3Left, sShapeCodeArray(3))

        ' Shape4 Left
        Dim oLinks4Left() As Link
        ' if point30 exists, this shape contains 5 links
        ' else if point29 exists, this shape contains 7 links
        ' else if point11 exists, this shape contains 8 links
        ' else, this shape contains 9 links
        If bExistPoint30 = True Then
            ReDim oLinks4Left(4)
            oLinkPointArray(0) = oPointArray(18)
            oLinkPointArray(1) = oPointArray(19)
            oLinks4Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(18, 0))
            oLinkPointArray(0) = oPointArray(19)
            oLinkPointArray(1) = oPointArray(30)
            oLinks4Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(30)
            oLinkPointArray(1) = oPointArray(3)
            oLinks4Left(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks4Left(2).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(9)
            oLinks4Left(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(10, 0))
            oLinks4Left(3).Codes.TryAdd(sLinkCodeArray(10, 1))
            oLinkPointArray(0) = oPointArray(9)
            oLinkPointArray(1) = oPointArray(18)
            oLinks4Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
        ElseIf bExistPoint29 = True Then
            ReDim oLinks4Left(6)
            oLinkPointArray(0) = oPointArray(18)
            oLinkPointArray(1) = oPointArray(19)
            oLinks4Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(18, 0))
            oLinkPointArray(0) = oPointArray(19)
            oLinkPointArray(1) = oPointArray(17)
            oLinks4Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(17)
            oLinkPointArray(1) = oPointArray(16)
            oLinks4Left(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
            oLinkPointArray(0) = oPointArray(16)
            oLinkPointArray(1) = oPointArray(29)
            oLinks4Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(29)
            oLinkPointArray(1) = oPointArray(3)
            oLinks4Left(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks4Left(4).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(9)
            oLinks4Left(5) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(10, 0))
            oLinks4Left(5).Codes.TryAdd(sLinkCodeArray(10, 1))
            oLinkPointArray(0) = oPointArray(9)
            oLinkPointArray(1) = oPointArray(18)
            oLinks4Left(6) = oCorridorLinks.Add(oLinkPointArray, "")
        ElseIf bExistPoint11 = False Then
            ReDim oLinks4Left(7)
            oLinkPointArray(0) = oPointArray(18)
            oLinkPointArray(1) = oPointArray(19)
            oLinks4Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(18, 0))
            oLinkPointArray(0) = oPointArray(19)
            oLinkPointArray(1) = oPointArray(17)
            oLinks4Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(17)
            oLinkPointArray(1) = oPointArray(16)
            oLinks4Left(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
            oLinkPointArray(0) = oPointArray(16)
            oLinkPointArray(1) = oPointArray(14)
            oLinks4Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(14)
            oLinkPointArray(1) = oPointArray(13)
            oLinks4Left(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
            oLinkPointArray(0) = oPointArray(13)
            oLinkPointArray(1) = oPointArray(3)
            oLinks4Left(5) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks4Left(5).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(9)
            oLinks4Left(6) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(10, 0))
            oLinks4Left(6).Codes.TryAdd(sLinkCodeArray(10, 1))
            oLinkPointArray(0) = oPointArray(9)
            oLinkPointArray(1) = oPointArray(18)
            oLinks4Left(7) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            ReDim oLinks4Left(8)
            oLinkPointArray(0) = oPointArray(18)
            oLinkPointArray(1) = oPointArray(19)
            oLinks4Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(18, 0))
            oLinkPointArray(0) = oPointArray(19)
            oLinkPointArray(1) = oPointArray(17)
            oLinks4Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(17)
            oLinkPointArray(1) = oPointArray(16)
            oLinks4Left(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
            oLinkPointArray(0) = oPointArray(16)
            oLinkPointArray(1) = oPointArray(14)
            oLinks4Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(14)
            oLinkPointArray(1) = oPointArray(13)
            oLinks4Left(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
            oLinkPointArray(0) = oPointArray(13)
            oLinkPointArray(1) = oPointArray(11)
            oLinks4Left(5) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(11)
            oLinkPointArray(1) = oPointArray(3)
            oLinks4Left(6) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinks4Left(6).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(9)
            oLinks4Left(7) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(10, 0))
            oLinks4Left(7).Codes.TryAdd(sLinkCodeArray(10, 1))
            oLinkPointArray(0) = oPointArray(9)
            oLinkPointArray(1) = oPointArray(18)
            oLinks4Left(8) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        corridorShapes.Add(oLinks4Left, sShapeCodeArray(4))

        ' Shape5 Left
        ' Shape6 Left
        ' In some case when point29 or point 30 or point11 exists, one or two other shapes isolated maybe appear, so need shape5 & shape6 which not explain in specifications
        Dim oLinks5Left() As Link
        Dim oLinks6Left() As Link
        If bExistPoint30 = True Then
            If bExistPoint29 = True Then
                ' 5
                If (oPointArray(29).Elevation <> oPointArray(16).Elevation) Or (oPointArray(29).Offset <> oPointArray(16).Offset) Then
                    ReDim oLinks5Left(2)
                    oLinkPointArray(0) = oPointArray(29)
                    oLinkPointArray(1) = oPointArray(17)
                    oLinks5Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
                    oLinks5Left(0).Codes.TryAdd(sLinkCodeArray(2, 1))
                    oLinkPointArray(0) = oPointArray(17)
                    oLinkPointArray(1) = oPointArray(16)
                    oLinks5Left(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
                    oLinkPointArray(0) = oPointArray(16)
                    oLinkPointArray(1) = oPointArray(29)
                    oLinks5Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
                    corridorShapes.Add(oLinks5Left, sShapeCodeArray(5))
                End If
                ' 6
                If bExistPoint11 = True Then
                    ReDim oLinks6Left(2)
                    oLinkPointArray(0) = oPointArray(11)
                    oLinkPointArray(1) = oPointArray(14)
                    oLinks6Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
                    oLinks6Left(0).Codes.TryAdd(sLinkCodeArray(2, 1))
                    oLinkPointArray(0) = oPointArray(14)
                    oLinkPointArray(1) = oPointArray(13)
                    oLinks6Left(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
                    oLinkPointArray(0) = oPointArray(13)
                    oLinkPointArray(1) = oPointArray(11)
                    oLinks6Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
                    corridorShapes.Add(oLinks6Left, sShapeCodeArray(6))
                End If
            Else
                If bExistPoint11 = True Then
                    ' 5
                    ReDim oLinks5Left(4)
                    oLinkPointArray(0) = oPointArray(17)
                    oLinkPointArray(1) = oPointArray(16)
                    oLinks5Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
                    oLinkPointArray(0) = oPointArray(16)
                    oLinkPointArray(1) = oPointArray(14)
                    oLinks5Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(14)
                    oLinkPointArray(1) = oPointArray(13)
                    oLinks5Left(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
                    oLinkPointArray(0) = oPointArray(13)
                    oLinkPointArray(1) = oPointArray(11)
                    oLinks5Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(11)
                    oLinkPointArray(1) = oPointArray(17)
                    oLinks5Left(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
                    oLinks5Left(4).Codes.TryAdd(sLinkCodeArray(2, 1))
                Else
                    ' 5
                    ReDim oLinks5Left(3)
                    oLinkPointArray(0) = oPointArray(17)
                    oLinkPointArray(1) = oPointArray(16)
                    oLinks5Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(17, 0))
                    oLinkPointArray(0) = oPointArray(16)
                    oLinkPointArray(1) = oPointArray(14)
                    oLinks5Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(14)
                    oLinkPointArray(1) = oPointArray(13)
                    oLinks5Left(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
                    oLinkPointArray(0) = oPointArray(13)
                    oLinkPointArray(1) = oPointArray(17)
                    oLinks5Left(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
                    oLinks5Left(3).Codes.TryAdd(sLinkCodeArray(2, 1))
                End If
                corridorShapes.Add(oLinks5Left, sShapeCodeArray(5))
            End If
        ElseIf bExistPoint29 = True Then
            If bExistPoint11 = True Then
                ReDim oLinks6Left(2)
                oLinkPointArray(0) = oPointArray(11)
                oLinkPointArray(1) = oPointArray(14)
                oLinks6Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
                oLinks6Left(0).Codes.TryAdd(sLinkCodeArray(2, 1))
                oLinkPointArray(0) = oPointArray(14)
                oLinkPointArray(1) = oPointArray(13)
                oLinks6Left(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))
                oLinkPointArray(0) = oPointArray(13)
                oLinkPointArray(1) = oPointArray(11)
                oLinks6Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
                corridorShapes.Add(oLinks6Left, sShapeCodeArray(5))
            End If
        End If

        ' Shape1 Right
        Dim oLinks1Right() As Link
        ' if point20 does not exist, this shape contains four links, else contain five links
        If bExistPoint20 = False Then
            ReDim oLinks1Right(3)
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(8)
            oLinks1Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(7, 0))
            oLinks1Right(0).Codes.TryAdd(sLinkCodeArray(7, 1))
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(23)
            oLinks1Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(23)
            oLinkPointArray(1) = oPointArray(22)
            oLinks1Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
            oLinkPointArray(0) = oPointArray(22)
            oLinkPointArray(1) = oPointArray(7)
            oLinks1Right(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks1Right(3).Codes.TryAdd(sLinkCodeArray(6, 1))
        Else
            ReDim oLinks1Right(4)
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(8)
            oLinks1Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(7, 0))
            oLinks1Right(0).Codes.TryAdd(sLinkCodeArray(7, 1))
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(23)
            oLinks1Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(23)
            oLinkPointArray(1) = oPointArray(22)
            oLinks1Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
            oLinkPointArray(0) = oPointArray(22)
            oLinkPointArray(1) = oPointArray(20)
            oLinks1Right(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(20)
            oLinkPointArray(1) = oPointArray(7)
            oLinks1Right(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks1Right(4).Codes.TryAdd(sLinkCodeArray(6, 1))
        End If
        corridorShapes.Add(oLinks1Right, sShapeCodeArray(7))

        ' Shape2 Right
        Dim oLinks2Right() As Link
        ' if point31 does not exist, this shape contains four links, else contain five links
        If bExistPoint31 = False Then
            ReDim oLinks2Right(3)
            oLinkPointArray(0) = oPointArray(21)
            oLinkPointArray(1) = oPointArray(23)
            oLinks2Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
            oLinkPointArray(0) = oPointArray(23)
            oLinkPointArray(1) = oPointArray(26)
            oLinks2Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(26)
            oLinkPointArray(1) = oPointArray(25)
            oLinks2Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
            oLinkPointArray(0) = oPointArray(25)
            oLinkPointArray(1) = oPointArray(21)
            oLinks2Right(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks2Right(3).Codes.TryAdd(sLinkCodeArray(6, 1))
        Else
            ReDim oLinks2Right(4)
            oLinkPointArray(0) = oPointArray(21)
            oLinkPointArray(1) = oPointArray(23)
            oLinks2Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
            oLinkPointArray(0) = oPointArray(23)
            oLinkPointArray(1) = oPointArray(26)
            oLinks2Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(26)
            oLinkPointArray(1) = oPointArray(25)
            oLinks2Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
            oLinkPointArray(0) = oPointArray(25)
            oLinkPointArray(1) = oPointArray(31)
            oLinks2Right(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(31)
            oLinkPointArray(1) = oPointArray(21)
            oLinks2Right(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks2Right(4).Codes.TryAdd(sLinkCodeArray(6, 1))
        End If
        corridorShapes.Add(oLinks2Right, sShapeCodeArray(8))

        ' Shape3 Right
        Dim oLinks3Right() As Link
        ' if point32 does not exist, this shape contains four links, else contain five links
        If bExistPoint32 = False Then
            ReDim oLinks3Right(3)
            oLinkPointArray(0) = oPointArray(24)
            oLinkPointArray(1) = oPointArray(26)
            oLinks3Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
            oLinkPointArray(0) = oPointArray(26)
            oLinkPointArray(1) = oPointArray(28)
            oLinks3Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(28)
            oLinkPointArray(1) = oPointArray(27)
            oLinks3Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(26, 0))
            oLinkPointArray(0) = oPointArray(27)
            oLinkPointArray(1) = oPointArray(24)
            oLinks3Right(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks3Right(3).Codes.TryAdd(sLinkCodeArray(6, 1))
        Else
            ReDim oLinks3Right(4)
            oLinkPointArray(0) = oPointArray(24)
            oLinkPointArray(1) = oPointArray(26)
            oLinks3Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
            oLinkPointArray(0) = oPointArray(26)
            oLinkPointArray(1) = oPointArray(28)
            oLinks3Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(28)
            oLinkPointArray(1) = oPointArray(27)
            oLinks3Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(26, 0))
            oLinkPointArray(0) = oPointArray(27)
            oLinkPointArray(1) = oPointArray(32)
            oLinks3Right(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(32)
            oLinkPointArray(1) = oPointArray(24)
            oLinks3Right(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks3Right(4).Codes.TryAdd(sLinkCodeArray(6, 1))
        End If
        corridorShapes.Add(oLinks3Right, sShapeCodeArray(9))

        ' Shape4 Right
        Dim oLinks4Right() As Link
        ' if point32 exists, this shape contains 5 links
        ' else if point31 exists, this shape contains 7 links
        ' else if point20 exists, this shape contains 8 links
        ' else this shape contains 9 links
        If bExistPoint32 = True Then
            ReDim oLinks4Right(4)
            oLinkPointArray(0) = oPointArray(27)
            oLinkPointArray(1) = oPointArray(28)
            oLinks4Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(26, 0))
            oLinkPointArray(0) = oPointArray(28)
            oLinkPointArray(1) = oPointArray(10)
            oLinks4Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(10)
            oLinkPointArray(1) = oPointArray(6)
            oLinks4Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0))
            oLinks4Right(2).Codes.TryAdd(sLinkCodeArray(11, 1))
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(32)
            oLinks4Right(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks4Right(3).Codes.TryAdd(sLinkCodeArray(6, 1))
            oLinkPointArray(0) = oPointArray(32)
            oLinkPointArray(1) = oPointArray(27)
            oLinks4Right(4) = oCorridorLinks.Add(oLinkPointArray, "")
        ElseIf bExistPoint31 = True Then
            ReDim oLinks4Right(6)
            oLinkPointArray(0) = oPointArray(27)
            oLinkPointArray(1) = oPointArray(28)
            oLinks4Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(26, 0))
            oLinkPointArray(0) = oPointArray(28)
            oLinkPointArray(1) = oPointArray(10)
            oLinks4Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(10)
            oLinkPointArray(1) = oPointArray(6)
            oLinks4Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0))
            oLinks4Right(2).Codes.TryAdd(sLinkCodeArray(11, 1))
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(31)
            oLinks4Right(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks4Right(3).Codes.TryAdd(sLinkCodeArray(6, 1))
            oLinkPointArray(0) = oPointArray(31)
            oLinkPointArray(1) = oPointArray(25)
            oLinks4Right(4) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(25)
            oLinkPointArray(1) = oPointArray(24)
            oLinks4Right(5) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
            oLinkPointArray(0) = oPointArray(24)
            oLinkPointArray(1) = oPointArray(27)
            oLinks4Right(6) = oCorridorLinks.Add(oLinkPointArray, "")
        ElseIf bExistPoint20 = False Then
            ReDim oLinks4Right(7)
            oLinkPointArray(0) = oPointArray(27)
            oLinkPointArray(1) = oPointArray(28)
            oLinks4Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(26, 0))
            oLinkPointArray(0) = oPointArray(28)
            oLinkPointArray(1) = oPointArray(10)
            oLinks4Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(10)
            oLinkPointArray(1) = oPointArray(6)
            oLinks4Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0))
            oLinks4Right(2).Codes.TryAdd(sLinkCodeArray(11, 1))
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(22)
            oLinks4Right(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks4Right(3).Codes.TryAdd(sLinkCodeArray(6, 1))
            oLinkPointArray(0) = oPointArray(22)
            oLinkPointArray(1) = oPointArray(21)
            oLinks4Right(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
            oLinkPointArray(0) = oPointArray(21)
            oLinkPointArray(1) = oPointArray(25)
            oLinks4Right(5) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(25)
            oLinkPointArray(1) = oPointArray(24)
            oLinks4Right(6) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
            oLinkPointArray(0) = oPointArray(24)
            oLinkPointArray(1) = oPointArray(27)
            oLinks4Right(7) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            ReDim oLinks4Right(8)
            oLinkPointArray(0) = oPointArray(27)
            oLinkPointArray(1) = oPointArray(28)
            oLinks4Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(26, 0))
            oLinkPointArray(0) = oPointArray(28)
            oLinkPointArray(1) = oPointArray(10)
            oLinks4Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(10)
            oLinkPointArray(1) = oPointArray(6)
            oLinks4Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0))
            oLinks4Right(2).Codes.TryAdd(sLinkCodeArray(11, 1))
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(20)
            oLinks4Right(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
            oLinks4Right(3).Codes.TryAdd(sLinkCodeArray(6, 1))
            oLinkPointArray(0) = oPointArray(20)
            oLinkPointArray(1) = oPointArray(22)
            oLinks4Right(4) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(22)
            oLinkPointArray(1) = oPointArray(21)
            oLinks4Right(5) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
            oLinkPointArray(0) = oPointArray(21)
            oLinkPointArray(1) = oPointArray(25)
            oLinks4Right(6) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(25)
            oLinkPointArray(1) = oPointArray(24)
            oLinks4Right(7) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
            oLinkPointArray(0) = oPointArray(24)
            oLinkPointArray(1) = oPointArray(27)
            oLinks4Right(8) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        corridorShapes.Add(oLinks4Right, sShapeCodeArray(10))

        ' Shape5 Right
        ' Shape6 Right
        Dim oLinks5Right() As Link
        Dim oLinks6Right() As Link
        ' In some case when point32 or point 31 or point20 exists, one or two other shapes isolated maybe appear, so need shape5 & shape6 which not explain in specifications
        If bExistPoint32 = True Then
            If bExistPoint31 = True Then
                ' 5
                If (oPointArray(31).Elevation <> oPointArray(25).Elevation) Or (oPointArray(31).Offset <> oPointArray(25).Offset) Then
                    ReDim oLinks5Right(2)
                    oLinkPointArray(0) = oPointArray(31)
                    oLinkPointArray(1) = oPointArray(24)
                    oLinks5Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
                    oLinks5Right(0).Codes.TryAdd(sLinkCodeArray(6, 1))
                    oLinkPointArray(0) = oPointArray(24)
                    oLinkPointArray(1) = oPointArray(25)
                    oLinks5Right(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
                    oLinkPointArray(0) = oPointArray(25)
                    oLinkPointArray(1) = oPointArray(31)
                    oLinks5Right(2) = oCorridorLinks.Add(oLinkPointArray, "")
                    corridorShapes.Add(oLinks5Right, sShapeCodeArray(11))
                End If
                ' 6
                If bExistPoint20 = True Then
                    ReDim oLinks6Right(2)
                    oLinkPointArray(0) = oPointArray(20)
                    oLinkPointArray(1) = oPointArray(21)
                    oLinks6Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
                    oLinks6Right(0).Codes.TryAdd(sLinkCodeArray(6, 1))
                    oLinkPointArray(0) = oPointArray(21)
                    oLinkPointArray(1) = oPointArray(22)
                    oLinks6Right(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
                    oLinkPointArray(0) = oPointArray(22)
                    oLinkPointArray(1) = oPointArray(20)
                    oLinks6Right(2) = oCorridorLinks.Add(oLinkPointArray, "")
                    corridorShapes.Add(oLinks6Right, sShapeCodeArray(12))
                End If
            Else
                If bExistPoint20 = True Then
                    ' 5
                    ReDim oLinks5Right(4)
                    oLinkPointArray(0) = oPointArray(24)
                    oLinkPointArray(1) = oPointArray(25)
                    oLinks5Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
                    oLinkPointArray(0) = oPointArray(25)
                    oLinkPointArray(1) = oPointArray(21)
                    oLinks5Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(21)
                    oLinkPointArray(1) = oPointArray(22)
                    oLinks5Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
                    oLinkPointArray(0) = oPointArray(22)
                    oLinkPointArray(1) = oPointArray(20)
                    oLinks5Right(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(20)
                    oLinkPointArray(1) = oPointArray(24)
                    oLinks5Right(4) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
                    oLinks5Right(4).Codes.TryAdd(sLinkCodeArray(6, 1))
                Else
                    ' 5
                    ReDim oLinks5Right(3)
                    oLinkPointArray(0) = oPointArray(24)
                    oLinkPointArray(1) = oPointArray(25)
                    oLinks5Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))
                    oLinkPointArray(0) = oPointArray(25)
                    oLinkPointArray(1) = oPointArray(21)
                    oLinks5Right(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(21)
                    oLinkPointArray(1) = oPointArray(22)
                    oLinks5Right(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
                    oLinkPointArray(0) = oPointArray(22)
                    oLinkPointArray(1) = oPointArray(24)
                    oLinks5Right(3) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
                    oLinks5Right(3).Codes.TryAdd(sLinkCodeArray(6, 1))
                End If
                corridorShapes.Add(oLinks5Right, sShapeCodeArray(11))
            End If
        ElseIf bExistPoint31 = True Then
            If bExistPoint20 = True Then
                ReDim oLinks6Right(2)
                oLinkPointArray(0) = oPointArray(20)
                oLinkPointArray(1) = oPointArray(21)
                oLinks6Right(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
                oLinks6Right(0).Codes.TryAdd(sLinkCodeArray(6, 1))
                oLinkPointArray(0) = oPointArray(21)
                oLinkPointArray(1) = oPointArray(22)
                oLinks6Right(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))
                oLinkPointArray(0) = oPointArray(22)
                oLinkPointArray(1) = oPointArray(20)
                oLinks6Right(2) = oCorridorLinks.Add(oLinkPointArray, "")
                corridorShapes.Add(oLinks6Right, sShapeCodeArray(11))
            End If
        End If

        If vCenterlinePivot = Utilities.ITrue Then
            'to indicate that this SA is using SE but doesn't support AOR calculation when pivoting about center
            Utilities.SetSEAORUnsupportedTag(corridorState)
        Else
            Utilities.ClearSEAORUnsupportedTag(corridorState)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("DitchWidth", vDitchWidth)
        oParamsLong.Add("HoldDitchSlopes", vHoldDitchSlopes)
        oParamsLong.Add("CenterlinePivot", vCenterlinePivot)
        oParamsDouble.Add("LeftMedianWidth", vLeftMedianWidth + vLeftTurnLaneWidth) ''
        oParamsDouble.Add("RightMedianWidth", vRightMedianWidth + vRightTurnLaneWidth) ''
        oParamsDouble.Add("PavedShoulderWidth", vPavedShoulderWidth)
        oParamsDouble.Add("Pave1Extension", vPave1Extension)
        oParamsDouble.Add("Pave2Extension", vPave2Extension)
        oParamsDouble.Add("BaseExtension", vBaseExtension)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)
        oParamsDouble.Add("LeftTurnLaneWidth", vLeftTurnLaneWidth)
        oParamsDouble.Add("RightTurnLaneWidth", vRightTurnLaneWidth)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert tangent value(1:n) to cotangent value
            vDitchSlope = 1 / vDitchSlope
        End If
        ' Note: Since the DitchSlope may be different between
        '       the left side and the right side, so I just use
        '       the default value here
        oParamsDouble.Add("DitchSlope", vDitchSlope)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray() As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        ''*********************************************************
        'On Error GoTo ErrorHandler

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)
        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If

        sPointCodeArray(2) = Codes.EPS.Code
        sPointCodeArray(7) = Codes.EPS.Code
        sPointCodeArray(3) = Codes.DaylightSub.Code
        sPointCodeArray(6) = Codes.DaylightSub.Code
        sPointCodeArray(4) = Codes.LMedDitch.Code
        sPointCodeArray(5) = Codes.RMedDitch.Code
        sPointCodeArray(13) = Codes.EPSPave1.Code
        sPointCodeArray(16) = Codes.EPSPave2.Code
        sPointCodeArray(19) = Codes.EPSBase.Code
        sPointCodeArray(22) = Codes.EPSPave1.Code
        sPointCodeArray(25) = Codes.EPSPave2.Code
        sPointCodeArray(27) = Codes.EPSBase.Code

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Pave.Code
        sLinkCodeArray(2, 0) = Codes.Top.Code
        sLinkCodeArray(2, 1) = Codes.Gravel.Code
        sLinkCodeArray(3, 0) = Codes.Top.Code
        sLinkCodeArray(3, 1) = Codes.Datum.Code
        sLinkCodeArray(4, 0) = Codes.Top.Code
        sLinkCodeArray(4, 1) = Codes.Datum.Code
        sLinkCodeArray(5, 0) = Codes.Top.Code
        sLinkCodeArray(5, 1) = Codes.Datum.Code
        sLinkCodeArray(6, 0) = Codes.Top.Code
        sLinkCodeArray(6, 1) = Codes.Gravel.Code
        sLinkCodeArray(7, 0) = Codes.Top.Code
        sLinkCodeArray(7, 1) = Codes.Pave.Code
        sLinkCodeArray(10, 0) = Codes.Datum.Code
        sLinkCodeArray(10, 1) = Codes.SubBase.Code
        sLinkCodeArray(11, 0) = Codes.Datum.Code
        sLinkCodeArray(11, 1) = Codes.SubBase.Code
        sLinkCodeArray(14, 0) = Codes.Pave1.Code
        sLinkCodeArray(17, 0) = Codes.Pave2.Code
        sLinkCodeArray(18, 0) = Codes.Base.Code
        sLinkCodeArray(22, 0) = Codes.Pave1.Code
        sLinkCodeArray(25, 0) = Codes.Pave2.Code
        sLinkCodeArray(26, 0) = Codes.Base.Code

        sShapeCodeArray(1) = Codes.Pave1.Code
        sShapeCodeArray(2) = Codes.Pave2.Code
        sShapeCodeArray(3) = Codes.Base.Code
        sShapeCodeArray(4) = Codes.SubBase.Code
        sShapeCodeArray(5) = Codes.Gravel.Code
        sShapeCodeArray(6) = Codes.Gravel.Code
        sShapeCodeArray(7) = Codes.Pave1.Code
        sShapeCodeArray(8) = Codes.Pave2.Code
        sShapeCodeArray(9) = Codes.Base.Code
        sShapeCodeArray(10) = Codes.SubBase.Code
        sShapeCodeArray(11) = Codes.Gravel.Code
        sShapeCodeArray(12) = Codes.Gravel.Code

    End Sub
End Class
