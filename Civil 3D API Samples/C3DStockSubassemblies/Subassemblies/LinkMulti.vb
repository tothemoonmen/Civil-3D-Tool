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
' Name: LinkMulti
'
' Description: The LinkMulti subassembly is a general purpose utility to add a series of connected links.
'              This is typically used to add structural shapes that are not pre-defined as subassemblies.
'              Up to 12 links may be specified. If a shape requires more than 12 links,
'              the LinkMulti subassembly can be used multiple times.
'
' Logical Names: Name                  Type      Optional   Default value    Description
'                -------------------------------------------------------------------------------------------------------------------------------------------------------------------------
'
' Parameters: Name          Type     Optional   Default Value    Description
'             ----------------------------------------------------------------------------------------------------------
'             Side          long     no         Right            Insert side left or right
'             NoOfLinks     long     no         0                Number of links
'             SurfaceCodes  string   no         "Top,Datum"      A list of surface codes to be assigned to the link. These can be overridden at runtime
'             dW1           double   no         0.0              +/-width of link1
'             dZ1           double   no         0.0              +/-vertical deflection of link1
'             dW2           double   no         0.0              +/-width of link2
'             dZ2           double   no         0.0              +/-vertical deflection of link2
'             dW3           double   no         0.0              +/-width of link3
'             dZ3           double   no         0.0              +/-vertical deflection of link3
'             dW4           double   no         0.0              +/-width of link4
'             dZ4           double   no         0.0              +/-vertical deflection of link4
'             dW5           double   no         0.0              +/-width of link5
'             dZ5           double   no         0.0              +/-vertical deflection of link5
'             dW6           double   no         0.0              +/-width of link6
'             dZ6           double   no         0.0              +/-vertical deflection of link6
'             dW7           double   no         0.0              +/-width of link7
'             dZ7           double   no         0.0              +/-vertical deflection of link7
'             dW8           double   no         0.0              +/-width of link8
'             dZ8           double   no         0.0              +/-vertical deflection of link8
'             dW9           double   no         0.0              +/-width of link9
'             dZ9           double   no         0.0              +/-vertical deflection of link9
'             dW10          double   no         0.0              +/-width of link10
'             dZ10          double   no         0.0              +/-vertical deflection of link10
'             dW11          double   no         0.0              +/-width of link11
'             dZ11          double   no         0.0              +/-vertical deflection of link11
'             dW12          double   no         0.0              +/-width of link12
'             dZ12          double   no         0.0              +/-vertical deflection of link12
'

