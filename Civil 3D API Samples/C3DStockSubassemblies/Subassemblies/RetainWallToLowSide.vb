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

Public Class RetainWallToLowSide
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: RetainWallToLowSide
    '
    '   Description: This subassembly inserts a retaining wall structure with one of the side tapered. Wall is pushed to a side so that all of the footing is on the high fill side. This subassembly also adds an optional key at the bottom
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
    Private Const Key = Utilities.ITrue

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Get the corridor stateobject
        'Dim oRwyState As State
        'oRwyState = GetCorridorState()

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong
        oParamLong = oParamsLong.Add("WallHeightProfile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "9090"

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "9091"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        ' Get the corridor stateobject
        'Dim oRwyState As AeccCorridorState
        'oRwyState = GetCorridorState()

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsLong.Add("Side", SideDefault)

        oParamsDouble.Add("WallTopWidth", WallTopWidthDefault)
        oParamsDouble.Add("TopHeight", TopHeightDefault)
        oParamsDouble.Add("FootingCover", FootingCoverDefault)

        oParamsLong.Add("Key", Key)
    End Sub

    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        '---------------------------------------------------------
        ' Get the corridor stateobject

        'Dim oRwyState As AeccCorridorState
        'oRwyState = GetCorridorState()
        Dim tm As DBTransactionManager
        tm = HostApplicationServices.WorkingDatabase.TransactionManager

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

        'On Error Resume Next

        '-------------------------------------------------------
        ' RetainWallToLowSide dimensions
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
            vKey = Key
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
        Dim oCurrentAlignmentId As ObjectId
        Dim oCurrentAlignment As Alignment = Nothing
        'Dim oOrigin As New AeccCorridorPointInMem
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

        '---------------------------------------------------------
        ' Check user input
        If vWallTopWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "WallTopWidth", "RetainWallToLowSide")
            vWallTopWidth = WallTopWidthDefault
        End If

        If vTopHeight < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "TopHeight", "RetainWallToLowSide")
            vTopHeight = TopHeightDefault
        End If

        If vFootingCover <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FootingCover", "RetainWallToLowSide")
            vFootingCover = FootingCoverDefault
        End If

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
        Dim oPoint4 As Point = Nothing
        Dim oPoint5 As Point
        Dim oPoint6 As Point
        Dim oPoint7 As Point
        Dim oPoint8 As Point
        Dim oPoint9 As Point
        Dim oPoint10 As Point
        Dim oPoint11 As Point
        Dim oPoint12 As Point
        Dim oPoint13 As Point = Nothing
        Dim oPoint14 As Point

        Dim oLinkPointArray(1) As Point
        Dim oLink1 As Link
        Dim oLink2 As Link
        Dim oLink3 As Link
        Dim oLink4 As Link
        Dim oLink5 As Link
        Dim oLink6 As Link
        Dim oLink7 As Link
        Dim oLink8 As Link = Nothing
        Dim oLink9 As Link
        Dim oLink10 As Link
        Dim oLink11 As Link = Nothing
        Dim oLink12 As Link
        Dim oLink13 As Link
        Dim oLink14 As Link

        Dim oShapeLinkArray() As Link
        If vKey = Utilities.ITrue Then
            ReDim oShapeLinkArray(0 To 12)
        Else
            ReDim oShapeLinkArray(0 To 8)
        End If

        Dim dHorzArray(0 To 14) As Double
        Dim dVertArray(0 To 14) As Double

        'If in design mode, judge cut or fill, and get the Logical profile to cal wall height
        Dim isFill As Boolean
        isFill = True

        Dim dWallHeight As Double
        If corridorState.Mode <> CorridorMode.Layout Then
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
            'On Error GoTo ErrorHandler

            ' Get surface we'll be intersecting with
            Dim oTargetDTMId As ObjectId
            Try
                oTargetDTMId = oParamsSurface.Value("TargetDTM")
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TargetDTM", "RetainWallToLowSide")
                Exit Sub
            End Try

            Dim dElevationOnSurface As Double
            Utilities.CalcElevationOnSurface(oTargetDTMId, oCurrentAlignmentId, oOrigin.Station, oOrigin.Offset + dFlip * vWallTopWidth, dElevationOnSurface)
            If corridorState.IsAboveSurface(oTargetDTMId, oCurrentAlignmentId, oOrigin) Then
                isFill = True
            Else
                isFill = False
            End If

            If hasWallHeightProfile Then
                If isFill Then
                    dWallHeight = oOrigin.Elevation - dWallHeightElevation
                    vFootingCover = dElevationOnSurface - dWallHeightElevation
                Else
                    vFootingCover = oOrigin.Elevation - dWallHeightElevation
                    dWallHeight = dElevationOnSurface - dWallHeightElevation
                End If
            Else
                If isFill Then
                    dWallHeight = oOrigin.Elevation - dElevationOnSurface + vFootingCover
                Else
                    dWallHeight = dElevationOnSurface - oOrigin.Elevation + vFootingCover
                End If
            End If

            'On Error Resume Next
            If dWallHeight <= 0 Or vFootingCover <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Footing Profile Elevation", "RetainWallToLowSide")
                vFootingCover = FootingCoverDefault
                If isFill Then
                    dWallHeight = oOrigin.Elevation - dElevationOnSurface + vFootingCover
                Else
                    dWallHeight = dElevationOnSurface - oOrigin.Elevation + vFootingCover
                End If
            End If
            'On Error GoTo ErrorHandler
        Else
            'in layout mode
            dWallHeight = 3.0# * vFootingCover
        End If

        'Get the Geometry value of the retainWall according with the calibrated table
        If Utilities.IsProjectUnitsFeet() Then
            dWallHeight = dWallHeight / 3.2808 * 1000.0#
        Else
            dWallHeight = dWallHeight * 1000.0#
        End If
        If dWallHeight < 1200 Then
            Utilities.RecordWarning(corridorState, CorridorError.ValueTooSmall, "Wall Height", "RetainWallToLowSide")
        End If

        Dim dS As Double 'Batter slope
        Dim dW As Double 'Footing width
        Dim dD As Double 'Footing depth
        Dim dK As Double 'Key depth
        Dim dOffset As Double 'Key center offset from inside
        If dWallHeight >= 3600 Then
            dS = 0.03
            dW = 2900
            dD = 550
            dK = 300
            dOffset = dW / 2.0#
        ElseIf dWallHeight >= 3000 Then
            dS = 0.03
            dW = 2450
            dD = 450
            dK = 200
            dOffset = dW / 2.0#
        ElseIf dWallHeight >= 2400 Then
            dS = 0.0#
            dW = 2000
            dD = 450
            dK = 200
            dOffset = dW / 2.0#
        ElseIf dWallHeight >= 1800 Then
            dS = 0.0#
            dW = 1250
            dD = 400
            dK = 200
            dOffset = dW / 2.0#
        Else
            dS = 0.0#
            dW = 1550
            dD = 400
            dK = 200
            dOffset = dW / 2.0#
        End If

        If Utilities.IsProjectUnitsFeet() Then
            dWallHeight = dWallHeight * 3.2808 / 1000.0#
            dW = dW * 3.2808 / 1000.0#
            dD = dD * 3.2808 / 1000.0#
            dK = dK * 3.2808 / 1000.0#
            dOffset = dOffset * 3.2808 / 1000.0#
        Else
            dWallHeight = dWallHeight / 1000.0#
            dW = dW / 1000.0#
            dD = dD / 1000.0#
            dK = dK / 1000.0#
            dOffset = dOffset / 1000.0#
        End If
        If dS - 0.0001 < 0.0# Then
            dS = 0.0001
        End If

        'calculate the retain wall
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#
        If isFill Then
            dHorzArray(2) = dHorzArray(1) + dFlip * vTopHeight * dS
            dVertArray(2) = dVertArray(1) + vTopHeight
            dHorzArray(3) = dHorzArray(2) + dFlip * vWallTopWidth
            dVertArray(3) = dVertArray(2)
            dHorzArray(14) = dHorzArray(3) 
            dVertArray(14) = dVertArray(3) - (vTopHeight + dWallHeight - vFootingCover)
            dHorzArray(4) = dHorzArray(14) 
            dVertArray(4) = dVertArray(14) - vFootingCover
            dHorzArray(5) = dHorzArray(4)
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
            dHorzArray(13) = dHorzArray(12) + dFlip * (dW - vWallTopWidth - (vTopHeight + dWallHeight) * dS)
            dVertArray(13) = dVertArray(12)

            oPoint13 = corridorPoints.Add(dHorzArray(13), dVertArray(13), "")
        Else
            dHorzArray(2) = dHorzArray(1)
            dVertArray(2) = dVertArray(1) + (vTopHeight + dWallHeight - vFootingCover)
            dHorzArray(3) = dHorzArray(2) + dFlip * vWallTopWidth
            dVertArray(3) = dVertArray(2)
            dHorzArray(14) = dHorzArray(3) + dFlip * vTopHeight * dS
            dVertArray(14) = dVertArray(3) - vTopHeight
            dHorzArray(4) = dHorzArray(14) + dFlip * dWallHeight * dS
            dVertArray(4) = dVertArray(14) - dWallHeight
            dHorzArray(5) = dHorzArray(4) + dFlip * (dW - vWallTopWidth - (vTopHeight + dWallHeight) * dS)
            dVertArray(5) = dVertArray(4)
            dHorzArray(6) = dHorzArray(5)
            dVertArray(6) = dVertArray(5) - dD
            dHorzArray(13) = dHorzArray(1)
            dVertArray(13) = dVertArray(1) - vFootingCover
            dHorzArray(12) = dHorzArray(13)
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

            oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        End If

        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.RWFront.Code)
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.RWTop.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.RWBack.Code)
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.RWOutside.Code)
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.RWallB1.Code)
        oPoint11 = corridorPoints.Add(dHorzArray(11), dVertArray(11), Codes.RWallB4.Code)
        oPoint12 = corridorPoints.Add(dHorzArray(12), dVertArray(12), Codes.RWInside.Code)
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

        If isFill Then
            oLinkPointArray(0) = oPoint14
            oLinkPointArray(1) = oPoint5
            oLink7 = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            oLinkPointArray(0) = oPoint14
            oLinkPointArray(1) = oPoint4
            oLink7 = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPoint4
            oLinkPointArray(1) = oPoint5
            oLink8 = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint6
        oLink9 = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint11
        oLinkPointArray(1) = oPoint12
        oLink10 = oCorridorLinks.Add(oLinkPointArray, "")

        If isFill Then
            oLinkPointArray(0) = oPoint12
            oLinkPointArray(1) = oPoint13
            oLink11 = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPoint13
            oLinkPointArray(1) = oPoint1
            oLink12 = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            oLinkPointArray(0) = oPoint12
            oLinkPointArray(1) = oPoint1
            oLink12 = oCorridorLinks.Add(oLinkPointArray, "")
        End If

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

            If isFill Then
                oShapeLinkArray(0) = oLink1
                oShapeLinkArray(1) = oLink2
                oShapeLinkArray(2) = oLink3
                oShapeLinkArray(3) = oLink7
                oShapeLinkArray(4) = oLink9
                oShapeLinkArray(5) = oLink4
                oShapeLinkArray(6) = oLink13
                oShapeLinkArray(7) = oLink5
                oShapeLinkArray(8) = oLink14
                oShapeLinkArray(9) = oLink6
                oShapeLinkArray(10) = oLink10
                oShapeLinkArray(11) = oLink11
                oShapeLinkArray(12) = oLink12
            Else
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
                oShapeLinkArray(12) = oLink12
            End If

            corridorShapes.Add(oShapeLinkArray, Codes.RWall.Code)
        Else
            oLinkPointArray(0) = oPoint6
            oLinkPointArray(1) = oPoint11
            oLink4 = oCorridorLinks.Add(oLinkPointArray, Codes.FootingBottom.Code)

            If isFill Then
                oShapeLinkArray(0) = oLink1
                oShapeLinkArray(1) = oLink2
                oShapeLinkArray(2) = oLink3
                oShapeLinkArray(3) = oLink7
                oShapeLinkArray(4) = oLink9
                oShapeLinkArray(5) = oLink4
                oShapeLinkArray(6) = oLink10
                oShapeLinkArray(7) = oLink11
                oShapeLinkArray(8) = oLink12
            Else
                oShapeLinkArray(0) = oLink1
                oShapeLinkArray(1) = oLink2
                oShapeLinkArray(2) = oLink3
                oShapeLinkArray(3) = oLink7
                oShapeLinkArray(4) = oLink8
                oShapeLinkArray(5) = oLink9
                oShapeLinkArray(6) = oLink4
                oShapeLinkArray(7) = oLink10
                oShapeLinkArray(8) = oLink12
            End If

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

        ' Exit Sub

    End Sub

End Class
