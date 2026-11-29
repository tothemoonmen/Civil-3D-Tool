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






Public Class MedianRaisedWithCrown
    Inherits SATemplate
    '          Name: MedianRaisedWithCrown
    '
    '   Description: The MedianRaisedWithCrown subassembly is a general purpose utility
    '                to connect a link from the attachment point to a previously named marked point.
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '
    '
    '    Parameters: Name              Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                MarkedPoint       string   no         NONE             Name of the marked point to connect to.
    '                Depth             double   no         0.333            depth of the median cap
    '                Slope1UseSuperelevation   long no     0                Specifies to use superelevation slope for median towards crown point.   Sring (a) No, (b) Lane Slope, (c) Shoulder Slope   No
    '                Slope1Default     double   no         -0.02            Specifies default value of slope 1, if superelevation slope is not specified. Numeric, Grade Type -2%
    '                Slope2UseSuperelevation   long no     0                Specifies to use superelevation slope for median towards crown point.   Sring (a) No, (b) Lane Slope, (c) Shoulder Slope   No
    '                Slope2Default     double   no         -0.02            Specifies default value of slope 2, if superelevation slope is not specified. Numeric, Grade Type -2%


    Private Const MarkedPointDefault = "NONE"
    Private Const DepthDefault = 0.333
    Private Const Slope1UseSuperelevation = 0
    Private Const Slope1Default = -0.02
    Private Const Slope2UseSuperelevation = 0
    Private Const Slope2Default = -0.02

    Private Const MedianOffsetDefault = 12 ' used in layout mode


    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsString.Add("MarkedPoint", MarkedPointDefault)
        oParamsDouble.Add("Depth", DepthDefault)
        oParamsLong.Add("Slope1UseSuperelevation", Slope1UseSuperelevation)
        oParamsDouble.Add("Slope1Default", Slope1Default)
        oParamsLong.Add("Slope2UseSuperelevation", Slope2UseSuperelevation)
        oParamsDouble.Add("Slope2Default", Slope2Default)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the MedianRaisedWithCrown
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong
        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

        Dim vMarkedPoint As String
        Try
            vMarkedPoint = oParamsString.Value("MarkedPoint")
        Catch
            vMarkedPoint = MarkedPointDefault
        End Try
        vMarkedPoint = UCase(vMarkedPoint)

        Dim vDepth As String
        Try
            vDepth = oParamsDouble.Value("Depth")
        Catch
            vDepth = DepthDefault
        End Try

        If vDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Depth", "MedianRaisedWithCrown")
            vDepth = DepthDefault
        End If

        Dim vSlope1UseSuperelevation As Integer
        Try
            vSlope1UseSuperelevation = oParamsLong.Value("Slope1UseSuperelevation")
        Catch
            vSlope1UseSuperelevation = Slope1UseSuperelevation
        End Try


        Dim vSlope1Default As Double
        Try
            vSlope1Default = oParamsDouble.Value("Slope1Default")
        Catch
            vSlope1Default = Slope1Default
        End Try


        Dim vSlope2UseSuperelevation As Integer
        Try
            vSlope2UseSuperelevation = oParamsLong.Value("Slope2UseSuperelevation")
        Catch
            vSlope2UseSuperelevation = Slope2UseSuperelevation
        End Try


        Dim vSlope2Default As Double
        Try
            vSlope2Default = oParamsDouble.Value("Slope2Default")
        Catch
            vSlope2Default = Slope2Default
        End Try


        'On Error GoTo ErrorHandler


        '    '---------------------------------------------------------
        '    ' In layout mode, cannot display
        '    If (corridorState.Mode = aeccCorridorModeLayout) Then
        '        corridorState.LayoutModeDisplayType = AeccCorridorLayoutModeDisplay.aeccCorridorLayoutModeDisplayGeneral
        '        corridorState.RecordError AeccCorridorError.aeccCorridorErrorCouldNotSolveInLayoutMode
        '        Exit Sub
        '    End If


        'On Error GoTo ErrorHandler

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        Dim dMedianOffset As Double     'offset from marked point to attachment point
        Dim dMedianElevation As Double  'elevation from marked point to attachment point

        If (corridorState.Mode = CorridorMode.Layout) Then
            dMedianOffset = MedianOffsetDefault
            dMedianElevation = 0
        Else
            oAlignment = HostApplicationServices.WorkingDatabase.TransactionManager.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            'On Error Resume Next
            Dim oMarkedPoint As ParamPoint
            Try
                oMarkedPoint = Utilities.GetMarkedPoint(CStr(vMarkedPoint), corridorState)
            Catch
                Dim sTempMarkedPoint As String
                sTempMarkedPoint = vMarkedPoint
                Utilities.RecordError(corridorState, CorridorError.NoMarkedPointFound, sTempMarkedPoint, "MedianRaisedWithCrown")
                Exit Sub
            End Try

            'On Error GoTo ErrorHandler

            'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
            Dim dMarkStation As Double
            Dim dMarkOffset As Double
            Dim dMarkElevation As Double

            oAlignment.StationOffset(oMarkedPoint.Station, oMarkedPoint.Offset, dMarkStation, dMarkOffset)
            dMarkElevation = oMarkedPoint.Elevation

            dMedianOffset = dMarkOffset - oOrigin.Offset
            dMedianElevation = dMarkElevation - oOrigin.Elevation
        End If

        Dim dSlope1 As Double
        dSlope1 = vSlope1Default
        Dim dSlope2 As Double
        dSlope2 = vSlope2Default
        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)

        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                If nVersion < 2012 Then
                    If vSlope1UseSuperelevation = 1 Then
                        dSlope1 = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    ElseIf vSlope1UseSuperelevation = 2 Then
                        dSlope1 = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    ElseIf vSlope1UseSuperelevation = 3 Then
                        dSlope1 = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    End If
                Else
                    If vSlope1UseSuperelevation = 1 Then
                        dSlope1 = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    ElseIf vSlope1UseSuperelevation = 2 Then
                        dSlope1 = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True)
                    End If
                End If
            Catch
            End Try

            Try
                If nVersion < 2012 Then
                    If vSlope2UseSuperelevation = 1 Then
                        dSlope2 = Utilities.GetSlope("LO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    ElseIf vSlope2UseSuperelevation = 2 Then
                        dSlope2 = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    ElseIf vSlope2UseSuperelevation = 3 Then
                        dSlope2 = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    End If
                Else
                    If vSlope2UseSuperelevation = 1 Then
                        dSlope2 = Utilities.GetSlope("LI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    ElseIf vSlope2UseSuperelevation = 2 Then
                        dSlope2 = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False)
                    End If
                End If
            Catch
            End Try
        End If

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '---------------------------------------------------------------------
        ' compute all points' coordinate

        Dim dHorzArray(5) As Double
        Dim dVertArray(5) As Double

        dHorzArray(0) = 0
        dVertArray(0) = 0
        dHorzArray(1) = (-dSlope2 * dMedianOffset + dMedianElevation) / (-dSlope1 - dSlope2)
        dVertArray(1) = -dSlope1 * dHorzArray(1)
        dHorzArray(2) = dMedianOffset
        dVertArray(2) = dMedianElevation
        dHorzArray(3) = dHorzArray(0)
        dVertArray(3) = dVertArray(0) - vDepth
        dHorzArray(4) = dHorzArray(1)
        dVertArray(4) = dVertArray(1) - vDepth
        dHorzArray(5) = dHorzArray(2)
        dVertArray(5) = dVertArray(2) - vDepth

        'The median point should be in the middle between attached point and mark point
        If dHorzArray(1) < 0.0 Or dHorzArray(1) > dMedianOffset Then
            Utilities.RecordError(corridorState, CorridorError.NoLinkIntersectFound, "Median point is no solution.", "MedianRaisedWithCrown")
            Exit Sub
        End If

        Dim oPointArray(5) As IPoint
        oPointArray(0) = corridorPoints.Add(dHorzArray(0), dVertArray(0), "")
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.Median.Code)
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        oPointArray(5) = corridorPoints.Add(dHorzArray(5), dVertArray(5), "")

        Dim oLinkArray(5) As Link
        Dim oTempPointArray(1) As IPoint

        '-------------------------------------------------------
        ' Link array
        oTempPointArray(0) = oPointArray(0)
        oTempPointArray(1) = oPointArray(1)
        oLinkArray(0) = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L1
        oLinkArray(0).Codes.TryAdd(Codes.Median.Code)

        oTempPointArray(0) = oPointArray(1)
        oTempPointArray(1) = oPointArray(2)
        oLinkArray(1) = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L2
        oLinkArray(1).Codes.TryAdd(Codes.Median.Code)

        oTempPointArray(0) = oPointArray(2)
        oTempPointArray(1) = oPointArray(5)
        oLinkArray(2) = oCorridorLinks.Add(oTempPointArray, "") 'L6

        oTempPointArray(0) = oPointArray(5)
        oTempPointArray(1) = oPointArray(4)
        oLinkArray(3) = oCorridorLinks.Add(oTempPointArray, Codes.Datum.Code) 'L4

        oTempPointArray(0) = oPointArray(4)
        oTempPointArray(1) = oPointArray(3)
        oLinkArray(4) = oCorridorLinks.Add(oTempPointArray, Codes.Datum.Code) 'L3

        oTempPointArray(0) = oPointArray(3)
        oTempPointArray(1) = oPointArray(0)
        oLinkArray(5) = oCorridorLinks.Add(oTempPointArray, "") 'L5

        corridorShapes.Add(oLinkArray, Codes.Median.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsString.Add("MarkedPoint", vMarkedPoint)
        oParamsDouble.Add("Depth", vDepth)
        oParamsLong.Add("Slope1UseSuperelevation", vSlope1UseSuperelevation)
        oParamsDouble.Add("Slope1Default", vSlope1Default)
        oParamsLong.Add("Slope2UseSuperelevation", vSlope2UseSuperelevation)
        oParamsDouble.Add("Slope2Default", vSlope2Default)

    End Sub

End Class
