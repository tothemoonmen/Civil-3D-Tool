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

' *************************************************************************
' *************************************************************************
' *************************************************************************
' Name: LinkOffsetAndSurface
'
' Description: The LinkOffsetOnSurface subassembly is a general purpose utility to extend  a link from the attachment point to a given offset on a target surface.
'              An alignment can be used when building a corridor model to calculate the offset.
'
' Logical Names: Name                Type       Optional   Default value    Description
'                -----------------------------------------------------------------------------------------------------------------------------------------------------------------------
'                Offset              Alignment  yes        none             Used to override the fixed Offset and tie the end-of-link to an offset alignment.
'                Target Surface      Surface    no         none             Name of the surface the link is tying to.
'
' Parameters: Name          Type     Optional   Default Value    Description
'             ----------------------------------------------------------------------------------------------------------
'             Offset        double   no         0.0              +/- offset of the end of the link.
'             PointCodes    string   no         ""               A list of point codes assigned to points
'             SurfaceCodes  string   no         "Top,Datum"      A list of surface codes to be assigned to the link. These can be overridden at runtime.
'             OmitLink      long     yes        g_iFalse         Select whether to omit daylight link
'

' --------------------------------------------------------------------------
Public Class LinkOffsetOnSurface
    Inherits SATemplate
    ' Default values for input parameters
    Private Const OffsetDef = 0.0#
    Private Const PointCodesDef = ""
    Private Const SurfaceCodesDef = "Top,Datum"
    Private Const SlopeDef = -25.0#    '-4:1 = 25%
    Private Const OmitLink = Utilities.IFalse

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "3490"

        oParamLong = oParamsLong.Add("Target Surface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "3491"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        oParamsDouble.Add("Offset", OffsetDef)
        oParamsString.Add("PointCodes", PointCodesDef)
        oParamsString.Add("SurfaceCodes", SurfaceCodesDef)
        oParamsLong.Add("OmitLink", OmitLink)
    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Begin Offset", 0)
        oParam.DisplayName = "3480"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Begin Elevation", 0)
        oParam.DisplayName = "3481"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("End Offset", 0)
        oParam.DisplayName = "3482"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("End Elevation", 0)
        oParam.DisplayName = "3483"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Link Slope", 0)
        oParam.DisplayName = "12381"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' Now fetch the parameters we're interested in

        'On Error Resume Next

        Dim vOffset As Double
        Try
            vOffset = oParamsDouble.Value("Offset")
        Catch
            vOffset = OffsetDef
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


        Dim bNumericOffset As Boolean
        Dim bNumericElevation As Boolean
        bNumericOffset = True
        bNumericElevation = True

        Dim offsetTarget As WidthOffsetTarget 'width or offset target
        offsetTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double
        Dim oTargetSurfaceId As ObjectId  'Surface the subassembly will be attached on.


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


        If corridorState.Mode <> CorridorMode.Layout Then
            '---------------------------------------------------------
            ' Get surface we'll be intersecting with
            Try
                oTargetSurfaceId = oParamsSurface.Value("Target Surface")
                bNumericElevation = False
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Target Surface", "LinkOffsetOnSurface")
                Exit Sub
            End Try

            '---------------------------------------------------------
            ' Get alignment we're currently working from
            Try
                offsetTarget = oParamsOffsetTarget.Value("Offset")
                bNumericOffset = False
            Catch
            End Try

        End If

        Dim dOffsetHorz As Double

        If Not bNumericOffset Then
            'Get the offset
            'Err.Clear()

            'oAlignment.DistanceToAlignment(corridorState.CurrentStation, oHA, dOffsetToAlignment, dStationOnAlignment)
            'If Err.Number <> 0 Then
            '    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Offset", "LinkOffsetOnSurface")
            '    Err.Clear()
            '    dOffsetHorz = dChangedOffset
            'Else
            '    oHA.PointLocation(dStationOnAlignment, 0, dX, dy)
            '    oAlignment.StationOffset(dX, dy, dStationOnAlignment, dOffsetHorz)

            'End If
            If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, offsetTarget, dOffsetHorz, dXOnTarget, dYOnTarget) Then
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Offset", "LinkOffsetOnSurface")
                dOffsetHorz = dChangedOffset
            End If
        Else
            dOffsetHorz = dChangedOffset
        End If


        Dim oEndPoint As New PointInMem
        oEndPoint.Station = corridorState.CurrentStation
        oEndPoint.Offset = dOffsetHorz
        oEndPoint.Elevation = corridorState.CurrentElevation

        If Not bNumericElevation Then
            'oAlignment.PointLocation(oEndPoint.Station, oEndPoint.Offset, dX, dy)
            'oEndPoint.Elevation = oTargetSurface.FindElevationAtXY(dX, dy)
            Try
                Utilities.CalcElevationOnSurface(oTargetSurfaceId, oAlignmentId, oEndPoint.Station, oEndPoint.Offset, oEndPoint.Elevation)
            Catch
            End Try
        Else
            oEndPoint.Elevation = (dOffsetHorz - oOrigin.Offset) * SlopeDef / 100 + oOrigin.Elevation
        End If

        Dim oPointArray(1) As Point
        Dim oLink As Link = Nothing


        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim sPointCodeArray() As String
        Dim sSurfaceCodeArray() As String
        sPointCodeArray = Split(vPointCodes, ",")
        sSurfaceCodeArray = Split(vSurfaceCodes, ",")

        '--------------------------------------------------
        ' Add the points and links
        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            oPointArray(1) = corridorPoints.Add(oEndPoint.Offset - oOrigin.Offset, oEndPoint.Elevation - oOrigin.Elevation, "")
            oLink = oCorridorLinks.Add(oPointArray, "")
        Else
            ' True to add the end point and start point.
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            oPointArray(1) = corridorPoints.Add(oEndPoint.Offset - oOrigin.Offset, oEndPoint.Elevation - oOrigin.Elevation, "")
        End If

        Dim vSlope As Double
        vSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / (oPointArray(1).Offset - oPointArray(0).Offset)
        '------------------------------------------------
        ' Set the value of output parameters
        Dim oParam As IParam

        If corridorState.Mode <> CorridorMode.Layout Then
            '********************************
            'Because it's still 'On Error Resume Next', so use try...catch
            Try
                oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
                oParam.DisplayName = "3480"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
                oParam.DisplayName = "3481"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Offset", oEndPoint.Offset)
                oParam.DisplayName = "3482"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Elevation", oEndPoint.Elevation)
                oParam.DisplayName = "3483"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try
        End If
        Try
            Dim vOutputSlope As Double
            vOutputSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / Abs(oPointArray(1).Offset - oPointArray(0).Offset)

            oParam = oParamsDouble.Add("Link Slope", vOutputSlope)
            oParam.DisplayName = "12381"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try
        'On Error Resume Next
        '----------------------------------------------
        ' Add the code of point/link
        Dim n As Integer
        For n = 0 To UBound(sPointCodeArray)
            oPointArray(1).Codes.TryAdd(sPointCodeArray(n))
        Next

        If vOmitLink = Utilities.IFalse Then
            ' False to add the link codes
            For n = 0 To UBound(sSurfaceCodeArray)
                oLink.Codes.TryAdd(sSurfaceCodeArray(n))
            Next
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("Offset", oPointArray(1).Offset)
        oParamsString.Add("PointCodes", vPointCodes)
        oParamsString.Add("SurfaceCodes", vSurfaceCodes)
        oParamsLong.Add("OmitLink", vOmitLink)

    End Sub
End Class
