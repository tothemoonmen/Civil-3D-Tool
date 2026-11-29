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


Public Class ShoulderWidening
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ShoulderWidening
    '
    '   Description: This subassembly will insert a shoulder for widening situations that will trim the base and subbase layers based on the location of the existing ground surface.
    '
    ' Logical Names: Name                 Type       Optional   Default value    Description
    '                -------------------------------------------------------------------------------------
    '                Shoulder Width       Alignment  yes        none             Alignment to define Shoulder Width,May be used to override the fixed Shoulder Width and tie the edge-of-shoulder to an offset alignment
    '                Existing Surface     Surface    yes        none             May be used to specify an existing surface to trim base and subbase layers to
    '    Parameters: Name               Type    Optional    Default Value    Description
    '                -----------------------------------------------------------------------
    '                InsertLeft         long    yes         kRight          Side of Shoulder
    '                ShoulderWidth      double  yes         8.0             Shoulder Width
    '                UseSuperelevationSlope  long No        0               Specifies to use slope from superelevation specification defined on the baseline alignment.
    '                                                                       List of options (a) No (b) Left Outside Shoulder (c) Left Inside Shoulder (d) Right Inside Shoulder (e) Right Outside Shoulder
    '                ShoulderSlope      double  yes         -0.02           Default cross slope of the shape surface. This value is used if superelevation slope is not used or is not specified for the baseline alignment.
    '                HoldDaylightSlope  long    yes         True            Hold Daylight Slope
    '                DaylightSlope      double  yes         0.25(4:1)       The value of the fixed slope of the daylight link, used if “hold slope?option is used
    '                DaylightWidth      double  yes         5.4             The value of the fixed width of the daylight link ?used if “hold width?option is used
    '                SuperelevateSubBase  long  No          False           Specifies to use shoulder superelevation  slope to subbase.
    '                                                                       List of options (a) Yes (b) No
    '                SubbaseSlope       double  yes         -0.02           Default cross slope of the shape surface. This value is used if superelevation slope is not used or is not specified for the baseline alignment.
    '                Pave1Depth         double  yes         0.083           Pave1 Depth
    '                Pave2Depth         double  yes         0.083           Pave2 Depth
    '                BaseDepth          double  yes         0.333           Base Depth
    '                SubbaseDepth       double  yes         1.0             Subbase Depth

    '   Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '               Daylight Slope               Double            Slope of the daylight link
    '               Daylight Offset              Double             Offset of the subgrade daylight point
    '               Daylight Elevation           Double             Elevation of the subgrade daylight point
    '
    ' --------------------------------------------------------------------------
    'This SA is very complicated, and many cases needed to be considered, the following are the rules for drawing it
    'Rules for base shape
    '1. If the sample start point(SP) is on L8, then get the surface intersection point with L7 and L9, take the smaller(larger) offset
    '   for right(left) case as the sample end point,
    '1.1 If the sample end point is on L7, and suppose the intersection point is EP, so the link between P5 and SP(taking P5-SP for short hereafter ), link P5-EP, 
    '    and the link on surface between SP and EP(taking "SP-EP on Surface" for short hereafter) compose a part of base shape, take the next intersection point between L7 and surface as the new 
    '    start point if only, otherwise, exit.
    '1.2 If the endpoint is on L9, then the link P5-SP, the link L7, the link P6-EP and the link SP-EP on Surface compose a part of base shape, and exit.
    '
    '2. If the start point is on L7, then get the surface intersection point with L7 and L9, take the smaller(larger) offset
    '   for right(left) case as the sample end point,
    '2.1 If the endpoint is on L7, and the link SP-EP is above surface, then this link and the link SP-EP on surface compose part of the base shape.
    '    otherwise, ignore this link. Then get the next intersection point between L7 and surface as the new sample start point if only, otherwise, exit.
    '2.2 If the endpoint is on L9, then the link SP-P6, the link P6-EP and the link SP-EP on surface compose part of base shape. Exit
    '
    '3. If the sartpoint is on L10, then get the surface intersection point with L7 and L9, take the smaller(larger) offset
    '   for right(left) case as the sample end point,
    '3.1 If the endpoint is on L7, then the link P5-EP, the link P7-SP, the link L8 and the link SP-EP on surface compose part of base shape.Then get the next intersection point between L7 and surface as the new sample start point if only, otherwise, exit.
    '3.2 If the endpoint is on L9, then the link L7, the link P6-EP, the link L8 and the link SP-EP on surface compose part of base shape.Exit
    '
    'Plz Note: For the smaple link along the surface, if the sample point is below L10(i.e the points on some section of the surface which is below L10), we will use correspoding point on L10 instead for simplicity
    'For this purpose, we need to get every intersection points between L10 and surface before the sample end point(i.e offset value smaller than end point for right case or larger for left case).




    ' Default values for input parameters

    Private Const SideDefault = Utilities.Right
    Private Const ShoulderWidthDefault = 5.4#
    Private Const UseSuperelevationSlopeDefault = 0
    Private Const ShoulderSlopeDefault = -0.02
    Private Const HoldDaylightSlopeDefault = Utilities.ITrue
    Private Const DaylightSlopeDefault = 0.25
    Private Const DaylightWidthDefault = 5.4#
    Private Const SuperelevateSubBase = Utilities.IFalse
    Private Const SubbaseSlopeDefault = -0.02
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2DepthDefault = 0.083
    Private Const BaseDepthDefault = 0.333
    Private Const SubbaseDepthDefault = 0.333#

    Private Const SumOfPoints = 10
    Private Const SumOfLinks = 14
    Private Const SumOfShapes = 4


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
        oParamLong = oParamsLong.Add("TargetHA", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "11290"

        oParamLong = oParamsLong.Add("Existing Surface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "11291"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler ''

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the input parameters we use in this script

        Dim oParam As IParam
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add(Utilities.Side, SideDefault)
        oParamLong.DisplayName = "11205"
        oParamLong.Description = "11206"
        oParamLong.AddEnumData("Right", "11207", 0)
        oParamLong.AddEnumData("Left", "11208", 1)
        oParam = oParamsDouble.Add("ShoulderWidth", ShoulderWidthDefault)
        oParam.DisplayName = "11209"
        oParam.Description = "11210"
        oParamLong = oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDefault)
        oParamLong.DisplayName = "11211"
        oParamLong.Description = "11212"
        oParamLong.AddEnumData("No", "11213", 0)
        oParamLong.AddEnumData("SO", "11214", 1)
        oParamLong.AddEnumData("SI", "11215", 2)
        oParamsLong.Add("ShoulderSlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParam = oParamsDouble.Add("ShoulderSlope", ShoulderSlopeDefault)
        oParam.DisplayName = "11216"
        oParam.Description = "11217"
        oParamLong = oParamsLong.Add("HoldDaylightSlope", HoldDaylightSlopeDefault)
        oParamLong.DisplayName = "11218"
        oParamLong.Description = "11219"
        oParamLong.AddEnumData("True", "11220", 1)
        oParamLong.AddEnumData("False", "11221", 0)
        oParam = oParamsDouble.Add("DaylightSlope", DaylightSlopeDefault)
        oParam.DisplayName = "11222"
        oParam.Description = "11223"
        oParam = oParamsDouble.Add("DaylightWidth", DaylightWidthDefault)
        oParam.DisplayName = "11224"
        oParam.Description = "11225"
        oParamLong = oParamsLong.Add("SuperelevateSubBase", SuperelevateSubBase)
        oParamLong.DisplayName = "11226"
        oParamLong.Description = "11227"
        oParamLong.AddEnumData("Yes", "11228", 1)
        oParamLong.AddEnumData("No", "11229", 0)
        oParam = oParamsDouble.Add("SubbaseSlope", SubbaseSlopeDefault)
        oParam.DisplayName = "11230"
        oParam.Description = "11231"
        oParam = oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)
        oParam.DisplayName = "11232"
        oParam.Description = "11233"
        oParam = oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParam.DisplayName = "11234"
        oParam.Description = "11235"
        oParam = oParamsDouble.Add("BaseDepth", BaseDepthDefault)
        oParam.DisplayName = "11236"
        oParam.Description = "11237"
        oParam = oParamsDouble.Add("SubbaseDepth", SubbaseDepthDefault)
        oParam.DisplayName = "11238"
        oParam.Description = "11239"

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
        oParam.DisplayName = "11240"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Offset", 0)
        oParam.DisplayName = "11241"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Daylight Elevation", 0)
        oParam.DisplayName = "11242"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("ShoulderWidth", ShoulderWidthDefault)
        oParam.DisplayName = "11209"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.InputAndOutput

        oParam = oParamsDouble.Add("ShoulderSlope", ShoulderWidthDefault)
        oParam.DisplayName = "11243"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.InputAndOutput

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the SideSlope
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim paramsSurface As ParamSurfaceCollection
        paramsSurface = corridorState.ParamsSurface

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '*********************************************************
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
            vShoulderWidth = ShoulderWidthDefault
        End Try
        If vShoulderWidth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ShoulderWidth", "ShoulderWidening")
            vShoulderWidth = ShoulderWidthDefault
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

        Dim vShoulderSlope As Double
        Try
            vShoulderSlope = oParamsDouble.Value("ShoulderSlope")
        Catch
            vShoulderSlope = ShoulderSlopeDefault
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
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DaylightSlope", "ShoulderWidening")
            vDaylightSlope = DaylightSlopeDefault
        End If


        Dim vDaylightWidth As Double
        Try
            vDaylightWidth = oParamsDouble.Value("DaylightWidth")
        Catch
            vDaylightWidth = DaylightWidthDefault
        End Try
        If vDaylightWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DaylightWidth", "ShoulderWidening")
            vDaylightWidth = DaylightWidthDefault
        End If

        Dim vSuperelevateSubBase As Long
        Try
            vSuperelevateSubBase = oParamsLong.Value("SuperelevateSubBase")
        Catch
            vSuperelevateSubBase = SuperelevateSubBase
        End Try


        Dim vSubbaseSlope As Double
        Try
            vSubbaseSlope = oParamsDouble.Value("SubbaseSlope")
        Catch
            vSubbaseSlope = SubbaseSlopeDefault
        End Try


        Dim vPave1Depth As Double
        Try
            vPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            vPave1Depth = Pave1DepthDefault
        End Try


        If vPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "ShoulderWidening")
            vPave1Depth = Pave1DepthDefault
        End If

        Dim vPave2Depth As Double
        Try
            vPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            vPave2Depth = Pave2DepthDefault
        End Try


        If vPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "ShoulderWidening")
            vPave2Depth = Pave2DepthDefault
        End If

        Dim vBaseDepth As Double
        Try
            vBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            vBaseDepth = BaseDepthDefault
        End Try


        If vBaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "BaseDepth", "ShoulderWidening")
            vBaseDepth = BaseDepthDefault
        End If

        Dim vSubbaseDepth As Double
        Try
            vSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            vSubbaseDepth = SubbaseDepthDefault
        End Try

        If vSubbaseDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "SubbaseDepth", "ShoulderWidening")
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
        Dim oTargetSurfaceId As ObjectId

        Dim oLinkPointArray(1) As IPoint
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oPointArray(0 To SumOfPoints) As Point

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oTempLinks(3) As Link

        Dim oLinkArray(0 To SumOfLinks) As Link

        'Dim oBaseLinks() As Link
        'Dim oSubbaseLinks() As Link
        ' Get runtime logical assignment ("Left Median Width" & "Right Median Width")
        If corridorState.Mode = CorridorMode.Layout Then
        Else
            '---------------------------------------------------------
            ' Get surface we'll be intersecting with

            Try
                oTargetSurfaceId = paramsSurface.Value("Existing Surface")
            Catch
            End Try

            ' Get profile we're currently working from
            Dim oShoulderWidthTarget As WidthOffsetTarget
            Try
                oShoulderWidthTarget = oParamsOffsetTarget.Value("TargetHA")
            Catch
                oShoulderWidthTarget = Nothing
            End Try

            If Not oShoulderWidthTarget Is Nothing Then

                Dim dOffsetToThisAlignment As Double
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oShoulderWidthTarget, Utilities.GetSide(vSide), dOffsetToThisAlignment, dXOnTarget, dYOnTarget) Then
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA", "ShoulderWidening")
                    dOffsetToThisAlignment = dFlip * vShoulderWidth + oOrigin.Offset
                End If

                If vSide = Utilities.Left Then
                    vShoulderWidth = oOrigin.Offset - dOffsetToThisAlignment
                    ' Judge whether or not the left alignment is left to the base alignment
                    If dOffsetToThisAlignment > oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "LeftMedianWidth", "ShoulderWidening")
                    End If
                Else
                    vShoulderWidth = dOffsetToThisAlignment - oOrigin.Offset
                    ' Judge whether or not the right alignment is right to the base alignment
                    If dOffsetToThisAlignment < oOrigin.Offset Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "RightMedianWidth", "ShoulderWidening")
                    End If
                End If
            End If
        End If

        ' Get Shoulder Slope and Subbase Slope
        Dim dShoulderSlope As Double
        Dim dSubbaseSlope As Double
        dShoulderSlope = vShoulderSlope
        dSubbaseSlope = vSubbaseSlope
        'both slopes are in % format

        If corridorState.Mode = CorridorMode.Layout Then
            dShoulderSlope = vShoulderSlope
            dSubbaseSlope = vSubbaseSlope
        Else
            If nVersion < 2012 Then
                If vUseSuperelevationSlope = 0 Then
                    dShoulderSlope = vShoulderSlope
                ElseIf vUseSuperelevationSlope = 1 Then
                    Try
                        dShoulderSlope = Utilities.GetSlope("SO", corridorState, Utilities.ShoulderSubbaseType.Subbase, CBool((vSide = Utilities.Left)))
                    Catch
                    End Try
                Else
                    Try
                        dShoulderSlope = Utilities.GetSlope("SI", corridorState, Utilities.ShoulderSubbaseType.Subbase, CBool((vSide = Utilities.Left)))
                    Catch
                    End Try
                End If
            Else ' R2012 0 - No, 1 - Left Outside Shoulder, 2 - Left Inside Shoulder, 3 - Right Inside Shoulder, 4 - Right Outside Shoulder
                If vUseSuperelevationSlope = 0 Then
                    dShoulderSlope = vShoulderSlope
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

            If vSuperelevateSubBase = Utilities.ITrue Then
                dSubbaseSlope = dShoulderSlope
            Else
                dSubbaseSlope = vSubbaseSlope
            End If
        End If

        If vShoulderSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
            dShoulderSlope = -dShoulderSlope
            dSubbaseSlope = -dSubbaseSlope
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler

        ' Define codes for points and links
        Dim sPointCodeArray(0 To SumOfPoints, 0) As String
        Dim sLinkCodeArray(0 To SumOfLinks, 0 To 1) As String
        Dim sShapeCodeArray(0 To SumOfShapes) As String
        FillCodesFromTable(sPointCodeArray, sLinkCodeArray, sShapeCodeArray)

        '---------------------------------------------------------
        ' Create the subassembly points
        Dim i As Integer

        ' Define point array
        'Dim dHorzArray(0 To SumOfPoints) As Double
        'Dim dVertArray(0 To SumOfPoints) As Double

        Dim dPointHorzVertArray(0 To SumOfPoints, 0 To 1) As Double

        'from 1 to c_nSumOfPoints corresponding to P1 to P15
        dPointHorzVertArray(1, 0) = oOrigin.Offset
        dPointHorzVertArray(1, 1) = oOrigin.Elevation
        'dHorzArray(1) = 0.0#
        'dVertArray(1) = 0.0#

        dPointHorzVertArray(2, 0) = dPointHorzVertArray(1, 0) + dFlip * vShoulderWidth
        dPointHorzVertArray(2, 1) = dPointHorzVertArray(1, 1) + vShoulderWidth * dShoulderSlope

        dPointHorzVertArray(3, 0) = dPointHorzVertArray(1, 0)
        dPointHorzVertArray(3, 1) = dPointHorzVertArray(1, 1) - vPave1Depth


        dPointHorzVertArray(5, 0) = dPointHorzVertArray(3, 0)
        dPointHorzVertArray(5, 1) = dPointHorzVertArray(3, 1) - vPave2Depth

        dPointHorzVertArray(7, 0) = dPointHorzVertArray(5, 0)
        dPointHorzVertArray(7, 1) = dPointHorzVertArray(5, 1) - vBaseDepth

        dPointHorzVertArray(9, 0) = dPointHorzVertArray(7, 0)
        dPointHorzVertArray(9, 1) = dPointHorzVertArray(7, 1) - vSubbaseDepth

        Dim dDaylightSlope As Double
        Dim dDaylightWidth As Double
        If vHoldDaylightSlope = Utilities.ITrue Then
            dDaylightSlope = -vDaylightSlope
            dDaylightWidth = Abs((-dPointHorzVertArray(9, 1) + dPointHorzVertArray(2, 1) - (dPointHorzVertArray(2, 0) - dPointHorzVertArray(9, 0)) * dFlip * dSubbaseSlope) / (-dDaylightSlope + dSubbaseSlope))
        Else
            dDaylightWidth = vDaylightWidth
            dDaylightSlope = (dPointHorzVertArray(9, 1) + (vShoulderWidth + dDaylightWidth) * dSubbaseSlope - dPointHorzVertArray(2, 1)) / dDaylightWidth
        End If

        dPointHorzVertArray(10, 0) = dPointHorzVertArray(2, 0) + dFlip * dDaylightWidth
        dPointHorzVertArray(10, 1) = dPointHorzVertArray(9, 1) + (dPointHorzVertArray(10, 0) - dPointHorzVertArray(9, 0)) * dSubbaseSlope * dFlip

        dPointHorzVertArray(4, 1) = dPointHorzVertArray(2, 1) - vPave1Depth * dDaylightSlope / (dDaylightSlope - dShoulderSlope)
        dPointHorzVertArray(4, 0) = dPointHorzVertArray(2, 0) - dFlip * vPave1Depth / (dDaylightSlope - dShoulderSlope)

        dPointHorzVertArray(6, 1) = dPointHorzVertArray(4, 1) - vPave2Depth * dDaylightSlope / (dDaylightSlope - dShoulderSlope)
        dPointHorzVertArray(6, 0) = dPointHorzVertArray(4, 0) - dFlip * vPave2Depth / (dDaylightSlope - dShoulderSlope)

        dPointHorzVertArray(8, 1) = dPointHorzVertArray(6, 1) - vBaseDepth * dDaylightSlope / (dDaylightSlope - dShoulderSlope)
        dPointHorzVertArray(8, 0) = dPointHorzVertArray(6, 0) - dFlip * vBaseDepth / (dDaylightSlope - dShoulderSlope)

        If corridorState.Mode = CorridorMode.Layout Then
        Else
            If oTargetSurfaceId = Nothing Then
                GoTo ProcessPtsLinksAndShapes
            End If
            Dim oTestPoint As New PointInMem
            Dim oIntersectionPointWithSurface As IPoint
            oIntersectionPointWithSurface = Nothing
            Dim oStartPtOnSurface As New PointInMem  'Sample start point on surface
            Dim oEndPtOnSurface As New PointInMem    'Sample end point on surface
            'check the whether this SA is totally above or below the surface, in these two cases, we should draw the whole SA without trimming
            ' The SA is totally below the surface
            If LinkLocationRelationWithSurface(corridorState, oTargetSurfaceId, False, oAlignmentId, dPointHorzVertArray(1, 0), dPointHorzVertArray(1, 1), dPointHorzVertArray(2, 0), dPointHorzVertArray(2, 1), Not (vSide = Utilities.Left), dShoulderSlope) Then
                GoTo ProcessPtsLinksAndShapes
            End If

            ' The SA is totally above the surface
            If LinkLocationRelationWithSurface(corridorState, oTargetSurfaceId, True, oAlignmentId, dPointHorzVertArray(9, 0), dPointHorzVertArray(9, 1), dPointHorzVertArray(10, 0), dPointHorzVertArray(10, 1), Not (vSide = Utilities.Left), dSubbaseSlope) Then
                GoTo ProcessPtsLinksAndShapes
            End If

            Dim bSurfaceAboveL7 As Boolean = False
            Dim bSurfaceBelowL10 As Boolean = False
            'check whether the surface is totally above L7 or below L10 
            bSurfaceAboveL7 = LinkLocationRelationWithSurface(corridorState, oTargetSurfaceId, False, oAlignmentId, dPointHorzVertArray(5, 0), dPointHorzVertArray(5, 1), dPointHorzVertArray(6, 0), dPointHorzVertArray(6, 1), Not (vSide = Utilities.Left), dSubbaseSlope)

            bSurfaceBelowL10 = LinkLocationRelationWithSurface(corridorState, oTargetSurfaceId, True, oAlignmentId, dPointHorzVertArray(7, 0), dPointHorzVertArray(7, 1), dPointHorzVertArray(8, 0), dPointHorzVertArray(8, 1), Not (vSide = Utilities.Left), dSubbaseSlope)

            'first add the points, links and shapes for Pave1 and Pave2

            ' Add points to corridorState.Points
            '----------------------------------------------------------------
            ' Add points with codes

            For i = 1 To 6
                oPointArray(i) = corridorPoints.Add(dPointHorzVertArray(i, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(i, 1) - dPointHorzVertArray(1, 1), sPointCodeArray(i, 0))
            Next

            '---------------------------------------------------------
            ' Create the subassembly links
            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(2)
            oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
            If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
            Else
                oLinkArray(1).Codes.TryAdd(Codes.Top.Code)
                oLinkArray(1).Codes.TryAdd(Codes.Pave.Code)
            End If

            oLinkPointArray(0) = oPointArray(1)
            oLinkPointArray(1) = oPointArray(3)
            oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPointArray(2)
            oLinkPointArray(1) = oPointArray(4)
            oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
            If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
            Else
                oLinkArray(3).Codes.TryAdd(Codes.Pave.Code)
            End If

            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(4)
            oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
            If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
            Else
                oLinkArray(4).Codes.TryAdd(Codes.Pave1.Code)
            End If

            oLinkPointArray(0) = oPointArray(3)
            oLinkPointArray(1) = oPointArray(5)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oPointArray(4)
            oLinkPointArray(1) = oPointArray(6)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")
            If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
            Else
                oLinkArray(6).Codes.TryAdd(Codes.Pave1.Code)
            End If

            oLinkPointArray(0) = oPointArray(5)
            oLinkPointArray(1) = oPointArray(6)
            oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")
            If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
            Else
                oLinkArray(7).Codes.TryAdd(Codes.Pave2.Code)
            End If
            '---------------------------------------------------------
            ' Create the subassembly shapes

            ' Shape1
            oTempLinks(0) = oLinkArray(1)
            oTempLinks(1) = oLinkArray(3)
            oTempLinks(2) = oLinkArray(4)
            oTempLinks(3) = oLinkArray(2)
            corridorShapes.Add(oTempLinks, Codes.Pave1.Code)

            ' Shape2
            oTempLinks(0) = oLinkArray(4)
            oTempLinks(1) = oLinkArray(6)
            oTempLinks(2) = oLinkArray(7)
            oTempLinks(3) = oLinkArray(5)
            corridorShapes.Add(oTempLinks, Codes.Pave2.Code)

            If bSurfaceAboveL7 Or bSurfaceBelowL10 Then
                If bSurfaceAboveL7 Then
                    'base and subbase link use the L7 link
                    dPointHorzVertArray(7, 0) = dPointHorzVertArray(5, 0)
                    dPointHorzVertArray(7, 1) = dPointHorzVertArray(5, 1)
                    dPointHorzVertArray(9, 0) = dPointHorzVertArray(7, 0)
                    dPointHorzVertArray(9, 1) = dPointHorzVertArray(7, 1)
                    dPointHorzVertArray(8, 0) = dPointHorzVertArray(6, 0)
                    dPointHorzVertArray(8, 1) = dPointHorzVertArray(6, 1)
                    dPointHorzVertArray(10, 0) = dPointHorzVertArray(8, 0)
                    dPointHorzVertArray(10, 1) = dPointHorzVertArray(8, 1)

                    For i = 7 To 10
                        oPointArray(i) = corridorPoints.Add(dPointHorzVertArray(i, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(i, 1) - dPointHorzVertArray(1, 1), sPointCodeArray(i, 0))
                    Next
                    oLinkPointArray(0) = oPointArray(7)
                    oLinkPointArray(1) = oPointArray(8)
                    oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, Codes.Base.Code)
                    oLinkPointArray(0) = oPointArray(9)
                    oLinkPointArray(1) = oPointArray(10)
                    oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, Codes.SubBase.Code)
                    oLinkArray(13).Codes.TryAdd(Codes.Datum.Code)
                    oLinkPointArray(0) = oPointArray(5)
                    oLinkPointArray(1) = oPointArray(7)
                    oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(8)
                    oLinkPointArray(1) = oPointArray(6)
                    oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(7)
                    oLinkPointArray(1) = oPointArray(9)
                    oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, "")
                    oLinkPointArray(0) = oPointArray(10)
                    oLinkPointArray(1) = oPointArray(8)
                    oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, "")

                    ' Add L14 according to the new spec.
                    oLinkPointArray(0) = oPointArray(2)
                    oLinkPointArray(1) = oPointArray(10)
                    oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, "")
                    If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
                    Else
                        oLinkArray(14).Codes.TryAdd(Codes.Top.Code)
                    End If

                    ' Shape3
                    oTempLinks(0) = oLinkArray(8)
                    oTempLinks(1) = oLinkArray(10)
                    oTempLinks(2) = oLinkArray(9)
                    oTempLinks(3) = oLinkArray(7)
                    corridorShapes.Add(oTempLinks, Codes.Base.Code)

                    ' Shape4
                    oTempLinks(0) = oLinkArray(11)
                    oTempLinks(1) = oLinkArray(13)
                    oTempLinks(2) = oLinkArray(12)
                    oTempLinks(3) = oLinkArray(10)
                    corridorShapes.Add(oTempLinks, Codes.SubBase.Code)

                    'If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
                    'Else
                    '    oLinkArray(6).Codes.TryAdd(Codes.Pave1.Code)
                    'End If
                Else
                    oPointArray(7) = corridorPoints.Add(dPointHorzVertArray(7, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(7, 1) - dPointHorzVertArray(1, 1), "")
                    oPointArray(8) = corridorPoints.Add(dPointHorzVertArray(8, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(8, 1) - dPointHorzVertArray(1, 1), Codes.EPSBase.Code)
                    oLinkPointArray(0) = oPointArray(7)
                    oLinkPointArray(1) = oPointArray(8)
                    oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, Codes.Base.Code)
                    oLinkPointArray(0) = oPointArray(8)
                    oLinkPointArray(1) = oPointArray(6)
                    oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, Codes.Pave2.Code)
                    oLinkPointArray(0) = oPointArray(5)
                    oLinkPointArray(1) = oPointArray(7)
                    oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")
                    ' Shape3
                    oTempLinks(0) = oLinkArray(8)
                    oTempLinks(1) = oLinkArray(10)
                    oTempLinks(2) = oLinkArray(9)
                    oTempLinks(3) = oLinkArray(7)
                    corridorShapes.Add(oTempLinks, Codes.Base.Code)

                    'Handle subbase shape trimming
                    Dim sCode(1) As String
                    sCode(0) = Codes.SubBase.Code
                    sCode(1) = Codes.Datum.Code
                    HandleShapeTrimming(corridorState, _
                                        oOrigin, _
                                        Not (vSide = Utilities.Left), _
                                        oTargetSurfaceId, _
                                        oAlignmentId, _
                                        dPointHorzVertArray, _
                                        7, _
                                        8, _
                                        -1, _
                                        -1, _
                                        dSubbaseSlope, _
                                        dDaylightSlope, _
                                        sCode, _
                                        oPointArray(2))
                End If
            Else
                'so the surface has intersection with base shape
                Dim oDaylightLinkIntersectionPtWithSurface As IPoint
                oDaylightLinkIntersectionPtWithSurface = Nothing
                Dim oL9IntersectionPtWithSurface As IPoint
                oL9IntersectionPtWithSurface = Nothing


                'Handle base shape trimming
                Dim sCode() As String
                ReDim sCode(0)
                sCode(0) = Codes.Base.Code
                HandleShapeTrimming(corridorState, _
                                    oOrigin, _
                                    Not (vSide = Utilities.Left), _
                                    oTargetSurfaceId, _
                                    oAlignmentId, _
                                    dPointHorzVertArray, _
                                    5, _
                                    6, _
                                    7, _
                                    8, _
                                    dSubbaseSlope, _
                                    dDaylightSlope, _
                                    sCode, _
                                    Nothing)
                'Handle subbase shape trimming
                ReDim sCode(1)
                sCode(0) = Codes.SubBase.Code
                sCode(1) = Codes.Datum.Code
                HandleShapeTrimming(corridorState, _
                                    oOrigin, _
                                    Not (vSide = Utilities.Left), _
                                    oTargetSurfaceId, _
                                    oAlignmentId, _
                                    dPointHorzVertArray, _
                                    7, _
                                    8, _
                                    -1, _
                                    -1, _
                                    dSubbaseSlope, _
                                    dDaylightSlope, _
                                    sCode, _
                                    oPointArray(2))
            End If
            'Handle the subbase trimming, according to spec, the subbase shape is determined by P8, last intersection point between L10 and surface, intersection point between daylight link and surface(P10<elevation<P8 )
            'Dim oL12IntersectionPtWithSurface As IPoint
            'Dim bNoIntersectionWithDayL12Link As Boolean
            'oTestPoint.Offset = dPointHorzVertArray(2, 0)
            'oTestPoint.Elevation = dPointHorzVertArray(2, 1)
            'oTestPoint.Station = corridorState.CurrentStation
            'oL12IntersectionPtWithSurface = IntersectSurface(corridorState, _
            '                                                oTargetSurfaceId, _
            '                                                oAlignmentId, _
            '                                                oTestPoint, _
            '                                                dPointHorzVertArray, _
            '                                                8, _
            '                                                Not (vSide = Utilities.Left), _
            '                                                dDaylightSlope, _
            '                                                bNoIntersectionWithDayL12Link, _
            '                                                False, _
            '                                                False, _
            '                                                -1)
            'If Not bNoIntersectionWithDayL12Link Then
            '    Dim oL10LastIntersectionPtWithSurface As IPoint
            '    Dim bL10NoIntersection As Boolean
            '    oTestPoint.Offset = dPointHorzVertArray(8, 0)
            '    oTestPoint.Elevation = dPointHorzVertArray(8, 1)
            '    oTestPoint.Station = corridorState.CurrentStation
            '    oL10LastIntersectionPtWithSurface = IntersectSurface(corridorState, _
            '                                                         oTargetSurfaceId, _
            '                                                         oAlignmentId, _
            '                                                         oTestPoint, _
            '                                                         dPointHorzVertArray, _
            '                                                         7, _
            '                                                         vSide = Utilities.Left, _
            '                                                         -dSubbaseSlope, _
            '                                                         bL10NoIntersection, _
            '                                                         True)
            '    If Not bL10NoIntersection Then
            '        Dim oOtherPointsArray(0) As IPoint
            '        oOtherPointsArray(0) = corridorPoints.Add(dPointHorzVertArray(8, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(8, 1) - dPointHorzVertArray(1, 1), "")
            '        Dim sCode(1) As String
            '        sCode(0) = Codes.SubBase.Code
            '        sCode(1) = Codes.Datum.Code
            '        DrawShape(corridorState, _
            '                  oOrigin, _
            '                  oTargetSurfaceId, _
            '                  oAlignmentId, _
            '                  oL10LastIntersectionPtWithSurface, _
            '                  oL12IntersectionPtWithSurface, _
            '                  oOtherPointsArray, _
            '                  sCode, _
            '                  True, _
            '                  False)

            '        oPointArray(8) = corridorPoints.Add(dPointHorzVertArray(8, 0) - oOrigin.Offset, dPointHorzVertArray(8, 1) - oOrigin.Elevation, Codes.EPSBase.Code)
            '        oPointArray(10) = corridorPoints.Add(oL12IntersectionPtWithSurface.Offset - oOrigin.Offset, oL12IntersectionPtWithSurface.Elevation - oOrigin.Elevation, Codes.DaylightSub.Code)
            '        ' Add L9 and L12
            '        oLinkPointArray(0) = oPointArray(6)
            '        oLinkPointArray(1) = oPointArray(8)
            '        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")
            '        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
            '        Else
            '            oLinkArray(9).Codes.TryAdd(Codes.Pave2.Code)
            '        End If
            '        oLinkPointArray(0) = oPointArray(8)
            '        oLinkPointArray(1) = oPointArray(10)
            '        oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, "")
            '        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
            '        Else
            '            oLinkArray(12).Codes.TryAdd(Codes.Base.Code)
            '        End If
            '        ' Add L14 according to the new spec.
            '        oLinkPointArray(0) = oPointArray(2)
            '        oLinkPointArray(1) = oPointArray(10)
            '        oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, "")
            '        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
            '        Else
            '            oLinkArray(14).Codes.TryAdd(Codes.Top.Code)
            '        End If
            '    Else
            '        'add codes to point

            '    End If
            'Else
            '    'add the codes to point

            'End If

            GoTo SetOutputparamters
        End If

