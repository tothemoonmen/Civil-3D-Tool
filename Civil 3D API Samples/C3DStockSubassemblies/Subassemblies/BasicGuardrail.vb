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





Public Class BasicGuardrail
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: BasicGuardrail
    '
    '   Description: Creates a simple cross-sectional representation of a corridor
    '                guardrail.  Attachment origin is at ground level on the
    '                guardrail post.
    '
    ' Logical Names: <none>
    '
    '    Parameters: Name        Type    Optional    Default Value    Description
    '                -------------------------------------------------------------------------------------
    '                Side        long    no          g_iRight           specifies side to place SA on
    '                <none>
    '
    ' --------------------------------------------------------------------------

    Private Const SideDefault = Utilities.Right
    Private Const PostAboveGround = 2.5
    Private Const PostWidth = 0.5
    Private Const PostBelowGround = 2.5
    Private Const RailWidth = 0.33
    Private Const RailHeight = 0.67

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script
        paramsLong.Add(Utilities.Side, SideDefault)
    End Sub


    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '---------------------------------------------------------
        ' Get the corridor stateobject

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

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
        '---------------------------------------------------------
        ' Create the subassembly points

        'On Error GoTo ErrorHandler

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim postPointArray(4) As Point
        Dim railPointArray(4) As Point


        Dim x As Double
        Dim y As Double

        x = 0.0#
        y = 0.0#

        y = PostAboveGround
        postPointArray(0) = corridorPoints.Add(x, y, Codes.Guardrail.Code)

        x = PostWidth * flip
        postPointArray(1) = corridorPoints.Add(x, y, Codes.Guardrail.Code)

        y = -PostBelowGround
        postPointArray(2) = corridorPoints.Add(x, y, Codes.Guardrail.Code)

        x = 0.0#
        postPointArray(3) = corridorPoints.Add(x, y, Codes.Guardrail.Code)

        postPointArray(4) = postPointArray(0)


        x = (-RailWidth - 0.17) * flip
        y = PostAboveGround
        railPointArray(0) = corridorPoints.Add(x, y, Codes.Guardrail.Code)

        x = x + (RailWidth * flip)
        railPointArray(1) = corridorPoints.Add(x, y, Codes.Guardrail.Code)

        y = y - RailHeight
        railPointArray(2) = corridorPoints.Add(x, y, Codes.Guardrail.Code)

        x = (-RailWidth - 0.17) * flip
        railPointArray(3) = corridorPoints.Add(x, y, Codes.Guardrail.Code)

        railPointArray(4) = railPointArray(0)


        x = PostWidth * flip
        y = 0.0#
        corridorPoints.Add(x, y, Codes.Guardrail.Code)

        '---------------------------------------------------------
        ' Create the subassembly links

        Dim corridorLinks As LinkCollection
        corridorLinks = corridorState.Links

        Dim postLinkArray(0) As Link
        postLinkArray(0) = corridorLinks.Add(postPointArray, "")

        Dim railLinkArray(0) As Link
        railLinkArray(0) = corridorLinks.Add(railPointArray, "")


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        corridorShapes.Add(postLinkArray, "")
        corridorShapes.Add(railLinkArray, "")

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        'paramsLong.Add(Utilities.Side, side)

    End Sub

End Class
