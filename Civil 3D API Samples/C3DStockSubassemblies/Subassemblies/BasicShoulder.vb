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
'          Name: BasicShoulder
'
'   Description: Creates a simple cross-sectional representation of a corridor
'                shoulder composed of a single closed shape.  Attachment origin
'                is at top, most inside portion of shoulder.
'
' Logical Names: <none>
'
'    Parameters: Name        Type    Optional    Default Value    Description
'                --------------------------------------------------------------
'                Side        long    yes         Right            specifies side to place SA on
'                Width       double  yes         3.0              width of shoulder
'                Depth       double  yes         0.667            depth of coarse
'                Slope       double  yes         -0.04             cross-slope of shoulder
'

' --------------------------------------------------------------------------
Public Class BasicShoulder
    Inherits SATemplate
    ' Default values for input parameters
    Private Const SideDefault = Utilities.Right
    Private Const ShoulderWidthDefault = 3.0#
    Private Const ShoulderDepthDefault = 0.667
    Private Const ShoulderSlopeDefault = -0.04     '0.5 inch per foot

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("Width", ShoulderWidthDefault)
        oParamsDouble.Add("Depth", ShoulderDepthDefault)
        oParamsDouble.Add("Slope", ShoulderSlopeDefault)

    End Sub


    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble


        '---------------------------------------------------------       ' now fetch a few parameters we're interested in



        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try

        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If


        '---------------------------------------------------------
        ' Shoulder dimensions

        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch ex As Exception
            vWidth = ShoulderWidthDefault
        End Try


        '---------------------------------------------------------
        ' Check user input

        If vWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Width", "BasicShoulder")
            vWidth = ShoulderWidthDefault
        End If


        Dim vDepth As Double
        Try
            vDepth = oParamsDouble.Value("Depth")
        Catch
            vDepth = ShoulderDepthDefault
        End Try


        '---------------------------------------------------------
        ' Check user input
        If vDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Depth", "BasicShoulder")
            vDepth = ShoulderDepthDefault
        End If

        Dim vSlope As Double
        Try
            vSlope = oParamsDouble.Value("Slope")
        Catch
            vSlope = ShoulderSlopeDefault
        End Try
        Dim dActualSlope As Double
        dActualSlope = vSlope



        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert %slope to tangent value
            vSlope = vSlope / 100
        End If

        '---------------------------------------------------------
        ' Define codes for points, links and shapes.

        '---------------------------------------------------------
        ' Create the subassembly points

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dX As Double
        Dim dy As Double

        dX = 0.0#
        dy = 0.0#
        Dim oPoint1 As Point
        oPoint1 = corridorPoints.Add(dX, dy, "")

        dX = vWidth * dFlip
        dy = Abs(vWidth) * vSlope
        Dim oPoint2 As Point
        oPoint2 = corridorPoints.Add(dX, dy, Codes.EPS.Code)

        dy = dy - vDepth
        dX = dFlip * (vWidth - 0.001)
        Dim oPoint3 As Point
        oPoint3 = corridorPoints.Add(dX, dy, Codes.EPSSub.Code)

        dX = 0.0#
        dy = -vDepth
        Dim oPoint4 As Point
        oPoint4 = corridorPoints.Add(dX, dy, "")


        '---------------------------------------------------------
        ' Create the subassembly links

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oPointArray(1) As Point
        Dim oLinkArray(3) As Link

        oPointArray(0) = oPoint1
        oPointArray(1) = oPoint2
        oLinkArray(0) = oCorridorLinks.Add(oPointArray, Codes.Top.Code)
        oLinkArray(0).Codes.TryAdd(Codes.Pave.Code)

        oPointArray(0) = oPoint2
        oPointArray(1) = oPoint3
        oLinkArray(1) = oCorridorLinks.Add(oPointArray, "")

        oPointArray(0) = oPoint3
        oPointArray(1) = oPoint4
        oLinkArray(2) = oCorridorLinks.Add(oPointArray, Codes.Datum.Code)
        oLinkArray(2).Codes.TryAdd(Codes.SubBase.Code)

        oPointArray(0) = oPoint4
        oPointArray(1) = oPoint1
        oLinkArray(3) = oCorridorLinks.Add(oPointArray, "")


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        corridorShapes.Add(oLinkArray, Codes.Pave1.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("Width", Math.Abs(vWidth))
        oParamsDouble.Add("Depth", Math.Abs(vDepth))
        oParamsDouble.Add("Slope", dActualSlope)

    End Sub

End Class
