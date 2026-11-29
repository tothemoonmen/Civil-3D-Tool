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


Public Class LinkOffsetAndSlope
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    ' Name: LinkOffsetAndSlope
    '
    ' Description: The LinkOffsetAndSlope subassembly is a general purpose utility to connect a link from the attachment point to a specified offset at a given slope.
    '              An alignment can be substituted for the offset, and a profile for the slope.
    '
    ' Logical Names: Name                Type       Optional   Default value    Description
    '                -----------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                Offset              Alignment  yes        none             Used to override the fixed Offset and tie the end-of-link to an offset alignment.
    '                Slope               Profile    yes        none             Used to override the fixed Slope and tie the end-of-link to a profile.
    '
    ' Parameters: Name          Type     Optional   Default Value    Description
    '             ----------------------------------------------------------------------------------------------------------
    '             Offset        double   no         10.0             +/- offset of the end of the link.
    '             UseSuperelevationSlope  lone no   None(4)          Specifies to use superelevation slope for the link.
    '             Slope         double   no         0.0              % slope of the link.  Negative slopes go downward in the direction inserted.
    '             PointCodes    string   no         ""               A list of point codes assigned to points
    '             SurfaceCodes  string   no         "Top,Datum"      A list of surface codes to be assigned to the link. These can be overridden at runtime.
    '             OmitLink      long     yes        g_iFalse         Select whether to omit daylight link
    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const OffsetDef = 10.0#
    Private Const SlopeTypeDef = Utilities.ITrue
    Private Const SlopeDef = 0
    Private Const PointCodesDef = "P2"
    Private Const SurfaceCodesDef = "Top,Datum"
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

        oParamLong = oParamsLong.Add("Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "3390"

        oParamLong = oParamsLong.Add("Slope", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "3391"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)

        'On Error GoTo ErrorHandler ''

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        ' Add the input parameters we use in this script
        oParamsDouble.Add("Offset", OffsetDef)
        oParamsDouble.Add("Slope", SlopeDef)
        oParamsString.Add("PointCodes", PointCodesDef)
        oParamsString.Add("SurfaceCodes", SurfaceCodesDef)
        oParamsLong.Add("OmitLink", OmitLink)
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
        oParam.DisplayName = "3380"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Begin Elevation", 0)
        oParam.DisplayName = "3381"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("End Offset", OffsetDef)
        oParam.DisplayName = "3382"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("End Elevation", 0)
        oParam.DisplayName = "3383"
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
    ' Computes the LinkOffsetAndSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        'On Error GoTo ErrorHandler

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' Now fetch the parameters we're interested in

        'On Error Resume Next

        Dim vOffset As Double
        Try
            vOffset = oParamsDouble.Value("Offset")
        Catch
            vOffset = OffsetDef
        End Try


        Dim vSlope As Double
        Try
            vSlope = oParamsDouble.Value("Slope")
        Catch
            vSlope = SlopeDef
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

        Dim bNumericOffset As Boolean
        Dim bNumericElevation As Boolean
        bNumericOffset = True
        bNumericElevation = True

        Dim oOffsetTarget As WidthOffsetTarget
        Dim oElevationTargetTarget As SlopeElevationTarget
        Dim tm As DBTransactionManager

        oOffsetTarget = Nothing   ' Initialize
        oElevationTargetTarget = Nothing   ' Initialize
        tm = HostApplicationServices.WorkingDatabase.TransactionManager

        If corridorState.Mode <> CorridorMode.Layout Then
            '---------------------------------------------------------
            ' Get alignment we're currently working from
            'oVA = oParamsProfile.Value("Slope")
            'If Not oVA Is Nothing Then
            '   bNumericElevation = False
            'End If
            Try
                oElevationTargetTarget = oParamsElevationTarget.Value("Slope")
                bNumericElevation = False
            Catch
            End Try

            '---------------------------------------------------------
            ' Get profile we're currently working from
            'oHA = oParamsAlignment.Value("Offset")
            'If Not oHA Is Nothing Then
            '    bNumericOffset = False
            'End If
            Try
                oOffsetTarget = oParamsOffsetTarget.Value("Offset")
                bNumericOffset = False
            Catch
            End Try
        End If

        Dim oPointArray(1) As Point
        Dim oLink As Link
        oLink = Nothing   ' Initialize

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
        '------------------------------------------------------------------
        'the value of given offset should change according to type of baseline
        Dim dChangedOffset As Double
        Dim dTempOffset As Double
        dTempOffset = vOffset
        dChangedOffset = Utilities.AdjustOffset(corridorState, dTempOffset)
        '------------------------------------------------------------------

        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)
        Dim oCurrentAlignment As Alignment = Nothing

        If nVersion >= 2009 And nVersion < 2012 And corridorState.Mode <> CorridorMode.Layout And vUseSuperelevationSlope <> 4 Then
            Try
                oCurrentAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

                If (dChangedOffset < 0) Then
                    Select Case vUseSuperelevationSlope
                        Case 0
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope
                            supportAOR = True
                        Case 1
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftInShoulderCrossSlope
                            supportAOR = True
                        Case 2
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                            supportAOR = True
                        Case 3
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                            supportAOR = True
                    End Select
                Else
                    Select Case vUseSuperelevationSlope
                        Case 0
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightOutShoulderCrossSlope
                            supportAOR = True
                        Case 1
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightInShoulderCrossSlope
                            supportAOR = True
                        Case 2
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                            supportAOR = True
                        Case 3
                            vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                            slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                            supportAOR = True
                    End Select
                End If
                slopeForAOR = vSlope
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
                        supportAOR = True
                    Case 2
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                        supportAOR = True
                    Case 3
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                        supportAOR = True
                    Case 4
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                        supportAOR = True
                    Case 5
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.LeftInShoulderCrossSlope
                        supportAOR = True
                    Case 6
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope
                        supportAOR = True
                    Case 7
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.RightInShoulderCrossSlope
                        supportAOR = True
                    Case 8
                        vSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                        slopeType = SuperelevationCrossSegmentType.RightOutShoulderCrossSlope
                        supportAOR = True
                End Select
                slopeForAOR = vSlope
            Catch
            End Try
        End If

        If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            vSlope = -vSlope
        End If

        Dim dOffsetElev As Double
        Dim dOffsetHoriz As Double
        Dim dX As Double
        Dim dy As Double
        Dim oAlignment As Alignment

        oAlignment = Nothing   ' Initialize

        If Not bNumericOffset Then
            'Get the offset to the target alignment            
            If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                                    corridorState.CurrentStation, _
                                                                    oOffsetTarget, _
                                                                    dOffsetHoriz, dX, dy) Then
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Offset", "LinkOffsetAndSlope")
                dOffsetHoriz = dChangedOffset
            End If
        Else
            dOffsetHoriz = dChangedOffset
        End If

        If Not bNumericElevation Then
            'Get the elevation on the target profile
            Try
                dOffsetElev = oElevationTargetTarget.GetElevation(oAlignmentId, corridorState.CurrentStation) - oOrigin.Elevation
                supportAOR = False
            Catch
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Slope", "LinkOffsetAndSlope")
                dOffsetElev = Abs(dOffsetHoriz - oOrigin.Offset) * vSlope
            End Try
        Else
            dOffsetElev = Abs(dOffsetHoriz - oOrigin.Offset) * vSlope
        End If




        Dim sPointCodeArray() As String
        Dim sSurfaceCodeArray() As String
        sPointCodeArray = Split(vPointCodes, ",")
        sSurfaceCodeArray = Split(vSurfaceCodes, ",")

        '-------------------------------------------------------
        ' Add points and links
        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            oPointArray(1) = corridorPoints.Add(dOffsetHoriz - oOrigin.Offset, dOffsetElev, "")
            oLink = oCorridorLinks.Add(oPointArray, "")
        Else
            ' True to add the end point and start point.
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            oPointArray(1) = corridorPoints.Add(dOffsetHoriz - oOrigin.Offset, dOffsetElev, "")
        End If

        '-------------------------------------------------------
        ' Set the value of output parameter
        Dim oParam As IParam

        If corridorState.Mode <> CorridorMode.Layout Then
            'oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
            'If Not oParam Is Nothing Then
            '   oParam.Access = ParamAccessType.Output
            'End If
            Try
                oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
                oParam.DisplayName = "3380"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
                oParam.DisplayName = "3381"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Offset", dOffsetHoriz)
                oParam.DisplayName = "3382"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Elevation", dOffsetElev + oOrigin.Elevation)
                oParam.DisplayName = "3383"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

        End If
        Try
            Dim vOutputSlope As Double
            vOutputSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / (oPointArray(1).Offset - oPointArray(0).Offset)

            oParam = oParamsDouble.Add("Link Slope", vOutputSlope)
            oParam.DisplayName = "12381"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try
        'On Error Resume Next
        '-------------------------------------------------------
        ' Add the code of point/link
        Dim n As Integer
        For n = 0 To UBound(sPointCodeArray)
            Try
                oPointArray(1).Codes.TryAdd(sPointCodeArray(n))
            Catch
            End Try
        Next

        If vOmitLink = Utilities.IFalse Then
            ' False to add the link codes
            For n = 0 To UBound(sSurfaceCodeArray)
                Try
                    oLink.Codes.TryAdd(sSurfaceCodeArray(n))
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
        oParamsDouble.Add("Offset", oPointArray(1).Offset)
        If 0.0# = oPointArray(1).Offset Then
            oParamsDouble.Add("Slope", 0.0#)
        Else
            oParamsDouble.Add("Slope", oPointArray(1).Elevation / Math.Abs(oPointArray(1).Offset))
        End If
        oParamsString.Add("PointCodes", vPointCodes)
        oParamsString.Add("SurfaceCodes", vSurfaceCodes)
        oParamsLong.Add("OmitLink", vOmitLink)

    End Sub
End Class
