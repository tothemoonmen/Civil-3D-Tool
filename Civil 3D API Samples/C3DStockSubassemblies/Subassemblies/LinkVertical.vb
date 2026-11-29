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


Public Class LinkVertical
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LinkVertical
    '
    '   Description: The LinkVertical subassembly is a general purpose utility to
    '                add a vertical surface link by vertical deflection.
    '
    '
    ' Logical Names: Name               Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '                TargetVA           Profile  yes        none             May be used to override the fixed Vertical Deflection and tie the end-of-link to a profile.
    '
    '    Parameters: Name               Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                VerticalDeflection double   no         10               The +/- vertical deflection from the attachment point.  Negative deflections are downward.
    '                PointCodes         string   yes        P2               A list of surface codes to be assigned to the outside edge of the link.
    '                SurfaceCodes       string   yes        Top, Datum       A list of surface codes to be assigned to the link.
    '                OmitLink          long     yes        g_iFalse         Select whether to omit daylight link
    '
    Private Const VerticalDeflectionDefault = 10
    Private Const PointCodesDefault = "P2"
    Private Const SurfaceCodesDefault = "Top,Datum"
    Private Const OmitLink = Utilities.IFalse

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

        oParamLong = oParamsLong.Add("TargetVA", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "4090"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler ''

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script
        oParamsDouble.Add("VerticalDeflection", VerticalDeflectionDefault)
        oParamsString.Add("PointCodes", PointCodesDefault)
        oParamsString.Add("SurfaceCodes", SurfaceCodesDefault)
        oParamsLong.Add("OmitLink", OmitLink)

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
        oParam.DisplayName = "4080"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Begin Elevation", 0)
        oParam.DisplayName = "4081"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("End Elevation", 0)
        oParam.DisplayName = "4082"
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

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble


        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '---------------------------------------------------------
        'On Error Resume Next

        Dim vVerticalDeflection As Double
        Try
            vVerticalDeflection = oParamsDouble.Value("VerticalDeflection")
        Catch
            vVerticalDeflection = VerticalDeflectionDefault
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

        Dim oAlignmentId As ObjectId
        Dim oAlignment As Alignment = Nothing
        Dim oOrigin As New PointInMem
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)





        '---------------------------------------------------------

        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        ' In layout mode, don't compute sideslope
        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' In layout mode the subassembly displays the link for the given +/- vertical deflection.
            Dim oPoint1 As Point
            oPoint1 = corridorPoints.Add(0, 0, "")

            Dim oPoint2 As Point
            oPoint2 = corridorPoints.Add(0.0, vVerticalDeflection, "")

            '---------------------------------------------------------
            ' Create the linkslope link

            Dim oLink As Link
            oLink = Nothing    ' Initialize
            If vOmitLink = Utilities.IFalse Then
                ' False to add the link, the start point, and the end point.
                oPointArray(0) = oPoint1
                oPointArray(1) = oPoint2
                oLink = oCorridorLinks.Add(oPointArray, "")
            End If

            '        Set oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput
            '
            '        Set oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput
            '
            '        Set oParam = oParamsDouble.Add("End Elevation", oPointArray(1).Elevation)
            '        If Not oParam Is Nothing Then oParam.Access = aeccParamAccessOutput

            '------------------------------------------------------------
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
                        oLink.Codes.TryAdd(sRuntimeSurfaceCodeArray(n))
                    Catch
                    End Try
                Next
            End If

            '-------------------------------------------
            Exit Sub
        End If
        oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
        Dim bNumericElevation As Boolean
        bNumericElevation = True

        '******************************************
        'On Error Resume Next

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
        elevationTarget = Nothing

        Try
            elevationTarget = oParamsElevationTarget.Value("TargetVA")
            bNumericElevation = False
        Catch
        End Try

        '******************************************
        'On Error GoTo ErrorHandler


        Dim oLink1 As Link
        oLink1 = Nothing  ' Initialize

        '---------------------------------------------------------
        ' try to compute the distance from the current station on the baseline
        ' (with zero-offset) to that on the TargetHA
        Dim dOffsetElev As Double

        If Not bNumericElevation Then


            '******************************************
            'On Error Resume Next

            'Err.Clear()

            'oAlignment.DistanceToAlignment(corridorState.CurrentStation, oAlignmentParent, dOffsetToTargetHA, dStationingOnTargetHA)
            'If Err.Number <> 0 Then
            '    RecordWarning(aeccCorridorErrorLogicalNameNotFound, "TargetVA", "LinkVertical")
            '    dOffsetElev = vVerticalDeflection
            '    Err.Clear()
            'Else
            '    dOffsetElev = oVA.ElevationAt(dStationingOnTargetHA) - oOrigin.Elevation
            'End If
            Try
                dOffsetElev = elevationTarget.GetElevation(oAlignmentId, corridorState.CurrentStation) - oOrigin.Elevation
            Catch
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetVA", "LinkVertical")
                dOffsetElev = vVerticalDeflection
            End Try

            '******************************************
            'On Error GoTo ErrorHandler
        Else
            dOffsetElev = vVerticalDeflection
        End If


        oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
        oPointArray(1) = corridorPoints.Add(0.0, dOffsetElev, "")

        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            oLink1 = oCorridorLinks.Add(oPointArray, "")
        End If


        '************************************
        ' Here is "On Error GoTo ErrorHandler", so don't use try...catch
        oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "4080"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "4081"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("End Elevation", oPointArray(1).Elevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "4082"
            oParam.Access = ParamAccessType.Output
        End If


        '******************************************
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
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("VerticalDeflection", dOffsetElev) ' Not "vVerticalDeflection"
        oParamsString.Add("PointCodes", vPointCodes)
        oParamsString.Add("SurfaceCodes", vSurfaceCodes)
        oParamsLong.Add("OmitLink", vOmitLink)

    End Sub
End Class
