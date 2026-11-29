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






Public Class MedianRaisedConstantSlope
    Inherits SATemplate
    '          Name: MedianRaisedConstantSlope
    '
    '   Description: The MedianRaisedConstantSlope subassembly is a general purpose utility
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
    '




    Private Const MarkedPointDefault = "NONE"
    Private Const DepthDefault = 0.333

    Private Const MedianOffsetDefault = 12 ' used in layout mode


    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        paramsString.Add("MarkedPoint", MarkedPointDefault)
        paramsDouble.Add("Depth", DepthDefault)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the MedianRaisedConstantSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        Dim vMarkedPoint As String
        Try
            vMarkedPoint = oParamsString.Value("MarkedPoint")
        Catch
            vMarkedPoint = MarkedPointDefault
        End Try
        vMarkedPoint = UCase(vMarkedPoint)

        Dim vDepth As Double
        Try
            vDepth = oParamsDouble.Value("Depth")
        Catch
            vDepth = DepthDefault
        End Try

        If vDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Depth", "MedianRaisedConstantSlope")
            vDepth = DepthDefault
        End If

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

        Dim oAlignment As Alignment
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
                Utilities.RecordError(corridorState, CorridorError.NoMarkedPointFound, sTempMarkedPoint, "MedianRaisedConstantSlope")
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

        Dim dHorzArray(3) As Double
        Dim dVertArray(3) As Double

        dHorzArray(0) = 0
        dVertArray(0) = 0
        dHorzArray(1) = dMedianOffset
        dVertArray(1) = dMedianElevation
        dHorzArray(2) = dHorzArray(0)
        dVertArray(2) = dVertArray(0) - vDepth
        dHorzArray(3) = dHorzArray(1)
        dVertArray(3) = dVertArray(1) - vDepth

        Dim oPointArray(3) As IPoint
        oPointArray(0) = corridorPoints.Add(dHorzArray(0), dVertArray(0), "")
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")

        Dim oLinkArray(3) As Link
        Dim oTempPointArray(1) As IPoint

        '-------------------------------------------------------
        ' Link array
        oTempPointArray(0) = oPointArray(0)
        oTempPointArray(1) = oPointArray(1)
        oLinkArray(0) = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L1
        oLinkArray(0).Codes.TryAdd(Codes.Median.Code)

        oTempPointArray(0) = oPointArray(1)
        oTempPointArray(1) = oPointArray(3)
        oLinkArray(1) = oCorridorLinks.Add(oTempPointArray, "") 'L2

        oTempPointArray(0) = oPointArray(3)
        oTempPointArray(1) = oPointArray(2)
        oLinkArray(2) = oCorridorLinks.Add(oTempPointArray, Codes.Datum.Code) 'L3

        oTempPointArray(0) = oPointArray(2)
        oTempPointArray(1) = oPointArray(0)
        oLinkArray(3) = oCorridorLinks.Add(oTempPointArray, "") 'L4

        corridorShapes.Add(oLinkArray, Codes.Median.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsString.Add("MarkedPoint", vMarkedPoint)
        oparamsDouble.Add("Depth", vDepth)

    End Sub

End Class
