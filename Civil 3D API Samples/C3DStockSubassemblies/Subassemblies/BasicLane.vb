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

Public Class BasicLane
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: BasicLane
    '
    '   Description: Creates a simple cross-sectional representation of a corridor
    '                lane composed of a single closed shape.  Attachment origin
    '                is at top, most inside portion of lane.
    '
    ' Logical Names: <none>
    '
    '    Parameters: Name        Type    Optional    Default Value    Description
    '                --------------------------------------------------------------
    '                Side        long    no          Right         specifies side to place SA on
    '                Width       double  no          12.0             width of lane
    '                Depth       double  no          0.667            depth of coarse
    '                Slope       double  no          -0.02            slope of the lane.
    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDefault = 0 '"right"
    Private Const LaneWidthDefault = 12.0#
    Private Const LaneDepthDefault = 0.667
    Private Const LaneSlopeDefault = -0.02



    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        paramsLong.Add(Utilities.Side, SideDefault)
        paramsDouble.Add("Width", LaneWidthDefault)
        paramsDouble.Add("Depth", LaneDepthDefault)
        paramsDouble.Add("Slope", LaneSlopeDefault)
    End Sub



    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim param As IParam

        param = paramsLong.Add(Utilities.Side, SideDefault)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

        param = paramsDouble.Add("Width", LaneWidthDefault)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

        param = paramsDouble.Add("Depth", LaneDepthDefault)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

        param = paramsDouble.Add("Slope", LaneSlopeDefault)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

    End Sub



    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next


        Dim side As Long
        Try
            side = paramsLong.Value(Utilities.Side)
        Catch
            side = SideDefault
        End Try

        '---------------------------------------------------------
        ' flip about Y-axis
        Dim flip As Double
        flip = 1.0#
        If side = Utilities.Left Then
            flip = -1.0#
        End If


        '---------------------------------------------------------
        ' Lane dimensions
        Dim width As Double
        Try
            width = paramsDouble.Value("Width")
        Catch
            width = LaneWidthDefault
        End Try

        Dim depth As Double
        Try
            depth = paramsDouble.Value("Depth")
        Catch
            depth = LaneDepthDefault
        End Try

        Dim slope As Double
        Try
            slope = paramsDouble.Value("Slope")
        Catch
            slope = LaneSlopeDefault
        End Try

        Dim slopeOriginal As Double
        slopeOriginal = slope

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> "R2005" Then
            'need not change
        Else
            'R2005
            'convert %slope to tangent value
            slope = slope / 100
        End If

        '---------------------------------------------------------
        ' Check user input
        If width <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Width", "BasicLane")
            width = LaneWidthDefault
        End If

        If depth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Depth", "BasicLane")
            depth = LaneDepthDefault
        End If


        '---------------------------------------------------------
        ' Create the subassembly points

        '---------------------------------------------------------

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(0 To 3) As Double
        Dim dVertArray(0 To 3) As Double

        dHorzArray(0) = 0.0#
        dVertArray(0) = 0.0#

        dHorzArray(1) = flip * width
        dVertArray(1) = width * slope

        dHorzArray(2) = dHorzArray(0)
        dVertArray(2) = dVertArray(0) - depth

        dHorzArray(3) = dHorzArray(1)
        dVertArray(3) = dVertArray(1) - depth

        Dim oPoint1 As Point
        oPoint1 = corridorPoints.Add(dHorzArray(0), dVertArray(0), "")
        oPoint1.Codes.TryAdd(Codes.Crown.Code)

        Dim oPoint2 As Point
        oPoint2 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        oPoint2.Codes.TryAdd(Codes.ETW.Code)

        Dim oPoint3 As Point
        oPoint3 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        oPoint3.Codes.TryAdd(Codes.CrownSubBase.Code)

        Dim oPoint4 As Point
        oPoint4 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        oPoint4.Codes.TryAdd(Codes.ETWSubBase.Code)

        '---------------------------------------------------------
        ' Create the subassembly links

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkPointArray(1) As Point
        Dim oLinkArray(3) As Link

        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(0).Codes.TryAdd(Codes.Top.Code)
        oLinkArray(0).Codes.TryAdd(Codes.Pave.Code)

        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint4
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint3
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
        oLinkArray(2).Codes.TryAdd(Codes.Datum.Code)
        oLinkArray(2).Codes.TryAdd(Codes.SubBase.Code)

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint1
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oShape1 As Autodesk.Civil.DatabaseServices.Shape
        oShape1 = corridorShapes.Add(oLinkArray, "")
        oShape1.Codes.TryAdd(Codes.Pave1.Code)

        Dim param As IParam

        param = paramsLong.Add(Utilities.Side, side)
        paramsLong.Add(Utilities.Side, side)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

        param = paramsDouble.Add("Width", width)
        paramsDouble.Add("Width", width)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

        param = paramsDouble.Add("Depth", depth)
        paramsDouble.Add("Depth", depth)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

        param = paramsDouble.Add("Slope", slopeOriginal)
        paramsDouble.Add("Slope", slopeOriginal)
        If Not param Is Nothing Then param.Access = ParamAccessType.InputAndOutput

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        '' They are already written back when write back the Output Parameters.
    End Sub

End Class


