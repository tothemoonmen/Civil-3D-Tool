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
Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager


Public Class ShoulderMultilayerVaryingWidth
    Inherits SATemplate


    ' Default values for input parameters
    Private Const SideDefault = Utilities.Right
    Private Const ShoulderWidthDefault = 8.0#
    Private Const UseSuperelevationSlopeDefault = 0
    Private Const ShoulderSlopeDefault = 8.0#
    Private Const DaylightTypeDefault = 0

    Private Const DaylightSlopeDefault = 0.5#
    Private Const DaylightWidthDefault = 2.0#

    Private ShoulderPavesNameDefault() As String = {"", "SP1", "SP2", "SP3", "SP4", "SP5", "SP6", "SP7", "SP8", "SP9", "SP10"}
    Private ShoulderPavesDepthDefault() As Double = {0.0#, 0.025#, 0.025#, 0.025#, 0.025#, 0.025#, 0.025#, 0.025#, 0.025#, 0.025#, 0.025#}
    Private ShoulderPavesInsideExtendedWidthDefault() As Double = {0.0#, 0.0#, 0.0#, 0.0#, 0.0#, 0.0#, 0.0#, 0.0#, 0.0#, 0.0#, 0.0#}

    Private vSide As Integer
    Private vShoulderWidth As Double
    Private vUseSuperelevationSlope As Long
    Private vShoulderSlopeDirection As Long
    Private vShoulderSlope As Double

    Private vDaylightType As Integer ' 0 for slope and 1 for width
    Private vDaylightSlope As Double
    Private vDaylightWidth As Double
    Private vShoulderPaveNames(11) As String
    Private vShoulderPaveDepths(11) As Double
    Private vShoulderPaveInsideExtendedWidths(11) As Double

    'corridor state data
    Private oAlignmentId As ObjectId
    Private oOrigin As PointInMem
    Private oFlip As Double

    'sa related data
    Private oDaylightElevation As Double
    Private oDaylightSlope As Double

    '''start elevation is positive, from origin point 
    Private Function DrawSingleLayer(ByVal cs As CorridorState, ByVal layerId As Integer, ByVal insideStartWidth As Double, ByVal startElevation As Double) As Double
        Dim nextStartWidth As Double = 0.0

        Dim X1 As Double 'layer outside upper point's width
        Dim Y1 As Double 'layer outside upper point's elevation from startElevation, positive
        X1 = -(Me.oDaylightElevation + startElevation) / (Me.oDaylightSlope - Me.vShoulderSlope)
        Y1 = Me.vShoulderSlope * X1

        Dim X2 As Double 'layer outside lower point's width
        Dim Y2 As Double 'layer outside lower point's elevation from startElevation, positive
        X2 = -(Me.oDaylightElevation + startElevation + Me.vShoulderPaveDepths(layerId)) / (Me.oDaylightSlope - Me.vShoulderSlope)
        Y2 = X2 * Me.oDaylightSlope + Me.oDaylightElevation + startElevation

        Dim X3 As Double 'layer inside lower
        Dim Y3 As Double 'layer inside lower
        X3 = insideStartWidth + Me.vShoulderPaveInsideExtendedWidths(layerId)
        Y3 = X3 * Me.vShoulderSlope - Me.vShoulderPaveDepths(layerId)

        Dim X4 As Double
        Dim Y4 As Double
        X4 = X3
        Y4 = Y3 + Me.vShoulderPaveDepths(layerId)
        nextStartWidth = -(Me.oDaylightElevation + startElevation + Me.vShoulderPaveDepths(layerId)) / (Me.oDaylightSlope - Me.vShoulderSlope)

        Dim p1, p2, p3, p4 As Point
        If (X3 < X1) Then
            'four links
            p1 = cs.Points.Add(Me.oFlip * X1, Y1 - startElevation, "")
            p2 = cs.Points.Add(Me.oFlip * X2, Y2 - startElevation, "")
            p3 = cs.Points.Add(Me.oFlip * X3, Y3 - startElevation, "")
            p4 = cs.Points.Add(Me.oFlip * X4, Y4 - startElevation, "")

            Select Case layerId
                Case 1
                    p1.Codes.TryAdd(Codes.EPS.Code)
                    p2.Codes.TryAdd(Codes.EPSPave1.Code)
                Case 2
                    p2.Codes.TryAdd(Codes.EPSPave2.Code)
                Case 3
                    p2.Codes.TryAdd(Codes.EPSBase1.Code)
                Case 4
                    p2.Codes.TryAdd(Codes.EPSBase2.Code)
                Case 5
                    p2.Codes.TryAdd(Codes.EPSBase3.Code)
                Case 6
                    p2.Codes.TryAdd(Codes.EPSBase4.Code)
                Case 7
                    p2.Codes.TryAdd(Codes.EPSSubBase1.Code)
                Case 8
                    p2.Codes.TryAdd(Codes.EPSSubBase2.Code)
                Case 9
                    p2.Codes.TryAdd(Codes.EPSSubBase3.Code)
                Case 10
                    p2.Codes.TryAdd(Codes.DaylightSub.Code)
            End Select
            Dim l1, l2, l3, l4 As Link

            l1 = cs.Links.Add(p1, p2, "")
            l2 = cs.Links.Add(p2, p3, "")
            l3 = cs.Links.Add(p3, p4, "")
            l4 = cs.Links.Add(p4, p1, "")

            Select Case layerId
                Case 1
                    l4.Codes.TryAdd(Codes.Top.Code)
                    l4.Codes.TryAdd(Codes.Pave.Code)
                    l2.Codes.TryAdd(Codes.Pave1.Code)
                Case 2
                    l2.Codes.TryAdd(Codes.Pave2.Code)
                Case 3
                    l2.Codes.TryAdd(Codes.Base1.Code)
                Case 4
                    l2.Codes.TryAdd(Codes.Base2.Code)
                Case 5
                    l2.Codes.TryAdd(Codes.Base3.Code)
                Case 6
                    l2.Codes.TryAdd(Codes.Base4.Code)
                Case 7
                    l2.Codes.TryAdd(Codes.Subbase1.Code)
                Case 8
                    l2.Codes.TryAdd(Codes.Subbase2.Code)
                Case 9
                    l2.Codes.TryAdd(Codes.Subbase3.Code)
                Case 10
                    l2.Codes.TryAdd(Codes.Datum.Code)
                    l2.Codes.TryAdd(Codes.SubBase.Code)
            End Select

            Select Case layerId
                Case 1
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Pave.Code)
                Case 2
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Pave1.Code)
                Case 3
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Pave2.Code)
                Case 4
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Base1.Code)
                Case 5
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Base2.Code)
                Case 6
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Base3.Code)
                Case 7
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Base4.Code)
                Case 8
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Subbase1.Code)
                Case 9
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Subbase2.Code)
                Case 10
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Subbase3.Code)
            End Select
            nextStartWidth = Me.vShoulderPaveInsideExtendedWidths(layerId) + insideStartWidth
        End If

        If (X1 <= X3 And X3 < X2) Then
            'only three links
            Dim X0, Y0 As Double
            X0 = X3
            Y0 = Me.oDaylightElevation + startElevation + Me.oDaylightSlope * X0

            p1 = cs.Points.Add(Me.oFlip * X0, Y0 - startElevation, "")
            p2 = cs.Points.Add(Me.oFlip * X2, Y2 - startElevation, "")
            p3 = cs.Points.Add(Me.oFlip * X3, Y3 - startElevation, "")

            Select Case layerId
                Case 1
                    p1.Codes.TryAdd(Codes.EPS.Code)
                    p2.Codes.TryAdd(Codes.EPSPave1.Code)
                Case 2
                    p2.Codes.TryAdd(Codes.EPSPave2.Code)
                Case 3
                    p2.Codes.TryAdd(Codes.EPSBase1.Code)
                Case 4
                    p2.Codes.TryAdd(Codes.EPSBase2.Code)
                Case 5
                    p2.Codes.TryAdd(Codes.EPSBase3.Code)
                Case 6
                    p2.Codes.TryAdd(Codes.EPSBase4.Code)
                Case 7
                    p2.Codes.TryAdd(Codes.EPSSubBase1.Code)
                Case 8
                    p2.Codes.TryAdd(Codes.EPSSubBase2.Code)
                Case 9
                    p2.Codes.TryAdd(Codes.EPSSubBase3.Code)
                Case 10
                    p2.Codes.TryAdd(Codes.DaylightSub.Code)
            End Select

            Dim l1, l2, l3, l4 As Link

            l1 = cs.Links.Add(p1, p2, "")
            l2 = cs.Links.Add(p2, p3, "")
            l3 = cs.Links.Add(p3, p1, "")
            l4 = cs.Links.Add(p3, p1, "")

            Select Case layerId
                Case 1
                    l4.Codes.TryAdd(Codes.Top.Code)
                    l4.Codes.TryAdd(Codes.Pave.Code)
                    l2.Codes.TryAdd(Codes.Pave1.Code)
                Case 2
                    l2.Codes.TryAdd(Codes.Pave2.Code)
                Case 3
                    l2.Codes.TryAdd(Codes.Base1.Code)
                Case 4
                    l2.Codes.TryAdd(Codes.Base2.Code)
                Case 5
                    l2.Codes.TryAdd(Codes.Base3.Code)
                Case 6
                    l2.Codes.TryAdd(Codes.Base4.Code)
                Case 7
                    l2.Codes.TryAdd(Codes.Subbase1.Code)
                Case 8
                    l2.Codes.TryAdd(Codes.Subbase2.Code)
                Case 9
                    l2.Codes.TryAdd(Codes.Subbase3.Code)
                Case 10
                    l2.Codes.TryAdd(Codes.Datum.Code)
                    l2.Codes.TryAdd(Codes.SubBase.Code)
            End Select

            Select Case layerId
                Case 1
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Pave.Code)
                Case 2
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Pave1.Code)
                Case 3
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Pave2.Code)
                Case 4
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Base1.Code)
                Case 5
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Base2.Code)
                Case 6
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Base3.Code)
                Case 7
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Base4.Code)
                Case 8
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Subbase1.Code)
                Case 9
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Subbase2.Code)
                Case 10
                    cs.Shapes.Add(l1, l2, l3, l4, Codes.Subbase3.Code)
            End Select
            nextStartWidth = Me.vShoulderPaveInsideExtendedWidths(layerId) + insideStartWidth
        End If

        'add daylight link, and output parameter
        If (layerId = 10) Then
            Dim offset, elevation As Double
            offset = Me.oFlip * X2
            elevation = Y2 - startElevation
            Dim offset0 = Me.oFlip * Me.vShoulderWidth
            Dim elevation0 = Me.vShoulderSlope * Me.vShoulderWidth
            Dim p11, p22 As Point
            p11 = cs.Points.Add(offset0, elevation0, "")
            p22 = cs.Points.Add(offset, elevation, "")
            cs.Links.Add(p11, p22, "")


            'output parameters
            Dim paramsDouble As ParamDoubleCollection
            paramsDouble = cs.ParamsDouble
            Dim oParamDouble As ParamDouble

            oParamDouble = paramsDouble.Add("Daylight Slope", -Abs(Me.vDaylightSlope))
            If oParamDouble IsNot Nothing Then
                oParamDouble.DisplayName = "12091"
                oParamDouble.Access = ParamAccessType.Output
                oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdSlope
            End If

            oParamDouble = paramsDouble.Add("Daylight Offset", Me.oFlip * X2)
            If (oParamDouble IsNot Nothing) Then
                oParamDouble.DisplayName = "12092"
                oParamDouble.Access = ParamAccessType.Output
            End If

            oParamDouble = paramsDouble.Add("Daylight Elevation", Me.oOrigin.Elevation - startElevation + Y2)
            If (oParamDouble IsNot Nothing) Then
                oParamDouble.DisplayName = "12093"
                oParamDouble.Access = ParamAccessType.Output
            End If
        End If


        Return nextStartWidth
    End Function
    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        ' Add the logical names we use in this script
        oParamLong = oParamsLong.Add("Shoulder Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12090"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler ''

        Dim oD As ParamDoubleCollection
        oD = corridorState.ParamsDouble

        Dim oL As ParamLongCollection
        oL = corridorState.ParamsLong

        Dim oS As ParamStringCollection
        oS = corridorState.ParamsString


        ' Add the input parameters we use in this script

        oL.Add(Utilities.Side, SideDefault)
        oD.Add("ShoulderWidth", ShoulderWidthDefault)
        oL.Add("UseSuperelevationSlope", UseSuperelevationSlopeDefault)
        oL.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oD.Add("ShoulderSlope", ShoulderSlopeDefault)
        oL.Add("DaylightType", DaylightTypeDefault)
        oD.Add("DaylightSlope", DaylightSlopeDefault)
        oD.Add("DaylightWidth", DaylightWidthDefault)


        Dim i As Integer
        For i = 1 To 10
            oS.Add("ShoulderPave" + i.ToString() + "Name", ShoulderPavesNameDefault(i))
            oD.Add("ShoulderPave" + i.ToString() + "Depth", ShoulderPavesDepthDefault(2))
            If i <> 1 Then
                oD.Add("ShoulderPave" + i.ToString() + "InsideExtendedWidth", ShoulderPavesInsideExtendedWidthDefault(2))
            End If
        Next

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler


        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Slope", 0)
        oParam.DisplayName = "12091"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "12092"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "12093"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    Private Function InitializeParameters(ByVal cs As CorridorState) As Boolean
        Dim offsetTarget As ParamOffsetTargetCollection
        offsetTarget = cs.ParamsOffsetTarget

        Utilities.GetAlignmentAndOrigin(cs, Me.oAlignmentId, Me.oOrigin)

        ' Retrieve parameter buckets from the corridor state

        Dim pDouble As ParamDoubleCollection
        pDouble = cs.ParamsDouble

        Dim pLong As ParamLongCollection
        pLong = cs.ParamsLong

        Dim pString As ParamStringCollection
        pString = cs.ParamsString

        Try
            Me.vSide = pLong.Value(Utilities.Side)
        Catch ex As Exception
            Me.vSide = SideDefault
        End Try

        If (Me.vSide = Utilities.Left) Then
            Me.oFlip = -1
        Else
            Me.oFlip = 1
        End If

        Try
            Me.vShoulderWidth = pDouble.Value("ShoulderWidth")
        Catch ex As Exception
            Me.vShoulderWidth = ShoulderWidthDefault
        End Try

        If Me.vShoulderWidth < 0.0# Then
            Utilities.RecordError(cs, CorridorError.ValueShouldNotBeLessThanZero, "ShoulderWidth", "ShoulderMultiLayerVaryingWidth")
            Me.vShoulderWidth = ShoulderWidthDefault
        End If

        Try
            Me.vUseSuperelevationSlope = pLong.Value("UseSuperelevationSlope")
        Catch ex As Exception
            Me.vUseSuperelevationSlope = UseSuperelevationSlopeDefault
        End Try

        Try
            vShoulderSlopeDirection = pLong.Value("ShoulderSlopeDirection")
        Catch
            vShoulderSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Try
            Me.vShoulderSlope = pDouble.Value("ShoulderSlope")
        Catch ex As Exception
            Me.vShoulderSlope = ShoulderSlopeDefault
        End Try

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(cs)

        If cs.Mode <> CorridorMode.Layout Then
            If nVersion < 2012 Then
                'Try
                '    Me.vShoulderSlope = Utilities.GetSlope("SO", cs, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                'Catch
                'End Try
                If vUseSuperelevationSlope = 0 Then
                ElseIf vUseSuperelevationSlope = 1 Then
                    Try
                        Me.vShoulderSlope = Utilities.GetSlope("SO", cs, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                    Catch
                    End Try
                Else
                    Try
                        Me.vShoulderSlope = Utilities.GetSlope("SI", cs, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                    Catch
                    End Try
                End If
            Else ' R2012 0 - No, 1 - Left Outside Shoulder, 2 - Left Inside Shoulder, 3 - Right Inside Shoulder, 4 - Right Outside Shoulder
                If vUseSuperelevationSlope = 0 Then
                ElseIf vUseSuperelevationSlope = 1 Then
                    Try
                        Me.vShoulderSlope = Utilities.GetSlope("SO", cs, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Outside Shoulder
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 2 Then
                    Try
                        Me.vShoulderSlope = Utilities.GetSlope("SI", cs, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Inside Shoulder
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 3 Then
                    Try
                        Me.vShoulderSlope = Utilities.GetSlope("SI", cs, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Inside Shoulder
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 4 Then
                    Try
                        Me.vShoulderSlope = Utilities.GetSlope("SO", cs, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Outside Shoulder
                    Catch
                    End Try
                End If
            End If
        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            Me.vShoulderSlope = -Me.vShoulderSlope
        End If

        Try
            Me.vDaylightType = pLong.Value("DaylightType")
        Catch ex As Exception
            Me.vDaylightType = DaylightTypeDefault
        End Try

        Try
            Me.vDaylightSlope = pDouble.Value("DaylightSlope")
        Catch ex As Exception
            Me.vDaylightType = DaylightSlopeDefault
        End Try

        Try
            Me.vDaylightWidth = pDouble.Value("DaylightWidth")
        Catch ex As Exception
            Me.vDaylightWidth = DaylightWidthDefault
        End Try

        If Me.vDaylightWidth < 0 Then
            Utilities.RecordError(cs, CorridorError.ValueShouldNotBeLessThanZero, "DaylightWidth", "ShoulderMultiLayerVaryingWidth")
            Me.vDaylightWidth = DaylightWidthDefault
        End If

        If Me.vDaylightWidth = 0.0 Then
            Me.vDaylightWidth = 0.001
        End If

        Me.vDaylightSlope = -Me.vDaylightSlope

        Dim i As Integer
        For i = 1 To 10
            Try

                Me.vShoulderPaveNames(i) = pString.Value("ShoulderPave" + i.ToString() + "Name")
            Catch ex As Exception
                Me.vShoulderPaveNames(i) = Me.ShoulderPavesNameDefault(i)
            End Try

            Try
                Me.vShoulderPaveDepths(i) = pDouble.Value("ShoulderPave" + i.ToString() + "Depth")
            Catch ex As Exception
                Me.vShoulderPaveDepths(i) = Me.ShoulderPavesDepthDefault(i)
            End Try

            If Me.vShoulderPaveDepths(i) < 0.0# Then
                Utilities.RecordError(cs, CorridorError.ValueShouldNotBeLessThanZero, "ShoulderPave" + i.ToString() + "Depth", "ShoulderMultiLayerVaryingWidth")
                Me.vShoulderPaveDepths(i) = ShoulderPavesDepthDefault(i)
            End If

            Try
                Me.vShoulderPaveInsideExtendedWidths(i) = pDouble.Value("ShoulderPave" + i.ToString() + "InsideExtendedWidth")
            Catch ex As Exception
                Me.vShoulderPaveInsideExtendedWidths(i) = Me.ShoulderPavesInsideExtendedWidthDefault(i)
            End Try

            If Me.vShoulderPaveInsideExtendedWidths(i) < 0.0# Then
                Utilities.RecordError(cs, CorridorError.ValueShouldNotBeLessThanZero, "ShoulderPave" + i.ToString() + "InsideExtendedWidth", "ShoulderMultiLayerVaryingWidth")
                Me.vShoulderPaveInsideExtendedWidths(i) = ShoulderPavesInsideExtendedWidthDefault(i)
            End If
        Next
        'override width if logical name is defined
        If Me.vShoulderPaveDepths(1) = 0.0# Then
            Utilities.RecordError(cs, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "ShoulderPave1Depth", "ShoulderMultiLayerVaryingWidth")
            Me.vShoulderPaveDepths(1) = ShoulderPavesDepthDefault(1)
        End If

        Dim oShoulderWidthTarget As WidthOffsetTarget = Nothing
        Try
            oShoulderWidthTarget = offsetTarget.Value("Shoulder Width")
        Catch
        End Try

        If oShoulderWidthTarget IsNot Nothing And cs.Mode <> CorridorMode.Layout Then

            Dim dOffsetToThisAlignment As Double
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double
            If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, cs.CurrentStation, oShoulderWidthTarget, Utilities.GetSide(vSide), dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
            Else
                Utilities.RecordError(cs, CorridorError.LogicalNameNotFound, "ShoulderWidth", "ShoulderMultilayerVaryingWidth")
                dOffsetToThisAlignment = oFlip * vShoulderWidth + oOrigin.Offset
            End If

            If vSide = Utilities.Left Then
                vShoulderWidth = oOrigin.Offset - dOffsetToThisAlignment
                ' Judge whether or not the left alignment is left to the base alignment
                If dOffsetToThisAlignment > oOrigin.Offset Then
                    Utilities.RecordError(cs, CorridorError.ValueInABadPosition, "Left shoulder width", "ShoulderMultilayerVaryingWidth")
                    vShoulderWidth = 0.0
                End If
            Else
                vShoulderWidth = dOffsetToThisAlignment - oOrigin.Offset
                ' Judge whether or not the right alignment is right to the base alignment
                If dOffsetToThisAlignment < oOrigin.Offset Then
                    Utilities.RecordError(cs, CorridorError.ValueInABadPosition, "Right shoulder width", "ShoulderMultilayerVaryingWidth")
                    vShoulderWidth = 0.0
                End If
            End If
        End If

        'the sum depths of 10 layers
        Dim wholeDepth As Double = 0.0
        For i = 1 To 10
            wholeDepth += Me.vShoulderPaveDepths(i)
        Next

        'use daylight slope to draw single layer, convert daylight width if necessary
        If (Me.vDaylightType = 1) Then
            Me.vDaylightSlope = Me.vShoulderSlope - wholeDepth / Me.vDaylightWidth
        End If

        Dim shoulderDepth As Double = Me.vShoulderSlope * Me.vShoulderWidth
        Me.oDaylightElevation = -Me.vDaylightSlope * Me.vShoulderWidth + shoulderDepth
        Me.oDaylightSlope = Me.vDaylightSlope

        Return True
    End Function

    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        InitializeParameters(corridorState)

        Dim layerIter As Integer = 1
        Dim startWidth As Double = 0
        Dim startElevation As Double = 0

        For layerIter = 1 To 10

            If (Me.vShoulderPaveDepths(layerIter) <> 0.0) Then
                Dim nextStartWidth As Double
                nextStartWidth = DrawSingleLayer(corridorState, layerIter, startWidth, startElevation)
                startWidth = nextStartWidth
                startElevation = startElevation + Me.vShoulderPaveDepths(layerIter)
            End If
        Next

    End Sub
End Class

