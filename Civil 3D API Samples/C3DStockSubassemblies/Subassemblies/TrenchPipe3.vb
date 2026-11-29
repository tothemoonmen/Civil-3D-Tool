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


Public Class TrenchPipe3
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: TrenchPipe3
    '
    '   Description: This subassembly creates a flat-bottom trench with equal sideslopes 
    '   and allows for two surface types and will use the slope specified for the surface 
    '   it is below.  Up to three layers of backfill material are available.  The width of 
    '   the trench is determined by a user specified width and minimum pipe cover.   
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '                Existing Surface  Surface        no         none             Name of the surface the link is tying to.
    '                Rock Surface      Surface        no         none             Rock surface to connect sideslopes to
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
    '                PipeNetworkOffset2     double   no         0.0           Offset from the centerline of pipe to trench sideslope
    '                Sideslope Rock         double   no         1.0           X : 1 slope of the trench rock sideslopes
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideslopeDefault = 0.333333
    Private Const BeddingDepthDefault = 0.0
    Private Const SBMCoverDefault = 0.0
    Private Const SBMDepthDefault = 0.0
    Private Const WidthDefault = 6.0
    Private Const PipeNetworkOffset1Default = 0.0
    Private Const PipeNetworkOffset2Default = 0.0
    Private Const SideslopeRockDefault = 1.0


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
        oParamLong.DisplayName = "11690"

        oParamLong = oParamsLong.Add("Rock Surface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "11691"

        oParamLong = oParamsLong.Add("Pipe Network 1", ParamLogicalNameType.OffsetTargetPipe)
        oParamLong.DisplayName = "11692"

        oParamLong = oParamsLong.Add("Pipe Network 2", ParamLogicalNameType.OffsetTargetPipe)
        oParamLong.DisplayName = "11693"

        'a workaround, because if the index value cannot be the same, but keep their displayname same
        oParamLong = oParamsLong.Add("Pipe Network 1 Elevation", ParamLogicalNameType.ElevationTargetPipe)
        oParamLong.DisplayName = "11692"

        oParamLong = oParamsLong.Add("Pipe Network 2 Elevation", ParamLogicalNameType.ElevationTargetPipe)
        oParamLong.DisplayName = "11693"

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
        oParam.DisplayName = "11605"
        oParam.Description = "11606"
        oParam = oParamsDouble.Add("BeddingDepth", BeddingDepthDefault)
        oParam.DisplayName = "11607"
        oParam.Description = "11608"
        oParam = oParamsDouble.Add("SBMCover", SBMCoverDefault)
        oParam.DisplayName = "11609"
        oParam.Description = "11610"
        oParam = oParamsDouble.Add("SBMDepth", SBMDepthDefault)
        oParam.DisplayName = "11611"
        oParam.Description = "11612"
        oParam = oParamsDouble.Add("Width", WidthDefault)
        oParam.DisplayName = "11613"
        oParam.Description = "11614"
        oParam = oParamsDouble.Add("PipeNetworkOffset1", PipeNetworkOffset1Default)
        oParam.DisplayName = "11615"
        oParam.Description = "11616"
        oParam = oParamsDouble.Add("PipeNetworkOffset2", PipeNetworkOffset2Default)
        oParam.DisplayName = "11617"
        oParam.Description = "11618"
        oParam = oParamsDouble.Add("SideslopeRock", SideslopeRockDefault)
        oParam.DisplayName = "11619"
        oParam.Description = "11620"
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

        Dim vSideslopeRock As Double
        Try
            vSideslopeRock = oParamsDouble.Value("SideslopeRock")
        Catch
            vSideslopeRock = SideslopeRockDefault
        End Try

        '---------------------------------------------------------
        ' Check user input
        If vSideslope <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Sideslope", "TrenchPipe3")
            vSideslope = SideslopeDefault
        End If

        If vBeddingDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BeddingDepth", "TrenchPipe3")
            vBeddingDepth = BeddingDepthDefault
        End If

        If vSBMCover < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SBMCover", "TrenchPipe3")
            vSBMCover = SBMCoverDefault
        End If

        If vSBMDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SBMDepth", "TrenchPipe3")
            vSBMDepth = SBMDepthDefault
        End If

        If vWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Width", "TrenchPipe3")
            vWidth = WidthDefault
        End If

        If vPipeNetworkOffset1 < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "PipeNetworkOffset1", "TrenchPipe3")
            vPipeNetworkOffset1 = PipeNetworkOffset1Default
        End If

        If vPipeNetworkOffset2 < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "PipeNetworkOffset2", "TrenchPipe3")
            vPipeNetworkOffset2 = PipeNetworkOffset2Default
        End If

        If vSideslopeRock <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "SideslopeRock", "TrenchPipe3")
            vSideslopeRock = SideslopeRockDefault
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

        Dim dHorzArray(0 To 10) As Double
        Dim dVertArray(0 To 10) As Double
        Dim oPointArray(0 To 10) As Point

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
            dHorzArray(9) = dHorzArray(7)
            dVertArray(9) = dVertArray(7)
            dHorzArray(10) = dHorzArray(8)
            dVertArray(10) = dVertArray(8)
        Else
            '---------------------------------------------------------
            '---------------------------------------------------------
            ' Get surface we'll be intersecting with
            'Dim oSurface As IAeccSurface
            Dim oSurfaceId As ObjectId
            Dim oLeftIntersectionPointWithSurface As IPoint
            Dim oRightIntersectionPointWithSurface As IPoint
            Try
                oSurfaceId = oParamsSurface.Value("Existing Surface")
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'Existing Surface'", "TrenchPipe3")
                Exit Sub
            End Try
            Dim oRockSurfaceId As ObjectId = Nothing
            Try
                oRockSurfaceId = oParamsSurface.Value("Rock Surface")
            Catch
                oRockSurfaceId = Nothing
            End Try
            'give the default value
            dHorzArray(1) = -vWidth / 2
            dHorzArray(2) = -dHorzArray(1)
            Dim dOffsetToPipe1 As Double
            Dim dOffsetToPipe2 As Double
            Dim dRadius1 As Double = 0
            Dim dRadius2 As Double = 0
            Dim oTestPoint As New PointInMem
            Try
                oPipeOffset1 = oParamsOffsetTarget.Value("Pipe Network 1")
                If (Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oPipeOffset1, dOffsetToPipe1, dXOnTarget, dYOnTarget)) Then
                Else
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe3")
                    Exit Sub
                End If
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'Pipe Network 1'", "TrenchPipe3")
                Exit Sub
            End Try

            Try
                oPipeOffset2 = oParamsOffsetTarget.Value("Pipe Network 2")
                If (Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oPipeOffset2, dOffsetToPipe2, dXOnTarget, dYOnTarget)) Then
                Else
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe3")
                    Exit Sub
                End If
            Catch
            End Try
            Dim x, y As Double
            Dim dSlope As Double
            If (Not oPipeOffset1 Is Nothing) And (Not oPipeOffset2 Is Nothing) Then
                'According to the spec, one pipe should be at left side, while another should be at right side
                If (dOffsetToPipe1 < 0 And dOffsetToPipe2 > 0) Then
                    Dim dPipeElevation1 As Double
                    Dim dPipeElevation2 As Double
                    Try
                        oPipeElevation1 = oParamsElevationTarget.Value("Pipe Network 1 Elevation")
                        Dim oPipeId As ObjectId
                        Dim oPipe As Pipe

                        oPipeElevation1.GetNearestPipeOfNetworkToAlignment(oAlignmentId, corridorState.CurrentStation, oPipeId)
                        oPipe = tm.GetObject(oPipeId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                        dRadius1 = oPipe.OuterDiameterOrWidth() / 2
                        dPipeElevation1 = oPipeElevation1.GetElevation(oAlignmentId, oOrigin.Station)
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe3")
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
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 2'", "TrenchPipe3")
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

                    Dim dHorz(0 To 2, 0 To 2) As Double
                    Dim dOffsetToPipe(0 To 2) As Double
                    Dim dPipeNetworkOffset(0 To 2) As Double
                    Dim dPipeElevation(0 To 2) As Double
                    dHorz(1, 1) = dHorz(1, 2) = dHorzArray(1)
                    dHorz(2, 1) = dHorz(2, 2) = dHorzArray(2)
                    dOffsetToPipe(1) = dOffsetToPipe1
                    dOffsetToPipe(2) = dOffsetToPipe2
                    Dim dRadius(0 To 2) As Double ' Array to contain radius of pipe1 and pipe2
                    dRadius(1) = dRadius1
                    dRadius(2) = dRadius2
                    dPipeNetworkOffset(1) = vPipeNetworkOffset1
                    dPipeNetworkOffset(2) = vPipeNetworkOffset2
                    dPipeElevation(1) = dPipeElevation1
                    dPipeElevation(2) = dPipeElevation2

                    Dim nIndex As Integer
                    '-----------------------------
                    Dim dTestPointOffset As Double
                    'Check the Pipe Network 1 offset requirement
                    For nIndex = 1 To 2
                        'First check right side
                        oTestPoint.Station = oOrigin.Station
                        oTestPoint.Offset = dOffsetToPipe(nIndex) + dPipeNetworkOffset(nIndex) + dRadius(nIndex) + oOrigin.Offset
                        oTestPoint.Elevation = dPipeElevation(nIndex)
                        If Not (oRockSurfaceId = Nothing) Then
                            If Not corridorState.IsAboveSurface(oRockSurfaceId, oAlignmentId, oTestPoint) Then
                                x = dPipeNetworkOffset(nIndex) + dOffsetToPipe(nIndex) + dRadius(nIndex)
                                y = dPipeElevation(nIndex) - oOrigin.Elevation
                                dSlope = vSideslopeRock
                            Else
                                'If it is above the Rock surface
                                Try
                                    oRightIntersectionPointWithSurface = corridorState.IntersectSurface(oRockSurfaceId, oAlignmentId, oTestPoint, True, vSideslopeRock)
                                    If (oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation < dVertArray(2)) Then
                                        'If the intersection point is below the Point2 horizontal, so directly use vSideslope 
                                        x = dPipeNetworkOffset(nIndex) + dOffsetToPipe(nIndex) + dRadius(nIndex)
                                        y = dPipeElevation(nIndex) - oOrigin.Elevation
                                        'dHorz2 = x - (y - dVertArray(2)) / vSideslope
                                        dSlope = vSideslope
                                    Else
                                        ' so there will be two section, one is above rock surface, the other is below
                                        x = oRightIntersectionPointWithSurface.Offset - oOrigin.Offset
                                        y = oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                                        'dHorz2 = x - (y - dVertArray(2)) / vSideslopeRock
                                        dSlope = vSideslopeRock
                                    End If
                                Catch
                                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection with Rock Surface", "TrenchPipe3")
                                    Exit Sub
                                End Try
                            End If
                            dHorz(2, nIndex) = x - (y - dVertArray(2)) / dSlope
                        Else
                            'for no RockSurface specified case
                            dTestPointOffset = ((dPipeElevation(nIndex) - oOrigin.Elevation) - dVertArray(2)) / vSideslope + vWidth / 2
                            If dTestPointOffset < (dPipeNetworkOffset(nIndex) + dOffsetToPipe(nIndex) + dRadius(nIndex)) Then
                                'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                                x = dPipeNetworkOffset(nIndex) + dOffsetToPipe(nIndex) + dRadius(nIndex)
                                y = dPipeElevation(nIndex) - oOrigin.Elevation
                                dHorz(2, nIndex) = x - (y - dVertArray(2)) / vSideslope
                            End If
                        End If
                        'Then check the left side
                        oTestPoint.Station = oOrigin.Station
                        oTestPoint.Offset = dOffsetToPipe(nIndex) - dPipeNetworkOffset(nIndex) - dRadius(nIndex) + oOrigin.Offset
                        oTestPoint.Elevation = dPipeElevation(nIndex)
                        If Not (oRockSurfaceId = Nothing) Then
                            If Not corridorState.IsAboveSurface(oRockSurfaceId, oAlignmentId, oTestPoint) Then
                                x = dOffsetToPipe(nIndex) - dPipeNetworkOffset(nIndex) - dRadius(nIndex)
                                y = dPipeElevation(nIndex) - oOrigin.Elevation
                                dSlope = vSideslopeRock
                            Else
                                'If it is above the Rock surface
                                Try
                                    oLeftIntersectionPointWithSurface = corridorState.IntersectSurface(oRockSurfaceId, oAlignmentId, oTestPoint, False, vSideslopeRock)
                                    If (oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation < dVertArray(1)) Then
                                        'If the intersection point is below the Point1 horizontal, so directly use vSideslope 
                                        x = dOffsetToPipe(nIndex) - dPipeNetworkOffset(nIndex) - dRadius(nIndex)
                                        y = dPipeElevation(nIndex) - oOrigin.Elevation
                                        dSlope = vSideslope
                                    Else
                                        ' so there will be two section, one is above rock surface, the other is below
                                        x = oLeftIntersectionPointWithSurface.Offset - oOrigin.Offset
                                        y = oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                                        dSlope = vSideslopeRock
                                    End If
                                Catch
                                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection with Rock Surface", "TrenchPipe3")
                                    Exit Sub
                                End Try
                            End If
                            dHorz(1, nIndex) = x + (y - dVertArray(1)) / dSlope
                        Else
                            'for no RockSurface specified case
                            dTestPointOffset = -((dOffsetToPipe(nIndex) - oOrigin.Elevation) - dVertArray(1)) / vSideslope - vWidth / 2
                            If dTestPointOffset > (dOffsetToPipe(nIndex) - dPipeNetworkOffset(nIndex) - dRadius(nIndex)) Then
                                'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                                x = -(dPipeNetworkOffset(nIndex) - dOffsetToPipe(nIndex) + dRadius(nIndex))
                                y = dPipeElevation(nIndex) - oOrigin.Elevation
                                dHorz(1, nIndex) = x + (y - dVertArray(1)) / vSideslope
                            End If
                        End If
                    Next nIndex
                    dHorzArray(1) = Min(Min(dHorz(1, 1), dHorz(1, 2)), dHorzArray(1))
                    dHorzArray(2) = Max(Max(dHorz(2, 1), dHorz(2, 2)), dHorzArray(2))
                Else
                    'which indicates that the two pipes are at the same side, it is considered as an error
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe3")
                    Exit Sub
                End If
            ElseIf (Not oPipeOffset1 Is Nothing) Then
                'According to spec, we only search 3 feet(1m) from the controlling baseline
                If Abs(dOffsetToPipe1) > 3 Then
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe3")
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
                        dPipeElevation1 = oPipeElevation1.GetElevation(oAlignmentId, oOrigin.Station)
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Logical Name: 'Pipe Network 1'", "TrenchPipe3")
                        Exit Sub
                    End Try
                    '------------------------

                    dVertArray(5) = dPipeElevation1 - oOrigin.Elevation - vSBMDepth - dRadius1
                    dVertArray(6) = dVertArray(5)
                    dVertArray(7) = dPipeElevation1 - oOrigin.Elevation + vSBMCover + dRadius1
                    dVertArray(8) = dVertArray(7)
                    dVertArray(1) = dVertArray(5) - vBeddingDepth
                    dVertArray(2) = dVertArray(1)
                    'give the default horizontal coordinate value to Point1 and Point2
                    dHorzArray(1) = -vWidth / 2
                    dHorzArray(2) = -dHorzArray(1)
                    '-------------------------
                    'Check the Pipe Network 1 offset requirement
                    Dim dHorz1, dHorz2 As Double
                    Dim dTestPointOffset As Double
                    'First check right side
                    oTestPoint.Station = oOrigin.Station
                    oTestPoint.Offset = dOffsetToPipe1 + vPipeNetworkOffset1 + dRadius1 + oOrigin.Offset
                    oTestPoint.Elevation = dPipeElevation1
                    If Not (oRockSurfaceId = Nothing) Then
                        If Not corridorState.IsAboveSurface(oRockSurfaceId, oAlignmentId, oTestPoint) Then
                            x = vPipeNetworkOffset1 + dOffsetToPipe1 + dRadius1
                            y = dPipeElevation1 - oOrigin.Elevation
                            dSlope = vSideslopeRock
                            'dHorz2 = x - (y - dVertArray(2)) / vSideslopeRock
                        Else
                            'If it is above the Rock surface
                            Try
                                oRightIntersectionPointWithSurface = corridorState.IntersectSurface(oRockSurfaceId, oAlignmentId, oTestPoint, True, vSideslope)
                                If (oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation < dVertArray(2)) Then
                                    'If the intersection point is below the Point2 horizontal, so directly use vSideslope 
                                    x = vPipeNetworkOffset1 + dOffsetToPipe1 + dRadius1
                                    y = dPipeElevation1 - oOrigin.Elevation
                                    'dHorz2 = x - (y - dVertArray(2)) / vSideslope
                                    dSlope = vSideslope
                                Else
                                    ' so there will be two section, one is above rock surface, the other is below
                                    x = oRightIntersectionPointWithSurface.Offset - oOrigin.Offset
                                    y = oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                                    'dHorz2 = x - (y - dVertArray(2)) / vSideslopeRock
                                    dSlope = vSideslopeRock
                                End If
                            Catch
                                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection with Rock Surface", "TrenchPipe3")
                                Exit Sub
                            End Try
                        End If
                        dHorz2 = x - (y - dVertArray(2)) / dSlope
                        If dHorz2 > dHorzArray(2) Then
                            dHorzArray(2) = dHorz2
                        End If
                    Else
                        'for no RockSurface specified case
                        dTestPointOffset = ((dPipeElevation1 - oOrigin.Elevation) - dVertArray(2)) / vSideslope + vWidth / 2
                        If dTestPointOffset < (vPipeNetworkOffset1 + dOffsetToPipe1 + dRadius1) Then
                            'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                            x = vPipeNetworkOffset1 + dOffsetToPipe1 + dRadius1
                            y = dPipeElevation1 - oOrigin.Elevation
                            dHorzArray(2) = x - (y - dVertArray(2)) / vSideslope
                        End If
                    End If
                    'Then check the left side
                    oTestPoint.Station = oOrigin.Station
                    oTestPoint.Offset = dOffsetToPipe1 - vPipeNetworkOffset1 - dRadius1 + oOrigin.Offset
                    oTestPoint.Elevation = dPipeElevation1
                    If Not (oRockSurfaceId = Nothing) Then
                        If Not corridorState.IsAboveSurface(oRockSurfaceId, oAlignmentId, oTestPoint) Then
                            x = dOffsetToPipe1 - vPipeNetworkOffset1 - dRadius1
                            y = dPipeElevation1 - oOrigin.Elevation
                            dSlope = vSideslopeRock
                            'dHorz2 = x - (y - dVertArray(2)) / vSideslopeRock
                        Else
                            'If it is above the Rock surface
                            Try
                                oLeftIntersectionPointWithSurface = corridorState.IntersectSurface(oRockSurfaceId, oAlignmentId, oTestPoint, False, vSideslope)
                                If (oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation < dVertArray(1)) Then
                                    'If the intersection point is below the Point1 horizontal, so directly use vSideslope 
                                    x = dOffsetToPipe1 - vPipeNetworkOffset1 - dRadius1
                                    y = dPipeElevation1 - oOrigin.Elevation
                                    'dHorz2 = x - (y - dVertArray(2)) / vSideslope
                                    dSlope = vSideslope
                                Else
                                    ' so there will be two section, one is above rock surface, the other is below
                                    x = oLeftIntersectionPointWithSurface.Offset - oOrigin.Offset
                                    y = oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                                    'dHorz2 = x - (y - dVertArray(2)) / vSideslopeRock
                                    dSlope = vSideslopeRock
                                End If
                            Catch
                                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection with Rock Surface", "TrenchPipe3")
                                Exit Sub
                            End Try
                        End If
                        dHorz1 = x + (y - dVertArray(1)) / dSlope
                        If dHorz1 < dHorzArray(1) Then
                            dHorzArray(1) = dHorz1
                        End If
                    Else
                        'for no RockSurface specified case
                        dTestPointOffset = -((dPipeElevation1 - oOrigin.Elevation) - dVertArray(1)) / vSideslope - vWidth / 2
                        If dTestPointOffset > (dOffsetToPipe1 - vPipeNetworkOffset1 - dRadius1) Then
                            'in this case the trench width should be adjusted to satisfy the Pipe Network 1 offset requirement
                            x = -(vPipeNetworkOffset1 - dOffsetToPipe1 + dRadius1)
                            y = dPipeElevation1 - oOrigin.Elevation
                            dHorzArray(1) = x + (y - dVertArray(1)) / vSideslope
                        End If
                    End If
                End If
            End If

            'Then calculate the coordinate value for other points
            'first calculate the right side points
            oTestPoint.Station = oOrigin.Station
            oTestPoint.Offset = dHorzArray(2) + oOrigin.Offset
            oTestPoint.Elevation = dVertArray(2) + oOrigin.Elevation
            If Not (oRockSurfaceId = Nothing) Then
                If Not corridorState.IsAboveSurface(oRockSurfaceId, oAlignmentId, oTestPoint) Then
                    Try
                        oRightIntersectionPointWithSurface = corridorState.IntersectSurface(oRockSurfaceId, oAlignmentId, oTestPoint, True, vSideslopeRock)
                        dHorzArray(10) = oRightIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(10) = oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                        ' For point 6
                        If (dVertArray(6) > dVertArray(10)) Then
                            x = dHorzArray(10)
                            y = dVertArray(10)
                            dSlope = vSideslope
                        Else
                            x = dHorzArray(2)
                            y = dVertArray(2)
                            dSlope = vSideslopeRock
                        End If
                        dHorzArray(6) = x + (dVertArray(6) - y) / dSlope
                        'For point 8
                        If (dVertArray(8) > dVertArray(10)) Then
                            x = dHorzArray(10)
                            y = dVertArray(10)

                            dSlope = vSideslope
                        Else
                            x = dHorzArray(6)
                            y = dVertArray(6)
                            dSlope = vSideslopeRock
                        End If
                        dHorzArray(8) = x + (dVertArray(8) - y) / dSlope
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection with Rock Surface", "TrenchPipe3")
                        Exit Sub
                    End Try
                    'For point 4
                    oTestPoint.Station = oOrigin.Station
                    If (dVertArray(8) > dVertArray(10)) Then
                        oTestPoint.Offset = dHorzArray(8) + oOrigin.Offset
                        oTestPoint.Elevation = dVertArray(8) + oOrigin.Elevation
                    Else
                        oTestPoint.Offset = dHorzArray(10) + oOrigin.Offset
                        oTestPoint.Elevation = dVertArray(10) + oOrigin.Elevation
                    End If
                    Try
                        oRightIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oTestPoint, True, vSideslope)
                        dHorzArray(4) = oRightIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(4) = oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection with Existing Surface", "TrenchPipe3")
                        Exit Sub
                    End Try
                Else
                    'If it is above the Rock surface
                    dHorzArray(6) = dHorzArray(2) + (dVertArray(6) - dVertArray(2)) / vSideslope
                    dHorzArray(8) = dHorzArray(6) + (dVertArray(8) - dVertArray(6)) / vSideslope
                    'In this case, a trick, take P10 and P8 as the same point
                    dHorzArray(10) = dHorzArray(8)
                    dVertArray(10) = dVertArray(8)
                    oTestPoint.Station = oOrigin.Station
                    oTestPoint.Offset = dHorzArray(8) + oOrigin.Offset
                    oTestPoint.Elevation = dVertArray(8) + oOrigin.Elevation
                    Try
                        oRightIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oTestPoint, True, vSideslope)
                        dHorzArray(4) = oRightIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(4) = oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection with Existing Surface", "TrenchPipe3")
                        Exit Sub
                    End Try
                End If
            Else
                'If there is no Rock Surface
                dHorzArray(6) = dHorzArray(2) + (dVertArray(6) - dVertArray(2)) / vSideslope
                dHorzArray(8) = dHorzArray(6) + (dVertArray(8) - dVertArray(6)) / vSideslope
                'In this case, a trick, take P10 and P8 as the same point
                dHorzArray(10) = dHorzArray(8)
                dVertArray(10) = dVertArray(8)
                oTestPoint.Station = oOrigin.Station
                oTestPoint.Offset = dHorzArray(8) + oOrigin.Offset
                oTestPoint.Elevation = dVertArray(8) + oOrigin.Elevation
                Try
                    oRightIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oTestPoint, True, vSideslope)
                    dHorzArray(4) = oRightIntersectionPointWithSurface.Offset - oOrigin.Offset
                    dVertArray(4) = oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                Catch
                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "RightIntersection with Existing Surface", "TrenchPipe3")
                    Exit Sub
                End Try
            End If
            'then calculate the left side points
            oTestPoint.Station = oOrigin.Station
            oTestPoint.Offset = dHorzArray(1) + oOrigin.Offset
            oTestPoint.Elevation = dVertArray(1) + oOrigin.Elevation
            If Not (oRockSurfaceId = Nothing) Then
                If Not corridorState.IsAboveSurface(oRockSurfaceId, oAlignmentId, oTestPoint) Then
                    Try
                        oLeftIntersectionPointWithSurface = corridorState.IntersectSurface(oRockSurfaceId, oAlignmentId, oTestPoint, False, vSideslopeRock)
                        dHorzArray(9) = oLeftIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(9) = oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                        ' For point 5
                        If (dVertArray(5) > dVertArray(9)) Then
                            x = dHorzArray(9)
                            y = dVertArray(9)
                            dSlope = vSideslope
                        Else
                            x = dHorzArray(1)
                            y = dVertArray(1)
                            dSlope = vSideslopeRock
                        End If
                        dHorzArray(5) = x - (dVertArray(5) - y) / dSlope
                        'For point 7
                        If (dVertArray(7) > dVertArray(9)) Then
                            x = dHorzArray(9)
                            y = dVertArray(9)
                            dSlope = vSideslope
                        Else
                            x = dHorzArray(5)
                            y = dVertArray(5)
                            dSlope = vSideslopeRock
                        End If
                        dHorzArray(7) = x - (dVertArray(7) - y) / dSlope
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "LeftIntersection with Rock Surface", "TrenchPipe3")
                        Exit Sub
                    End Try
                    'For point 3
                    oTestPoint.Station = oOrigin.Station
                    If (dVertArray(7) > dVertArray(9)) Then
                        oTestPoint.Offset = dHorzArray(7) + oOrigin.Offset
                        oTestPoint.Elevation = dVertArray(7) + oOrigin.Elevation
                    Else
                        oTestPoint.Offset = dHorzArray(9) + oOrigin.Offset
                        oTestPoint.Elevation = dVertArray(9) + oOrigin.Elevation
                    End If
                    Try
                        oLeftIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oTestPoint, False, vSideslope)
                        dHorzArray(3) = oLeftIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(3) = oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "LeftIntersection with Existing Surface", "TrenchPipe3")
                        Exit Sub
                    End Try
                Else
                    'If it is above the Rock surface
                    dHorzArray(5) = dHorzArray(1) - (dVertArray(5) - dVertArray(1)) / vSideslope
                    dHorzArray(7) = dHorzArray(5) + (dVertArray(7) - dVertArray(5)) / vSideslope
                    'In this case, a trick, take P9 and P7 as the same point
                    dHorzArray(9) = dHorzArray(7)
                    dVertArray(9) = dVertArray(7)
                    oTestPoint.Station = oOrigin.Station
                    oTestPoint.Offset = dHorzArray(7) + oOrigin.Offset
                    oTestPoint.Elevation = dVertArray(7) + oOrigin.Elevation
                    Try
                        oLeftIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oTestPoint, False, vSideslope)
                        dHorzArray(3) = oRightIntersectionPointWithSurface.Offset - oOrigin.Offset
                        dVertArray(3) = oRightIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                    Catch
                        Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "LeftIntersection with Existing Surface", "TrenchPipe3")
                        Exit Sub
                    End Try
                End If
            Else
                'If there is no  Rock surface
                dHorzArray(5) = dHorzArray(1) - (dVertArray(5) - dVertArray(1)) / vSideslope
                dHorzArray(7) = dHorzArray(5) - (dVertArray(7) - dVertArray(5)) / vSideslope
                'In this case, a trick, take P9 and P7 as the same point
                dHorzArray(9) = dHorzArray(7)
                dVertArray(9) = dVertArray(7)
                oTestPoint.Station = oOrigin.Station
                oTestPoint.Offset = dHorzArray(7) + oOrigin.Offset
                oTestPoint.Elevation = dVertArray(7) + oOrigin.Elevation
                Try
                    oLeftIntersectionPointWithSurface = corridorState.IntersectSurface(oSurfaceId, oAlignmentId, oTestPoint, False, vSideslope)
                    dHorzArray(3) = oLeftIntersectionPointWithSurface.Offset - oOrigin.Offset
                    dVertArray(3) = oLeftIntersectionPointWithSurface.Elevation - oOrigin.Elevation
                Catch
                    Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "LeftIntersection with Existing Surface", "TrenchPipe3")
                    Exit Sub
                End Try
            End If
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
        oPointArray(9) = corridorPoints.Add(dHorzArray(9), dVertArray(9), "")
        oPointArray(10) = corridorPoints.Add(dHorzArray(10), dVertArray(10), "")

        Dim oLinkArray(0 To 11) As Link
        Dim oLinkPointArray(1) As Point
        'special for the triple points link
        Dim oPolyLinkPointArray(0 To 2) As Point
        Dim oCounterLinkArray(1) As Link

        If ((dVertArray(9) <= dVertArray(3)) And (dVertArray(9) >= dVertArray(7))) Then
            oPolyLinkPointArray(0) = oPointArray(3)
            oPolyLinkPointArray(1) = oPointArray(9)
            oPolyLinkPointArray(2) = oPointArray(7)
            oLinkArray(1) = oCorridorLinks.Add(oPolyLinkPointArray, Codes.Trench.Code) 'L1
            Try
                oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchDaylight.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchBedding.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchBackfill.Code)
            Catch
            End Try
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(5)
            oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L2
            Try
                oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(2).Codes.TryAdd(Codes.TrenchBedding.Code)
            Catch
            End Try
            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(1)
            oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L3
            Try
                oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try

        ElseIf ((dVertArray(9) <= dVertArray(7)) And (dVertArray(9) >= dVertArray(5))) Then
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(7)
            oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L1
            Try
                oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchDaylight.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchBedding.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchBackfill.Code)
            Catch
            End Try
            oPolyLinkPointArray(0) = oPointArray(7)
            oPolyLinkPointArray(1) = oPointArray(9)
            oPolyLinkPointArray(2) = oPointArray(5)
            oLinkArray(2) = oCorridorLinks.Add(oPolyLinkPointArray, Codes.Trench.Code) 'L2
            Try
                oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(2).Codes.TryAdd(Codes.TrenchBedding.Code)
            Catch
            End Try
            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(1)
            oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L3
            Try
                oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try
        ElseIf ((dVertArray(9) <= dVertArray(5)) And (dVertArray(9) >= dVertArray(1))) Then
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(7)

            oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L1
            Try
                oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchDaylight.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchBedding.Code)
                oLinkArray(1).Codes.TryAdd(Codes.TrenchBackfill.Code)
            Catch
            End Try
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(5)
            oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L2
            Try
                oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(2).Codes.TryAdd(Codes.TrenchBedding.Code)
            Catch
            End Try
            oPolyLinkPointArray(0) = oPointArray(5)
            oPolyLinkPointArray(1) = oPointArray(9)
            oPolyLinkPointArray(2) = oPointArray(1)
            oLinkArray(3) = oCorridorLinks.Add(oPolyLinkPointArray, Codes.Trench.Code) 'L3
            Try
                oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try
        End If

        If ((dVertArray(10) <= dVertArray(4)) And (dVertArray(10) >= dVertArray(8))) Then
            oPolyLinkPointArray(0) = oPointArray(8)
            oPolyLinkPointArray(1) = oPointArray(10)
            oPolyLinkPointArray(2) = oPointArray(4)
            oLinkArray(7) = oCorridorLinks.Add(oPolyLinkPointArray, Codes.Trench.Code) 'L7
            Try
                oLinkArray(7).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchDaylight.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchBedding.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchBackfill.Code)
            Catch
            End Try
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(8)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L6
            Try
                oLinkArray(6).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(6).Codes.TryAdd(Codes.TrenchBedding.Code)
            Catch
            End Try
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(6)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L5
            Try
                oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try

        ElseIf ((dVertArray(10) <= dVertArray(8)) And (dVertArray(10) >= dVertArray(6))) Then
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(4)
            oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L7
            Try
                oLinkArray(7).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchDaylight.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchBedding.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchBackfill.Code)
            Catch
            End Try
            oPolyLinkPointArray(0) = oPointArray(6)
            oPolyLinkPointArray(1) = oPointArray(10)
            oPolyLinkPointArray(2) = oPointArray(8)
            oLinkArray(6) = oCorridorLinks.Add(oPolyLinkPointArray, Codes.Trench.Code) 'L6
            Try
                oLinkArray(6).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(6).Codes.TryAdd(Codes.TrenchBedding.Code)
            Catch
            End Try
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(6)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L5
            Try
                oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try
        ElseIf ((dVertArray(10) <= dVertArray(6)) And (dVertArray(10) >= dVertArray(2))) Then
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(4)

            oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L7
            Try
                oLinkArray(7).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchDaylight.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchBedding.Code)
                oLinkArray(7).Codes.TryAdd(Codes.TrenchBackfill.Code)
            Catch
            End Try
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(8)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L6
            Try
                oLinkArray(6).Codes.TryAdd(Codes.Datum.Code)
                oLinkArray(6).Codes.TryAdd(Codes.TrenchBedding.Code)
            Catch
            End Try
            oPolyLinkPointArray(0) = oPointArray(2)
            oPolyLinkPointArray(1) = oPointArray(10)
            oPolyLinkPointArray(2) = oPointArray(6)
            oLinkArray(5) = oCorridorLinks.Add(oPolyLinkPointArray, Codes.Trench.Code) 'L5
            Try
                oLinkArray(5).Codes.TryAdd(Codes.Datum.Code)
            Catch
            End Try
        End If

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code) 'L4
        Try
            oLinkArray(4).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(4).Codes.TryAdd(Codes.TrenchBottom.Code)
        Catch
        End Try

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, Codes.TrenchBackfill.Code) 'L8


        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, Codes.TrenchBedding.Code) 'L9


        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        oCounterLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Trench.Code)
        Try
            oCounterLinkArray(0).Codes.TryAdd(Codes.Datum.Code)
        Catch
        End Try

        Dim oS1LinkArray(0 To 3) As Link
        oS1LinkArray(0) = oLinkArray(3)
        oS1LinkArray(1) = oLinkArray(4)
        oS1LinkArray(2) = oLinkArray(5)
        oS1LinkArray(3) = oLinkArray(9)
        corridorShapes.Add(oS1LinkArray, Codes.TrenchBedding.Code) 'S1

        Dim oS2LinkArray(0 To 3) As Link
        oS2LinkArray(0) = oLinkArray(2)
        oS2LinkArray(1) = oCounterLinkArray(0)
        oS2LinkArray(2) = oLinkArray(6)
        oS2LinkArray(3) = oLinkArray(8)

        corridorShapes.Add(oS2LinkArray, Codes.TrenchBackfill.Code) 'S2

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
        oParamsDouble.Add("SideslopeRock", vSideslopeRock)


    End Sub

End Class