ProcessPtsLinksAndShapes:

        ' Add points to corridorState.Points


        '----------------------------------------------------------------
        ' Add points with codes

        For i = 1 To SumOfPoints
            oPointArray(i) = corridorPoints.Add(dPointHorzVertArray(i, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(i, 1) - dPointHorzVertArray(1, 1), sPointCodeArray(i, 0))
        Next

        '---------------------------------------------------------
        ' Create the subassembly links

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(1).Codes.TryAdd(Codes.Top.Code)
            oLinkArray(1).Codes.TryAdd(Codes.Pave.Code)
        End If

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(3)
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(3).Codes.TryAdd(Codes.Pave.Code)
        End If

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(4)
        oLinkArray(4) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(4).Codes.TryAdd(Codes.Pave1.Code)
        End If

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(5)
        oLinkArray(5) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(4)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(6) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(6).Codes.TryAdd(Codes.Pave1.Code)
        End If

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(6)
        oLinkArray(7) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(7).Codes.TryAdd(Codes.Pave2.Code)
        End If

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(7)
        oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(9).Codes.TryAdd(Codes.Pave2.Code)
        End If

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(8)
        oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(10).Codes.TryAdd(Codes.Base.Code)
        End If

        oLinkPointArray(0) = oPointArray(7)
        oLinkPointArray(1) = oPointArray(9)
        oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, "")

        oLinkPointArray(0) = oPointArray(8)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(12).Codes.TryAdd(Codes.Base.Code)
        End If

        oLinkPointArray(0) = oPointArray(9)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(13).Codes.TryAdd(Codes.Datum.Code)
            oLinkArray(13).Codes.TryAdd(Codes.SubBase.Code)
        End If

        ' Add L14 according to the new spec.
        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(10)
        oLinkArray(14) = oCorridorLinks.Add(oLinkPointArray, "")
        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
        Else
            oLinkArray(14).Codes.TryAdd(Codes.Top.Code)
        End If

        '---------------------------------------------------------
        ' Create the subassembly shapes

        ' Shape1
        oTempLinks(0) = oLinkArray(1)
        oTempLinks(1) = oLinkArray(3)
        oTempLinks(2) = oLinkArray(4)
        oTempLinks(3) = oLinkArray(2)
        corridorShapes.Add(oTempLinks, Codes.Pave1.Code)

        ' Shape2
        oTempLinks(0) = oLinkArray(4)
        oTempLinks(1) = oLinkArray(6)
        oTempLinks(2) = oLinkArray(7)
        oTempLinks(3) = oLinkArray(5)
        corridorShapes.Add(oTempLinks, Codes.Pave2.Code)

        ' Shape3
        oTempLinks(0) = oLinkArray(7)
        oTempLinks(1) = oLinkArray(9)
        oTempLinks(2) = oLinkArray(10)
        oTempLinks(3) = oLinkArray(8)
        corridorShapes.Add(oTempLinks, Codes.Base.Code)

        ' Shape4
        oTempLinks(0) = oLinkArray(10)
        oTempLinks(1) = oLinkArray(12)
        oTempLinks(2) = oLinkArray(13)
        oTempLinks(3) = oLinkArray(11)
        corridorShapes.Add(oTempLinks, Codes.SubBase.Code)

        ' According to the new spec, we have a new link--L14, so we should create a new shape that contains L14.
        ' Create a new Shape that formed by L1, L14, L13, L11, L8, L5, L2.
        ReDim oTempLinks(6)
        oTempLinks(0) = oLinkArray(1)
        oTempLinks(1) = oLinkArray(14)
        oTempLinks(2) = oLinkArray(13)
        oTempLinks(3) = oLinkArray(11)
        oTempLinks(4) = oLinkArray(8)
        oTempLinks(5) = oLinkArray(5)
        oTempLinks(6) = oLinkArray(2)
        corridorShapes.Add(oTempLinks, "")

