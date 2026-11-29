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

Public Class LinkSlopesBetweenPoints
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LinkSlopesBetweenPoints
    '
    '    Description: Insert intersecting links between two points.  It is
    '                 typically used to place intersecting slopes to a
    '                 v-ditch between the edges of two adjacent or merging
    '                 corridors.  A flat-bottomed ditch can also be specified.
    '
    '    Logical Names: <none>
    '
    '    Parameters: Name             Type    Optional    Default Value   Description
    '                --------------------------------------------------------------
    '                MarkedPointName  string  yes         None            Name of the previously defined marked point.
    '                Slope1           double  yes         -0.25 (-4:1)            Slope (x : 1) of the link extending inward from the attachment point. Negative slope values are downward.
    '                Slope2           double  yes         -0.25 (-4:1)            Slope (x : 1) of the link extending inward from the marked point.
    '                DitchWidth       double  yes         2               Width of the bottom of the median ditch (zero for a "V" ditch).


    ' --------------------------------------------------------------------------
    ' Default values for input parameters.
    Private Const MarkedPointName = ""
    Private Const Slope1Default = -0.25
    Private Const Slope2Default = -0.25
    Private Const DitchWidthDefault = 2.0#


    '-------------------------------------------------------------
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)

        '---------------------------------------------------------
        ' Get the corridor stateobject

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' Add the input parameters we use in this script

        oParamsString.Add("MarkedPointName", MarkedPointName)
        oParamsDouble.Add("Slope1", Slope1Default)
        oParamsDouble.Add("Slope2", Slope2Default)
        oParamsDouble.Add("DitchWidth", DitchWidthDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Compute the LinkSlopesBetweenPoints.
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)


        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' Now fetch a few parameters we're interested in.

        'On Error Resume Next

        Dim vMarkedPointName As String
        Try
            vMarkedPointName = oParamsString.Value("MarkedPointName")
        Catch
            vMarkedPointName = MarkedPointName
        End Try

        vMarkedPointName = UCase(vMarkedPointName)

        Dim vSlope1 As Double
        Try
            vSlope1 = oParamsDouble.Value("Slope1")
        Catch
            vSlope1 = Slope1Default
        End Try

        Dim vSlope2 As Double
        Try
            vSlope2 = oParamsDouble.Value("Slope2")
        Catch
            vSlope2 = Slope2Default
        End Try


        Dim vDitchWidth As Double
        Try
            vDitchWidth = oParamsDouble.Value("DitchWidth")
        Catch
            vDitchWidth = DitchWidthDefault
        End Try

        If vDitchWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DitchWidth", "LinkSlopesBetweenPoints")
            vDitchWidth = DitchWidthDefault
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            ' Adjust slopes to m:1 format (cotangent values).
            vSlope1 = 1 / vSlope1
            vSlope2 = 1 / vSlope2
        Else
            'R2005, need not convert
        End If

        '---------------------------------------------------------
        ' Draw poins and links accordingly.

        'On Error GoTo ErrorHandler

        DrawPointsAndLinks(vMarkedPointName, Val(vSlope1), Val(vSlope2), Val(vDitchWidth), corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsString.Add("MarkedPointName", vMarkedPointName)
        oParamsDouble.Add("DitchWidth", vDitchWidth)
        If sVersion <> Utilities.R2005 Then
            ' Adjust slopes to 1:m format (tangent values).
            vSlope1 = 1 / vSlope1
            vSlope2 = 1 / vSlope2
        Else
            'R2005, need not convert
        End If
        oParamsDouble.Add("Slope1", vSlope1)
        oParamsDouble.Add("Slope2", vSlope2)

    End Sub

    Private Sub DrawPointsAndLinks(ByVal vMarkedPointName As String, ByVal vSlope1 As Double, ByVal vSlope2 As Double, ByVal vDitchWidth As Double, ByRef corridorState As CorridorState)

        '---------------------------------------------------------
        ' In layout mode, cannot display
        If (corridorState.Mode = CorridorMode.Layout) Then
            corridorState.LayoutModeDisplayType = CorridorLayoutModeDisplay.General
            corridorState.RecordError(CorridorError.CouldNotSolveInLayoutMode, CorridorErrorLevel.Informational, "", "", False)
            Exit Sub
        End If

        '---------------------------------------------------------

        Dim oParamsPoint As ParamPointCollection
        oParamsPoint = corridorState.ParamsPoint


        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        '---------------------------------------------------------
        ' Create the subassembly points.

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(0 To 4) As Double
        Dim dVertArray(0 To 4) As Double

        dHorzArray(1) = oOrigin.Offset
        dVertArray(1) = oOrigin.Elevation
        Dim oPoint1 As Point
        oPoint1 = corridorPoints.Add(dHorzArray(1) - oOrigin.Offset, dVertArray(1) - oOrigin.Elevation, "")

        dHorzArray(4) = 0.0#
        dVertArray(4) = 0.0#
        If Not oParamsPoint Is Nothing Then
            Dim oParamPoint As ParamPoint = Nothing

            'On Error Resume Next
            'Err.Clear()
            'oParamPoint = oParamsPoint.Item(vMarkedPointName)
            'If Err.Number <> 0 Then
            '   Err.Clear()
            '   Dim sTempMarkedPointName As String
            '   sTempMarkedPointName = vMarkedPointName
            '   RecordError(aeccCorridorErrorNoMarkedPointFound, sTempMarkedPointName, "LinkSlopesBetweenPoints")
            '   Exit Sub
            'End If
            Try
                oParamPoint = oParamsPoint.Item(vMarkedPointName)
            Catch
                Dim sTempMarkedPointName As String
                sTempMarkedPointName = vMarkedPointName
                Utilities.RecordError(corridorState, CorridorError.NoMarkedPointFound, sTempMarkedPointName, "LinkSlopesBetweenPoints")
                Exit Sub
            End Try


            'On Error GoTo ErrorHandler

            If Not oParamPoint Is Nothing Then
                'get markpoint's  x,y and change to local coordinates
                ' note: When created by MarkPoint, oParamPoint.station and .offset is actually world X,Y
                Dim dMarkStation As Double
                Dim dMarkOffset As Double

                Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
                Dim oAlignment As Alignment
                oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                oAlignment.StationOffset(oParamPoint.Station, oParamPoint.Offset, dMarkStation, dMarkOffset)

                dHorzArray(4) = dMarkOffset
                dVertArray(4) = oParamPoint.Elevation
            End If
        End If

        Dim oPoint4 As Point
        oPoint4 = corridorPoints.Add(dHorzArray(4) - oOrigin.Offset, dVertArray(4) - oOrigin.Elevation, "")

        dVertArray(2) = (Abs(dHorzArray(4) - dHorzArray(1)) + dVertArray(1) * vSlope1 + dVertArray(4) * vSlope2 - vDitchWidth) / (vSlope1 + vSlope2)

        '---------------------------------------------------------
        ' Judge whether point2 is on the right hand of point 1.

        If dHorzArray(4) > dHorzArray(1) Then
            dHorzArray(2) = dHorzArray(1) + (dVertArray(2) - dVertArray(1)) * vSlope1
        Else
            dHorzArray(2) = dHorzArray(1) + (dVertArray(1) - dVertArray(2)) * vSlope1
        End If
        Dim oPoint2 As Point
        oPoint2 = corridorPoints.Add(dHorzArray(2) - oOrigin.Offset, dVertArray(2) - oOrigin.Elevation, Codes.DitchIn.Code)
        oPoint2.Codes.TryAdd(Codes.Ditch.Code)


        dVertArray(3) = dVertArray(2)

        If dHorzArray(4) > dHorzArray(1) Then
            dHorzArray(3) = dHorzArray(2) + vDitchWidth
        Else
            dHorzArray(3) = dHorzArray(2) - vDitchWidth
        End If
        Dim oPoint3 As Point
        oPoint3 = corridorPoints.Add(dHorzArray(3) - oOrigin.Offset, dVertArray(3) - oOrigin.Elevation, Codes.RMedDitch.Code)

        '---------------------------------------------------------
        ' Create the subassembly links.

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oPointArray(1) As Point
        Dim oLinkArray(0 To 3) As Link

        '-------------------------------------------------------
        ' Link array.

        oPointArray(0) = oPoint1
        oPointArray(1) = oPoint2
        oLinkArray(1) = oCorridorLinks.Add(oPointArray, Codes.Top.Code) 'L1
        oLinkArray(1).Codes.TryAdd(Codes.Datum.Code)
        oLinkArray(1).Codes.TryAdd(Codes.Slope_Link.Code)

        oPointArray(0) = oPoint2
        oPointArray(1) = oPoint3
        oLinkArray(2) = oCorridorLinks.Add(oPointArray, Codes.Top.Code) 'L2
        oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
        oLinkArray(2).Codes.TryAdd(Codes.Ditch.Code)

        oPointArray(0) = oPoint3
        oPointArray(1) = oPoint4
        oLinkArray(3) = oCorridorLinks.Add(oPointArray, Codes.Top.Code) 'L3
        oLinkArray(3).Codes.TryAdd(Codes.Datum.Code)
        oLinkArray(3).Codes.TryAdd(Codes.Slope_Link.Code)


    End Sub

End Class
