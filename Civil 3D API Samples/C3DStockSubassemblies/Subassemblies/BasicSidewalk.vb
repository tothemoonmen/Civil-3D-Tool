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




' *************************************************************************
' *************************************************************************
' *************************************************************************
'          Name: BasicSidewalk
'
'   Description: Creates a simple cross-sectional representation of a sidewalk
'                with optional grass buffers on each side.  Attachment point
'                is at inside point of first buffer (if one is provided), or
'                at top, most inside portion of sidewalk proper otherwise.
'
' Logical Names: <none>
'
'    Parameters: Name         Type    Optional    Default Value    Description
'                --------------------------------------------------------------
'                Side         long    yes         Right         specifies side to place SA on
'                Width        double  yes         6.0              width of sidewalk
'                Depth        double  yes         0.667            depth of coarse
'                BufferWidth1 double  yes         0.0              width of buffer on 1st side (use 0 for no buffer)
'                BufferWidth2 double  yes         0.0              width of buffer on 2nd side (use 0 for no buffer)
'

' --------------------------------------------------------------------------
Public Class BasicSidewalk
    Inherits SATemplate

    ' Default values for input parameters
    Private Const SideDefault = Utilities.Right
    Private Const WidthDefault = 6.0#
    Private Const DepthDefault = 0.333
    Private Const BufferWidth1Default = 0.0#
    Private Const BufferWidth2Default = 0.0#

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("Width", WidthDefault)
        oParamsDouble.Add("Depth", DepthDefault)
        oParamsDouble.Add("BufferWidth1", BufferWidth1Default)
        oParamsDouble.Add("BufferWidth2", BufferWidth2Default)

    End Sub


    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble


        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '---------------------------------------------------------
        ' Sidewalk dimensions

        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try



        Dim vDepth As Double
        Try
            vDepth = oParamsDouble.Value("Depth")
        Catch
            vDepth = DepthDefault
        End Try

        Dim vBufferWidth1 As Double
        Try
            vBufferWidth1 = oParamsDouble.Value("BufferWidth1")
        Catch
            vBufferWidth1 = BufferWidth1Default
        End Try

        Dim vBufferWidth2 As Double
        Try
            vBufferWidth2 = oParamsDouble.Value("BufferWidth2")
        Catch
            vBufferWidth2 = BufferWidth2Default
        End Try

        '------------------------------------------------------------------------
        'Check user input

        If vWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Width", "BasicSideWalk")
            vWidth = WidthDefault
        End If

        If vDepth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Depth", "BasicSideWalk")
            vDepth = DepthDefault
        End If


        If vBufferWidth1 < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Buffer Width 1", "BasicSideWalk")
            vBufferWidth1 = BufferWidth1Default
        End If

        If vBufferWidth2 < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Buffer Width 2", "BasicSideWalk")
            vBufferWidth1 = BufferWidth1Default
        End If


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




        'user input check finished
        '------------------------------------------------------------------------


        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        oOrigin.Station = corridorState.CurrentStation
        oOrigin.Offset = corridorState.CurrentOffset
        oOrigin.Elevation = corridorState.CurrentElevation

        '---------------------------------------------------------
        ' Create the subassembly points

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dX As Double
        Dim dy As Double
        dX = oOrigin.Offset - oOrigin.Offset
        dy = oOrigin.Elevation - oOrigin.Elevation

        ' add the first buffer point
        Dim oCorridorPoint1 As Point
        oCorridorPoint1 = Nothing
        ' Fix DID900997:
        ' No matter whether "Buffer Width1" and "Buffer Width2" is Zero or not, P1 and P4 are always added to the PointCollection, 
        ' to make sure the Hook Point Index is always pointed to the correct point.
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)
        If nVersion < 2008 Then
            If vBufferWidth1 > 0.0# Then
                oCorridorPoint1 = corridorPoints.Add(dX, dy, "")
                dX = dX + dFlip * vBufferWidth1
            End If
        Else
            oCorridorPoint1 = corridorPoints.Add(dX, dy, "")
            dX = dX + dFlip * vBufferWidth1
        End If



        Dim oCorridorPoint2 As Point
        oCorridorPoint2 = corridorPoints.Add(dX, dy, Codes.SidewalkIn.Code)

        'the followed coordinate value is reserved for Point5
        Dim dTempX As Double
        Dim dTempY As Double
        dTempX = dX
        dTempY = dy

        dX = dX + dFlip * vWidth
        Dim oCorridorPoint3 As Point
        oCorridorPoint3 = corridorPoints.Add(dX, dy, Codes.SidewalkOut.Code)

        Dim oCorridorPoint4 As Point = Nothing
        ' Fix DID900997:
        ' No matter whether "Buffer Width1" and "Buffer Width2" is Zero or not, P1 and P4 are always added to the PointCollection, 
        ' to make sure the Hook Point Index is always pointed to the correct point.
        If nVersion < 2008 Then
            If vBufferWidth2 > 0.0# Then
                dX = dX + dFlip * vBufferWidth2
                oCorridorPoint4 = corridorPoints.Add(dX, dy, "")
            End If
        Else
            dX = dX + dFlip * vBufferWidth2
            oCorridorPoint4 = corridorPoints.Add(dX, dy, "")
        End If

        dX = dTempX
        dy = dTempY - vDepth

        Dim oCorridorPoint5 As Point
        oCorridorPoint5 = corridorPoints.Add(dX + dFlip * 0.001, dy, "")

        dX = dX + dFlip * vWidth
        Dim oCorridorPoint6 As Point
        oCorridorPoint6 = corridorPoints.Add(dX - dFlip * 0.001, dy, "")


        '---------------------------------------------------------
        ' Create the subassembly links

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oCorridorPointArray(1) As Point

        If vBufferWidth1 > 0.0# Then
            oCorridorPointArray(0) = oCorridorPoint1
            oCorridorPointArray(1) = oCorridorPoint2
            Dim oCorridorLink1 As Link
            oCorridorLink1 = oCorridorLinks.Add(oCorridorPointArray, Codes.Top.Code)
            oCorridorLink1.Codes.TryAdd(Codes.Datum.Code)
            oCorridorLink1.Codes.TryAdd(Codes.Sod.Code)
        End If

        oCorridorPointArray(0) = oCorridorPoint2
        oCorridorPointArray(1) = oCorridorPoint3
        Dim oCorridorLink2 As Link
        oCorridorLink2 = oCorridorLinks.Add(oCorridorPointArray, Codes.Top.Code)
        oCorridorLink2.Codes.TryAdd(Codes.Sidewalk.Code)

        If vBufferWidth2 > 0.0# Then
            oCorridorPointArray(0) = oCorridorPoint3
            oCorridorPointArray(1) = oCorridorPoint4
            Dim oCorridorLink3 As Link
            oCorridorLink3 = oCorridorLinks.Add(oCorridorPointArray, Codes.Top.Code)
            oCorridorLink3.Codes.TryAdd(Codes.Datum.Code)
            oCorridorLink3.Codes.TryAdd(Codes.Sod.Code)
        End If

        oCorridorPointArray(0) = oCorridorPoint5
        oCorridorPointArray(1) = oCorridorPoint2
        Dim oCorridorLink4 As Link
        oCorridorLink4 = oCorridorLinks.Add(oCorridorPointArray, Codes.Sidewalk.Code)
        oCorridorLink4.Codes.TryAdd(Codes.Datum.Code)

        oCorridorPointArray(0) = oCorridorPoint6
        oCorridorPointArray(1) = oCorridorPoint5
        Dim oCorridorLink5 As Link
        oCorridorLink5 = oCorridorLinks.Add(oCorridorPointArray, Codes.Sidewalk.Code)
        oCorridorLink5.Codes.TryAdd(Codes.Datum.Code)

        oCorridorPointArray(0) = oCorridorPoint3
        oCorridorPointArray(1) = oCorridorPoint6
        Dim oCorridorLink6 As Link
        oCorridorLink6 = oCorridorLinks.Add(oCorridorPointArray, Codes.Sidewalk.Code)
        oCorridorLink6.Codes.TryAdd(Codes.Datum.Code)

        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oCorridorLinkArray(3) As Link
        oCorridorLinkArray(0) = oCorridorLink2
        oCorridorLinkArray(1) = oCorridorLink6
        oCorridorLinkArray(2) = oCorridorLink5
        oCorridorLinkArray(3) = oCorridorLink4


        corridorShapes.Add(oCorridorLinkArray, Codes.Sidewalk.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("Width", Math.Abs(vWidth))
        oParamsDouble.Add("Depth", vDepth)
        oParamsDouble.Add("BufferWidth1", Math.Abs(vBufferWidth1))
        oParamsDouble.Add("BufferWidth2", Math.Abs(vBufferWidth2))

    End Sub

End Class
