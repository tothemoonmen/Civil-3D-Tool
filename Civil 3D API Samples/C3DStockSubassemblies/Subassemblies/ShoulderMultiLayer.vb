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
Imports Autodesk.AutoCAD.Geometry

Public Class ShoulderMultiLayer
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ShoulderMultiLayer
    '
    '   Description: This subassembly inserts a shoulder that allows for 
    'superelevation control.  It also supports Pave 1 and Pave 2 Layer extension.
    '
    ' Logical Names: Name                 Type       Optional   Default value    Description
    '                -------------------------------------------------------------------------------------
    '                Shoulder Width       Alignment  yes        none             Alignment to define Shoulder Width
    '
    '    Parameters: Name                       Type    Optional    Default Value    Description
    '                ------------------------------------------------------------------------------------
    '                Side                       long    yes         kRight          Side of Shoulder
    '                ShoulderWidth              double  yes         8.0             Width from the attachment point to the shoulder hinge point
    '                Extension Pave 2           double  yes         0.167           Specifies how far the pave 2 layer extends from the attachment point
    '                Extension Pave 3           double  yes         0.333           Specifies how far the pave 3 layer extends from the attachment point
    '                UseSuperelevationSlope     long    no          0               List of options (a) No (b) Left Outside Shoulder (c) Left Inside Shoulder (d) Right Inside Shoulder (e) Right Outside Shoulder
    '                DefaultShoulderSlope       double  no          -0.06           Default slope of the shoulder if a superelevation slope is not specified.
    '                SubbaseDaylightType        long    yes         0               Select whether to hold the daylight link to a fixed slope with variable width, or hold it to a fixed width with variable slope
    '                DaylightSlope              double  yes         0.25(4:1)       The value of fixed slope (x : 1) of the daylight link
    '                DaylightWidth              double  yes         10              Value of the fixed width 
    '                Pave1Depth                 double  yes         0.083           Pave1 Depth
    '                Pave2Depth                 double  yes         0.083           Pave2 Depth
    '                Pave3Depth                 double  yes         0.083           Pave3 Depth
    '                Base1Depth                 double  yes         0.333           Base1 Depth
    '                Base2Depth                 double  yes         0.333           Base2 Depth
    '                Base3Depth                 double  yes         0.333           Base3 Depth
    '                Subbase1Depth              double  yes         1.0             Subbase1 Depth
    '                Subbase2Depth              double  yes         1.0             Subbase2 Depth
    '                Subbase3InnerDepth         double  yes         1.0             Subbase3 Inner Depth
    '                Subbase3OuterDepth         double  yes         1.0             Subbase3 Outer Depth
    '
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Enum UseSuperelevationSlopeTypes 'Use Superelevation Slope types supported
        OutsideShoulderSlope = 0
        InsideShoulderSlope = 1
        No = 2
    End Enum
    Private Enum SubbaseDaylightTypes
        HoldSlopeAdjustWidth = 0
        HoldWidthAdjustSlope = 1
    End Enum
    Private Const SideDefault = Utilities.Right
    Private Const ShoulderWidthDefatult = 8.0#
    Private Const ExtensionPave2Default = 0.167#
    Private Const ExtensionPave3Default = 0.333#
    Private Const UseSuperelevationSlopeDefault = UseSuperelevationSlopeTypes.OutsideShoulderSlope
    Private Const DefaultShoulderSlopeDefault = -0.06
    Private Const SubbaseDaylightTypeDefault = SubbaseDaylightTypes.HoldSlopeAdjustWidth
    Private Const DaylightSlopeDefault = 0.25
    Private Const DaylightWidthDefault = 10
    Private Const PaveDepthDefault = 0.083
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave1WidthDefault = 2.0
    Private Const Pave2DepthDefault = 0.083
    Private Const Pave2WidthDefault = 3.0
    Private Const Pave3DepthDefault = 0.083
    Private Const Base1DepthDefault = 0.333
    Private Const Base2DepthDefault = 0.333
    Private Const Base3DepthDefault = 0.333
    Private Const Subbase1DepthDefault = 1.0#
    Private Const Subbase2DepthDefault = 1.0#
    Private Const Subbase3InnerDepthDefault = 1.0#
    Private Const Subbase3OuterDepthDefault = 1.0#

    Private Const SumOfPoints = 22
    Private Const SumOfLinks = 32
    Private Const SumOfShapes = 9

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamslong.Add("Shoulder Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "11790"

    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("ShoulderWidth", ShoulderWidthDefatult)
        oParamsDouble.Add("ExtensionPave2", ExtensionPave2Default)
        oParamsDouble.Add("ExtensionPave3", ExtensionPave3Default)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDefault)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("ShoulderDefaultSlope", DefaultShoulderSlopeDefault)
        oParamsLong.Add("SubbaseDaylightType", SubbaseDaylightTypeDefault)
        oParamsDouble.Add("DaylightSlope", DaylightSlopeDefault)
        oParamsDouble.Add("DaylightWidth", DaylightWidthDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("Pave3Depth", Pave3DepthDefault)
        oParamsDouble.Add("Base1Depth", Base1DepthDefault)
        oParamsDouble.Add("Base2Depth", Base2DepthDefault)
        oParamsDouble.Add("Base3Depth", Base3DepthDefault)
        oParamsDouble.Add("Subbase1Depth", Subbase1DepthDefault)
        oParamsDouble.Add("Subbase2Depth", Subbase2DepthDefault)
        oParamsDouble.Add("Subbase3InnerDepth", Subbase3InnerDepthDefault)
        oParamsDouble.Add("Subbase3OuterDepth", Subbase3OuterDepthDefault)

    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam
        oParam = oParamsDouble.Add("Shoulder Width", ShoulderWidthDefatult)
        oParam.DisplayName = "11709"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Shoulder Slope", DefaultShoulderSlopeDefault)
        oParam.DisplayName = "11746"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Slope", 0)
        oParam.DisplayName = "11780"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "11782"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "11784"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim vShoulderWidth As Double
        Try
            vShoulderWidth = oParamsDouble.Value("ShoulderWidth")
        Catch
            vShoulderWidth = ShoulderWidthDefatult
        End Try

        If vShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ShoulderWidth", "ShoulderMultiLayer")
            vShoulderWidth = ShoulderWidthDefatult
        End If

        Dim vExtensionPave2 As Double
        Try
            vExtensionPave2 = oParamsDouble.Value("ExtensionPave2")
        Catch
            vExtensionPave2 = ExtensionPave2Default
        End Try

        If vExtensionPave2 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ExtensionPave2", "ShoulderMultiLayer")
            vExtensionPave2 = ExtensionPave2Default
        End If

        Dim vExtensionPave3 As Double
        Try
            vExtensionPave3 = oParamsDouble.Value("ExtensionPave3")
        Catch
            vExtensionPave3 = ExtensionPave3Default
        End Try

        If vExtensionPave3 < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ExtensionPave3", "ShoulderMultiLayer")
            vExtensionPave3 = ExtensionPave3Default
        End If

        Dim vUseSuperelevationSlope As Long
        Try
            vUseSuperelevationSlope = oParamsLong.Value("UseSuperelevationSlope")
        Catch
            vUseSuperelevationSlope = UseSuperelevationSlopeDefault
        End Try

        Dim vShoulderSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vShoulderSlopeDirection = oParamsLong.Value("ShoulderSlopeDirection")
        Catch
            vShoulderSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vDefaultShoulderSlope As Double
        Try
            vDefaultShoulderSlope = oParamsDouble.Value("ShoulderDefaultSlope")
        Catch
            vDefaultShoulderSlope = DefaultShoulderSlopeDefault
        End Try


        Dim vSubbaseDaylightType As Long
        Try
            vSubbaseDaylightType = oParamsLong.Value("SubbaseDaylightType")
        Catch
            vSubbaseDaylightType = SubbaseDaylightTypeDefault
        End Try


        Dim vDaylightSlope As Double
        Try
            vDaylightSlope = oParamsDouble.Value("DaylightSlope")
        Catch
            vDaylightSlope = DaylightSlopeDefault
        End Try

        Dim vDaylightWidth As Double
        Try
            vDaylightWidth = oParamsDouble.Value("DaylightWidth")
        Catch
            vDaylightWidth = DaylightWidthDefault
        End Try

        If vDaylightWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DaylightWidth", "ShoulderMultiLayer")
            vDaylightWidth = DaylightWidthDefault
        End If

        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try



        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "ShoulderMultiLayer")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "ShoulderMultiLayer")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vPave3Depth As Double
        Try
            vPave3Depth = oParamsDouble.Value("Pave3Depth")
        Catch
            vPave3Depth = Pave3DepthDefault
        End Try


        If vPave3Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave3Depth", "ShoulderMultiLayer")
            vPave3Depth = Pave3DepthDefault
        End If

        Dim vBase1Depth As Double
        Try
            vBase1Depth = oParamsDouble.Value("Base1Depth")
        Catch
            vBase1Depth = Base1DepthDefault
        End Try


        If vBase1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Base1Depth", "ShoulderMultiLayer")
            vBase1Depth = Base1DepthDefault
        End If

        Dim vBase2Depth As Double
        Try
            vBase2Depth = oParamsDouble.Value("Base2Depth")
        Catch
            vBase2Depth = Base2DepthDefault
        End Try


        If vBase2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Base2Depth", "ShoulderMultiLayer")
            vBase2Depth = Base2DepthDefault
        End If

        Dim vBase3Depth As Double
        Try
            vBase3Depth = oParamsDouble.Value("Base3Depth")
        Catch
            vBase3Depth = Base3DepthDefault
        End Try


        If vBase3Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Base3Depth", "ShoulderMultiLayer")
            vBase3Depth = Base3DepthDefault
        End If


        Dim vSubbase1Depth As Double
        Try
            vSubbase1Depth = oParamsDouble.Value("Subbase1Depth")
        Catch
            vSubbase1Depth = Subbase1DepthDefault
        End Try

        If vSubbase1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase1Depth", "ShoulderMultiLayer")
        End If

        Dim vSubbase2Depth As Double
        Try
            vSubbase2Depth = oParamsDouble.Value("Subbase2Depth")
        Catch
            vSubbase2Depth = Subbase2DepthDefault
        End Try

        If vSubbase2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase2Depth", "ShoulderMultiLayer")
        End If

        Dim vSubbase3InnerDepth As Double
        Try
            vSubbase3InnerDepth = oParamsDouble.Value("Subbase3InnerDepth")
        Catch
            vSubbase3InnerDepth = Subbase3InnerDepthDefault
        End Try

        If vSubbase3InnerDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase3InnerDepth", "ShoulderMultiLayer")
        End If

        Dim vSubbase3OuterDepth As Double
        Try
            vSubbase3OuterDepth = oParamsDouble.Value("Subbase3OuterDepth")
        Catch
            vSubbase3OuterDepth = Subbase3OuterDepthDefault
        End Try

        If vSubbase3OuterDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Subbase3OuterDepth", "ShoulderMultiLayer")
        End If

        ' flip about Y-axis
        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim nVersion As Integer
        nVersion = Utilities.GetVersionInt(corridorState)

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
        '---------------------------------------------------------

        ' Get runtime logical assignment ("Left Median Width" & "Right Median Width")
        If corridorState.Mode = CorridorMode.Layout Then
        Else
            '---------------------------------------------------------
            ' Get profile we're currently working from
            Dim offsetTarget As WidthOffsetTarget 'width or offset target
            offsetTarget = Nothing
            Try
                offsetTarget = oParamsOffsetTarget.Value("Shoulder Width")
            Catch
                offsetTarget = Nothing
            End Try

            If Not offsetTarget Is Nothing Then
                Dim dOffsetToThisAlignment As Double
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, offsetTarget, Utilities.GetSide(vSide), dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Shoulder Width", "ShoulderMultiLayer")
                    dOffsetToThisAlignment = dFlip * vShoulderWidth + oOrigin.Offset
                End If

                If vSide = Utilities.Left Then
                    vShoulderWidth = oOrigin.Offset - dOffsetToThisAlignment
                    ' Judge whether or not the left alignment is left to the base alignment
                    If dOffsetToThisAlignment > oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Shoulder Width", "ShoulderMultiLayer")
                    End If
                Else
                    vShoulderWidth = dOffsetToThisAlignment - oOrigin.Offset
                    ' Judge whether or not the right alignment is right to the base alignment
                    If dOffsetToThisAlignment < oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Shoulder Width", "ShoulderMultiLayer")
                    End If
                End If
            End If
        End If

        ' Get Shoulder Slope and Subbase Slope
        Dim dShoulderSlope As Double

        'both slopes are in % format

        dShoulderSlope = vDefaultShoulderSlope

        If corridorState.Mode <> CorridorMode.Layout Then
            If nVersion < 2012 Then
                Try
                    If vUseSuperelevationSlope = 0 Then
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                    ElseIf vUseSuperelevationSlope = 1 Then
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                    End If
                Catch
                End Try
            Else ' R2012 0 - No, 1 - Left Outside Shoulder, 2 - Left Inside Shoulder, 3 - Right Inside Shoulder, 4 - Right Outside Shoulder
                If vUseSuperelevationSlope = 0 Then
                ElseIf vUseSuperelevationSlope = 1 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Outside Shoulder
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 2 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Inside Shoulder
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 3 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Inside Shoulder
                    Catch
                    End Try
                ElseIf vUseSuperelevationSlope = 4 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Outside Shoulder
                    Catch
                    End Try
                End If
            End If
        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dShoulderSlope = -dShoulderSlope
        End If

        'On Error GoTo ErrorHandler


        ' Define codes for points and links
        Dim sPointCodeArray(0 To SumOfPoints, 0) As String
        Dim sLinkCodeArray(0 To SumOfLinks, 0 To 1) As String
        Dim sShapeCodeArray(0 To SumOfShapes) As String
        FillCodesFromTable(sPointCodeArray, sLinkCodeArray, sShapeCodeArray)

        '---------------------------------------------------------
        ' Create the subassembly points

        ' Define point array
        Dim dHorzArray(0 To SumOfPoints) As Double
        Dim dVertArray(0 To SumOfPoints) As Double

        'from 1 to c_nSumOfPoints corresponding to P1 to P23
        Dim CurrentDepth As Double = 0.0#


        'P1,P10,P12,P14,P15,P16,P17,P18,P19,P20
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        CurrentDepth = vPave1Depth
        dHorzArray(10) = dHorzArray(1)
        dVertArray(10) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave2Depth
        dHorzArray(12) = dHorzArray(1)
        dVertArray(12) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave3Depth
        dHorzArray(14) = dHorzArray(1)
        dVertArray(14) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vBase1Depth
        dHorzArray(15) = dHorzArray(1)
        dVertArray(15) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vBase2Depth
        dHorzArray(16) = dHorzArray(1)
        dVertArray(16) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vBase3Depth
        dHorzArray(17) = dHorzArray(1)
        dVertArray(17) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vSubbase1Depth
        dHorzArray(18) = dHorzArray(1)
        dVertArray(18) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vSubbase2Depth
        dHorzArray(19) = dHorzArray(1)
        dVertArray(19) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vSubbase3InnerDepth
        dHorzArray(20) = dHorzArray(1)
        dVertArray(20) = dVertArray(1) - CurrentDepth

        'P11,P13
        dHorzArray(11) = dHorzArray(10) + dFlip * vExtensionPave2
        dVertArray(11) = dVertArray(10) + vExtensionPave2 * dShoulderSlope

        dHorzArray(13) = dHorzArray(12) + dFlip * vExtensionPave3
        dVertArray(13) = dVertArray(12) + vExtensionPave3 * dShoulderSlope

        'P21,P22 
        dHorzArray(21) = dHorzArray(12) + dFlip * vExtensionPave2
        dVertArray(21) = dVertArray(12) + vExtensionPave2 * dShoulderSlope

        dHorzArray(22) = dHorzArray(14) + dFlip * vExtensionPave3
        dVertArray(22) = dVertArray(14) + vExtensionPave3 * dShoulderSlope

        'P2
        dHorzArray(2) = dHorzArray(1) + dFlip * vShoulderWidth
        dVertArray(2) = dVertArray(1) + vShoulderWidth * dShoulderSlope

        Dim dDaylightSlope As Double
        Dim dDaylightWidth As Double
        Dim oPoint As Point2d = Nothing

        If vSubbaseDaylightType = SubbaseDaylightTypes.HoldSlopeAdjustWidth Then
            dDaylightSlope = -vDaylightSlope
        Else
            dDaylightWidth = vDaylightWidth
            If vSubbase3OuterDepth = 0 Then
                dDaylightSlope = (dVertArray(19) + (dHorzArray(2) + dDaylightWidth) * dShoulderSlope) / (dHorzArray(2) + dDaylightWidth)
            Else
                'Reference point: let P2 offset dDaylightWidth, and the vertical line has an intersection with Link 9.
                Dim dRefHorz As Double = dHorzArray(2) + dFlip * dDaylightWidth
                Dim dRefVert As Double = dVertArray(19) + dFlip * dRefHorz * dShoulderSlope
                Dim Link9 As Line2d = New Line2d(New Point2d(dHorzArray(19), dVertArray(19)), New Point2d(dRefHorz, dRefVert))
                dDaylightSlope = FindDaylightSlope(0, Utilities.BigDistance, Link9, dRefHorz, dRefVert, vSubbase3OuterDepth, dDaylightWidth, dHorzArray(2), dVertArray(2), dHorzArray(20), dVertArray(20))
            End If
        End If

        'P3,P4,P5,P6,P7,P8
        'Find P3
        oPoint = Utilities.GetIntersectionOf_Point1Slope1_Point2Slope2(dHorzArray(2), dVertArray(2), dDaylightSlope, dFlip, dHorzArray(14), dVertArray(14), dShoulderSlope, Utilities.BigDistance)
        If Not oPoint = Nothing Then
            dHorzArray(3) = oPoint.X
            dVertArray(3) = oPoint.Y
        Else
            Utilities.RecordError(corridorState, CorridorError.Failure, "Can not find P3", "ShoulderMultiLayer")
            Exit Sub
        End If

        'Find P4
        oPoint = Utilities.GetIntersectionOf_Point1Slope1_Point2Slope2(dHorzArray(2), dVertArray(2), dDaylightSlope, dFlip, dHorzArray(15), dVertArray(15), dShoulderSlope, Utilities.BigDistance)
        If Not oPoint = Nothing Then
            dHorzArray(4) = oPoint.X
            dVertArray(4) = oPoint.Y
        Else
            Utilities.RecordError(corridorState, CorridorError.Failure, "Can not find P4", "ShoulderMultiLayer")
            Exit Sub
        End If

        'Find P5
        oPoint = Utilities.GetIntersectionOf_Point1Slope1_Point2Slope2(dHorzArray(2), dVertArray(2), dDaylightSlope, dFlip, dHorzArray(16), dVertArray(16), dShoulderSlope, Utilities.BigDistance)
        If Not oPoint = Nothing Then
            dHorzArray(5) = oPoint.X
            dVertArray(5) = oPoint.Y
        Else
            Utilities.RecordError(corridorState, CorridorError.Failure, "Can not find P5", "ShoulderMultiLayer")
            Exit Sub
        End If

        'Find P6
        oPoint = Utilities.GetIntersectionOf_Point1Slope1_Point2Slope2(dHorzArray(2), dVertArray(2), dDaylightSlope, dFlip, dHorzArray(17), dVertArray(17), dShoulderSlope, Utilities.BigDistance)
        If Not oPoint = Nothing Then
            dHorzArray(6) = oPoint.X
            dVertArray(6) = oPoint.Y
        Else
            Utilities.RecordError(corridorState, CorridorError.Failure, "Can not find P6", "ShoulderMultiLayer")
            Exit Sub
        End If

        'Find P7
        oPoint = Utilities.GetIntersectionOf_Point1Slope1_Point2Slope2(dHorzArray(2), dVertArray(2), dDaylightSlope, dFlip, dHorzArray(18), dVertArray(18), dShoulderSlope, Utilities.BigDistance)
        If Not oPoint = Nothing Then
            dHorzArray(7) = oPoint.X
            dVertArray(7) = oPoint.Y
        Else
            Utilities.RecordError(corridorState, CorridorError.Failure, "Can not find P7", "ShoulderMultiLayer")
            Exit Sub
        End If

        'Find P8
        oPoint = Utilities.GetIntersectionOf_Point1Slope1_Point2Slope2(dHorzArray(2), dVertArray(2), dDaylightSlope, dFlip, dHorzArray(19), dVertArray(19), dShoulderSlope, Utilities.BigDistance)
        If Not oPoint = Nothing Then
            dHorzArray(8) = oPoint.X
            dVertArray(8) = oPoint.Y
        Else
            Utilities.RecordError(corridorState, CorridorError.Failure, "Can not find P8", "ShoulderMultiLayer")
            Exit Sub
        End If

        'Find P9 according to P8
        Dim dSubbase3Slope As Double = dFlip * (dVertArray(8) - vSubbase3OuterDepth - dVertArray(20)) / (dHorzArray(8) - dHorzArray(20))

        oPoint = Utilities.GetIntersectionOf_Point1Slope1_Point2Slope2(dHorzArray(2), dVertArray(2), dDaylightSlope, dFlip, dHorzArray(20), dVertArray(20), dSubbase3Slope, Utilities.BigDistance)
        If Not oPoint = Nothing Then
            dHorzArray(9) = oPoint.X
            dVertArray(9) = oPoint.Y
        Else
            Utilities.RecordError(corridorState, CorridorError.ValueTooLarge, "Subbase3OuterDepth", "ShoulderMultiLayer")
            Exit Sub
        End If

        ' Set Outputparameters
        Dim oParamDouble As ParamDouble
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Width", vShoulderWidth)
            oParamDouble.DisplayName = "11709"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        Catch
        End Try
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Slope", dShoulderSlope)
            oParamDouble.DisplayName = "11746"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        Try
            ' Fix defect#815807. The value of "Daylight Slope" should not be inversed.
            oParamDouble = oParamsDouble.Add("Daylight Slope", -Abs(dDaylightSlope))
            oParamDouble.DisplayName = "11780"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdSlope
        Catch
        End Try

        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", dHorzArray(9) + oOrigin.Offset)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "11782"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Daylight Elevation", dVertArray(9) + oOrigin.Elevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "11784"
            oParam.Access = ParamAccessType.Output
        End If


        ' Add points to oRwyState.Points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim corridorLinks As LinkCollection
        corridorLinks = corridorState.Links

        '----------------------------------------------------------------
        ' Add points with codes
        Dim oPointArray(0 To SumOfPoints) As Point
        Dim i As Integer
        For i = 1 To SumOfPoints
            oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i, 0))
        Next
        '---------------------------------------------------------
        ' Create the subassembly links and shapes

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkArray(0 To SumOfLinks) As Link
        Dim oLinkPointArray(1) As Point

        'Create all links
        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(12)
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(14)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(15)
        oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(16)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(17)
        oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(18)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(19)
        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(20)
        oLinkPointArray(1) = oPointArray(9)
        oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(15) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(16) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(9)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(17) = oCorridorLinks.Add(oLinkPointArray, "")

        'Left most links
        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(1)
        oLinkArray(18) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(12)
        oLinkArray(19) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(12)
        oLinkPointArray(1) = oPointArray(14)
        oLinkArray(20) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(15)
        oLinkPointArray(1) = oPointArray(14)
        oLinkArray(21) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(15)
        oLinkPointArray(1) = oPointArray(16)
        oLinkArray(22) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(17)
        oLinkPointArray(1) = oPointArray(16)
        oLinkArray(23) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(17)
        oLinkPointArray(1) = oPointArray(18)
        oLinkArray(24) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(19)
        oLinkPointArray(1) = oPointArray(18)
        oLinkArray(25) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(19)
        oLinkPointArray(1) = oPointArray(20)
        oLinkArray(26) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(21)
        oLinkPointArray(1) = oPointArray(11)
        oLinkArray(27) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(22)
        oLinkPointArray(1) = oPointArray(13)
        oLinkArray(28) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(21)
        oLinkArray(29) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(22)
        oLinkArray(30) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(12)
        oLinkPointArray(1) = oPointArray(21)
        oLinkArray(31) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(14)
        oLinkPointArray(1) = oPointArray(22)
        oLinkArray(32) = oCorridorLinks.Add(oLinkPointArray, "")

        For i = 1 To SumOfLinks
            corridorLinks.Item(i - 1).Codes.TryAdd(sLinkCodeArray(i, 0))
        Next
        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oTempLinks(7) As Link

        ' Shape1
        oTempLinks(0) = oLinkArray(1)
        oTempLinks(1) = oLinkArray(11)
        oTempLinks(2) = oLinkArray(30)
        oTempLinks(3) = oLinkArray(28)
        oTempLinks(4) = oLinkArray(29)
        oTempLinks(5) = oLinkArray(27)
        oTempLinks(6) = oLinkArray(2)
        oTempLinks(7) = oLinkArray(18)
        corridorShapes.Add(oTempLinks, Codes.SR.Code)

        ReDim oTempLinks(3)
        ' Shape2
        oTempLinks(0) = oLinkArray(19)
        oTempLinks(1) = oLinkArray(31)
        oTempLinks(2) = oLinkArray(27)
        oTempLinks(3) = oLinkArray(2)
        corridorShapes.Add(oTempLinks, Codes.Pave2.Code)

        ' Shape3
        oTempLinks(0) = oLinkArray(20)
        oTempLinks(1) = oLinkArray(32)
        oTempLinks(2) = oLinkArray(28)
        oTempLinks(3) = oLinkArray(3)
        corridorShapes.Add(oTempLinks, Codes.Pave3.Code)

        ' Shape4
        oTempLinks(0) = oLinkArray(4)
        oTempLinks(1) = oLinkArray(12)
        oTempLinks(2) = oLinkArray(5)
        oTempLinks(3) = oLinkArray(21)
        corridorShapes.Add(oTempLinks, Codes.Base1.Code)

        ' Shape5
        oTempLinks(0) = oLinkArray(5)
        oTempLinks(1) = oLinkArray(22)
        oTempLinks(2) = oLinkArray(6)
        oTempLinks(3) = oLinkArray(13)
        corridorShapes.Add(oTempLinks, Codes.Base2.Code)

        ' Shape6
        oTempLinks(0) = oLinkArray(6)
        oTempLinks(1) = oLinkArray(14)
        oTempLinks(2) = oLinkArray(7)
        oTempLinks(3) = oLinkArray(23)
        corridorShapes.Add(oTempLinks, Codes.Base3.Code)

        ' Shape7
        oTempLinks(0) = oLinkArray(7)
        oTempLinks(1) = oLinkArray(24)
        oTempLinks(2) = oLinkArray(8)
        oTempLinks(3) = oLinkArray(15)
        corridorShapes.Add(oTempLinks, Codes.Subbase1.Code)

        ' Shape8
        oTempLinks(0) = oLinkArray(8)
        oTempLinks(1) = oLinkArray(16)
        oTempLinks(2) = oLinkArray(9)
        oTempLinks(3) = oLinkArray(25)
        corridorShapes.Add(oTempLinks, Codes.Subbase2.Code)

        ' Shape9
        oTempLinks(0) = oLinkArray(9)
        oTempLinks(1) = oLinkArray(26)
        oTempLinks(2) = oLinkArray(10)
        oTempLinks(3) = oLinkArray(17)
        corridorShapes.Add(oTempLinks, Codes.Subbase3.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("ShoulderWidth", vShoulderWidth)
        oParamsLong.Add("UseSuperelevationSlope", vUseSuperelevationSlope)
        oParamsDouble.Add("ShoulderDefaultSlope", vDefaultShoulderSlope)
        oParamsLong.Add("SubbaseDaylightType", vSubbaseDaylightType)
        oParamsDouble.Add("DaylightSlope", vDaylightSlope) ' Note: the meaning of the parameter is default value.
        oParamsDouble.Add("DaylightWidth", vDaylightWidth) ' Note: the meaning of the parameter is default value.
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("Pave3Depth", vPave3Depth)
        oParamsDouble.Add("Base1Depth", vBase1Depth)
        oParamsDouble.Add("Base2Depth", vBase2Depth)
        oParamsDouble.Add("Base3Depth", vBase3Depth)
        oParamsDouble.Add("Subbase1Depth", vSubbase1Depth)
        oParamsDouble.Add("Subbase2Depth", vSubbase2Depth)
        oParamsDouble.Add("Subbase3InnerDepth", vSubbase3InnerDepth)
        oParamsDouble.Add("Subbase3OuterDepth", vSubbase3OuterDepth)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        'On Error GoTo ErrorHandle

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)
        sPointCodeArray(1, 0) = Codes.ETW.Code
        sPointCodeArray(2, 0) = Codes.Hinge.Code
        sPointCodeArray(11, 0) = Codes.EPSPave2.Code
        sPointCodeArray(13, 0) = Codes.EPSPave3.Code
        sPointCodeArray(3, 0) = Codes.EPSBase1.Code
        sPointCodeArray(4, 0) = Codes.EPSBase2.Code
        sPointCodeArray(5, 0) = Codes.EPSBase3.Code
        sPointCodeArray(6, 0) = Codes.EPSSubBase1.Code
        sPointCodeArray(7, 0) = Codes.EPSSubBase2.Code
        sPointCodeArray(8, 0) = Codes.EPSSubBase3.Code
        sPointCodeArray(9, 0) = Codes.DaylightSub.Code

        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.SR.Code
        sLinkCodeArray(2, 0) = Codes.Pave2.Code
        sLinkCodeArray(3, 0) = Codes.Pave3.Code
        sLinkCodeArray(4, 0) = Codes.Base1.Code
        sLinkCodeArray(5, 0) = Codes.Base2.Code
        sLinkCodeArray(6, 0) = Codes.Base3.Code
        sLinkCodeArray(7, 0) = Codes.Subbase1.Code
        sLinkCodeArray(8, 0) = Codes.Subbase2.Code
        sLinkCodeArray(9, 0) = Codes.Subbase3.Code
        sLinkCodeArray(10, 0) = Codes.Datum.Code

        Dim i As Integer
        For i = 11 To 17
            sLinkCodeArray(i, 0) = Codes.Slope_Link.Code
        Next

    End Sub
    Private Function FindDaylightSlope(ByVal dMin As Double, ByVal dMax As Double, ByVal Link9 As Line2d, ByVal dRefHorz As Double, ByVal dRefVert As Double, ByVal dSubbase3OuterDepth As Double, ByVal dDaylightWidth As Double, ByVal dP2Horz As Double, ByVal dP2Vert As Double, ByVal dP20Horz As Double, ByVal dP20Vert As Double) As Double

        Dim TempLink10 As Line2d
        Dim P2ToOffset As Line2d
        Dim TempP8Array As Point2d()
        Dim TempP8 As Point2d
        Dim Link10Slope As Double
        Dim PointOnLink10 As Point2d
        Dim dOffsetPointX As Double = dRefHorz
        Dim dOffsetPointY As Double = dRefVert
        Dim dCurrentDis As Double
        Dim dMid As Double = (dMin + dMax) / 2
        Dim Point1 As Point2d
        Dim Point2 As Point2d

        dOffsetPointY = dOffsetPointY - dMid
        Point1 = New Point2d(dP20Horz, dP20Vert)
        Point2 = New Point2d(dOffsetPointX, dOffsetPointY)
        TempLink10 = New Line2d(Point1, Point2)
        Link10Slope = (dOffsetPointY - dP20Vert) / (dOffsetPointX - dP20Horz)
        Point1 = New Point2d(dP2Horz, dP2Vert)
        Point2 = New Point2d(dOffsetPointX, dOffsetPointY)
        P2ToOffset = New Line2d(Point1, Point2)
        TempP8Array = P2ToOffset.IntersectWith(Link9)
        TempP8 = TempP8Array(0)
        PointOnLink10 = New Point2d(TempP8.X, dP20Vert + Link10Slope * TempP8.X)
        dCurrentDis = TempP8.Y - PointOnLink10.Y


        If Abs(dCurrentDis - dSubbase3OuterDepth) < 0.0000001 Then
            FindDaylightSlope = (dRefVert - dMid - dP2Vert) / dDaylightWidth
        Else
            If dCurrentDis < dSubbase3OuterDepth Then
                FindDaylightSlope = FindDaylightSlope(dMid, dMax, Link9, dRefHorz, dRefVert, dSubbase3OuterDepth, dDaylightWidth, dP2Horz, dP2Vert, dP20Horz, dP20Vert)
            Else
                FindDaylightSlope = FindDaylightSlope(dMin, dMid, Link9, dRefHorz, dRefVert, dSubbase3OuterDepth, dDaylightWidth, dP2Horz, dP2Vert, dP20Horz, dP20Vert)
            End If
        End If

    End Function
End Class
