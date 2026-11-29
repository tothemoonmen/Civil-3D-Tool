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




Public Class OverlayParabolic
    Inherits SATemplate

    '          Name: OverlayParabolic
    '
    '   Description:
    '
    '
    ' Logical Names: Name              Type     Optional   Default value    Description
    '                --------------------------------------------------------------
    '
    '
    '    Parameters: Name              Type     Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                <LeftFlangeOffset DataType="Double" TypeInfo="16" DisplayName="Left Flange Offset" Description="Distance between attachment point to left edge of pavement. This value is used only if no alignment or marked point is associated to left edge.">-24.0</LeftFlangeOffset>
    '                <RightFlangeOffset DataType="Double" TypeInfo="16" DisplayName="Right Flange Offset" Description="Distance between attachment point to right edge of pavement. This value is used only if no alignment or marked point is associated to right edge.">24.0</RightFlangeOffset>
    '                <LeftFlangeMarkedPoint DataType="String" DisplayName="Left Flange - Marked Point" Description="To provide existing left edge of pavement offset and elevation to start the subassembly (OPTIONAL)">none</LeftFlangeMarkedPoint>
    '                <RightFlangeMarkedPoint DataType="String" DisplayName="Right Flange - Marked Point" Description="To provide existing right edge of pavement offset and elevation to start the subassembly (OPTIONAL)">none</RightFlangeMarkedPoint>
    '                <CrownHeight DataType="Double" TypeInfo="16" DisplayName="Crown Height" Description="Height from the center point of the string line to the crown point">0.3333</CrownHeight>
    '                <MinSlope DataType="Double" TypeInfo="25" DisplayName="Min %Slope" Description="Minimum % slope allowed for the outside lanes, in the outward direction from the attachment point. The slope is a numeric value">-1</MinSlope>
    '                <MaxSlope DataType="Double" TypeInfo="25" DisplayName="Max %Slope" Description="Maximum % slope allowed for the outside lanes, in the outward direction from the attachment point.  The slope is a numeric value">-4</MaxSlope>
    '                <OverlayDepth DataType="Double" TypeInfo="16" DisplayName="Overlay Depth" Description="Depth of overlay below the finish grade.">0.083</OverlayDepth>
    '                <NumberOfIncrements DataType="Long" TypeInfo="0" DisplayName="No. Increments" Description="Number of straight line increments simulating the parabolic shape.">8</NumberOfIncrements>

    Private Const LeftFlangeOffsetDefault = -24.0#
    Private Const RightFlangeOffsetDefault = 24.0#
    Private Const LeftFlangeMarkedPointDefault = "none"
    Private Const RightFlangeMarkedPointDefault = "none"
    Private Const CrownHeightDefault = 0.3333
    Private Const MinSlopeDefault = -0.01
    Private Const MaxSlopeDefault = -0.04
    Private Const OverlayDepthDefault = 0.083
    Private Const NumberOfIncrementsDefault = 8

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)

        '########################################
        'On Error GoTo ErrorHandler

        ' Get the corridor stateobject
        'Dim oRwyState As AeccCorridorState
        'oRwyState = GetCorridorState()

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Left Flange Alignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5690"

        oParamLong = oParamsLong.Add("Right Flange Alignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5691"

        oParamLong = oParamsLong.Add("Left Flange Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "5692"

        oParamLong = oParamsLong.Add("Right Flange Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "5693"

        oParamLong = oParamsLong.Add("EGTopSurf", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "5694"


        'Exit Sub

        'ErrorHandler:
        'RecordError(Err.Number, Err.Description, Err.Source)

    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler ''

        ' Get the corridor stateobject
        'Dim oRwyState As AeccCorridorState
        'oRwyState = GetCorridorState()

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsDouble.Add("LeftFlangeOffset", LeftFlangeOffsetDefault)
        oParamsDouble.Add("RightFlangeOffset", RightFlangeOffsetDefault)
        oParamsString.Add("LeftFlangeMarkedPoint", LeftFlangeMarkedPointDefault)
        oParamsString.Add("RightFlangeMarkedPoint", RightFlangeMarkedPointDefault)
        oParamsDouble.Add("CrownHeight", CrownHeightDefault)
        oParamsDouble.Add("MinSlope", MinSlopeDefault)
        oParamsDouble.Add("MaxSlope", MaxSlopeDefault)
        oParamsDouble.Add("OverlayDepth", OverlayDepthDefault)
        oParamsLong.Add("NumberOfIncrements", NumberOfIncrementsDefault)

        'Exit Sub

        'ErrorHandler:
        '        RecordError(Err.Number, Err.Description, Err.Source)
    End Sub

    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        ' Get the corridor stateobject

        'Dim oRwyState As AeccCorridorState
        'oRwyState = GetCorridorState()

        ' Retrieve parameter buckets from the corridor state
        Dim tm As DBTransactionManager
        tm = HostApplicationServices.WorkingDatabase.TransactionManager

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        'On Error Resume Next


        Dim vLeftFlangeOffset As Double
        Try
            vLeftFlangeOffset = oParamsDouble.Value("LeftFlangeOffset")
        Catch
            vLeftFlangeOffset = LeftFlangeOffsetDefault
        End Try

        Dim vRightFlangeOffset As Double
        Try
            vRightFlangeOffset = oParamsDouble.Value("RightFlangeOffset")
        Catch
            vRightFlangeOffset = RightFlangeOffsetDefault
        End Try

        Dim vLeftFlangeMarkedPoint As String
        Try
            vLeftFlangeMarkedPoint = oParamsString.Value("LeftFlangeMarkedPoint")
        Catch
            vLeftFlangeMarkedPoint = LeftFlangeMarkedPointDefault
        End Try
        vLeftFlangeMarkedPoint = UCase(vLeftFlangeMarkedPoint)

        Dim vRightFlangeMarkedPoint As String
        Try
            vRightFlangeMarkedPoint = oParamsString.Value("RightFlangeMarkedPoint")
        Catch
            vRightFlangeMarkedPoint = RightFlangeMarkedPointDefault
        End Try
        vRightFlangeMarkedPoint = UCase(vRightFlangeMarkedPoint)

        Dim vCrownHeight As Double
        Try
            vCrownHeight = oParamsDouble.Value("CrownHeight")
        Catch
            vCrownHeight = CrownHeightDefault
        End Try


        Dim vMinSlope As Double
        Try
            vMinSlope = oParamsDouble.Value("MinSlope")
        Catch
            vMinSlope = MinSlopeDefault
        End Try

        Dim vMaxSlope As Double
        Try
            vMaxSlope = oParamsDouble.Value("MaxSlope")
        Catch
            vMaxSlope = MaxSlopeDefault
        End Try

        Dim vOverlayDepth As Double
        Try
            vOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            vOverlayDepth = OverlayDepthDefault
        End Try

        Dim vNumberOfIncrements As Long
        Try
            vNumberOfIncrements = oParamsLong.Value("NumberOfIncrements")
        Catch
            vNumberOfIncrements = NumberOfIncrementsDefault
        End Try

        '-------------------------------------------------------------------
        ' check input parameters
        If (vCrownHeight < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Crown Height", "OverlayParabolic")
            vCrownHeight = CrownHeightDefault
        End If

        If (vOverlayDepth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Overlay Depth", "OverlayParabolic")
            vOverlayDepth = OverlayDepthDefault
        End If

        If (vNumberOfIncrements <= 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "No. Increments", "OverlayParabolic")
            vNumberOfIncrements = NumberOfIncrementsDefault
        End If

        If (Not IsEven(vNumberOfIncrements)) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeOdd, "No. Increments", "OverlayParabolic")
            vNumberOfIncrements = NumberOfIncrementsDefault
        End If

        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        'On Error GoTo ErrorHandler

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from oRwyState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim dLeftFlangePointX As Double
        Dim dLeftFlangePointY As Double
        Dim dRightFlangePointX As Double
        Dim dRightFlangePointY As Double

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point
        Dim oAlignmentId As ObjectId

        Dim oAlignment As Alignment = Nothing
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        '------------------------------------------------------------------------------------
        ' This SA's shape is determined by LeftFlangePoint and RightFlangePoint
        ' so we calculate these two points first
        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' In layout mode, calculate LeftFlangePoint,RightFlangePoint
            dLeftFlangePointX = vLeftFlangeOffset
            dRightFlangePointX = vRightFlangeOffset

            dLeftFlangePointY = -vCrownHeight
            dRightFlangePointY = -vCrownHeight

        Else
            '--------------------------------------------------------
            ' in corridor mode, calculate leftFlangePoint and rightFlangePoint
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'On Error Resume Next

            ' Get existing surface
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)
            Dim oSurfaceId As ObjectId
            Try
                oSurfaceId = oParamsSurface.Value("EGTopSurf")

                ' surface is mandatory
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "OverlayParabolic")
                Exit Sub
            End Try

            ' temp variables
            Dim dTempElevation As Double
            Dim dTempOffset As Double
            Dim dMarkStation As Double 'markpoint's station, offset, elevation
            Dim dMarkOffset As Double
            Dim dMarkElevation As Double

            '------------------------------------------------------------------------
            ' calculate LeftFlangeX
            Dim oHA_LeftFlange As WidthOffsetTarget
            Dim oMP_LeftFlange As ParamPoint = Nothing
            Try
                oHA_LeftFlange = oParamsOffsetTarget.Value("Left Flange Alignment")
            Catch
                oHA_LeftFlange = Nothing
            End Try
            If Not oHA_LeftFlange Is Nothing Then

                Dim dXOnLeftFlange As Double
                Dim dYOnLeftFlange As Double
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oHA_LeftFlange, AlignmentSide.Left, dTempOffset, dXOnLeftFlange, dYOnLeftFlange) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Flange Alignment", "OverlayParabolic")
                    dLeftFlangePointX = vLeftFlangeOffset ' use input offset if failed to get alignment
                Else
                    dLeftFlangePointX = dTempOffset - oOrigin.Offset
                End If
            Else
                ' if no alignment provided, get the marked point(to Left Flange)
                'Dim oMP_LeftFlange As ParamPoint
                Try
                    oMP_LeftFlange = Utilities.GetMarkedPoint(CStr(vLeftFlangeMarkedPoint), corridorState)
                Catch
                    oMP_LeftFlange = Nothing
                End Try

                If Not oMP_LeftFlange Is Nothing Then
                    'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
                    Try
                        oAlignment.StationOffset(oMP_LeftFlange.Station, oMP_LeftFlange.Offset, dMarkStation, dMarkOffset)
                    Catch
                    End Try

                    dMarkElevation = oMP_LeftFlange.Elevation
                    dLeftFlangePointX = dMarkOffset - oOrigin.Offset
                    dLeftFlangePointY = dMarkElevation - oOrigin.Elevation
                Else
                    ' if no alignment and no marked point, use the input value
                    dLeftFlangePointX = vLeftFlangeOffset
                End If
            End If

            '------------------------------------------------------------------------
            ' calculate LeftFlangeY
            Dim oVA_LeftFlange As SlopeElevationTarget
            Dim dLeftFlangeElevation As Double

            'Err.Clear()
            'Dim oVA_LeftFlange As Profile
            Try
                oVA_LeftFlange = oParamsElevationTarget.Value("Left Flange Profile")
            Catch
                oVA_LeftFlange = Nothing
            End Try

            If Not Nothing Is oVA_LeftFlange Then
                Try
                    dLeftFlangeElevation = oVA_LeftFlange.GetElevation(oAlignmentId, oOrigin.Station, AlignmentSide.Left)

                    dLeftFlangePointY = dLeftFlangeElevation - oOrigin.Elevation
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Flange Profile", "OverlayParabolic")
                End Try
            Else
                ' if no profile, find out the surface elevation.

                If Not Nothing = oSurfaceId And oMP_LeftFlange Is Nothing Then
                    Try
                        Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dLeftFlangePointX + oOrigin.Offset, dTempElevation)
                    Catch
                    End Try

                    dLeftFlangePointY = dTempElevation - oOrigin.Elevation
                Else
                    ' no profile, no surface, no marked point, throws error message
                    If oMP_LeftFlange Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "OverlayParabolic")
                        Exit Sub
                    Else
                        ' dLeftFlangePointY has been set
                    End If
                End If
            End If

            '------------------------------------------------------------------------
            ' calculate RightFlangeX
            'Dim dRightFlangeOffset As Double ' offset from Right Flange point to the attachment point
            Dim oHA_RightFlange As WidthOffsetTarget
            Try
                oHA_RightFlange = oParamsOffsetTarget.Value("Right Flange Alignment")
            Catch
                oHA_RightFlange = Nothing
            End Try

            Dim oMP_RightFlange As ParamPoint = Nothing

            If Not Nothing Is oHA_RightFlange Then
                Dim dXOnRightFlange As Double
                Dim dYOnRightFlange As Double
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oHA_RightFlange, AlignmentSide.Right, dTempOffset, dXOnRightFlange, dYOnRightFlange) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Flange Alignment", "OverlayParabolic")
                    dRightFlangePointX = vRightFlangeOffset ' use input offset if failed to get alignment
                Else
                    dRightFlangePointX = dTempOffset - oOrigin.Offset
                End If
            Else
                ' if no alignment provided, get the marked point(to Right Flange)
                Try
                    oMP_RightFlange = Utilities.GetMarkedPoint(CStr(vRightFlangeMarkedPoint), corridorState)
                Catch
                    oMP_RightFlange = Nothing
                End Try

                If Not oMP_RightFlange Is Nothing Then
                    'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
                    Try
                        oAlignment.StationOffset(oMP_RightFlange.Station, oMP_RightFlange.Offset, dMarkStation, dMarkOffset)
                    Catch
                    End Try

                    dMarkElevation = oMP_RightFlange.Elevation
                    dRightFlangePointX = dMarkOffset - oOrigin.Offset
                    dRightFlangePointY = dMarkElevation - oOrigin.Elevation
                Else
                    ' if no alignment and no marked point, use the input value
                    dRightFlangePointX = vRightFlangeOffset
                End If

            End If

            '------------------------------------------------------------------------
            ' calculate RightFlangeY
            Dim oVA_RightFlange As SlopeElevationTarget
            Dim dRightFlangeElevation As Double

            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'On Error Resume Next
            'Err.Clear()
            Try
                oVA_RightFlange = oParamsElevationTarget.Value("Right Flange Profile")
            Catch
                oVA_RightFlange = Nothing
            End Try

            If Not Nothing Is oVA_RightFlange Then
                Try
                    dRightFlangeElevation = oVA_RightFlange.GetElevation(oAlignmentId, oOrigin.Station, AlignmentSide.Right)

                    dRightFlangePointY = dRightFlangeElevation - oOrigin.Elevation
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Flange Profile", "OverlayParabolic")
                End Try
            Else
                ' if no profile, find out the surface elevation.
                If Not Nothing = oSurfaceId And oMP_RightFlange Is Nothing Then
                    Try
                        Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dRightFlangePointX + oOrigin.Offset, dTempElevation)
                    Catch
                    End Try

                    dRightFlangePointY = dTempElevation - oOrigin.Elevation
                Else
                    ' no profile, no surface and no marked point, throws error message
                    If oMP_RightFlange Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "OverlayParabolic")
                        Exit Sub
                    Else
                        'dRightFlangePointY has been set
                    End If
                End If
            End If
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'On Error GoTo ErrorHandler

            '        ' check inside and outside slopes
            '        If dLeftInsideSlope > vInsideMinSlope Or dRightInsideSlope > vInsideMinSlope Then
            '            RecordWarning aeccCorridorErrorValueTooLarge, "Inside Min %Slope", "OverlayParabolic"
            '        End If
            '
            '        If dLeftInsideSlope < vInsideMaxSlope Or dRightInsideSlope < vInsideMaxSlope Then
            '            RecordWarning aeccCorridorErrorValueTooSmall, "Inside Max %Slope", "OverlayParabolic"
            '        End If
            '
            '        If dLeftOutsideSlope > vOutsideMinSlope Or dRightOutsideSlope > vOutsideMinSlope Then
            '            RecordWarning aeccCorridorErrorValueTooLarge, "Outside Min %Slope", "OverlayParabolic"
            '        End If
            '
            '        If dLeftOutsideSlope < vOutsideMaxSlope Or dRightOutsideSlope < vOutsideMaxSlope Then
            '            RecordWarning aeccCorridorErrorValueTooSmall, "Outside Max %Slope", "OverlayParabolic"
            '        End If
            '
            '        ' check the crown point
            '        If Abs(dRightInsideSlope + dLeftInsideSlope) > vMaxBreakover Then
            '            RecordWarning aeccCorridorErrorValueTooSmall, "Max Breakover", "OverlayParabolic"
            '        End If
            '
            '        ' check the quarter points
            '        If (dLeftQuarterPointY - (dCrownPointY + dLeftFlangePointY) / 2) < vMinCrownDeflection Or _
            '            (dRightQuarterPointY - (dCrownPointY + dRightFlangePointY) / 2) < vMinCrownDeflection Then
            '            RecordWarning aeccCorridorErrorValueTooLarge, "Min Crown Deflection", "OverlayParabolic"
            '        End If

            ' !!!!!!!!!!! attention !!!!!!
            ' quarter points and crown point are not adjusted
            ' if necessary, they will be adjusted. But it's difficult to adjust them.
            ' I will discuss it with Chakri.
            ' the checking may not be here.

            '        Dim dMinCrownPointY As Double ' the range of CrownPointY
            '        Dim dMaxCrownPointY As Double ' MaxY should > MinY, else error
            '
            '        If (dLeftSlope < dRightSlope) Then
            '            dMaxCrownPointY = (dCrownPointX - dLeftFlangePointX) * (-vMaxSlope) + dLeftFlangePointY
            '            dMinCrownPointY = (dRightFlangePointX - dCrownPointY) * (-vMinSlope) + dRightFlangePointY
            '        Else
            '            dMaxCrownPointY = (dRightFlangePointX - dCrownPointY) * (-vMaxSlope) + dRightFlangePointY
            '            dMinCrownPointY = (dCrownPointX - dLeftFlangePointX) * (-vMinSlope) + dLeftFlangePointY
            '        End If
            '
            '        ' MaxY should > MinY, else error
            '        If dMaxCrownPointY < dMinCrownPointY Then
            '            RecordError aeccCorridorErrorValueTooSmall, "Max %Slope", "OverlayParabolic"
            '            Exit Sub
            '        End If
            '
            '        ' adjust CrownPointY
            '        If dCrownPointY < dMinCrownPointY Then dCrownPointY = dMinCrownPointY
            '        If dCrownPointY > dMaxCrownPointY Then dCrownPointY = dMaxCrownPointY
            '
            '        ' adjust Crown Point according to MinSlope and MaxSlope
            '        Dim dLeftSlope As Double
            '        Dim dRightSlope As Double
            '        dLeftSlope = -(dCrownPointY - dLeftFlangePointY) / (dCrownPointX - dLeftFlangePointX)
            '        dRightSlope = (dCrownPointY - dRightFlangePointY) / (dCrownPointX - dRightFlangePointX)
            '
            '        Dim dMinCrownPointY As Double ' the range of CrownPointY
            '        Dim dMaxCrownPointY As Double ' MaxY should > MinY, else error
            '
            '        If (dLeftSlope < dRightSlope) Then
            '            dMaxCrownPointY = (dCrownPointX - dLeftFlangePointX) * (-vMaxSlope) + dLeftFlangePointY
            '            dMinCrownPointY = (dRightFlangePointX - dCrownPointY) * (-vMinSlope) + dRightFlangePointY
            '        Else
            '            dMaxCrownPointY = (dRightFlangePointX - dCrownPointY) * (-vMaxSlope) + dRightFlangePointY
            '            dMinCrownPointY = (dCrownPointX - dLeftFlangePointX) * (-vMinSlope) + dLeftFlangePointY
            '        End If
            '
            '        ' MaxY should > MinY, else error
            '        If dMaxCrownPointY < dMinCrownPointY Then
            '            RecordError aeccCorridorErrorValueTooSmall, "Max %Slope", "OverlayParabolic"
            '            Exit Sub
            '        End If
            '
            '        ' adjust CrownPointY
            '        If dCrownPointY < dMinCrownPointY Then dCrownPointY = dMinCrownPointY
            '        If dCrownPointY > dMaxCrownPointY Then dCrownPointY = dMaxCrownPointY


        End If ' end of if layout mode, we have got LeftFlangePoint and RightFlangePoint

        ' calculate crownpoint

        '---------------------------------------------------------------------
        ' compute all points' coordinate

        Dim dHorzArray() As Double
        Dim dVertArray() As Double
        ReDim dHorzArray(0 To 2 * (vNumberOfIncrements + 1))
        ReDim dVertArray(0 To 2 * (vNumberOfIncrements + 1))

        Dim dWidth As Double
        dWidth = dRightFlangePointX - dLeftFlangePointX

        Dim dG1 As Double
        dG1 = 4.0# * vCrownHeight / dWidth

        '------------------------------------------------------------
        ' calculate the position of all points

        'left flange
        dHorzArray(1) = dLeftFlangePointX
        dVertArray(1) = dLeftFlangePointY
        dHorzArray(1 + vNumberOfIncrements + 1) = dHorzArray(1)
        dVertArray(1 + vNumberOfIncrements + 1) = dVertArray(1) - vOverlayDepth
        'right flange
        dHorzArray(vNumberOfIncrements + 1) = dRightFlangePointX
        dVertArray(vNumberOfIncrements + 1) = dRightFlangePointY
        dHorzArray(2 * (vNumberOfIncrements + 1)) = dHorzArray(vNumberOfIncrements + 1)
        dVertArray(2 * (vNumberOfIncrements + 1)) = dVertArray(vNumberOfIncrements + 1) - vOverlayDepth

        Dim i As Long
        Dim dx As Double
        Dim dOrdinate As Double
        For i = 2 To vNumberOfIncrements
            dx = (i - 1) * dWidth / vNumberOfIncrements
            dHorzArray(i) = dHorzArray(1) + dx
            ' calculate the ordinate based on assumption of equal grades
            dOrdinate = dG1 * dx - dG1 * dx ^ 2 / dWidth                 '(dG1-dG1*dX)*dX/dWidth
            ' add the ordinate to the actual string line elevation at "x"
            dVertArray(i) = dOrdinate + (dVertArray(1) + (dVertArray(vNumberOfIncrements + 1) - dVertArray(1)) * dx / dWidth)

            dHorzArray(i + (vNumberOfIncrements + 1)) = dHorzArray(i)
            dVertArray(i + (vNumberOfIncrements + 1)) = dVertArray(i) - vOverlayDepth
        Next

        '------------------------------------------------------
        ' check the slopes
        Dim dMaxLeftSlope As Double
        Dim dMaxRightSlope As Double
        dMaxLeftSlope = -(dVertArray(2) - dVertArray(1)) / (dHorzArray(2) - dHorzArray(1))
        dMaxRightSlope = (dVertArray(vNumberOfIncrements + 1) - dVertArray(vNumberOfIncrements)) _
                        / (dHorzArray(vNumberOfIncrements + 1) - dHorzArray(vNumberOfIncrements))

        Dim dMinLeftSlope As Double
        Dim dMinRightSlope As Double
        dMinLeftSlope = -(dVertArray(vNumberOfIncrements / 2 + 1) - dVertArray(vNumberOfIncrements / 2)) _
                        / (dHorzArray(vNumberOfIncrements / 2 + 1) - dHorzArray(vNumberOfIncrements / 2))
        dMinRightSlope = (dVertArray(vNumberOfIncrements / 2 + 2) - dVertArray(vNumberOfIncrements / 2 + 1)) _
                        / (dHorzArray(vNumberOfIncrements / 2 + 2) - dHorzArray(vNumberOfIncrements / 2 + 1))

        ' warn users only in corridor mode
        If (corridorState.Mode <> CorridorMode.Layout) Then
            If dMaxLeftSlope < vMaxSlope Or dMaxRightSlope < vMaxSlope Then
                Utilities.RecordWarning(corridorState, CorridorError.ValueTooSmall, "Max %Slope", "OverlayParabolic")
            End If

            If dMinLeftSlope > vMinSlope Or dMinRightSlope > vMinSlope Then
                Utilities.RecordWarning(corridorState, CorridorError.ValueTooLarge, "Min %Slope", "OverlayParabolic")
            End If
        End If

        '---------------------------------------------------------------
        ' add all points
        Dim oPointArray() As Point
        ReDim oPointArray(0 To 2 * (vNumberOfIncrements + 1))
        For i = 1 To vNumberOfIncrements + 1
            If i = 1 Or i = vNumberOfIncrements + 1 Then
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), Codes.ETW.Code) 'P1,P3
                oPointArray(i + (vNumberOfIncrements + 1)) = corridorPoints.Add(dHorzArray(i + (vNumberOfIncrements + 1)), dVertArray(i + (vNumberOfIncrements + 1)), Codes.ETWOverlay.Code) 'P4,P6
            ElseIf i = vNumberOfIncrements / 2 + 1 Then
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), Codes.Crown.Code) 'P2
                oPointArray(i + (vNumberOfIncrements + 1)) = corridorPoints.Add(dHorzArray(i + (vNumberOfIncrements + 1)), dVertArray(i + (vNumberOfIncrements + 1)), Codes.CrownOverlay.Code) 'P5
            Else
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), "") 'P2
                oPointArray(i + (vNumberOfIncrements + 1)) = corridorPoints.Add(dHorzArray(i + (vNumberOfIncrements + 1)), dVertArray(i + (vNumberOfIncrements + 1)), "") 'other points
            End If
        Next

        Dim oLinkArray() As Link
        ReDim oLinkArray(0 To 2 * vNumberOfIncrements + 1)
        Dim oTempPointArray(1) As Point

        '-------------------------------------------------------
        ' Link array clockwise
        For i = 1 To vNumberOfIncrements
            oTempPointArray(0) = oPointArray(i)
            oTempPointArray(1) = oPointArray(i + 1)
            oLinkArray(i - 1) = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L1-Ln
            Try
                oLinkArray(i - 1).Codes.TryAdd(Codes.Pave.Code)
            Catch
            End Try
        Next

        oTempPointArray(0) = oPointArray(vNumberOfIncrements + 1)
        oTempPointArray(1) = oPointArray(2 * (vNumberOfIncrements + 1))
        oLinkArray(vNumberOfIncrements + 1 - 1) = oCorridorLinks.Add(oTempPointArray, "") ' right vertical link

        For i = vNumberOfIncrements + 2 To 2 * vNumberOfIncrements + 1
            oTempPointArray(0) = oPointArray(Abs(i - 3 * vNumberOfIncrements - 4))
            oTempPointArray(1) = oPointArray(Abs(i - 3 * vNumberOfIncrements - 4) - 1)
            oLinkArray(i - 1) = oCorridorLinks.Add(oTempPointArray, Codes.Overlay.Code) 'Ln+1-L2n
        Next

        oTempPointArray(0) = oPointArray(vNumberOfIncrements + 2)
        oTempPointArray(1) = oPointArray(1)
        oLinkArray(2 * (vNumberOfIncrements + 1) - 1) = oCorridorLinks.Add(oTempPointArray, "")

        ' add a shape
        corridorShapes.Add(oLinkArray, Codes.Overlay.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("LeftFlangeOffset", dLeftFlangePointX) ' Not "vLeftFlangeOffset"
        oParamsDouble.Add("RightFlangeOffset", dRightFlangePointX) ' Not "vRightFlangeOffset"
        oParamsString.Add("LeftFlangeMarkedPoint", vLeftFlangeMarkedPoint)
        oParamsString.Add("RightFlangeMarkedPoint", vRightFlangeMarkedPoint)
        oParamsDouble.Add("CrownHeight", vCrownHeight)
        oParamsDouble.Add("MinSlope", vMinSlope)
        oParamsDouble.Add("MaxSlope", vMaxSlope)
        oParamsDouble.Add("OverlayDepth", vOverlayDepth)
        oParamsLong.Add("NumberOfIncrements", vNumberOfIncrements)

        'Exit Sub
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
