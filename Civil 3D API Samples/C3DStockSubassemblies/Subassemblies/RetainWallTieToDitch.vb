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


Public Class RetainWallTieToDitch
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: RetainWallTieToDitch
    '
    '   Description: This subassembly inserts retaining wall structure with a paved shoulder and with special tie slopes to tie to an existing ditch. Further this places an optional barrier on top of the wall and an optional key below the foopting
    '
    ' Logical Names: Name                       Type       Optional  Description
    '                --------------------------------------------------------------
    '                EdgeOfShoulderProfile      Profile    Yes        May be used to override the shoulder slope by teing to a profile.
    '                DitchOffsetAlignment       Alignment  No         Inside edge of ditch profile used to locate Tiew Point
    '                TieInSurface               Surface    No         Existing ground surface to tie in with respect to specified ditch and toe width
    ' Input Parameters: Name               Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                  long     No         g_iRight         Indicates which side the subassembly is inserted.
    '                ShoulderWidth         double   No         4.0              Width of the shoulder from the insertion point
    '                UseSuperelevationSlope long    No         0(No)            Specifies to use slope from superelevation specification defined on the baseline alignment. List of options (a) No (b) Outside shoulder slope (c) Inside shoulder slope
    '                DefaultShoulderSlope  double   No         -0.02            Default cross slope of the shape surface. This value is used if superelevation slope is not used or is not specified for the baseline alignment.
    '                Pave1Depth            double   No         0.083            Depth of Pave 1, Enter ZERO if no Pave 1
    '                Pave2Depth            double   No         0.083            Depth of Pave 2, Enter ZERO if no Pave 2
    '                BaseDepth             double   No         0.33             Depth of base layer
    '                SubBaseDepth          double   No         1.0              Depth of the subgrade layer
    '                WallTopWidth          double   No         0.958            Specifies the width of the wall at the top
    '                FootingCover          double   No         1.667            The depth of cover from the top-of-footing to the finish grade line on the back side of the wall in fill or to the hook when in cut
    '                Key                   long     No         g_iTrue          Species to add an optional key below the footing
    '                UseBarrier            long     No         g_iTrue          Specifies to use a barrier on top of the wall
    '                WalkWidth             double   No         3.3              Width of the walkway link on the tie slope
    '                WalkSlope             double   No         0.25             Slope of the walkway link (grade/slope type)
    '                FillSlope             double   No         0.5              Slope of the fill link from the walkway to the tie point (Slope type)
    '                ToeWidth              double   No         1.67             Width from ditch point to the tie point (to existing inside edge of the ditch)

    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                None

    Private Const SideDefault = Utilities.Right
    Private Const ShoulderWidthDefault = 4.0#
    Private Const UseSuperelevationSlopeDefault = 0
    Private Const DefaultShoulderSlopeDefault = -0.02
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const c_dBaseDepth = 0.33
    Private Const SubBaseDepthDefault = 1.0#
    Private Const WallTopWidthDefault = 0.958
    Private Const FootingCoverDefault = 1.667
    Private Const Key = Utilities.ITrue
    Private Const UseBarrier = Utilities.ITrue
    Private Const WalkWidthDefault = 0.3
    Private Const WalkSlopeDefault = 0.25
    Private Const FillSlopeDefault = 0.5
    Private Const ToeWidthDefault = 1.67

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
        oParamLong = oParamsLong.Add("EdgeOfShoulderProfile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "8990"

        oParamLong = oParamsLong.Add("DitchOffsetAlignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "8991"

        oParamLong = oParamsLong.Add("TieInSurface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "8992"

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

        oParamsDouble.Add("ShoulderWidth", ShoulderWidthDefault)

        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDefault)
        oParamsLong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)

        oParamsDouble.Add("DefaultShoulderSlope", DefaultShoulderSlopeDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", c_dBaseDepth)
        oParamsDouble.Add("SubBaseDepth", SubBaseDepthDefault)

        oParamsDouble.Add("WallTopWidth", WallTopWidthDefault)
        oParamsDouble.Add("FootingCover", FootingCoverDefault)

        oParamsLong.Add("Key", Key)

        oParamsLong.Add("UseBarrier", UseBarrier)

        oParamsDouble.Add("WalkWidth", WalkWidthDefault)
        oParamsDouble.Add("WalkSlope", WalkSlopeDefault)
        oParamsDouble.Add("FillSlope", FillSlopeDefault)
        oParamsDouble.Add("ToeWidth", ToeWidthDefault)

    End Sub

    ' --------------------------------------------------------------------------
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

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
        ' RetainWallTieToDitch dimensions
        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim vShoulderWidth As Double
        Try
            vShoulderWidth = oParamsDouble.Value("ShoulderWidth")
        Catch
            vShoulderWidth = ShoulderWidthDefault
        End Try


        Dim vUseSuperelevationSlope As Long
        Try
            vUseSuperelevationSlope = oParamsLong.Value("UseSuperelevationSlope")
        Catch
            vUseSuperelevationSlope = UseSuperelevationSlopeDefault
        End Try

        Dim vSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vSlopeDirection = oParamsLong.Value("SlopeDirection")
        Catch
            vSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vDefaultShoulderSlope As Double
        Try
            vDefaultShoulderSlope = oParamsDouble.Value("DefaultShoulderSlope")
        Catch
            vDefaultShoulderSlope = DefaultShoulderSlopeDefault
        End Try
        Dim dOriginalDefaultShoulderSlope As Double
        dOriginalDefaultShoulderSlope = vDefaultShoulderSlope


        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = c_dBaseDepth
        End Try


        Dim vSubBaseDepth As Double
        Try
            vSubBaseDepth = oParamsDouble.Value("SubBaseDepth")
        Catch
            vSubBaseDepth = SubBaseDepthDefault
        End Try


        Dim vWallTopWidth As Double
        Try
            vWallTopWidth = oParamsDouble.Value("WallTopWidth")
        Catch
            vWallTopWidth = WallTopWidthDefault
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


        Dim vUseBarrier As Long
        Try
            vUseBarrier = oParamsLong.Value("UseBarrier")
        Catch
            vUseBarrier = UseBarrier
        End Try


        Dim vWalkWidth As Double
        Try
            vWalkWidth = oParamsDouble.Value("WalkWidth")
        Catch
            vWalkWidth = WalkWidthDefault
        End Try


        Dim vWalkSlope As Double
        Try
            vWalkSlope = oParamsDouble.Value("WalkSlope")
        Catch
            vWalkSlope = WalkSlopeDefault
        End Try


        Dim vFillSlope As Double
        Try
            vFillSlope = oParamsDouble.Value("FillSlope")
        Catch
            vFillSlope = FillSlopeDefault
        End Try


        Dim vToeWidth As Double
        Try
            vToeWidth = oParamsDouble.Value("ToeWidth")
        Catch
            vToeWidth = ToeWidthDefault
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
        If vShoulderWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "ShoulderWidth", "RetainWallTieToDitch")
            vShoulderWidth = ShoulderWidthDefault
        End If

        If vPave1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "RetainWallTieToDitch")
            vPave1Depth = Pave1DepthDefault
        End If

        If vPave2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "RetainWallTieToDitch")
            vPave2Depth = Pave2DepthDefault
        End If

        If vBaseDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "BaseDepth", "RetainWallTieToDitch")
            vBaseDepth = c_dBaseDepth
        End If

        If vSubBaseDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "SubBaseDepth", "RetainWallTieToDitch")
            vSubBaseDepth = SubBaseDepthDefault
        End If

        If vWallTopWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "WallTopWidth", "RetainWallTieToDitch")
            vWallTopWidth = WallTopWidthDefault
        End If

        If vFootingCover <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "FootingCover", "RetainWallTieToDitch")
            vFootingCover = FootingCoverDefault
        End If

        If vWalkWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "WalkWidth", "RetainWallTieToDitch")
            vWalkWidth = WalkWidthDefault
        End If

        If vToeWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "ToeWidth", "RetainWallTieToDitch")
            vToeWidth = ToeWidthDefault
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
        Dim oPoint15 As Point
        Dim oPoint16 As Point
        Dim oPoint17 As Point
        Dim oPoint18 As Point
        Dim oPoint19 As Point
        Dim oPoint20 As Point = Nothing
        Dim oPoint21 As Point = Nothing
        Dim oPoint22 As Point = Nothing
        Dim oPoint23 As Point = Nothing
        Dim oPoint24 As Point
        Dim oPoint25 As Point
        Dim oPoint26 As Point
        Dim oPoint27 As Point
        Dim oPoint28 As Point
        Dim oPoint29 As Point
        Dim oPoint30 As Point
        Dim oPoint31 As Point
        Dim oPoint32 As Point
        Dim oPoint33 As Point
        Dim oPoint34 As Point
        Dim oPoint35 As Point

        Dim oLinkPointArray(1) As Point

        Dim oShape1LinkArray() As Link
        If vKey = Utilities.ITrue Then
            ReDim oShape1LinkArray(16)
        Else
            ReDim oShape1LinkArray(12)
        End If

        Dim oShape2LinkArray(8) As Link
        Dim oShape3LinkArray(4) As Link
        Dim oShape4LinkArray(4) As Link
        Dim oShape5LinkArray(4) As Link
        Dim oShape6LinkArray(4) As Link

        Dim dHorzArray(0 To 36) As Double
        Dim dVertArray(0 To 36) As Double

        'If in design mode, get the Logical profile to cal wall height
        Dim dWallHeight As Double
        Dim dOutMostElevationOnSurface As Double
        Dim dFillSlopeWidth As Double
        If corridorState.Mode <> CorridorMode.Layout Then
            oCurrentAlignment = tm.GetObject(oCurrentAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Try
                Dim nVersion As Integer
                nVersion = Utilities.GetVersionInt(corridorState)

                If nVersion < 2012 Then
                    If vUseSuperelevationSlope = 1 Then
                        If vSide = Utilities.Left Then
                            vDefaultShoulderSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                        Else
                            vDefaultShoulderSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                        End If
                    ElseIf vUseSuperelevationSlope = 2 Then
                        If vSide = Utilities.Left Then
                            vDefaultShoulderSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                        Else
                            vDefaultShoulderSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                        End If
                    End If
                Else
                    ' 0 - No; 1 - Left Inside Shoulder; 2 - Left Outside Shoulder; 3 - Right Inside Shoulder; 4 - Right Outside Shoulder
                    If vUseSuperelevationSlope <> 0 Then
                        Select Case vUseSuperelevationSlope
                            Case 1
                                vDefaultShoulderSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                            Case 2
                                vDefaultShoulderSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                            Case 3
                                vDefaultShoulderSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                            Case 4
                                vDefaultShoulderSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                        End Select
                    End If
                End If
            Catch
            End Try

            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vDefaultShoulderSlope = -vDefaultShoulderSlope
            End If

            '*********************************************************
            'On Error Resume Next
            Dim oTargetVA As SlopeElevationTarget

            Try
                oTargetVA = oParamsElevationTarget.Value("EdgeOfShoulderProfile")
            Catch
                oTargetVA = Nothing
            End Try


            Dim dShoulderEdgeElevation As Double
            If Not oTargetVA Is Nothing Then
                'Err.Clear()

                Try
                    dShoulderEdgeElevation = oTargetVA.GetElevation(oCurrentAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    vDefaultShoulderSlope = (dShoulderEdgeElevation - oOrigin.Elevation) / vShoulderWidth
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Edge Of Shoulder Profile", "RetainWallTieToDitch")
                End Try
            End If
            '*********************************************************
            'On Error GoTo ErrorHandler

            ' Get surface we'll be intersecting with
            Dim oTargetDTM As Autodesk.Civil.DatabaseServices.Surface = Nothing
            Dim oTargetDTMId As ObjectId
            Try
                oTargetDTMId = oParamsSurface.Value("TieInSurface")
                oTargetDTM = tm.GetObject(oTargetDTMId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "TieInSurface", "RetainWallTieToDitch")
                Exit Sub
            End Try

            ' Get logical alignment
            Dim oTargetHA As WidthOffsetTarget = Nothing
            Try
                oTargetHA = oParamsOffsetTarget.Value("DitchOffsetAlignment")
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "DitchOffsetAlignment", "RetainWallTieToDitch")
            End Try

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

                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "DitchOffsetAlignment", "RetainWallTieToDitch")
                    Exit Sub
                End If
            Else
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "DitchOffsetAlignment", "RetainWallTieToDitch")
            End If

            Dim dEast As Double
            Dim dNorth As Double
            oCurrentAlignment.PointLocation(oOrigin.Station, dTempOffset, dEast, dNorth)

            dOutMostElevationOnSurface = oTargetDTM.FindElevationAtXY(dEast, dNorth)

            Dim dTiePointElevationOnSurface As Double
            oCurrentAlignment.PointLocation(oOrigin.Station, dTempOffset - dFlip * vToeWidth, dEast, dNorth)
            dTiePointElevationOnSurface = oTargetDTM.FindElevationAtXY(dEast, dNorth)

            dFillSlopeWidth = Abs(dTempOffset - oOrigin.Offset) - vToeWidth - vWalkWidth - vWallTopWidth - vShoulderWidth
            If dFillSlopeWidth - 0.001 < 0.0# Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "DitchOffsetAlignment", "RetainWallTieToDitch")
            End If

            Dim dHingePointElevation As Double
            dHingePointElevation = dTiePointElevationOnSurface + Abs(dFillSlopeWidth * vFillSlope) + Abs(vWalkWidth * vWalkSlope)
            If dHingePointElevation + 0.001 < oOrigin.Elevation + vShoulderWidth * vDefaultShoulderSlope Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "TieInSurface", "RetainWallTieToDitch")
            End If

            dWallHeight = oOrigin.Elevation + vShoulderWidth * vDefaultShoulderSlope - dHingePointElevation + vFootingCover

            If dWallHeight - 0.001 < 0.0# Then
                Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "DitchOffsetAlignment", "RetainWallTieToDitch")
            End If
        Else
            'in layout mode
            If Utilities.IsProjectUnitsFeet Then
                dWallHeight = 1200.0# / 1000.0# * 3.2808 + vFootingCover
            Else
                dWallHeight = 1200.0# / 1000.0# + vFootingCover
            End If
            dFillSlopeWidth = vWalkWidth

            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vDefaultShoulderSlope = -vDefaultShoulderSlope
            End If
        End If

        'Get the Geometry value of the retainWall according with the calibrated table
        If Utilities.IsProjectUnitsFeet Then
            dWallHeight = dWallHeight / 3.2808 * 1000.0#
        Else
            dWallHeight = dWallHeight * 1000.0#
        End If

        '*********************************************************
        'On Error Resume Next
        If dWallHeight < 1200 Then
            Try
                Utilities.RecordWarning(corridorState, CorridorError.ValueTooSmall, "Wall Height", "RetainWallTieToDitch")
            Catch
            End Try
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

        ' Calculate the shoulder
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        dHorzArray(20) = 0.0#
        dVertArray(20) = dVertArray(1) - vPave1Depth
        dHorzArray(22) = 0.0#
        dVertArray(22) = dVertArray(20) - vPave2Depth
        dHorzArray(24) = 0.0#
        dVertArray(24) = dVertArray(22) - vBaseDepth
        dHorzArray(26) = 0.0#
        dVertArray(26) = dVertArray(24) - vSubBaseDepth

        dHorzArray(19) = dFlip * vShoulderWidth - dFlip * 0.001
        dVertArray(19) = -vShoulderWidth * vDefaultShoulderSlope
        dHorzArray(21) = dHorzArray(19)
        dVertArray(21) = dVertArray(19) - vPave1Depth
        dHorzArray(23) = dHorzArray(19)
        dVertArray(23) = dVertArray(21) - vPave2Depth
        dHorzArray(25) = dHorzArray(19)
        dVertArray(25) = dVertArray(23) - vBaseDepth
        dHorzArray(27) = dHorzArray(19)
        dVertArray(27) = dVertArray(25) - vSubBaseDepth

        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        oPoint19 = corridorPoints.Add(dHorzArray(19), dVertArray(19), "")
        oPoint24 = corridorPoints.Add(dHorzArray(24), dVertArray(24), "")
        oPoint25 = corridorPoints.Add(dHorzArray(25), dVertArray(25), "")
        oPoint26 = corridorPoints.Add(dHorzArray(26), dVertArray(26), "")
        oPoint27 = corridorPoints.Add(dHorzArray(27), dVertArray(27), "")

        If vPave1Depth > 0.0# Then
            oPoint20 = corridorPoints.Add(dHorzArray(20), dVertArray(20), "")
            oPoint21 = corridorPoints.Add(dHorzArray(21), dVertArray(21), "")
        End If
        If vPave2Depth > 0.0# Then
            oPoint22 = corridorPoints.Add(dHorzArray(22), dVertArray(22), "")
            oPoint23 = corridorPoints.Add(dHorzArray(23), dVertArray(23), "")
        End If

        If vPave1Depth - 0.001 > 0.0# And vPave2Depth - 0.001 > 0.0# Then
            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint19
            oShape3LinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'Top code
            oShape3LinkArray(0).Codes.TryAdd(Codes.Pave.Code)
            oLinkPointArray(0) = oPoint19
            oLinkPointArray(1) = oPoint21
            oShape3LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint21
            oLinkPointArray(1) = oPoint20
            oShape3LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Pave1.Code) 'Pave1 code
            oLinkPointArray(0) = oPoint20
            oLinkPointArray(1) = oPoint1
            oShape3LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape3LinkArray, Codes.Pave1.Code)

            oShape4LinkArray(0) = oShape3LinkArray(2)
            oLinkPointArray(0) = oPoint20
            oLinkPointArray(1) = oPoint22
            oShape4LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint22
            oLinkPointArray(1) = oPoint23
            oShape4LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Pave2.Code) 'Pave2 code
            oLinkPointArray(0) = oPoint23
            oLinkPointArray(1) = oPoint21
            oShape4LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape4LinkArray, Codes.Pave2.Code)

            oShape5LinkArray(0) = oShape4LinkArray(2)
            oLinkPointArray(0) = oPoint23
            oLinkPointArray(1) = oPoint25
            oShape5LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint25
            oLinkPointArray(1) = oPoint24
            oShape5LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Base.Code) 'base code
            oLinkPointArray(0) = oPoint24
            oLinkPointArray(1) = oPoint22
            oShape5LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape5LinkArray, Codes.Base.Code)

            oShape6LinkArray(0) = oShape5LinkArray(2)
            oLinkPointArray(0) = oPoint24
            oLinkPointArray(1) = oPoint26
            oShape6LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint26
            oLinkPointArray(1) = oPoint27
            oShape6LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.SubBase.Code) 'subBase code
            oShape6LinkArray(2).Codes.TryAdd(Codes.Datum.Code) 'datum code
            oLinkPointArray(0) = oPoint27
            oLinkPointArray(1) = oPoint25
            oShape6LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape6LinkArray, Codes.SubBase.Code)
        ElseIf vPave1Depth - 0.001 > 0.0# And vPave2Depth - 0.001 < 0.0# Then
            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint19
            oShape3LinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'Top code
            oShape3LinkArray(0).Codes.TryAdd(Codes.Pave.Code)
            oLinkPointArray(0) = oPoint19
            oLinkPointArray(1) = oPoint21
            oShape3LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint21
            oLinkPointArray(1) = oPoint20
            oShape3LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Pave1.Code) 'Pave1 code
            oLinkPointArray(0) = oPoint20
            oLinkPointArray(1) = oPoint1
            oShape3LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape3LinkArray, Codes.Pave1.Code)

            oShape5LinkArray(0) = oShape3LinkArray(2)
            oLinkPointArray(0) = oPoint20
            oLinkPointArray(1) = oPoint24
            oShape5LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint24
            oLinkPointArray(1) = oPoint25
            oShape5LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Base.Code) 'base code
            oLinkPointArray(0) = oPoint25
            oLinkPointArray(1) = oPoint21
            oShape5LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape5LinkArray, Codes.Base.Code)

            oShape6LinkArray(0) = oShape5LinkArray(2)
            oLinkPointArray(0) = oPoint25
            oLinkPointArray(1) = oPoint27
            oShape6LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint27
            oLinkPointArray(1) = oPoint26
            oShape6LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.SubBase.Code) 'subBase code
            oShape6LinkArray(2).Codes.TryAdd(Codes.Datum.Code) 'datum code
            oLinkPointArray(0) = oPoint26
            oLinkPointArray(1) = oPoint24
            oShape6LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape6LinkArray, Codes.SubBase.Code)

        ElseIf vPave1Depth - 0.001 < 0.0# And vPave2Depth - 0.001 > 0.0# Then
            oLinkPointArray(0) = oPoint19
            oLinkPointArray(1) = oPoint1
            oShape4LinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'Top code
            oShape4LinkArray(0).Codes.TryAdd(Codes.Pave.Code)
            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint22
            oShape4LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint22
            oLinkPointArray(1) = oPoint23
            oShape4LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Pave2.Code) 'Pave2 code
            oLinkPointArray(0) = oPoint23
            oLinkPointArray(1) = oPoint19
            oShape4LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape4LinkArray, Codes.Pave2.Code)

            oShape5LinkArray(0) = oShape4LinkArray(2)
            oLinkPointArray(0) = oPoint23
            oLinkPointArray(1) = oPoint25
            oShape5LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint25
            oLinkPointArray(1) = oPoint24
            oShape5LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Base.Code) 'base code
            oLinkPointArray(0) = oPoint24
            oLinkPointArray(1) = oPoint22
            oShape5LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape5LinkArray, Codes.Base.Code)

            oShape6LinkArray(0) = oShape5LinkArray(2)
            oLinkPointArray(0) = oPoint24
            oLinkPointArray(1) = oPoint26
            oShape6LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint26
            oLinkPointArray(1) = oPoint27
            oShape6LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.SubBase.Code) 'subBase code
            oShape6LinkArray(2).Codes.TryAdd(Codes.Datum.Code) 'datum code
            oLinkPointArray(0) = oPoint27
            oLinkPointArray(1) = oPoint25
            oShape6LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape6LinkArray, Codes.SubBase.Code)
        Else
            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint19
            oShape5LinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'Top code
            oShape5LinkArray(0).Codes.TryAdd(Codes.Pave.Code)
            oLinkPointArray(0) = oPoint19
            oLinkPointArray(1) = oPoint25
            oShape5LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint25
            oLinkPointArray(1) = oPoint24
            oShape5LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Base.Code) 'base code
            oLinkPointArray(0) = oPoint24
            oLinkPointArray(1) = oPoint22
            oShape5LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape5LinkArray, Codes.Base.Code)

            oShape6LinkArray(0) = oShape5LinkArray(2)
            oLinkPointArray(0) = oPoint24
            oLinkPointArray(1) = oPoint26
            oShape6LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint26
            oLinkPointArray(1) = oPoint27
            oShape6LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.SubBase.Code) 'subBase code
            oShape6LinkArray(2).Codes.TryAdd(Codes.Datum.Code) 'datum code
            oLinkPointArray(0) = oPoint27
            oLinkPointArray(1) = oPoint25
            oShape6LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            corridorShapes.Add(oShape6LinkArray, Codes.SubBase.Code)
        End If

        'calculate the barrier
        Dim dScale As Double
        If Utilities.IsProjectUnitsFeet Then
            dScale = 3.2808 / 1000.0#
        Else
            dScale = 1.0# / 1000.0#
        End If

        If vUseBarrier = Utilities.ITrue Then
            dHorzArray(28) = dHorzArray(19) + dFlip * 0.001
            dVertArray(28) = dVertArray(19)

            dHorzArray(29) = dHorzArray(28)
            dVertArray(29) = dVertArray(28) + (810.0# - 480.0# - 225.0#) * dScale
            dHorzArray(30) = dHorzArray(29) + dFlip * (535.0# - 355.0#) * dScale
            dVertArray(30) = dVertArray(29) + 225.0# * dScale
            dHorzArray(31) = dHorzArray(30)
            dVertArray(31) = dVertArray(30) + 480.0# * dScale
            dHorzArray(32) = dHorzArray(31) + dFlip * 355.0# * dScale
            dVertArray(32) = dVertArray(31)
            dHorzArray(33) = dHorzArray(32)
            dVertArray(33) = dVertArray(32) - 355.0# * dScale
            dHorzArray(34) = dHorzArray(33) - dFlip * 152.0# * dScale
            dVertArray(34) = dVertArray(33)
            dHorzArray(35) = dHorzArray(34)
            dVertArray(35) = dVertArray(34) - (810.0# - 355.0#) * dScale

            oPoint28 = corridorPoints.Add(dHorzArray(28), dVertArray(28), "")
            oPoint29 = corridorPoints.Add(dHorzArray(29), dVertArray(29), "")
            oPoint30 = corridorPoints.Add(dHorzArray(30), dVertArray(30), "")
            oPoint31 = corridorPoints.Add(dHorzArray(31), dVertArray(31), "")
            oPoint32 = corridorPoints.Add(dHorzArray(32), dVertArray(32), "")
            oPoint33 = corridorPoints.Add(dHorzArray(33), dVertArray(33), "")
            oPoint34 = corridorPoints.Add(dHorzArray(34), dVertArray(34), "")
            oPoint35 = corridorPoints.Add(dHorzArray(35), dVertArray(35), "")

            oLinkPointArray(0) = oPoint28
            oLinkPointArray(1) = oPoint29
            oShape2LinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint29
            oLinkPointArray(1) = oPoint30
            oShape2LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint30
            oLinkPointArray(1) = oPoint31
            oShape2LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint31
            oLinkPointArray(1) = oPoint32
            oShape2LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint32
            oLinkPointArray(1) = oPoint33
            oShape2LinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint33
            oLinkPointArray(1) = oPoint34
            oShape2LinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint34
            oLinkPointArray(1) = oPoint35
            oShape2LinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPoint35
            oLinkPointArray(1) = oPoint28
            oShape2LinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")

            corridorShapes.Add(oShape2LinkArray, Codes.Barrier.Code)
        End If

        'calculate the retain wall
        dHorzArray(15) = dHorzArray(19)
        dVertArray(15) = dVertArray(19)
        dHorzArray(18) = dHorzArray(15) + dFlip * vWallTopWidth
        dVertArray(18) = dVertArray(15)
        dHorzArray(14) = dHorzArray(18)
        dVertArray(14) = dVertArray(18) - (dWallHeight - vFootingCover)
        dHorzArray(4) = dHorzArray(14)
        dVertArray(4) = dVertArray(14) - vFootingCover
        dHorzArray(5) = dHorzArray(4) + dFlip * dV
        dVertArray(5) = dVertArray(4)
        dHorzArray(6) = dHorzArray(5)
        dVertArray(6) = dVertArray(5) - dD

        dHorzArray(16) = dHorzArray(15)
        dVertArray(16) = dVertArray(15) - 350.0# * dScale
        dHorzArray(17) = dHorzArray(16) + dFlip * 150.0# * dScale
        dVertArray(17) = dVertArray(16) - 150.0# * dScale
        dHorzArray(13) = dHorzArray(17) - dFlip * (dWallHeight - (350.0# + 150.0#) * dScale) / dS
        dVertArray(13) = dVertArray(17) - (dWallHeight - (350.0# + 150.0#) * dScale)
        dHorzArray(12) = dHorzArray(5) - dFlip * dW
        dVertArray(12) = dVertArray(5)
        dHorzArray(11) = dHorzArray(12)
        dVertArray(11) = dVertArray(12) - dD
        dHorzArray(10) = dHorzArray(11) + dFlip * (dOffset - dK * 2.0# / 2.0#)
        dVertArray(10) = dVertArray(11)
        dHorzArray(9) = dHorzArray(10)
        dVertArray(9) = dVertArray(10) - dK
        dHorzArray(8) = dHorzArray(9) + dFlip * dK * 2.0#
        dVertArray(8) = dVertArray(9)
        dHorzArray(7) = dHorzArray(8)
        dVertArray(7) = dVertArray(8) + dK

        oPoint15 = corridorPoints.Add(dHorzArray(15), dVertArray(15), "")
        oPoint18 = corridorPoints.Add(dHorzArray(18), dVertArray(18), "")
        oPoint14 = corridorPoints.Add(dHorzArray(14), dVertArray(14), Codes.RWHinge.Code) 'RW_Hinge code
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.RWOutside.Code) 'RW_Outside code
        oPoint6 = corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.RWallB1.Code) 'RWall_B1 code

        oPoint16 = corridorPoints.Add(dHorzArray(16), dVertArray(16), "")
        oPoint17 = corridorPoints.Add(dHorzArray(17), dVertArray(17), "")
        oPoint13 = corridorPoints.Add(dHorzArray(13), dVertArray(13), "")
        oPoint12 = corridorPoints.Add(dHorzArray(12), dVertArray(12), Codes.RWInside.Code) 'RW_Inside code
        oPoint11 = corridorPoints.Add(dHorzArray(11), dVertArray(11), Codes.RWallB4.Code) 'RWall_B1 code

        oLinkPointArray(0) = oPoint15
        oLinkPointArray(1) = oPoint18
        oShape1LinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oShape1LinkArray(0).Codes.TryAdd(Codes.Wall.Code)

        oLinkPointArray(0) = oPoint18
        oLinkPointArray(1) = oPoint14
        oShape1LinkArray(1) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oShape1LinkArray(1).Codes.TryAdd(Codes.Wall.Code)

        oLinkPointArray(0) = oPoint14
        oLinkPointArray(1) = oPoint4
        oShape1LinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint5
        oShape1LinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint6
        oShape1LinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")

        Dim iCurrentIndex As Integer
        iCurrentIndex = 4
        If vKey = Utilities.ITrue Then
            oPoint7 = corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.RWallB2.Code)
            oPoint8 = corridorPoints.Add(dHorzArray(8), dVertArray(8), Codes.RWallK1.Code)
            oPoint9 = corridorPoints.Add(dHorzArray(9), dVertArray(9), Codes.RWallK2.Code)
            oPoint10 = corridorPoints.Add(dHorzArray(10), dVertArray(10), Codes.RWallB3.Code)

            oLinkPointArray(0) = oPoint6
            oLinkPointArray(1) = oPoint7
            oShape1LinkArray(5) = oCorridorLinks.Add(oLinkPointArray, Codes.FootingBottom.Code)

            oLinkPointArray(0) = oPoint7
            oLinkPointArray(1) = oPoint8
            oShape1LinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPoint8
            oLinkPointArray(1) = oPoint9
            oShape1LinkArray(7) = oCorridorLinks.Add(oLinkPointArray, Codes.FootingBottom.Code)

            oLinkPointArray(0) = oPoint9
            oLinkPointArray(1) = oPoint10
            oShape1LinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPoint10
            oLinkPointArray(1) = oPoint11
            oShape1LinkArray(9) = oCorridorLinks.Add(oLinkPointArray, Codes.FootingBottom.Code)

            iCurrentIndex = 9
        Else
            oLinkPointArray(0) = oPoint6
            oLinkPointArray(1) = oPoint11
            oShape1LinkArray(5) = oCorridorLinks.Add(oLinkPointArray, Codes.FootingBottom.Code)

            iCurrentIndex = 5
        End If

        oLinkPointArray(0) = oPoint11
        oLinkPointArray(1) = oPoint12
        oShape1LinkArray(iCurrentIndex + 1) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint12
        oLinkPointArray(1) = oPoint13
        oShape1LinkArray(iCurrentIndex + 2) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint13
        oLinkPointArray(1) = oPoint17
        oShape1LinkArray(iCurrentIndex + 3) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint17
        oLinkPointArray(1) = oPoint16
        oShape1LinkArray(iCurrentIndex + 4) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint16
        oLinkPointArray(1) = oPoint15
        oShape1LinkArray(iCurrentIndex + 5) = oCorridorLinks.Add(oLinkPointArray, "")

        corridorShapes.Add(oShape1LinkArray, Codes.RWall.Code)

        'cal walk and ditch
        dHorzArray(3) = dHorzArray(14) + dFlip * vWalkWidth
        dVertArray(3) = dVertArray(14) - Abs(vWalkWidth * vWalkSlope)
        dHorzArray(2) = dHorzArray(3) + dFlip * dFillSlopeWidth
        dVertArray(2) = dVertArray(3) - Abs(dFillSlopeWidth * vFillSlope)
        dHorzArray(36) = dHorzArray(2) + dFlip * vToeWidth

        If corridorState.Mode <> CorridorMode.Layout Then
            dVertArray(36) = dOutMostElevationOnSurface - oOrigin.Elevation
        Else
            dVertArray(36) = dVertArray(2)
        End If

        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.WalkEdge.Code)
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.Daylight.Code)
        corridorPoints.Add(dHorzArray(36), dVertArray(36), "")

        oLinkPointArray(0) = oPoint14
        oLinkPointArray(1) = oPoint3
        oCorridorLinks.Add(oLinkPointArray, "")
        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint2
        oCorridorLinks.Add(oLinkPointArray, "")

        'to indicate that this SA is using SE but doesn't support AOR calculation
        Utilities.SetSEAORUnsupportedTag(corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("Side", vSide)
        oParamsDouble.Add("ShoulderWidth", vShoulderWidth)
        oParamsLong.Add("UseSuperelevationSlope", vUseSuperelevationSlope)
        oParamsDouble.Add("DefaultShoulderSlope", dOriginalDefaultShoulderSlope) ' Not "vDefaultShoulderSlope"
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubBaseDepth", vSubBaseDepth)
        oParamsDouble.Add("WallTopWidth", vWallTopWidth)
        oParamsDouble.Add("FootingCover", vFootingCover)
        oParamsLong.Add("Key", vKey)
        oParamsLong.Add("UseBarrier", vUseBarrier)
        oParamsDouble.Add("WalkWidth", vWalkWidth)
        oParamsDouble.Add("WalkSlope", vWalkSlope)
        oParamsDouble.Add("FillSlope", vFillSlope)
        oParamsDouble.Add("ToeWidth", vToeWidth)

    End Sub

End Class
