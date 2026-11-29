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


Public Class LinkWidthAndSlope
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LinkWidthAndSlope
    '
    '   Description: The LinkWidthAndPSlope subassembly is a general purpose utility
    '                to add a surface link by specifying its width and slope.
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '                TargetDTM         Surface  no         none             Name of the surface the link is tying to.
    '
    '    Parameters: Name              Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Side              long     no         g_iRight         Indicates which side the subassembly is inserted towards.
    '                Width             double   no         10               Width of the lane from the offset of the inside edge to the offset of the outside edge
    '                SlopeType         long     no         g_iFalse         True if the slope value is a % slope.False if the slope value is a ratio (x : 1) slope.
    '                UseSuperelevationSlope  lone no       None(4)          Specifies to use superelevation slope for the link.
    '                Slope             double   no         0                % slope of the link.  Negative slopes go downward in the direction inserted.
    '                PointCodes        string   yes        P2               A list of surface codes to be assigned to the outside edge of the link.
    '                SurfaceCodes      string   yes        Top, Datum       A list of surface codes to be assigned to the link.
    '                OmitLink          long     yes        g_iFalse         Select whether to omit daylight link
    '

    Private Const SideDefault = Utilities.Right
    Private Const WidthDefault = 0
    Private Const SlopeTypeDefault = Utilities.ITrue
    Private Const SlopeTypeDef = Utilities.ITrue
    Private Const SlopeDefault = 0
    Private Const PointCodesDefault = "P2"
    Private Const SurfaceCodesDefault = "Top,Datum"
    Private Const OmitLink = Utilities.IFalse
    Private Const UseSuperelevationSlopeDef = 0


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

        oParamLong = oParamsLong.Add("TargetHA", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "4190"

        oParamLong = oParamsLong.Add("TargetVA", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "4191"
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' On Error GoTo ErrorHandler ''

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString


        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("Width", WidthDefault)
        oParamsDouble.Add("Slope", SlopeDefault)
        oParamsString.Add("PointCodes", PointCodesDefault)
        oParamsString.Add("SurfaceCodes", SurfaceCodesDefault)
        oParamsLong.Add("OmitLink", OmitLink)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDef)
        oParamsLong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ' On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Begin Offset", 0)
        oParam.DisplayName = "4180"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Begin Elevation", 0)
        oParam.DisplayName = "4181"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("End Offset", 0)
        oParam.DisplayName = "4182"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("End Elevation", 0)
        oParam.DisplayName = "4183"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Link Slope", 0)
        oParam.DisplayName = "12381"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the SideSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '***************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString


        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*******************************************************
        ' On Error Resume Next

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        ' SideSlope dimensions

        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try


        Dim vSlope As Double
        Try
            vSlope = oParamsDouble.Value("Slope")
        Catch
            vSlope = SlopeDefault
        End Try


        Dim vPointCodes As String
        Try
            vPointCodes = oParamsString.Value("PointCodes")
        Catch
            vPointCodes = PointCodesDefault
        End Try


        Dim vSurfaceCodes As String
        Try
            vSurfaceCodes = oParamsString.Value("SurfaceCodes")
        Catch
            vSurfaceCodes = SurfaceCodesDefault
        End Try


        Dim vOmitLink As Long
        Try
            vOmitLink = oParamsLong.Value("OmitLink")
        Catch
            vOmitLink = OmitLink
        End Try

        Dim vUseSuperelevationSlope As Long
        Try
            vUseSuperelevationSlope = oParamsLong.Value("UseSuperelevationSlope")
        Catch
            vUseSuperelevationSlope = UseSuperelevationSlopeDef
        End Try

        Dim vSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vSlopeDirection = oParamsLong.Value("SlopeDirection")
        Catch
            vSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try


        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion = "" Or sVersion = Utilities.R2005 Or sVersion = Utilities.R2006 Then
            'R2005
            'get "slope type" parameter, and get the real slope value
            Dim vSlopeType As Long
            Try
                vSlopeType = oParamsLong.Value("SlopeType")
            Catch
                vSlopeType = SlopeTypeDef
            End Try


            If vSlopeType = Utilities.ITrue Then
                vSlope = vSlope / 100.0#
            Else
                vSlope = 1.0# / vSlope
            End If
        Else
            'need not change
        End If


        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oPointArray(1) As Point


        Dim oParam As IParam

        Dim sRuntimePointCodeArray() As String, sRuntimeSurfaceCodeArray() As String, n As Integer
        sRuntimePointCodeArray = Split(vPointCodes, ",")
        sRuntimeSurfaceCodeArray = Split(vSurfaceCodes, ",")

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)
        Dim oCurrentAlignment As Alignment = Nothing
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        If nVersion >= 2009 And nVersion < 2012 And corridorState.Mode <> CorridorMode.Layout And vUseSuperelevationSlope <> 4 Then
            Try
                oCurrentAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

                If (vSide = Utilities.Left) Then
                    Select Case vUseSuperelevationSlope
                        Case 0
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope
                        Case 1
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftInShoulderCrossSlope
                        Case 2
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                        Case 3
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                    End Select
                Else
                    Select Case vUseSuperelevationSlope
                        Case 0
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightOutShoulderCrossSlope
                        Case 1
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightInShoulderCrossSlope
                        Case 2
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                        Case 3
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                    End Select
                End If
                slopeForAOR = vSlope
                supportAOR = True
            Catch
            End Try
        ElseIf nVersion >= 2012 And corridorState.Mode <> CorridorMode.Layout And vUseSuperelevationSlope <> 0 Then
            Try
                oCurrentAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

                ' 0 - No; 1 - Left Inside Lane; 2 - Left Outside Lane; 3 - Right Inside Lane; 4 - Right Outside Lane; 5 - Left Inside Shoulder; 6 - Left Outside Shoulder; 7 - Right Inside Shoulder; 8 - Right Outside Shoulder
                Select Case vUseSuperelevationSlope
                    Case 1
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                    Case 2
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                    Case 3
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                    Case 4
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                    Case 5
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.LeftInShoulderCrossSlope
                    Case 6
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope
                    Case 7
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.RightInShoulderCrossSlope
                    Case 8
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.RightOutShoulderCrossSlope
                End Select
                slopeForAOR = vSlope
                supportAOR = True
            Catch
            End Try
        End If

        If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            vSlope = -vSlope
        End If

        '---------------------------------------------------------

        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' In layout mode the subassembly displays the link at the given width and slope.
            Dim oPoint1 As Point
            oPoint1 = corridorPoints.Add(0, 0, "")

            Dim oPoint2 As Point
            oPoint2 = corridorPoints.Add(vWidth * dFlip, vWidth * vSlope, "")

            '---------------------------------------------------------
            ' Create the linkslope link

            Dim oLink As Link = Nothing
            oPointArray(0) = oPoint1
            oPointArray(1) = oPoint2

            If vOmitLink = Utilities.IFalse Then
                ' False to add the link, the start point, and the end point.
                oLink = oCorridorLinks.Add(oPointArray, "")
            End If

            '        Set oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput
            '
            '        Set oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput
            '
            '        Set oParam = oParamsDouble.Add("End Offset", oPointArray(1).Offset)
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput
            '
            '        Set oParam = oParamsDouble.Add("End Elevation", oPointArray(1).Elevation)
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput


            For n = 0 To UBound(sRuntimePointCodeArray)
                Try
                    oPointArray(1).Codes.TryAdd(sRuntimePointCodeArray(n))
                Catch
                End Try
            Next

            If vOmitLink = Utilities.IFalse Then
                ' False to add the link, the start point, and the end point.
                For n = 0 To UBound(sRuntimeSurfaceCodeArray)
                    oLink.Codes.TryAdd(sRuntimeSurfaceCodeArray(n))
                Next
            End If

            Exit Sub
        End If

        Dim bNumericOffset As Boolean
        Dim bNumericElevation As Boolean
        bNumericOffset = True
        bNumericElevation = True

        '*********************************************************
        'On Error Resume Next
        '---------------------------------------------------------
        ' Get alignment we're currently working from
        'Dim oHA As IAeccAlignment

        Dim offsetTarget As WidthOffsetTarget 'width or offset target
        offsetTarget = Nothing
        Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
        elevationTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        'oVA = oParamsProfile.Value("TargetVA")
        'If Not oVA Is Nothing Then
        '    bNumericElevation = False
        'End If
        Try
            elevationTarget = oParamsElevationTarget.Value("TargetVA")
            bNumericElevation = False
            supportAOR = False
        Catch
        End Try

        '---------------------------------------------------------
        ' Get profile we're currently working from
        'oHA = oParamsAlignment.Value("TargetHA")
        'If Not oHA Is Nothing Then
        '    bNumericOffset = False
        'End If
        Try
            offsetTarget = oParamsOffsetTarget.Value("TargetHA")
            bNumericOffset = False
        Catch
        End Try

        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim oLink1 As Link = Nothing

        'If oOrigin.Station > 1150 Then Stop

        '---------------------------------------------------------
        ' try to compute the distance from the current station on the baseline
        ' (with zero-offset) to that on the TargetHA
        Dim dOffsetToTargetHA As Double
        Dim dOffsetElev As Double
        Dim dOffsetHoriz As Double

        If Not bNumericOffset Then

            If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, offsetTarget, Utilities.GetSide(vSide), dOffsetToTargetHA, dXOnTarget, dYOnTarget) Then
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA", "LinkWidthAndSlope")
                dOffsetHoriz = dFlip * vWidth
            Else
                dOffsetHoriz = dOffsetToTargetHA - oOrigin.Offset
            End If

        Else
            dOffsetHoriz = dFlip * vWidth
        End If

        If Not bNumericElevation Then

            '********************************************************
            'On Error Resume Next

            'Err.Clear()
            'oAlignment.DistanceToAlignment(corridorState.CurrentStation, objAlignmentParent, dOffsetToTargetHA, dStationingOnTargetHA)
            'If Err.Number <> 0 Then
            '    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetVA", "LinkWidthAndSlope")
            '    Err.Clear()
            '    dOffsetElev = Abs(dOffsetHoriz) * vSlope
            'Else
            '    dOffsetElev = oVA.ElevationAt(dStationingOnTargetHA) - oOrigin.Elevation
            'End If

            Try
                dOffsetElev = elevationTarget.GetElevation(oAlignmentId, corridorState.CurrentStation, Utilities.GetSide(vSide)) - oOrigin.Elevation
            Catch
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetVA", "LinkWidthAndSlope")
                dOffsetElev = Abs(dOffsetHoriz) * vSlope
            End Try

            '***********************************************************
            'On Error GoTo ErrorHandler
        Else
            dOffsetElev = Abs(dOffsetHoriz) * vSlope
        End If

        oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
        oPointArray(1) = corridorPoints.Add(dOffsetHoriz, dOffsetElev, "")

        Dim vOutputSlope As Double
        vOutputSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / Abs((oPointArray(1).Offset - oPointArray(0).Offset))
        '*********************************************************
        'On Error Resume Next
        Try
            oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
            oParam.DisplayName = "4180"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        Try
            oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
            oParam.DisplayName = "4181"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        Try
            oParam = oParamsDouble.Add("End Offset", oPointArray(1).Offset + oOrigin.Offset)
            oParam.DisplayName = "4182"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        Try
            oParam = oParamsDouble.Add("End Elevation", oPointArray(1).Elevation + oOrigin.Elevation)
            oParam.DisplayName = "4183"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        Try
            oParam = oParamsDouble.Add("Link Slope", vOutputSlope)
            oParam.DisplayName = "12381"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            Try
                oLink1 = oCorridorLinks.Add(oPointArray, "")
            Catch
            End Try

        End If

        '*********************************************************
        'On Error GoTo ErrorHandler
        For n = 0 To UBound(sRuntimePointCodeArray)
            Try
                oPointArray(1).Codes.TryAdd(sRuntimePointCodeArray(n))
            Catch
            End Try
        Next
        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            For n = 0 To UBound(sRuntimeSurfaceCodeArray)
                Try
                    oLink1.Codes.TryAdd(sRuntimeSurfaceCodeArray(n))
                Catch
                End Try
            Next
        End If

        'save AOR(Axis of Rotation) information to CorridorState
        If (supportAOR) Then

            Dim vReverseSE As Boolean = False
            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vReverseSE = True
            End If

            corridorState.SetAxisOfRotationInformation(False, slopeForAOR, slopeType, vReverseSE)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("Width", Math.Abs(oPointArray(1).Offset))
        If 0 = oPointArray(1).Offset Then
            oParamsDouble.Add("Slope", 0.0#)
        Else
            oParamsDouble.Add("Slope", oPointArray(1).Elevation / Math.Abs(oPointArray(1).Offset))
        End If

        oParamsString.Add("PointCodes", vPointCodes)
        oParamsString.Add("SurfaceCodes", vSurfaceCodes)
        oParamsLong.Add("OmitLink", vOmitLink)

    End Sub
End Class
