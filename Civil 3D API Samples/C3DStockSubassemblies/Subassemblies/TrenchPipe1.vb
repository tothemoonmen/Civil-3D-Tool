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






Public Class TrenchPipe1
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: TrenchPipe1
    '
    '   Description: The TrenchPipe1 subassembly is used to create a flat-bottom
    '           trench with equal sideslopes with up to three layers of backfill material
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '                Existing Surface  Surface  no         none             Name of the surface the link is tying to.
    '
    '    Parameters: Name                   Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Width                  double   no         6.0         Width of the bottom of the trench
    '                Sideslope              double   no         3           X : 1 slope of the trench sideslopes
    '                BeddingDepth           double   no         0           Depth of the bedding layer
    '                SpecialBackfillDepth   double   yes        0           Depth of the special backfill layer
    '                OffsetToBottom         double   yes        0           The vertical offset down from the profile grade line elevation to the bottom of the trench.
    Private Const WidthDefault = 6.0#
    Private Const SideslopeDefault = 3.0#
    Private Const BeddingDepthDefault = 0.0#
    Private Const SpecialBackfillDepthDefault = 0.0#
    Private Const OffsetToBottomDefault = 0.0#

    ' used in layout mode
    Private Const c_dUpperDepthFeet = 10.0#
    Private Const c_dUpperDepthMeters = 3.0#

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

        oParamLong = oParamsLong.Add("Existing Surface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "6390"
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler ''

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script

        oParamsDouble.Add("Width", WidthDefault)
        oParamsDouble.Add("Sideslope", SideslopeDefault)
        oParamsDouble.Add("BeddingDepth", BeddingDepthDefault)
        oParamsDouble.Add("SpecialBackfillDepth", SpecialBackfillDepthDefault)
        oParamsDouble.Add("OffsetToBottom", OffsetToBottomDefault)
    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the TrenchPipe1
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        '************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '************************************************
        'On Error Resume Next

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try

        If vWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Width", "TrenchPipe1")
            vWidth = WidthDefault
        End If

        Dim vSideslope As Double
        Try
            vSideslope = oParamsDouble.Value("Sideslope")
        Catch
            vSideslope = SideslopeDefault
        End Try


        Dim vBeddingDepth As Double
        Try
            vBeddingDepth = oParamsDouble.Value("BeddingDepth")
        Catch
            vBeddingDepth = BeddingDepthDefault
        End Try

        If vBeddingDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BeddingDepth", "TrenchPipe1")
            vBeddingDepth = BeddingDepthDefault
        End If

        Dim vSpecialBackfillDepth As Double
        Try
            vSpecialBackfillDepth = oParamsDouble.Value("SpecialBackfillDepth")
        Catch
            vSpecialBackfillDepth = SpecialBackfillDepthDefault
        End Try

        If vSpecialBackfillDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SpecialBackfillDepth", "TrenchPipe1")
            vSpecialBackfillDepth = SpecialBackfillDepthDefault
        End If

        Dim vOffsetToBottom As Double
        Try
            vOffsetToBottom = oParamsDouble.Value("OffsetToBottom")
        Catch
            vOffsetToBottom = OffsetToBottomDefault
        End Try

        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
        Else
            'convert to grades
            vSideslope = 1 / vSideslope
        End If

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        'Dim oAlignment As AeccAlignment
        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        '---------------------------------------------------------
        '---------------------------------------------------------

        Dim dHorzArray(0 To 8) As Double
        Dim dVertArray(0 To 8) As Double
        Dim oPointArray(0 To 8) As Point

        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' In layout mode, , the link is displayed at the given slope outward for a horizontal distance
            ' of 3 meters or 10 feet, terminating in an arrowhead pointing outward.

            '---------------------------------------------------------
            ' Create the linkslope points
            Dim dUpperDepth As Double
            If Utilities.IsProjectUnitsFeet() = True Then
                dUpperDepth = c_dUpperDepthFeet
            Else
                dUpperDepth = c_dUpperDepthMeters
            End If

            dHorzArray(1) = -vWidth / 2
            dVertArray(1) = -vOffsetToBottom
            dHorzArray(2) = -dHorzArray(1)
            dVertArray(2) = dVertArray(1)
            dHorzArray(3) = dHorzArray(1) - (dUpperDepth + vSpecialBackfillDepth + vBeddingDepth) / vSideslope
            dVertArray(3) = dVertArray(1) + (dUpperDepth + vSpecialBackfillDepth + vBeddingDepth)
            dHorzArray(4) = -dHorzArray(3)
            dVertArray(4) = dVertArray(3)
            dHorzArray(5) = dHorzArray(1) - (vBeddingDepth) / vSideslope
            dVertArray(5) = dVertArray(1) + (vBeddingDepth)
            dHorzArray(6) = -dHorzArray(5)
            dVertArray(6) = dVertArray(5)
            dHorzArray(7) = dHorzArray(1) - (vSpecialBackfillDepth + vBeddingDepth) / vSideslope
            dVertArray(7) = dVertArray(1) + (vSpecialBackfillDepth + vBeddingDepth)
            dHorzArray(8) = -dHorzArray(7)
            dVertArray(8) = dVertArray(7)
        Else
            '---------------------------------------------------------
            ' Get surface we'll be intersecting with
            'Dim oSurface As IAeccSurface
            Dim oSurfaceId As ObjectId
            Try
                oSurfaceId = oParamsSurface.Value("Existing Surface")
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'Existing Surface'", "TrenchPipe1")
                Exit Sub
            End Try

            dHorzArray(1) = -vWidth / 2
            dVertArray(1) = -vOffsetToBottom
            dHorzArray(2) = -dHorzArray(1)
            dVertArray(2) = dVertArray(1)

            '************************************************
            ' On Error Resume Next
            ' get left intersection point
            Dim oLeftIntersectionPointWithSurface As IPoint
            Dim oLeftOrigin As New PointInMem
            oLeftOrigin.Offset = dHorzArray(1) + oOrigin.Offset
            oLeftOrigin.Elevation = dVertArray(1) + oOrigin.Elevation
            oLeftOrigin.Station = oOrigin.Station

            'oLeftIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oLeftOrigin, False, vSideslope)
            'If oLeftIntersectionPointWithSurface Is Nothing Then
            '   Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "LeftIntersection", "TrenchPipe1")
            '   Exit Sub
            'End If
            Try
                oLeftIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oLeftOrigin, False, vSideslope)
            Catch
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "LeftIntersection", "TrenchPipe1")
                Exit Sub
            End Try


            ' get Right intersection point
            Dim oRightIntersectionPointWithSurface As IPoint
            Dim oRightOrigin As New PointInMem
            oRightOrigin.Offset = dHorzArray(2) + oOrigin.Offset
            oRightOrigin.Elevation = dVertArray(2) + oOrigin.Elevation
            oRightOrigin.Station = oOrigin.Station

            'oRightIntersectionPointWithSurface = corridorState.IntersectSurface(oSurface, oAlignment, oRightOrigin, True, vSideslope)
            'If oRightIntersectionPointWithSurface Is Nothing Then
            '    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection", "TrenchPipe1")
            '    Exit Sub
            'End If
            Try
                oRightIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oRightOrigin, True, vSideslope)
            Catch
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection", "TrenchPipe1")
                Exit Sub
            End Try

            '************************************************
            'On Error GoTo ErrorHandler

            dHorzArray(3) = oLeftIntersectionPointWithSurface.Offset - oOrigin.Offset
            dVertArray(3) = oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation
            dHorzArray(4) = oRightIntersectionPointWithSurface.Offset - oOrigin.Offset
            dVertArray(4) = oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation
            dHorzArray(5) = dHorzArray(1) - (vBeddingDepth) / vSideslope
            dVertArray(5) = dVertArray(1) + (vBeddingDepth)
            dHorzArray(6) = -dHorzArray(5)
            dVertArray(6) = dVertArray(5)
            dHorzArray(7) = dHorzArray(1) - (vSpecialBackfillDepth + vBeddingDepth) / vSideslope
            dVertArray(7) = dVertArray(1) + (vSpecialBackfillDepth + vBeddingDepth)
            dHorzArray(8) = -dHorzArray(7)
            dVertArray(8) = dVertArray(7)
        End If

        ' add points of overlay
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.TrenchBottom.Code)
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.TrenchBottom.Code)
        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.TrenchDaylight.Code)
        oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.TrenchDaylight.Code)
        oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.TrenchBedding.Code)
        oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.TrenchBedding.Code)
        oPointArray(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.TrenchBackfill.Code)
        oPointArray(8) = corridorPoints.Add(dHorzArray(8), dVertArray(8), Codes.TrenchBackfill.Code)

        Dim oLinkArray(0 To 9) As Link
        Dim oLinkPointArray(1) As Point

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L1
        Try
            oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(1).Codes.TryAdd(Codes.TrenchDaylight.Code)
        Catch
        End Try

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L2
        Try
            oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(2).Codes.TryAdd(Codes.TrenchBottom.Code)
        Catch
        End Try

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L3
        Try
            oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
        Catch
        End Try

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(1)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L4
        Try
            oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
        Catch
        End Try

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L5
        Try
            oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
        Catch
        End Try


        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L6
        Try
            oLinkArray(6).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(6).Codes.TryAdd(Codes.TrenchBottom.Code)
        Catch
        End Try


        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L7
        Try
            oLinkArray(7).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(7).Codes.TryAdd(Codes.TrenchDaylight.Code)
        Catch
        End Try


        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, Codes.TrenchBedding.Code) 'L8

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, Codes.TrenchBackfill.Code) 'L9

        Dim oS1LinkArray(0 To 3) As Link
        oS1LinkArray(0) = oLinkArray(3)
        oS1LinkArray(1) = oLinkArray(8)
        oS1LinkArray(2) = oLinkArray(5)
        oS1LinkArray(3) = oLinkArray(4)
        corridorShapes.Add(oS1LinkArray, Codes.TrenchBedding.Code)

        Dim oS2LinkArray(0 To 3) As Link
        oS2LinkArray(0) = oLinkArray(2)
        oS2LinkArray(1) = oLinkArray(9)
        oS2LinkArray(2) = oLinkArray(6)
        oS2LinkArray(3) = oLinkArray(8)

        corridorShapes.Add(oS2LinkArray, Codes.TrenchBackfill.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("Width", vWidth)
        oParamsDouble.Add("BeddingDepth", vBeddingDepth)
        oParamsDouble.Add("SpecialBackfillDepth", vSpecialBackfillDepth)
        oParamsDouble.Add("OffsetToBottom", vOffsetToBottom)
        If sVersion <> Utilities.R2005 Then
        Else
            'convert back from grades
            vSideslope = 1 / vSideslope
        End If
        oParamsDouble.Add("Sideslope", vSideslope)

    End Sub

End Class
