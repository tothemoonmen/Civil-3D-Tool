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

Public Class ShoulderExtendSubbase
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ShoulderExtendSubbase
    '
    '   Description: Insert a paved shoulder, with the subbase layer extended to a daylight point.
    '
    ' Logical Names: Name                 Type       Optional   Default value    Description
    '                -------------------------------------------------------------------------------------
    '                Shoulder Width       Alignment  yes        none             Alignment to define Shoulder Width
    '
    '    Parameters: Name               Type    Optional    Default Value    Description
    '                -----------------------------------------------------------------------
    '                InsertLeft         long    yes         kRight          Side of Shoulder
    '                ShoulderWidth      double  yes         8.0             Shoulder Width
    '                ShoulderUseSuperelevation long no      0               List of options (a) No (b) Left Outside Shoulder (c) Left Inside Shoulder (d) Right Inside Shoulder (e) Right Outside Shoulder
    '                ShoulderDefaultSlope  double   no      -0.06           Specifies default slope of the sholder if superelevation slopes are not specified.  Numeric, Grade type -6%
    '                HoldDaylightSlope  long    yes         True            Hold Daylight Slope
    '                DaylightSlope      double  yes         0.25(4:1)       The value of the fixed slope of the daylight link, used if “hold slope option is used.
    '                DaylightWidth      double  yes         5.4             The value of the fixed width of the daylight link, used if “hold width option is used.
    '                SubbaseUseSuperelevation long no       0               Specifies to use superelevation slope for subbase  Selection list (a) Outside shoulder slope, (b) Inside shoulder slope, (c) No
    '                SubbaseDefaultSlope  double   no       -0.06           Specifies default slope of the subbase if superelevation slopes are not specified.  Numeric, Grade type -6%
    '                Pave1Extension     double  yes         0.0             Pave1 Extension
    '                Pave2Extension     double  yes         0.0             Pave2 Extension
    '                BaseExtension      double  yes         0.0             Base Extension
    '                Pave1Depth         double  yes         0.083           Pave1 Depth
    '                Pave2Depth         double  yes         0.083           Pave2 Depth
    '                BaseDepth          double  yes         0.333           Base Depth
    '                SubbaseDepth       double  yes         1.0             Subbase Depth
    '
    ' --------------------------------------------------------------------------
    ' Default values for input parameters

    Private Const SideDefault = Utilities.Right
    Private Const ShoulderWidthDefatult = 8.0#
    Private Const ShoulderUseSuperelevationDefault = 0
    Private Const ShoulderDefaultSlopeDefault = -0.06
    Private Const HoldDaylightSlopeDefault = Utilities.ITrue
    Private Const DaylightSlopeDefault = 0.25
    Private Const DaylightWidthDefault = 5.4
    Private Const SubbaseUseSuperelevationDefault = 0
    Private Const SubbaseDefaultSlope = -0.06
    Private Const Pave1ExtensionDefault = 0.0#
    Private Const Pave2ExtensionDefault = 0.0#
    Private Const BaseExtensionDefault = 0.0#
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.333
    Private Const SubbaseDepthDefault = 1.0#

    Private Const SumOfPoints = 15
    Private Const SumOfLinks = 12
    Private Const SumOfShapes = 6

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong
        oParamLong = oParamsLong.Add("TargetHA", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "6190"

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
        oParamsLong.Add("ShoulderUseSuperelevation", ShoulderUseSuperelevationDefault)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("ShoulderDefaultSlope", ShoulderDefaultSlopeDefault)
        oParamsLong.Add("HoldDaylightSlope", HoldDaylightSlopeDefault)
        oParamsDouble.Add("DaylightSlope", DaylightSlopeDefault)
        oParamsDouble.Add("DaylightWidth", DaylightWidthDefault)
        oParamsLong.Add("SubbaseUseSuperelevation", SubbaseUseSuperelevationDefault)
        oParamsDouble.Add("SubbaseDefaultSlope", SubbaseDefaultSlope)
        oParamsDouble.Add("Pave1Extension", Pave1ExtensionDefault)
        oParamsDouble.Add("Pave2Extension", Pave2ExtensionDefault)
        oParamsDouble.Add("BaseExtension", BaseExtensionDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)

    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
        ' This macro does not provide any output parameters
        ' Get the corridor stateobject
        'Dim oRwyState As AeccCorridorState
        'oRwyState = GetCorridorState()

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam
        oParam = oParamsDouble.Add("Shoulder Width", ShoulderWidthDefatult)
        oParam.DisplayName = "6109"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Shoulder Slope", ShoulderDefaultSlopeDefault)
        oParam.DisplayName = "6111"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Slope", 0)
        oParam.DisplayName = "6180"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "6181"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "6182"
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ShoulderWidth", "ShoulderExtendSubbase")
            vShoulderWidth = ShoulderWidthDefatult
        End If


        Dim vShoulderUseSuperelevation As Long
        Try
            vShoulderUseSuperelevation = oParamsLong.Value("ShoulderUseSuperelevation")
        Catch
            vShoulderUseSuperelevation = ShoulderUseSuperelevationDefault
        End Try

        Dim vShoulderSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vShoulderSlopeDirection = oParamsLong.Value("ShoulderSlopeDirection")
        Catch
            vShoulderSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vShoulderDefaultSlope As Double
        Try
            vShoulderDefaultSlope = oParamsDouble.Value("ShoulderDefaultSlope")
        Catch
            vShoulderDefaultSlope = ShoulderDefaultSlopeDefault
        End Try


        Dim vHoldDaylightSlope As Long
        Try
            vHoldDaylightSlope = oParamsLong.Value("HoldDaylightSlope")
        Catch
            vHoldDaylightSlope = HoldDaylightSlopeDefault
        End Try


        Dim vDaylightSlope As Double
        Try
            vDaylightSlope = oParamsDouble.Value("DaylightSlope")
        Catch
            vDaylightSlope = DaylightSlopeDefault
        End Try

        If vDaylightSlope <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DaylightSlope", "ShoulderExtendSubbase")
            vDaylightSlope = DaylightSlopeDefault
        End If

        Dim vDaylightWidth As Double
        Try
            vDaylightWidth = oParamsDouble.Value("DaylightWidth")
        Catch
            vDaylightWidth = DaylightWidthDefault
        End Try

        If vDaylightWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "DaylightWidth", "ShoulderExtendSubbase")
            vDaylightWidth = DaylightWidthDefault
        End If

        Dim vSubbaseUseSuperelevation As Long
        Try
            vSubbaseUseSuperelevation = oParamsLong.Value("SubbaseUseSuperelevation")
        Catch
            vSubbaseUseSuperelevation = SubbaseUseSuperelevationDefault
        End Try


        Dim vSubbaseDefaultSlope As Double
        Try
            vSubbaseDefaultSlope = oParamsDouble.Value("SubbaseDefaultSlope")
        Catch
            vSubbaseDefaultSlope = SubbaseDefaultSlope
        End Try


        Dim vPave1Extension As Double
        Try
            vPave1Extension = oParamsDouble.Value("Pave1Extension")
        Catch
            vPave1Extension = Pave1ExtensionDefault
        End Try


        If vPave1Extension < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Extension", "ShoulderExtendSubbase")
            vPave1Extension = Pave1ExtensionDefault
        End If

        Dim vPave2Extension As Double
        Try
            vPave2Extension = oParamsDouble.Value("Pave2Extension")
        Catch
            vPave2Extension = Pave2ExtensionDefault
        End Try


        If vPave2Extension < vPave1Extension Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "Pave2Extension", "ShoulderExtendSubbase")
            vPave2Extension = Pave2ExtensionDefault
        End If

        Dim vBaseExtension As Double
        Try
            vBaseExtension = oParamsDouble.Value("BaseExtension")
        Catch
            vBaseExtension = BaseExtensionDefault
        End Try


        If vBaseExtension < vPave2Extension Then
            Utilities.RecordError(corridorState, CorridorError.ValueTooSmall, "BaseExtension", "ShoulderExtendSubbase")
            vBaseExtension = BaseExtensionDefault
        End If

        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "ShoulderExtendSubbase")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "ShoulderExtendSubbase")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try


        If vBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "ShoulderExtendSubbase")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "ShoulderExtendSubbase")
            vSubbaseDepth = SubbaseDepthDefault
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
                offsetTarget = oParamsOffsetTarget.Value("TargetHA")
            Catch
                offsetTarget = Nothing
            End Try

            If Not offsetTarget Is Nothing Then
                Dim dOffsetToThisAlignment As Double
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, offsetTarget, Utilities.GetSide(vSide), dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA", "ShoulderExtendSubbase")
                    dOffsetToThisAlignment = dFlip * vShoulderWidth + oOrigin.Offset
                End If

                If vSide = Utilities.Left Then
                    vShoulderWidth = oOrigin.Offset - dOffsetToThisAlignment
                    ' Judge whether or not the left alignment is left to the base alignment
                    If dOffsetToThisAlignment > oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftMedianWidth", "ShoulderExtendSubbase")
                        Exit Sub
                    End If
                Else
                    vShoulderWidth = dOffsetToThisAlignment - oOrigin.Offset
                    ' Judge whether or not the right alignment is right to the base alignment
                    If dOffsetToThisAlignment < oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightMedianWidth", "ShoulderExtendSubbase")
                        Exit Sub
                    End If
                End If
            End If
        End If

        ' Get Shoulder Slope and Subbase Slope
        Dim dShoulderSlope As Double
        Dim dSubbaseSlope As Double
        'both slopes are in % format

        dShoulderSlope = vShoulderDefaultSlope
        dSubbaseSlope = vSubbaseDefaultSlope

        If corridorState.Mode <> CorridorMode.Layout Then
            If nVersion < 2012 Then
                Try
                    If vShoulderUseSuperelevation = 0 Then
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                    ElseIf vShoulderUseSuperelevation = 1 Then
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                    End If
                Catch
                End Try
            Else ' R2012 0 - No, 1 - Left Outside Shoulder, 2 - Left Inside Shoulder, 3 - Right Inside Shoulder, 4 - Right Outside Shoulder
                If vShoulderUseSuperelevation = 0 Then
                ElseIf vShoulderUseSuperelevation = 1 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Outside Shoulder
                    Catch
                    End Try
                ElseIf vShoulderUseSuperelevation = 2 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, True) 'Left Inside Shoulder
                    Catch
                    End Try
                ElseIf vShoulderUseSuperelevation = 3 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Inside Shoulder
                    Catch
                    End Try
                ElseIf vShoulderUseSuperelevation = 4 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, False) 'Right Outside Shoulder
                    Catch
                    End Try
                End If
            End If

            Try
                If nVersion < 2012 Then
                    If vSubbaseUseSuperelevation = 0 Then
                        dSubbaseSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, CBool((vSide = Utilities.Left)))
                    ElseIf vSubbaseUseSuperelevation = 1 Then
                        dSubbaseSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, CBool((vSide = Utilities.Left)))
                    End If
                Else
                    'from 2012 version, the right/left is determined by vShoulderUseSuperelevation's side
                    Dim isLeft As Boolean
                    isLeft = CBool((vSide = Utilities.Left))

                    If vShoulderUseSuperelevation = 1 Or vShoulderUseSuperelevation = 2 Then
                        isLeft = True
                    ElseIf vShoulderUseSuperelevation = 3 Or vShoulderUseSuperelevation = 4 Then
                        isLeft = False
                    End If

                    If vSubbaseUseSuperelevation = 0 Then
                        dSubbaseSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, isLeft)
                    ElseIf vSubbaseUseSuperelevation = 1 Then
                        dSubbaseSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, isLeft)
                    End If
                End If
            Catch
            End Try
        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dShoulderSlope = -dShoulderSlope
            dSubbaseSlope = -dSubbaseSlope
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

        ' Define boolean parameters to judge whether or not the point exist?
        Dim bExistPoint3 As Boolean
        Dim bExistPoint14 As Boolean ' left side point14
        Dim bExistPoint15 As Boolean ' left side point15

        bExistPoint3 = False
        bExistPoint14 = False
        bExistPoint15 = False

        'from 1 to c_nSumOfPoints corresponding to P1 to P15
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        dHorzArray(2) = dHorzArray(1) + dFlip * vShoulderWidth
        dVertArray(2) = dVertArray(1) + vShoulderWidth * dShoulderSlope

        dHorzArray(10) = dHorzArray(1)
        dVertArray(10) = dVertArray(1) - vPave1Depth

        dHorzArray(9) = dHorzArray(10)
        dVertArray(9) = dVertArray(10) - vPave2Depth

        dHorzArray(8) = dHorzArray(9)
        dVertArray(8) = dVertArray(9) - vBaseDepth

        dHorzArray(12) = dHorzArray(8)
        dVertArray(12) = dVertArray(8) - vSubbaseDepth

        Dim dDaylightSlope As Double
        Dim dDaylightWidth As Double
        If vHoldDaylightSlope = Utilities.ITrue Then
            dDaylightSlope = -vDaylightSlope
            dDaylightWidth = Abs((-dVertArray(12) + dVertArray(2) - (dHorzArray(2) - dHorzArray(12)) * dFlip * dSubbaseSlope) / (-dDaylightSlope + dSubbaseSlope))
        Else
            dDaylightWidth = vDaylightWidth
            dDaylightSlope = (dVertArray(12) + (vShoulderWidth + dDaylightWidth) * dSubbaseSlope - dVertArray(2)) / dDaylightWidth
        End If
        dHorzArray(11) = dHorzArray(2) + dFlip * dDaylightWidth
        dVertArray(11) = dVertArray(12) + (dHorzArray(11) - dHorzArray(12)) * dSubbaseSlope * dFlip

        ' pave1
        dHorzArray(10) = dHorzArray(1)
        dVertArray(10) = dVertArray(1) - vPave1Depth

        dHorzArray(4) = dHorzArray(1) + (vShoulderWidth + vPave1Extension) * dFlip
        dVertArray(4) = dVertArray(10) + (vShoulderWidth + vPave1Extension) * dShoulderSlope

        ' Judge point3 is exist?
        If (dHorzArray(4) >= dHorzArray(2) + vPave1Depth / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Right) Or _
           (dHorzArray(4) <= dHorzArray(2) + vPave1Depth / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Left) Then
            dHorzArray(4) = dHorzArray(2) + vPave1Depth / (dShoulderSlope - dDaylightSlope) * dFlip
            dVertArray(4) = dVertArray(10) + (dHorzArray(4) - dHorzArray(10)) * dShoulderSlope * dFlip
        Else
            dHorzArray(3) = dHorzArray(1) + (vShoulderWidth + vPave1Extension) * dFlip
            dVertArray(3) = dVertArray(2) + (vPave1Extension) * dDaylightSlope
            bExistPoint3 = True
        End If
        ' pave2
        dHorzArray(9) = dHorzArray(10)
        dVertArray(9) = dVertArray(10) - vPave2Depth

        dHorzArray(5) = dHorzArray(10) + (vShoulderWidth + vPave2Extension) * dFlip
        dVertArray(5) = dVertArray(10) + (vShoulderWidth + vPave2Extension) * dShoulderSlope

        dHorzArray(13) = dHorzArray(9) + (vShoulderWidth + vPave2Extension) * dFlip
        dVertArray(13) = dVertArray(9) + (vShoulderWidth + vPave2Extension) * dShoulderSlope

        If (dHorzArray(5) >= dHorzArray(2) + vPave1Depth / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Right) Or _
           (dHorzArray(5) <= dHorzArray(2) + vPave1Depth / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Left) Then
            dHorzArray(5) = dHorzArray(2) + vPave1Depth / (dShoulderSlope - dDaylightSlope) * dFlip
            dVertArray(5) = dVertArray(10) + (dHorzArray(5) - dHorzArray(10)) * dShoulderSlope * dFlip
        End If
        ' Judge point14 is exist?
        If (dHorzArray(13) >= dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Right) Or _
           (dHorzArray(13) <= dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Left) Then
            dHorzArray(13) = dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dShoulderSlope - dDaylightSlope) * dFlip
            dVertArray(13) = dVertArray(9) + (dHorzArray(13) - dHorzArray(9)) * dShoulderSlope * dFlip
            dHorzArray(14) = dHorzArray(13)
            dVertArray(14) = dVertArray(13)
            bExistPoint14 = True
        End If
        If dHorzArray(5) = dHorzArray(2) + vPave1Depth / (dShoulderSlope - dDaylightSlope) * dFlip And _
           ((dHorzArray(13) < dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Right) Or _
           (dHorzArray(13) > dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Left)) Then
            dHorzArray(14) = dHorzArray(13)
            dVertArray(14) = dVertArray(2) + (vPave2Extension) * dDaylightSlope
            bExistPoint14 = True
        End If
        ' base
        dHorzArray(8) = dHorzArray(9)
        dVertArray(8) = dVertArray(9) - vBaseDepth

        dHorzArray(6) = dHorzArray(9) + (vShoulderWidth + vBaseExtension) * dFlip
        dVertArray(6) = dVertArray(9) + (vShoulderWidth + vBaseExtension) * dShoulderSlope

        dHorzArray(7) = dHorzArray(8) + (vShoulderWidth + vBaseExtension) * dFlip
        dVertArray(7) = dVertArray(8) + (vShoulderWidth + vBaseExtension) * dShoulderSlope

        If (dHorzArray(6) >= dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Right) Or _
           (dHorzArray(6) <= dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dShoulderSlope - dDaylightSlope * dFlip) And vSide = Utilities.Left) Then
            dHorzArray(6) = dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dShoulderSlope - dDaylightSlope) * dFlip
            dVertArray(6) = dVertArray(9) + (dHorzArray(6) - dHorzArray(9)) * dShoulderSlope * dFlip
        End If
        ' Judge point15 is exist?
        If (dHorzArray(7) >= dHorzArray(2) + (vPave1Depth + vPave2Depth + vBaseDepth) / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Right) Or _
           (dHorzArray(7) <= dHorzArray(2) + (vPave1Depth + vPave2Depth + vBaseDepth) / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Left) Then
            dHorzArray(7) = dHorzArray(2) + (vPave1Depth + vPave2Depth + vBaseDepth) / (dShoulderSlope - dDaylightSlope) * dFlip
            dVertArray(7) = dVertArray(8) + (dHorzArray(7) - dHorzArray(8)) * dShoulderSlope * dFlip
            dHorzArray(15) = dHorzArray(7)
            dVertArray(15) = dVertArray(7)
            bExistPoint15 = True
        End If
        If dHorzArray(6) = dHorzArray(2) + (vPave1Depth + vPave2Depth) / (dShoulderSlope - dDaylightSlope) * dFlip And _
           ((dHorzArray(7) < dHorzArray(2) + (vPave1Depth + vPave2Depth + vBaseDepth) / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Right) Or _
           (dHorzArray(7) > dHorzArray(2) + (vPave1Depth + vPave2Depth + vBaseDepth) / (dShoulderSlope - dDaylightSlope) * dFlip And vSide = Utilities.Left)) Then
            dHorzArray(15) = dHorzArray(7)
            dVertArray(15) = dVertArray(2) + (vBaseExtension) * dDaylightSlope
            bExistPoint15 = True
        End If


        ' Set Outputparameters

        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Shoulder Width", vShoulderWidth)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "6109"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If

        oParamDouble = oParamsDouble.Add("Shoulder Slope", dShoulderSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "6111"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If
        ' Fix defect#815807. The value of "Daylight Slope" should not be inversed.
        oParamDouble = oParamsDouble.Add("Daylight Slope", -Abs(dDaylightSlope))
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "6180"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdSlope
        End If

        oParamDouble = oParamsDouble.Add("Daylight Offset", dHorzArray(11) + oOrigin.Offset)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "6181"
            oParamDouble.Access = ParamAccessType.Output
        End If

        oParamDouble = oParamsDouble.Add("Daylight Elevation", dVertArray(11) + oOrigin.Elevation)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "6182"
            oParamDouble.Access = ParamAccessType.Output
        End If


        ' Add points to oRwyState.Points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        '----------------------------------------------------------------
        ' Add points with codes
        Dim oPointArray(0 To SumOfPoints) As Point
        Dim i As Integer
        For i = 1 To SumOfPoints
            If i = 14 And bExistPoint14 = False Then GoTo Endloop
            If i = 15 And bExistPoint15 = False Then GoTo Endloop

            Dim code As String = sPointCodeArray(i, 0)
            If (code Is Nothing) Then
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), "")
            Else
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), code)
            End If