Public Class LinkMulti
    Inherits SATemplate

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDef = Utilities.Right
    Private Const NoOfLinksDef = 0
    Private Const SurfaceCodesDef = "Top,Datum"
    Private Const PointCodesDef = "MultiLink_Point"
    Private Const ShapeCodesDef = "MultiLink"
    Private Const W1Def = 0.0#
    Private Const Z1Def = 0.0#
    Private Const W2Def = 0.0#
    Private Const Z2Def = 0.0#
    Private Const W3Def = 0.0#
    Private Const Z3Def = 0.0#
    Private Const W4Def = 0.0#
    Private Const Z4Def = 0.0#
    Private Const W5Def = 0.0#
    Private Const Z5Def = 0.0#
    Private Const W6Def = 0.0#
    Private Const Z6Def = 0.0#
    Private Const W7Def = 0.0#
    Private Const Z7Def = 0.0#
    Private Const W8Def = 0.0#
    Private Const Z8Def = 0.0#
    Private Const W9Def = 0.0#
    Private Const Z9Def = 0.0#
    Private Const W10Def = 0.0#
    Private Const Z10Def = 0.0#
    Private Const W11Def = 0.0#
    Private Const Z11Def = 0.0#
    Private Const W12Def = 0.0#
    Private Const Z12Def = 0.0#


    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        paramsLong.Add(Utilities.Side, SideDef)
        paramsLong.Add("NoOfLinks", NoOfLinksDef)
        paramsString.Add("SurfaceCodes", SurfaceCodesDef)
        paramsString.Add("PointCodes", PointCodesDef)
        paramsString.Add("ShapeCodes", ShapeCodesDef)
        paramsDouble.Add("dW1", W1Def)
        paramsDouble.Add("dZ1", Z1Def)
        paramsDouble.Add("dW2", W2Def)
        paramsDouble.Add("dZ2", Z2Def)
        paramsDouble.Add("dW3", W3Def)
        paramsDouble.Add("dZ3", Z3Def)
        paramsDouble.Add("dW4", W4Def)
        paramsDouble.Add("dZ4", Z4Def)
        paramsDouble.Add("dW5", W5Def)
        paramsDouble.Add("dZ5", Z5Def)
        paramsDouble.Add("dW6", W6Def)
        paramsDouble.Add("dZ6", Z6Def)
        paramsDouble.Add("dW7", W7Def)
        paramsDouble.Add("dZ7", Z7Def)
        paramsDouble.Add("dW8", W8Def)
        paramsDouble.Add("dZ8", Z8Def)
        paramsDouble.Add("dW9", W9Def)
        paramsDouble.Add("dZ9", Z9Def)
        paramsDouble.Add("dW10", W10Def)
        paramsDouble.Add("dZ10", Z10Def)
        paramsDouble.Add("dW11", W11Def)
        paramsDouble.Add("dZ11", Z11Def)
        paramsDouble.Add("dW12", W12Def)
        paramsDouble.Add("dZ12", Z12Def)
    End Sub


    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim paramsLong As ParamLongCollection
        paramsLong = corridorState.ParamsLong

        Dim paramsDouble As ParamDoubleCollection
        paramsDouble = corridorState.ParamsDouble

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString


        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        Dim vVersion As Integer = Utilities.GetVersionInt(corridorState)
        Dim vDoNudge As Boolean = vVersion <= 2019

        '---------------------------------------------------------
        ' flip about Y-axis
        Dim vSide As Long
        Try
            vSide = paramsLong.Value(Utilities.Side)
        Catch
            vSide = SideDef
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If


        '---------------------------------------------------------
        ' Get dimensions of LinkMulti
        Dim vNoOfLinks As Long
        Try
            vNoOfLinks = paramsLong.Value("NoOfLinks")
        Catch
            vNoOfLinks = NoOfLinksDef
        End Try


        If vNoOfLinks = 0 Then
            'If number of links is equal to 0, then nothing will be drawn.
            Exit Sub
        End If

        If vNoOfLinks < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "NoOfLinks", "LinkMulti")
            vNoOfLinks = NoOfLinksDef
        End If

        Dim vSurfaceCodes As String
        Try
            vSurfaceCodes = paramsString.Value("SurfaceCodes")
        Catch
            vSurfaceCodes = SurfaceCodesDef
        End Try


        Dim sSurfaceCodes As String
        sSurfaceCodes = vSurfaceCodes
        'defect #1010869
        Dim vPointCodes As String
        Try
            vPointCodes = paramsString.Value("PointCodes")
        Catch
            vPointCodes = PointCodesDef
        End Try
        Dim sPointCodes As String
        sPointCodes = vPointCodes

        'defect #1010869
        Dim vShapeCodes As String
        Try
            vShapeCodes = paramsString.Value("ShapeCodes")
        Catch
            vShapeCodes = ShapeCodesDef
        End Try
        Dim sShapeCodes As String
        sShapeCodes = vShapeCodes

        Dim vW1 As Double
        Try
            vW1 = paramsDouble.Value("dW1")
        Catch
            vW1 = W1Def
        End Try

        Dim vZ1 As Double
        Try
            vZ1 = paramsDouble.Value("dZ1")
        Catch
            vZ1 = Z1Def
        End Try


        Dim vW2 As Double
        Try
            vW2 = paramsDouble.Value("dW2")
        Catch
            vW2 = W2Def
        End Try

        Dim vZ2 As Double
        Try
            vZ2 = paramsDouble.Value("dZ2")
        Catch
            vZ2 = Z2Def
        End Try



        Dim vW3 As Double
        Try
            vW3 = paramsDouble.Value("dW3")
        Catch
            vW3 = W3Def
        End Try

        Dim vZ3 As Double
        Try
            vZ3 = paramsDouble.Value("dZ3")
        Catch
            vZ3 = Z3Def
        End Try


        Dim vW4 As Double
        Try
            vW4 = paramsDouble.Value("dW4")
        Catch
            vW4 = W4Def
        End Try

        Dim vZ4 As Double
        Try
            vZ4 = paramsDouble.Value("dZ4")
        Catch
            vZ4 = Z4Def
        End Try



        Dim vW5 As Double
        Try
            vW5 = paramsDouble.Value("dW5")
        Catch
            vW5 = W5Def
        End Try

        Dim vZ5 As Double
        Try
            vZ5 = paramsDouble.Value("dZ5")
        Catch
            vZ5 = Z5Def
        End Try



        Dim vW6 As Double
        Try
            vW6 = paramsDouble.Value("dW6")
        Catch
            vW6 = W6Def
        End Try

        Dim vZ6 As Double
        Try
            vZ6 = paramsDouble.Value("dZ6")
        Catch
            vZ6 = Z6Def
        End Try



        Dim vW7 As Double
        Try
            vW7 = paramsDouble.Value("dW7")
        Catch
            vW7 = W7Def
        End Try

        Dim vZ7 As Double
        Try
            vZ7 = paramsDouble.Value("dZ7")
        Catch
            vZ7 = Z7Def
        End Try




        Dim vW8 As Double
        Try
            vW8 = paramsDouble.Value("dW8")
        Catch
            vW8 = W8Def
        End Try

        Dim vZ8 As Double
        Try
            vZ8 = paramsDouble.Value("dZ8")
        Catch
            vZ8 = Z8Def
        End Try



        Dim vW9 As Double
        Try
            vW9 = paramsDouble.Value("dW9")
        Catch
            vW9 = W9Def
        End Try

        Dim vZ9 As Double
        Try
            vZ9 = paramsDouble.Value("dZ9")
        Catch
            vZ9 = Z9Def
        End Try



        Dim vW10 As Double
        Try
            vW10 = paramsDouble.Value("dW10")
        Catch
            vW10 = W10Def
        End Try

        Dim vZ10 As Double
        Try
            vZ10 = paramsDouble.Value("dZ10")
        Catch
            vZ10 = Z10Def
        End Try



        Dim vW11 As Double
        Try
            vW11 = paramsDouble.Value("dW11")
        Catch
            vW11 = W11Def
        End Try

        Dim vZ11 As Double
        Try
            vZ11 = paramsDouble.Value("dZ11")
        Catch
            vZ11 = Z11Def
        End Try



        Dim vW12 As Double
        Try
            vW12 = paramsDouble.Value("dW12")
        Catch
            vW12 = W12Def
        End Try

        Dim vZ12 As Double
        Try
            vZ12 = paramsDouble.Value("dZ12")
        Catch
            vZ12 = Z12Def
        End Try


        Dim dHorzOffsetArray(11) As Double
        Dim dVertOffsetArray(11) As Double
        Dim dOffset As Double
        Dim dElevation As Double
        Dim sSurfaceCodesArr() As String
        Dim sPointCodesArr() As String
        Dim sShapeCodesArr() As String
        Dim i As Integer

        '-----------------------------------------------------------
        ' Parse the codes of links
        sSurfaceCodesArr = Split(sSurfaceCodes, ",")
        'ReDim Preserve sSurfaceCodesArr(11)

        ' Parse the codes of points
        sPointCodesArr = Split(sPointCodes, ",")

        ' Parse the codes of shapes
        sShapeCodesArr = Split(sShapeCodes, ",")

        dHorzOffsetArray(0) = vW1 : dVertOffsetArray(0) = vZ1
        dHorzOffsetArray(1) = vW2 : dVertOffsetArray(1) = vZ2
        dHorzOffsetArray(2) = vW3 : dVertOffsetArray(2) = vZ3
        dHorzOffsetArray(3) = vW4 : dVertOffsetArray(3) = vZ4
        dHorzOffsetArray(4) = vW5 : dVertOffsetArray(4) = vZ5
        dHorzOffsetArray(5) = vW6 : dVertOffsetArray(5) = vZ6
        dHorzOffsetArray(6) = vW7 : dVertOffsetArray(6) = vZ7
        dHorzOffsetArray(7) = vW8 : dVertOffsetArray(7) = vZ8
        dHorzOffsetArray(8) = vW9 : dVertOffsetArray(8) = vZ9
        dHorzOffsetArray(9) = vW10 : dVertOffsetArray(9) = vZ10
        dHorzOffsetArray(10) = vW11 : dVertOffsetArray(10) = vZ11
        dHorzOffsetArray(11) = vW12 : dVertOffsetArray(11) = vZ12

        '---------------------------------------------------------
        'Fill the codes of links
        'Dim sPointCodesArray(0 To 12, 0) As String
        'FillCodesFromTable(sPointCodesArray)

        Dim oPointArray(1) As Point  'Points used to add a link
        Dim oStartPoint As Point

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        'Dim j As Integer


        dOffset = corridorState.CurrentOffset
        dElevation = corridorState.CurrentElevation
        If vNoOfLinks > 12 Then
            vNoOfLinks = 12
        End If
        Dim oLinkArray(vNoOfLinks - 1) As Link
        Dim bFormShape As Boolean = False
        oStartPoint = corridorPoints.Add(dOffset - corridorState.CurrentOffset, dElevation - corridorState.CurrentElevation, sPointCodesArr)
        oPointArray(0) = oStartPoint
        'For j = 0 To UBound(sPointCodesArr)
        '    oPointArray(0).Codes.TryAdd(sPointCodesArr(j))
        'Next j
        For i = 0 To vNoOfLinks - 1
            If vDoNudge And dHorzOffsetArray(i) = 0 Then dHorzOffsetArray(i) = dFlip * 0.001
            dOffset = dOffset + dFlip * dHorzOffsetArray(i)
            dElevation = dElevation + dVertOffsetArray(i)
            If i = vNoOfLinks - 1 Then
                If Abs(dOffset - corridorState.CurrentOffset) < 0.01 And Abs(dElevation - corridorState.CurrentElevation) < 0.01 Then
                    bFormShape = True
                    If Not vDoNudge Then
                        ' If there is a shape created, we should ensure corridor solids can be created.
                        dOffset = corridorState.CurrentOffset
                        dElevation = corridorState.CurrentElevation
                    End If
                End If
            End If
            'Add point
            oPointArray(1) = corridorPoints.Add(dOffset - corridorState.CurrentOffset, dElevation - corridorState.CurrentElevation, sPointCodesArr)
            'For j = 0 To UBound(sPointCodesArr)
            '    oPointArray(1).Codes.TryAdd(sPointCodesArr(j))
            'Next j
            'Add link
            oLinkArray(i) = oCorridorLinks.Add(oPointArray, sSurfaceCodesArr)
            'For j = 0 To UBound(sSurfaceCodesArr)
            '    oLinkArray(i).Codes.TryAdd(sSurfaceCodesArr(j))
            'Next j
            'Assign the end point to the start point for the next link
            oPointArray(0) = oPointArray(1)
        Next

        'check whether the links form a shape, if any, add the shape
        If bFormShape Then
            corridorShapes.Add(oLinkArray, sShapeCodesArr)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsLong.Add(Utilities.Side, vSide)
        paramsLong.Add("NoOfLinks", vNoOfLinks)
        paramsString.Add("SurfaceCodes", vSurfaceCodes)
        paramsString.Add("PointCodes", vPointCodes)
        paramsString.Add("ShapeCodes", vShapeCodes)
        paramsDouble.Add("dW1", vW1)
        paramsDouble.Add("dZ1", vZ1)
        paramsDouble.Add("dW2", vW2)
        paramsDouble.Add("dZ2", vZ2)
        paramsDouble.Add("dW3", vW3)
        paramsDouble.Add("dZ3", vZ3)
        paramsDouble.Add("dW4", vW4)
        paramsDouble.Add("dZ4", vZ4)
        paramsDouble.Add("dW5", vW5)
        paramsDouble.Add("dZ5", vZ5)
        paramsDouble.Add("dW6", vW6)
        paramsDouble.Add("dZ6", vZ6)
        paramsDouble.Add("dW7", vW7)
        paramsDouble.Add("dZ7", vZ7)
        paramsDouble.Add("dW8", vW8)
        paramsDouble.Add("dZ8", vZ8)
        paramsDouble.Add("dW9", vW9)
        paramsDouble.Add("dZ9", vZ9)
        paramsDouble.Add("dW10", vW10)
        paramsDouble.Add("dZ10", vZ10)
        paramsDouble.Add("dW11", vW11)
        paramsDouble.Add("dZ11", vZ11)
        paramsDouble.Add("dW12", vW12)
        paramsDouble.Add("dZ12", vZ12)

    End Sub

    '--------------------------------------------------
    ' Fill the codes of points/links/shapes
    Private Sub FillCodesFromTable(ByVal sPointCodesArray(,) As String)
        'Check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

        sPointCodesArray(0, 0) = "" ' all point codes are removed
        sPointCodesArray(1, 0) = ""
        sPointCodesArray(2, 0) = ""
        sPointCodesArray(3, 0) = ""
        sPointCodesArray(4, 0) = ""
        sPointCodesArray(5, 0) = ""
        sPointCodesArray(6, 0) = ""
        sPointCodesArray(7, 0) = ""
        sPointCodesArray(8, 0) = ""
        sPointCodesArray(9, 0) = ""
        sPointCodesArray(10, 0) = ""
        sPointCodesArray(11, 0) = ""
        sPointCodesArray(12, 0) = ""

    End Sub
End Class
