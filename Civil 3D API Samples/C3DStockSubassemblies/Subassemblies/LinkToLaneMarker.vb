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

Imports Autodesk.AutoCAD.DatabaseServices
Imports Autodesk.AutoCAD.Geometry
Imports System.Math
Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager


Public Class LinkToLaneMarker
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    ' Name: LinkToLaneMarker
    '
    ' Description: The LinkToLaneMarker subassembly is a general purpose utility to mark a point on lane subassembly 
    '              from the attachment point to a specified width and slope. You can assign a percentage width of 
    '              lane subassembly to locate this point – by using “Get Value from” choice in the assembly properties -> Construction tab. 
    '
    ' Logical Names: Name                Type       Optional   Default value    Description
    '                -----------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '
    ' Parameters: Name          Type     Optional   Default Value    Description
    '             ----------------------------------------------------------------------------------------------------------
    '  Lane Width               double   No         6.0              Width of the lane based on which the lane marker to be located
    '  Lane Marker Location  double/percentive   No 50%              specifies percent of the width at which lane marker to be located
    '  Slope                 dobule/Grade        No -2%              slope of the link.  Negative slopes go downward from the current baseline
    '  Insertion Side        Enum                No Inside           Specifies where this link and point will be located away from baseline or towards baseline from attachment point
    '  Point Codes           string              No "Lane_Center"    A list of codes to be assigned to the outside edge of the link. 	Comma-separated string
    '  Link Code             string              No NONE             A list of codes to be assigned to the link.  	Comma-separated string	None
    '  Omit Link             bool                No Yes              False to add the link, the start point, and the end point. True to add the end point only.	Yes/No	Yes


    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const LaneWidthDef = 6.0
    Private Const LaneMarkerLocationDef = 0.5
    Private Const SlopeDef = -0.02
    Private InsertionSideDef = Utilities.SideOption.Inside
    Private Const PointCodesDef = "Lane_Center"
    Private Const LinkCodesDef = "NONE"
    Private Const OmitLinkDef = Utilities.ITrue

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)

        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script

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
        oParamsDouble.Add("LaneWidth", LaneWidthDef)
        oParamsDouble.Add("LaneMarkerLocation", LaneMarkerLocationDef)
        oParamsDouble.Add("Slope", SlopeDef)
        oParamsLong.Add("InsertionSide", InsertionSideDef)
        oParamsString.Add("PointCodes", PointCodesDef)
        oParamsString.Add("LinkCodes", LinkCodesDef)
        oParamsLong.Add("OmitLink", OmitLinkDef)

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

        oParam = oParamsDouble.Add("Link Width", 0)
        oParam.DisplayName = "12380"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Link Slope", 0)
        oParam.DisplayName = "12381"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Begin Offset", 0)
        oParam.DisplayName = "12382"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Begin Elevation", 0)
        oParam.DisplayName = "12383"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("End Offset", 0)
        oParam.DisplayName = "12384"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("End Elevation", 0)
        oParam.DisplayName = "12385"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If


    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the LinkOffsetAndSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' Now fetch the parameters we're interested in

        'oParamsDouble.Add("LaneWidth", LaneWidthDef)
        'oParamsDouble.Add("LaneMarkerLocation", LaneMarkerLocationDef)
        'oParamsDouble.Add("Slope", SlopeDef)
        'oParamsLong.Add("InsertionSide", InsertionSideDef)
        'oParamsString.Add("PointCodes", PointCodesDef)
        'oParamsString.Add("LinkCodes", LinkCodesDef)
        'oParamsLong.Add("OmitLink", OmitLinkDef)

        'On Error Resume Next

        Dim vLaneWidth As Double
        Try
            vLaneWidth = oParamsDouble.Value("LaneWidth")
        Catch
            vLaneWidth = LaneWidthDef
        End Try


        Dim vLaneMarkerLocation As Double
        Try
            vLaneMarkerLocation = oParamsDouble.Value("LaneMarkerLocation")
        Catch
            vLaneMarkerLocation = LaneMarkerLocationDef
        End Try

        Dim vSlope As Double
        Try
            vSlope = oParamsDouble.Value("Slope")
        Catch
            vSlope = SlopeDef
        End Try

        Dim vInsertionSide As Long
        Try
            vInsertionSide = oParamsLong.Value("InsertionSide")
        Catch
            vInsertionSide = InsertionSideDef
        End Try

        Dim vPointCodes As String
        Try
            vPointCodes = oParamsString.Value("PointCodes")
        Catch
            vPointCodes = PointCodesDef
        End Try


        Dim vLinkCodes As String
        Try
            vLinkCodes = oParamsString.Value("LinkCodes")
        Catch
            vLinkCodes = LinkCodesDef
        End Try


        Dim vOmitLink As Long
        Try
            vOmitLink = oParamsLong.Value("OmitLink")
        Catch
            vOmitLink = OmitLinkDef
        End Try

        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)

        '---------------------------------------------------------
        ' Check user input
        If vLaneWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "LaneWidth", "LinkToLaneMarker")
            vLaneWidth = LaneWidthDef
        End If

        If vLaneMarkerLocation <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "LaneMarkerLocation", "LinkToLaneMarker")
            vLaneMarkerLocation = LaneMarkerLocationDef
        End If
        If vLaneMarkerLocation > 1 Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "LaneMarkerLocation", "LinkToLaneMarker")
            vLaneMarkerLocation = 1.0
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


        Dim dWidthFlip As Double
        Dim dSlopeFlip As Double
        dWidthFlip = 1.0
        dSlopeFlip = 1.0

        If corridorState.Mode <> CorridorMode.Layout Then
            Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
            If oOrigin.Offset > 0 Then
                If vInsertionSide = Utilities.SideOption.Inside Then
                    dWidthFlip = -1.0
                    dSlopeFlip = -1.0
                End If
            Else
                If vInsertionSide = Utilities.SideOption.Outside Then
                    dWidthFlip = -1.0
                Else
                    dSlopeFlip = -1.0
                End If
            End If
        Else
            Dim subassemblyId As ObjectId
            subassemblyId = corridorState.CurrentSubassemblyId
            If Not subassemblyId.IsNull And subassemblyId.IsValid Then
                Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
                Dim thisSubassembly As Autodesk.Civil.DatabaseServices.Subassembly
                thisSubassembly = tm.GetObject(subassemblyId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False, False)
                If thisSubassembly.HasParentAssembly Then
                    Dim offsetVect As Vector2d
                    offsetVect = thisSubassembly.OffsetToParentAssembly
                    If offsetVect.X > 0 Then
                        If vInsertionSide = Utilities.SideOption.Inside Then
                            dWidthFlip = -1.0
                            dSlopeFlip = -1.0
                        End If
                    Else
                        If vInsertionSide = Utilities.SideOption.Outside Then
                            dWidthFlip = -1.0
                        Else
                            dSlopeFlip = -1.0
                        End If
                    End If
                End If
            End If

            End If

            Dim dLaneWidth As Double
            Dim dLaneSlope As Double
            dLaneWidth = vLaneWidth * vLaneMarkerLocation * dWidthFlip
            dLaneSlope = dSlopeFlip * vSlope

        oPointArray(0) = corridorPoints.Add(0.0#, 0.0#, "")
        oPointArray(1) = corridorPoints.Add(dLaneWidth, Abs(dLaneWidth) * dLaneSlope, "")

            Dim sPointCodeArray() As String
            Dim sLinkCodeArray() As String
            sPointCodeArray = Split(vPointCodes, ",")
            sLinkCodeArray = Split(vLinkCodes, ",")

            '-------------------------------------------------------
            ' Add points and links
            If vOmitLink = Utilities.IFalse Then
                oLink = oCorridorLinks.Add(oPointArray, "")
            End If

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
            For n = 0 To UBound(sLinkCodeArray)
                Try
                    oLink.Codes.TryAdd(sLinkCodeArray(n))
                Catch
                End Try
            Next
        End If

        ' Set the value of output parameter
            Dim oParam As IParam

            Try
                oParam = oParamsDouble.Add("Link Width", Abs(dLaneWidth))
                oParam.DisplayName = "12380"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                Dim dOutSlope As Double
                If vInsertionSide = Utilities.SideOption.Inside Then
                    dOutSlope = (oPointArray(0).Elevation - oPointArray(1).Elevation) / Abs(oPointArray(1).Offset - oPointArray(0).Offset)
                Else
                    dOutSlope = (oPointArray(1).Elevation - oPointArray(0).Elevation) / Abs(oPointArray(1).Offset - oPointArray(0).Offset)
                End If
                oParam = oParamsDouble.Add("Link Slope", dOutSlope)
                oParam.DisplayName = "12381"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("Begin Offset", oOrigin.Offset)
                oParam.DisplayName = "12382"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("Begin Elevation", oOrigin.Elevation)
                oParam.DisplayName = "12383"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Offset", oPointArray(1).Offset)
                oParam.DisplayName = "12384"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try

            Try
                oParam = oParamsDouble.Add("End Elevation", oPointArray(1).Elevation)
                oParam.DisplayName = "12385"
                oParam.Access = ParamAccessType.Output
            Catch
            End Try


    End Sub
End Class