Endloop:
        Next

        '---------------------------------------------------------
        ' Create the subassembly links and shapes

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oLinkPointArray(1) As Point

        ' Shape1
        Dim oLinks1Left() As Link
        ' if point11 does not exist, this shape contains three links, else contain four links
        If bExistPoint3 = False Then
            ReDim oLinks1Left(3) 'As Link
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(2)
            oLinks1Left(0) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks1Left(0).Codes.TryAdd(sLinkCodeArray(1, 0))
            oLinks1Left(0).Codes.TryAdd(sLinkCodeArray(1, 1))
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(4)
            oLinks1Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(4)
            oLinkPointArray(1) = oPointArray(10)
            oLinks1Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(10)
            oLinkPointArray(1) = oPointArray(1)
            oLinks1Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            ReDim oLinks1Left(4) 'As Link
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(2)
            oLinks1Left(0) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks1Left(0).Codes.TryAdd(sLinkCodeArray(1, 0))
            oLinks1Left(0).Codes.TryAdd(sLinkCodeArray(1, 1))
            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(3)
            oLinks1Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(4)
            oLinks1Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(4)
            oLinkPointArray(1) = oPointArray(10)
            oLinks1Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(10)
            oLinkPointArray(1) = oPointArray(1)
            oLinks1Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        corridorShapes.Add(oLinks1Left, sShapeCodeArray(1))

        ' Shape2 Left
        Dim oLinks2Left() As Link
        ' if point29 does not exist, this shape contains four links, else contain five links
        If bExistPoint14 = False Then
            ReDim oLinks2Left(3) 'As Link
            oLinkPointArray(0) = oPointArray(10)
            oLinkPointArray(1) = oPointArray(5)
            oLinks2Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(7, 0))
            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(13)
            oLinks2Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(13)
            oLinkPointArray(1) = oPointArray(9)
            oLinks2Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(9)
            oLinkPointArray(1) = oPointArray(10)
            oLinks2Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            ReDim oLinks2Left(4) 'As Link
            oLinkPointArray(0) = oPointArray(10)
            oLinkPointArray(1) = oPointArray(5)
            oLinks2Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(7, 0))
            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(14)
            oLinks2Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(14)
            oLinkPointArray(1) = oPointArray(13)
            oLinks2Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(13)
            oLinkPointArray(1) = oPointArray(9)
            oLinks2Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(9)
            oLinkPointArray(1) = oPointArray(10)
            oLinks2Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        corridorShapes.Add(oLinks2Left, sShapeCodeArray(2))

        ' Shape3 Left
        Dim oLinks3Left() As Link
        ' if point30 does not exist, this shape contains four links, else contain five links
        If bExistPoint15 = False Then
            ReDim oLinks3Left(3) ' As Link
            oLinkPointArray(0) = oPointArray(9)
            oLinkPointArray(1) = oPointArray(6)
            oLinks3Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(10, 0))
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(7)
            oLinks3Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(8)
            oLinks3Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(9)
            oLinks3Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            ReDim oLinks3Left(4) 'As Link
            oLinkPointArray(0) = oPointArray(9)
            oLinkPointArray(1) = oPointArray(6)
            oLinks3Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(10, 0))
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(15)
            oLinks3Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(15)
            oLinkPointArray(1) = oPointArray(7)
            oLinks3Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(8)
            oLinks3Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(9)
            oLinks3Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        corridorShapes.Add(oLinks3Left, sShapeCodeArray(4))

        ' Shape4 Left
        Dim oLinks4Left() As Link
        ' if point30 exists, this shape contains 5 links
        ' else if point29 exists, this shape contains 7 links
        ' else if point11 exists, this shape contains 8 links
        ' else, this shape contains 9 links
        If bExistPoint15 = True Then
            ReDim oLinks4Left(4) 'As Link
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(7)
            oLinks4Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0))
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(15)
            oLinks4Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(15)
            oLinkPointArray(1) = oPointArray(11)
            oLinks4Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks4Left(2).Codes.TryAdd(sLinkCodeArray(2, 0))
            oLinks4Left(2).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(11)
            oLinkPointArray(1) = oPointArray(12)
            oLinks4Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks4Left(3).Codes.TryAdd(sLinkCodeArray(4, 0))
            oLinks4Left(3).Codes.TryAdd(sLinkCodeArray(4, 1))
            oLinkPointArray(0) = oPointArray(12)
            oLinkPointArray(1) = oPointArray(8)
            oLinks4Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
        ElseIf bExistPoint14 = True Then
            ReDim oLinks4Left(6) 'As Link
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(7)
            oLinks4Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0))
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(6)
            oLinks4Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(13)
            oLinks4Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(13)
            oLinkPointArray(1) = oPointArray(14)
            oLinks4Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(14)
            oLinkPointArray(1) = oPointArray(11)
            oLinks4Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks4Left(4).Codes.TryAdd(sLinkCodeArray(2, 0))
            oLinks4Left(4).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(11)
            oLinkPointArray(1) = oPointArray(12)
            oLinks4Left(5) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks4Left(5).Codes.TryAdd(sLinkCodeArray(4, 0))
            oLinks4Left(5).Codes.TryAdd(sLinkCodeArray(4, 1))
            oLinkPointArray(0) = oPointArray(12)
            oLinkPointArray(1) = oPointArray(8)
            oLinks4Left(6) = oCorridorLinks.Add(oLinkPointArray, "")
        ElseIf bExistPoint3 = False Then
            ReDim oLinks4Left(7) 'As Link
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(7)
            oLinks4Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0))
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(6)
            oLinks4Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(13)
            oLinks4Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(13)
            oLinkPointArray(1) = oPointArray(5)
            oLinks4Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(4)
            oLinks4Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(4)
            oLinkPointArray(1) = oPointArray(11)
            oLinks4Left(5) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks4Left(5).Codes.TryAdd(sLinkCodeArray(2, 0))
            oLinks4Left(5).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(11)
            oLinkPointArray(1) = oPointArray(12)
            oLinks4Left(6) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks4Left(6).Codes.TryAdd(sLinkCodeArray(4, 0))
            oLinks4Left(6).Codes.TryAdd(sLinkCodeArray(4, 1))
            oLinkPointArray(0) = oPointArray(12)
            oLinkPointArray(1) = oPointArray(8)
            oLinks4Left(7) = oCorridorLinks.Add(oLinkPointArray, "")
        Else
            ReDim oLinks4Left(8) 'As Link
            oLinkPointArray(0) = oPointArray(8)
            oLinkPointArray(1) = oPointArray(7)
            oLinks4Left(0) = oCorridorLinks.Add(oLinkPointArray, sLinkCodeArray(11, 0))
            oLinkPointArray(0) = oPointArray(7)
            oLinkPointArray(1) = oPointArray(6)
            oLinks4Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(6)
            oLinkPointArray(1) = oPointArray(13)
            oLinks4Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(13)
            oLinkPointArray(1) = oPointArray(5)
            oLinks4Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(4)
            oLinks4Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(4)
            oLinkPointArray(1) = oPointArray(3)
            oLinks4Left(5) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(11)
            oLinks4Left(6) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks4Left(6).Codes.TryAdd(sLinkCodeArray(2, 0))
            oLinks4Left(6).Codes.TryAdd(sLinkCodeArray(2, 1))
            oLinkPointArray(0) = oPointArray(11)
            oLinkPointArray(1) = oPointArray(12)
            oLinks4Left(7) = oCorridorLinks.Add(oLinkPointArray, "")
            oLinks4Left(7).Codes.TryAdd(sLinkCodeArray(4, 0))
            oLinks4Left(7).Codes.TryAdd(sLinkCodeArray(4, 1))
            oLinkPointArray(0) = oPointArray(12)
            oLinkPointArray(1) = oPointArray(8)
            oLinks4Left(8) = oCorridorLinks.Add(oLinkPointArray, "")
        End If
        corridorShapes.Add(oLinks4Left, sShapeCodeArray(5))

        ' Shape5 Left
        ' Shape6 Left
        ' In some case when point29 or point 30 or point11 exists, one or two other shapes isolated maybe appear, so need shape5 & shape6 which not explain in specifications
        Dim oLinks5Left() As Link
        Dim oLinks6Left() As Link
        If bExistPoint15 = True Then
            If bExistPoint14 = True Then
                ' 5
                If (oPointArray(14).Elevation <> oPointArray(13).Elevation) Or (oPointArray(14).Offset <> oPointArray(13).Offset) Then
                    ReDim oLinks5Left(2) 'As Link
                    oLinkPointArray(0) = oPointArray(14)
                    oLinkPointArray(1) = oPointArray(6)
                    oLinks5Left(0) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(6)
                    oLinkPointArray(1) = oPointArray(13)
                    oLinks5Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(13)
                    oLinkPointArray(1) = oPointArray(14)
                    oLinks5Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
                    corridorShapes.Add(oLinks5Left, sShapeCodeArray(5))
                End If
                ' 6
                If bExistPoint3 = True Then
                    ReDim oLinks6Left(2) 'As Link
                    oLinkPointArray(0) = oPointArray(3)
                    oLinkPointArray(1) = oPointArray(5)
                    oLinks6Left(0) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(5)
                    oLinkPointArray(1) = oPointArray(4)
                    oLinks6Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(4)
                    oLinkPointArray(1) = oPointArray(3)
                    oLinks6Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
                    corridorShapes.Add(oLinks6Left, sShapeCodeArray(6))
                End If
            Else
                If bExistPoint3 = True Then
                    ' 5
                    ReDim oLinks5Left(4) 'As Link
                    oLinkPointArray(0) = oPointArray(6)
                    oLinkPointArray(1) = oPointArray(13)
                    oLinks5Left(0) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(13)
                    oLinkPointArray(1) = oPointArray(5)
                    oLinks5Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(5)
                    oLinkPointArray(1) = oPointArray(4)
                    oLinks5Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(4)
                    oLinkPointArray(1) = oPointArray(3)
                    oLinks5Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(3)
                    oLinkPointArray(1) = oPointArray(6)
                    oLinks5Left(4) = oCorridorLinks.Add(oLinkPointArray, "")
                Else
                    ' 5
                    ReDim oLinks5Left(3) 'As Link
                    oLinkPointArray(0) = oPointArray(6)
                    oLinkPointArray(1) = oPointArray(13)
                    oLinks5Left(0) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(13)
                    oLinkPointArray(1) = oPointArray(5)
                    oLinks5Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(5)
                    oLinkPointArray(1) = oPointArray(4)
                    oLinks5Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(4)
                    oLinkPointArray(1) = oPointArray(6)
                    oLinks5Left(3) = oCorridorLinks.Add(oLinkPointArray, "")
                End If
                corridorShapes.Add(oLinks5Left, sShapeCodeArray(5))
            End If
        ElseIf bExistPoint14 = True Then
            If bExistPoint3 = True Then
                ReDim oLinks6Left(2) 'As Link
                oLinkPointArray(0) = oPointArray(3)
                oLinkPointArray(1) = oPointArray(5)
                oLinks6Left(0) = oCorridorLinks.Add(oLinkPointArray, "")
                oLinkPointArray(0) = oPointArray(5)
                oLinkPointArray(1) = oPointArray(4)
                oLinks6Left(1) = oCorridorLinks.Add(oLinkPointArray, "")
                oLinkPointArray(0) = oPointArray(4)
                oLinkPointArray(1) = oPointArray(3)
                oLinks6Left(2) = oCorridorLinks.Add(oLinkPointArray, "")
                corridorShapes.Add(oLinks6Left, sShapeCodeArray(5))
            End If
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("ShoulderWidth", vShoulderWidth)
        oParamsLong.Add("ShoulderUseSuperelevation", vShoulderUseSuperelevation)
        oParamsDouble.Add("ShoulderDefaultSlope", vShoulderDefaultSlope)
        oParamsLong.Add("HoldDaylightSlope", vHoldDaylightSlope)
        oParamsDouble.Add("DaylightSlope", vDaylightSlope) ' Note: the meaning of the parameter is default value.
        oParamsDouble.Add("DaylightWidth", vDaylightWidth) ' Note: the meaning of the parameter is default value.
        oParamsLong.Add("SubbaseUseSuperelevation", vSubbaseUseSuperelevation)
        oParamsDouble.Add("SubbaseDefaultSlope", vSubbaseDefaultSlope)
        oParamsDouble.Add("Pave1Extension", vPave1Extension)
        oParamsDouble.Add("Pave2Extension", vPave2Extension)
        oParamsDouble.Add("BaseExtension", vBaseExtension)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        'On Error GoTo ErrorHandle

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)
        sPointCodeArray(2, 0) = Codes.EPS.Code
        sPointCodeArray(4, 0) = Codes.EPSPave1.Code
        sPointCodeArray(13, 0) = Codes.EPSPave2.Code
        sPointCodeArray(7, 0) = Codes.EPSBase.Code
        sPointCodeArray(11, 0) = Codes.DaylightSub.Code


        sLinkCodeArray(1, 0) = Codes.Top.Code
        sLinkCodeArray(1, 1) = Codes.Pave.Code
        sLinkCodeArray(7, 0) = Codes.Pave1.Code
        sLinkCodeArray(10, 0) = Codes.Pave2.Code
        sLinkCodeArray(11, 0) = Codes.Base.Code
        sLinkCodeArray(2, 0) = Codes.Top.Code
        sLinkCodeArray(2, 1) = Codes.Gravel.Code
        sLinkCodeArray(4, 0) = Codes.SubBase.Code
        sLinkCodeArray(4, 1) = Codes.Datum.Code

        sShapeCodeArray(1) = Codes.Pave1.Code
        sShapeCodeArray(2) = Codes.Pave2.Code
        sShapeCodeArray(3) = Codes.Pave.Code
        sShapeCodeArray(4) = Codes.Base.Code
        sShapeCodeArray(5) = Codes.SubBase.Code
        sShapeCodeArray(6) = Codes.Gravel.Code

    End Sub
End Class
