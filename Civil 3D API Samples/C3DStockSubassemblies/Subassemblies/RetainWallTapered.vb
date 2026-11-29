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


Public Class RetainWallTapered
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: RetainWallTapered
    '
    '   Description: This subassembly inserts a retaining wall structure with one of the side tapered and an optional key at the bottom
    '
    ' Logical Names: Name                       Type       Optional  Description
    '                --------------------------------------------------------------
    '                WallHeightProfile          Profile    Yes       May be used to override the fixed wall height and tie to a profile. Assigned profile corresponds to     Optional
    '                TargetDTM                  Surface    Yes       May be used to judge fill/cut condition
    ' Input Parameters: Name               Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                  long     No         g_iRight         Indicates which side the subassembly is inserted.
    '                WallTopWidth          double   No         0.958            Specifies the width of the wall at the top
    '                TopHeight             double   No         1.32             the distance between the top-of-the wall and the hook in fill or the new hook in cut
    '                FootingCover          double   No         1.667            The depth of cover from the top-of-footing to the finish grade line on the back side of the wall in fill or to the hook when in cut
    '                Key                   long     No         g_iTrue          Species to add an optional key below the footing

    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None

    Private Const SideDefault = Utilities.Right
    Private Const WallTopWidthDefault = 0.958
    Private Const TopHeightDefault = 1.32
    Private Const FootingCoverDefault = 1.667
    Private Const KeyDefault = Utilities.ITrue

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
        oParamLong = oParamsLong.Add("WallHeightProfile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "8790"

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "8791"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsLong.Add("Side", SideDefault)

        oParamsDouble.Add("WallTopWidth", WallTopWidthDefault)
        oParamsDouble.Add("TopHeight", TopHeightDefault)
        oParamsDouble.Add("FootingCover", FootingCoverDefault)

        oParamsLong.Add("Key", KeyDefault)

    End Sub

    ' --------------------------------------------------------------------------
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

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

        '-------------------------------------------------------
        ' RetainWallTapered dimensions
        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim vWallTopWidth As Double
        Try
            vWallTopWidth = oParamsDouble.Value("WallTopWidth")
        Catch
            vWallTopWidth = WallTopWidthDefault
        End Try


        Dim vTopHeight As Double
        Try
            vTopHeight = oParamsDouble.Value("TopHeight")
        Catch
            vTopHeight = TopHeightDefault
        End Try


        Dim vFootingCover As Double
        Try
            vFootingCover = oParamsDouble.Value("FootingCover")
        Catch
            vFootingCover = FootingCoverDefault
        End Try


        Dim vKey As Long
        Try
            vKey = oParamsLong.Value("Key")
        Catch
            vKey = KeyDefault
        End Try



        ' flip about Y-axis
        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
        Else
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oCurrentAlignment As Alignment = Nothing
        Dim oCurrentAlignmentId As ObjectId

        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

        '---------------------------------------------------------
        ' Check user input
        If vWallTopWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "WallTopWidth", "RetainWallTapered")
            vWallTopWidth = WallTopWidthDefault
        End If

        If vTopHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "TopHeight", "RetainWallTapered")
            vTopHeight = TopHeightDefault
        End If

        If vFootingCover <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FootingCover", "RetainWallTapered")
            vFootingCover = FootingCoverDefault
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
        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oPoint1 As Point
        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point
        Dim oPoint5 As Point
        Dim oPoint6 As Point
        Dim oPoint7 As Point
        Dim oPoint8 As Point
        Dim oPoint9 As Point
        Dim oPoint10 As Point
        Dim oPoint11 As Point
        Dim oPoint12 As Point
        Dim oPoint13 As Point
        Dim oPoint14 As Point

        Dim oLinkPointArray(1) As Point
        Dim oLink1 As Link
        Dim oLink2 As Link
        Dim oLink3 As Link
        Dim oLink4 As Link
        Dim oLink5 As Link
        Dim oLink6 As Link
        Dim oLink7 As Link
        Dim oLink8 As Link
        Dim oLink9 As Link
        Dim oLink10 As Link
        Dim oLink11 As Link
        Dim oLink12 As Link
        Dim oLink13 As Link
        Dim oLink14 As Link

        Dim oShapeLinkArray() As Link
        If vKey = Utilities.ITrue Then
            'ReDim oShapeLinkArray(1 To 14)
            ReDim oShapeLinkArray(0 To 13)
        Else
            'ReDim oShapeLinkArray(1 To 10)
            ReDim oShapeLinkArray(0 To 9)
        End If

        Dim dHorzArray(0 To 14) As Double
        Dim dVertArray(0 To 14) As Double

        'If in design mode, judge cut or fill, and get the Logical profile to cal wall height
        Dim isFill As Boolean
        isFill = True

        Dim dWallHeight As Double
        If corridorState.Mode <> CorridorMode.Layout Then
            '*********************************************************
            'On Error Resume Next
            Dim elevationTarget As SlopeElevationTarget
            Try
                elevationTarget = oParamsElevationTarget.Value("WallHeightProfile")
            Catch
                elevationTarget = Nothing
            End Try


            Dim hasWallHeightProfile As Boolean
            hasWallHeightProfile = False
            Dim dWallHeightElevation As Double

            If Not elevationTarget Is Nothing Then
                'get elevation on elevationTarget
                Try
                    dWallHeightElevation = elevationTarget.GetElevation(oCurrentAlignmentId, corridorState.CurrentStation, Utilities.GetSide(vSide))
                    hasWallHeightProfile = True
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Wall Height Profile", "RetainWallVertical")
                End Try
            End If
            '*********************************************************
            'On Error GoTo ErrorHandler

            ' Get surface we'll be intersecting with
            Dim oTargetDTM As Autodesk.Civil.DatabaseServices.surface = Nothing
            Dim oTargetDTMId As ObjectId

            Try
                oTargetDTMId = oParamsSurface.Value("TargetDTM")
                oTargetDTM = tm.GetObject(oTargetDTMId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetDTM", "RetainWallTapered")
                Exit Sub
            End Try

            'see defect #933893, should calculate the intersection height at the back side of the wall.
            'dElevationOnSurface100_4 is calculated when the batter slope is 100:4, and so on.
            Dim dElevationOnSurface100_4 As Double
            Dim dElevationOnSurface100_5 As Double
            Dim dElevationOnSurface100_6 As Double
            Dim dElevationOnSurface100_7 As Double
            Dim dElevationOnSurface100_8 As Double

            Dim dEast As Double
            Dim dNorth As Double
            oCurrentAlignment = tm.GetObject(oCurrentAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

            oCurrentAlignment.PointLocation(oOrigin.Station, oOrigin.Offset + dFlip * (vWallTopWidth + vTopHeight * 0.04), dEast, dNorth)
            dElevationOnSurface100_4 = oTargetDTM.FindElevationAtXY(dEast, dNorth)
            oCurrentAlignment.PointLocation(oOrigin.Station, oOrigin.Offset + dFlip * (vWallTopWidth + vTopHeight * 0.05), dEast, dNorth)
            dElevationOnSurface100_5 = oTargetDTM.FindElevationAtXY(dEast, dNorth)
            oCurrentAlignment.PointLocation(oOrigin.Station, oOrigin.Offset + dFlip * (vWallTopWidth + vTopHeight * 0.06), dEast, dNorth)
            dElevationOnSurface100_6 = oTargetDTM.FindElevationAtXY(dEast, dNorth)
            oCurrentAlignment.PointLocation(oOrigin.Station, oOrigin.Offset + dFlip * (vWallTopWidth + vTopHeight * 0.07), dEast, dNorth)
            dElevationOnSurface100_7 = oTargetDTM.FindElevationAtXY(dEast, dNorth)
            oCurrentAlignment.PointLocation(oOrigin.Station, oOrigin.Offset + dFlip * (vWallTopWidth + vTopHeight * 0.08), dEast, dNorth)
            dElevationOnSurface100_8 = oTargetDTM.FindElevationAtXY(dEast, dNorth)

            If corridorState.IsAboveSurface(oTargetDTMId, oCurrentAlignmentId, oOrigin) Then
                isFill = True
            Else
                isFill = False
            End If

            'dTempScale is used to scale the wall height to mm unit.
            Dim dTempScale As Double
            If Utilities.IsProjectUnitsFeet Then
                dTempScale = 1000.0# / 3.2808
            Else
                dTempScale = 1000.0#
            End If

            If hasWallHeightProfile Then
                If isFill Then
                    dWallHeight = oOrigin.Elevation - dWallHeightElevation

                    If dWallHeight * dTempScale >= 9700 Then
                        vFootingCover = dElevationOnSurface100_8 - dWallHeightElevation
                    ElseIf dWallHeight * dTempScale >= 9100 Then
                        vFootingCover = dElevationOnSurface100_7 - dWallHeightElevation
                    ElseIf dWallHeight * dTempScale >= 7900 Then
                        vFootingCover = dElevationOnSurface100_6 - dWallHeightElevation
                    ElseIf dWallHeight * dTempScale >= 7300 Then
                        vFootingCover = dElevationOnSurface100_5 - dWallHeightElevation
                    Else
                        vFootingCover = dElevationOnSurface100_4 - dWallHeightElevation
                    End If
                Else
                    vFootingCover = oOrigin.Elevation - dWallHeightElevation

                    dWallHeight = dElevationOnSurface100_4 - dWallHeightElevation
                    If dWallHeight * dTempScale >= 7300 Then
                        dWallHeight = dElevationOnSurface100_5 - dWallHeightElevation
                        If dWallHeight * dTempScale >= 7900 Then
                            dWallHeight = dElevationOnSurface100_6 - dWallHeightElevation
                        End If
                        If dWallHeight * dTempScale >= 9100 Then
                            dWallHeight = dElevationOnSurface100_7 - dWallHeightElevation
                        End If
                        If dWallHeight * dTempScale >= 9700 Then
                            dWallHeight = dElevationOnSurface100_8 - dWallHeightElevation
                        End If
                    End If
                End If
                If dWallHeight <= 0 Or vFootingCover <= 0 Then
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Footing Profile Elevation", "RetainWallTapered")
                    vFootingCover = FootingCoverDefault
                    hasWallHeightProfile = False
                End If
            End If

            If Not hasWallHeightProfile Then
                If isFill Then
                    dWallHeight = oOrigin.Elevation - dElevationOnSurface100_4 + vFootingCover
                    If dWallHeight * dTempScale >= 7300 Then
                        dWallHeight = oOrigin.Elevation - dElevationOnSurface100_5 + vFootingCover
                        If dWallHeight * dTempScale >= 7900 Then
                            dWallHeight = oOrigin.Elevation - dElevationOnSurface100_6 + vFootingCover
                        End If
                        If dWallHeight * dTempScale >= 9100 Then
                            dWallHeight = oOrigin.Elevation - dElevationOnSurface100_7 + vFootingCover
                        End If
                        If dWallHeight * dTempScale >= 9700 Then
                            dWallHeight = oOrigin.Elevation - dElevationOnSurface100_8 + vFootingCover
                        End If
                    End If
                    'to make sure dWallHeight >= vFootingCover
                    If dWallHeight < vFootingCover Then
                        dWallHeight = vFootingCover
                    End If
                Else
                    dWallHeight = dElevationOnSurface100_4 - oOrigin.Elevation + vFootingCover
                    If dWallHeight * dTempScale >= 7300 Then
                        dWallHeight = dElevationOnSurface100_5 - oOrigin.Elevation + vFootingCover
                        If dWallHeight * dTempScale >= 7900 Then
                            dWallHeight = dElevationOnSurface100_6 - oOrigin.Elevation + vFootingCover
                        End If
                        If dWallHeight * dTempScale >= 9100 Then
                            dWallHeight = dElevationOnSurface100_7 - oOrigin.Elevation + vFootingCover
                        End If
                        If dWallHeight * dTempScale >= 9700 Then
                            dWallHeight = dElevationOnSurface100_8 - oOrigin.Elevation + vFootingCover
                        End If
                    End If
                    'to make sure dWallHeight >= vFootingCover
                    If dWallHeight < vFootingCover Then
                        dWallHeight = vFootingCover
                    End If
                End If
            End If

        Else
            'in layout mode
            If Utilities.IsProjectUnitsFeet Then
                dWallHeight = vFootingCover + 1200.0# / 1000.0# * 3.2808
            Else
                dWallHeight = vFootingCover + 1200.0# / 1000.0#
            End If
        End If

        'Get the Geometry value of the retainWall according with the calibrated table
        If Utilities.IsProjectUnitsFeet Then
            dWallHeight = dWallHeight / 3.2808 * 1000.0#
        Else
            dWallHeight = dWallHeight * 1000.0#
        End If
        If dWallHeight < 1200 Then
            Utilities.RecordWarning(corridorState, CorridorError.ValueTooSmall, "Wall Height", "RetainWallTapered")
        End If
        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim dS As Double 'Batter slope
        Dim dW As Double 'Footing width
        Dim dD As Double 'Footing depth
        Dim dK As Double 'Key depth
        Dim dOffset As Double 'Key center offset from inside
        Dim dV As Double 'Vertical face offset from outside
        If dWallHeight >= 10900 Then
            dS = 0.08
            dW = 6200
            dD = 1200
            dK = 300
            dOffset = dW / 3.0#
            dV = 2000
        ElseIf dWallHeight >= 10300 Then
            dS = 0.08
            dW = 5900
            dD = 1100
            dK = 300
            dOffset = dW / 3.0#
            dV = 1900
        ElseIf dWallHeight >= 9700 Then
            dS = 0.08
            dW = 5600
            dD = 1000
            dK = 300
            dOffset = dW / 3.0#
            dV = 1800
        ElseIf dWallHeight >= 9100 Then
            dS = 0.07
            dW = 5100
            dD = 850
            dK = 300
            dOffset = dW / 3.0#
            dV = 1650
        ElseIf dWallHeight >= 8500 Then
            dS = 0.06
            dW = 4650
            dD = 750
            dK = 300
            dOffset = dW / 3.0#
            dV = 1550
        ElseIf dWallHeight >= 7900 Then
            dS = 0.06
            dW = 4350
            dD = 650
            dK = 300
            dOffset = dW / 3.0#
            dV = 1450
        ElseIf dWallHeight >= 7300 Then
            dS = 0.05
            dW = 4050
            dD = 550
            dK = 300
            dOffset = dW / 3.0#
            dV = 1350
        ElseIf dWallHeight >= 6700 Then
            dS = 0.04
            dW = 3700
            dD = 500
            dK = 300
            dOffset = dW / 3.0#
            dV = 1200
        ElseIf dWallHeight >= 6100 Then
            dS = 0.04
            dW = 3350
            dD = 450
            dK = 300
            dOffset = dW / 3.0#
            dV = 1100
        ElseIf dWallHeight >= 5500 Then
            dS = 0.04
            dW = 3050
            dD = 450
            dK = 300
            dOffset = dW / 3.0#
            dV = 1000
        ElseIf dWallHeight >= 4800 Then
            dS = 0.04
            dW = 2750
            dD = 450
            dK = 300
            dOffset = dW / 3.0#
            dV = 900
        ElseIf dWallHeight >= 4200 Then
            dS = 0.04
            dW = 2450
            dD = 450
            dK = 300
            dOffset = dW / 3.0#
            dV = 800
        ElseIf dWallHeight >= 3600 Then
            dS = 0.04
            dW = 2200
            dD = 400
            dK = 300
            dOffset = dW / 3.0#
            dV = 700
        ElseIf dWallHeight >= 3000 Then
            dS = 0.04
            dW = 1900
            dD = 400
            dK = 200
            dOffset = dW / 4.0#
            dV = 600
        ElseIf dWallHeight >= 2400 Then
            dS = 0.04
            dW = 1600
            dD = 400
            dK = 200
            dOffset = dW / 4.0#
            dV = 500
        ElseIf dWallHeight >= 1800 Then
            dS = 0.04
            dW = 1300
            dD = 400
            dK = 200
            dOffset = dW / 4.0#
            dV = 400
        Else
            dS = 0.04
            dW = 1000
            dD = 400
            dK = 200
            dOffset = dW / 4.0#
            dV = 300
        End If

        If Utilities.IsProjectUnitsFeet Then
            dWallHeight = dWallHeight * 3.2808 / 1000.0#
            dW = dW * 3.2808 / 1000.0#
            dD = dD * 3.2808 / 1000.0#
            dK = dK * 3.2808 / 1000.0#
            dOffset = dOffset * 3.2808 / 1000.0#
            dV = dV * 3.2808 / 1000.0#
        Else
            dWallHeight = dWallHeight / 1000.0#
            dW = dW / 1000.0#
            dD = dD / 1000.0#
            dK = dK / 1000.0#
            dOffset = dOffset / 1000.0#
            dV = dV / 1000.0#
        End If
        dS = 1.0# / dS

        'calculate the retain wall
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#
        If isFill Then
            dHorzArray(2) = dHorzArray(1) + dFlip * vTopHeight / dS
            dVertArray(2) = dVertArray(1) + vTopHeight
            dHorzArray(3) = dHorzArray(2) + dFlip * vWallTopWidth
            dVertArray(3) = dVertArray(2)
            dHorzArray(14) = dHorzArray(3)
            dVertArray(14) = dVertArray(3) - (vTopHeight + dWallHeight - vFootingCover)
            dHorzArray(4) = dHorzArray(14)
            dVertArray(4) = dVertArray(14) - vFootingCover
            dHorzArray(5) = dHorzArray(4) + dFlip * dV
            dVertArray(5) = dVertArray(4)
            dHorzArray(6) = dHorzArray(5)
            dVertArray(6) = dVertArray(5) - dD
            dHorzArray(7) = dHorzArray(6) - dFlip * (dOffset - 2.0# * dK / 2.0#)
            dVertArray(7) = dVertArray(6)
            dHorzArray(8) = dHorzArray(7)
            dVertArray(8) = dVertArray(7) - dK
            dHorzArray(9) = dHorzArray(8) - dFlip * dK * 2.0#
            dVertArray(9) = dVertArray(8)
            dHorzArray(10) = dHorzArray(9)
            dVertArray(10) = dVertArray(9) + dK
            dHorzArray(11) = dHorzArray(6) - dFlip * dW
            dVertArray(11) = dVertArray(6)
            dHorzArray(12) = dHorzArray(11)
            dVertArray(12) = dVertArray(11) + dD
            dHorzArray(13) = dHorzArray(12) + dFlip * (dW - dV - vWallTopWidth - (vTopHeight + dWallHeight) / dS)
            dVertArray(13) = dVertArray(12)
        Else
            dHorzArray(2) = dHorzArray(1) 
            dVertArray(2) = dVertArray(1) + (vTopHeight + dWallHeight - vFootingCover)
            dHorzArray(3) = dHorzArray(2) + dFlip * vWallTopWidth
            dVertArray(3) = dVertArray(2)
            dHorzArray(14) = dHorzArray(3) + dFlip * vTopHeight / dS
            dVertArray(14) = dVertArray(3) - vTopHeight
            dHorzArray(4) = dHorzArray(14) + dFlip * dWallHeight / dS
            dVertArray(4) = dVertArray(14) - dWallHeight
            dHorzArray(5) = dHorzArray(4) + dFlip * (dW - dV - vWallTopWidth - (vTopHeight + dWallHeight) / dS)
            dVertArray(5) = dVertArray(4)
            dHorzArray(6) = dHorzArray(5)
            dVertArray(6) = dVertArray(5) - dD
            dHorzArray(13) = dHorzArray(1) 
            dVertArray(13) = dVertArray(1) - vFootingCover
            dHorzArray(12) = dHorzArray(13) - dFlip * dV
            dVertArray(12) = dVertArray(13)
            dHorzArray(11) = dHorzArray(12)
            dVertArray(11) = dVertArray(12) - dD
            dHorzArray(10) = dHorzArray(11) + dFlip * (dOffset - 2.0# * dK / 2.0#)
            dVertArray(10) = dVertArray(11)
            dHorzArray(9) = dHorzArray(10)
            dVertArray(9) = dVertArray(10) - dK
            dHorzArray(8) = dHorzArray(9) + dFlip * 2.0# * dK
            dVertArray(8) = dVertArray(9)
            dHorzArray(7) = dHorzArray(8)
            dVertArray(7) = dVertArray(8) + dK
        End If

        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.RWFront.Code)
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.RWTop.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.RWBack.Code)
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.RWOutside.Code)
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.RWallB1.Code)
        oPoint11 = corridorPoints.Add(dHorzArray(11), dVertArray(11), Codes.RWallB4.Code)
        oPoint12 = corridorPoints.Add(dHorzArray(12), dVertArray(12), Codes.RWInside.Code)
        oPoint13 = corridorPoints.Add(dHorzArray(13), dVertArray(13), "")
        oPoint14 = corridorPoints.Add(dHorzArray(14), dVertArray(14), Codes.RWHinge.Code)

        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLink1 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink1.Codes.TryAdd(Codes.Wall.Code)

        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint3
        oLink2 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink2.Codes.TryAdd(Codes.Wall.Code)

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint14
        oLink3 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink3.Codes.TryAdd(Codes.Wall.Code)

        oLinkPointArray(0) = oPoint14
        oLinkPointArray(1) = oPoint4
        oLink7 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint5
        oLink8 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint6
        oLink9 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint11
        oLinkPointArray(1) = oPoint12
        oLink10 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint12
        oLinkPointArray(1) = oPoint13
        oLink11 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint13
        oLinkPointArray(1) = oPoint1
        oLink12 = oCorridorLinks.Add(oLinkPointArray, "")

        If vKey = Utilities.ITrue Then
            oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.RWallB2.Code)
            oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), Codes.RWallK1.Code)
            oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), Codes.RWallK2.Code)
            oPoint10 = corridorPoints.Add(dHorzArray(10), dVertArray(10), Codes.RWallB3.Code)

            oLinkPointArray(0) = oPoint6
            oLinkPointArray(1) = oPoint7
            oLink4 = oCorridorLinks.Add(oLinkPointArray, Codes.FootingBottom.Code)

            oLinkPointArray(0) = oPoint7
            oLinkPointArray(1) = oPoint8
            oLink13 = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPoint8
            oLinkPointArray(1) = oPoint9
            oLink5 = oCorridorLinks.Add(oLinkPointArray, Codes.FootingBottom.Code)

            oLinkPointArray(0) = oPoint9
            oLinkPointArray(1) = oPoint10
            oLink14 = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPoint10
            oLinkPointArray(1) = oPoint11
            oLink6 = oCorridorLinks.Add(oLinkPointArray, Codes.FootingBottom.Code)

            oShapeLinkArray(0) = oLink1
            oShapeLinkArray(1) = oLink2
            oShapeLinkArray(2) = oLink3
            oShapeLinkArray(3) = oLink7
            oShapeLinkArray(4) = oLink8
            oShapeLinkArray(5) = oLink9
            oShapeLinkArray(6) = oLink4
            oShapeLinkArray(7) = oLink13
            oShapeLinkArray(8) = oLink5
            oShapeLinkArray(9) = oLink14
            oShapeLinkArray(10) = oLink6
            oShapeLinkArray(11) = oLink10
            oShapeLinkArray(12) = oLink11
            oShapeLinkArray(13) = oLink12
            corridorShapes.Add(oShapeLinkArray, Codes.RWall.Code)
        Else
            oLinkPointArray(0) = oPoint6
            oLinkPointArray(1) = oPoint11
            oLink4 = oCorridorLinks.Add(oLinkPointArray, Codes.FootingBottom.Code)

            oShapeLinkArray(0) = oLink1
            oShapeLinkArray(1) = oLink2
            oShapeLinkArray(2) = oLink3
            oShapeLinkArray(3) = oLink7
            oShapeLinkArray(4) = oLink8
            oShapeLinkArray(5) = oLink9
            oShapeLinkArray(6) = oLink4
            oShapeLinkArray(7) = oLink10
            oShapeLinkArray(8) = oLink11
            oShapeLinkArray(9) = oLink12
            corridorShapes.Add(oShapeLinkArray, Codes.RWall.Code)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("Side", vSide)
        oParamsDouble.Add("WallTopWidth", vWallTopWidth)
        oParamsDouble.Add("TopHeight", vTopHeight)
        oParamsDouble.Add("FootingCover", vFootingCover)
        oParamsLong.Add("Key", vKey)

    End Sub

End Class
