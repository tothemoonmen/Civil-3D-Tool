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


Public Class LinkSlopeToSurface
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LinkSlopeToSurface
    '
    '   Description: The LinkSlopeToSurface subassembly is a general purpose utility to extend  a link
    '                from the attachment point at a given slope to the closest intersection with a target surface.
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '                TargetDTM         Surface  no         none             Name of the surface the link is tying to.
    '
    '    Parameters: Name              Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Side              long     no         g_iRight         Indicates which side the subassembly is inserted towards.
    '                UseSuperelevationSlope  lone no       None(4)          Specifies to use superelevation slope for the link.
    '                Slope             double   no         0                % slope of the link.  Negative slopes go downward in the direction inserted.
    '                AddLinkIn         long     no         2(cut and fill)  Specifies to add link in cut or fill or both cut/fill conditions.Selection list:(a) Cut Only (b) Fill Only (c) Cut and Fill
    '                PointCodes        string   yes        P2               A list of surface codes to be assigned to the outside edge of the link.
    '                SurfaceCodes      string   yes        Top, Datum       A list of surface codes to be assigned to the link.
    '                OmitLink          long     yes        g_iFalse         Select whether to omit daylight link
    '
    Private Const SideDefault = Utilities.Right
    Private Const SlopeTypeDef = Utilities.ITrue
    Private Const SlopeDefault = 0
    Private Const PointCodesDefault = "P2"
    Private Const SurfaceCodesDefault = "Top,Datum"
    Private Const OmitLink = Utilities.IFalse
    Private Const UseSuperelevationSlopeDef = 0
    Private Const AddLinkInDef = 2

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

        oParamLong = oParamsLong.Add("TargetDTM", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "3890"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler ''

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString


        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("Slope", SlopeDefault)
        oParamsString.Add("PointCodes", PointCodesDefault)
        oParamsString.Add("SurfaceCodes", SurfaceCodesDefault)
        oParamsLong.Add("OmitLink", OmitLink)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDef)
        oParamsLong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsLong.Add("AddLinkIn", AddLinkInDef)
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Begin Offset", 0)
        oParam.DisplayName = "3880"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Begin Elevation", 0)
        oParam.DisplayName = "3881"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("End Offset", 0)
        oParam.DisplayName = "3882"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("End Elevation", 0)
        oParam.DisplayName = "3883"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Link Slope", 0)
        oParam.DisplayName = "12381"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the SideSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString


        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface


        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        'On Error GoTo ErrorHandler


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '---------------------------------------------------------
        ' linkslope dimensions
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

        Dim vAddLinkIn As Long
        Try
            vAddLinkIn = oParamsLong.Value("AddLinkIn")
        Catch
            vAddLinkIn = AddLinkInDef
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

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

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
                        Case 1
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                        Case 2
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                        Case 3
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                    End Select
                Else
                    Select Case vUseSuperelevationSlope
                        Case 0
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                        Case 1
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                        Case 2
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                        Case 3
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                    End Select
                End If
            Catch
            End Try
        ElseIf nVersion >= 2012 And corridorState.Mode <> CorridorMode.Layout And vUseSuperelevationSlope <> 0 Then
            Try
                oCurrentAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

                ' 0 - No; 1 - Left Inside Lane; 2 - Left Outside Lane; 3 - Right Inside Lane; 4 - Right Outside Lane; 5 - Left Inside Shoulder; 6 - Left Outside Shoulder; 7 - Right Inside Shoulder; 8 - Right Outside Shoulder
                Select Case vUseSuperelevationSlope
                    Case 1
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                    Case 2
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                    Case 3
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                    Case 4
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                    Case 5
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                    Case 6
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                    Case 7
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                    Case 8
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                End Select
            Catch
            End Try
        End If

        If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            vSlope = -vSlope
        End If

        'From Gastein, vSlope will be positive and it's direction is determined by AddLinkIn
        If nVersion >= 2009 And corridorState.Mode <> CorridorMode.Layout Then
            vSlope = Abs(vSlope)
        End If

        '---------------------------------------------------------

        Dim sRuntimePointCodeArray() As String, sRuntimeSurfaceCodeArray() As String, n As Integer
        sRuntimePointCodeArray = Split(vPointCodes, ",")
        sRuntimeSurfaceCodeArray = Split(vSurfaceCodes, ",")


        Dim oPointArray(1) As Point

        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' In layout mode, , the link is displayed at the given slope outward for a horizontal distance
            ' of 3 meters or 10 feet, terminating in an arrowhead pointing outward.

            '---------------------------------------------------------
            ' Create the linkslope points
            Dim dHorzArray(0 To 2) As Double
            Dim dVertArray(0 To 2) As Double

            dHorzArray(1) = 0.0#
            dVertArray(1) = 0.0#
            Dim oPoint1 As Point
            oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")

            If Utilities.IsProjectUnitsFeet() = True Then
                dHorzArray(2) = (dHorzArray(1) + 10.0# * Cos(Atan(vSlope))) * dFlip
                dVertArray(2) = dVertArray(1) + 10.0# * Sin(Atan(vSlope))
            Else
                dHorzArray(2) = (dHorzArray(1) + 3.0# * Cos(Atan(vSlope))) * dFlip
                dVertArray(2) = dVertArray(1) + 3.0# * Sin(Atan(vSlope))
            End If

            Dim oPoint2 As Point
            oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")

            '---------------------------------------------------------
            ' Create the linkslope link

            Dim oLink As Link
            oLink = Nothing

            If vOmitLink = Utilities.IFalse Then
                ' False to add the link, the start point, and the end point.
                oPointArray(0) = oPoint1
                oPointArray(1) = oPoint2
                ' The daylight link is terminated with an arrowhead pointing outwards.
                oLink = oCorridorLinks.Add(oPointArray, "", CorridorLinkDisplay.NormalWithArrowhead)
            End If

            For n = 0 To UBound(sRuntimePointCodeArray)
                oPoint2.Codes.TryAdd(sRuntimePointCodeArray(n))
            Next

            If vOmitLink = Utilities.IFalse Then
                ' False to add the link, the start point, and the end point.
                For n = 0 To UBound(sRuntimeSurfaceCodeArray)
                    Try
                        oLink.Codes.TryAdd(sRuntimeSurfaceCodeArray(n))
                    Catch
                    End Try
                Next
            End If
            Dim vOutputSlope As Double
            vOutputSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / Abs(oPointArray(1).Offset - oPointArray(0).Offset)
            Dim oParam As IParam
            Try
                oParam = oParamsDouble.Add("Link Slope", vOutputSlope)
                oParam.DisplayName = "12381"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try
            '
            '        Set oParam = oParamsDouble.Add("Begin Offset", dHorzArray(1))
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput
            '
            '        Set oParam = oParamsDouble.Add("Begin Elevation", dVertArray(1))
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput
            '
            '        Set oParam = oParamsDouble.Add("End Offset", dHorzArray(2))
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput
            '
            '        Set oParam = oParamsDouble.Add("End Elevation", dVertArray(2))
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput

            Exit Sub
        End If

        '---------------------------------------------------------
        ' Get surface we'll be intersecting with
        Dim oTargetDTMId As ObjectId
        Try
            oTargetDTMId = oParamsSurface.Value("TargetDTM")
        Catch
            Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Logical Name: 'TargetDTM'", "LinkSlopeToSurface")
            Exit Sub
        End Try

        Dim oLink1 As Link
        oLink1 = Nothing

        '***************************************************
        'On Error Resume Next

        ' get intersection point
        Dim oIntersectionPointWithSurface As IPoint
        Dim isCut As Boolean
        isCut = True
        Try
            If nVersion >= 2009 Then
                If vAddLinkIn = 0 Then
                    'cut only
                    oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), vSlope)
                ElseIf vAddLinkIn = 1 Then
                    'fill only
                    oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), -vSlope)
                    isCut = False
                Else
                    'cut and fill
                    Try
                        oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), vSlope)
                    Catch
                        oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), -vSlope)
                        isCut = False
                    End Try
                End If
            Else
                oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetDTMId, oAlignmentId, oOrigin, Not (vSide = Utilities.Left), vSlope)
            End If
        Catch
            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "", "LinkSlopeToSurface")
            Exit Sub
        End Try

        '---------------------------------------------------------
        'On Error GoTo ErrorHandler

        'Debug.Print ObjPtr(oIntersectionPointWithSurface)
        If Not oIntersectionPointWithSurface Is Nothing Then
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")

            oPointArray(1) = corridorPoints.Add(oIntersectionPointWithSurface.Offset - oOrigin.Offset, oIntersectionPointWithSurface.Elevation - oOrigin.Elevation, "")

            If vOmitLink = Utilities.IFalse Then
                ' False to add the link, the start point, and the end point.
                oLink1 = oCorridorLinks.Add(oPointArray, "")
            End If

            '---------------------------------------------------
            'On Error Resume Next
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

                If nVersion >= 2009 Then
                    If isCut Then
                        oLink1.Codes.TryAdd(Codes.DaylightCut.Code)
                    Else
                        oLink1.Codes.TryAdd(Codes.DaylightFill.Code)
                    End If
                End If
            End If

            Dim vOutputSlope As Double
            vOutputSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / Abs(oPointArray(1).Offset - oPointArray(0).Offset)

            '----------------------------------------------------
            Dim oParam As IParam
            Try
                oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
                oParam.DisplayName = "3880"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
                oParam.DisplayName = "3881"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Offset", oIntersectionPointWithSurface.Offset)
                oParam.DisplayName = "3882"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Elevation", oIntersectionPointWithSurface.Elevation)
                oParam.DisplayName = "3883"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("Link Slope", vOutputSlope)
                oParam.DisplayName = "12381"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

        End If

        'to indicate that this SA is using SE but doesn't support AOR calculation
        Utilities.SetSEAORUnsupportedTag(corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsString.Add("PointCodes", vPointCodes)
        oParamsString.Add("SurfaceCodes", vSurfaceCodes)
        oParamsLong.Add("OmitLink", vOmitLink)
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
                vSlope = vSlope * 100.0#
            Else
                vSlope = 1.0# / vSlope
            End If
        Else
            'need not change
        End If
        oParamsDouble.Add("Slope", vSlope)

    End Sub
End Class
