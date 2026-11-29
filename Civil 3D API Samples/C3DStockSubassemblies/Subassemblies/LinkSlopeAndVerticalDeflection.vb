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


' *************************************************************************
' *************************************************************************
' *************************************************************************
' Name: LinkSlopeAndVerticalDeflection
'
' Description: The LinkSlopeAndVerticalDeflection subassembly is a general purpose utility to extend a link at a slope for a vertical deflection distance.
'              A profile can be given for the vertical deflection when building a corridor model.
'
' Logical Names: Name                 Type       Optional   Default value    Description
'                ------------------------------------------------------------------------------------------------------------------------------------------------------------------------
'                Vertical Deflection  Alignment  yes        none             Used to override the fixed Offset and tie the end-of-link to an offset alignment.
'
' Parameters: Name                 Type     Optional   Default Value    Description
'             ------------------------------------------------------------------------------------------------------------
'             Side                 long     no         Utilities.Right           Indicates which side the subassembly is inserted towards.
'             UseSuperelevationSlope  lone  no         None(4)          Specifies to use superelevation slope for the link.
'             Slope                double   no         2.0              % slope of the link.  Negative slopes go downward in the direction inserted.
'             VerticalDeflection   double   yes        10.0              Vertical deflection between the beginning and end of the link.
'             PointCodes           string   no         "P2"               A list of point codes assigned to points
'             SurfaceCodes         string   no         "Top,Datum"      A list of surface codes to be assigned to the link. These can be overridden at runtime.
'             OmitLink             long     yes        Utilities.False         Select whether to omit daylight link
'

