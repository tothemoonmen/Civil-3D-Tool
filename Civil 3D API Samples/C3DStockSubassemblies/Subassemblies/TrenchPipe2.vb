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

Imports Autodesk.Civil.DatabaseServices
Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager
Imports System.Math


Public Class TrenchPipe2
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: TrenchPipe2
    '
    '   Description: This subassembly creates a flat-bottom trench with equal 
    '   sideslopes and up to three layers of backfill material.  
    '   The width of the trench is determined by a user- specified width  and minimum pipe cover. 
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '                Existing Surface  Surface        no         none             Name of the surface the link is tying to.
    '                Pipe Network 1    Pipe Network   no         none             Used to specify Pipe Network 1
    '                Pipe Network 2    Pipe Network...no.........none.............Used to specify Pipe Network 2
    '
    '    Parameters: Name                   Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Sideslope              double   no         0.333333      X : 1 slope of the trench sideslopes
    '                BeddingDepth           double   no         0.0           Depth of the bedding layer
    '                SBMCover               double   no         0.0           Minimum amount of special backfill cover placed over highest pipe. 
    '                SBMDepth               double   yes        0.0           Minimum depth for special backfill below lowest pipe.
    '                Width                  double   no         6.0           Minimum trench width 
    '                PipeNetworkOffset1     double   no         0.0           Offset from the centerline of pipe to trench sideslope
    '                PipeNetworkOffset2     double   no....     0.0.......    Offset from the centerline of pipe to trench sideslope
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideslopeDefault = 0.333333
    Private Const BeddingDepthDefault = 0.0
    Private Const SBMCoverDefault = 0.0
    Private Const SBMDepthDefault = 0.0
    Private Const WidthDefault = 6.0
    Private Const PipeNetworkOffset1Default = 0.0
    Private Const PipeNetworkOffset2Default = 0.0


    ' used in layout mode
    Private Const dUpperDepth = 6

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
        oParamLong.DisplayName = "11490"

        oParamLong = oParamsLong.Add("Pipe Network 1", ParamLogicalNameType.OffsetTargetPipe)
        oParamLong.DisplayName = "11491"

        oParamLong = oParamsLong.Add("Pipe Network 2", ParamLogicalNameType.OffsetTargetPipe)
        oParamLong.DisplayName = "11492"
        'a workaround, because if the index value cannot be the same, but keep their displayname same
        oParamLong = oParamsLong.Add("Pipe Network 1 Elevation", ParamLogicalNameType.ElevationTargetPipe)
        oParamLong.DisplayName = "11491"

        oParamLong = oParamsLong.Add("Pipe Network 2 Elevation", ParamLogicalNameType.ElevationTargetPipe)
        oParamLong.DisplayName = "11492"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler ''

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParam As IParam

        ' Add the input parameters we use in this script
        oParam = oParamsDouble.Add("Sideslope", SideslopeDefault)
        oParam.DisplayName = "11405"
        oParam.Description = "11406"
        oParam = oParamsDouble.Add("BeddingDepth", BeddingDepthDefault)
        oParam.DisplayName = "11407"
        oParam.Description = "11408"
        oParam = oParamsDouble.Add("SBMCover", SBMCoverDefault)
        oParam.DisplayName = "11409"
        oParam.Description = "11410"
        oParam = oParamsDouble.Add("SBMDepth", SBMDepthDefault)
        oParam.DisplayName = "11411"
        oParam.Description = "11412"
        oParam = oParamsDouble.Add("Width", WidthDefault)
        oParam.DisplayName = "11413"
        oParam.Description = "11414"
        oParam = oParamsDouble.Add("PipeNetworkOffset1", PipeNetworkOffset1Default)
        oParam.DisplayName = "11415"
        oParam.Description = "11416"
        oParam = oParamsDouble.Add("PipeNetworkOffset2", PipeNetworkOffset2Default)
        oParam.DisplayName = "11417"
        oParam.Description = "11418"
    End Sub

    ' --------------------------------------------------------------------------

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

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oPipeOffset1 As WidthOffsetTarget 'Pipe network 1
        oPipeOffset1 = Nothing

        'Dim oPipe1 As PipeNetwork.Pipe

        Dim oPipeOffset2 As WidthOffsetTarget 'Pipe network 2
        oPipeOffset2 = Nothing

        Dim oPipeElevation1 As SlopeElevationTarget 'Pipe network 1
        oPipeElevation1 = Nothing

        'Dim oPipe1 As PipeNetwork.Pipe

        Dim oPipeElevation2 As SlopeElevationTarget 'Pipe network 2
        oPipeElevation2 = Nothing
        'Dim oPipe2 As PipeNetwork.Pipe

        Dim db As Database = HostApplicationServices.WorkingDatabase
        Dim tm As DBTransactionManager = db.TransactionManager

        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '************************************************
        'On Error Resume Next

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

        Dim vSBMCover As Double
        Try
            vSBMCover = oParamsDouble.Value("SBMCover")
        Catch
            vSBMCover = SBMCoverDefault
        End Try

        Dim vSBMDepth As Double
        Try
            vSBMDepth = oParamsDouble.Value("SBMDepth")
        Catch
            vSBMDepth = SBMDepthDefault
        End Try

        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try

        Dim vPipeNetworkOffset1 As Double
        Try
            vPipeNetworkOffset1 = oParamsDouble.Value("PipeNetworkOffset1")
        Catch
            vPipeNetworkOffset1 = PipeNetworkOffset1Default
        End Try


        Dim vPipeNetworkOffset2 As Double
        Try
            vPipeNetworkOffset2 = oParamsDouble.Value("PipeNetworkOffset2")
        Catch
            vPipeNetworkOffset2 = PipeNetworkOffset2Default
        End Try

        '---------------------------------------------------------
        ' Check user input
        If vSideslope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Sideslope", "TrenchPipe2")
            vSideslope = SideslopeDefault
        End If

        If vBeddingDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BeddingDepth", "TrenchPipe2")
            vBeddingDepth = BeddingDepthDefault
        End If

        If vSBMCover < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SBMCover", "TrenchPipe2")
            vSBMCover = SBMCoverDefault
        End If

        If vSBMDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SBMDepth", "TrenchPipe2")
            vSBMDepth = SBMDepthDefault
        End If

        If vWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Width", "TrenchPipe2")
            vWidth = WidthDefault
        End If

        If vPipeNetworkOffset1 < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "PipeNetworkOffset1", "TrenchPipe2")
            vPipeNetworkOffset1 = PipeNetworkOffset1Default
        End If

        If vPipeNetworkOffset2 < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "PipeNetworkOffset2", "TrenchPipe2")
            vPipeNetworkOffset2 = PipeNetworkOffset2Default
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
        ' Added by Joe, 3-Feb-2010, fix for defect #1281735, there is a chance, P5(P6) 
        ' or/and P7(P8) is above the target surface, we should take it into account, in 
        ' this case, we should ignore P5(P6) or/and P7(8) and their correponding links/shapes, 
        ' and take the intersection point as P3(P4), and draw the SA correctly
        Dim bIgnoreP3 As Boolean = False
        Dim bIgnoreP4 As Boolean = False
        Dim bIgnoreP5 As Boolean = False
        Dim bIgnoreP6 As Boolean = False
        Dim bIgnoreP7 As Boolean = False
        Dim bIgnoreP8 As Boolean = False

        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------

            '---------------------------------------------------------
            ' Create the linkslope points

            dHorzArray(1) = -vWidth / 2
            dVertArray(1) = 0.0 - (dUpperDepth + vSBMCover + vSBMDepth + vBeddingDepth)
            dHorzArray(2) = -dHorzArray(1)
            dVertArray(2) = dVertArray(1)
            dHorzArray(3) = dHorzArray(1) - (dUpperDepth + vSBMCover + vSBMDepth + vBeddingDepth) / vSideslope
            dVertArray(3) = dVertArray(1) + (dUpperDepth + vSBMCover + vSBMDepth + vBeddingDepth)
            dHorzArray(4) = -dHorzArray(3)
            dVertArray(4) = dVertArray(3)
            dHorzArray(5) = dHorzArray(1) - (vBeddingDepth) / vSideslope
            dVertArray(5) = dVertArray(1) + (vBeddingDepth)
            dHorzArray(6) = -dHorzArray(5)
            dVertArray(6) = dVertArray(5)
            dHorzArray(7) = dHorzArray(1) - (vSBMDepth + vSBMCover + vBeddingDepth) / vSideslope
            dVertArray(7) = dVertArray(1) + (vSBMDepth + vSBMCover + vBeddingDepth)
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
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'Existing Surface'", "TrenchPipe2")
                Exit Sub
            End Try
            'give the default value
            dHorzArray(1) = -vWidth / 2
            dHorzArray(2) = -dHorzArray(1)
            Dim dOffsetToPipe1 As Double
            Dim dOffsetToPipe2 As Double
            ' Modified by Joe, 3-Feb-2010, fix for defect #1174791, Currently trench pipes will find
            ' their (offsets) extents based on the assigned pipe networks centerlines.Users are 
            ' requesting it to be factoring the pipe diameters.
            Dim dRadius1 As Double = 0
            Dim dRadius2 As Double = 0
            Try
                oPipeOffset1 = oParamsOffsetTarget.Value("Pipe Network 1")
                If (Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oPipeOffset1, dOffsetToPipe1, dXOnTarget, dYOnTarget)) Then
                Else
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe2")
                    Exit Sub
                End If
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'Pipe Network 1'", "TrenchPipe2")
                Exit Sub
            End Try

            Try
                oPipeOffset2 = oParamsOffsetTarget.Value("Pipe Network 2")
                If (Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oPipeOffset2, dOffsetToPipe2, dXOnTarget, dYOnTarget)) Then
                Else
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 2'", "TrenchPipe2")
                    Exit Sub
                End If
            Catch
            End Try

            If (Not oPipeOffset1 Is Nothing) And (Not oPipeOffset2 Is Nothing) Then
                'According to the spec, one pipe should be at left side, while another should be at right side
                If (dOffsetToPipe1 <= 0 And dOffsetToPipe2 >= 0) Then
                    Dim dPipeElevation1 As Double
                    Dim dPipeElevation2 As Double
                    Try
                        oPipeElevation1 = oParamsElevationTarget.Value("Pipe Network 1 Elevation")
                        dPipeElevation1 = oPipeElevation1.GetElevation(oAlignmentId, oOrigin.Station)
                        Dim oPipeId As ObjectId
                        Dim oPipe As Pipe

                        oPipeElevation1.GetNearestPipeOfNetworkToAlignment(oAlignmentId, corridorState.CurrentStation, oPipeId)
                        oPipe = tm.GetObject(oPipeId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                        dRadius1 = oPipe.OuterDiameterOrWidth() / 2
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'Pipe Network 1'", "TrenchPipe2")
                        Exit Sub
                    End Try
                    Try
                        oPipeElevation2 = oParamsElevationTarget.Value("Pipe Network 2 Elevation")
                        Dim oPipeId As ObjectId
                        Dim oPipe As Pipe

                        oPipeElevation2.GetNearestPipeOfNetworkToAlignment(oAlignmentId, corridorState.CurrentStation, oPipeId)
                        oPipe = tm.GetObject(oPipeId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                        dRadius2 = oPipe.OuterDiameterOrWidth() / 2
                        dPipeElevation2 = oPipeElevation2.GetElevation(oAlignmentId, oOrigin.Station)
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'Pipe Network 2'", "TrenchPipe2")
                        Exit Sub
                    End Try
                    Dim dUpperRadius, dLowerRadius As Double
                    If (dPipeElevation1 > dPipeElevation2) Then
                        dUpperRadius = dRadius1
                        dLowerRadius = dRadius2
                    Else
                        dUpperRadius = dRadius2
                        dLowerRadius = dRadius1
                    End If
                    dVertArray(7) = Max(dPipeElevation1, dPipeElevation2) - oOrigin.Elevation + vSBMCover + dUpperRadius
                    dVertArray(8) = dVertArray(7)
                    dVertArray(5) = Min(dPipeElevation1, dPipeElevation2) - oOrigin.Elevation - vSBMDepth - dLowerRadius
                    dVertArray(6) = dVertArray(5)
                    dVertArray(1) = dVertArray(5) - vBeddingDepth
                    dVertArray(2) = dVertArray(1)
                    'Check the Pipe Network 1 offset requirement
                    Dim dTestPointOffset As Double
                    Dim dHorz11, dHorz12, dHorz21, dHorz22 As Double
                    dHorz11 = dHorzArray(1)
                    dHorz12 = dHorz11
                    dHorz21 = dHorzArray(2)
                    dHorz22 = dHorz21
                    'first check the left side
                    dTestPointOffset = -((dPipeElevation1 - oOrigin.Elevation) - dVertArray(1)) / vSideslope - vWidth / 2
                    If dTestPointOffset > (dOffsetToPipe1 - vPipeNetworkOffset1 - dRadius1) Then
                        'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                        Dim x, y As Double
                        x = -(vPipeNetworkOffset1 + dRadius1 - dOffsetToPipe1)
                        y = dPipeElevation1 - oOrigin.Elevation
                        dHorz11 = x + (y - dVertArray(1)) / vSideslope
                    End If

                    'then check the right side
                    dTestPointOffset = ((dPipeElevation1 - oOrigin.Elevation) - dVertArray(2)) / vSideslope + vWidth / 2
                    If dTestPointOffset < (vPipeNetworkOffset1 + dOffsetToPipe1 + dRadius1) Then
                        'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                        Dim x, y As Double
                        x = vPipeNetworkOffset1 + dOffsetToPipe1 + dRadius1
                        y = dPipeElevation1 - oOrigin.Elevation
                        dHorz21 = x - (y - dVertArray(2)) / vSideslope
                    End If


                    'Check the Pipe Network 2 offset requirement
                    'first check the left side
                    dTestPointOffset = -((dPipeElevation2 - oOrigin.Elevation) - dVertArray(1)) / vSideslope - vWidth / 2
                    If dTestPointOffset > (dOffsetToPipe2 - vPipeNetworkOffset2 - dRadius2) Then
                        'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                        Dim x, y As Double
                        x = -(vPipeNetworkOffset2 - dOffsetToPipe2 + dRadius2)
                        y = dPipeElevation2 - oOrigin.Elevation
                        dHorz12 = x + (y - dVertArray(1)) / vSideslope
                    End If

                    'Then check the right side
                    dTestPointOffset = ((dPipeElevation2 - oOrigin.Elevation) - dVertArray(2)) / vSideslope + vWidth / 2
                    If dTestPointOffset < (vPipeNetworkOffset2 + dOffsetToPipe2 + dRadius2) Then
                        'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                        Dim x, y As Double
                        x = vPipeNetworkOffset2 + dOffsetToPipe2 + dRadius2
                        y = dPipeElevation2 - oOrigin.Elevation
                        dHorz22 = x - (y - dVertArray(2)) / vSideslope
                    End If
                    dHorzArray(1) = Min(dHorz11, dHorz12)
                    dHorzArray(2) = Max(dHorz21, dHorz22)

                Else
                    'which indicates that the two pipes are at the same side, it is considered as an error
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe2")
                    Exit Sub
                End If
            ElseIf (Not oPipeOffset1 Is Nothing) Then
                'According to spec, we only search 3 feet(1m) from the controlling baseline
                If Abs(dOffsetToPipe1) > 3 Then
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe2")
                    Exit Sub
                Else
                    Dim dPipeElevation1 As Double
                    Try
                        oPipeElevation1 = oParamsElevationTarget.Value("Pipe Network 1 Elevation")
                        Dim oPipeId As ObjectId
                        Dim oPipe As Pipe
                        oPipeElevation1.GetNearestPipeOfNetworkToAlignment(oAlignmentId, corridorState.CurrentStation, oPipeId)
                        oPipe = tm.GetObject(oPipeId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                        dRadius1 = oPipe.OuterDiameterOrWidth() / 2
                        dPipeElevation1 = oPipeElevation1.GetElevation(oAlignmentId, oOrigin.Station)
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe2")
                        Exit Sub
                    End Try
                    dVertArray(5) = dPipeElevation1 - oOrigin.Elevation - vSBMDepth - dRadius1
                    dVertArray(6) = dVertArray(5)
                    dVertArray(7) = dPipeElevation1 - oOrigin.Elevation + vSBMCover + dRadius1
                    dVertArray(8) = dVertArray(7)
                    dVertArray(1) = dVertArray(5) - vBeddingDepth
                    dVertArray(2) = dVertArray(1)
                    'Check the Pipe Network 1 offset requirement
                    Dim dTestPointOffset As Double
                    'First check left side
                    dTestPointOffset = -((dPipeElevation1 - oOrigin.Elevation) - dVertArray(1)) / vSideslope - vWidth / 2
                    If dTestPointOffset > (dOffsetToPipe1 - vPipeNetworkOffset1 - dRadius1) Then
                        'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                        Dim x, y As Double
                        x = -(vPipeNetworkOffset1 + dRadius1 - dOffsetToPipe1)
                        y = dPipeElevation1 - oOrigin.Elevation
                        dHorzArray(1) = x + (y - dVertArray(1)) / vSideslope
                    End If

                    'Then check right side
                    dTestPointOffset = ((dPipeElevation1 - oOrigin.Elevation) - dVertArray(2)) / vSideslope + vWidth / 2
                    If dTestPointOffset < (vPipeNetworkOffset1 + dOffsetToPipe1 + dRadius1) Then
                        'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                        Dim x, y As Double
                        x = vPipeNetworkOffset1 + dOffsetToPipe1 + dRadius1
                        y = dPipeElevation1 - oOrigin.Elevation
                        dHorzArray(2) = x - (y - dVertArray(2)) / vSideslope
                    End If



                End If
            End If


            '************************************************
            'On Error GoTo ErrorHandler


            dHorzArray(5) = dHorzArray(1) - (dVertArray(5) - dVertArray(1)) / vSideslope
            dHorzArray(6) = dHorzArray(2) + (dVertArray(6) - dVertArray(2)) / vSideslope

            dHorzArray(7) = dHorzArray(1) - (dVertArray(7) - dVertArray(1)) / vSideslope
            dHorzArray(8) = dHorzArray(2) + (dVertArray(8) - dVertArray(2)) / vSideslope

            '************************************************
            ' On Error Resume Next
            ' get left intersection point
            ' Modified by Joe, 3-Feb-2010, fix for defect #1281735, there is a chance, P5(P6) 
            ' or/and P7(P8) is above the target surface, we should take it into account, in 
            ' this case, we should ignore P5(P6) or/and P7(8) and their correponding links/shapes, 
            ' and take the intersection point as P3(P4), and draw the SA correctly
            Dim oLeftIntersectionPointWithSurface As IPoint = Nothing
            Dim oLeftOrigin As New PointInMem
            oLeftOrigin.Offset = dHorzArray(1) + oOrigin.Offset
            oLeftOrigin.Elevation = dVertArray(1) + oOrigin.Elevation
            oLeftOrigin.Station = oOrigin.Station

            Try
                oLeftIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oLeftOrigin, False, vSideslope)
            Catch
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "LeftIntersection", "TrenchPipe2")
                'Exit Sub
            End Try


            ' get Right intersection point
            Dim oRightIntersectionPointWithSurface As IPoint = Nothing
            Dim oRightOrigin As New PointInMem
            oRightOrigin.Offset = dHorzArray(2) + oOrigin.Offset
            oRightOrigin.Elevation = dVertArray(2) + oOrigin.Elevation
            oRightOrigin.Station = oOrigin.Station

            Try
                oRightIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oRightOrigin, True, vSideslope)
            Catch
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection", "TrenchPipe2")
                'Exit Sub
            End Try

            If Not (oLeftIntersectionPointWithSurface Is Nothing) Then
                If (oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation < dVertArray(5)) Then
                    bIgnoreP5 = True
                    bIgnoreP7 = True
                ElseIf (oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation < dVertArray(7)) Then
                    bIgnoreP7 = True
                End If
                dHorzArray(3) = oLeftIntersectionPointWithSurface.Offset - oOrigin.Offset
                dVertArray(3) = oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation
            Else
                bIgnoreP3 = True
                bIgnoreP5 = True
                bIgnoreP7 = True

            End If

            If Not (oRightIntersectionPointWithSurface Is Nothing) Then
                If (oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation < dVertArray(6)) Then
                    bIgnoreP6 = True
                    bIgnoreP8 = True
                ElseIf (oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation < dVertArray(8)) Then
                    bIgnoreP8 = True
                End If
                dHorzArray(4) = oRightIntersectionPointWithSurface.Offset - oOrigin.Offset
                dVertArray(4) = oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation
            Else
                bIgnoreP4 = True
                bIgnoreP6 = True
                bIgnoreP8 = True
            End If

        End If

        ' add points of overlay
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.TrenchBottom.Code)
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.TrenchBottom.Code)
        If (Not bIgnoreP3) Then
            oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.TrenchDaylight.Code)
        End If
        If (Not bIgnoreP4) Then
            oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.TrenchDaylight.Code)
        End If
        If (Not bIgnoreP5) Then
            oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.TrenchBedding.Code)
        End If
        If (Not bIgnoreP6) Then
            oPointArray(6) = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.TrenchBedding.Code)
        End If
        If (Not bIgnoreP7) Then
            oPointArray(7) = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.TrenchBackfill.Code)
        End If
        If (Not bIgnoreP8) Then
            oPointArray(8) = corridorPoints.Add(dHorzArray(8), dVertArray(8), Codes.TrenchBackfill.Code)
        End If

        Dim oLinkArray(0 To 9) As Link
        Dim oCounterLinkArray(1) As Link
        Dim oLinkPointArray(1) As Point
        If (Not bIgnoreP3 And Not bIgnoreP7) Then
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(7)
            oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L1
            Try
                oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchBedding.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchBackfill.Code)
            Catch
            End Try
        End If


        If (Not bIgnoreP5 And Not bIgnoreP7) Then
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(5)
            oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L2
            Try
                oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(2).Codes.TryAdd(Codes.TrenchBedding.Code)
            Catch
            End Try
        End If

        If (Not bIgnoreP5) Then
            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(1)
            oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L3
            Try
                oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try
        End If

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L4
        Try
            oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
        Catch
        End Try

        If (Not bIgnoreP6) Then
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(6)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L5
            Try
                oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try
        End If

        If (Not bIgnoreP6 And Not bIgnoreP8) Then
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(8)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L6
            Try
                oLinkArray(6).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(6).Codes.TryAdd(Codes.TrenchBedding.Code)
            Catch
            End Try
        End If

        If (Not bIgnoreP8 And Not bIgnoreP4) Then
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(4)
            oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L7
            Try
                oLinkArray(7).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchBedding.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchBackfill.Code)
            Catch
            End Try
        End If

        If (Not bIgnoreP7 And Not bIgnoreP8) Then
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(5)
            oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, Codes.TrenchBedding.Code) 'L8
        End If

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        oCounterLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.TrenchBedding.Code) 'L8

        If (Not bIgnoreP5 And Not bIgnoreP6) Then
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(7)
            oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, Codes.TrenchBackfill.Code) 'L9
        End If

        If (Not bIgnoreP5 And Not bIgnoreP6) Then
            Dim oS1LinkArray(0 To 3) As Link
            oS1LinkArray(0) = oLinkArray(3)
            oS1LinkArray(1) = oLinkArray(4)
            oS1LinkArray(2) = oLinkArray(5)
            oS1LinkArray(3) = oLinkArray(8)
            corridorShapes.Add(oS1LinkArray, Codes.TrenchBedding.Code)
        End If

        If (Not bIgnoreP5 And Not bIgnoreP6 And Not bIgnoreP7 And Not bIgnoreP8) Then
            Dim oS2LinkArray(0 To 3) As Link
            oS2LinkArray(0) = oLinkArray(2)
            oS2LinkArray(1) = oCounterLinkArray(0)
            oS2LinkArray(2) = oLinkArray(6)
            oS2LinkArray(3) = oLinkArray(9)

            corridorShapes.Add(oS2LinkArray, Codes.TrenchBackfill.Code)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("Sideslope", vSideslope)
        oParamsDouble.Add("BeddingDepth", vBeddingDepth)
        oParamsDouble.Add("SBMCover", vSBMCover)
        oParamsDouble.Add("SBMDepth", vSBMDepth)
        oParamsDouble.Add("Width", vWidth)
        oParamsDouble.Add("PipeNetworkOffset1", vPipeNetworkOffset1)
        oParamsDouble.Add("PipeNetworkOffset2", vPipeNetworkOffset2)


    End Sub

End Class

