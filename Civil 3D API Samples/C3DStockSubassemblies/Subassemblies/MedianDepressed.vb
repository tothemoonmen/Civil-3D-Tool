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
'          Name: MedianDepressed
'
'   Description: Creating a cross-sectional representation of a depressed median between the
'                attachment point and a previously named marked point. Use the MarkPoint
'                subassembly first if the connecting point has not already been marked.
'
'    Parameters: Name               Type    Optional    Default Value    Description
'                -----------------------------------------------------------------------
'                MarkedPointName    string  yes         none             Marked Point Name
'                Slope1             double  yes         -0.25             Ditch Slope1
'                Slope2             double  yes         -0.25            Ditch Slope2
'                HoleDitchSlopes    long    yes         True             Hole Ditch Slopes
'                DitchWidth         double  yes         2.0              Ditch Width
'
' --------------------------------------------------------------------------

Public Class MedianDepressed
    Inherits SATemplate
    ' Default values for input parameters

    Private Const MarkedPointNameDefault = ""
    Private Const Slope1Default = -0.25
    Private Const Slope2Default = -0.25
    Private Const HoldDitchSlopeDefault = Utilities.ITrue
    Private Const DitchWidthDefault = 2.0#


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

        oParamsString.Add("MarkedPointName", MarkedPointNameDefault)
        oParamsDouble.Add("Slope1", Slope1Default)
        oParamsDouble.Add("Slope2", Slope2Default)
        oParamsLong.Add("HoldDitchSlope", HoldDitchSlopeDefault)
        oParamsDouble.Add("DitchWidth", DitchWidthDefault)
    End Sub

    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

        '---------------------------------------------------------
        ' MedianDepressed dimensions

        Dim vMarkedPointName As String
        Try
            vMarkedPointName = oParamsString.Value("MarkedPointName")
        Catch
            vMarkedPointName = MarkedPointNameDefault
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


        Dim vHoldDitchSlope As Long
        Try
            vHoldDitchSlope = oParamsLong.Value("HoldDitchSlope")
        Catch
            vHoldDitchSlope = HoldDitchSlopeDefault
        End Try


        Dim vDitchWidth As Double
        Try
            vDitchWidth = oParamsDouble.Value("DitchWidth")
        Catch
            vDitchWidth = DitchWidthDefault
        End Try


        If vDitchWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "vDitchWidth", "MedianDepressed")
            vDitchWidth = DitchWidthDefault
        End If

        If corridorState.Mode = CorridorMode.Layout Then
            corridorState.LayoutModeDisplayType = CorridorLayoutModeDisplay.General
            corridorState.RecordError(CorridorError.CouldNotSolveInLayoutMode, CorridorErrorLevel.Informational, "", "", False)
            Exit Sub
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

        If vHoldDitchSlope = Utilities.ITrue Then
            HoldDitchSlope(CStr(vMarkedPointName), Val(vSlope1), Val(vSlope2), Val(vDitchWidth), corridorState)
        Else
            NotHoldDitchSlope(CStr(vMarkedPointName), Val(vSlope1), Val(vSlope2), Val(vDitchWidth), corridorState)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsString.Add("MarkedPointName", vMarkedPointName)
        oParamsLong.Add("HoldDitchSlope", vHoldDitchSlope)
        oParamsDouble.Add("DitchWidth", vDitchWidth)

        Dim dActualSlope1 As Double
        Dim dActualSlope2 As Double
        If vHoldDitchSlope = Utilities.ITrue Then
            dActualSlope1 = vSlope1
            dActualSlope2 = vSlope2
        Else
            Dim corridorPoints As PointCollection
            corridorPoints = corridorState.Points
            ' Note: The point index is 1 4 3 2
            Dim oPointStart As Point = corridorPoints.Item(0)
            Dim oPointLMedDitch As Point = corridorPoints.Item(4)
            Dim oPointRMedDitch As Point = corridorPoints.Item(3)
            Dim oPointEnd As Point = corridorPoints.Item(2)

            dActualSlope1 = (oPointRMedDitch.Elevation - oPointEnd.Elevation) / Math.Abs(oPointRMedDitch.Offset - oPointEnd.Offset)
            dActualSlope2 = (oPointLMedDitch.Elevation - oPointStart.Elevation) / Math.Abs(oPointLMedDitch.Offset - oPointStart.Offset)
        End If
        If sVersion <> Utilities.R2005 Then
            ' Adjust slopes to 1:m format (tangent values).
            dActualSlope1 = 1 / dActualSlope1
            dActualSlope2 = 1 / dActualSlope2
        Else
            'R2005, need not convert
        End If
        oParamsDouble.Add("Slope1", dActualSlope1)
        oParamsDouble.Add("Slope2", dActualSlope2)

    End Sub

    Private Sub HoldDitchSlope(ByVal vMarkedPointName As String, ByVal vSlope1 As Double, ByVal vSlope2 As Double, ByVal vDitchWidth As Double, ByRef corridorState As CorridorState)

        '      1+
        '        +
        '         +
        '          +
        '           +
        '            +                                                + 4
        '             +                                           +
        '              +                                      +
        '               +  SLOPE1                         +
        '                +                            +
        '                 +                       +  SLOPE2
        '                  +                  +
        '                 2 ++++++++++++++++  3
        '
        '
        Dim oLinkPointArray(1) As Point
        Dim oLink As Link

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oParamsPoint As ParamPointCollection
        oParamsPoint = corridorState.ParamsPoint


        '---------------------------------------------------------
        ' Set up projection ray origin

        Dim dHorzArray(0 To 6) As Double
        Dim dVertArray(0 To 6) As Double
        'from 1 to 6 corresponding to P1 to P6
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#
        Dim oPoint1 As Point
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")

        'On Error Resume Next

        'Dim oParamPoint As ParamPoint
        'oParamPoint = oParamsPoint.Item(vMarkedPointName)

        'If oParamPoint Is Nothing Then
        '    If corridorState.Mode = CorridorMode.Layout Then
        '        corridorState.LayoutModeDisplayType = CorridorLayoutModeDisplay.General
        '        corridorState.RecordError(CorridorError.CouldNotSolveInLayoutMode, CorridorErrorLevel.Informational, "", "", False)
        '        Exit Sub
        '    Else
        '        GoTo ErrorHandler
        '    End If
        'End If
        Dim oParamPoint As ParamPoint
        Try
            oParamPoint = oParamsPoint.Item(vMarkedPointName)
        Catch ex As Exception
            Throw
        End Try

        ' On Error GoTo ErrorHandler

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        '---------------------------------------------------------

        'get markpoint's  x,y and change to local coordinates
        ' note: When created by MarkPoint, oParamPoint.station and .offset is actually world X,Y
        Dim dMarkStation As Double
        Dim dMarkOffset As Double
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
        Dim oAlignment As Alignment
        oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
        oAlignment.StationOffset(oParamPoint.Station, oParamPoint.Offset, dMarkStation, dMarkOffset)

        dHorzArray(4) = dMarkOffset - oOrigin.Offset
        dVertArray(4) = oParamPoint.Elevation - oOrigin.Elevation

        Dim oPoint4 As Point
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")

        dVertArray(2) = (Abs(dHorzArray(4) - dHorzArray(1)) + dVertArray(1) * vSlope1 + dVertArray(4) * vSlope2 - vDitchWidth) / (vSlope1 + vSlope2)
        '---------------------------------------------------------
        ' Judge whether point2 is on the right hand of point 1
        If dHorzArray(4) > dHorzArray(1) Then
            dHorzArray(2) = dHorzArray(1) + (dVertArray(2) - dVertArray(1)) * vSlope1
        Else
            dHorzArray(2) = dHorzArray(1) + (dVertArray(1) - dVertArray(2)) * vSlope1
        End If
        Dim oPoint2 As Point
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.LMedDitch.Code)

        dVertArray(3) = dVertArray(2)
        '---------------------------------------------------------
        ' Judge whether point2 is on the right hand of point 1
        If dHorzArray(4) > dHorzArray(1) Then
            dHorzArray(3) = dHorzArray(2) + vDitchWidth
        Else
            dHorzArray(3) = dHorzArray(2) - vDitchWidth
        End If
        Dim oPoint3 As Point
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.RMedDitch.Code)

        '---------------------------------------------------------
        ' Create the subassembly links.

        '-------------------------------------------------------
        ' Link array.

        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'L1
        oLink.Codes.TryAdd(Codes.Datum.Code)
        oLink.Codes.TryAdd(Codes.Median.Code)

        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint3
        oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'L2
        oLink.Codes.TryAdd(Codes.Datum.Code)
        oLink.Codes.TryAdd(Codes.Ditch.Code)

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint4
        oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'L3
        oLink.Codes.TryAdd(Codes.Datum.Code)
        oLink.Codes.TryAdd(Codes.Median.Code)

    End Sub

    Private Sub NotHoldDitchSlope(ByVal vMarkedPointName As String, ByVal vSlope1 As Double, ByVal vSlope2 As Double, ByVal vDitchWidth As Double, ByRef corridorState As CorridorState)
        '                           7
        '      1+++++++++++++++++++++++++++++++++++++++++++++++++++++
        '        +          +      I                                +
        '         +                I    +                           +
        '          +               I               +                +
        '           +              I                          +     +
        '          6 ++++++++++++++++++++++++++++++++++++++++++++++++ 2
        '             +            I                              +
        '              +           I                          +
        '               +  SLOPE1  I                       +
        '                +         I                  +
        '                 +        I              +  SLOPE2
        '                  +       I          +
        '                 4 ++++++++++++++++  3
        '                    +     8     +
        '                     +       +
        '                       +   +
        '                         +
        '                       5
        '
        '
        'On Error GoTo ErrorHandler

        Dim oLinkPointArray(1) As Point
        Dim oLink As Link

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oParamsPoint As ParamPointCollection
        oParamsPoint = corridorState.ParamsPoint


        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        '---------------------------------------------------------
        ' Set up projection ray origin

        Dim dHorzArray(0 To 8) As Double
        Dim dVertArray(0 To 8) As Double

        'from 1 to 6 corresponding to P1 to P6
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        dHorzArray(2) = 0.0#
        dVertArray(2) = 0.0#

        'On Error Resume Next

        Dim oParamPoint As ParamPoint
        Try
            oParamPoint = oParamsPoint.Item(vMarkedPointName)
        Catch ex As Exception
            Throw
        End Try


        ' On Error GoTo ErrorHandler

        '---------------------------------------------------------

        'get markpoint's  x,y and change to local coordinates
        ' note: When created by MarkPoint, oParamPoint.station and .offset is actually world X,Y
        Dim dMarkStation As Double
        Dim dMarkOffset As Double
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
        Dim oAlignment As Alignment
        oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
        oAlignment.StationOffset(oParamPoint.Station, oParamPoint.Offset, dMarkStation, dMarkOffset)
        '---------------------------------------------------------

        dHorzArray(2) = dMarkOffset - oOrigin.Offset
        dVertArray(2) = oParamPoint.Elevation - oOrigin.Elevation

        dHorzArray(7) = (dHorzArray(2) + dHorzArray(1)) / 2
        dVertArray(7) = 0 'we do not care about

        dHorzArray(8) = dHorzArray(7)
        dVertArray(8) = 0 'we do not care about

        If dHorzArray(1) > dHorzArray(2) Then
            dHorzArray(3) = dHorzArray(8) - vDitchWidth / 2
            dHorzArray(4) = dHorzArray(8) + vDitchWidth / 2
        Else
            dHorzArray(3) = dHorzArray(8) + vDitchWidth / 2
            dHorzArray(4) = dHorzArray(8) - vDitchWidth / 2
        End If

        'hold the lower elevation slope
        If dVertArray(2) <= dVertArray(1) Then
            'keep slope2
            dVertArray(3) = Abs(dHorzArray(3) - dHorzArray(2)) / vSlope2 + dVertArray(2)
            dVertArray(4) = dVertArray(3)
        Else
            'keep slope1
            dVertArray(4) = Abs(dHorzArray(4) - dHorzArray(1)) / vSlope1 + dVertArray(1)
            dVertArray(3) = dVertArray(4)
        End If


        corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.RMedDitch.Code)
        corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.LMedDitch.Code)

        'add points & Links
        oLinkPointArray(0) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        oLinkPointArray(1) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'L1
        oLink.Codes.TryAdd(Codes.Datum.Code)
        oLink.Codes.TryAdd(Codes.Median.Code)

        oLinkPointArray(0) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        oLinkPointArray(1) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'L2
        oLink.Codes.TryAdd(Codes.Datum.Code)
        oLink.Codes.TryAdd(Codes.Ditch.Code)

        oLinkPointArray(0) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        oLinkPointArray(1) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        oLink = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code) 'L3
        oLink.Codes.TryAdd(Codes.Datum.Code)
        oLink.Codes.TryAdd(Codes.Median.Code)

    End Sub

End Class
