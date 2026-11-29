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

Public Class ShoulderMultiSurface
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ShoulderMultiSurface
    '
    '   Description: This subassembly inserts a paved and earthen shoulder with 
    'all pavement, base, and subbase layers extended to subgrade shoulder point.
    '
    ' Logical Names: Name                 Type       Optional   Default value    Description
    '                -------------------------------------------------------------------------------------
    '                Shoulder Width       Alignment  yes        none             Alignment to define Shoulder Width
    '
    '    Parameters: Name                       Type    Optional    Default Value    Description
    '                ------------------------------------------------------------------------------------
    '                Side                       long    yes         kRight          Side of Shoulder
    '                Pave1Depth                 double  yes         0.083           Pave1 Depth
    '                Pave2Depth                 double  yes         0.083           Pave2 Depth
    '                Pave3Depth                 double  yes         0.083           Pave3 Depth
    '                Pave4Depth                 double  yes         0.083           Pave4 Depth
    '                Pave5Depth                 double  yes         0.083           Pave5 Depth
    '                Pave6Depth                 double  yes         0.083           Pave6 Depth
    '                Pave7Depth                 double  yes         0.083           Pave7 Depth
    '                Pave8Depth                 double  yes         0.083           Pave8 Depth
    '                Pave9Depth                 double  yes         0.083           Pave9 Depth
    '                Pave10Depth                double  yes         0.083           Pave10 Depth
    '                PavedShoulderWidth         double  no          3               Width of the Shoulder that is paved.
    '                PavedShoulderSlopeSpecification long no        0               Specifies how the paved shoulder slope will be calculated User also has the option to set a parameter reference and use the Pavement Slope of an adjacent lane to define the top slopes of the shoulder.  The behavior of the top of shoulder slope when this option is selected is described in the Behavior Section.  
    '                DefaultPavedShoulderSlope  double  no          -0.06           Default cross slope of the paved shoulder surface. 
    '                EarthenedShoulderWidth     double  no          3               Width of the Shoulder that is unpaved.
    '                EarthenedShoulderSlopeSpecification long no    0               Specifies how the paved shoulder slope will be calculated User also has the option to set a parameter reference and use the Pavement Slope of an adjacent lane to define the top slopes of the shoulder.  The behavior of the top of shoulder slope when this option is selected is described in the Behavior Section.  
    '                DefaultEarthenedShoulderSlope double no        -0.04           Default cross slope of the unpaved shoulder surface. 
    '                DaylightWidth              double  yes         3              Value of the fixed width   
    '                DaylightSlope              double  yes         0.5(2:1)       The value of fixed slope (x : 1) of the daylight link
    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Enum PavedShoulderSlopeSpecificationTypes 'Paved Shoulder Slope Specification types supported
        kDefault = 0
        kUseInsideShoulderSE = 1
        kUseOutsideShoulderSE = 2
    End Enum
    Private Enum EarthenedShoulderSlopeSpecificationTypes 'Earthened Shoulder Slope Specification types supported
        kDefault = 0
        kUseInsideShoulderSE = 1
        kUseOutsideShoulderSE = 2
    End Enum
    Private Enum SubbaseDaylightTypes
        HoldSlopeAdjustWidth = 0
        HoldWidthAdjustSlope = 1
    End Enum
    Private Const SideDefault = Utilities.Right
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const Pave3DepthDefault = 0.083
    Private Const Pave4DepthDefault = 0.083
    Private Const Pave5DepthDefault = 0.083
    Private Const Pave6DepthDefault = 0.083
    Private Const Pave7DepthDefault = 0.083
    Private Const Pave8DepthDefault = 0.083
    Private Const Pave9DepthDefault = 0.083
    Private Const Pave10DepthDefault = 0.083
    Private Const PavedShoulderWidthDefault = 3
    Private Const PavedShoulderSlopeSpecificationDefault = PavedShoulderSlopeSpecificationTypes.kDefault
    Private Const DefaultPavedShoulderSlopeDefault = -0.04
    Private Const EarthenedShoulderWidthDefault = 3
    Private Const EarthenedShoulderSlopeSpecificationDefault = EarthenedShoulderSlopeSpecificationTypes.kDefault
    Private Const DefaultEarthenedShoulderSlopeDefault = -0.04
    Private Const DaylightWidthDefault = 3
    Private Const DaylightSlopeDefault = 0.5
    Private Const SubbaseDaylightTypeDefault = SubbaseDaylightTypes.HoldSlopeAdjustWidth

    Private Const SumOfPoints = 33
    Private Const SumOfLinks = 52
    Private Const SumOfShapes = 20

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamslong As ParamLongCollection
        oParamslong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamslong.Add("Paved Shoulder Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "11990"

        oParamLong = oParamslong.Add("Earthened Shoulder Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "11991"

        oParamLong = oParamslong.Add("Daylight Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "11992"

        oParamLong = oParamslong.Add("Daylight Slope", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "11993"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsDouble.Add("Pave3Depth", Pave3DepthDefault)
        oParamsDouble.Add("Pave4Depth", Pave4DepthDefault)
        oParamsDouble.Add("Pave5Depth", Pave5DepthDefault)
        oParamsDouble.Add("Pave6Depth", Pave6DepthDefault)
        oParamsDouble.Add("Pave7Depth", Pave7DepthDefault)
        oParamsDouble.Add("Pave8Depth", Pave8DepthDefault)
        oParamsDouble.Add("Pave9Depth", Pave9DepthDefault)
        oParamsDouble.Add("Pave10Depth", Pave10DepthDefault)
        oParamsDouble.Add("PavedShoulderWidth", PavedShoulderWidthDefault)
        oParamsLong.Add("PavedShoulderSlopeSpecification", PavedShoulderSlopeSpecificationDefault)
        oParamsDouble.Add("DefaultPavedShoulderSlope", DefaultPavedShoulderSlopeDefault)
        oParamsDouble.Add("EarthenedShoulderWidth", EarthenedShoulderWidthDefault)
        oParamsLong.Add("EarthenedShoulderSlopeSpecification", EarthenedShoulderSlopeSpecificationDefault)
        oParamsDouble.Add("DefaultEarthenedShoulderSlope", DefaultEarthenedShoulderSlopeDefault)
        oParamsDouble.Add("DaylightWidth", DaylightWidthDefault)
        oParamsDouble.Add("DaylightSlope", DaylightSlopeDefault)
        oParamsLong.Add("SubbaseDaylightType", SubbaseDaylightTypeDefault)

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
        oParam = oParamsDouble.Add("Shoulder Width", PavedShoulderWidthDefault)
        oParam.DisplayName = "11951"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Shoulder Slope", DefaultPavedShoulderSlopeDefault)
        oParam.DisplayName = "11952"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Slope", 0)
        oParam.DisplayName = "11980"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "11982"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "11984"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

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


        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try

        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "ShoulderMultiSurface")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try

        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "ShoulderMultiSurface")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vPave3Depth As Double
        Try
            vPave3Depth = oParamsDouble.Value("Pave3Depth")
        Catch
            vPave3Depth = Pave3DepthDefault
        End Try


        If vPave3Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave3Depth", "ShoulderMultiSurface")
            vPave3Depth = Pave3DepthDefault
        End If

        Dim vPave4Depth As Double
        Try
            vPave4Depth = oParamsDouble.Value("Pave4Depth")
        Catch
            vPave4Depth = Pave4DepthDefault
        End Try


        If vPave4Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave4Depth", "ShoulderMultiSurface")
            vPave4Depth = Pave4DepthDefault
        End If

        Dim vPave5Depth As Double
        Try
            vPave5Depth = oParamsDouble.Value("Pave5Depth")
        Catch
            vPave5Depth = Pave5DepthDefault
        End Try


        If vPave5Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave5Depth", "ShoulderMultiSurface")
            vPave5Depth = Pave5DepthDefault
        End If

        Dim vPave6Depth As Double
        Try
            vPave6Depth = oParamsDouble.Value("Pave6Depth")
        Catch
            vPave6Depth = Pave6DepthDefault
        End Try


        If vPave6Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave6Depth", "ShoulderMultiSurface")
            vPave6Depth = Pave6DepthDefault
        End If

        Dim vPave7Depth As Double
        Try
            vPave7Depth = oParamsDouble.Value("Pave7Depth")
        Catch
            vPave7Depth = Pave7DepthDefault
        End Try


        If vPave7Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave7Depth", "ShoulderMultiSurface")
            vPave7Depth = Pave7DepthDefault
        End If

        Dim vPave8Depth As Double
        Try
            vPave8Depth = oParamsDouble.Value("Pave8Depth")
        Catch
            vPave8Depth = Pave8DepthDefault
        End Try


        If vPave8Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave8Depth", "ShoulderMultiSurface")
            vPave8Depth = Pave8DepthDefault
        End If

        Dim vPave9Depth As Double
        Try
            vPave9Depth = oParamsDouble.Value("Pave9Depth")
        Catch
            vPave9Depth = Pave9DepthDefault
        End Try


        If vPave9Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave9Depth", "ShoulderMultiSurface")
            vPave9Depth = Pave9DepthDefault
        End If

        Dim vPave10Depth As Double
        Try
            vPave10Depth = oParamsDouble.Value("Pave10Depth")
        Catch
            vPave10Depth = Pave10DepthDefault
        End Try


        If vPave10Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave10Depth", "ShoulderMultiSurface")
            vPave10Depth = Pave10DepthDefault
        End If

        Dim vPavedShoulderWidth As Double
        Try
            vPavedShoulderWidth = oParamsDouble.Value("PavedShoulderWidth")
        Catch
            vPavedShoulderWidth = PavedShoulderWidthDefault
        End Try

        If vPavedShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "PavedShoulderWidth", "ShoulderMultiSurface")
            vPavedShoulderWidth = PavedShoulderWidthDefault
        End If

        Dim vPavedShoulderSlopeSpecification As Long
        Try
            vPavedShoulderSlopeSpecification = oParamsLong.Value("PavedShoulderSlopeSpecification")
        Catch
            vPavedShoulderSlopeSpecification = PavedShoulderSlopeSpecificationDefault
        End Try

        Dim vDefaultPavedShoulderSlope As Double
        Try
            vDefaultPavedShoulderSlope = oParamsDouble.Value("DefaultPavedShoulderSlope")
        Catch
            vDefaultPavedShoulderSlope = DefaultPavedShoulderSlopeDefault
        End Try

        Dim vEarthenedShoulderWidth As Double
        Try
            vEarthenedShoulderWidth = oParamsDouble.Value("EarthenedShoulderWidth")
        Catch
            vEarthenedShoulderWidth = EarthenedShoulderWidthDefault
        End Try

        If vEarthenedShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "EarthenedShoulderWidth", "ShoulderMultiSurface")
            vEarthenedShoulderWidth = EarthenedShoulderWidthDefault
        End If

        Dim vEarthenedShoulderSlopeSpecification As Long
        Try
            vEarthenedShoulderSlopeSpecification = oParamsLong.Value("EarthenedShoulderSlopeSpecification")
        Catch
            vEarthenedShoulderSlopeSpecification = EarthenedShoulderSlopeSpecificationDefault
        End Try

        Dim vDefaultEarthenedShoulderSlope As Double
        Try
            vDefaultEarthenedShoulderSlope = oParamsDouble.Value("DefaultEarthenedShoulderSlope")
        Catch
            vDefaultEarthenedShoulderSlope = DefaultEarthenedShoulderSlopeDefault
        End Try

        Dim vDaylightWidth As Double
        Try
            vDaylightWidth = oParamsDouble.Value("DaylightWidth")
        Catch
            vDaylightWidth = DaylightWidthDefault
        End Try

        If vDaylightWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DaylightWidth", "ShoulderMultiSurface")
            vDaylightWidth = DaylightWidthDefault
        End If

        Dim vDaylightSlope As Double
        Try
            vDaylightSlope = oParamsDouble.Value("DaylightSlope")
        Catch
            vDaylightSlope = DaylightSlopeDefault
        End Try

        Dim vSubbaseDaylightType As Long
        Try
            vSubbaseDaylightType = oParamsLong.Value("SubbaseDaylightType")
        Catch
            vSubbaseDaylightType = SubbaseDaylightTypeDefault
        End Try

        ' flip about Y-axis
        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)
        '--------------------------------------------------------- 
        Dim oElevationTargetTarget As SlopeElevationTarget = Nothing
        If corridorState.Mode = CorridorMode.Layout Then
        Else

            ComputeOffset("Paved Shoulder Width", vPavedShoulderWidth, oParamsOffsetTarget, oOrigin, oAlignmentId, dFlip, corridorState, vSide)
            If True = ComputeOffset("Earthened Shoulder Width", vEarthenedShoulderWidth, oParamsOffsetTarget, oOrigin, oAlignmentId, dFlip, corridorState, vSide) Then
                vEarthenedShoulderWidth = vEarthenedShoulderWidth - vPavedShoulderWidth
            End If
            If True = ComputeOffset("Daylight Width", vDaylightWidth, oParamsOffsetTarget, oOrigin, oAlignmentId, dFlip, corridorState, vSide) Then
                vDaylightWidth = vDaylightWidth - vPavedShoulderWidth - vEarthenedShoulderWidth
            End If

            Try
                oElevationTargetTarget = oParamsElevationTarget.Value("Daylight Slope")
            Catch
                oElevationTargetTarget = Nothing
            End Try

        End If

        ' Get Shoulder Slope and Subbase Slope
        Dim dPavedShoulderSlope As Double = vDefaultPavedShoulderSlope
        Dim dEarthenedShoulderSlope As Double = vDefaultEarthenedShoulderSlope

        'both slopes are in % format
        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                Select Case vPavedShoulderSlopeSpecification
                    Case PavedShoulderSlopeSpecificationTypes.kUseInsideShoulderSE
                        dPavedShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                    Case PavedShoulderSlopeSpecificationTypes.kUseOutsideShoulderSE
                        dPavedShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                End Select
            Catch
                dPavedShoulderSlope = vDefaultPavedShoulderSlope
            End Try

            Try
                Select Case vEarthenedShoulderSlopeSpecification
                    Case EarthenedShoulderSlopeSpecificationTypes.kUseInsideShoulderSE
                        dEarthenedShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                    Case PavedShoulderSlopeSpecificationTypes.kUseOutsideShoulderSE
                        dEarthenedShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Shoulder, CBool((vSide = Utilities.Left)))
                End Select
            Catch
                dEarthenedShoulderSlope = vDefaultEarthenedShoulderSlope
            End Try
        End If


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

        'from 1 to SumOfPoints corresponding to P1 to P33
        Dim CurrentDepth As Double = 0.0#

        'P1 ... P31
        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        CurrentDepth = vPave1Depth
        dHorzArray(4) = dHorzArray(1)
        dVertArray(4) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave2Depth
        dHorzArray(7) = dHorzArray(1)
        dVertArray(7) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave3Depth
        dHorzArray(10) = dHorzArray(1)
        dVertArray(10) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave4Depth
        dHorzArray(13) = dHorzArray(1)
        dVertArray(13) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave5Depth
        dHorzArray(16) = dHorzArray(1)
        dVertArray(16) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave6Depth
        dHorzArray(19) = dHorzArray(1)
        dVertArray(19) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave7Depth
        dHorzArray(22) = dHorzArray(1)
        dVertArray(22) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave8Depth
        dHorzArray(25) = dHorzArray(1)
        dVertArray(25) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave9Depth
        dHorzArray(28) = dHorzArray(1)
        dVertArray(28) = dVertArray(1) - CurrentDepth

        CurrentDepth = CurrentDepth + vPave10Depth
        dHorzArray(31) = dHorzArray(1)
        dVertArray(31) = dVertArray(1) - CurrentDepth

        'P2,...,P32

        dHorzArray(2) = dHorzArray(1) + dFlip * vPavedShoulderWidth
        dVertArray(2) = dVertArray(1) + vPavedShoulderWidth * dPavedShoulderSlope

        CurrentDepth = vPave1Depth
        dHorzArray(5) = dHorzArray(2)
        dVertArray(5) = dVertArray(2) - CurrentDepth

        CurrentDepth += vPave2Depth
        dHorzArray(8) = dHorzArray(2)
        dVertArray(8) = dVertArray(2) - CurrentDepth

        CurrentDepth += vPave3Depth
        dHorzArray(11) = dHorzArray(2)
        dVertArray(11) = dVertArray(2) - CurrentDepth

        CurrentDepth += vPave4Depth
        dHorzArray(14) = dHorzArray(2)
        dVertArray(14) = dVertArray(2) - CurrentDepth

        CurrentDepth += vPave5Depth
        dHorzArray(17) = dHorzArray(2)
        dVertArray(17) = dVertArray(2) - CurrentDepth

        CurrentDepth += vPave6Depth
        dHorzArray(20) = dHorzArray(2)
        dVertArray(20) = dVertArray(2) - CurrentDepth

        CurrentDepth += vPave7Depth
        dHorzArray(23) = dHorzArray(2)
        dVertArray(23) = dVertArray(2) - CurrentDepth

        CurrentDepth += vPave8Depth
        dHorzArray(26) = dHorzArray(2)
        dVertArray(26) = dVertArray(2) - CurrentDepth

        CurrentDepth += vPave9Depth
        dHorzArray(29) = dHorzArray(2)
        dVertArray(29) = dVertArray(2) - CurrentDepth

        CurrentDepth += vPave10Depth
        dHorzArray(32) = dHorzArray(2)
        dVertArray(32) = dVertArray(2) - CurrentDepth

        'P3
        dHorzArray(3) = dHorzArray(2) + dFlip * vEarthenedShoulderWidth
        dVertArray(3) = dVertArray(2) + vEarthenedShoulderWidth * dEarthenedShoulderSlope


        Dim dDaylightSlope As Double = -vDaylightSlope
        Dim dDaylightWidth As Double = vDaylightWidth

        If vSubbaseDaylightType = SubbaseDaylightTypes.HoldSlopeAdjustWidth Then
            dDaylightSlope = -vDaylightSlope
        Else
            dDaylightWidth = vDaylightWidth
            dHorzArray(33) = dHorzArray(32) + dFlip * (vEarthenedShoulderWidth + dDaylightWidth)
            dVertArray(33) = dVertArray(32) + dEarthenedShoulderSlope * (vEarthenedShoulderWidth + dDaylightWidth)

            dDaylightSlope = dFlip * (dVertArray(33) - dVertArray(3)) / (dHorzArray(33) - dHorzArray(3))
        End If

        'P6,...,P33
        If oElevationTargetTarget Is Nothing Then
            CurrentDepth = vPave1Depth
            dVertArray(6) = dVertArray(3) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(6) = dHorzArray(3) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)

            CurrentDepth = vPave2Depth
            dVertArray(9) = dVertArray(6) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(9) = dHorzArray(6) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)

            CurrentDepth = vPave3Depth
            dVertArray(12) = dVertArray(9) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(12) = dHorzArray(9) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)

            CurrentDepth = vPave4Depth
            dVertArray(15) = dVertArray(12) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(15) = dHorzArray(12) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)

            CurrentDepth = vPave5Depth
            dVertArray(18) = dVertArray(15) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(18) = dHorzArray(15) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)

            CurrentDepth = vPave6Depth
            dVertArray(21) = dVertArray(18) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(21) = dHorzArray(18) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)

            CurrentDepth = vPave7Depth
            dVertArray(24) = dVertArray(21) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(24) = dHorzArray(21) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)

            CurrentDepth = vPave8Depth
            dVertArray(27) = dVertArray(24) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(27) = dHorzArray(24) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)

            CurrentDepth = vPave9Depth
            dVertArray(30) = dVertArray(27) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(30) = dHorzArray(27) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)

            CurrentDepth = vPave10Depth
            dVertArray(33) = dVertArray(30) - CurrentDepth * dDaylightSlope / (dDaylightSlope - dEarthenedShoulderSlope)
            dHorzArray(33) = dHorzArray(30) - dFlip * CurrentDepth / (dDaylightSlope - dEarthenedShoulderSlope)
        Else
            'Use oElevationTargetTarget to define the Subgrade point elevation
            If vSubbaseDaylightType = SubbaseDaylightTypes.HoldSlopeAdjustWidth Then
                dDaylightSlope = -vDaylightSlope
            Else
                dDaylightWidth = vDaylightWidth
                dHorzArray(33) = dHorzArray(3) + dFlip * dDaylightWidth
                dVertArray(33) = oElevationTargetTarget.GetElevation(oAlignmentId, corridorState.CurrentStation) - oOrigin.Elevation

                dDaylightSlope = dFlip * (dVertArray(33) - dVertArray(3)) / (dHorzArray(33) - dHorzArray(3))

                Dim bFlag As Boolean = True
                'Find P6
                bFlag = FindDaylightPoint(6, corridorState, dHorzArray, dVertArray, dEarthenedShoulderSlope, dDaylightSlope, dFlip)

                'Find P9
                bFlag = FindDaylightPoint(9, corridorState, dHorzArray, dVertArray, dEarthenedShoulderSlope, dDaylightSlope, dFlip)

                'Find P12
                bFlag = FindDaylightPoint(12, corridorState, dHorzArray, dVertArray, dEarthenedShoulderSlope, dDaylightSlope, dFlip)

                'Find P15
                bFlag = FindDaylightPoint(15, corridorState, dHorzArray, dVertArray, dEarthenedShoulderSlope, dDaylightSlope, dFlip)

                'Find P18
                bFlag = FindDaylightPoint(18, corridorState, dHorzArray, dVertArray, dEarthenedShoulderSlope, dDaylightSlope, dFlip)

                'Find P21
                bFlag = FindDaylightPoint(21, corridorState, dHorzArray, dVertArray, dEarthenedShoulderSlope, dDaylightSlope, dFlip)

                'Find P24
                bFlag = FindDaylightPoint(24, corridorState, dHorzArray, dVertArray, dEarthenedShoulderSlope, dDaylightSlope, dFlip)

                'Find P27
                bFlag = FindDaylightPoint(27, corridorState, dHorzArray, dVertArray, dEarthenedShoulderSlope, dDaylightSlope, dFlip)

                'Find P30
                bFlag = FindDaylightPoint(30, corridorState, dHorzArray, dVertArray, dEarthenedShoulderSlope, dDaylightSlope, dFlip)

                If Not bFlag Then
                    Exit Sub
                End If
            End If
        End If



        ' Set Outputparameters
        Dim oParamDouble As ParamDouble
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Width", vPavedShoulderWidth)
            oParamDouble.DisplayName = "11951"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        Catch
        End Try
        Try
            oParamDouble = oParamsDouble.Add("Shoulder Slope", dPavedShoulderSlope)
            oParamDouble.DisplayName = "11952"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        Try
            ' Fix defect#815807. The value of "Daylight Slope" should not be inversed.
            oParamDouble = oParamsDouble.Add("Daylight Slope", -Abs(dDaylightSlope))
            oParamDouble.DisplayName = "11980"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdSlope
        Catch
        End Try

        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", dHorzArray(33) + oOrigin.Offset)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "11982"
            oParam.Access = ParamAccessType.Output
        End If
        oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", dVertArray(33) + oOrigin.Elevation)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "11984"
            oParam.Access = ParamAccessType.Output
        End If


        ' Add points to oRwyState.Points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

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

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(9)
        oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(11)
        oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(12)
        oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(14)
        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(14)
        oLinkPointArray(1) = oPointArray(15)
        oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(16)
        oLinkPointArray(1) = oPointArray(17)
        oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(17)
        oLinkPointArray(1) = oPointArray(18)
        oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(19)
        oLinkPointArray(1) = oPointArray(20)
        oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(20)
        oLinkPointArray(1) = oPointArray(21)
        oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(22)
        oLinkPointArray(1) = oPointArray(23)
        oLinkArray(15) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(23)
        oLinkPointArray(1) = oPointArray(24)
        oLinkArray(16) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(25)
        oLinkPointArray(1) = oPointArray(26)
        oLinkArray(17) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(26)
        oLinkPointArray(1) = oPointArray(27)
        oLinkArray(18) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(28)
        oLinkPointArray(1) = oPointArray(29)
        oLinkArray(19) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(29)
        oLinkPointArray(1) = oPointArray(30)
        oLinkArray(20) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(31)
        oLinkPointArray(1) = oPointArray(32)
        oLinkArray(21) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(32)
        oLinkPointArray(1) = oPointArray(33)
        oLinkArray(22) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(23) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(24) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(25) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(10)
        oLinkPointArray(1) = oPointArray(13)
        oLinkArray(26) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(13)
        oLinkPointArray(1) = oPointArray(16)
        oLinkArray(27) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(16)
        oLinkPointArray(1) = oPointArray(19)
        oLinkArray(28) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(19)
        oLinkPointArray(1) = oPointArray(22)
        oLinkArray(29) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(22)
        oLinkPointArray(1) = oPointArray(25)
        oLinkArray(30) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(25)
        oLinkPointArray(1) = oPointArray(28)
        oLinkArray(31) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(28)
        oLinkPointArray(1) = oPointArray(31)
        oLinkArray(32) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(33) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(34) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(11)
        oLinkArray(35) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(11)
        oLinkPointArray(1) = oPointArray(14)
        oLinkArray(36) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(14)
        oLinkPointArray(1) = oPointArray(17)
        oLinkArray(37) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(17)
        oLinkPointArray(1) = oPointArray(20)
        oLinkArray(38) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(20)
        oLinkPointArray(1) = oPointArray(23)
        oLinkArray(39) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(23)
        oLinkPointArray(1) = oPointArray(26)
        oLinkArray(40) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(26)
        oLinkPointArray(1) = oPointArray(29)
        oLinkArray(41) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(29)
        oLinkPointArray(1) = oPointArray(32)
        oLinkArray(42) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(43) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(9)
        oLinkArray(44) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(9)
        oLinkPointArray(1) = oPointArray(12)
        oLinkArray(45) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(12)
        oLinkPointArray(1) = oPointArray(15)
        oLinkArray(46) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(15)
        oLinkPointArray(1) = oPointArray(18)
        oLinkArray(47) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(18)
        oLinkPointArray(1) = oPointArray(21)
        oLinkArray(48) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(21)
        oLinkPointArray(1) = oPointArray(24)
        oLinkArray(49) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(24)
        oLinkPointArray(1) = oPointArray(27)
        oLinkArray(50) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(27)
        oLinkPointArray(1) = oPointArray(30)
        oLinkArray(51) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(30)
        oLinkPointArray(1) = oPointArray(33)
        oLinkArray(52) = oCorridorLinks.Add(oLinkPointArray, "")


        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oTempLinks(4) As Link

        ' Shape1
        oTempLinks(0) = oLinkArray(1)
        oTempLinks(1) = oLinkArray(33)
        oTempLinks(2) = oLinkArray(3)
        oTempLinks(3) = oLinkArray(23)
        corridorShapes.Add(oTempLinks, "")

        ' Shape2
        oTempLinks(0) = oLinkArray(3)
        oTempLinks(1) = oLinkArray(34)
        oTempLinks(2) = oLinkArray(5)
        oTempLinks(3) = oLinkArray(24)
        corridorShapes.Add(oTempLinks, "")

        ' Shape3
        oTempLinks(0) = oLinkArray(5)
        oTempLinks(1) = oLinkArray(35)
        oTempLinks(2) = oLinkArray(7)
        oTempLinks(3) = oLinkArray(25)
        corridorShapes.Add(oTempLinks, "")

        ' Shape4
        oTempLinks(0) = oLinkArray(7)
        oTempLinks(1) = oLinkArray(36)
        oTempLinks(2) = oLinkArray(9)
        oTempLinks(3) = oLinkArray(26)
        corridorShapes.Add(oTempLinks, "")

        ' Shape5
        oTempLinks(0) = oLinkArray(9)
        oTempLinks(1) = oLinkArray(37)
        oTempLinks(2) = oLinkArray(11)
        oTempLinks(3) = oLinkArray(27)
        corridorShapes.Add(oTempLinks, "")

        ' Shape6
        oTempLinks(0) = oLinkArray(11)
        oTempLinks(1) = oLinkArray(38)
        oTempLinks(2) = oLinkArray(13)
        oTempLinks(3) = oLinkArray(28)
        corridorShapes.Add(oTempLinks, "")

        ' Shape7
        oTempLinks(0) = oLinkArray(13)
        oTempLinks(1) = oLinkArray(39)
        oTempLinks(2) = oLinkArray(15)
        oTempLinks(3) = oLinkArray(29)
        corridorShapes.Add(oTempLinks, "")

        ' Shape8
        oTempLinks(0) = oLinkArray(15)
        oTempLinks(1) = oLinkArray(40)
        oTempLinks(2) = oLinkArray(17)
        oTempLinks(3) = oLinkArray(30)
        corridorShapes.Add(oTempLinks, "")

        ' Shape9
        oTempLinks(0) = oLinkArray(17)
        oTempLinks(1) = oLinkArray(41)
        oTempLinks(2) = oLinkArray(19)
        oTempLinks(3) = oLinkArray(31)
        corridorShapes.Add(oTempLinks, "")

        ' Shape10
        oTempLinks(0) = oLinkArray(19)
        oTempLinks(1) = oLinkArray(42)
        oTempLinks(2) = oLinkArray(21)
        oTempLinks(3) = oLinkArray(32)
        corridorShapes.Add(oTempLinks, "")

        ' Shape11
        oTempLinks(0) = oLinkArray(2)
        oTempLinks(1) = oLinkArray(43)
        oTempLinks(2) = oLinkArray(4)
        oTempLinks(3) = oLinkArray(33)
        corridorShapes.Add(oTempLinks, "")

        ' Shape12
        oTempLinks(0) = oLinkArray(4)
        oTempLinks(1) = oLinkArray(44)
        oTempLinks(2) = oLinkArray(6)
        oTempLinks(3) = oLinkArray(34)
        corridorShapes.Add(oTempLinks, "")

        ' Shape13
        oTempLinks(0) = oLinkArray(6)
        oTempLinks(1) = oLinkArray(45)
        oTempLinks(2) = oLinkArray(8)
        oTempLinks(3) = oLinkArray(35)
        corridorShapes.Add(oTempLinks, "")

        ' Shape14
        oTempLinks(0) = oLinkArray(8)
        oTempLinks(1) = oLinkArray(46)
        oTempLinks(2) = oLinkArray(10)
        oTempLinks(3) = oLinkArray(36)
        corridorShapes.Add(oTempLinks, "")

        ' Shape15
        oTempLinks(0) = oLinkArray(10)
        oTempLinks(1) = oLinkArray(47)
        oTempLinks(2) = oLinkArray(12)
        oTempLinks(3) = oLinkArray(37)
        corridorShapes.Add(oTempLinks, "")

        ' Shape16
        oTempLinks(0) = oLinkArray(12)
        oTempLinks(1) = oLinkArray(48)
        oTempLinks(2) = oLinkArray(14)
        oTempLinks(3) = oLinkArray(38)
        corridorShapes.Add(oTempLinks, "")

        ' Shape17
        oTempLinks(0) = oLinkArray(14)
        oTempLinks(1) = oLinkArray(49)
        oTempLinks(2) = oLinkArray(16)
        oTempLinks(3) = oLinkArray(39)
        corridorShapes.Add(oTempLinks, "")

        ' Shape18
        oTempLinks(0) = oLinkArray(16)
        oTempLinks(1) = oLinkArray(50)
        oTempLinks(2) = oLinkArray(18)
        oTempLinks(3) = oLinkArray(40)
        corridorShapes.Add(oTempLinks, "")

        ' Shape19
        oTempLinks(0) = oLinkArray(18)
        oTempLinks(1) = oLinkArray(51)
        oTempLinks(2) = oLinkArray(20)
        oTempLinks(3) = oLinkArray(41)
        corridorShapes.Add(oTempLinks, "")

        ' Shape20
        oTempLinks(0) = oLinkArray(20)
        oTempLinks(1) = oLinkArray(52)
        oTempLinks(2) = oLinkArray(22)
        oTempLinks(3) = oLinkArray(42)
        corridorShapes.Add(oTempLinks, "")

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("Pave3Depth", vPave3Depth)
        oParamsDouble.Add("Pave4Depth", vPave4Depth)
        oParamsDouble.Add("Pave5Depth", vPave5Depth)
        oParamsDouble.Add("Pave6Depth", vPave6Depth)
        oParamsDouble.Add("Pave7Depth", vPave7Depth)
        oParamsDouble.Add("Pave8Depth", vPave8Depth)
        oParamsDouble.Add("Pave9Depth", vPave9Depth)
        oParamsDouble.Add("Pave10Depth", vPave10Depth)
        oParamsDouble.Add("PavedShoulderWidth", vPavedShoulderWidth)
        oParamsLong.Add("PavedShoulderSlopeSpecification", vPavedShoulderSlopeSpecification)
        oParamsDouble.Add("DefaultPavedShoulderSlope", vDefaultPavedShoulderSlope)
        oParamsDouble.Add("EarthenedShoulderWidth", vEarthenedShoulderWidth)
        oParamsLong.Add("EarthenedShoulderSlopeSpecification", vEarthenedShoulderSlopeSpecification)
        oParamsDouble.Add("DefaultEarthenedShoulderSlope", vDefaultEarthenedShoulderSlope)
        oParamsDouble.Add("DaylightWidth", vDaylightWidth) ' Note: the meaning of the parameter is default value.
        oParamsDouble.Add("DaylightSlope", vDaylightSlope) ' Note: the meaning of the parameter is default value.
        oParamsLong.Add("SubbaseDaylightType", vSubbaseDaylightType)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)
        sPointCodeArray(1, 0) = Codes.ETW.Code
        sPointCodeArray(2, 0) = Codes.EPS.Code
    End Sub
    Private Function FindDaylightPoint(ByVal Num As Integer, ByVal CorridorState As CorridorState, ByRef dHorzArray() As Double, ByRef dVertArray() As Double, ByVal dEarthenedShoulderSlope As Double, ByVal dDaylightSlope As Double, ByVal dFlip As Double) As Boolean
        'Find Point Num
        Dim oPoint As Point2d = Nothing
        oPoint = Utilities.GetIntersectionOf_Point1Slope1_Point2Slope2(dHorzArray(Num - 1), dVertArray(Num - 1), dEarthenedShoulderSlope, dFlip, dHorzArray(3), dVertArray(3), dDaylightSlope, Utilities.BigDistance)
        If Not oPoint = Nothing Then
            dHorzArray(Num) = oPoint.X
            dVertArray(Num) = oPoint.Y
            FindDaylightPoint = True
        Else
            Utilities.RecordError(CorridorState, CorridorError.Failure, "Can not find P" + Num.ToString(), "ShoulderMultiSurface")
            FindDaylightPoint = False
        End If
    End Function
    Private Function ComputeOffset(ByVal sTargetName As String, ByRef dOffsetValue As Double, ByVal oParamsOffsetTarget As ParamOffsetTargetCollection, ByVal oOrigin As PointInMem, ByVal oAlignmentId As ObjectId, ByVal dFlip As Double, ByVal CorridorState As CorridorState, ByVal vSide As Long) As Boolean
        Dim offsetTarget As WidthOffsetTarget 'width or offset target
        offsetTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double
        Dim dOffsetToThisAlignment As Double
        Try
            offsetTarget = oParamsOffsetTarget.Value(sTargetName)
        Catch
            offsetTarget = Nothing
            ComputeOffset = False
        End Try

        If Not offsetTarget Is Nothing Then

            If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, CorridorState.CurrentStation, offsetTarget, Utilities.GetSide(vSide), dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
            Else
                Utilities.RecordWarning(CorridorState, CorridorError.LogicalNameNotFound, sTargetName, "ShoulderMultiSurface")
                dOffsetToThisAlignment = dFlip * dOffsetValue + oOrigin.Offset
            End If

            If vSide = Utilities.Left Then
                dOffsetValue = oOrigin.Offset - dOffsetToThisAlignment
                ' Judge whether or not the left alignment is left to the base alignment
                If dOffsetToThisAlignment > oOrigin.Offset Then
                    Utilities.RecordError(CorridorState, CorridorError.ValueInABadPosition, sTargetName, "ShoulderMultiSurface")
                End If
            Else
                dOffsetValue = dOffsetToThisAlignment - oOrigin.Offset
                ' Judge whether or not the right alignment is right to the base alignment
                If dOffsetToThisAlignment < oOrigin.Offset Then
                    Utilities.RecordError(CorridorState, CorridorError.ValueInABadPosition, sTargetName, "ShoulderMultiSurface")
                End If
            End If
            ComputeOffset = True
        End If
    End Function

End Class
