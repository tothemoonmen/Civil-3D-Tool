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




Public Class BasicCurb
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: BasicCurb
    '
    '   Description: Creates a simple cross-sectional representation of a corridor
    '                curb composed of a single closed shape.  Attachment origin
    '                is at top, most inside portion of curb.
    '
    ' Logical Names: <none>
    '
    '    Parameters: Name         Type     Optional    Default Value    Description
    '                --------------------------------------------------------------
    '                Side         long     no          Right         specifies side to place SA on
    '                Width        double   no          0.75             width of curb
    '                Depth        double   no          1.5              depth of curb
    '                AttachmentPt long     no          ITrue(front face) Specifies the attachment point of the curb.
    '                depthBelow   double   no          1.0              Specifies depth of the curb below inside attachment point.
    '                backHeight   double   no          0.0              Specifies exposed height of the back face of curb.
    '                Deflection   double(degree) no    0.0              Specifies deflection of fornt face of the curb. Specify 0 degrees for vertical face
    '                ApplyDeflection long  no          ITrue(Apply)   Sets top of curb perpendicular to front face of the curb
    ' *************************************************************************

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDefault = Utilities.Right
    Private Const CurbWidthDefault = 0.75  '9 inches
    Private Const CurbDepthDefault = 1.5   '18 inches
    Private Const FrontFaceDefault = Utilities.ITrue
    Private Const DepthBelowDefault = 1.0#
    Private Const BackHeightDefault = 0.0#
    Private Const Deflection = 0.0#
    Private Const ApplyDeflection = Utilities.ITrue

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        paramsLong.Add(Utilities.Side, SideDefault)
        paramsLong.Add("AttachmentPoint", FrontFaceDefault)
        paramsLong.Add("TopApplyDeflection", ApplyDeflection)
        paramsDouble.Add("Width", CurbWidthDefault)
        paramsDouble.Add("Depth", CurbDepthDefault)
        paramsDouble.Add("DepthBelow", DepthBelowDefault)
        paramsDouble.Add("BackHeight", BackHeightDefault)
        paramsDouble.Add("Deflection", Deflection)



    End Sub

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
            side = SideDefault
        End Try

        Dim flip As Double
        flip = 1.0#
        If side = Utilities.Left Then
            flip = -1.0#
        End If

        '---------------------------------------------------------
        'Curb AttatchmentPoint
        Dim attPt As Long
        Try
            attPt = paramsLong.Value("AttachmentPoint")
        Catch
            attPt = FrontFaceDefault
        End Try

        Dim isFrontFace As Boolean
        If attPt = Utilities.ITrue Then
            isFrontFace = True
        Else
            isFrontFace = False
        End If

        '----------------------------------------------------------
        'Curb face deflection and specify if applying deflection to top curb 

        Dim deflectionDegree As Double
        Try
            deflectionDegree = paramsDouble.Value("Deflection")
        Catch
            deflectionDegree = Deflection
        End Try

        If deflectionDegree < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Deflection", "BasicCurb")
            deflectionDegree = 0.0#
        ElseIf deflectionDegree > Utilities.PI / 2.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Deflection", "BasicCurb")
            deflectionDegree = Utilities.PI / 2.0#
        End If

        Dim dDeflectionDegree As Double
        dDeflectionDegree = deflectionDegree

        Dim applyDeflection As Long
        Try
            applyDeflection = paramsLong.Value("TopApplyDeflection")
        Catch
            applyDeflection = applyDeflection
        End Try

        Dim isTopDeflection As Boolean
        If applyDeflection = Utilities.ITrue Then
            isTopDeflection = True
        Else
            isTopDeflection = False
        End If

        '---------------------------------------------------------
        ' Curb dimensions

        Dim width As Double
        Try
            width = paramsDouble.Value("Width")
        Catch
            width = CurbWidthDefault
        End Try

        If width <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Width", "BasicCurb")
            width = CurbWidthDefault
        End If

        Dim depth As Double
        Try
            depth = paramsDouble.Value("Depth")
            If depth <= 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Depth", "BasicCurb")
                depth = CurbDepthDefault
            End If
        Catch
            depth = CurbDepthDefault
        End Try



        Dim depthBelow As Double
        Try
            depthBelow = paramsDouble.Value("DepthBelow")
            If depthBelow < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DepthBelow", "BasicCurb")
                depthBelow = CurbDepthDefault
            End If
        Catch
            depthBelow = DepthBelowDefault
        End Try

        If depthBelow > depth Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "DepthBelow", "BasicCurb")
            depthBelow = depth
        End If

        Dim backHeight As Double
        Try
            backHeight = paramsDouble.Value("BackHeight")
            If backHeight < 0 Then
                Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BackHeight", "BasicCurb")
                backHeight = BackHeightDefault
            End If
        Catch
            backHeight = BackHeightDefault
        End Try

        If backHeight > depth Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "BackHeight", "BasicCurb")
            backHeight = depth
        End If


        '---------------------------------------------------------
        ' Create the subassembly points

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        '----------------------------------------------------------

        Dim x As Double
        Dim y As Double
        Dim tempX As Double
        Dim tempY As Double

        Dim point1 As Point
        Dim point2 As Point
        Dim point3 As Point
        Dim point4 As Point

        x = 0
        y = 0
        If isFrontFace = True Then
            tempX = x
            tempY = y

            If dDeflectionDegree > 0.00001 Then
                x = x - flip * depthBelow * Math.Sin(dDeflectionDegree)
                y = y - depthBelow * Math.Cos(dDeflectionDegree)
                point1 = corridorPoints.Add(x, y, Codes.BottomCurb.Code)
                x = x + flip * depth * Math.Sin(dDeflectionDegree)
                y = y + depth * Math.Cos(dDeflectionDegree)
                point2 = corridorPoints.Add(x, y, Codes.TopCurb.Code)
            Else
                x = x - flip * 0.001 * depthBelow / depth
                y = y - depthBelow
                point1 = corridorPoints.Add(x, y, Codes.BottomCurb.Code)
                x = x + flip * 0.001
                y = y + depth
                point2 = corridorPoints.Add(x, y, Codes.TopCurb.Code)
            End If

            If isTopDeflection = True Then
                x = point2.Offset + flip * width * Math.Cos(dDeflectionDegree)
                y = point2.Elevation - width * Math.Sin(dDeflectionDegree)
                point3 = corridorPoints.Add(x, y, Codes.BackCurb.Code)
                x = point1.Offset + flip * width * Math.Cos(dDeflectionDegree)
                y = point1.Elevation - width * Math.Sin(dDeflectionDegree)
                point4 = corridorPoints.Add(x, y, "")
            Else
                x = point2.Offset + flip * width
                y = point2.Elevation
                point3 = corridorPoints.Add(x, y, Codes.BackCurb.Code)
                x = point1.Offset + flip * width
                y = point1.Elevation
                point4 = corridorPoints.Add(x, y, "")
            End If

            corridorPoints.Add(tempX, tempY, "")

            x = point3.Offset + (point4.Offset - point3.Offset) * backHeight / depth
            y = point3.Elevation + (point4.Elevation - point3.Elevation) * backHeight / depth
            corridorPoints.Add(x, y, "")
        Else
            tempX = x
            tempY = y

            If dDeflectionDegree > 0.00001 Then
                x = x + flip * backHeight * Math.Sin(dDeflectionDegree)
                y = y + backHeight * Math.Cos(dDeflectionDegree)
                point3 = corridorPoints.Add(x, y, Codes.BackCurb.Code)
                x = x - flip * depth * Math.Sin(dDeflectionDegree)
                y = y - depth * Math.Cos(dDeflectionDegree)
                point4 = corridorPoints.Add(x, y, "")
            Else
                x = x + flip * 0.001 * backHeight / depth
                y = y + backHeight
                point3 = corridorPoints.Add(x, y, Codes.BackCurb.Code)
                x = x - flip * 0.001
                y = y - depth
                point4 = corridorPoints.Add(x, y, "")
            End If

            If isTopDeflection = True Then
                x = point3.Offset + flip * width * Math.Cos(dDeflectionDegree)
                y = point3.Elevation - width * Math.Sin(dDeflectionDegree)
                point2 = corridorPoints.Add(x, y, Codes.TopCurb.Code)
                x = point4.Offset + flip * width * Math.Cos(dDeflectionDegree)
                y = point4.Elevation - width * Math.Sin(dDeflectionDegree)
                point1 = corridorPoints.Add(x, y, Codes.BottomCurb.Code)
            Else
                x = point3.Offset + flip * width
                y = point3.Elevation
                point2 = corridorPoints.Add(x, y, Codes.TopCurb.Code)
                x = point4.Offset + flip * width
                y = point4.Elevation
                point1 = corridorPoints.Add(x, y, Codes.BottomCurb.Code)
            End If

            corridorPoints.Add(tempX, tempY, "")

            x = point1.Offset + (point2.Offset - point1.Offset) * depthBelow / depth
            y = point1.Elevation + (point2.Elevation - point1.Elevation) * depthBelow / depth
            corridorPoints.Add(x, y, "")
        End If

        '---------------------------------------------------------
        ' Create the subassembly links

        Dim corridorLinks As LinkCollection
        corridorLinks = corridorState.Links

        Dim pointArray(1) As Point

        Dim linkArray(0 To 3) As Link

        pointArray(0) = point1
        pointArray(1) = point2
        linkArray(0) = corridorLinks.Add(pointArray, "")
        If Not String.IsNullOrEmpty("") Then
            linkArray(0).Codes.TryAdd("")
        End If

        pointArray(0) = point2
        pointArray(1) = point3
        linkArray(1) = corridorLinks.Add(pointArray, Codes.Curb.Code)
        If Not String.IsNullOrEmpty(Codes.Top.Code) Then
            linkArray(1).Codes.TryAdd(Codes.Top.Code)
        End If

        pointArray(0) = point3
        pointArray(1) = point4
        linkArray(2) = corridorLinks.Add(pointArray, "")
        If Not String.IsNullOrEmpty("") Then
            linkArray(2).Codes.TryAdd("")
        End If

        pointArray(0) = point4
        pointArray(1) = point1
        linkArray(3) = corridorLinks.Add(pointArray, "")
        If Not String.IsNullOrEmpty(Codes.Datum.Code) Then
            linkArray(3).Codes.TryAdd(Codes.Datum.Code)
        End If

        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        corridorShapes.Add(linkArray, Codes.Curb.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsLong.Add(Utilities.Side, side)
        paramsLong.Add("AttachmentPoint", attPt)
        paramsLong.Add("TopApplyDeflection", applyDeflection)
        paramsDouble.Add("Width", width)
        paramsDouble.Add("Depth", depth)
        paramsDouble.Add("DepthBelow", depthBelow)
        paramsDouble.Add("BackHeight", backHeight)
        paramsDouble.Add("Deflection", dDeflectionDegree)

    End Sub

End Class
