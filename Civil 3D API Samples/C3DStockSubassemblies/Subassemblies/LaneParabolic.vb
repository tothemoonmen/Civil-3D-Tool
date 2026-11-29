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





Public Class LaneParabolic
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LaneParobolic
    '
    '   Description: The LaneParabolic subassembly creates a cross-sectional
    '                representation of finish grade, pavement, and subbase for
    '                urban, parabolic lanes between the left and right edges of traveled way
    '    Parameters: Name         Type     Optional   Default Value    Description
    '                -------------------------------------------------------------------------
    '                CrownHeight  double   yes        0.3333           Height from the center point of the string line to the crown of road
    '                Width        double   yes        24               Width of the corridor from the left edge-of-traveled-way to the right edge-of-traveled-way
    '                Pave1Depth   double   yes        0.083            Depth between the finish grade and the Pave1 surface
    '                Pave2Depth   double   yes        0.083            Depth between the Pave1 and Pave2 surfaces
    '                BaseDepth    double   yes        0.333            Depth between the Pave2 and Base surfaces
    '                SubBaseDepth double   yes        1.0              Depth between the Base and Subbase surfaces
    '                PerSlope     double   yes        0.0               Slope of the string line from the left ETW to the right ETW
    '                NoIncrements double   yes        8                Number of straight line increments simulating the parabolic shape
    ' --------------------------------------------------------------------------

    Private Const CrownHeightDefault = 0.3333
    Private Const WidthDefault = 24
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.5
    Private Const SubBaseDepthDefault = 1.0#
    Private Const PerSlopeDefault = 0
    Private Const NoIncrementsDefault = 8

    Private Structure DesignPoint
        Dim Offset As Double
        Dim Elevation As Double
    End Structure

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script
        oParamsDouble.Add("CrownHeight", CrownHeightDefault)
        oParamsDouble.Add("Width", WidthDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubBaseDepth", SubBaseDepthDefault)
        oParamsDouble.Add("PerSlope", PerSlopeDefault)
        oParamsLong.Add("NoIncrements", NoIncrementsDefault)
    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the SideSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        'On Error GoTo ErrorHandler

        Dim iNumPnts As Integer, i As Integer
        Dim dLeftFlangeOff As Double, dLeftFlangeElev As Double
        Dim dRightFlangeOff As Double, dRightFlangeElev As Double
        Dim dG1 As Double, dX As Double
        Dim dCenterLineAtCrownOffset As Double, dCenterLineAtCrownElev As Double

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong
        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

        '---------------------------------------------------------
        ' LaneParabolic dimensions

        Dim vCrownHeight As Double
        Try
            vCrownHeight = oParamsDouble.Value("CrownHeight")
        Catch
            vCrownHeight = CrownHeightDefault
        End Try


        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try


        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try


        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubBaseDepth")
        Catch
            vSubbaseDepth = SubBaseDepthDefault
        End Try


        Dim vPerSlope As Double
        Try
            vPerSlope = oParamsDouble.Value("PerSlope")
        Catch
            vPerSlope = PerSlopeDefault
        End Try


        Dim vNoIncrements As Double
        Try
            vNoIncrements = oParamsLong.Value("NoIncrements")
        Catch
            vNoIncrements = NoIncrementsDefault
        End Try


        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert %slope to tangent value
            vPerSlope = vPerSlope / 100
        End If

        If (vCrownHeight < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Crown Height", "LaneParabolic")
            vCrownHeight = CrownHeightDefault
        End If

        If (vWidth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Width", "LaneParabolic")
            vWidth = WidthDefault
        End If

        If (vPave1Depth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1 Depth", "LaneParabolic")
            vPave1Depth = Pave1DepthDefault
        End If

        If (vPave2Depth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2 Depth", "LaneParabolic")
            vPave2Depth = Pave2DepthDefault
        End If

        If (vBaseDepth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Base Depth", "LaneParabolic")
            vBaseDepth = BaseDepthDefault
        End If

        If (vSubbaseDepth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase Depth", "LaneParabolic")
            vSubbaseDepth = SubBaseDepthDefault
        End If

        If (vNoIncrements <= 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "No. Increments", "LaneParabolic")
            vNoIncrements = NoIncrementsDefault
        End If

        If (Not IsEven(vNoIncrements)) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeOdd, "No. Increments", "LaneParabolic")
            vNoIncrements = NoIncrementsDefault
        End If

        'On Error GoTo ErrorHandler

        Dim PointArray1() As DesignPoint
        Dim PointArray2() As DesignPoint
        Dim PointArray3() As DesignPoint
        Dim PointArray4() As DesignPoint
        Dim PointArray5() As DesignPoint

        Dim dOrdinate() As Double
        iNumPnts = vNoIncrements + 1
        ReDim PointArray1(0 To iNumPnts - 1)
        ReDim PointArray2(0 To iNumPnts - 1)
        ReDim PointArray3(0 To iNumPnts - 1)
        ReDim PointArray4(0 To iNumPnts - 1)
        ReDim PointArray5(0 To iNumPnts - 1)

        ReDim dOrdinate(0 To iNumPnts - 1)


        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignmentId As ObjectId
        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        'calculate the dLeftFlangeOff, dLeftFlangeElev, dRightFlangeOff, dRightFlangeElev
        dCenterLineAtCrownOffset = oOrigin.Offset 'should be the centerline
        dCenterLineAtCrownElev = oOrigin.Elevation - vCrownHeight

        dLeftFlangeOff = dCenterLineAtCrownOffset - vWidth / 2
        dRightFlangeOff = dCenterLineAtCrownOffset + vWidth / 2
        dLeftFlangeElev = dCenterLineAtCrownElev - (vWidth / 2) * (vPerSlope)
        dRightFlangeElev = dCenterLineAtCrownElev + (vWidth / 2) * (vPerSlope)

        ' --------------------------------------------------------------------------
        ' Calculate the beginning slope G1 assuming equal elevations and grades at
        ' both flanges
        ' --------------------------------------------------------------------------
        dG1 = 4.0# * vCrownHeight / vWidth

        ' --------------------------------------------------------------------------
        ' vertical link points have to be offset to provide a 0.001 separation between finish and subbase
        ' --------------------------------------------------------------------------

        Dim vTotalDepth As Double, vLayerDepth As Double
        Dim vOffsetForVerticalFace As Double, vLayerOffsetForVertical As Double

        vTotalDepth = vPave1Depth + vPave2Depth + vBaseDepth + vSubbaseDepth
        vOffsetForVerticalFace = 0

        ' --------------------------------------------------------------------------
        ' set the endpoints and calculate the eighth points
        ' --------------------------------------------------------------------------
        PointArray1(0).Offset = dLeftFlangeOff - oOrigin.Offset
        PointArray1(0).Elevation = dLeftFlangeElev - oOrigin.Elevation
        PointArray1(iNumPnts - 1).Offset = dRightFlangeOff - oOrigin.Offset
        PointArray1(iNumPnts - 1).Elevation = dRightFlangeElev - oOrigin.Elevation

        vLayerDepth = vTotalDepth - vPave1Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        PointArray2(0).Offset = dLeftFlangeOff - oOrigin.Offset + vLayerOffsetForVertical
        PointArray2(0).Elevation = PointArray1(0).Elevation - vPave1Depth
        PointArray2(iNumPnts - 1).Offset = dRightFlangeOff - oOrigin.Offset - vLayerOffsetForVertical
        PointArray2(iNumPnts - 1).Elevation = PointArray1(iNumPnts - 1).Elevation - vPave1Depth

        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        PointArray3(0).Offset = dLeftFlangeOff - oOrigin.Offset + vLayerOffsetForVertical
        PointArray3(0).Elevation = PointArray2(0).Elevation - vPave2Depth
        PointArray3(iNumPnts - 1).Offset = dRightFlangeOff - oOrigin.Offset - vLayerOffsetForVertical
        PointArray3(iNumPnts - 1).Elevation = PointArray2(iNumPnts - 1).Elevation - vPave2Depth

        vLayerDepth = vTotalDepth - vPave1Depth - vPave2Depth - vBaseDepth
        vLayerOffsetForVertical = vOffsetForVerticalFace - vOffsetForVerticalFace * vLayerDepth / vTotalDepth

        PointArray4(0).Offset = dLeftFlangeOff - oOrigin.Offset + vLayerOffsetForVertical
        PointArray4(0).Elevation = PointArray3(0).Elevation - vBaseDepth
        PointArray4(iNumPnts - 1).Offset = dRightFlangeOff - oOrigin.Offset - vLayerOffsetForVertical
        PointArray4(iNumPnts - 1).Elevation = PointArray3(iNumPnts - 1).Elevation - vBaseDepth

        PointArray5(0).Offset = dLeftFlangeOff - oOrigin.Offset + vOffsetForVerticalFace
        PointArray5(0).Elevation = PointArray4(0).Elevation - vSubbaseDepth
        PointArray5(iNumPnts - 1).Offset = dRightFlangeOff - oOrigin.Offset - vOffsetForVerticalFace
        PointArray5(iNumPnts - 1).Elevation = PointArray4(iNumPnts - 1).Elevation - vSubbaseDepth

        'Add all points for this subassembly
        Dim oPointArray1() As Point
        Dim oPointArray2() As Point
        Dim oPointArray3() As Point
        Dim oPointArray4() As Point
        Dim oPointArray5() As Point

        ReDim oPointArray1(0 To iNumPnts - 1)
        ReDim oPointArray2(0 To iNumPnts - 1)
        ReDim oPointArray3(0 To iNumPnts - 1)
        ReDim oPointArray4(0 To iNumPnts - 1)
        ReDim oPointArray5(0 To iNumPnts - 1)

        For i = 0 To iNumPnts - 1

            If (i > 0 And i < iNumPnts - 1) Then
                dX = i * vWidth / vNoIncrements
                PointArray1(i).Offset = PointArray1(0).Offset + dX
                ' calculate the ordinate based on assumption of equal grades
                dOrdinate(i) = dG1 * dX - dG1 * dX ^ 2 / vWidth                 '(dG1-dG1*dX)*dX/vWidth
                ' add the ordinate to the actual string line elevation at "x"
                PointArray1(i).Elevation = dOrdinate(i) + (PointArray1(0).Elevation + (PointArray1(iNumPnts - 1).Elevation - PointArray1(0).Elevation) * dX / vWidth)
            End If

            oPointArray1(i) = corridorPoints.Add(PointArray1(i).Offset, PointArray1(i).Elevation, "")

            PointArray2(i).Offset = PointArray1(i).Offset
            PointArray2(i).Elevation = PointArray1(i).Elevation - vPave1Depth
            oPointArray2(i) = corridorPoints.Add(PointArray2(i).Offset, PointArray2(i).Elevation, "")

            PointArray3(i).Offset = PointArray1(i).Offset
            PointArray3(i).Elevation = PointArray2(i).Elevation - vPave2Depth
            oPointArray3(i) = corridorPoints.Add(PointArray3(i).Offset, PointArray3(i).Elevation, "")

            PointArray4(i).Offset = PointArray1(i).Offset
            PointArray4(i).Elevation = PointArray3(i).Elevation - vBaseDepth
            oPointArray4(i) = corridorPoints.Add(PointArray4(i).Offset, PointArray4(i).Elevation, "")

            PointArray5(i).Offset = PointArray1(i).Offset
            PointArray5(i).Elevation = PointArray4(i).Elevation - vSubbaseDepth
            oPointArray5(i) = corridorPoints.Add(PointArray5(i).Offset, PointArray5(i).Elevation, "")
        Next

        '----------------------------------------------------------------
        'Add codes for all points
        oPointArray1(0).Codes.TryAdd(Codes.ETW.Code)
        oPointArray2(0).Codes.TryAdd(Codes.ETWPave1.Code)
        oPointArray3(0).Codes.TryAdd(Codes.ETWPave2.Code)

        oPointArray1(iNumPnts - 1).Codes.TryAdd(Codes.ETW.Code)
        oPointArray2(iNumPnts - 1).Codes.TryAdd(Codes.ETWPave1.Code)
        oPointArray3(iNumPnts - 1).Codes.TryAdd(Codes.ETWPave2.Code)

        Dim iCenter As Integer
        iCenter = Int(iNumPnts / 2) + 1
        oPointArray1(iCenter - 1).Codes.TryAdd(Codes.Crown.Code)
        oPointArray2(iCenter - 1).Codes.TryAdd(Codes.CrownPave1.Code)
        oPointArray3(iCenter - 1).Codes.TryAdd(Codes.CrownPave2.Code)
        oPointArray4(iCenter - 1).Codes.TryAdd(Codes.CrownBase.Code)
        oPointArray5(iCenter - 1).Codes.TryAdd(Codes.CrownSub.Code)

        'in those four shapes, first add shape4.
        'because if adding shape4 last, addcode result a error
        AddLinksForShape(oPointArray4, oPointArray5, iNumPnts, "", "", Codes.SubBase.Code, Codes.Datum.Code, Codes.SubBase.Code, corridorState)
        AddLinksForShape(oPointArray1, oPointArray2, iNumPnts, Codes.Top.Code, Codes.Pave.Code, Codes.Pave1.Code, "", Codes.Pave1.Code, corridorState)
        AddLinksForShape(oPointArray2, oPointArray3, iNumPnts, "", "", Codes.Pave2.Code, "", Codes.Pave2.Code, corridorState)
        AddLinksForShape(oPointArray3, oPointArray4, iNumPnts, "", "", Codes.Base.Code, "", Codes.Base.Code, corridorState)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("CrownHeight", vCrownHeight)
        oParamsDouble.Add("Width", vWidth)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubBaseDepth", vSubbaseDepth)
        oParamsDouble.Add("PerSlope", vPerSlope)
        oParamsLong.Add("NoIncrements", vNoIncrements)

    End Sub

    '---------------------------------------------------------------------------------------
    'Add all links for a shape and add shape
    Private Sub AddLinksForShape(ByVal oTopPointArray() As Point, ByVal oBottomPointArray() As Point, _
                                 ByVal ArraySize As Integer, ByVal sTopLinkCode1 As String, _
                                 ByVal sTopLinkCode2 As String, ByVal sBottomLinkCode1 As String, _
                                 ByVal sBottomLinkCode2 As String, ByVal sShapeCode As String, _
                                 ByVal corridorState As CorridorState)


        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkPointArray(0 To 1) As Point
        Dim i As Integer

        Dim oShapeLinkArray() As Link
        ReDim oShapeLinkArray(0 To 2 * ArraySize - 1)

        For i = 1 To ArraySize - 1
            oLinkPointArray(0) = oTopPointArray(i - 1)
            oLinkPointArray(1) = oTopPointArray(i)
            oShapeLinkArray(i - 1) = oCorridorLinks.Add(oLinkPointArray, sTopLinkCode1)
            If Not String.IsNullOrEmpty(sTopLinkCode2) Then
                oShapeLinkArray(i - 1).Codes.TryAdd(sTopLinkCode2)
            End If
        Next

        oLinkPointArray(0) = oTopPointArray(ArraySize - 1)
        oLinkPointArray(1) = oBottomPointArray(ArraySize - 1)
        oShapeLinkArray(ArraySize - 1) = oCorridorLinks.Add(oLinkPointArray, "")

        For i = 0 To ArraySize - 2
            oLinkPointArray(0) = oBottomPointArray(ArraySize - i - 1)
            oLinkPointArray(1) = oBottomPointArray(ArraySize - i - 2)
            oShapeLinkArray(ArraySize + i) = oCorridorLinks.Add(oLinkPointArray, sBottomLinkCode1)
            If Not String.IsNullOrEmpty(sBottomLinkCode2) Then
                oShapeLinkArray(ArraySize + i).Codes.TryAdd(sBottomLinkCode2)
            End If
        Next

        oLinkPointArray(0) = oBottomPointArray(0)
        oLinkPointArray(1) = oTopPointArray(0)
        oShapeLinkArray(2 * ArraySize - 1) = oCorridorLinks.Add(oLinkPointArray, "")

        corridorState.Shapes.Add(oShapeLinkArray, sShapeCode)

    End Sub


    'Justify a number is even or odd
    Private Function IsEven(ByVal Number As Object) As Boolean

        If (Number / 2 = Int(Number / 2)) Then
            IsEven = True
        Else
            IsEven = False
        End If

    End Function

End Class
