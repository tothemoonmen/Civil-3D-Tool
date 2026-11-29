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


Public Class LinkSlopeToElevation
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    ' Name: LinkSlopeToElevation
    '
    ' Description: The LinkSlopeToElevation subassembly is a general purpose utility to extend a link at a slope for a vertical deflection distance.
    '              A profile can be given for the vertical deflection when building a corridor model.
    '
    ' Logical Names: Name               Type       Optional   Default value    Description
    '                ----------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                Target Elevation   Alignment  yes        none             Used to override the fixed Offset and tie the end-of-link to an offset alignment.
    '
    ' Parameters: Name                 Type     Optional   Default Value    Description
    '             ------------------------------------------------------------------------------------------------------------
    '             Side                 long     no         g_iRight           Indicates which side the subassembly is inserted towards.
    '             UseSuperelevationSlope  lone  no       None(4)            Specifies to use superelevation slope for the link.
    '             Slope                double   no         0.0              % slope of the link.  Negative slopes go downward in the direction inserted.
    '             TargetElevation      double   yes        0.0              Vertical deflection between the beginning and end of the link.
    '             PointCodes           string   no         ""               A list of point codes assigned to points
    '             SurfaceCodes         string   no         "Top,Datum"      A list of surface codes to be assigned to the link. These can be overridden at runtime.
    '             OmitLink             long     yes        g_iFalse         Select whether to omit daylight link
    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDef = Utilities.Right
    Private Const SlopeTypeDef = Utilities.ITrue
    Private Const SlopeDef = 0.0#
    Private Const TargetElevationDef = 0.0#
    Private Const PointCodesDef = ""
    Private Const SurfaceCodesDef = "Top,Datum"
    Private Const OffsetDef = 10.0#
    Private Const OmitLinkDefault = Utilities.IFalse
    Private Const UseSuperelevationSlopeDef = 0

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

        oParamLong = oParamsLong.Add("Target Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "3790"
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDef)
        oParamsDouble.Add("Slope", SlopeDef)
        oParamsDouble.Add("TargetElevation", TargetElevationDef)
        oParamsString.Add("PointCodes", PointCodesDef)
        oParamsString.Add("SurfaceCodes", SurfaceCodesDef)
        oParamsLong.Add("OmitLink", OmitLinkDefault)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDef)
        oParamsLong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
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
        oParam.DisplayName = "3780"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If


        oParam = oParamsDouble.Add("Begin Elevation", 0)
        oParam.DisplayName = "3781"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If


        oParam = oParamsDouble.Add("End Offset", 0)
        oParam.DisplayName = "3782"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If


        oParam = oParamsDouble.Add("End Elevation", 0)
        oParam.DisplayName = "3783"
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
    ' Computes the LinkSlopeToElevation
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

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        '---------------------------------------------------------
        ' now fetch the parameters we're interested in

        'On Error Resume Next

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDef
        End Try

        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '---------------------------------------------------------
        ' SideSlope dimensions
        Dim vSlope As Double
        Try
            vSlope = oParamsDouble.Value("Slope")
        Catch
            vSlope = SlopeDef
        End Try

        vSlope = Abs(vSlope)    ' K. Stewart, 9/8/04

        Dim vTargetElevation As Double
        Try
            vTargetElevation = oParamsDouble.Value("TargetElevation")
        Catch
            vTargetElevation = TargetElevationDef
        End Try


        Dim vPointCodes As String
        Try
            vPointCodes = oParamsString.Value("PointCodes")
        Catch
            vPointCodes = PointCodesDef
        End Try


        Dim vSurfaceCodes As String
        Try
            vSurfaceCodes = oParamsString.Value("SurfaceCodes")
        Catch
            vSurfaceCodes = SurfaceCodesDef
        End Try


        Dim vOmitLink As Long
        Try
            vOmitLink = oParamsLong.Value("OmitLink")
        Catch
            vOmitLink = OmitLinkDefault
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

        Dim bNumericElevation As Boolean
        bNumericElevation = True

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
        elevationTarget = Nothing
        Dim tm As DBTransactionManager

        tm = HostApplicationServices.WorkingDatabase.TransactionManager

        If corridorState.Mode <> CorridorMode.Layout Then
            'oVA = oParamsProfile.Value("Target Elevation")
            'If Not oVA Is Nothing Then
            '   bNumericElevation = False
            'End If
            Try
                elevationTarget = oParamsElevationTarget.Value("Target Elevation")
                bNumericElevation = False
            Catch
            End Try
        End If

        Dim oPointArray(1) As Point
        Dim oLink As Link
        oLink = Nothing  ' Initialize

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)
        Dim oCurrentAlignment As Alignment = Nothing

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

        '---------------------------------------------------------
        Dim dOffsetElev As Double

        If Not bNumericElevation Then
            'Get the target elevation
            'Err.Clear()

            'oAlignment.DistanceToAlignment(corridorState.CurrentStation, oVA.Alignment, dOffsetToAlignment, dStationOnAlignment)
            'If Err.Number <> 0 Then
            '   RecordWarning(aeccCorridorErrorLogicalNameNotFound, "Target Elevation", "LinkSlopeToElevation")
            '   Err.Clear()
            '   'stays
            'Else
            '   vTargetElevation = oVA.ElevationAt(dStationOnAlignment)
            'End If
            Try
                vTargetElevation = elevationTarget.GetElevation(oAlignmentId, corridorState.CurrentStation, Utilities.GetSide(vSide))
            Catch
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Target Elevation", "LinkSlopeToElevation")
            End Try

        Else
            'stays
        End If


        Dim sPointCodeArray() As String
        Dim sSurfaceCodeArray() As String
        Dim dOffsetHorizontal As Double
        Dim dOffsetVertical As Double

        If corridorState.Mode = CorridorMode.Layout Then

            'deal with different unit system.
            If Utilities.IsProjectUnitsFeet() = True Then
                dOffsetHorizontal = 10.0#
            Else
                dOffsetHorizontal = 3.0#
            End If


            If vSlope = 0.0# Then
                dOffsetVertical = 0.0#
            Else
                dOffsetVertical = dOffsetHorizontal * vSlope
            End If

            dOffsetHorizontal = dFlip * dOffsetHorizontal
            dOffsetElev = vTargetElevation

        Else

            dOffsetElev = vTargetElevation - oOrigin.Elevation

            ' set the slope sign to negative if the vertical deflection is negative
            If dOffsetElev < 0 Then vSlope = -vSlope

            'if the direction of slope and elevation are different, report error
            If (Abs(dOffsetElev) < 0.00001 And (vSlope) > 100000.0#) Then
                Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "Can not extend a slope for a zero vertical deflection", "LinkSlopeToElevation")
                Exit Sub
            End If


            dOffsetHorizontal = dFlip * Abs(dOffsetElev / vSlope)
            dOffsetVertical = dOffsetElev
        End If

        sPointCodeArray = Split(vPointCodes, ",")
        sSurfaceCodeArray = Split(vSurfaceCodes, ",")

        '---------------------------------------------------
        ' Add points and links
        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            oPointArray(1) = corridorPoints.Add(dOffsetHorizontal, dOffsetVertical, "")
            oLink = oCorridorLinks.Add(oPointArray, "")
        Else
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            oPointArray(1) = corridorPoints.Add(dOffsetHorizontal, dOffsetVertical, "")
        End If

        ' Fix defect#891316. Output Parameters should not be displayed in Layout Mode.
        If corridorState.Mode <> CorridorMode.Layout Then
            '----------------------------------------------------
            ' Set the value of output parameters
            Dim oParam As IParam

            'oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
            'If Not oParam Is Nothing Then
            '   oParam.Access = ParamAccessType.Output
            'End If
            Try
                oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
                oParam.DisplayName = "3780"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
                oParam.DisplayName = "3781"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Offset", oOrigin.Offset + dOffsetHorizontal)
                oParam.DisplayName = "3782"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Elevation", oOrigin.Elevation + dOffsetElev)
                oParam.DisplayName = "3783"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try
        End If
        Try
            Dim vOutputSlope As Double
            vOutputSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / Abs(oPointArray(1).Offset - oPointArray(0).Offset)

            Dim oParam As IParam
            oParam = oParamsDouble.Add("Link Slope", vOutputSlope)
            oParam.DisplayName = "12381"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        'On Error Resume Next
        '-------------------------------------------------
        ' Add the codes of points and links
        Dim n As Integer
        For n = 0 To UBound(sPointCodeArray)
            Try
                oPointArray(1).Codes.TryAdd(sPointCodeArray(n))
            Catch
            End Try
        Next
        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            For n = 0 To UBound(sSurfaceCodeArray)
                Try
                    oLink.Codes.TryAdd(sSurfaceCodeArray(n))
                Catch
                End Try
            Next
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
        oParamsDouble.Add("TargetElevation", vTargetElevation)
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
