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




Public Class BasicCurbAndGutter
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: BasicCurbAndGutter
    '
    '   Description: Creates a simple cross-sectional representation of a corridor
    '                curb and gutter composed of a single closed shape.  Attachment
    '                origin is at top, most inside point of the gutter.
    '
    ' Logical Names: <none>
    '
    '    Parameters: Name         Type    Optional    Default Value    Description
    '                --------------------------------------------------------------
    '                Side         long    no          Right           specifies side to place SA on
    '                GutterWidth  double  no          1.5              gutter width
    '                GutterSlope  double  no          -6%              gutter slope
    '                CurbHeight   double  no          0.75             curb height from bottom of gutter
    '                CurbWidth    double  no          0.5              top of curb width
    '                CurbDepth    double  no          1.5              depth of back of curb
    '                InsertionPoint long  no          ITrue(Gutter Edge)  Specifies insertion point of the curb and gutter
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDef = Utilities.Right
    Private Const GutterWidthDef = 1.5               '18 inches
    Private Const GutterSlopeDef = -0.06             '3/4 inch per foot
    Private Const CurbHeightDef = 0.75               '9 inches
    Private Const CurbWidthDef = 0.5                 '6 inches
    Private Const CurbDepthDef = 1.5                 '18 inches
    Private Const GutterEdge = Utilities.ITrue    'Gutter Edge

    ' --------------------------------------------------------------------------
    ' Constant offset amount to make side non-vertical so DTM engine can model
    Private Const c_dMakeNonVertical = 0.0417            ' 0.5 inches



    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        paramsLong.Add(Utilities.Side, SideDef)
        paramsLong.Add("InsertionPoint", GutterEdge)
        paramsDouble.Add("GutterWidth", GutterWidthDef)
        paramsDouble.Add("GutterSlope", GutterSlopeDef)
        paramsDouble.Add("CurbHeight", CurbHeightDef)
        paramsDouble.Add("CurbWidth", CurbWidthDef)
        paramsDouble.Add("CurbDepth", CurbDepthDef)



    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the BasicCurbAndGutter
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' flip about Y-axis

        Dim side As Long
        Try
            side = paramsLong.Value(Utilities.Side)
        Catch
            side = SideDef
        End Try

        Dim flip As Double
        flip = 1.0#
        If side = Utilities.Left Then
            flip = -1.0#
        End If

        '---------------------------------------------------------
        ' insertion point
        Dim insertionPt As Long
        Try
            insertionPt = paramsLong.Value("InsertionPoint")
        Catch
            insertionPt = GutterEdge
        End Try

        Dim isGutterEdge As Boolean
        If insertionPt = Utilities.ITrue Then
            isGutterEdge = True
        Else
            isGutterEdge = False
        End If

        '---------------------------------------------------------
        ' CurbAndGutter dimensions

        Dim gutterWidth As Double
        Try
            gutterWidth = paramsDouble.Value("GutterWidth")
        Catch
            gutterWidth = GutterWidthDef
        End Try

        Dim gutterSlope As Double
        Try
            gutterSlope = paramsDouble.Value("GutterSlope")
        Catch
            gutterSlope = GutterSlopeDef
        End Try

        Dim curbHeight As Double
        Try
            curbHeight = paramsDouble.Value("CurbHeight")
        Catch
            curbHeight = CurbHeightDef
        End Try

        Dim curbWidth As Double
        Try
            curbWidth = paramsDouble.Value("CurbWidth")
        Catch
            curbWidth = CurbWidthDef
        End Try

        Dim curbDepth As Double
        Try
            curbDepth = paramsDouble.Value("CurbDepth")
        Catch
            curbDepth = CurbDepthDef
        End Try

        '-----------------------------------------------------
        ' Check the value of input parameters
        If gutterWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Gutter width", "BasicCurbAndGutter")
            gutterWidth = GutterWidthDef
        End If

        If curbHeight <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Curb height", "BasicCurbAndGutter")
            curbHeight = CurbHeightDef
        End If

        If curbWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Curb width", "BasicCurbAndGutter")
            curbWidth = CurbWidthDef
        End If

        If curbDepth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Curb depth", "BasicCurbAndGutter")
            curbDepth = CurbDepthDef
        End If

        If curbDepth <= curbHeight Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Curb depth", "BasicCurbAndGutter")
            curbDepth = 2.0# * curbHeight
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert %slope to tangent value
            gutterSlope = gutterSlope / 100
        End If

        '-------------------------------------------------
        ' Update the value according to side
        If side = Utilities.Left Then
            gutterWidth = -1.0# * gutterWidth
        End If

        If side = Utilities.Left Then
            curbWidth = -1.0# * curbWidth
        End If

        '---------------------------------------------------------
        ' Create the subassembly points

        '------------------------------------

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim x As Double
        Dim y As Double

        x = 0.0#
        y = 0.0#
        Dim pointArray(0 To 5) As Point

        If isGutterEdge Then
            pointArray(0) = corridorPoints.Add(x, y, Codes.Flange.Code)

            x = gutterWidth
            y = Math.Abs(gutterWidth) * gutterSlope
            pointArray(1) = corridorPoints.Add(x, y, Codes.Flowline_Gutter.Code)

            x = x + (flip * c_dMakeNonVertical)
            y = y + curbHeight
            pointArray(2) = corridorPoints.Add(x, y, Codes.TopCurb.Code)

            x = x + curbWidth
            pointArray(3) = corridorPoints.Add(x, y, Codes.BackCurb.Code)

            x = x - flip * 0.001
            y = y - curbDepth
            pointArray(4) = corridorPoints.Add(x, y, "")

            x = 0.0#
            pointArray(5) = corridorPoints.Add(x, y, "")
        Else
            pointArray(3) = corridorPoints.Add(x, y, Codes.BackCurb.Code)
            y = y - curbDepth
            pointArray(4) = corridorPoints.Add(x, y, "")

            x = curbWidth
            y = 0
            pointArray(2) = corridorPoints.Add(x, y, Codes.TopCurb.Code)

            x = x + (c_dMakeNonVertical * flip)
            y = y - curbHeight
            pointArray(1) = corridorPoints.Add(x, y, Codes.Flowline_Gutter.Code)

            x = x + gutterWidth
            y = y - Math.Abs(gutterWidth) * gutterSlope
            pointArray(0) = corridorPoints.Add(x, y, Codes.Flange.Code)

            x = x - flip * 0.001
            y = pointArray(4).Elevation
            pointArray(5) = corridorPoints.Add(x, y, "")
        End If


        '---------------------------------------------------------
        ' Create the subassembly links

        Dim corridorLinks As LinkCollection
        corridorLinks = corridorState.Links

        Dim linkPointArray(1) As Point
        Dim linkArray(5) As Link

        linkPointArray(0) = pointArray(0)
        linkPointArray(1) = pointArray(1)
        linkArray(0) = corridorLinks.Add(linkPointArray, Codes.Top.Code)
        If Not String.IsNullOrEmpty(Codes.Curb.Code) Then
            linkArray(0).Codes.TryAdd(Codes.Curb.Code)
        End If

        linkPointArray(0) = pointArray(1)
        linkPointArray(1) = pointArray(2)
        linkArray(1) = corridorLinks.Add(linkPointArray, Codes.Top.Code)
        If Not String.IsNullOrEmpty(Codes.Curb.Code) Then
            linkArray(1).Codes.TryAdd(Codes.Curb.Code)
        End If

        linkPointArray(0) = pointArray(2)
        linkPointArray(1) = pointArray(3)
        linkArray(2) = corridorLinks.Add(linkPointArray, Codes.Top.Code)
        If Not String.IsNullOrEmpty(Codes.Curb.Code) Then
            linkArray(2).Codes.TryAdd(Codes.Curb.Code)
        End If

        linkPointArray(0) = pointArray(3)
        linkPointArray(1) = pointArray(4)
        linkArray(3) = corridorLinks.Add(linkPointArray, "")
        If Not String.IsNullOrEmpty("") Then
            linkArray(3).Codes.TryAdd("")
        End If

        linkPointArray(0) = pointArray(4)
        linkPointArray(1) = pointArray(5)
        linkArray(4) = corridorLinks.Add(linkPointArray, Codes.Datum.Code)
        If Not String.IsNullOrEmpty("") Then
            linkArray(4).Codes.TryAdd("")
        End If

        linkPointArray(0) = pointArray(5)
        linkPointArray(1) = pointArray(0)
        linkArray(5) = corridorLinks.Add(linkPointArray, "")
        If Not String.IsNullOrEmpty("") Then
            linkArray(5).Codes.TryAdd("")
        End If

        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        ' create closed shaped from links 1 through 6

        corridorShapes.Add(linkArray, Codes.Curb.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsLong.Add(Utilities.Side, side)
        paramsLong.Add("InsertionPoint", insertionPt)
        paramsDouble.Add("GutterWidth", Math.Abs(gutterWidth))
        paramsDouble.Add("CurbHeight", Math.Abs(curbHeight))
        paramsDouble.Add("CurbWidth", Math.Abs(curbWidth))
        paramsDouble.Add("CurbDepth", Math.Abs(curbDepth))
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert tangent value to %slope
            gutterSlope = gutterSlope * 100
        End If
        paramsDouble.Add("GutterSlope", gutterSlope)

    End Sub

End Class
