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


Public Class ShoulderVerticalSubbase
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ShoulderVerticalSubbase
    '
    '   Description: Insert a paved shoulder, with the pavement and subbase layers terminating with a vertical link
    '
    ' Logical Names: Name                 Type       Optional   Default value    Description
    '                -------------------------------------------------------------------------------------
    '                Paved Width          Alignment  yes        none             Alignment to define Paved Width
    '                Daylight Surface     Surface    no         none             Used to determine if the outside edge of paved shoulder is in cut or fill
    '
    '    Parameters: Name                 Type    Optional    Default Value    Description
    '                -----------------------------------------------------------------------
    '                InsertLeft           long    yes         kRight          Side of Shoulder
    '                PavedWidth           double  yes         8.0             Paved Width
    '                UseSuperelevationSlope long  no          0               List of options (a) No (b) Left Outside Shoulder (c) Left Inside Shoulder (d) Right Inside Shoulder (e) Right Outside Shoulder
    '                DefaultPavedSlope    double  no          -0.06           Specifies default slope of the paved sholder if superelevation slopes are not specified.    Numeric, Grade type -6%
    '                UnpavedLinkTreatment double  yes         1.0             Unpaved Link Treatment
    '                UnpavedWidth         double  yes         6.0             Unpaved Width
    '                UnpavedSlope         double  yes         -0.06            Unpaved % Slope
    '                UnpavedMaxBreakover  double  yes         0.08             Unpaved Max Breakover
    '                Pave1Depth           double  yes         0.083           Pave1 Depth
    '                Pave2Depth           double  yes         0.083           Pave2 Depth
    '                BaseDepth            double  yes         0.333           Base Depth
    '                SubbaseDepth         double  yes         1.0             Subbase Depth
    '
    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const SideDefault = Utilities.Right
    Private Const PavedWidthDefault = 8
    Private Const UseSuperelevationSlope = 0
    Private Const DefaultPavedSlope = -0.06
    Private Const UnpavedLinkTreatmentDefault = 1.0#
    Private Const UnpavedWidthDefault = 6
    Private Const UnpavedSlopeDefault = -0.06
    Private Const UnpavedMaxBreakoverDefault = 0.08
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.5
    Private Const SubbaseDepthDefault = 1

    Private Const SumOfPoints = 11
    Private Const SumOfLinks = 10
    Private Const SumOfShapes = 4

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Paved Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "6290"

        oParamLong = oParamsLong.Add("Daylight Surface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "6291"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler ''

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("PavedWidth", PavedWidthDefault)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlope)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("DefaultPavedSlope", DefaultPavedSlope)
        oParamsDouble.Add("UnpavedLinkTreatment", UnpavedLinkTreatmentDefault)
        oParamsDouble.Add("UnpavedWidth", UnpavedWidthDefault)
        oParamsDouble.Add("UnpavedSlope", UnpavedSlopeDefault)
        oParamsDouble.Add("UnpavedMaxBreakover", UnpavedMaxBreakoverDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)

    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam
        oParam = oParamsDouble.Add("Shoulder Width", PavedWidthDefault)
        oParam.DisplayName = "6236"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Shoulder Slope", DefaultPavedSlope)
        oParam.DisplayName = "6237"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub
    ' --------------------------------------------------------------------------
    ' Computes the SideSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in
        '*********************************************************
        'On Error Resume Next

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim vPavedWidth As Double
        Try
            vPavedWidth = oParamsDouble.Value("PavedWidth")
        Catch
            vPavedWidth = PavedWidthDefault
        End Try

        If vPavedWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "PavedWidth", "ShoulderVerticalSubbase")
            vPavedWidth = PavedWidthDefault
        End If


        Dim vUseSuperelevationSlope As Long
        Try
            vUseSuperelevationSlope = oParamsLong.Value("UseSuperelevationSlope")
        Catch
            vUseSuperelevationSlope = UseSuperelevationSlope
        End Try

        Dim vShoulderSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vShoulderSlopeDirection = oParamsLong.Value("ShoulderSlopeDirection")
        Catch
            vShoulderSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vDefaultPavedSlope As Double
        Try
            vDefaultPavedSlope = oParamsDouble.Value("DefaultPavedSlope")
        Catch
            vDefaultPavedSlope = DefaultPavedSlope
        End Try


        Dim vUnpavedLinkTreatment As Double
        Try
            vUnpavedLinkTreatment = oParamsDouble.Value("UnpavedLinkTreatment")
        Catch
            vUnpavedLinkTreatment = UnpavedLinkTreatmentDefault
        End Try


        Dim vUnpavedWidth As Double
        Try
            vUnpavedWidth = oParamsDouble.Value("UnpavedWidth")
        Catch
            vUnpavedWidth = UnpavedWidthDefault
        End Try


        If vUnpavedWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "UnpavedWidth", "ShoulderVerticalSubbase")
            vUnpavedWidth = UnpavedWidthDefault
        End If

        Dim vUnpavedSlope As Double
        Try
            vUnpavedSlope = oParamsDouble.Value("UnpavedSlope")
        Catch
            vUnpavedSlope = UnpavedSlopeDefault
        End Try


        Dim vUnpavedMaxBreakover As Double
        Try
            vUnpavedMaxBreakover = oParamsDouble.Value("UnpavedMaxBreakover")
        Catch
            vUnpavedMaxBreakover = UnpavedMaxBreakoverDefault
        End Try


        If vUnpavedMaxBreakover < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "UnpavedMaxBreakover", "ShoulderVerticalSubbase")
            vUnpavedMaxBreakover = UnpavedMaxBreakoverDefault
        End If

        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "ShoulderVerticalSubbase")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "ShoulderVerticalSubbase")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try


        If vBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "ShoulderVerticalSubbase")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "ShoulderVerticalSubbase")
            vSubbaseDepth = SubbaseDepthDefault
        End If


        ' flip about Y-axis
        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'Changing back the default decimal slope values to % format
            vDefaultPavedSlope = 100.0# * vDefaultPavedSlope
            vUnpavedSlope = 100.0# * vUnpavedSlope
            vUnpavedMaxBreakover = 100.0# * vUnpavedMaxBreakover
        Else
            'R2005
            'need not change
        End If

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        'Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        '---------------------------------------------------------

        ' Get runtime logical assignment ("Left Median Width" & "Right Median Width")
        If corridorState.Mode <> CorridorMode.Layout Then
            '---------------------------------------------------------
            ' Get profile we're currently working from
            Dim oShoulderWidthTarget As WidthOffsetTarget

            Try
                oShoulderWidthTarget = oParamsOffsetTarget.Value("Paved Width")
            Catch
                oShoulderWidthTarget = Nothing
            End Try

            If Not oShoulderWidthTarget Is Nothing Then

                Dim dOffsetToThisAlignment As Double
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double

                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oShoulderWidthTarget, Utilities.GetSide(vSide), dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Paved Width", "ShoulderVerticalSubbase")
                    dOffsetToThisAlignment = dFlip * vPavedWidth + oOrigin.Offset
                End If

                If vSide = Utilities.Left Then
                    vPavedWidth = oOrigin.Offset - dOffsetToThisAlignment
                    ' Judge whether or not the left alignment is left to the base alignment
                    If dOffsetToThisAlignment > oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftMedianWidth", "ShoulderVerticalSubbase")
                        Exit Sub
                    End If
                Else
                    vPavedWidth = dOffsetToThisAlignment - oOrigin.Offset
                    ' Judge whether or not the right alignment is right to the base alignment
                    If dOffsetToThisAlignment < oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightMedianWidth", "ShoulderVerticalSubbase")
                        Exit Sub
                    End If
                End If
            End If
        End If

        Dim dPavedSlope As Double
        '% slope format

        dPavedSlope = vDefaultPavedSlope

        If corridorState.Mode <> CorridorMode.Layout Then
            If nVersion < 2012 Then
                Try
                    If vUseSuperelevationSlope = 0 Then
                        dPavedSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                        dPavedSlope = 100.0# * dPavedSlope
                    ElseIf vUseSuperelevationSlope = 1 Then
                        dPavedSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                        dPavedSlope = 100.0# * dPavedSlope
                    End If
                Catch
                End Try
            Else ' R2012 0 - No, 1 - Left Outside Shoulder, 2 - Left Inside Shoulder, 3 - Right Inside Shoulder, 4 - Right Outside Shoulder
                If vUseSuperelevationSlope = 0 Then
                ElseIf vUseSuperelevationSlope = 1 Then
                    Try
                        dPavedSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Outside Shoulder
                        dPavedSlope = 100.0# * dPavedSlope
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 2 Then
                    Try
                        dPavedSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Inside Shoulder
                        dPavedSlope = 100.0# * dPavedSlope
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 3 Then
                    Try
                        dPavedSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Inside Shoulder
                        dPavedSlope = 100.0# * dPavedSlope
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 4 Then
                    Try
                        dPavedSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Outside Shoulder
                        dPavedSlope = 100.0# * dPavedSlope
                    Catch
                    End Try
                End If
            End If
        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dPavedSlope = -dPavedSlope
        End If

        ' hold the difference between the paved slope and unpaved slope to the given breakover
        If Abs(vUnpavedSlope - dPavedSlope) > Abs(vUnpavedMaxBreakover) And dPavedSlope > 0.0# Then
            vUnpavedSlope = dPavedSlope + (vUnpavedSlope / Abs(vUnpavedSlope)) * vUnpavedMaxBreakover
        End If

        Dim bFillSituation As Boolean
        bFillSituation = False

        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        If corridorState.Mode <> CorridorMode.Layout Then
            'Dim oDaylightSurface As AeccSurface
            Dim oDaylightSurfaceId As ObjectId

            Try
                oDaylightSurfaceId = oParamsSurface.Value("Daylight Surface")
            Catch
                oDaylightSurfaceId = Nothing
            End Try
            If oDaylightSurfaceId = Nothing And vUnpavedLinkTreatment <> 1 Then
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Daylight Surface", "ShoulderVerticalSubbase")
                Exit Sub
            End If

            '---------------------------------------------------------
            ' Set up projection ray origin
            Dim oOutsideEdgeOfPavedShoulderPoint As New PointInMem
            oOutsideEdgeOfPavedShoulderPoint.Station = corridorState.CurrentStation
            oOutsideEdgeOfPavedShoulderPoint.Offset = oOrigin.Offset + dFlip * vPavedWidth
            oOutsideEdgeOfPavedShoulderPoint.Elevation = oOrigin.Elevation + vPavedWidth * dPavedSlope / 100.0#

            '---------------------------------------------------------
            ' Determine if in cut or fill situation
            If oDaylightSurfaceId <> Nothing Then
                bFillSituation = corridorState.IsAboveSurface(oDaylightSurfaceId, oAlignmentId, oOutsideEdgeOfPavedShoulderPoint)
            End If
        End If

        ' Determine if Unpaved Link exist?
        Dim bUseUnpaved As Boolean
        bUseUnpaved = False
        If corridorState.Mode <> CorridorMode.Layout Then
            If vUnpavedLinkTreatment = 1 Then
                bUseUnpaved = True
            ElseIf vUnpavedLinkTreatment = 2 Then
                If bFillSituation = False Then
                    bUseUnpaved = True
                End If
            ElseIf vUnpavedLinkTreatment = 3 Then
                If dPavedSlope > 0 Then
                    bUseUnpaved = True
                End If
            End If
        Else
            bUseUnpaved = True
        End If

        ' Define codes for points and links
        Dim sPointCodeArray(0 To SumOfPoints, 0) As String
        Dim sLinkCodeArray(0 To 10, 0 To 1) As String
        Dim sShapeCodeArray(0 To 4) As String
        FillCodesFromTable(sPointCodeArray, sLinkCodeArray, sShapeCodeArray)

        '*********************************************************
        'On Error GoTo ErrorHandler


        '---------------------------------------------------------
        ' Create the subassembly points

        ' vertical link points have to be offset to provide a 0.001 separation between finish and subbase --
        ' we'll leave the top width as specified, and move the sublayer widths inward slightly so that
        ' the P5/P7/P9/P11 segment is sloping outward slightly.

        ' 2007/06/26: This deflection will lead to defect 917696
        ' Actually, in Cannon we don't need deflection for vertical coded link any longer, it is resolved by a new
        ' feature added to corridor.
        ' So here I removed vTotalDepth/vLayerDepth/vOffsetForVerticalFace/vLayerOffsetForVertical

        ' Define point array
        Dim dHorzArray(0 To SumOfPoints) As Double
        Dim dVertArray(0 To SumOfPoints) As Double

        'from 1 to 7 corresponding to P1 to P11
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        dHorzArray(2) = dHorzArray(1) + dFlip * vPavedWidth
        dVertArray(2) = dVertArray(1) + vPavedWidth * dPavedSlope / 100.0#

        dHorzArray(4) = dHorzArray(1)
        dVertArray(4) = dVertArray(1) - vPave1Depth

        dHorzArray(5) = dHorzArray(2)
        dVertArray(5) = dVertArray(2) - vPave1Depth

        dHorzArray(6) = dHorzArray(4)
        dVertArray(6) = dVertArray(4) - vPave2Depth

        dHorzArray(7) = dHorzArray(5)
        dVertArray(7) = dVertArray(5) - vPave2Depth

        dHorzArray(8) = dHorzArray(6)
        dVertArray(8) = dVertArray(6) - vBaseDepth

        dHorzArray(9) = dHorzArray(7)
        dVertArray(9) = dVertArray(7) - vBaseDepth

        dHorzArray(10) = dHorzArray(8)
        dVertArray(10) = dVertArray(8) - vSubbaseDepth

        dHorzArray(11) = dHorzArray(9)
        dVertArray(11) = dVertArray(9) - vSubbaseDepth

        dHorzArray(3) = dHorzArray(2) + dFlip * vUnpavedWidth
        dVertArray(3) = dVertArray(2) + vUnpavedWidth * vUnpavedSlope / 100.0#

        ' Set Outputparameters
        Dim oParamDouble As ParamDouble
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Width", vPavedWidth)
            oParamDouble.DisplayName = "6236"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        Catch
        End Try
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Slope", dPavedSlope / 100)
            oParamDouble.DisplayName = "6237"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        ' Add points to corridorState.Points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        '----------------------------------------------------------------
        ' Add points with codes
        Dim oPointArray(0 To SumOfPoints) As Point
        Dim i As Integer
        For i = 1 To SumOfPoints
            If i = 3 And Not (bUseUnpaved And vUnpavedWidth > 0.0#) Then GoTo Endloop

            Dim code As String = sPointCodeArray(i, 0)
            If code Is Nothing Then
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), "")
            Else
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), code)
            End If

