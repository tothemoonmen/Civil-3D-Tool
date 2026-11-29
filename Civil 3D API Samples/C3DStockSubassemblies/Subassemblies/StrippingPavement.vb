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


Public Class StrippingPavement
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: StrippingPavement
    '
    '   Description: The StrippingPavement subassembly is used to specify existing top layer stripping to a
    '      specified depth. This subassembly optionally can extend the stripping back to the existsing ground
    '      with a specified backslope.
    '
    ' Logical Names: Name                   Type       Optional   Default value    Description
    '                --------------------------------------------------------------
    '                TargetSurface          Surface    no         none             Name of the existing surface to grade back from bottom of stripping

    ' Input Parameters: Name               Type     Optional    Default Value    Description
    '                ------------------------------------------------------------------
    '                StrippingDepth        double   no          0.167            Specifies depth of the topsoil to remove.
    '                ExtendtoExistingGround  long   no          g_iTrue          Specifies to extend the stripping back to existing ground
    '                Foreslope             double   no          -0.5(-2:1)       Default foreslope of the stripping extension from original daylight point to beginning of back slope.
    '                Backslope             double   no          0.5(2:1)         Backslope to grade from bottom of stripping back into the existing ground


    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None

    Private Const StrippingDepthDefault = 0.167
    Private Const ExtendtoExistingGround = Utilities.ITrue
    Private Const ForeslopeDefault = -0.5
    Private Const BackslopeDefault = 0.5

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ' On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetSurface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "7990"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsDouble.Add("StrippingDepth", StrippingDepthDefault)
        oParamsLong.Add("ExtendtoExistingGround", ExtendtoExistingGround)
        oParamsDouble.Add("Foreslope", ForeslopeDefault)
        oParamsDouble.Add("Backslope", BackslopeDefault)

    End Sub


    ' --------------------------------------------------------------------------
    ' Computes the Lane
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in
        '*******************************************************
        'On Error Resume Next
        '-------------------------------------------------------
        ' StrippingPavement dimensions
        Dim vStrippingDepth As Double
        Try
            vStrippingDepth = oParamsDouble.Value("StrippingDepth")
        Catch
            vStrippingDepth = StrippingDepthDefault
        End Try


        Dim vExtendtoExistingGround As Long
        Try
            vExtendtoExistingGround = oParamsLong.Value("ExtendtoExistingGround")
        Catch
            vExtendtoExistingGround = ExtendtoExistingGround
        End Try


        Dim vForeslope As Double
        Try
            vForeslope = oParamsDouble.Value("Foreslope")
        Catch
            vForeslope = ForeslopeDefault
        End Try


        Dim vBackslope As Double
        Try
            vBackslope = oParamsDouble.Value("Backslope")
        Catch
            vBackslope = BackslopeDefault
        End Try

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)
        '---------------------------------------------------------
        ' flip about Y-axis
        Dim vSide As Object
        Dim dAdjustedOffset As Double
        dAdjustedOffset = Utilities.AdjustOffset(corridorState, oOrigin.Offset)
        vSide = Utilities.Right
        If corridorState.Mode = CorridorMode.Design Then
            If Abs(dAdjustedOffset) < 0.001 Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Origin Point", "StrippingPavement")
            ElseIf dAdjustedOffset < 0.0# Then
                vSide = Utilities.Left
            End If
        End If

        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '---------------------------------------------------------
        ' Check user input
        If vStrippingDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "StrippingDepth", "StrippingPavement")
            vStrippingDepth = StrippingDepthDefault
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Create the subassembly points & links
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points
        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkPointArray(1) As IPoint

        Dim oPoint1 As IPoint
        Dim oPoint2 As IPoint
        Dim oPoint3 As IPoint
        Dim oPoint4 As IPoint

        Dim dHorzArray(0 To 4) As Double
        Dim dVertArray(0 To 4) As Double

        If corridorState.Mode = CorridorMode.Layout Then
            dHorzArray(1) = 0.0#
            dVertArray(1) = 0.0#
            dHorzArray(4) = 0.0#
            dVertArray(4) = -vStrippingDepth
            oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")

            dHorzArray(2) = 1.5
            dVertArray(2) = -vStrippingDepth
            dHorzArray(3) = -1.5
            dVertArray(3) = -vStrippingDepth
            oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
            oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")

            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint4
            oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPoint4
            oLinkPointArray(1) = oPoint2
            oCorridorLinks.Add(oLinkPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)

            oLinkPointArray(0) = oPoint4
            oLinkPointArray(1) = oPoint3
            oCorridorLinks.Add(oLinkPointArray, "", CorridorLinkDisplay.DashedWithArrowhead)

            Exit Sub
        End If

        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Dim oTargetSurfaceId As ObjectId
        Try
            oTargetSurfaceId = oParamsSurface.Value("TargetSurface")
        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetSurface", "StrippingPavement")
            Exit Sub
        End Try

        Dim dStartEle As Double

        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, oOrigin.Station, dAdjustedOffset, dStartEle)

        dHorzArray(1) = 0.0#
        dVertArray(1) = dStartEle - oOrigin.Elevation
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")

        'oRealPt2 is same as oPoint2 except for its elevation and offset is real value
        Dim oRealPt2 As New PointInMem
        oRealPt2.Elevation = dStartEle - vStrippingDepth
        oRealPt2.Offset = dAdjustedOffset
        oRealPt2.Station = oOrigin.Station

        If vExtendtoExistingGround = Utilities.ITrue Then

            'Now to calculate the end point of fore slope
            Dim oStartPtOnSurface As New PointInMem
            Dim oEndPtOnSurface As New PointInMem

            oStartPtOnSurface.Elevation = dStartEle
            oStartPtOnSurface.Offset = dAdjustedOffset
            oStartPtOnSurface.Station = oOrigin.Station

            oEndPtOnSurface.Station = corridorState.CurrentStation
            oEndPtOnSurface.Offset = dAdjustedOffset + dFlip * 10.0#
            Dim dTempElevation As Double
            Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oEndPtOnSurface.Offset, dTempElevation)
            oEndPtOnSurface.Elevation = dTempElevation

            Dim oForeSlopeSampledSectionLinks As SampledSectionLinkCollection
            oForeSlopeSampledSectionLinks = corridorState.SampleSection(oTargetSurfaceId, oCurrentAlignmentId, oStartPtOnSurface, oEndPtOnSurface)
            Dim oForeSlopeSectionLink As SampledSectionLink
            Dim isSucceed As Boolean
            isSucceed = False
            For Each oForeSlopeSectionLink In oForeSlopeSampledSectionLinks
                Dim dEndOfLinkX As Double
                Dim dEndOfLinkY As Double
                Dim dStartOfLinkX As Double
                Dim dStartOfLinkY As Double

                dEndOfLinkX = oForeSlopeSectionLink.EndPointOffset - dAdjustedOffset
                dEndOfLinkY = oForeSlopeSectionLink.EndPointElevation - dStartEle
                If Abs(vForeslope * dEndOfLinkX) + dEndOfLinkY > vStrippingDepth Then
                    dStartOfLinkX = oForeSlopeSectionLink.StartPointOffset - dAdjustedOffset
                    dStartOfLinkY = oForeSlopeSectionLink.StartPointElevation - dStartEle

                    Dim dLinkSlope As Double
                    Dim dDeltaH As Double
                    Dim dDeltaW As Double
                    dLinkSlope = (dEndOfLinkY - dStartOfLinkY) / Abs(dEndOfLinkX - dStartOfLinkX)
                    dDeltaH = vStrippingDepth - (Abs(vForeslope * dStartOfLinkX) + dStartOfLinkY)
                    dDeltaW = Abs(dDeltaH / (dLinkSlope - vForeslope))
                    dHorzArray(2) = dStartOfLinkX + dFlip * dDeltaW
                    dVertArray(2) = dVertArray(1) + Abs(dHorzArray(2)) * vForeslope
                    isSucceed = True
                    Exit For
                End If
            Next

            If isSucceed = True Then
                oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
            Else
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "ForeSlope", "StrippingPavement")
                Exit Sub
            End If

            oRealPt2.Offset = dAdjustedOffset + (dHorzArray(2) - dHorzArray(1))
            oRealPt2.Elevation = dStartEle + (dVertArray(2) - dVertArray(1))
            oPoint3 = corridorState.IntersectSurface(oTargetSurfaceId, oCurrentAlignmentId, oRealPt2, Not (vSide = Utilities.Left), vBackslope)
            If oPoint3 Is Nothing Then
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "Daylight_Strip", "StrippingPavement")
            End If

            dHorzArray(3) = oPoint3.Offset - dAdjustedOffset
            dVertArray(3) = oPoint3.Elevation - oOrigin.Elevation
            oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.DaylightStrip.Code)

            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint2
            oCorridorLinks.Add(oLinkPointArray, Codes.sForeslopeStripping.Code, CorridorLinkDisplay.Dashed)
            oLinkPointArray(0) = oPoint2
            oLinkPointArray(1) = oPoint3
            oCorridorLinks.Add(oLinkPointArray, Codes.Stripping.Code)
        Else
            dHorzArray(2) = 0.0#
            dVertArray(2) = dVertArray(1) - vStrippingDepth
            oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint2
            oCorridorLinks.Add(oLinkPointArray, Codes.sForeslopeStripping.Code)
        End If

        ' Get the stripping baseline point on existing surface
        Dim oStrippingPt1 As New PointInMem
        oStrippingPt1.Station = corridorState.CurrentStation
        oStrippingPt1.Offset = 0.0#
        Dim dElevation As Double
        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, 0.0#, dElevation)
        oStrippingPt1.Elevation = dElevation

        ' Get the stripping end point on existing surface
        Dim oStrippingPt2 As New PointInMem
        oStrippingPt2.Station = corridorState.CurrentStation
        oStrippingPt2.Offset = dAdjustedOffset + (dHorzArray(2) - dHorzArray(1))
        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oStrippingPt2.Offset, dElevation)
        oStrippingPt2.Elevation = dElevation

        ' There may be more than one link between P2 and P4
        Dim oSampledSectionLinks As SampledSectionLinkCollection
        oSampledSectionLinks = corridorState.SampleSection(oTargetSurfaceId, oCurrentAlignmentId, oStrippingPt1, oStrippingPt2)
        Dim oSectionLink As SampledSectionLink

        '--------------------
        Dim iLinksOnSurface As Integer
        iLinksOnSurface = 0
        For Each oSectionLink In oSampledSectionLinks
            iLinksOnSurface = iLinksOnSurface + 1
        Next
        If iLinksOnSurface < 1 Then
            Utilities.RecordError(corridorState, CorridorError.ElevationAtStationNotFound, "TargetSurface", "StrippingPavement")
        End If

        ' Dynamically allocated array for the points on existing surface below strippingDepth
        Dim dHorzDynArray() As Double
        Dim dVertDynArray() As Double
        ReDim dHorzDynArray(0 To iLinksOnSurface - 1)
        ReDim dVertDynArray(0 To iLinksOnSurface - 1)
        ' the last point is set equal to oRealPt2
        Dim iIndex As Integer
        iIndex = 0
        For Each oSectionLink In oSampledSectionLinks
            dHorzDynArray(iIndex) = oSectionLink.StartPointOffset - dAdjustedOffset
            dVertDynArray(iIndex) = oSectionLink.StartPointElevation - oOrigin.Elevation - vStrippingDepth
            iIndex = iIndex + 1
        Next

        For iIndex = 0 To iLinksOnSurface - 1
            oLinkPointArray(0) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), "")
            If iIndex < iLinksOnSurface - 1 Then
                oLinkPointArray(1) = corridorPoints.Add(dHorzDynArray(iIndex + 1), dVertDynArray(iIndex + 1), "")
            Else
                oLinkPointArray(1) = oPoint2
            End If
            oCorridorLinks.Add(oLinkPointArray, Codes.Stripping.Code)
        Next iIndex

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("StrippingDepth", vStrippingDepth)
        oParamsLong.Add("ExtendtoExistingGround", vExtendtoExistingGround)
        oParamsDouble.Add("Foreslope", vForeslope)
        oParamsDouble.Add("Backslope", vBackslope)

    End Sub

End Class
