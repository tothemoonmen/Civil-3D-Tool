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
Imports Autodesk.AutoCAD.Geometry


Public Class StrippingTopSoil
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
    '                TargetHA               Alignment  yes        none             May be used to override the fixed Stripping Width and tie to an offset alignment.

    ' Input Parameters: Name               Type     Optional    Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                  long     no          g_iRight         Specifies the direction of stripping with respect to attachent point.
    '                StrippingDepth        double   no          0.167            Specifies depth of the topsoil to remove.
    '                StrippingWidth        double   no          16.67            Specifies width of the topsoil stripping region.
    '                Foreslope             double   no          -0.5(-2:1)       Default foreslope of the stripping extension from original daylight point to beginning of back slope.
    '                Backslope             double   no          0.5(2:1)         Backslope to grade from bottom of stripping back into the existing ground


    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None

    Private Const Side = Utilities.Right
    Private Const StrippingDepthDefault = 0.167
    Private Const StrippingWidthDefault = 16.67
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
        oParamLong.DisplayName = "8090"

        oParamLong = oParamsLong.Add("TargetHA", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "8091"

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

        oParamsLong.Add("Side", Side)
        oParamsDouble.Add("StrippingDepth", StrippingDepthDefault)
        oParamsDouble.Add("StrippingWidth", StrippingWidthDefault)
        oParamsDouble.Add("Foreslope", ForeslopeDefault)
        oParamsDouble.Add("Backslope", BackslopeDefault)

    End Sub


    ' --------------------------------------------------------------------------
    ' Computes the Lane
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble


        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in
        '*********************************************************
        'On Error Resume Next
        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = Side
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If


        '-------------------------------------------------------
        ' StrippingTopSoil dimensions
        Dim vStrippingDepth As Double
        Try
            vStrippingDepth = oParamsDouble.Value("StrippingDepth")
        Catch
            vStrippingDepth = StrippingDepthDefault
        End Try


        Dim vStrippingWidth As Double
        Try
            vStrippingWidth = oParamsDouble.Value("StrippingWidth")
        Catch
            vStrippingWidth = StrippingWidthDefault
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
        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

        '----------------------------------------------------------------
        ' Get the Logical Assignments and the superElevation slope
        If corridorState.Mode <> CorridorMode.Layout Then
            'Dim oTargetHA As AeccAlignment
            'oTargetHA = oParamsAlignment.Value("TargetHA")
            'If Not oTargetHA Is Nothing Then
            '    Dim dTempOffset As Double
            '    Dim dTempStation As Double
            '    If True = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignment, _
            '                                                           oOrigin.Station, _
            '                                                           oTargetHA, _
            '                                                           dTempOffset, _
            '                                                           dTempStation) Then
            '        If (dTempOffset = oOrigin.Offset) Or _
            '                ((dTempOffset > oOrigin.Offset) And (vSide = g_iLeft)) Or _
            '                ((dTempOffset < oOrigin.Offset) And (vSide = g_iRight)) Then
            '            Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "StrippingWidth alignment", "StrippingTopSoil")
            '        Else
            '            vStrippingWidth = Abs(dTempOffset - oOrigin.Offset)
            '        End If
            '    Else
            '        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "StrippingWidth alignment", "StrippingTopSoil")
            '    End If
            'End If
            Dim oTargetHA As WidthOffsetTarget = Nothing

            Try
                oTargetHA = oParamsOffsetTarget.Value("TargetHA")
            Catch
            End Try

            If Not oTargetHA Is Nothing Then
                Dim dTempOffset As Double
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, _
                                                                       oOrigin.Station, _
                                                                       oTargetHA, _
                                                                       Utilities.GetSide(vSide), _
                                                                       dTempOffset, _
                                                                       dXOnTarget, _
                                                                       dYOnTarget) Then
                    If (dTempOffset = oOrigin.Offset) Or _
                            ((dTempOffset > oOrigin.Offset) And (vSide = Utilities.Left)) Or _
                            ((dTempOffset < oOrigin.Offset) And (vSide = Utilities.Right)) Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "StrippingWidth alignment", "StrippingTopSoil")
                    Else
                        vStrippingWidth = Abs(dTempOffset - oOrigin.Offset)
                    End If
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "StrippingWidth alignment", "StrippingTopSoil")
                End If
            End If
        End If

        '---------------------------------------------------------
        ' Check user input
        If vStrippingDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "StrippingDepth", "StrippingTopSoil")
            vStrippingDepth = StrippingDepthDefault
        End If
        If vStrippingWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "StrippingWidth", "StrippingTopSoil")
            vStrippingWidth = StrippingWidthDefault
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

        Dim oLinkPointArray(1) As Point

        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point

        Dim dHorzArray(0 To 4) As Double
        Dim dVertArray(0 To 4) As Double

        If corridorState.Mode = CorridorMode.Layout Then
            dHorzArray(1) = 0.0#
            dVertArray(1) = 0.0#
            dHorzArray(2) = dFlip * vStrippingWidth
            dVertArray(2) = 0.0#
            dHorzArray(3) = dFlip * Abs(vStrippingDepth / vForeslope)
            dVertArray(3) = -vStrippingDepth
            dHorzArray(4) = dHorzArray(2) - dFlip * Abs(vStrippingDepth / vBackslope)
            dVertArray(4) = -vStrippingDepth
            oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
            oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.DaylightStrip.Code)
            oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
            oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint3
            oCorridorLinks.Add(oLinkPointArray, Codes.Stripping.Code)
            oLinkPointArray(0) = oPoint3
            oLinkPointArray(1) = oPoint4
            oCorridorLinks.Add(oLinkPointArray, Codes.Stripping.Code)
            oLinkPointArray(0) = oPoint4
            oLinkPointArray(1) = oPoint2
            oCorridorLinks.Add(oLinkPointArray, Codes.Stripping.Code)
            Exit Sub
        End If

        '---------------------------------------------------------
        ' Get surface we'll be intersecting with

        Dim oTargetSurfaceId As ObjectId
        Try
            oTargetSurfaceId = oParamsSurface.Value("TargetSurface")

        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetSurface", "StrippingTopSoil")
        End Try

        'cal the start point of Stripping,which should be on the TargetSurface
        Dim dStartEle As Double
        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, oOrigin.Station, oOrigin.Offset, dStartEle)

        dHorzArray(1) = 0.0#
        dVertArray(1) = dStartEle - oOrigin.Elevation
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")

        Dim dElevation As Double
        dHorzArray(2) = dFlip * vStrippingWidth
        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oOrigin.Offset + dHorzArray(2), dElevation)
        dVertArray(2) = dElevation - oOrigin.Elevation
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.DaylightStrip.Code)

        dHorzArray(3) = dFlip * Abs(vStrippingDepth / vForeslope)
        dVertArray(3) = dVertArray(1) - vStrippingDepth

        dHorzArray(4) = dHorzArray(2) - dFlip * Abs(vStrippingDepth / vBackslope)
        dVertArray(4) = dVertArray(2) - vStrippingDepth

        ' Get the stripping baseline point on existing surface
        Dim oStrippingPt1 As New PointInMem
        oStrippingPt1.Station = corridorState.CurrentStation
        oStrippingPt1.Offset = oOrigin.Offset + dHorzArray(1)
        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oStrippingPt1.Offset, dElevation)
        oStrippingPt1.Elevation = dElevation

        ' Get the stripping end point on existing surface
        Dim oStrippingPt2 As New PointInMem
        oStrippingPt2.Station = corridorState.CurrentStation
        oStrippingPt2.Offset = oOrigin.Offset + dHorzArray(2)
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
            Utilities.RecordError(corridorState, CorridorError.ElevationAtStationNotFound, "TargetSurface", "StrippingTopSoil")
        End If

        'Compute oPoint3 by intersecting foreSlope with oFirstSectionLink
        Dim oFirstSectionLink As SampledSectionLink
        oFirstSectionLink = oSampledSectionLinks.Item(0)
        Dim oLine1 As Line2d = New Line2d(New Point2d(dHorzArray(1), dVertArray(1)), New Point2d(dHorzArray(3), dVertArray(3)))
        Dim oLine2 As Line2d = New Line2d(New Point2d(oFirstSectionLink.StartPointOffset - oOrigin.Offset, oFirstSectionLink.StartPointElevation - oOrigin.Elevation - vStrippingDepth),
                                          New Point2d(oFirstSectionLink.EndPointOffset - oOrigin.Offset, oFirstSectionLink.EndPointElevation - oOrigin.Elevation - vStrippingDepth))
        Dim oIntPts As Point2d() = oLine1.IntersectWith(oLine2)
        If (oIntPts.Length > 0) Then
            dHorzArray(3) = oIntPts(0).X
            dVertArray(3) = oIntPts(0).Y
        End If
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint3
        oCorridorLinks.Add(oLinkPointArray, Codes.Stripping.Code)

        'Compute oPoint4 by intersecting backSlope with oLastSectionLink
        Dim oLastSectionLink As SampledSectionLink
        oLastSectionLink = oSampledSectionLinks.Item(iLinksOnSurface - 1)
        oLine1 = New Line2d(New Point2d(dHorzArray(2), dVertArray(2)), New Point2d(dHorzArray(4), dVertArray(4)))
        oLine2 = New Line2d(New Point2d(oLastSectionLink.StartPointOffset - oOrigin.Offset, oLastSectionLink.StartPointElevation - oOrigin.Elevation - vStrippingDepth),
                                              New Point2d(oLastSectionLink.EndPointOffset - oOrigin.Offset, oLastSectionLink.EndPointElevation - oOrigin.Elevation - vStrippingDepth))
        oIntPts = oLine1.IntersectWith(oLine2)
        If (oIntPts.Length > 0) Then
            dHorzArray(4) = oIntPts(0).X
            dVertArray(4) = oIntPts(0).Y
        End If
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint2
        oCorridorLinks.Add(oLinkPointArray, Codes.Stripping.Code)

        're-calculate the sampled surface links from P3 to P4
        oStrippingPt1.Offset = oOrigin.Offset + dHorzArray(3)
        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oStrippingPt1.Offset, dElevation)
        oStrippingPt1.Elevation = dElevation

        oStrippingPt2.Offset = oOrigin.Offset + dHorzArray(4)
        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oCurrentAlignmentId, corridorState.CurrentStation, oStrippingPt2.Offset, dElevation)
        oStrippingPt2.Elevation = dElevation

        oSampledSectionLinks = corridorState.SampleSection(oTargetSurfaceId, oCurrentAlignmentId, oStrippingPt1, oStrippingPt2)
        iLinksOnSurface = 0
        For Each oSectionLink In oSampledSectionLinks
            iLinksOnSurface = iLinksOnSurface + 1
        Next
        If iLinksOnSurface < 1 Then
            Utilities.RecordError(corridorState, CorridorError.ElevationAtStationNotFound, "TargetSurface", "StrippingTopSoil")
        End If

        ' Dynamically allocated array for the points on existing surface below strippingDepth
        Dim dHorzDynArray() As Double
        Dim dVertDynArray() As Double
        ReDim dHorzDynArray(0 To iLinksOnSurface - 1)
        ReDim dVertDynArray(0 To iLinksOnSurface - 1)
        ' the first point is set equal to oPoint3 and the last point is set equal to oPoint4
        Dim iIndex As Integer
        iIndex = 0
        For Each oSectionLink In oSampledSectionLinks
            dHorzDynArray(iIndex) = oSectionLink.StartPointOffset - oOrigin.Offset
            dVertDynArray(iIndex) = oSectionLink.StartPointElevation - oOrigin.Elevation - vStrippingDepth
            iIndex = iIndex + 1
        Next

        For iIndex = 0 To iLinksOnSurface - 1
            If iIndex = 0 Then
                oLinkPointArray(0) = oPoint3
            Else
                oLinkPointArray(0) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), Codes.Stripping.Code)
            End If

            If iIndex < iLinksOnSurface - 1 Then
                oLinkPointArray(1) = corridorPoints.Add(dHorzDynArray(iIndex + 1), dVertDynArray(iIndex + 1), Codes.Stripping.Code)
            Else
                oLinkPointArray(1) = oPoint4
            End If
            oCorridorLinks.Add(oLinkPointArray, Codes.Stripping.Code)
        Next iIndex

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("Side", vSide)
        oParamsDouble.Add("StrippingDepth", vStrippingDepth)
        oParamsDouble.Add("StrippingWidth", vStrippingWidth)
        oParamsDouble.Add("Foreslope", vForeslope)
        oParamsDouble.Add("Backslope", vBackslope)

    End Sub

End Class