Endloop:
        Next

        '---------------------------------------------------------
        ' Create the subassembly links

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkPointArray(1) As Point
        Dim oLinkUnpaved As Link

        Dim oLinksShape1(3) As Link, oLinksShape2(3) As Link, oLinksShape3(3) As Link, oLinksShape4(3) As Link

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinksShape1(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(1, 0))
        oLinksShape1(0).Codes.TryAdd(sLinkCodeArray(1, 1))

        If bUseUnpaved And vUnpavedWidth > 0.0# Then
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(3)
            oLinkUnpaved = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(2, 0))
            oLinkUnpaved.Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkUnpaved.Codes.TryAdd(Codes.Slope_Link.Code)
        End If

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(5)
        oLinksShape1(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(3, 0))
        oLinksShape2(0) = oLinksShape1(2)


        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(7)
        oLinksShape2(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(4, 0))
        oLinksShape3(0) = oLinksShape2(2)


        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(9)
        oLinksShape3(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(5, 0))
        oLinksShape4(0) = oLinksShape3(2)

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(11)
        oLinksShape4(2) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(6, 0))
        oLinksShape4(2).Codes.TryAdd(sLinkCodeArray(6, 1))


        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(4)
        oLinksShape1(3) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(6)
        oLinksShape2(3) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(8)
        oLinksShape3(3) = oCorridorLinks.Add(oLinkPointArray, "")


        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(10)
        oLinksShape4(3) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(5)
        oLinksShape1(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(7, 0))


        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(7)
        oLinksShape2(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(8, 0))


        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(9)
        oLinksShape3(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(9, 0))

        oLinkPointArray(0) = oPointArray(9)
        oLinkPointArray(1) = oPointArray(11)
        oLinksShape4(1) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(10, 0))

        corridorState.Shapes.Add(oLinksShape1, sShapeCodeArray(1))
        corridorState.Shapes.Add(oLinksShape2, sShapeCodeArray(2))
        corridorState.Shapes.Add(oLinksShape3, sShapeCodeArray(3))
        corridorState.Shapes.Add(oLinksShape4, sShapeCodeArray(4))

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("PavedWidth", vPavedWidth)
        oParamsLong.Add("UseSuperelevationSlope", vUseSuperelevationSlope)
        oParamsDouble.Add("UnpavedLinkTreatment", vUnpavedLinkTreatment)
        oParamsDouble.Add("UnpavedWidth", vUnpavedWidth)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)
        If sVersion <> Utilities.R2005 Then
            'Changing back % format to the default decimal slope values
            vDefaultPavedSlope = vDefaultPavedSlope / 100.0#
            vUnpavedSlope = vUnpavedSlope / 100.0#
            vUnpavedMaxBreakover = vUnpavedMaxBreakover / 100.0#
        Else
            'R2005
            'need not change
        End If
        oParamsDouble.Add("DefaultPavedSlope", vDefaultPavedSlope)
        oParamsDouble.Add("UnpavedSlope", vUnpavedSlope)
        oParamsDouble.Add("UnpavedMaxBreakover", vUnpavedMaxBreakover)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        'On Error GoTo ErrorHandler

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)
        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If

        sPointCodeArray(2, 0) = Codes.EPS.Code
        sPointCodeArray(3, 0) = Codes.ESUnpaved.Code
        sPointCodeArray(5, 0) = Codes.EPSPave1.Code
        sPointCodeArray(7, 0) = Codes.EPSPave2.Code
        sPointCodeArray(9, 0) = Codes.EPSBase.Code
        sPointCodeArray(11, 0) = Codes.EPSSub.Code

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Pave.Code
        sLinkCodeArray(2, 0) = Codes.Top.Code
        sLinkCodeArray(2, 1) = Codes.Datum.Code
        sLinkCodeArray(3, 0) = Codes.Pave1.Code
        sLinkCodeArray(4, 0) = Codes.Pave2.Code
        sLinkCodeArray(5, 0) = Codes.Base.Code
        sLinkCodeArray(6, 0) = Codes.SubBase.Code
        sLinkCodeArray(6, 1) = Codes.Datum.Code
        sLinkCodeArray(7, 0) = Codes.Datum.Code
        sLinkCodeArray(8, 0) = Codes.Datum.Code
        sLinkCodeArray(9, 0) = Codes.Datum.Code
        sLinkCodeArray(10, 0) = Codes.Datum.Code

        sShapeCodeArray(1) = Codes.Pave1.Code
        sShapeCodeArray(2) = Codes.Pave2.Code
        sShapeCodeArray(3) = Codes.Base.Code
        sShapeCodeArray(4) = Codes.SubBase.Code

    End Sub
End Class
