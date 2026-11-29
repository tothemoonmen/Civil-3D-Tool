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





Public Class BasicBarrier
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: BasicBarrier
    '
    '   Description: Creates a simple cross-sectional representation of a corridor
    '                jersey barrier composed of a single closed shape.  Attachment origin
    '                is at bottom, middle portion of barrier.
    '
    ' Logical Names: <none>
    '
    '    Parameters: Name                               Type    Optional    Default Value    Description
    '                -------------------------------------------------------------------------------------
    '                TopWidth                           double  no          0.5              top width of barrier
    '                MiddleWidth                        double  no          0.75             middle width of barrier
    '                CurbWidth                          double  no          1.9              Width of barrier at the top of curb
    '                BottomWidth                        double  no          2.0              bottom width of barrier
    '                TopHeight                          double  no          3.0              top height of barrier
    '                MiddleHeight                       double  no          1.5              middle height of barrier
    '                CurbHeight                         double  no          0.25             curb height of barrier
    '
    ' --------------------------------------------------------------------------

    ' Default values for input parameters
    Private Const TopWidthDef = 0.5
    Private Const MiddleWidthDef = 0.75
    Private Const CurbWidthDef = 1.9
    Private Const BottomWidthDef = 2.0#
    Private Const TopHeightDef = 3.0#
    Private Const MiddleHeightDef = 1.5
    Private Const CurbHeightDef = 0.25

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        paramsDouble.Add("TopWidth", TopWidthDef)
        paramsDouble.Add("MiddleWidth", MiddleWidthDef)
        paramsDouble.Add("CurbWidth", CurbWidthDef)
        paramsDouble.Add("BottomWidth", BottomWidthDef)
        paramsDouble.Add("TopHeight", TopHeightDef)
        paramsDouble.Add("MiddleHeight", MiddleHeightDef)
        paramsDouble.Add("CurbHeight", CurbHeightDef)

    End Sub

    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '---------------------------------------------------------
        ' Barrier dimensions

        Dim topWidth As Double
        Try
            topWidth = paramsDouble.Value("TopWidth")
        Catch
            topWidth = TopWidthDef
        End Try

        Dim middleWidth As Double
        Try
            middleWidth = paramsDouble.Value("MiddleWidth")
        Catch
            middleWidth = MiddleWidthDef
        End Try

        Dim curbWidth As Double
        Try
            curbWidth = paramsDouble.Value("CurbWidth")
        Catch
            curbWidth = CurbWidthDef
        End Try

        Dim bottomWidth As Double
        Try
            bottomWidth = paramsDouble.Value("BottomWidth")
        Catch
            bottomWidth = BottomWidthDef
        End Try

        Dim topHeight As Double
        Try
            topHeight = paramsDouble.Value("TopHeight")
        Catch
            topHeight = TopHeightDef
        End Try

        Dim middleHeight As Double
        Try
            middleHeight = paramsDouble.Value("MiddleHeight")
        Catch
            middleHeight = MiddleHeightDef
        End Try

        Dim curbHeight As Double
        Try
            curbHeight = paramsDouble.Value("CurbHeight")
        Catch
            curbHeight = CurbHeightDef
        End Try

        '--------------------------------------------------------
        ' Check the value of input parameters
        If topWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Top width", "BasicBarrier")
            topWidth = TopWidthDef
        End If

        If middleWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Middle width", "BasicBarrier")
            middleWidth = MiddleWidthDef
        End If

        If curbWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Curb width", "BasicBarrier")
            curbWidth = CurbWidthDef
        End If

        If bottomWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Bottom width", "BasicBarrier")
            bottomWidth = BottomWidthDef
        End If

        If topHeight <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Top Height", "BasicBarrier")
            topHeight = TopHeightDef
        End If

        If middleHeight <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Middle height", "BasicBarrier")
            middleHeight = MiddleHeightDef
        End If

        If middleHeight >= topHeight Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Middle height", "BasicBarrier")
            middleHeight = topHeight / 2.0#
        End If

        If curbHeight <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Curb Height", "BasicBarrier")
            curbHeight = CurbHeightDef
        End If

        If curbHeight >= middleHeight Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Curb Height", "BasicBarrier")
            curbHeight = middleHeight / 4.0#
        End If

        '---------------------------------------------------------
        ' Create the subassembly points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        '------------------------------------

        Dim pointArray(7) As Point

        Dim x As Double
        Dim y As Double

        x = 0.0#
        y = 0.0#

        x = 0.5 * bottomWidth
        pointArray(0) = corridorPoints.Add(x, y, Codes.Barrier.Code)

        x = 0.5 * curbWidth
        y = curbHeight
        pointArray(1) = corridorPoints.Add(x, y, Codes.Barrier.Code)

        x = 0.5 * middleWidth
        y = middleHeight
        pointArray(2) = corridorPoints.Add(x, y, Codes.Barrier.Code)

        x = 0.5 * topWidth
        y = topHeight
        pointArray(3) = corridorPoints.Add(x, y, Codes.Barrier.Code)

        x = -x
        pointArray(4) = corridorPoints.Add(x, y, Codes.Barrier.Code)

        x = -0.5 * middleWidth
        y = middleHeight
        pointArray(5) = corridorPoints.Add(x, y, Codes.Barrier.Code)

        x = -0.5 * curbWidth
        y = curbHeight
        pointArray(6) = corridorPoints.Add(x, y, Codes.Barrier.Code)

        x = -0.5 * bottomWidth
        y = 0.0#
        pointArray(7) = corridorPoints.Add(x, y, Codes.Barrier.Code)


        '---------------------------------------------------------
        ' Create the subassembly links

        Dim corridorLinks As LinkCollection
        corridorLinks = corridorState.Links

        Dim linkArray(1) As Link
        linkArray(0) = corridorLinks.Add(pointArray, Codes.Barrier.Code)

        Dim pointsBottom(1) As Point
        pointsBottom(0) = pointArray(7)
        pointsBottom(1) = pointArray(0)
        linkArray(1) = corridorLinks.Add(pointsBottom, Codes.Barrier.Code)


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes


        corridorShapes.Add(linkArray, Codes.Barrier.Code)


        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsDouble.Add("TopWidth", topWidth)
        paramsDouble.Add("MiddleWidth", middleWidth)
        paramsDouble.Add("CurbWidth", curbWidth)
        paramsDouble.Add("BottomWidth", bottomWidth)
        paramsDouble.Add("TopHeight", topHeight)
        paramsDouble.Add("MiddleHeight", middleHeight)
        paramsDouble.Add("CurbHeight", curbHeight)

    End Sub

End Class
