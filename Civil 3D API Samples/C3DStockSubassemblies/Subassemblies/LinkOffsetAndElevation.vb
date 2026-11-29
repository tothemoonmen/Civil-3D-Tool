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
' Name: LinkOffsetAndElevation
'
' Description: The LinkOffsetAndElevation subassembly is a general purpose utility to connect a link from the attachment point to a specified offset and elevation.
'              An alignment can be substituted for the offset, and a profile for the elevation.
'
' Logical Names: Name                Type       Optional   Default value    Description
'                -----------------------------------------------------------------------------------------------------------------------------------------------------------------------
'                Offset              Alignment  yes        none             Used to override the fixed Offset and tie the end-of-link to an offset alignment.
'                Elevation           Profile    yes        none             Used to override the fixed Elevation and tie the end-of-link to a profile.
'
' Parameters: Name          Type     Optional   Default Value    Description
'             ----------------------------------------------------------------------------------------------------------
'             Offset        double   no         10.0             +/- offset of the end of the link.
'             Elevation     double   no         0.0              Elevation at the end of the link
'             PointCodes    string   no         ""               A list of point codes assigned to points
'             SurfaceCodes  string   no         "Top,Datum"      A list of surface codes to be assigned to the link. These can be overridden at runtime.
'             OmitLink      long     yes        g_iFalse         Select whether to omit daylight link
'
Public Class LinkOffsetAndElevation
    Inherits SATemplate
    ' Default values for input parameters
    Private Const OffsetDef = 10.0#
    Private Const ElevationDef = 0.0#
    Private Const PointCodesDef = ""
    Private Const SurfaceCodesDef = "Top,Datum"
    Private Const OmitLink = Utilities.IFalse
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "3290"

        oParamLong = oParamsLong.Add("Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "3291"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script
        oParamsDouble.Add("Offset", OffsetDef)
        oParamsDouble.Add("Elevation", ElevationDef)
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

        oParam = oParamsDouble.Add("Begin Offset", 0.0#)
        oParam.DisplayName = "3280"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Begin Elevation", 0.0#)
        oParam.DisplayName = "3281"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("End Offset", OffsetDef)
        oParam.DisplayName = "3282"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("End Elevation", ElevationDef)
        oParam.DisplayName = "3283"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Link Slope", 0)
        oParam.DisplayName = "12381"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' Now fetch a few parameters we're interested in

        'On Error Resume Next

        '---------------------------------------------------------
        ' Get the dimensions of LinkOffsetAndElevation
        Dim vOmitLink As Long
        Try
            vOmitLink = oParamsLong.Value("OmitLink")
        Catch
            vOmitLink = OmitLink
        End Try


        Dim vOffset As Double
        Try
            vOffset = oParamsDouble.Value("Offset")
        Catch
            vOffset = OffsetDef
        End Try


        Dim vElevation As Double
        Try
            vElevation = oParamsDouble.Value("Elevation")
        Catch
            vElevation = ElevationDef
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


        Dim bNumericOffset As Boolean
        Dim bNumericElevation As Boolean
        bNumericOffset = True
        bNumericElevation = True

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim offsetTarget As WidthOffsetTarget 'width or offset target
        offsetTarget = Nothing
        Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
        elevationTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                elevationTarget = oParamsElevationTarget.Value("Elevation")
                bNumericElevation = False
            Catch

            End Try

            '---------------------------------------------------------
            ' Get profile we're currently working from
            Try
                offsetTarget = oParamsOffsetTarget.Value("Offset")
                bNumericOffset = False
            Catch

            End Try

        End If


        Dim oPointArray(1) As Point
        Dim oLink As Link = Nothing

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

        Dim dOffsetElev As Double
        Dim dOffsetHoriz As Double



        If Not bNumericElevation Then

            'On Error Resume Next' already in this status
            ' Err.Clear()            
            Try
                dOffsetElev = elevationTarget.GetElevation(oAlignmentId, corridorState.CurrentStation)
            Catch
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Elevation", "LinkOffsetAndElevation")
                dOffsetElev = vElevation
            End Try
        Else
            dOffsetElev = vElevation
        End If


        '---------------------------------------------------------------------
        ' Try to compute the offset from the current station on the baseline
        ' (with zero-offset) to that on the specified alignment
        If Not bNumericOffset Then
            If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, offsetTarget, dOffsetHoriz, dXOnTarget, dYOnTarget) Then
                Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Offset", "LinkOffsetAndElevation")
                dOffsetHoriz = dChangedOffset
            End If
        Else
            dOffsetHoriz = dChangedOffset
        End If

        Dim sPointCodeArray() As String
        Dim sSurfaceCodeArray() As String
        sPointCodeArray = Split(vPointCodes, ",")
        sSurfaceCodeArray = Split(vSurfaceCodes, ",")

        '--------------------------------------------------------
        ' Add the points and link
        If vOmitLink = Utilities.IFalse Then
            ' False to add the link, the start point, and the end point.
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            If corridorState.Mode <> CorridorMode.Layout Then
                oPointArray(1) = corridorPoints.Add(dOffsetHoriz - oOrigin.Offset, dOffsetElev - oOrigin.Elevation, "")
            Else
                ' in layout mode, set end point's elevation 0
                oPointArray(1) = corridorPoints.Add(dOffsetHoriz - oOrigin.Offset, 0, "")
            End If
            oLink = oCorridorLinks.Add(oPointArray, "")
        Else
            ' True to add the end point and start point.
            oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
            If corridorState.Mode <> CorridorMode.Layout Then
                oPointArray(1) = corridorPoints.Add(dOffsetHoriz - oOrigin.Offset, dOffsetElev - oOrigin.Elevation, "")
            Else
                ' in layout mode, set end point's elevation 0
                oPointArray(1) = corridorPoints.Add(dOffsetHoriz - oOrigin.Offset, 0, "")
            End If
        End If

        Dim vOutputSlope As Double
        vOutputSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / Abs(oPointArray(1).Offset - oPointArray(0).Offset)
        '---------------------------------------
        'Set the values of output parameters
        Dim oParam As IParam

        '********************************
        'Because it's still 'On Error Resume Next', so use try...catch
        Try
            oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
            oParam.DisplayName = "3280"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        Try
            oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
            oParam.DisplayName = "3281"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        Try
            oParam = oParamsDouble.Add("End Offset", dOffsetHoriz)
            oParam.DisplayName = "3282"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        Try
            oParam = oParamsDouble.Add("End Elevation", dOffsetElev)
            oParam.DisplayName = "3283"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        Try
            oParam = oParamsDouble.Add("Link Slope", vOutputSlope)
            oParam.DisplayName = "12381"
            oParam.Access = ParamAccessType.Output
        Catch
        End Try

        '*****************************************
        'On Error Resume Next

        '-----------------------------------
        'Add the codes of point/link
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

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("Offset", oPointArray(1).Offset) 'Not "vOffset"
        oParamsDouble.Add("Elevation", oPointArray(1).Elevation) 'Not "vElevation"
        oParamsString.Add("PointCodes", vPointCodes)
        oParamsString.Add("SurfaceCodes", vSurfaceCodes)
        oParamsLong.Add("OmitLink", vOmitLink)

    End Sub
End Class