SetOutputparamters:
        ' Set Outputparameters
        Dim oParamDouble As ParamDouble
        Try
            ' Fix defect#815807. The value of "Daylight Slope" should not be inversed.
            oParamDouble = oParamsDouble.Add("Daylight Slope", -Abs(dDaylightSlope))
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdSlope
            oParamDouble.DisplayName = "11240"
        Catch
        End Try

        Dim oParam As IParam

        oParam = oParamsDouble.Add("Daylight Offset", dPointHorzVertArray(10, 0))
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
            oParam.DisplayName = "11241"
        End If


        oParam = oParamsDouble.Add("Daylight Elevation", dPointHorzVertArray(10, 1))
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
            oParam.DisplayName = "11242"
        End If

        oParam = oParamsDouble.Add("ShoulderWidth", vShoulderWidth)
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.InputAndOutput
            oParam.DisplayName = "11209"
        End If

        oParam = oParamsDouble.Add("ShoulderSlope", vShoulderSlope)
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.InputAndOutput
            oParam.DisplayName = "11243"
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("ShoulderWidth", vShoulderWidth)
        oParamsLong.Add("UseSuperelevationSlope", vUseSuperelevationSlope)
        oParamsDouble.Add("ShoulderSlope", dShoulderSlope) ' Note: the meaning of the parameter is calculated value.
        oParamsLong.Add("HoldDaylightSlope", vHoldDaylightSlope)
        oParamsDouble.Add("DaylightSlope", dDaylightSlope) ' Note: the meaning of the parameter is calculated value.
        oParamsDouble.Add("DaylightWidth", dDaylightWidth) ' Note: the meaning of the parameter is calculated value.
        oParamsLong.Add("SuperelevateSubBase", vSuperelevateSubBase)
        oParamsDouble.Add("SubbaseSlope", dSubbaseSlope) ' Note: the meaning of the parameter is calculated value.
        oParamsDouble.Add("Pave1Depth", vPave1Depth)
        oParamsDouble.Add("Pave2Depth", vPave2Depth)
        oParamsDouble.Add("BaseDepth", vBaseDepth)
        oParamsDouble.Add("SubbaseDepth", vSubbaseDepth)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodeArray(,) As String, ByVal sLinkCodeArray(,) As String, ByVal sShapeCodeArray() As String)

        ''*********************************************************
        'On Error GoTo ErrorHandler

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If

        sPointCodeArray(1, 0) = ""
        sPointCodeArray(2, 0) = Codes.EPS.Code
        sPointCodeArray(3, 0) = ""
        sPointCodeArray(4, 0) = Codes.EPSPave1.Code
        sPointCodeArray(5, 0) = ""
        sPointCodeArray(6, 0) = Codes.EPSPave2.Code
        sPointCodeArray(7, 0) = ""
        sPointCodeArray(8, 0) = Codes.EPSBase.Code
        sPointCodeArray(9, 0) = ""
        sPointCodeArray(10, 0) = Codes.DaylightSub.Code

    End Sub

    'Private Sub FillLeftPointAndLink()
    '    For i = 7 To 10
    '        oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodeArray(i, 0))
    '    Next
    '    oLinkPointArray(0) = oPointArray(5)
    '    oLinkPointArray(1) = oPointArray(7)
    '    oLinkArray(8) = oCorridorLinks.Add(oLinkPointArray, "")

    '    oLinkPointArray(0) = oPointArray(6)
    '    oLinkPointArray(1) = oPointArray(8)
    '    oLinkArray(9) = oCorridorLinks.Add(oLinkPointArray, "")
    '    If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
    '    Else
    '        oLinkArray(9).Codes.TryAdd(Codes.Pave2.Code)
    '    End If

    '    oLinkPointArray(0) = oPointArray(7)
    '    oLinkPointArray(1) = oPointArray(8)
    '    oLinkArray(10) = oCorridorLinks.Add(oLinkPointArray, "")
    '    If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
    '    Else
    '        oLinkArray(10).Codes.TryAdd(Codes.Base.Code)
    '    End If

    '    oLinkPointArray(0) = oPointArray(7)
    '    oLinkPointArray(1) = oPointArray(9)
    '    oLinkArray(11) = oCorridorLinks.Add(oLinkPointArray, "")

    '    oLinkPointArray(0) = oPointArray(8)
    '    oLinkPointArray(1) = oPointArray(10)
    '    oLinkArray(12) = oCorridorLinks.Add(oLinkPointArray, "")
    '    If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
    '    Else
    '        oLinkArray(12).Codes.TryAdd(Codes.Base.Code)
    '    End If

    '    oLinkPointArray(0) = oPointArray(9)
    '    oLinkPointArray(1) = oPointArray(10)
    '    oLinkArray(13) = oCorridorLinks.Add(oLinkPointArray, "")
    '    If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
    '    Else
    '        oLinkArray(13).Codes.TryAdd(Codes.Datum.Code)
    '        oLinkArray(13).Codes.TryAdd(Codes.SubBase.Code)
    '    End If
    'End Sub

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: IsLinkAboveSurface
    '
    '   Description: IsLinkAboveSurface,check whether the link determined by 
    '                startpoint and endpoint is above surface. Because we already  
    '                know the link has strictly above or below relation with surface in advance, 
    '                so we just need use the mid point of the link to judge
    '        corridorState:            INPUT the corridor state
    '        oTargetSurfaceId:   INPUT the surface id
    '        oAlignmentId:           INPUT the alignment
    '        oStartPoint:    INPUT the start point of the link
    '        oEndPoint:    INPUT the end point of the link
    '
    '   returns: true if above, false if below.
    ' *************************************************************************

    Private Function IsLinkAboveSurface(ByVal corridorState As CorridorState, _
                                        ByVal oTargetSurfaceId As ObjectId, _
                                        ByVal oAlignmentId As ObjectId, _
                                        ByVal oStartPoint As IPoint, _
                                        ByVal oEndPoint As IPoint) As Boolean
        Dim oMidPt As New PointInMem
        oMidPt.Offset = (oStartPoint.Offset + oEndPoint.Offset) / 2
        oMidPt.Elevation = (oStartPoint.Elevation + oEndPoint.Elevation) / 2
        oMidPt.Station = oStartPoint.Station
        Return corridorState.IsAboveSurface(oTargetSurfaceId, oAlignmentId, oMidPt)
    End Function

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: LinkLocationRelationWithSurface
    '
    '   Description: LinkLocationRelationWithSurface,used to check whether the link determined by 
    '                startpoint and endpoint has strict location relation with surface(i.e totally
    '                above or totally below). 
    '        corridorState:            INPUT the corridor state
    '        oTargetSurfaceId:   INPUT the surface id
    '        oAlignmentId:           INPUT the alignment
    '        isAbove             INPUT indicate to determine whether the link is totally above surface 
    '                            if true, otherwise to determine whether the link is totally below surface 
    '        dStartPtX:    INPUT the X of start point of the link
    '        dStartPtY:    INPUT the Y of start point of the link
    '        dEndPtX:    INPUT the X of end point of the link
    '        dEndPtY:    INPUT the Y of end point of the link
    '        vSide:      INPUT the side of this SA
    '   returns: true if the link is totally above or below the surface according to the isAbove argument ,otherwise false
    ' *************************************************************************

    Private Function LinkLocationRelationWithSurface(ByVal corridorState As CorridorState, _
                                                     ByVal oTargetSurfaceId As ObjectId, _
                                                     ByVal isAbove As Boolean, _
                                                     ByVal oAlignmentId As ObjectId, _
                                                     ByVal dStartPtX As Double, _
                                                     ByVal dStartPtY As Double, _
                                                     ByVal dEndPtX As Double, _
                                                     ByVal dEndPtY As Double, _
                                                     ByVal bRight As Boolean, _
                                                     ByVal dShoulderSlope As Double) As Boolean
        Dim oTestPoint As New PointInMem
        Dim oIntersectionPointWithSurface As IPoint
        Dim bRet As Boolean = False
        oIntersectionPointWithSurface = Nothing
        oTestPoint.Offset = dStartPtX
        oTestPoint.Elevation = dStartPtY
        oTestPoint.Station = corridorState.CurrentStation
        'Dim dShoulderSlope As Double
        ''keep the slope value as positive 
        'If vSide = Utilities.Left Then
        '    dShoulderSlope = (dStartPtY - dEndPtY) / (dStartPtX - dEndPtX)
        'Else
        '    dShoulderSlope = (dStartPtY - dEndPtY) / (dEndPtX - dStartPtX)
        'End If
        If corridorState.IsAboveSurface(oTargetSurfaceId, oAlignmentId, oTestPoint) Then
            If Not isAbove Then
                Return bRet
            End If
        Else
            If isAbove Then
                Return bRet
            End If
        End If

        Try
            oIntersectionPointWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, bRight, dShoulderSlope)
        Catch
        End Try
        If (Not oIntersectionPointWithSurface Is Nothing) Then
            ' The SA is totally above the surface
            If ((bRight And (oIntersectionPointWithSurface.Offset > dEndPtX)) Or ((Not bRight) And (oIntersectionPointWithSurface.Offset < dEndPtX))) Then
                bRet = True
            End If
        Else
            bRet = True
        End If
        Return bRet
    End Function


    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: DrawShape
    '
    '   Description: Getting ahead along the surface from the sample startpoint to the smaple endpoint to form the link
    '                Use this link and oOtherLinkArray to form a shape
    '                If the points on surface is below the link determined by oLinkStartPoint and oLinkEndPoint,
    '                then use the points on link instead.
    '           
    '        corridorState:            INPUT the corridor state
    '        oTargetSurfaceId:   INPUT the surface id
    '        oAlignmentId:           INPUT the alignment
    '        oSampleStartPoint:    INPUT the sample start point on the surface
    '        oSampleEndPoint:    INPUT the sample end point on the surface
    '        iLinkStartPointIndex:    INPUT the  start point of the L10 link
    '        iLinkEndPointIndex:    INPUT the  end point of the L10 link
    '        oOtherLinkArray() INPUT the other links to compose the shape
    '
    ' *************************************************************************

    Private Sub DrawShape(ByVal corridorState As CorridorState, _
                          ByVal oOrigin As IPoint, _
                          ByVal bRight As Boolean, _
                          ByVal oTargetSurfaceId As ObjectId, _
                          ByVal oAlignmentId As ObjectId, _
                          ByVal oSampleStartPoint As IPoint, _
                          ByVal oSampleEndPoint As IPoint, _
                          ByVal dPointHorzVertArray(,) As Double, _
                          ByVal iLinkStartPointIndex As Integer, _
                          ByVal iLinkEndPointIndex As Integer, _
                          ByVal oOtherPointsArray() As IPoint, _
                          ByVal dShoulderSlope As Double, _
                          ByVal sCode() As String, _
                          Optional ByVal nLinkIndex As Integer = -1, _
                          Optional ByVal slinkCode As String = "", _
                          Optional ByVal bStartPtOnL10 As Boolean = False, _
                          Optional ByVal bEndPtOnL10 As Boolean = False, _
                          Optional ByVal bStartPtOnL7 As Boolean = False, _
                          Optional ByVal bEndPtOnL7 As Boolean = False)
        'We need to get the sample startpt and endpt on L10 (we call them tempSampleStartPt and tempSampleEndPt), for the original smaple start and end point, we call them global sample point
        'We only need to draw a perpendicular from the global sampleStartPt(sampleEndPt) to L10, get the intersection point, use this point as startpoint to get the intersection point(PI) with Surface
        'PI is the tempSampleStartPt(tempSampleEndPt)
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oSampledSectionLinks As SampledSectionLinkCollection
        Dim oStartPtOnSurface As New PointInMem
        Dim oEndPtOnSurface As New PointInMem
        'Get the startpoint and endpoint on L10
        Dim dHorzArray(1) As Double
        Dim dVertArray(1) As Double
        'Dim dShoulderSlope As Double

        Dim oLinkPointArray(1) As IPoint

        Dim oBaseLinks() As Link
        Dim iExistingLinkNo As Long
        If Not oOtherPointsArray Is Nothing Then
            iExistingLinkNo = UBound(oOtherPointsArray) + 1
        Else
            iExistingLinkNo = 0
        End If
        ReDim oBaseLinks(iExistingLinkNo)

        Dim oLinkStartPoint, oLinkEndPoint As New PointInMem
        oLinkStartPoint.Offset = dPointHorzVertArray(iLinkStartPointIndex, 0)
        oLinkStartPoint.Elevation = dPointHorzVertArray(iLinkStartPointIndex, 1)
        oLinkEndPoint.Offset = dPointHorzVertArray(iLinkEndPointIndex, 0)
        oLinkEndPoint.Elevation = dPointHorzVertArray(iLinkEndPointIndex, 1)


        dHorzArray(0) = oSampleStartPoint.Offset
        dHorzArray(1) = oSampleEndPoint.Offset
        If bRight Then
            'dShoulderSlope = (oLinkStartPoint.Elevation - oLinkEndPoint.Elevation) / (oLinkEndPoint.Offset - oLinkStartPoint.Offset)
            dVertArray(0) = oLinkStartPoint.Elevation + (dHorzArray(0) - oLinkStartPoint.Offset) * dShoulderSlope
            dVertArray(1) = oLinkStartPoint.Elevation + (dHorzArray(1) - oLinkStartPoint.Offset) * dShoulderSlope
        Else
            'dShoulderSlope = (oLinkStartPoint.Elevation - oLinkEndPoint.Elevation) / (oLinkStartPoint.Offset - oLinkEndPoint.Offset)
            dVertArray(0) = oLinkStartPoint.Elevation - (dHorzArray(0) - oLinkStartPoint.Offset) * dShoulderSlope
            dVertArray(1) = oLinkStartPoint.Elevation - (dHorzArray(1) - oLinkStartPoint.Offset) * dShoulderSlope
        End If

        Dim oTestPoint As New PointInMem
        Dim oTempSampleStartPt As IPoint
        oTempSampleStartPt = Nothing
        Dim oTempSampleEndPt As IPoint
        oTempSampleEndPt = Nothing
        Dim bNoSampleStartPt As Boolean = False
        Dim bNoSampleEndPt As Boolean = False
        If Not bStartPtOnL10 Then
            oTestPoint.Offset = dHorzArray(0)
            oTestPoint.Elevation = dVertArray(0)
            oTestPoint.Station = oOrigin.Station
            Try
                oTempSampleStartPt = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, bRight, dShoulderSlope)
            Catch
                oTempSampleStartPt = Nothing
            End Try

            If Not oTempSampleStartPt Is Nothing Then
                If (((bRight) And (oTempSampleStartPt.Offset > oLinkEndPoint.Offset)) Or ((Not bRight) And (oTempSampleStartPt.Offset < oLinkEndPoint.Offset))) Then
                    bNoSampleStartPt = True
                Else
                    bNoSampleStartPt = False
                End If
            Else
                bNoSampleStartPt = True
            End If
        Else
            oTempSampleStartPt = oSampleStartPoint
            bNoSampleStartPt = False
        End If

        If Not bNoSampleStartPt Then
            If Not bEndPtOnL10 Then
                oTestPoint.Offset = dHorzArray(1)
                oTestPoint.Elevation = dVertArray(1)
                oTestPoint.Station = oOrigin.Station
                Try
                    oTempSampleEndPt = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, Not bRight, -dShoulderSlope)
                Catch
                    oTempSampleEndPt = Nothing
                End Try

                If Not oTempSampleEndPt Is Nothing Then
                    'If (((bRight) And (oTempSampleEndPt.Offset <= oTempSampleStartPt.Offset)) Or ((Not bRight) And (oTempSampleEndPt.Offset >= oTempSampleStartPt.Offset))) Then
                    '    bNoSampleEndPt = True
                    'Else
                    '    bNoSampleEndPt = False
                    'End If
                    If FuzzyLargerThan(bRight, oTempSampleEndPt, oTempSampleStartPt) Then
                        bNoSampleEndPt = False
                    Else
                        bNoSampleEndPt = True
                    End If
                Else
                    bNoSampleEndPt = True
                End If
            Else
                oTempSampleEndPt = oSampleEndPoint
                If FuzzyLargerThan(bRight, oTempSampleEndPt, oTempSampleStartPt) Then
                    bNoSampleEndPt = False
                Else
                    bNoSampleEndPt = True
                End If
            End If
        Else
            bNoSampleEndPt = True
        End If

        If Not (bNoSampleStartPt And bNoSampleEndPt) Then
            If bNoSampleEndPt Then
                DrawShape(corridorState, _
                          oOrigin, _
                          oTargetSurfaceId, _
                          oAlignmentId, _
                          oSampleStartPoint, _
                          oSampleEndPoint, _
                          oOtherPointsArray, _
                          sCode, _
                          nLinkIndex, _
                          slinkCode, _
                          Not (bEndPtOnL7 Or (bStartPtOnL10 And (Not bEndPtOnL10) And (Not bEndPtOnL7))) And Not (bStartPtOnL7 And bEndPtOnL10), _
                          bEndPtOnL10, _
                          Not (bStartPtOnL7 And bEndPtOnL10))
                '(bStartPtOnL7 And bEndPtOnL10) And Not bEndPtOnL7, _
                Exit Sub
            End If
            ' Dynamically allocated array for the points on existing surface below strippingDepth
            Dim dHorzDynArray() As Double
            Dim dVertDynArray() As Double
            Dim oSectionLink As SampledSectionLink
            Dim iIndex As Integer
            Dim oOriginLinkNo As Long = 0
            Dim oSamplePoints() As IPoint
            '--------------------
            Dim iLinksOnSurface As Integer
            Dim oTempSampleStartPt1 As New PointInMem
            oTempSampleStartPt1.Offset = oTempSampleStartPt.Offset
            oTempSampleStartPt1.Elevation = oTempSampleStartPt.Elevation
            oTempSampleStartPt1.Station = oOrigin.Station
            Dim oTempSampleEndPt1 As New PointInMem
            'keep the point for later use
            Dim oTempLinkStartPt As IPoint = Nothing
            Dim oTempLinkEndPt As IPoint = Nothing
            Dim oTempBaseLink() As Link
            Dim iterator As Integer
            If Not bStartPtOnL10 Then
                'first sample links from global sample startpt to temp smaple startpt
                oStartPtOnSurface.Offset = oSampleStartPoint.Offset
                oStartPtOnSurface.Elevation = oSampleStartPoint.Elevation
                oStartPtOnSurface.Station = oSampleStartPoint.Station
                oEndPtOnSurface.Offset = oTempSampleStartPt.Offset
                oEndPtOnSurface.Elevation = oTempSampleStartPt.Elevation
                oEndPtOnSurface.Station = oTempSampleStartPt.Station

                oSampledSectionLinks = corridorState.SampleSection(oTargetSurfaceId, oAlignmentId, oStartPtOnSurface, oEndPtOnSurface)
                iLinksOnSurface = 0
                For Each oSectionLink In oSampledSectionLinks
                    iLinksOnSurface = iLinksOnSurface + 1
                Next

                ReDim dHorzDynArray(0 To iLinksOnSurface - 1)
                ReDim dVertDynArray(0 To iLinksOnSurface - 1)

                If iLinksOnSurface < 1 Then
                    Utilities.RecordError(corridorState, CorridorError.ElevationAtStationNotFound, "oTargetSurfaceId", "ShoulderWidening")
                End If
                ' the last point is set equal to oRealPt2

                iIndex = 0
                For Each oSectionLink In oSampledSectionLinks
                    dHorzDynArray(iIndex) = oSectionLink.StartPointOffset - oOrigin.Offset
                    dVertDynArray(iIndex) = oSectionLink.StartPointElevation - oOrigin.Elevation
                    iIndex = iIndex + 1
                Next
                ReDim oSamplePoints(iLinksOnSurface)

                For iIndex = 0 To iLinksOnSurface
                    If (iIndex) < iLinksOnSurface Then
                        oSamplePoints(iIndex) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), "")
                    Else
                        oSamplePoints(iIndex) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, "")
                    End If
                Next iIndex

                oOriginLinkNo = UBound(oBaseLinks)
                ReDim oBaseLinks(iLinksOnSurface + oOriginLinkNo - 1)
                For iIndex = 0 To iLinksOnSurface - 1
                    oLinkPointArray(0) = oSamplePoints(iIndex)
                    oLinkPointArray(1) = oSamplePoints(iIndex + 1)
                    oBaseLinks(iIndex) = oCorridorLinks.Add(oLinkPointArray, "")
                    If Not bStartPtOnL7 Then
                        oBaseLinks(iIndex).Codes.TryAdd(sCode(0))
                    End If
                Next iIndex

                'For iIndex = oOriginLinkNo - dExistingLinkNo To iLinksOnSurface + oOriginLinkNo - dExistingLinkNo - 1

                '    oLinkPointArray(0) = corridorPoints.Add(dHorzDynArray(iIndex - oOriginLinkNo + dExistingLinkNo), dVertDynArray(iIndex - oOriginLinkNo + dExistingLinkNo), "")

                '    If (iIndex - oOriginLinkNo + dExistingLinkNo + 1) < iLinksOnSurface - 1 Then
                '        oLinkPointArray(1) = corridorPoints.Add(dHorzDynArray(iIndex - oOriginLinkNo + dExistingLinkNo + 1), dVertDynArray(iIndex - oOriginLinkNo + dExistingLinkNo + 1), "")
                '    Else
                '        oLinkPointArray(1) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, "")
                '    End If
                '    oBaseLinks(iIndex - oOriginLinkNo + dExistingLinkNo) = oCorridorLinks.Add(oLinkPointArray, sCode)

                '    '----------------------------
                'Next iIndex
                'keep the end point of this section as the start point of next section
                oTempLinkStartPt = oSamplePoints(0)
                oTempLinkEndPt = oSamplePoints(UBound(oSamplePoints))
            End If
            Dim bFirstRound As Boolean = True
            While (True)
                oTestPoint.Offset = oTempSampleStartPt1.Offset
                oTestPoint.Elevation = oTempSampleStartPt1.Elevation
                oTestPoint.Station = oOrigin.Station
                ForwardABit(bRight, _
                             oTestPoint.Offset, _
                             oTestPoint.Elevation, _
                             dShoulderSlope, _
                             dPointHorzVertArray, _
                             iLinkEndPointIndex)
                Try
                    oTempSampleEndPt1 = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, bRight, dShoulderSlope)
                Catch
                    oTempSampleEndPt1 = Nothing
                End Try

                If Not oTempSampleEndPt Is Nothing And Not oTempSampleEndPt1 Is Nothing Then

                    If FuzzyLargerThan(bRight, oTempSampleEndPt1, oTempSampleEndPt) Then
                        bNoSampleEndPt = True
                    Else
                        bNoSampleEndPt = False
                    End If
                Else
                    bNoSampleEndPt = True
                End If

                If bNoSampleEndPt Then
                    Exit While
                End If

                If IsLinkAboveSurface(corridorState, oTargetSurfaceId, oAlignmentId, oTempSampleStartPt1, oTempSampleEndPt1) Then
                    If Not oTempLinkEndPt Is Nothing Then
                        oLinkPointArray(0) = oTempLinkEndPt
                    Else
                        oLinkPointArray(0) = corridorPoints.Add(oTempSampleStartPt1.Offset - oOrigin.Offset, oTempSampleStartPt1.Elevation - oOrigin.Elevation, "")
                        oTempLinkStartPt = oLinkPointArray(0)
                    End If
                    oLinkPointArray(1) = corridorPoints.Add(oTempSampleEndPt1.Offset - oOrigin.Offset, oTempSampleEndPt1.Elevation - oOrigin.Elevation, "")
                    oOriginLinkNo = UBound(oBaseLinks)

                    ReDim oTempBaseLink(oOriginLinkNo)
                    For iterator = 0 To oOriginLinkNo
                        oTempBaseLink(iterator) = oBaseLinks(iterator)
                    Next iterator
                    ReDim oBaseLinks(1 + oOriginLinkNo)
                    For iterator = 0 To oOriginLinkNo
                        oBaseLinks(iterator) = oTempBaseLink(iterator)
                    Next iterator
                    oBaseLinks(1 + oOriginLinkNo - iExistingLinkNo) = oCorridorLinks.Add(oLinkPointArray, sCode)
                    oTempLinkEndPt = oLinkPointArray(1)

                Else

                    'collect the link
                    '--------------------
                    oStartPtOnSurface.Offset = oTempSampleStartPt1.Offset
                    oStartPtOnSurface.Elevation = oTempSampleStartPt1.Elevation
                    oStartPtOnSurface.Station = oTempSampleStartPt1.Station
                    oEndPtOnSurface.Offset = oTempSampleEndPt1.Offset
                    oEndPtOnSurface.Elevation = oTempSampleEndPt1.Elevation
                    oEndPtOnSurface.Station = oTempSampleEndPt1.Station

                    oSampledSectionLinks = corridorState.SampleSection(oTargetSurfaceId, oAlignmentId, oStartPtOnSurface, oEndPtOnSurface)

                    iLinksOnSurface = 0
                    For Each oSectionLink In oSampledSectionLinks
                        iLinksOnSurface = iLinksOnSurface + 1
                    Next
                    If iLinksOnSurface < 1 Then
                        Utilities.RecordError(corridorState, CorridorError.ElevationAtStationNotFound, "oTargetSurfaceId", "ShoulderWidening")
                    End If


                    ReDim dHorzDynArray(0 To iLinksOnSurface - 1)
                    ReDim dVertDynArray(0 To iLinksOnSurface - 1)
                    ' the last point is set equal to oRealPt2

                    iIndex = 0
                    For Each oSectionLink In oSampledSectionLinks
                        dHorzDynArray(iIndex) = oSectionLink.StartPointOffset - oOrigin.Offset
                        dVertDynArray(iIndex) = oSectionLink.StartPointElevation - oOrigin.Elevation
                        iIndex = iIndex + 1
                    Next
                    'First Get all the points
                    ReDim oSamplePoints(iLinksOnSurface)
                    For iIndex = 0 To iLinksOnSurface
                        'We should check whether the point on surface is below L10(P5-P6) link, if yes, we should use corresponding point on L10 instead
                        'Dim y As Double

                        If (iIndex) < iLinksOnSurface Then
                            'If Not bRight Then
                            '    y = (oLinkStartPoint.Elevation - oOrigin.Elevation) - (oLinkStartPoint.Offset - oOrigin.Offset - dHorzDynArray(iIndex - oOriginLinkNo + iExistingLinkNo)) * dShoulderSlope
                            '    'y1 = dVertArray(9) - (dHorzArray(9) - dHorzDynArray(iIndex)) * dShoulderSlope

                            'Else
                            '    y = oLinkStartPoint.Elevation - oOrigin.Elevation - (dHorzDynArray(iIndex - oOriginLinkNo + iExistingLinkNo) - (oLinkStartPoint.Offset - oOrigin.Offset)) * dShoulderSlope
                            '    'y1 = dVertArray(9) - (dHorzDynArray(iIndex) - dHorzArray(9)) * dShoulderSlope
                            'End If
                            'If dVertDynArray(iIndex - oOriginLinkNo + iExistingLinkNo) < y Then
                            '    dVertDynArray(iIndex - oOriginLinkNo + iExistingLinkNo) = y
                            'End If


                            If Not oTempLinkEndPt Is Nothing And iIndex = 0 Then
                                oSamplePoints(iIndex) = oTempLinkEndPt
                            ElseIf iIndex = 0 Then
                                oSamplePoints(iIndex) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), "")
                                oTempLinkStartPt = oSamplePoints(iIndex)
                            Else
                                oSamplePoints(iIndex) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), "")
                            End If
                        Else
                            oSamplePoints(iIndex) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, "")
                        End If

                    Next
                    'keep it for next round
                    oTempLinkEndPt = oSamplePoints(UBound(oSamplePoints))

                    oOriginLinkNo = UBound(oBaseLinks)
                    ReDim oTempBaseLink(oOriginLinkNo)
                    For iterator = 0 To oOriginLinkNo
                        oTempBaseLink(iterator) = oBaseLinks(iterator)
                    Next iterator
                    ReDim oBaseLinks(iLinksOnSurface + oOriginLinkNo)
                    For iterator = 0 To oOriginLinkNo
                        oBaseLinks(iterator) = oTempBaseLink(iterator)
                    Next iterator
                    'ReDim oBaseLinks(iLinksOnSurface + oOriginLinkNo)
                    For iIndex = oOriginLinkNo + 1 - iExistingLinkNo To iLinksOnSurface + oOriginLinkNo - iExistingLinkNo
                        oLinkPointArray(0) = oSamplePoints(iIndex - oOriginLinkNo + iExistingLinkNo - 1)
                        oLinkPointArray(1) = oSamplePoints(iIndex - oOriginLinkNo + iExistingLinkNo)
                        oBaseLinks(iIndex) = oCorridorLinks.Add(oLinkPointArray, sCode)
                    Next iIndex

                    'For iIndex = oOriginLinkNo - dExistingLinkNo To iLinksOnSurface + oOriginLinkNo - dExistingLinkNo - 1
                    '    'We should check whether the point on surface is below L10(P5-P6) link, if yes, we should use corresponding point on L10 instead
                    '    Dim y As Double
                    '    If Not bRight Then
                    '        y = (oLinkStartPoint.Elevation - oOrigin.Elevation) - (oLinkStartPoint.Offset - oOrigin.Offset - dHorzDynArray(iIndex - oOriginLinkNo + dExistingLinkNo)) * dShoulderSlope
                    '        'y1 = dVertArray(9) - (dHorzArray(9) - dHorzDynArray(iIndex)) * dShoulderSlope

                    '    Else
                    '        y = oLinkStartPoint.Elevation - oOrigin.Elevation - (dHorzDynArray(iIndex - oOriginLinkNo + dExistingLinkNo) - (oLinkStartPoint.Offset - oOrigin.Offset)) * dShoulderSlope
                    '        'y1 = dVertArray(9) - (dHorzDynArray(iIndex) - dHorzArray(9)) * dShoulderSlope
                    '    End If
                    '    If dVertDynArray(iIndex - oOriginLinkNo + dExistingLinkNo) < y Then
                    '        dVertDynArray(iIndex - oOriginLinkNo + dExistingLinkNo) = y
                    '    End If
                    '    oLinkPointArray(0) = corridorPoints.Add(dHorzDynArray(iIndex - oOriginLinkNo + dExistingLinkNo), dVertDynArray(iIndex - oOriginLinkNo + dExistingLinkNo), "")

                    '    If (iIndex - oOriginLinkNo + dExistingLinkNo + 1) < iLinksOnSurface - 1 Then
                    '        oLinkPointArray(1) = corridorPoints.Add(dHorzDynArray(iIndex - oOriginLinkNo + dExistingLinkNo + 1), dVertDynArray(iIndex - oOriginLinkNo + dExistingLinkNo + 1), "")
                    '    Else
                    '        oLinkPointArray(1) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, "")
                    '    End If
                    '    oBaseLinks(iIndex - oOriginLinkNo + dExistingLinkNo) = oCorridorLinks.Add(oLinkPointArray, sCode)

                    '    '----------------------------
                    'Next iIndex
                    '--------------------
                End If
                oTempSampleStartPt1.Offset = oTempSampleEndPt1.Offset
                oTempSampleStartPt1.Elevation = oTempSampleEndPt1.Elevation
                oTempSampleStartPt1.Station = oOrigin.Station
                bFirstRound = False

            End While
            If Not bEndPtOnL10 Then
                'then sample links from tmp sample endpt to global smaple endpt
                oStartPtOnSurface.Offset = oTempSampleEndPt.Offset
                oStartPtOnSurface.Elevation = oTempSampleEndPt.Elevation
                oStartPtOnSurface.Station = oTempSampleEndPt.Station
                oEndPtOnSurface.Offset = oSampleEndPoint.Offset
                oEndPtOnSurface.Elevation = oSampleEndPoint.Elevation
                oEndPtOnSurface.Station = oSampleEndPoint.Station

                oSampledSectionLinks = corridorState.SampleSection(oTargetSurfaceId, oAlignmentId, oStartPtOnSurface, oEndPtOnSurface)
                iLinksOnSurface = 0
                For Each oSectionLink In oSampledSectionLinks
                    iLinksOnSurface = iLinksOnSurface + 1
                Next

                ReDim dHorzDynArray(0 To iLinksOnSurface - 1)
                ReDim dVertDynArray(0 To iLinksOnSurface - 1)

                If iLinksOnSurface < 1 Then
                    Utilities.RecordError(corridorState, CorridorError.ElevationAtStationNotFound, "oTargetSurfaceId", "ShoulderWidening")
                End If
                ' the last point is set equal to oRealPt2

                iIndex = 0
                For Each oSectionLink In oSampledSectionLinks
                    dHorzDynArray(iIndex) = oSectionLink.StartPointOffset - oOrigin.Offset
                    dVertDynArray(iIndex) = oSectionLink.StartPointElevation - oOrigin.Elevation
                    iIndex = iIndex + 1
                Next

                ReDim oSamplePoints(iLinksOnSurface)
                For iIndex = 0 To iLinksOnSurface
                    If (iIndex) < iLinksOnSurface Then
                        If Not oTempLinkEndPt Is Nothing And iIndex = 0 Then
                            oSamplePoints(iIndex) = oTempLinkEndPt
                        ElseIf iIndex = 0 Then
                            oSamplePoints(0) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), "")
                            oTempLinkStartPt = oSamplePoints(0)
                        Else
                            oSamplePoints(iIndex) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), "")
                        End If
                    Else
                        oSamplePoints(iIndex) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, "")
                    End If
                Next iIndex

                oTempLinkEndPt = oSamplePoints(UBound(oSamplePoints))
                oOriginLinkNo = UBound(oBaseLinks)
                ReDim oTempBaseLink(oOriginLinkNo)
                For iterator = 0 To oOriginLinkNo
                    oTempBaseLink(iterator) = oBaseLinks(iterator)
                Next iterator
                ReDim oBaseLinks(iLinksOnSurface + oOriginLinkNo)
                For iterator = 0 To oOriginLinkNo
                    oBaseLinks(iterator) = oTempBaseLink(iterator)
                Next iterator
                'ReDim oBaseLinks(iLinksOnSurface + oOriginLinkNo)

                For iIndex = oOriginLinkNo - iExistingLinkNo + 1 To iLinksOnSurface + oOriginLinkNo - iExistingLinkNo
                    oLinkPointArray(0) = oSamplePoints(iIndex - oOriginLinkNo + iExistingLinkNo - 1)
                    oLinkPointArray(1) = oSamplePoints(iIndex - oOriginLinkNo + iExistingLinkNo)
                    oBaseLinks(iIndex) = oCorridorLinks.Add(oLinkPointArray, "")
                    If Not bEndPtOnL7 Then
                        oBaseLinks(iIndex).Codes.TryAdd(sCode)
                    End If
                Next iIndex
            End If
            'For iIndex = oOriginLinkNo - dExistingLinkNo To iLinksOnSurface + oOriginLinkNo - dExistingLinkNo - 1

            '    oLinkPointArray(0) = corridorPoints.Add(dHorzDynArray(iIndex - oOriginLinkNo + dExistingLinkNo), dVertDynArray(iIndex - oOriginLinkNo + dExistingLinkNo), "")

            '    If (iIndex - oOriginLinkNo + dExistingLinkNo + 1) < iLinksOnSurface - 1 Then
            '        oLinkPointArray(1) = corridorPoints.Add(dHorzDynArray(iIndex - oOriginLinkNo + dExistingLinkNo + 1), dVertDynArray(iIndex - oOriginLinkNo + dExistingLinkNo + 1), "")
            '    Else
            '        oLinkPointArray(1) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, "")
            '    End If
            '    oBaseLinks(iIndex - oOriginLinkNo + dExistingLinkNo) = oCorridorLinks.Add(oLinkPointArray, sCode)

            '    '----------------------------
            'Next iIndex

            'At last, add other links 
            'Dim i As Integer = 0
            'For i = UBound(oBaseLinks) - dExistingLinkNo To UBound(oBaseLinks)
            '    oBaseLinks(i) = oOtherLinkArray(i - UBound(oBaseLinks) + dExistingLinkNo)
            'Next i
            Dim i As Integer = 0
            If iExistingLinkNo > 0 Then
                oOriginLinkNo = UBound(oBaseLinks)
                ReDim oTempBaseLink(oOriginLinkNo)
                For iterator = 0 To oOriginLinkNo
                    oTempBaseLink(iterator) = oBaseLinks(iterator)
                Next iterator
                ReDim oBaseLinks(iExistingLinkNo + oOriginLinkNo)
                For iterator = 0 To oOriginLinkNo
                    oBaseLinks(iterator) = oTempBaseLink(iterator)
                Next iterator
                For i = UBound(oBaseLinks) - iExistingLinkNo To UBound(oBaseLinks)
                    If (i = UBound(oBaseLinks) - iExistingLinkNo) And Not oTempLinkEndPt Is Nothing Then
                        oLinkPointArray(0) = oTempLinkEndPt
                        oLinkPointArray(1) = oOtherPointsArray(i - UBound(oBaseLinks) + iExistingLinkNo)
                    ElseIf (i = UBound(oBaseLinks) - iExistingLinkNo) Then
                        oLinkPointArray(0) = oOtherPointsArray(i - UBound(oBaseLinks) + iExistingLinkNo - 1)
                        oTempLinkStartPt = oLinkPointArray(0)
                    Else
                        oLinkPointArray(0) = oOtherPointsArray(i - UBound(oBaseLinks) + iExistingLinkNo - 1)
                        If (i = UBound(oBaseLinks)) Then
                            oLinkPointArray(1) = oTempLinkStartPt
                        Else
                            oLinkPointArray(1) = oOtherPointsArray(i - UBound(oBaseLinks) + iExistingLinkNo)
                        End If
                    End If
                    oBaseLinks(i) = oCorridorLinks.Add(oLinkPointArray, "")
                    If (nLinkIndex >= 0) Then
                        If (i = UBound(oBaseLinks) - iExistingLinkNo + nLinkIndex) Then
                            oBaseLinks(i).Codes.TryAdd(slinkCode)
                        End If
                    End If
                    If (i = UBound(oBaseLinks)) And bStartPtOnL10 Then
                        oBaseLinks(i).Codes.TryAdd(sCode)
                    End If
                    If (i = UBound(oBaseLinks) - iExistingLinkNo) And bEndPtOnL10 Then
                        oBaseLinks(i).Codes.TryAdd(sCode)
                    End If
                Next i
            Else
                oOriginLinkNo = UBound(oBaseLinks)
                ReDim oTempBaseLink(oOriginLinkNo)
                For iterator = 0 To oOriginLinkNo
                    oTempBaseLink(iterator) = oBaseLinks(iterator)
                Next iterator
                ReDim oBaseLinks(1 + oOriginLinkNo)
                For iterator = 0 To oOriginLinkNo
                    oBaseLinks(iterator) = oTempBaseLink(iterator)
                Next iterator
                'ReDim oBaseLinks(iLinksOnSurface + 1)
                oLinkPointArray(0) = oTempLinkEndPt
                oLinkPointArray(1) = oTempLinkStartPt
                oBaseLinks(UBound(oBaseLinks)) = oCorridorLinks.Add(oLinkPointArray, "")
            End If

            'Draw the shape
            corridorShapes.Add(oBaseLinks, sCode(0))
        ElseIf Not bStartPtOnL10 Then
            'we consider the sample surface has not intersection with L10, so we directly call another DrawShape
            DrawShape(corridorState, _
                      oOrigin, _
                      oTargetSurfaceId, _
                      oAlignmentId, _
                      oSampleStartPoint, _
                      oSampleEndPoint, _
                      oOtherPointsArray, _
                      sCode, _
                      nLinkIndex, _
                      slinkCode, _
                      True, _
                      False)
            'Not bEndPtOnL10)
        Else
            'error
        End If
    End Sub


    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: DrawShape
    '
    '   Description: Getting ahead along the surface from the sample startpoint to the smaple endpoint to form the link
    '                Use this link and oOtherLinkArray to form a shape
    '                If the points on surface is below the link determined by oLinkStartPoint and oLinkEndPoint,
    '                then use the points on link instead.
    '           
    '        corridorState:            INPUT the corridor state
    '        oTargetSurfaceId:   INPUT the surface id
    '        oAlignmentId:           INPUT the alignment
    '        oSampleStartPoint:    INPUT the sample start point on the surface
    '        oSampleEndPoint:    INPUT the sample end point on the surface
    '        oLinkStartPoint:    INPUT the  start point of the L10 link
    '        oLinkEndPoint:    INPUT the  end point of the L10 link
    '        oOtherLinkArray() INPUT the other links to compose the shape
    '        sCode   INPUT the codes for shape and links
    '        bAddCodeToSampleLink INPUT, used to indicate whether to add sCode to Sample link
    '        bEndPtOnL9 INPUT used to indicate whether to add sCode to first link
    '        bStartPtOnL10 INPUT used to indicate whether to add sCode to last link
    ' *************************************************************************

    Private Sub DrawShape(ByVal corridorState As CorridorState, _
                          ByVal oOrigin As IPoint, _
                          ByVal oTargetSurfaceId As ObjectId, _
                          ByVal oAlignmentId As ObjectId, _
                          ByVal oStartPtOnSurface As IPoint, _
                          ByVal oEndPtOnSurface As IPoint, _
                          ByVal oOtherPointsArray() As IPoint, _
                          ByVal sCode() As String, _
                          Optional ByVal nLinkIndex As Integer = -1, _
                          Optional ByVal slinkCode As String = "", _
                          Optional ByVal bAddCodeToSampleLink As Boolean = True, _
                          Optional ByVal bEndPtOnL10 As Boolean = False, _
                          Optional ByVal bStartPtOnL10 As Boolean = False)
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes
        Dim oSampledSectionLinks As SampledSectionLinkCollection

        'Get the startpoint and endpoint on L10
        Dim dHorzArray(1) As Double
        Dim dVertArray(1) As Double

        Dim oLinkPointArray(1) As IPoint

        Dim oBaseLinks() As Link
        Dim dExistingLinkNo As Long
        If Not oOtherPointsArray Is Nothing Then
            dExistingLinkNo = UBound(oOtherPointsArray) + 1
        Else
            dExistingLinkNo = 0
        End If
        ReDim oBaseLinks(dExistingLinkNo)

        oSampledSectionLinks = corridorState.SampleSection(oTargetSurfaceId, oAlignmentId, oStartPtOnSurface, oEndPtOnSurface)
        Dim oSectionLink As SampledSectionLink

        '--------------------
        Dim iLinksOnSurface As Integer
        iLinksOnSurface = 0
        For Each oSectionLink In oSampledSectionLinks
            iLinksOnSurface = iLinksOnSurface + 1
        Next
        If iLinksOnSurface < 1 Then
            Utilities.RecordError(corridorState, CorridorError.ElevationAtStationNotFound, "oTargetSurfaceId", "ShoulderWidening")
        End If

        ' Dynamically allocated array for the points on existing surface below strippingDepth
        Dim dHorzDynArray() As Double
        Dim dVertDynArray() As Double
        ReDim dHorzDynArray(0 To iLinksOnSurface - 1)
        ReDim dVertDynArray(0 To iLinksOnSurface - 1)
        ' the last point is set equal to oRealPt2
        Dim iIndex As Integer
        iIndex = 0
        For Each oSectionLink In oSampledSectionLinks
            dHorzDynArray(iIndex) = oSectionLink.StartPointOffset - oOrigin.Offset
            dVertDynArray(iIndex) = oSectionLink.StartPointElevation - oOrigin.Elevation
            iIndex = iIndex + 1
        Next
        'First Get all the points
        Dim oSamplePoints(iLinksOnSurface) As IPoint
        For iIndex = 0 To iLinksOnSurface
            If (iIndex) < iLinksOnSurface Then
                oSamplePoints(iIndex) = corridorPoints.Add(dHorzDynArray(iIndex), dVertDynArray(iIndex), "")
            Else
                oSamplePoints(iIndex) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, "")
            End If
        Next iIndex
        ReDim oBaseLinks(iLinksOnSurface + dExistingLinkNo)

        For iIndex = 0 To iLinksOnSurface - 1
            oLinkPointArray(0) = oSamplePoints(iIndex)
            oLinkPointArray(1) = oSamplePoints(iIndex + 1)
            oBaseLinks(iIndex) = oCorridorLinks.Add(oLinkPointArray, "")
            If bAddCodeToSampleLink Then
                oBaseLinks(iIndex).Codes.TryAdd(sCode)
            End If
        Next iIndex
        '--------------------
        Dim i As Integer = 0
        If dExistingLinkNo > 0 Then
            For i = UBound(oBaseLinks) - dExistingLinkNo To UBound(oBaseLinks)
                If (i = UBound(oBaseLinks) - dExistingLinkNo) Then
                    oLinkPointArray(0) = oSamplePoints(UBound(oSamplePoints))
                    oLinkPointArray(1) = oOtherPointsArray(i - UBound(oBaseLinks) + dExistingLinkNo)
                Else
                    oLinkPointArray(0) = oOtherPointsArray(i - UBound(oBaseLinks) + dExistingLinkNo - 1)
                    If (i = UBound(oBaseLinks)) Then
                        oLinkPointArray(1) = oSamplePoints(0)
                    Else
                        oLinkPointArray(1) = oOtherPointsArray(i - UBound(oBaseLinks) + dExistingLinkNo)
                    End If
                End If
                oBaseLinks(i) = oCorridorLinks.Add(oLinkPointArray, "")
                If (nLinkIndex >= 0) Then
                    If (i = UBound(oBaseLinks) - dExistingLinkNo + nLinkIndex) Then
                        oBaseLinks(i).Codes.TryAdd(slinkCode)
                    End If
                End If
                If (i = UBound(oBaseLinks) - dExistingLinkNo) And bEndPtOnL10 Then
                    oBaseLinks(i).Codes.TryAdd(sCode)
                End If
                If (i = UBound(oBaseLinks)) And bStartPtOnL10 Then
                    oBaseLinks(i).Codes.TryAdd(sCode)
                End If
            Next i
        Else
            oLinkPointArray(0) = oSamplePoints(UBound(oSamplePoints))
            oLinkPointArray(1) = oSamplePoints(0)
            oBaseLinks(UBound(oBaseLinks)) = oCorridorLinks.Add(oLinkPointArray, "")
        End If

        'Draw the shape
        corridorShapes.Add(oBaseLinks, sCode(0))

    End Sub

    Private Function IntersectSurface(ByVal corridorState As CorridorState, _
                                      ByVal oTargetSurfaceId As ObjectId, _
                                      ByVal oAlignmentId As ObjectId, _
                                      ByVal oTestPoint As IPoint, _
                                      ByVal dPointHorzVertArray(,) As Double, _
                                      ByVal iLimitPointIndex As Integer, _
                                      ByVal bRight As Boolean, _
                                      ByVal dSlope As Double, _
                                      ByRef bNoIntersection As Boolean, _
                                      Optional ByVal bReverse As Boolean = False, _
                                      Optional ByVal bOffset As Boolean = True, _
                                      Optional ByVal iLimitPointIndex2 As Integer = 0) As IPoint


        'Dim oTestingPoint As PointInMem
        'oTestingPoint = New PointInMem
        'oTestingPoint.Station = oRwyState.CurrentStation
        'oTestingPoint.Offset = dPointHorzVertArray(iLinkStartPtIndex, 0)
        'oTestingPoint.Elevation = dPointHorzVertArray(iLinkStartPtIndex, 1)
        bNoIntersection = True
        Dim retVal As IPoint = Nothing
        Try
            retVal = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, bRight, dSlope)
            If Not retVal Is Nothing Then
                If bOffset Then
                    If Not bReverse Then
                        If ((bRight And (retVal.Offset > dPointHorzVertArray(iLimitPointIndex, 0))) Or ((Not bRight) And (retVal.Offset < dPointHorzVertArray(iLimitPointIndex, 0)))) Then
                            'retVal = Nothing
                        Else
                            bNoIntersection = False
                        End If
                    Else
                        If ((Not bRight And (retVal.Offset < dPointHorzVertArray(iLimitPointIndex, 0))) Or ((bRight) And (retVal.Offset > dPointHorzVertArray(iLimitPointIndex, 0)))) Then
                            'retVal = Nothing
                        Else
                            bNoIntersection = False
                        End If
                    End If
                Else
                    If iLimitPointIndex2 >= 0 Then
                        If ((retVal.Elevation > dPointHorzVertArray(iLimitPointIndex, 1)) Or (retVal.Elevation < dPointHorzVertArray(iLimitPointIndex2, 1))) Then
                            'retVal = Nothing
                        Else
                            bNoIntersection = False
                        End If
                    Else
                        If retVal.Elevation > dPointHorzVertArray(iLimitPointIndex, 1) Then
                            'retVal = Nothing
                        Else
                            bNoIntersection = False
                        End If
                    End If
                End If
            Else

            End If
        Catch
        End Try
        Return retVal
    End Function

    'This Sub can be used by Base and SubBase shape trimming handling
    Private Sub HandleShapeTrimming(ByVal corridorState As CorridorState, _
                                    ByVal oOrigin As IPoint, _
                                    ByVal bRight As Boolean, _
                                    ByVal oTargetSurfaceId As ObjectId, _
                                    ByVal oAlignmentId As ObjectId, _
                                    ByVal dPointHorzVertArray(,) As Double, _
                                    ByVal upperLimitStartPtIndex As Integer, _
                                    ByVal upperLimitEndPtIndex As Integer, _
                                    ByVal lowerLimitStartPtIndex As Integer, _
                                    ByVal lowerLimitEndPtIndex As Integer, _
                                    ByVal dShoulderSlope As Double, _
                                    ByVal dDaylightSlope As Double, _
                                    ByVal sCode() As String, _
                                    ByVal oPoint2 As IPoint)
        'so the surface has intersection with base shape
        'just for test
        'If Not (oOrigin.Station > 849 And oOrigin.Station < 851) Then
        '    Exit Sub
        'End If
        Dim bIntersectWithSurface As Boolean = True
        Dim oL7IntersectionPtWithSurface As New PointInMem
        'oL7IntersectionPtWithSurface = Nothing
        Dim oL10IntersectionPtWithSurface As IPoint
        oL10IntersectionPtWithSurface = Nothing
        Dim oL9IntersectionPtWithSurface As IPoint
        oL9IntersectionPtWithSurface = Nothing
        Dim oDaylightLinkIntersectionPtWithSurface As IPoint
        oDaylightLinkIntersectionPtWithSurface = Nothing
        Dim oTestPoint As New PointInMem
        Dim oL10LastIntersectionPtWithSurface As IPoint
        oL10LastIntersectionPtWithSurface = Nothing
        Dim bNoIntersectWithL9 As Boolean = False

        'calculate once for L9 intersection point
        oTestPoint.Offset = dPointHorzVertArray(2, 0)
        oTestPoint.Elevation = dPointHorzVertArray(2, 1)
        oTestPoint.Station = oOrigin.Station
        'Try
        '    oL9IntersectionPtWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, bRight, dDaylightSlope)
        'Catch
        '    oL9IntersectionPtWithSurface = Nothing
        'End Try
        'If Not oL9IntersectionPtWithSurface Is Nothing Then
        '    If ((oL9IntersectionPtWithSurface.Elevation) < dPointHorzVertArray(lowerLimitEndPtIndex, 1)) Or (oL9IntersectionPtWithSurface.Elevation > dPointHorzVertArray(upperLimitEndPtIndex, 1)) Then
        '        bNoIntersectWithL9 = True
        '    Else
        '        bNoIntersectWithL9 = False
        '    End If
        'Else
        '    bNoIntersectWithL9 = True
        'End If
        oL9IntersectionPtWithSurface = IntersectSurface(corridorState, _
                                                        oTargetSurfaceId, _
                                                        oAlignmentId, _
                                                        oTestPoint, _
                                                        dPointHorzVertArray, _
                                                        upperLimitEndPtIndex, _
                                                        bRight, _
                                                        dDaylightSlope, _
                                                        bNoIntersectWithL9, _
                                                        False, _
                                                        False, _
                                                        lowerLimitEndPtIndex)
        If oL9IntersectionPtWithSurface Is Nothing Then
            'try to get the intersection point with  surface start from P2 upward
            oTestPoint.Offset = dPointHorzVertArray(2, 0)
            oTestPoint.Elevation = dPointHorzVertArray(2, 1)
            oTestPoint.Station = oOrigin.Station
            Try
                oDaylightLinkIntersectionPtWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, Not bRight, -dDaylightSlope)
            Catch
                oDaylightLinkIntersectionPtWithSurface = Nothing
            End Try
        End If

        Dim dStartSampleElevation As Double
        'check whether the surface intersects with L8
        Dim bNoIntersectWithL8 As Boolean = True
        Dim bNoIntersectWithL7 As Boolean = False
        Dim bNoIntersectWithL10 As Boolean = False
        Dim oLinkPointArray(1) As IPoint
        'Dim dShoulderSlope As Double
        'Dim dDaylightSlope As Double

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oPointArray(0 To SumOfPoints) As Point

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        ''keep the slope value as positive 
        'If vSide = Utilities.Left Then
        '    dShoulderSlope = (dPointHorzVertArray(upperLimitStartPtIndex, 1) - dPointHorzVertArray(upperLimitEndPtIndex, 1)) / (dPointHorzVertArray(upperLimitStartPtIndex, 0) - dPointHorzVertArray(upperLimitEndPtIndex, 0))
        '    dDaylightSlope = (dPointHorzVertArray(upperLimitEndPtIndex, 1) - dPointHorzVertArray(lowerLimitEndPtIndex, 1)) / (dPointHorzVertArray(upperLimitEndPtIndex, 0) - dPointHorzVertArray(lowerLimitEndPtIndex, 0))
        'Else
        '    dShoulderSlope = (dPointHorzVertArray(upperLimitStartPtIndex, 1) - dPointHorzVertArray(upperLimitEndPtIndex, 1)) / (dPointHorzVertArray(upperLimitEndPtIndex, 0) - dPointHorzVertArray(upperLimitStartPtIndex, 0))
        '    dDaylightSlope = (dPointHorzVertArray(upperLimitEndPtIndex, 1) - dPointHorzVertArray(lowerLimitEndPtIndex, 1)) / (dPointHorzVertArray(lowerLimitEndPtIndex, 0) - dPointHorzVertArray(upperLimitEndPtIndex, 0))
        'End If

        Dim bStartPtOnL7 As Boolean = False 'used with bIntersectWithL8 flag to indicate whether the sample start point is on L8, L7 or L10
        Dim bEndPtOnL7 As Boolean = False ' flag to indicate whether the sample end point is on L7 or L9
        Dim oStartPtOnSurface As New PointInMem  'Sample start point on surface
        Dim oEndPtOnSurface As New PointInMem    'Sample end point on surface

        oStartPtOnSurface.Offset = dPointHorzVertArray(upperLimitStartPtIndex, 0)
        Utilities.CalcElevationOnSurface(oTargetSurfaceId, oAlignmentId, corridorState.CurrentStation, oStartPtOnSurface.Offset, dStartSampleElevation)
        If (lowerLimitStartPtIndex < 0) Then
            If (dStartSampleElevation <= dPointHorzVertArray(upperLimitStartPtIndex, 1)) Then
                oStartPtOnSurface.Elevation = dStartSampleElevation
                oStartPtOnSurface.Station = oOrigin.Station
                bNoIntersectWithL8 = False
            Else
                bNoIntersectWithL8 = True
            End If
        Else
            If ((dStartSampleElevation <= dPointHorzVertArray(upperLimitStartPtIndex, 1)) And (dStartSampleElevation >= dPointHorzVertArray(lowerLimitStartPtIndex, 1))) Then
                oStartPtOnSurface.Elevation = dStartSampleElevation
                oStartPtOnSurface.Station = oOrigin.Station
                bNoIntersectWithL8 = False
            Else
                bNoIntersectWithL8 = True
            End If
        End If

        ''give the default value to oL7IntersectionPtWithSurface
        oL7IntersectionPtWithSurface.Offset = dPointHorzVertArray(upperLimitStartPtIndex, 0)
        oL7IntersectionPtWithSurface.Elevation = dPointHorzVertArray(upperLimitStartPtIndex, 1)
        oL7IntersectionPtWithSurface.Station = oOrigin.Station

        Dim bFirstRound As Boolean = True
        Dim oOtherPointsArray() As IPoint
        'oEndPtOnSurface.Offset = dPointHorzVertArray(upperLimitStartPtIndex, 0)
        'oEndPtOnSurface.Elevation = dPointHorzVertArray(upperLimitStartPtIndex, 1)
        'oEndPtOnSurface.Station = oOrigin.Station
        While (True)
            If bNoIntersectWithL8 Then
                ' in this case, we need to check the surface intersection point with L7 and L10
                'we must forward a bit to get the next intersection, otherwise, it will get itself again
                'And will trap into an endless loop
                If Not bNoIntersectWithL7 Then
                    oTestPoint.Offset = oL7IntersectionPtWithSurface.Offset
                    oTestPoint.Elevation = oL7IntersectionPtWithSurface.Elevation
                    oTestPoint.Station = oOrigin.Station
                    ForwardABit(bRight, _
                                oTestPoint.Offset, _
                                oTestPoint.Elevation, _
                                dShoulderSlope, _
                                dPointHorzVertArray, _
                                upperLimitStartPtIndex)
                    'Try
                    '    oL7IntersectionPtWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, Not (vSide = Utilities.Left), dShoulderSlope)
                    'Catch
                    '    oL7IntersectionPtWithSurface = Nothing
                    'End Try
                    'If Not oL7IntersectionPtWithSurface Is Nothing Then
                    '    If (((Not vSide = Utilities.Left) And (oL7IntersectionPtWithSurface.Offset > dPointHorzVertArray(upperLimitEndPtIndex, 0))) Or ((vSide = Utilities.Left) And (oL7IntersectionPtWithSurface.Offset < dPointHorzVertArray(upperLimitEndPtIndex, 0)))) Then
                    '        bNoIntersectWithL7 = True
                    '    Else
                    '        bNoIntersectWithL7 = False
                    '    End If
                    'Else
                    '    bNoIntersectWithL7 = True
                    'End If
                    oL7IntersectionPtWithSurface = IntersectSurface(corridorState, _
                                     oTargetSurfaceId, _
                                     oAlignmentId, _
                                     oTestPoint, _
                                     dPointHorzVertArray, _
                                     upperLimitEndPtIndex, _
                                     bRight, _
                                     dShoulderSlope, _
                                     bNoIntersectWithL7)
                End If
                If bFirstRound Then
                    'only the first round,we need check L10 intersection with surface to determine whether it is the start point
                    If (lowerLimitStartPtIndex >= 0) Then
                        oTestPoint.Offset = dPointHorzVertArray(lowerLimitStartPtIndex, 0)
                        oTestPoint.Elevation = dPointHorzVertArray(lowerLimitStartPtIndex, 1)
                        oTestPoint.Station = oOrigin.Station
                        'Try
                        '    oL10IntersectionPtWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, Not (vSide = Utilities.Left), dShoulderSlope)
                        'Catch
                        '    oL10IntersectionPtWithSurface = Nothing
                        'End Try
                        'If Not oL10IntersectionPtWithSurface Is Nothing Then
                        '    If (((Not vSide = Utilities.Left) And (oL10IntersectionPtWithSurface.Offset > dPointHorzVertArray(lowerLimitEndPtIndex, 0))) Or ((vSide = Utilities.Left) And (oL10IntersectionPtWithSurface.Offset < dPointHorzVertArray(lowerLimitEndPtIndex, 0)))) Then
                        '        bNoIntersectWithL10 = True
                        '    Else
                        '        bNoIntersectWithL10 = False
                        '    End If
                        'Else
                        '    bNoIntersectWithL10 = True
                        'End If
                        oL10IntersectionPtWithSurface = IntersectSurface(corridorState, _
                                         oTargetSurfaceId, _
                                         oAlignmentId, _
                                         oTestPoint, _
                                         dPointHorzVertArray, _
                                         lowerLimitEndPtIndex, _
                                         bRight, _
                                         dShoulderSlope, _
                                         bNoIntersectWithL10)
                    Else
                        'for subbase case, there is no lower limit link
                        oL10IntersectionPtWithSurface = Nothing
                        bNoIntersectWithL10 = True

                    End If


                    If bNoIntersectWithL7 And bNoIntersectWithL10 Then
                        'Error
                        Exit Sub
                    End If

                    If bNoIntersectWithL7 Then
                        oStartPtOnSurface.Offset = oL10IntersectionPtWithSurface.Offset
                        oStartPtOnSurface.Elevation = oL10IntersectionPtWithSurface.Elevation
                        oStartPtOnSurface.Station = oOrigin.Station
                        bStartPtOnL7 = False
                    ElseIf bNoIntersectWithL10 Then
                        oStartPtOnSurface.Offset = oL7IntersectionPtWithSurface.Offset
                        oStartPtOnSurface.Elevation = oL7IntersectionPtWithSurface.Elevation
                        oStartPtOnSurface.Station = oOrigin.Station
                        bStartPtOnL7 = True
                    Else
                        If (((bRight) And (oL10IntersectionPtWithSurface.Offset > oL7IntersectionPtWithSurface.Offset)) Or ((Not bRight) And (oL10IntersectionPtWithSurface.Offset < oL7IntersectionPtWithSurface.Offset))) Then
                            oStartPtOnSurface.Offset = oL7IntersectionPtWithSurface.Offset
                            oStartPtOnSurface.Elevation = oL7IntersectionPtWithSurface.Elevation
                            oStartPtOnSurface.Station = oOrigin.Station
                            bStartPtOnL7 = True
                        Else
                            oStartPtOnSurface.Offset = oL10IntersectionPtWithSurface.Offset
                            oStartPtOnSurface.Elevation = oL10IntersectionPtWithSurface.Elevation
                            oStartPtOnSurface.Station = oOrigin.Station
                            bStartPtOnL7 = False
                        End If
                    End If
                Else
                    oStartPtOnSurface.Offset = oEndPtOnSurface.Offset
                    oStartPtOnSurface.Elevation = oEndPtOnSurface.Elevation
                    oStartPtOnSurface.Station = oOrigin.Station
                    bStartPtOnL7 = True
                End If
            End If

            'get the next intersection with L7 and L9
            If bFirstRound And (bStartPtOnL7 Or Not bNoIntersectWithL8) Then 'only in this case, we need to get the next intersection with L7
                If Not bNoIntersectWithL7 Then
                    'get the value of last round

                    oTestPoint.Offset = oL7IntersectionPtWithSurface.Offset
                    oTestPoint.Elevation = oL7IntersectionPtWithSurface.Elevation
                    oTestPoint.Station = oOrigin.Station
                    ForwardABit(bRight, _
                                oTestPoint.Offset, _
                                oTestPoint.Elevation, _
                                dShoulderSlope, _
                                dPointHorzVertArray, _
                                upperLimitStartPtIndex)
                    'Try
                    '    oL7IntersectionPtWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, Not (vSide = Utilities.Left), dShoulderSlope)
                    'Catch
                    '    oL7IntersectionPtWithSurface = Nothing
                    'End Try
                    'If Not oL7IntersectionPtWithSurface Is Nothing Then
                    '    If (((Not vSide = Utilities.Left) And (oL7IntersectionPtWithSurface.Offset > dPointHorzVertArray(upperLimitEndPtIndex, 0))) Or ((vSide = Utilities.Left) And (oL7IntersectionPtWithSurface.Offset < dPointHorzVertArray(upperLimitEndPtIndex, 0)))) Then
                    '        bNoIntersectWithL7 = True
                    '    Else
                    '        bNoIntersectWithL7 = False
                    '    End If
                    'Else
                    '    bNoIntersectWithL7 = True
                    'End If
                    oL7IntersectionPtWithSurface = IntersectSurface(corridorState, _
                                     oTargetSurfaceId, _
                                     oAlignmentId, _
                                     oTestPoint, _
                                     dPointHorzVertArray, _
                                     upperLimitEndPtIndex, _
                                     bRight, _
                                     dShoulderSlope, _
                                     bNoIntersectWithL7)
                End If
            End If


            If bNoIntersectWithL7 And bNoIntersectWithL9 Then
                'do nothing
            ElseIf bNoIntersectWithL7 Then
                oEndPtOnSurface.Offset = oL9IntersectionPtWithSurface.Offset
                oEndPtOnSurface.Elevation = oL9IntersectionPtWithSurface.Elevation
                oEndPtOnSurface.Station = oOrigin.Station
                bEndPtOnL7 = False
            ElseIf bNoIntersectWithL9 Then
                oEndPtOnSurface.Offset = oL7IntersectionPtWithSurface.Offset
                oEndPtOnSurface.Elevation = oL7IntersectionPtWithSurface.Elevation
                oEndPtOnSurface.Station = oOrigin.Station
                bEndPtOnL7 = True
            Else
                oEndPtOnSurface.Offset = oL7IntersectionPtWithSurface.Offset
                oEndPtOnSurface.Elevation = oL7IntersectionPtWithSurface.Elevation
                oEndPtOnSurface.Station = oOrigin.Station
                bEndPtOnL7 = True
            End If

            If Not bNoIntersectWithL8 Then
                'startpoint is on L8
                'only first round will occure this case
                If bEndPtOnL7 Then
                    'endpoint is on L7
                    'draw the shape
                    If (lowerLimitStartPtIndex >= 0) Then
                        'for base case
                        ReDim oOtherPointsArray(0)
                        oOtherPointsArray(0) = corridorPoints.Add(dPointHorzVertArray(upperLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                        DrawShape(corridorState, _
                                  oOrigin, bRight, _
                                  oTargetSurfaceId, _
                                  oAlignmentId, _
                                  oStartPtOnSurface, _
                                  oEndPtOnSurface, _
                                  dPointHorzVertArray, _
                                  lowerLimitStartPtIndex, _
                                  lowerLimitEndPtIndex, _
                                  oOtherPointsArray, _
                                  dShoulderSlope, _
                                  sCode, _
                                  -1, _
                                  "", _
                                  False, _
                                  False, _
                                  False, _
                                  True)
                        bStartPtOnL7 = False
                        bEndPtOnL7 = False
                    Else
                        'for subbase case
                        ReDim oOtherPointsArray(0)
                        oOtherPointsArray(0) = corridorPoints.Add(dPointHorzVertArray(upperLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                        DrawShape(corridorState, _
                                  oOrigin, _
                                  oTargetSurfaceId, _
                                  oAlignmentId, _
                                  oStartPtOnSurface, _
                                  oEndPtOnSurface, _
                                  oOtherPointsArray, _
                                  sCode)
                    End If
                ElseIf Not bNoIntersectWithL9 Then
                    'endpoint is on L9
                    ReDim oOtherPointsArray(1)
                    oOtherPointsArray(0) = corridorPoints.Add(dPointHorzVertArray(upperLimitEndPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitEndPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                    oOtherPointsArray(1) = corridorPoints.Add(dPointHorzVertArray(upperLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                    If (lowerLimitStartPtIndex >= 0) Then
                        'for base case
                        DrawShape(corridorState, _
                                  oOrigin, _
                                  bRight, _
                                  oTargetSurfaceId, _
                                  oAlignmentId, _
                                  oStartPtOnSurface, _
                                  oEndPtOnSurface, _
                                  dPointHorzVertArray, _
                                  lowerLimitStartPtIndex, _
                                  lowerLimitEndPtIndex, _
                                  oOtherPointsArray, _
                                  dShoulderSlope, _
                                  sCode, _
                                  0, _
                                  Codes.Pave2.Code, _
                                  False, _
                                  False, _
                                  False, _
                                  False)
                    Else
                        'for subbase case
                        DrawShape(corridorState, _
                                  oOrigin, _
                                  oTargetSurfaceId, _
                                  oAlignmentId, _
                                  oStartPtOnSurface, _
                                  oEndPtOnSurface, _
                                  oOtherPointsArray, _
                                  sCode, _
                                  0, _
                                  Codes.Base.Code)
                        ', _
                        'True, _
                        'True, _
                        'False)
                    End If

                    ' Add L14 according to the new spec.
                    If (lowerLimitStartPtIndex < 0) Then
                        oPointArray(10) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.DaylightSub.Code)
                        'only for base case
                        Dim oTempLink As Link
                        oLinkPointArray(0) = oPoint2
                        oLinkPointArray(1) = oPointArray(10)
                        'L14
                        oTempLink = oCorridorLinks.Add(oLinkPointArray, "")
                        If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
                        Else
                            oTempLink.Codes.TryAdd(Codes.Top.Code)
                        End If
                    Else
                        oPointArray(8) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.EPSBase.Code)
                        oPointArray(10) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.DaylightSub.Code)
                    End If
                    Exit While
                Else
                    'there is no endpoint found
                    'try to find the last intersection with L10, because in this case, the L10 must intersect with surface, otherwise, error and exit
                    'case 9
                    'try to find the last intersection point between L10 and surface
                    oTestPoint.Offset = dPointHorzVertArray(lowerLimitEndPtIndex, 0)
                    oTestPoint.Elevation = dPointHorzVertArray(lowerLimitEndPtIndex, 1)
                    oTestPoint.Station = oOrigin.Station
                    Try
                        oL10LastIntersectionPtWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, Not bRight, dShoulderSlope)
                    Catch
                        oL10LastIntersectionPtWithSurface = Nothing
                    End Try
                    If Not oL10LastIntersectionPtWithSurface Is Nothing Then
                        If (((bRight) And (oL10LastIntersectionPtWithSurface.Offset <= oStartPtOnSurface.Offset)) Or ((Not bRight) And (oL10LastIntersectionPtWithSurface.Offset >= oStartPtOnSurface.Offset))) Then
                            'Error and exit
                            Exit Sub
                        End If
                    Else
                        'Error and exit
                        Exit Sub
                    End If
                    ReDim oOtherPointsArray(2)
                    oOtherPointsArray(0) = corridorPoints.Add(dPointHorzVertArray(lowerLimitEndPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(lowerLimitEndPtIndex, 1) - dPointHorzVertArray(1, 1), Codes.EPSBase.Code)
                    oOtherPointsArray(1) = corridorPoints.Add(dPointHorzVertArray(upperLimitEndPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitEndPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                    oOtherPointsArray(2) = corridorPoints.Add(dPointHorzVertArray(upperLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                    DrawShape(corridorState, _
                              oOrigin, _
                              oTargetSurfaceId, _
                              oAlignmentId, _
                              oStartPtOnSurface, _
                              oL10LastIntersectionPtWithSurface, _
                              oOtherPointsArray, _
                              sCode, _
                              1, _
                              Codes.Pave2.Code, _
                              True, _
                              True)
                    Exit While
                End If
            Else
                'startpoint is on L7 or L10 
                If bStartPtOnL7 Then
                    'startpoint is on L7
                    If bEndPtOnL7 Then
                        'endpoint is on L7
                        If IsLinkAboveSurface(corridorState, oTargetSurfaceId, oAlignmentId, oStartPtOnSurface, oEndPtOnSurface) Then
                            If (lowerLimitStartPtIndex >= 0) Then
                                'for base case
                                DrawShape(corridorState, _
                                          oOrigin, bRight, _
                                          oTargetSurfaceId, _
                                          oAlignmentId, _
                                          oStartPtOnSurface, _
                                          oEndPtOnSurface, _
                                          dPointHorzVertArray, _
                                          lowerLimitStartPtIndex, _
                                          lowerLimitEndPtIndex, _
                                          Nothing, _
                                          dShoulderSlope, _
                                          sCode, _
                                          -1, _
                                          "", _
                                          False, _
                                          False, _
                                          True, _
                                          True)
                            Else
                                'for subbase case
                                DrawShape(corridorState, _
                                          oOrigin, _
                                          oTargetSurfaceId, _
                                          oAlignmentId, _
                                          oStartPtOnSurface, _
                                          oEndPtOnSurface, _
                                          Nothing, _
                                          sCode)
                            End If
                            'DrawShape(corridorState, _
                            '          oOrigin, _
                            '          oTargetSurfaceId, _
                            '          oAlignmentId, _
                            '          oStartPtOnSurface, _
                            '          oEndPtOnSurface, _
                            '          Nothing, _
                            '          sCode)
                        Else
                            'we should add code to this link
                            'oLinkPointArray(0) = corridorPoints.Add(oStartPtOnSurface.Offset - oOrigin.Offset, oStartPtOnSurface.Elevation - oOrigin.Elevation, "")
                            'oLinkPointArray(1) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, "")
                            'oCorridorLinks.Add(oLinkPointArray, sCode)
                        End If
                        bStartPtOnL7 = False
                        bEndPtOnL7 = False
                    ElseIf Not bNoIntersectWithL9 Then
                        'endpoint is on L9
                        ReDim oOtherPointsArray(0)
                        oOtherPointsArray(0) = corridorPoints.Add(dPointHorzVertArray(upperLimitEndPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitEndPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                        If (lowerLimitStartPtIndex >= 0) Then

                            DrawShape(corridorState, _
                                      oOrigin, _
                                      bRight, _
                                      oTargetSurfaceId, _
                                      oAlignmentId, _
                                      oStartPtOnSurface, _
                                      oEndPtOnSurface, _
                                      dPointHorzVertArray, _
                                      lowerLimitStartPtIndex, _
                                      lowerLimitEndPtIndex, _
                                      oOtherPointsArray, _
                                      dShoulderSlope, _
                                      sCode, _
                                      0, _
                                      Codes.Pave2.Code, _
                                      False, _
                                      False, _
                                      True, _
                                      False)
                        Else
                            DrawShape(corridorState, _
                                      oOrigin, _
                                      oTargetSurfaceId, _
                                      oAlignmentId, _
                                      oStartPtOnSurface, _
                                      oEndPtOnSurface, _
                                      oOtherPointsArray, _
                                      sCode, _
                                      0, _
                                      Codes.Base.Code)
                            ', _
                            '                                      True, _
                            '                                      True, _
                            '                                      False)
                        End If
                        'dPointHorzVertArray(8, 0) = oEndPtOnSurface.Offset
                        'dPointHorzVertArray(8, 1) = oEndPtOnSurface.Elevation
                        'dPointHorzVertArray(10, 0) = dPointHorzVertArray(8, 0)
                        'dPointHorzVertArray(10, 1) = dPointHorzVertArray(8, 1)
                        'If (lowerLimitEndPtIndex >= 0) Then
                        '    oPointArray(8) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.EPSBase.Code)
                        'Else
                        '    oPointArray(10) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.DaylightSub.Code)
                        'End If
                        ' Add L14 according to the new spec.
                        If (lowerLimitStartPtIndex < 0) Then
                            oPointArray(10) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.DaylightSub.Code)
                            'only for base case
                            Dim oTempLink As Link
                            oLinkPointArray(0) = oPoint2
                            oLinkPointArray(1) = oPointArray(10)
                            'L14
                            oTempLink = oCorridorLinks.Add(oLinkPointArray, "")
                            If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
                            Else
                                oTempLink.Codes.TryAdd(Codes.Top.Code)
                            End If
                        Else
                            oPointArray(8) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.EPSBase.Code)
                            oPointArray(10) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.DaylightSub.Code)
                        End If

                        'oPointArray(10) = corridorPoints.Add(dPointHorzVertArray(10, 0), dPointHorzVertArray(10, 1), Codes.DaylightSub.Code)
                        '' Add L14 according to the new spec.
                        'Dim oTempLink As Link
                        'oLinkPointArray(0) = oPoint2
                        'oLinkPointArray(1) = oPointArray(10)
                        ''L14
                        'oTempLink = oCorridorLinks.Add(oLinkPointArray, "")
                        'If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
                        'Else
                        '    oTempLink.Codes.TryAdd(Codes.Top.Code)
                        'End If
                        Exit While
                    Else
                        'there is no endpoint found
                        'try to determine whether the last link is upward or downward
                        'try to get the last intersection point with L10
                        If (lowerLimitStartPtIndex >= 0) Then
                            'for base case
                            Dim tempPointHorzVertArray(0, 1) As Double
                            Dim bL10NoIntersection As Boolean
                            '    'case 11
                            '    'try to find the nearest intersection between L10 and surface, because in this case, the L10 must intersect with surface, otherwise, error and exit
                            '    'make a perpendicular from the startpoint to the L10, get the intersection point, then get the last intersection point between L10 and surface,
                            '    'the point offset should not exceed (oStartPtOnSurface.Offset - oOrigin.Offset)
                            tempPointHorzVertArray(0, 0) = oStartPtOnSurface.Offset
                            If bRight Then
                                'dShoulderSlope = (oLinkStartPoint.Elevation - oLinkEndPoint.Elevation) / (oLinkEndPoint.Offset - oLinkStartPoint.Offset)
                                tempPointHorzVertArray(0, 1) = dPointHorzVertArray(lowerLimitStartPtIndex, 1) + (tempPointHorzVertArray(0, 0) - dPointHorzVertArray(lowerLimitStartPtIndex, 0)) * dShoulderSlope
                            Else
                                'dShoulderSlope = (oLinkStartPoint.Elevation - oLinkEndPoint.Elevation) / (oLinkStartPoint.Offset - oLinkEndPoint.Offset)
                                tempPointHorzVertArray(0, 1) = dPointHorzVertArray(lowerLimitStartPtIndex, 1) - (tempPointHorzVertArray(0, 0) - dPointHorzVertArray(lowerLimitStartPtIndex, 0)) * dShoulderSlope
                            End If
                            oTestPoint.Offset = dPointHorzVertArray(lowerLimitEndPtIndex, 0)
                            oTestPoint.Elevation = dPointHorzVertArray(lowerLimitEndPtIndex, 1)
                            oTestPoint.Station = oOrigin.Station

                            oL10LastIntersectionPtWithSurface = IntersectSurface(corridorState, _
                                                                                 oTargetSurfaceId, _
                                                                                 oAlignmentId, _
                                                                                 oTestPoint, _
                                                                                 tempPointHorzVertArray, _
                                                                                 0, _
                                                                                 Not bRight, _
                                                                                 -dShoulderSlope, _
                                                                                 bL10NoIntersection, _
                                                                                 True)
                            If Not bL10NoIntersection Then
                                ReDim oOtherPointsArray(1)
                                oOtherPointsArray(0) = corridorPoints.Add(dPointHorzVertArray(lowerLimitEndPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(lowerLimitEndPtIndex, 1) - dPointHorzVertArray(1, 1), Codes.EPSBase.Code)
                                oOtherPointsArray(1) = corridorPoints.Add(dPointHorzVertArray(upperLimitEndPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitEndPtIndex, 1) - dPointHorzVertArray(1, 1), "") 'P7
                                DrawShape(corridorState, _
                                          oOrigin, _
                                          bRight, _
                                          oTargetSurfaceId, _
                                          oAlignmentId, _
                                          oStartPtOnSurface, _
                                          oL10LastIntersectionPtWithSurface, _
                                          dPointHorzVertArray, _
                                          lowerLimitStartPtIndex, _
                                          lowerLimitEndPtIndex, _
                                          oOtherPointsArray, _
                                          dShoulderSlope, _
                                          sCode, _
                                          1, _
                                          Codes.Pave2.Code, _
                                          False, _
                                          True, _
                                          True, _
                                          False)
                            Else
                                'case 10, draw nothing
                                'but in this case ,we should add codes to P8 and P10 and add link L14
                                'The last intersection point between L10 and surface is considered as P8, if no intersection found, then
                                ' the startpt on L10 is considered as P8
                                oTestPoint.Offset = dPointHorzVertArray(lowerLimitEndPtIndex, 0)
                                oTestPoint.Elevation = dPointHorzVertArray(lowerLimitEndPtIndex, 1)
                                oTestPoint.Station = oOrigin.Station
                                oL10LastIntersectionPtWithSurface = IntersectSurface(corridorState, _
                                                                                     oTargetSurfaceId, _
                                                                                     oAlignmentId, _
                                                                                     oTestPoint, _
                                                                                     dPointHorzVertArray, _
                                                                                     lowerLimitStartPtIndex, _
                                                                                     Not bRight, _
                                                                                     -dShoulderSlope, _
                                                                                     bL10NoIntersection, _
                                                                                     True)
                                If Not bL10NoIntersection Then
                                    dPointHorzVertArray(8, 0) = oL10LastIntersectionPtWithSurface.Offset
                                    dPointHorzVertArray(8, 1) = oL10LastIntersectionPtWithSurface.Elevation
                                Else
                                    dPointHorzVertArray(8, 0) = oStartPtOnSurface.Offset - oOrigin.Offset
                                    dPointHorzVertArray(8, 1) = oStartPtOnSurface.Elevation - oOrigin.Elevation
                                End If
                                dPointHorzVertArray(10, 0) = dPointHorzVertArray(8, 0)
                                dPointHorzVertArray(10, 1) = dPointHorzVertArray(8, 1)
                                oPointArray(8) = corridorPoints.Add(dPointHorzVertArray(8, 0) - oOrigin.Offset, dPointHorzVertArray(8, 1) - oOrigin.Elevation, Codes.EPSBase.Code)
                                oPointArray(10) = corridorPoints.Add(dPointHorzVertArray(10, 0) - oOrigin.Offset, dPointHorzVertArray(10, 1) - oOrigin.Elevation, Codes.DaylightSub.Code)
                                '' Add L14 according to the new spec.
                                'Dim oTempLink As Link
                                'oLinkPointArray(0) = oPoint2
                                'oLinkPointArray(1) = oPointArray(10)
                                ''L14
                                'oTempLink = oCorridorLinks.Add(oLinkPointArray, "")
                                'If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
                                'Else
                                '    oTempLink.Codes.TryAdd(Codes.Top.Code)
                                'End If
                            End If
                        Else
                            'for subbase case
                            'in this case, draw nothing
                        End If
                        Exit While
                    End If
                Else
                    'startpoint is on L10
                    'for subbase, the startpoint couldn't be on L10
                    If bEndPtOnL7 Then
                        'endpoint is on L7
                        ReDim oOtherPointsArray(1)
                        oOtherPointsArray(0) = corridorPoints.Add(dPointHorzVertArray(upperLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                        oOtherPointsArray(1) = corridorPoints.Add(dPointHorzVertArray(lowerLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(lowerLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "") 'P7
                        DrawShape(corridorState, _
                                  oOrigin, _
                                  bRight, _
                                  oTargetSurfaceId, _
                                  oAlignmentId, _
                                  oStartPtOnSurface, _
                                  oEndPtOnSurface, _
                                  dPointHorzVertArray, _
                                  lowerLimitStartPtIndex, _
                                  lowerLimitEndPtIndex, _
                                  oOtherPointsArray, _
                                  dShoulderSlope, _
                                  sCode, _
                                  -1, _
                                  "", _
                                  True, _
                                  False, _
                                  False, _
                                  True)
                        bStartPtOnL7 = False
                        bEndPtOnL7 = False
                    ElseIf Not bNoIntersectWithL9 Then
                        'endpoint is on L9
                        'ReDim oOtherLinkArray(4)
                        Dim oTempPointArray(2) As IPoint

                        oTempPointArray(0) = corridorPoints.Add(dPointHorzVertArray(upperLimitEndPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitEndPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                        oTempPointArray(1) = corridorPoints.Add(dPointHorzVertArray(upperLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                        oTempPointArray(2) = corridorPoints.Add(dPointHorzVertArray(lowerLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(lowerLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "")

                        DrawShape(corridorState, _
                                  oOrigin, _
                                  bRight, _
                                  oTargetSurfaceId, _
                                  oAlignmentId, _
                                  oStartPtOnSurface, _
                                  oEndPtOnSurface, _
                                  dPointHorzVertArray, _
                                  lowerLimitStartPtIndex, _
                                  lowerLimitEndPtIndex, _
                                  oTempPointArray, _
                                  dShoulderSlope, _
                                  sCode, _
                                  0, _
                                  Codes.Pave2.Code, _
                                  True, _
                                  False, _
                                  False, _
                                  False)
                        'dPointHorzVertArray(8, 0) = oEndPtOnSurface.Offset - oOrigin.Offset
                        'dPointHorzVertArray(8, 1) = oEndPtOnSurface.Elevation - oOrigin.Elevation
                        'dPointHorzVertArray(10, 0) = dPointHorzVertArray(8, 0)
                        'dPointHorzVertArray(10, 1) = dPointHorzVertArray(8, 1)

                        ' Add L14 according to the new spec.
                        If (lowerLimitStartPtIndex < 0) Then
                            oPointArray(10) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.DaylightSub.Code)
                            'only for subbase case
                            Dim oTempLink As Link
                            oLinkPointArray(0) = oPoint2
                            oLinkPointArray(1) = oPointArray(10)
                            'L14
                            oTempLink = oCorridorLinks.Add(oLinkPointArray, "")
                            If oLinkPointArray(0).Offset = oLinkPointArray(1).Offset And oLinkPointArray(0).Elevation = oLinkPointArray(1).Elevation Then
                            Else
                                oTempLink.Codes.TryAdd(Codes.Top.Code)
                            End If
                        Else
                            oPointArray(8) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.EPSBase.Code)
                            oPointArray(10) = corridorPoints.Add(oEndPtOnSurface.Offset - oOrigin.Offset, oEndPtOnSurface.Elevation - oOrigin.Elevation, Codes.DaylightSub.Code)
                        End If
                        Exit While
                    Else
                        'there is no endpoint found on L7 and L9
                        'case 12
                        'try to find the last intersection point between L10 and surface
                        oTestPoint.Offset = dPointHorzVertArray(lowerLimitEndPtIndex, 0)
                        oTestPoint.Elevation = dPointHorzVertArray(lowerLimitEndPtIndex, 1)
                        oTestPoint.Station = oOrigin.Station
                        Try
                            oL10LastIntersectionPtWithSurface = corridorState.IntersectSurface(oTargetSurfaceId, oAlignmentId, oTestPoint, Not bRight, -dShoulderSlope)
                        Catch
                            oL10LastIntersectionPtWithSurface = Nothing
                        End Try
                        If Not oL10LastIntersectionPtWithSurface Is Nothing Then
                            If (((bRight) And (oL10LastIntersectionPtWithSurface.Offset <= oStartPtOnSurface.Offset)) Or ((Not bRight) And (oL10LastIntersectionPtWithSurface.Offset >= oStartPtOnSurface.Offset))) Then
                                'Error and exit
                                Exit Sub
                            End If
                        Else
                            'Error and exit
                            Exit Sub
                        End If
                        ReDim oOtherPointsArray(3)
                        oOtherPointsArray(0) = corridorPoints.Add(dPointHorzVertArray(lowerLimitEndPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(lowerLimitEndPtIndex, 1) - dPointHorzVertArray(1, 1), Codes.EPSBase.Code)
                        oOtherPointsArray(1) = corridorPoints.Add(dPointHorzVertArray(upperLimitEndPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitEndPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                        oOtherPointsArray(2) = corridorPoints.Add(dPointHorzVertArray(upperLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(upperLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                        oOtherPointsArray(3) = corridorPoints.Add(dPointHorzVertArray(lowerLimitStartPtIndex, 0) - dPointHorzVertArray(1, 0), dPointHorzVertArray(lowerLimitStartPtIndex, 1) - dPointHorzVertArray(1, 1), "")
                        DrawShape(corridorState, _
                                  oOrigin, _
                                  bRight, _
                                  oTargetSurfaceId, _
                                  oAlignmentId, _
                                  oStartPtOnSurface, _
                                  oL10LastIntersectionPtWithSurface, _
                                  dPointHorzVertArray, _
                                  lowerLimitStartPtIndex, _
                                  lowerLimitEndPtIndex, _
                                  oOtherPointsArray, _
                                  dShoulderSlope, _
                                  sCode, _
                                  1, _
                                  Codes.Pave2.Code, _
                                  True, _
                                  True, _
                                  False, _
                                  False)
                        Exit While
                    End If
                End If
            End If
            'only the first round, we need to check it
            bNoIntersectWithL8 = True
            bFirstRound = False
        End While

    End Sub

    Private Sub ForwardABit(ByVal bRight As Boolean, _
                            ByRef dOffset As Double, _
                            ByRef dElevation As Double, _
                            ByVal dSlope As Double, _
                            ByVal dPointHorzVertArray(,) As Double, _
                            ByVal iStartPointIndex As Integer)
        If bRight Then
            dOffset = dOffset + 0.01
            dElevation = dPointHorzVertArray(iStartPointIndex, 1) + (dOffset - dPointHorzVertArray(iStartPointIndex, 0)) * dSlope
        Else
            dOffset = dOffset - 0.01
            dElevation = dPointHorzVertArray(iStartPointIndex, 1) - (dOffset - dPointHorzVertArray(iStartPointIndex, 0)) * dSlope
        End If
    End Sub

    Private Function FuzzyLargerThan(ByVal bRight As Boolean, _
                                    ByVal oPoint1 As IPoint, _
                                    ByVal oPoint2 As IPoint, _
                                    Optional ByVal bOffset As Boolean = True) As Boolean
        Dim bRet As Boolean = False
        Dim dCriticalVal As Double = 0.01
        If bOffset Then
            If ((Abs(oPoint1.Offset - oPoint2.Offset) > dCriticalVal) And (bRight And (oPoint1.Offset > oPoint2.Offset)) Or Not bRight And oPoint1.Offset < oPoint2.Offset) Then
                bRet = True
            End If
        Else
            If ((Abs(oPoint1.Elevation - oPoint2.Elevation) > dCriticalVal) And (oPoint1.Elevation > oPoint2.Elevation)) Then
                bRet = True
            End If
        End If
        Return bRet

    End Function

    Private Function IsPointOnLink(ByVal oTestPoint As IPoint, _
                                   ByVal dPointHorzVertArray(,) As Double, _
                                   ByVal iLinkStartPtIndex As Double, _
                                   ByVal iLinkEndPtIndex As Double) As Boolean
        Dim bRet As Boolean = False
        If (oTestPoint.Offset < dPointHorzVertArray(iLinkStartPtIndex, 0) Or oTestPoint.Offset > dPointHorzVertArray(iLinkEndPtIndex, 0)) Then
        Else
            'calc the slope
            If Abs((oTestPoint.Elevation - dPointHorzVertArray(iLinkStartPtIndex, 1)) / (oTestPoint.Offset - dPointHorzVertArray(iLinkStartPtIndex, 0)) - (dPointHorzVertArray(iLinkEndPtIndex, 1) - dPointHorzVertArray(iLinkStartPtIndex, 1)) / (oTestPoint.Offset - dPointHorzVertArray(iLinkEndPtIndex, 0))) > 0.01 Then
            Else
                bRet = True
            End If
        End If
        Return bRet
    End Function

End Class

