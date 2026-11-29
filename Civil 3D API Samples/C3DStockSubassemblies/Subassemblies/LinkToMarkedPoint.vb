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


Public Class LinkToMarkedPoint
    Inherits SATemplate

    '          Name: LinkToMarkedPoint
    '
    '   Description: The LinkToMarkedPoint subassembly is a general purpose utility
    '                to connect a link from the attachment point to a previously named marked point.
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '
    '
    '    Parameters: Name              Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                MarkedPointName   string   no                          Name of the marked point to connect to.
    '                SurfaceCodes      string   yes        Top, Datum       A list of surface codes to be assigned to the link.  These can be overridden at runtime
    '                OmitLink          long     yes        g_iFalse         Select whether to omit daylight link
    '

    Private Const MarkedPointNameDefault = ""
    Private Const SurfaceCodesDefault = "Top,Datum"
    Private Const OmitLink = Utilities.IFalse


    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        paramsString.Add("MarkedPointName", MarkedPointNameDefault)
        paramsString.Add("SurfaceCodes", SurfaceCodesDefault)
        paramsLong.Add("OmitLink", OmitLink)
    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = paramsDouble.Add("Begin Offset", 0)
        oParam.DisplayName = "3980"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = paramsDouble.Add("Begin Elevation", 0)
        oParam.DisplayName = "3981"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = paramsDouble.Add("End Offset", 0)
        oParam.DisplayName = "3982"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = paramsDouble.Add("End Elevation", 0)
        oParam.DisplayName = "3983"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = paramsDouble.Add("Link Slope", 0)
        oParam.DisplayName = "12381"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        Dim markedPointName As String
        Try
            markedPointName = paramsString.Value("MarkedPointName")
        Catch
            markedPointName = MarkedPointNameDefault
        End Try
        markedPointName = UCase(markedPointName)

        Dim surfaceCodes As String
        Try
            surfaceCodes = paramsString.Value("SurfaceCodes")
        Catch
            surfaceCodes = SurfaceCodesDefault
        End Try

        Dim omitLink As Long
        Try
            omitLink = paramsLong.Value("OmitLink")
        Catch
            omitLink = omitLink
        End Try

        '---------------------------------------------------------
        ' In layout mode, cannot display
        If (corridorState.Mode = CorridorMode.Layout) Then
            corridorState.LayoutModeDisplayType = CorridorLayoutModeDisplay.General
            corridorState.RecordError(CorridorError.CouldNotSolveInLayoutMode, CorridorErrorLevel.Severe, "", "", False)
            Exit Sub
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim alignmentId As ObjectId
        Dim origin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, alignmentId, origin)

        '---------------------------------------------------------

        Dim pointArray(1) As Point
        Dim link1 As Link = Nothing

        Dim points As PointCollection
        points = corridorState.Points

        Dim links As LinkCollection
        links = corridorState.Links

        Dim markedPoint As ParamPoint
        Dim runtimeSurfaceCodeArray() As String, n As Integer
        runtimeSurfaceCodeArray = Split(surfaceCodes, ",")
        pointArray(0) = points.Add(0.0#, 0.0#, "")

        'On Error Resume Next
        Try
            markedPoint = Utilities.GetMarkedPoint(markedPointName, corridorState)
        Catch
            Dim sTempMarkedPointName As String
            sTempMarkedPointName = markedPointName
            Utilities.RecordError(corridorState, CorridorError.NoMarkedPointFound, sTempMarkedPointName, "LinkToMarkedPoint")
            Exit Sub
        End Try

        'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
        Dim markStation As Double
        Dim markOffset As Double
        Dim markElevation As Double
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        Dim alignment As Alignment
        alignment = tm.GetObject(alignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)

        alignment.StationOffset(markedPoint.Station, markedPoint.Offset, markStation, markOffset)
        markElevation = markedPoint.Elevation

        pointArray(1) = points.Add(markOffset - origin.Offset, markElevation - origin.Elevation, "")
        If omitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            link1 = links.Add(pointArray, "")
        End If

        Dim vOutputSlope As Double
        vOutputSlope = (pointArray(1).Elevation - pointArray(0).Elevation) / Abs(pointArray(1).Offset - pointArray(0).Offset)

        Dim param As IParam

        param = paramsDouble.Add("Begin Offset", origin.Offset)
        If Not param Is Nothing Then
            param.DisplayName = "3980"
            param.Access = ParamAccessType.Output
        End If

        param = paramsDouble.Add("Begin Elevation", origin.Elevation)
        If Not param Is Nothing Then
            param.DisplayName = "3981"
            param.Access = ParamAccessType.Output
        End If

        param = paramsDouble.Add("End Offset", pointArray(1).Offset)
        If Not param Is Nothing Then
            param.DisplayName = "3982"
            param.Access = ParamAccessType.Output
        End If

        param = paramsDouble.Add("End Elevation", pointArray(1).Elevation)
        If Not param Is Nothing Then
            param.DisplayName = "3983"
            param.Access = ParamAccessType.Output
        End If

        param = paramsDouble.Add("Link Slope", vOutputSlope)
        If Not param Is Nothing Then
            param.DisplayName = "12381"
            param.Access = ParamAccessType.Output
        End If

        If omitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            For n = 0 To UBound(runtimeSurfaceCodeArray)
                Try
                    link1.Codes.TryAdd(runtimeSurfaceCodeArray(n))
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
        paramsString.Add("MarkedPointName", markedPointName)
        paramsString.Add("SurfaceCodes", surfaceCodes)
        paramsLong.Add("OmitLink", omitLink)

    End Sub
End Class
