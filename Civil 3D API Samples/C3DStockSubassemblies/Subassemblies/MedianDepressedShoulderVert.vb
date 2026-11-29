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



Public Class MedianDepressedShoulderVert
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: MedianDepressedShoulderVert
    '
    '   Description: creating a cross-sectional representation of a depressed median with inside shoulders,
    '                using vertical termination of shoulder subbase.  It supports superelevation pivoting about
    '                the attachment point at the centerline, or about the attachment point elevation at
    '                the inside edges-of-traveled-way.  The pavement structure on the paved portions of
    '                the shoulder follow the standards described under Pavement Structure of Paved Sections.
    '
    ' Logical Names: Name                Type       Optional   Default value    Description
    '                --------------------------------------------------------------
    '                Ditch Slope         Profile    yes        none             Profile of the bottom of ditch
    '                Left Median Width   Alignment  yes        none             Alignment at the left inside edge of traveled way
    '                Right Median Width  Alignment  yes        none             Alignment at the right inside edge of traveled way
    '
    '    Parameters: Name                    Type    Optional    Default Value    Description
    '                ---------------------------------------------------------------------------
    '                DitchWidth              double  yes         2.0              Ditch Width
    '                DitchSlope              double  yes         0.25              Ditch Slope
    '                HoldDitchSlope          long    yes         False            Hold Ditch Slope
    '                CenterlinePivot         long    yes         False            Centerline Pivot
    '                LeftMedianWidth         double  yes         22.0             Left Median Width
    '                RightMedianWidth        double  yes         22.0             Right Median Width
    '                PavedShoulderWidth      double  yes         2.0              Paved Shoulder Width
    '                UnpavedShoulderWidth    double  yes         4.0              Unpaved Shoulder Width
    '                UnpavedShoulderSlope    double  yes         -0.06 (-6%)             Unpaved Shoulder Slope
    '                Pave1Depth              double  yes         0.083            Pave1 Depth
    '                Pave2Depth              double  yes         0.083            Pave2 Depth
    '                BaseDepth               double  yes         0.333            Base Depth
    '                SubbaseDepth            double  yes         1.0              Subbase Depth
    '                LeftTurnLaneWidth       double  yes         0.0              Left Turn Lane Width
    '                RightTurnLaneWidth      double  yes         0.0              Right Turn Lane Width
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
    Private Const UnpavedShoulderWidthDefault = 4.0#
    Private Const UnpavedShoulderSlopeDefault = -0.06
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.333
    Private Const SubbaseDepthDefault = 1.0#
    Private Const LeftTurnLaneWidthDefault = 0.0#
    Private Const RightTurnLaneWidthDefault = 0.0#

    Private Const SumOfPoints = 24
    Private Const SumOfLinks = 31
    Private Const SumOfShapes = 8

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
        oParamLong.DisplayName = "4590"

        oParamLong = oParamsLong.Add("Left Median Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "4591"

        oParamLong = oParamsLong.Add("Right Median Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "4592"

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
        oParamsDouble.Add("UnpavedShoulderWidth", UnpavedShoulderWidthDefault)
        oParamsDouble.Add("UnpavedShoulderSlope", UnpavedShoulderSlopeDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)
        oParamsDouble.Add("LeftTurnLaneWidth", LeftTurnLaneWidthDefault)
        oParamsDouble.Add("RightTurnLaneWidth", RightTurnLaneWidthDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the MedianDepressedShoulderVert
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
        ' MedianDepressedShoulderVert dimensions

        Dim vDitchWidth As Double
        Try
            vDitchWidth = oParamsDouble.Value("DitchWidth")
        Catch
            vDitchWidth = DitchWidthDefault
        End Try


        If vDitchWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DitchWidth", "MedianDepressedShoulderVert")
            vDitchWidth = DitchWidthDefault
        End If

        Dim vDitchSlope As Double
        Try
            vDitchSlope = oParamsDouble.Value("DitchSlope")
        Catch
            vDitchSlope = DitchSlopeDefault
        End Try


        If vDitchSlope < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SDitchlope", "MedianDepressedShoulderVert")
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftMedianWidth", "MedianDepressedShoulderVert")
            vLeftMedianWidth = LeftMedianWidthDefault
        End If

        Dim vRightMedianWidth As Double
        Try
            vRightMedianWidth = oParamsDouble.Value("RightMedianWidth")
        Catch
            vRightMedianWidth = RightMedianWidthDefault
        End Try


        If vRightMedianWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightMedianWidth", "MedianDepressedShoulderVert")
            vRightMedianWidth = RightMedianWidthDefault
        End If

        Dim vPavedShoulderWidth As Double
        Try
            vPavedShoulderWidth = oParamsDouble.Value("PavedShoulderWidth")
        Catch
            vPavedShoulderWidth = PavedShoulderWidthDefault
        End Try


        If vPavedShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "PavedShoulderWidth", "MedianDepressedShoulderVert")
            vPavedShoulderWidth = PavedShoulderWidthDefault
        End If

        Dim vUnpavedShoulderWidth As Double
        Try
            vUnpavedShoulderWidth = oParamsDouble.Value("UnpavedShoulderWidth")
        Catch
            vUnpavedShoulderWidth = UnpavedShoulderWidthDefault
        End Try


        If vUnpavedShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "UnpavedShoulderWidth", "MedianDepressedShoulderVert")
            vUnpavedShoulderWidth = UnpavedShoulderWidthDefault
        End If

        Dim vUnpavedShoulderSlope As Double
        Try
            vUnpavedShoulderSlope = oParamsDouble.Value("UnpavedShoulderSlope")
        Catch
            vUnpavedShoulderSlope = UnpavedShoulderSlopeDefault
        End Try


        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "MedianDepressedShoulderVert")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "MedianDepressedShoulderVert")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try


        If vBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "MedianDepressedShoulderVert")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try


        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "MedianDepressedShoulderVert")
            vSubbaseDepth = SubbaseDepthDefault
        End If

        Dim vLeftTurnLaneWidth As Double
        Try
            vLeftTurnLaneWidth = oParamsDouble.Value("LeftTurnLaneWidth")
        Catch
            vLeftTurnLaneWidth = LeftTurnLaneWidthDefault
        End Try


        If vLeftTurnLaneWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LeftTurnLaneWidth", "MedianDepressedShoulderVert")
            vLeftTurnLaneWidth = LeftTurnLaneWidthDefault
        End If

        Dim vRightTurnLaneWidth As Double
        Try
            vRightTurnLaneWidth = oParamsDouble.Value("RightTurnLaneWidth")
        Catch
            vRightTurnLaneWidth = RightTurnLaneWidthDefault
        End Try


        If vRightTurnLaneWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "RightTurnLaneWidth", "MedianDepressedShoulderVert")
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
            'convert %Slope to tangent value
            vUnpavedShoulderSlope = vUnpavedShoulderSlope / 100
        End If

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double


        '---------------------------------------------------------

        ' Get runtime logical assignment ("Left Median Width" & "Right Median Width")
        If corridorState.Mode = CorridorMode.Layout Then
        Else
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            'Dim oLeftLaneAlignment As IAeccAlignment
            Dim oLeftLaneOffsetTarget As WidthOffsetTarget = Nothing

            'Dim oRightLaneAlignment As IAeccAlignment
            Dim oRightLaneOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oLeftLaneOffsetTarget = oParamsOffsetTarget.Value("Left Median Width")
            Catch
                oLeftLaneOffsetTarget = Nothing
            End Try

            Try
                oRightLaneOffsetTarget = oParamsOffsetTarget.Value("Right Median Width")
            Catch
                oRightLaneOffsetTarget = Nothing
            End Try

            Dim dOffsetToThisAlignment As Double

            ' Get distance between the base alignment and the left alignment
            If oLeftLaneOffsetTarget Is Nothing Then
            Else
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oLeftLaneOffsetTarget, AlignmentSide.Left, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Median Width", "MedianDepressedShoulderVert")
                    dOffsetToThisAlignment = vLeftMedianWidth
                Else
                    dOffsetToThisAlignment = dOffsetToThisAlignment - oOrigin.Offset
                End If

                vLeftMedianWidth = Abs(dOffsetToThisAlignment)
                'vLeftTurnLaneWidth = vLeftMedianWidth - Abs(dOffsetToThisAlignment)
                ' Judge whether or not the left alignment is left to the base alignment
                If dOffsetToThisAlignment >= 0.0# Then
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftMedianWidth", "MedianDepressedShoulderVert")
                End If
            End If

            ' Get distance between the base alignment and the right alignment
            If oRightLaneOffsetTarget Is Nothing Then
            Else
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oRightLaneOffsetTarget, AlignmentSide.Right, dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Median Width", "MedianDepressedShoulderVert")
                    dOffsetToThisAlignment = vRightMedianWidth
                Else
                    dOffsetToThisAlignment = dOffsetToThisAlignment - oOrigin.Offset
                End If

                vRightMedianWidth = Abs(dOffsetToThisAlignment)
                'vRightTurnLaneWidth = vRightMedianWidth - Abs(dOffsetToThisAlignment)
                ' Judge whether or not the right alignment is right to the base alignment
                If dOffsetToThisAlignment <= 0.0# Then
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightMedianWidth", "MedianDepressedShoulderVert")
                End If
            End If

        End If

        ' Check pave shoulder width value
        If vPavedShoulderWidth + vUnpavedShoulderWidth + vLeftTurnLaneWidth > vLeftMedianWidth Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "LeftMedianWidth", "MedianDepressedShoulderVert")
        End If
        If vPavedShoulderWidth + vUnpavedShoulderWidth + vRightTurnLaneWidth > vRightMedianWidth Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "RightMedianWidth", "MedianDepressedShoulderVert")
        End If

        '
        vLeftMedianWidth = vLeftMedianWidth - vLeftTurnLaneWidth
        vRightMedianWidth = vRightMedianWidth - vRightTurnLaneWidth

        ' Get runtime logical assignment ("Ditch Slope")
        Dim bAdjustDitchSlope As Boolean
        bAdjustDitchSlope = False
        Dim dDitchBottomElevation As Double
        Dim oDitchBottomElevationTarget As SlopeElevationTarget = Nothing

        If corridorState.Mode = CorridorMode.Layout Then
        Else
            Try
                oDitchBottomElevationTarget = oParamsElevationTarget.Value("Ditch Slope")
            Catch
                oDitchBottomElevationTarget = Nothing
            End Try

            ' When oDitchBottomProfile is not nothing, then Should calculate dDitchBottomElevation by Profile "Ditch Slope"
            If oDitchBottomElevationTarget Is Nothing Then
            Else
                dDitchBottomElevation = oDitchBottomElevationTarget.GetElevation(oAlignmentId, corridorState.CurrentStation) - oOrigin.Elevation
                bAdjustDitchSlope = True
            End If
        End If

        ' Get Shoulder Slope
        Dim dSlope1 As Double ' Ditch Foreslope
        Dim dSlope2 As Double ' Unpaved Shoulder Slope
        Dim dSlope3 As Double ' Left Inside Superelevation Shoulder Slope
        Dim dSlope4 As Double ' Right Inside Superelevation Shoulder Slope
        Dim dSlope5 As Double ' Left Outside Lane Slope
        Dim dSlope6 As Double ' Righr Outside Lane Slope

        dSlope1 = -1.0# * vDitchSlope
        dSlope2 = vUnpavedShoulderSlope

        If corridorState.Mode = CorridorMode.Layout Then
            dSlope3 = -0.05
            dSlope4 = -0.05
            dSlope5 = -0.02
            dSlope6 = -0.02
        Else
            Try
                dSlope3 = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
            Catch
                dSlope3 = 0.05#
            End Try
            Try
                dSlope4 = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
            Catch
                dSlope4 = 0.05#
            End Try
            Try
                dSlope5 = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
            Catch
                dSlope5 = 0.02#
            End Try
            Try
                dSlope6 = oAlignment.GetCrossSlopeAtStation(corridorState.CurrentStation, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
            Catch
                dSlope6 = 0.02#
            End Try


        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dSlope2 = -dSlope2
            dSlope3 = -dSlope3
            dSlope4 = -dSlope4
            dSlope5 = -dSlope5
            dSlope6 = -dSlope6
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


        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(0 To SumOfPoints) As Double
        Dim dVertArray(0 To SumOfPoints) As Double

        If vCenterlinePivot = Utilities.ITrue Then
            dHorzArray(1) = -vLeftMedianWidth
            dVertArray(1) = vLeftMedianWidth * dSlope5
            dHorzArray(8) = vRightMedianWidth
            dVertArray(8) = vRightMedianWidth * dSlope6
        Else
            dHorzArray(1) = -vLeftMedianWidth
            dVertArray(1) = 0.0#
            dHorzArray(8) = vRightMedianWidth
            dVertArray(8) = 0.0#
        End If

        dHorzArray(2) = dHorzArray(1) + vPavedShoulderWidth
        dVertArray(2) = dVertArray(1) + dSlope3 * vPavedShoulderWidth

        dHorzArray(7) = dHorzArray(8) - vPavedShoulderWidth
        dVertArray(7) = dVertArray(8) + dSlope4 * vPavedShoulderWidth

        dHorzArray(3) = dHorzArray(2) + vUnpavedShoulderWidth
        dVertArray(3) = dVertArray(2) + vUnpavedShoulderWidth * dSlope2

        dHorzArray(6) = dHorzArray(7) - vUnpavedShoulderWidth
        dVertArray(6) = dVertArray(7) + vUnpavedShoulderWidth * dSlope2

        If vHoldDitchSlopes = Utilities.ITrue Then

            If bAdjustDitchSlope = True Then
                ' Calculate dSlope1 by dDitchBottomElevation
                dSlope1 = -(dVertArray(3) + dVertArray(6) - 2.0# * dDitchBottomElevation) / (vLeftMedianWidth + vRightMedianWidth - vDitchWidth - 2.0# * vPavedShoulderWidth - 2.0# * vUnpavedShoulderWidth)
                If dSlope1 >= 0.0# Then
                    Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Adjusted DitchSlope", "MedianDepressedShoulderVert")
                End If
            Else
                ' Calculate dDitchBottomElevation by dSlope1
                dDitchBottomElevation = (dVertArray(3) + dVertArray(6) + (vLeftMedianWidth + vRightMedianWidth - vDitchWidth - 2.0# * vPavedShoulderWidth - 2.0# * vUnpavedShoulderWidth) * dSlope1) / 2.0#
            End If
            dHorzArray(4) = dHorzArray(3) + (dDitchBottomElevation - dVertArray(3)) / dSlope1
            dVertArray(4) = dDitchBottomElevation
            dHorzArray(5) = dHorzArray(4) + vDitchWidth
            dVertArray(5) = dDitchBottomElevation
        Else
            If bAdjustDitchSlope = False Then
                ' Judge which side is lower & calculate DitchBottomElevation by using lower side values
                If dVertArray(3) > dVertArray(6) Then
                    dDitchBottomElevation = dVertArray(6) + (vRightMedianWidth - vPavedShoulderWidth - vUnpavedShoulderWidth - vDitchWidth * 0.5) * dSlope1
                Else
                    dDitchBottomElevation = dVertArray(3) + (vLeftMedianWidth - vPavedShoulderWidth - vUnpavedShoulderWidth - vDitchWidth * 0.5) * dSlope1
                End If
            End If
            dHorzArray(4) = -vDitchWidth / 2.0#
            dVertArray(4) = dDitchBottomElevation
            dHorzArray(5) = vDitchWidth / 2.0#
            dVertArray(5) = dDitchBottomElevation
        End If

        ' Validate point4
        If dVertArray(3) < dVertArray(4) Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Elevation of ditch", "MedianDepressedShoulderVert")
        End If

        ' Validate point6
        If dVertArray(6) < dVertArray(5) Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Elevation of ditch", "MedianDepressedShoulderVert")
        End If

        ' inside vertical link points have to be offset to provide a 0.001 separation between finish and subbase

        Dim vTotalDepth As Double, vLayerDepth As Double
        Dim vOffsetForVerticalFace As Double, vLayerOffsetForVertical As Double

        vTotalDepth = vPave1Depth + vPave2Depth + vBaseDepth + vSubbaseDepth
        vOffsetForVerticalFace = 0 'now we don't need deflection any more

        dHorzArray(9) = dHorzArray(1)
        dVertArray(9) = dVertArray(1) - (vPave1Depth)

        dHorzArray(11) = dHorzArray(1)
        dVertArray(11) = dVertArray(1) - (vPave1Depth + vPave2Depth)

        dHorzArray(13) = dHorzArray(1)
        dVertArray(13) = dVertArray(1) - (vPave1Depth + vPave2Depth + vBaseDepth)

        dHorzArray(15) = dHorzArray(1)
        dVertArray(15) = dVertArray(1) - (vPave1Depth + vPave2Depth + vBaseDepth + vSubbaseDepth)

        vLayerDepth = vTotalDepth - vPave1Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dHorzArray(10) = dHorzArray(2) - vLayerOffsetForVertical
        dVertArray(10) = dVertArray(2) - (vPave1Depth)

        dHorzArray(17) = dHorzArray(7) + vLayerOffsetForVertical
        dVertArray(17) = dVertArray(7) - (vPave1Depth)

        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dHorzArray(12) = dHorzArray(2) - vLayerOffsetForVertical
        dVertArray(12) = dVertArray(2) - (vPave1Depth + vPave2Depth)

        dHorzArray(19) = dHorzArray(7) + vLayerOffsetForVertical
        dVertArray(19) = dVertArray(7) - (vPave1Depth + vPave2Depth)

        vLayerDepth = vTotalDepth - vPave1Depth - vBaseDepth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        dHorzArray(14) = dHorzArray(2)
        dVertArray(14) = dVertArray(2) - (vPave1Depth + vPave2Depth + vBaseDepth)

        dHorzArray(21) = dHorzArray(7) + vLayerOffsetForVertical
        dVertArray(21) = dVertArray(7) - (vPave1Depth + vPave2Depth + vBaseDepth)

        dHorzArray(16) = dHorzArray(2) - vOffsetForVerticalFace
        dVertArray(16) = dVertArray(2) - (vPave1Depth + vPave2Depth + vBaseDepth + vSubbaseDepth)

        dHorzArray(23) = dHorzArray(7) + vOffsetForVerticalFace
        dVertArray(23) = dVertArray(7) - (vPave1Depth + vPave2Depth + vBaseDepth + vSubbaseDepth)

        dHorzArray(18) = dHorzArray(8)
        dVertArray(18) = dVertArray(8) - (vPave1Depth)

        dHorzArray(20) = dHorzArray(8)
        dVertArray(20) = dVertArray(8) - (vPave1Depth + vPave2Depth)

        dHorzArray(22) = dHorzArray(8)
        dVertArray(22) = dVertArray(8) - (vPave1Depth + vPave2Depth + vBaseDepth)

        dHorzArray(24) = dHorzArray(8)
        dVertArray(24) = dVertArray(8) - (vPave1Depth + vPave2Depth + vBaseDepth + vSubbaseDepth)

        '----------------------------------------------------------------
        ' Add points with codes
        Dim oPointArray(0 To SumOfPoints) As Point
        Dim i As Integer
        For i = 1 To SumOfPoints
            oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i))
        Next

        '---------------------------------------------------------
        ' Create the subassembly links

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

        oLinkPointArray(0) = oPointArray(9)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(8, 0))

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(12)
        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(9, 0))

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(14)
        oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(10, 0))

        oLinkPointArray(0) = oPointArray(15)
        oLinkPointArray(1) = oPointArray(16)
        oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0)) : oLinkArray(11).Codes.TryAdd(sLinkCodeArray(11, 1))

        oLinkPointArray(0) = oPointArray(17)
        oLinkPointArray(1) = oPointArray(18)
        oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(12, 0))

        oLinkPointArray(0) = oPointArray(19)
        oLinkPointArray(1) = oPointArray(20)
        oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(13, 0))

        oLinkPointArray(0) = oPointArray(21)
        oLinkPointArray(1) = oPointArray(22)
        oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(14, 0))

        oLinkPointArray(0) = oPointArray(23)
        oLinkPointArray(1) = oPointArray(24)
        oLinkArray(15) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(15, 0)) : oLinkArray(15).Codes.TryAdd(sLinkCodeArray(15, 1))

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(9)
        oLinkArray(16) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(9)
        oLinkPointArray(1) = oPointArray(11)
        oLinkArray(17) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(13)
        oLinkArray(18) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(15)
        oLinkArray(19) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(20) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(20, 0))

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(12)
        oLinkArray(21) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(21, 0))

        oLinkPointArray(0) = oPointArray(12)
        oLinkPointArray(1) = oPointArray(14)
        oLinkArray(22) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(22, 0))

        oLinkPointArray(0) = oPointArray(14)
        oLinkPointArray(1) = oPointArray(16)
        oLinkArray(23) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(23, 0))

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(17)
        oLinkArray(24) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(24, 0))

        oLinkPointArray(0) = oPointArray(17)
        oLinkPointArray(1) = oPointArray(19)
        oLinkArray(25) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(25, 0))

        oLinkPointArray(0) = oPointArray(19)
        oLinkPointArray(1) = oPointArray(21)
        oLinkArray(26) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(26, 0))

        oLinkPointArray(0) = oPointArray(21)
        oLinkPointArray(1) = oPointArray(23)
        oLinkArray(27) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(27, 0))

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(18)
        oLinkArray(28) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(18)
        oLinkPointArray(1) = oPointArray(20)
        oLinkArray(29) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(20)
        oLinkPointArray(1) = oPointArray(22)
        oLinkArray(30) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(22)
        oLinkPointArray(1) = oPointArray(24)
        oLinkArray(31) = oCorridorLinks.Add(oLinkPointArray, "")


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oTempLinkArray(3) As Link

        ' Shape1 Left
        oTempLinkArray(0) = oLinkArray(1)
        oTempLinkArray(1) = oLinkArray(20)
        oTempLinkArray(2) = oLinkArray(8)
        oTempLinkArray(3) = oLinkArray(16)
        corridorShapes.Add(oTempLinkArray, sShapeCodeArray(1))

        ' Shape2 Left
        oTempLinkArray(0) = oLinkArray(8)
        oTempLinkArray(1) = oLinkArray(21)
        oTempLinkArray(2) = oLinkArray(9)
        oTempLinkArray(3) = oLinkArray(17)
        corridorShapes.Add(oTempLinkArray, sShapeCodeArray(2))

        ' Shape3 Left
        oTempLinkArray(0) = oLinkArray(9)
        oTempLinkArray(1) = oLinkArray(22)
        oTempLinkArray(2) = oLinkArray(10)
        oTempLinkArray(3) = oLinkArray(18)
        corridorShapes.Add(oTempLinkArray, sShapeCodeArray(3))

        ' Shape4 Left
        oTempLinkArray(0) = oLinkArray(10)
        oTempLinkArray(1) = oLinkArray(23)
        oTempLinkArray(2) = oLinkArray(11)
        oTempLinkArray(3) = oLinkArray(19)
        corridorShapes.Add(oTempLinkArray, sShapeCodeArray(4))

        ' Shape1 Right
        oTempLinkArray(0) = oLinkArray(7)
        oTempLinkArray(1) = oLinkArray(28)
        oTempLinkArray(2) = oLinkArray(12)
        oTempLinkArray(3) = oLinkArray(24)
        corridorShapes.Add(oTempLinkArray, sShapeCodeArray(5))

        ' Shape2 Right
        oTempLinkArray(0) = oLinkArray(12)
        oTempLinkArray(1) = oLinkArray(29)
        oTempLinkArray(2) = oLinkArray(13)
        oTempLinkArray(3) = oLinkArray(25)
        corridorShapes.Add(oTempLinkArray, sShapeCodeArray(6))

        ' Shape3 Right
        oTempLinkArray(0) = oLinkArray(13)
        oTempLinkArray(1) = oLinkArray(30)
        oTempLinkArray(2) = oLinkArray(14)
        oTempLinkArray(3) = oLinkArray(26)
        corridorShapes.Add(oTempLinkArray, sShapeCodeArray(7))

        ' Shape4 Right
        oTempLinkArray(0) = oLinkArray(14)
        oTempLinkArray(1) = oLinkArray(31)
        oTempLinkArray(2) = oLinkArray(15)
        oTempLinkArray(3) = oLinkArray(27)
        corridorShapes.Add(oTempLinkArray, sShapeCodeArray(8))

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
        oParamsDouble.Add("UnpavedShoulderWidth", vUnpavedShoulderWidth)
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
            'convert tangent value to %Slope
            vUnpavedShoulderSlope = vUnpavedShoulderSlope * 100
        End If
        ' Note: Since the DitchSlope may be different between
        '       the left side and the right side, so I just use
        '       the default value here
        oParamsDouble.Add("DitchSlope", vDitchSlope)
        oParamsDouble.Add("UnpavedShoulderSlope", vUnpavedShoulderSlope)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray() As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        '*********************************************************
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
        sPointCodeArray(3) = Codes.ESUnpaved.Code
        sPointCodeArray(6) = Codes.ESUnpaved.Code
        sPointCodeArray(4) = Codes.LMedDitch.Code
        sPointCodeArray(5) = Codes.RMedDitch.Code
        sPointCodeArray(10) = Codes.EPSPave1.Code
        sPointCodeArray(12) = Codes.EPSPave2.Code
        sPointCodeArray(14) = Codes.EPSBase.Code
        sPointCodeArray(16) = Codes.EPSSub.Code
        sPointCodeArray(17) = Codes.EPSPave1.Code
        sPointCodeArray(19) = Codes.EPSPave2.Code
        sPointCodeArray(21) = Codes.EPSBase.Code
        sPointCodeArray(23) = Codes.EPSSub.Code

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Pave.Code
        sLinkCodeArray(2, 0) = Codes.Top.Code
        sLinkCodeArray(2, 1) = Codes.Datum.Code
        sLinkCodeArray(3, 0) = Codes.Top.Code
        sLinkCodeArray(3, 1) = Codes.Datum.Code
        sLinkCodeArray(4, 0) = Codes.Top.Code
        sLinkCodeArray(4, 1) = Codes.Datum.Code
        sLinkCodeArray(5, 0) = Codes.Top.Code
        sLinkCodeArray(5, 1) = Codes.Datum.Code
        sLinkCodeArray(6, 0) = Codes.Top.Code
        sLinkCodeArray(6, 1) = Codes.Datum.Code
        sLinkCodeArray(7, 0) = Codes.Top.Code
        sLinkCodeArray(7, 1) = Codes.Pave.Code
        sLinkCodeArray(8, 0) = Codes.Pave1.Code
        sLinkCodeArray(9, 0) = Codes.Pave2.Code
        sLinkCodeArray(10, 0) = Codes.Base.Code
        sLinkCodeArray(11, 0) = Codes.SubBase.Code
        sLinkCodeArray(11, 1) = Codes.Datum.Code
        sLinkCodeArray(12, 0) = Codes.Pave1.Code
        sLinkCodeArray(13, 0) = Codes.Pave2.Code
        sLinkCodeArray(14, 0) = Codes.Base.Code
        sLinkCodeArray(15, 0) = Codes.SubBase.Code
        sLinkCodeArray(15, 1) = Codes.Datum.Code
        sLinkCodeArray(20, 0) = Codes.Datum.Code
        sLinkCodeArray(21, 0) = Codes.Datum.Code
        sLinkCodeArray(22, 0) = Codes.Datum.Code
        sLinkCodeArray(23, 0) = Codes.Datum.Code
        sLinkCodeArray(24, 0) = Codes.Datum.Code
        sLinkCodeArray(25, 0) = Codes.Datum.Code
        sLinkCodeArray(26, 0) = Codes.Datum.Code
        sLinkCodeArray(27, 0) = Codes.Datum.Code


        sShapeCodeArray(1) = Codes.Pave1.Code
        sShapeCodeArray(2) = Codes.Pave2.Code
        sShapeCodeArray(3) = Codes.Base.Code
        sShapeCodeArray(4) = Codes.SubBase.Code
        sShapeCodeArray(5) = Codes.Pave1.Code
        sShapeCodeArray(6) = Codes.Pave2.Code
        sShapeCodeArray(7) = Codes.Base.Code
        sShapeCodeArray(8) = Codes.SubBase.Code

    End Sub
End Class