Public Class LinkSlopeAndVerticalDeflection
    Inherits SATemplate

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDef = Utilities.Right
    Private Const SlopeTypeDef = Utilities.ITrue
    Private Const SlopeDef = 2.0#
    Private Const VerticalDeflectionDef = 10.0#
    Private Const PointCodesDef = "P2"
    Private Const SurfaceCodesDef = "Top,Datum"
    Private Const OmitLink = Utilities.IFalse
    Private Const UseSuperelevationSlopeDef = 0

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim paramLong As ParamLong

        paramLong = paramsLong.Add("Vertical Deflection", ParamLogicalNameType.ElevationTarget)
        paramLong.DisplayName = "3590"

    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        paramsLong.Add(Utilities.Side, SideDef)
        paramsDouble.Add("Slope", SlopeDef)
        paramsDouble.Add("VerticalDeflection", VerticalDeflectionDef)
        paramsString.Add("PointCodes", PointCodesDef)
        paramsString.Add("SurfaceCodes", SurfaceCodesDef)
        paramsLong.Add("OmitLink", OmitLink)
        paramsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDef)

    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = paramsDouble.Add("Begin Offset", 0)
        oParam.DisplayName = "3580"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = paramsDouble.Add("Begin Elevation", 0)
        oParam.DisplayName = "3581"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = paramsDouble.Add("End Offset", 0)
        oParam.DisplayName = "3582"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = paramsDouble.Add("End Elevation", 0)
        oParam.DisplayName = "3583"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = paramsDouble.Add("Link Slope", 0)
        oParam.DisplayName = "12381"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' now fetch the parameters we're interested in

        Dim vSide As Long
        Try
            vSide = paramsLong.Value(Utilities.Side)
        Catch
            vSide = SideDef
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        Dim vSlope As Double
        Try
            vSlope = paramsDouble.Value("Slope")
        Catch
            vSlope = SlopeDef
        End Try


        If vSlope <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Bad slope", "LinkSlopeAndVerticalDeflection")
            vSlope = SlopeDef
        End If

        Dim vVerticalDeflection As Double
        Try
            vVerticalDeflection = paramsDouble.Value("VerticalDeflection")
        Catch
            vVerticalDeflection = VerticalDeflectionDef
        End Try


        If vVerticalDeflection = 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeZero, "Vertical deflection", "LinkSlopeAndVerticalDeflection")
            vVerticalDeflection = VerticalDeflectionDef
        End If

        Dim vPointCodes As String
        Try
            vPointCodes = paramsString.Value("PointCodes")
        Catch
            vPointCodes = PointCodesDef
        End Try


        Dim vSurfaceCodes As String
        Try
            vSurfaceCodes = paramsString.Value("SurfaceCodes")
        Catch
            vSurfaceCodes = SurfaceCodesDef
        End Try


        Dim vOmitLink As Long
        Try
            vOmitLink = paramsLong.Value("OmitLink")
        Catch
            vOmitLink = OmitLink
        End Try

        Dim vUseSuperelevationSlope As Long
        Try
            vUseSuperelevationSlope = paramsLong.Value("UseSuperelevationSlope")
        Catch
            vUseSuperelevationSlope = UseSuperelevationSlopeDef
        End Try

        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion = "" Or sVersion = Utilities.R2005 Or sVersion = Utilities.R2006 Then
            'R2005
            'get "slope type" parameter, and get the real slope value
            Dim vSlopeType As Long
            Try
                vSlopeType = paramsLong.Value("SlopeType")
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

        Dim bNumericDeflection As Boolean
        bNumericDeflection = True
        Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
        elevationTarget = Nothing


        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oVA As Profile = Nothing      'Profile used to define the vertical deflection
        Dim oHA As Alignment = Nothing  'Alignment of the specified profile

        Try
            If corridorState.Mode <> CorridorMode.Layout Then
                elevationTarget = oParamsElevationTarget.Value("Vertical Deflection")
                bNumericDeflection = False
            End If
        Catch
        End Try


        Dim oPointArray(1) As Point
        Dim oLink As Link
        oLink = Nothing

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

        Dim dOffsetElev As Double
        Dim dOffsetHorz As Double

        If Not bNumericDeflection Then
            'Get the vertical deflection

            Try
                dOffsetElev = elevationTarget.GetElevation(oAlignmentId, corridorState.CurrentStation, Utilities.GetSide(vSide)) - oOrigin.Elevation
                vVerticalDeflection = dOffsetElev
            Catch

                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Vertical Deflection", "LinkSlopeAndVerticalDeflection")
                dOffsetElev = vVerticalDeflection
            End Try
        Else
            dOffsetElev = vVerticalDeflection
        End If

        'make the slope value in the x:1 format
        dOffsetHorz = dFlip * Math.Abs(dOffsetElev / vSlope)

        Dim sPointCodeArray() As String
        Dim sSurfaceCodeArray() As String
        sPointCodeArray = Split(vPointCodes, ",")
        sSurfaceCodeArray = Split(vSurfaceCodes, ",")

        '----------------------------------------------------
        ' Add the points and links
        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            oPointArray(1) = corridorPoints.Add(dOffsetHorz, dOffsetElev, "")
            oLink = oCorridorLinks.Add(oPointArray, "")
        Else
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            oPointArray(1) = corridorPoints.Add(dOffsetHorz, dOffsetElev, "")
        End If

        '----------------------------------------------------
        ' Set the value of output parameter
        Dim oParam As IParam

        If corridorState.Mode <> CorridorMode.Layout Then
            oParam = paramsDouble.Add("Begin Offset", oOrigin.Offset)
            If Not oParam Is Nothing Then
                oParam.DisplayName = "3580"
                oParam.Access = ParamAccessType.Output
            End If

            oParam = paramsDouble.Add("Begin Elevation", oOrigin.Elevation)
            If Not oParam Is Nothing Then
                oParam.DisplayName = "3581"
                oParam.Access = ParamAccessType.Output
            End If

            oParam = paramsDouble.Add("End Offset", oOrigin.Offset + dOffsetHorz)
            If Not oParam Is Nothing Then
                oParam.DisplayName = "3582"
                oParam.Access = ParamAccessType.Output
            End If

            oParam = paramsDouble.Add("End Elevation", oOrigin.Elevation + dOffsetElev)
            If Not oParam Is Nothing Then
                oParam.DisplayName = "3583"
                oParam.Access = ParamAccessType.Output
            End If
        End If

        Dim vOutputSlope As Double
        vOutputSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / Abs(oPointArray(1).Offset - oPointArray(0).Offset)

        oParam = paramsDouble.Add("Link Slope", vOutputSlope)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "12381"
            oParam.Access = ParamAccessType.Output
        End If
        '-----------------------------------------------------------
        ' Add the codes of point/link
        Dim n As Integer
        For n = 0 To UBound(sPointCodeArray)
            oPointArray(1).Codes.TryAdd(sPointCodeArray(n))
        Next

        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            For n = 0 To UBound(sSurfaceCodeArray)
                oLink.Codes.TryAdd(sSurfaceCodeArray(n))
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
        paramsLong.Add(Utilities.Side, vSide)
        If 0.0# = oPointArray(1).Offset Then
            paramsDouble.Add("Slope", 0.0#)
        Else
            paramsDouble.Add("Slope", oPointArray(1).Elevation / Math.Abs(oPointArray(1).Offset))
        End If
        paramsDouble.Add("VerticalDeflection", oPointArray(1).Elevation)
        paramsString.Add("PointCodes", vPointCodes)
        paramsString.Add("SurfaceCodes", vSurfaceCodes)
        paramsLong.Add("OmitLink", vOmitLink)

    End Sub
End Class
