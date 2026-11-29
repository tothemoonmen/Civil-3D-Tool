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
'          Name: UrbanReplaceSidewalk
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
'                <Side DataType="Long" DisplayName="Side" Description="Indicates the inward direction of the sidewalk.">0
'                    <Enum>
'                        <Right DisplayName="Right">0</Right>
'                        <Left DisplayName="Left">1</Left>
'                    </Enum>
'                </Side>
'                <OutsideSidewalkMarkedPoint DataType="String" DisplayName="Outside Sidewalk Marked Point" Description="To define outside edge of sidewalk and elevation to start the subassembly (OPTIONAL)">none</OutsideSidewalkMarkedPoint>
'                <Width DataType="Double" DisplayName="Width" TypeInfo="16" Description="Width of the side walk measuring inwards from high edge of sidewalk point.">5</Width>
'                <Slope DataType="Double" DisplayName="% Slope" TypeInfo="25" Description="Cross slope of sidewalk in %, measuring inwards from high edge of side walk.">-2</Slope>
'                <Depth DataType="Double" DisplayName="Depth" TypeInfo="16" Description="Depth or thickness of the sidewalk.">0.333</Depth>
'                <MarkInsidePoint DataType="String" DisplayName="Mark Inside Point" Description="Name of the marked point to be stored at the new low edge of sidewalk (OPTIONAL)">none</MarkInsidePoint>
Public Class UrbanReplaceSidewalk
    Inherits SATemplate

    Private Const SideDefault = 0
    Private Const OutsideMarkedPointDefault = "none"
    Private Const MarkInsidePointDefault = "none"
    Private Const WidthDefault = 5.0#
    Private Const SlopeDefault = -0.02
    Private Const DepthDefault = 0.333

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Outside Edge Alignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "7090"

        oParamLong = oParamsLong.Add("Outside Edge Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "7091"

        oParamLong = oParamsLong.Add("EGTopSurf", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "7092"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsLong.Add("Side", SideDefault)
        oParamsString.Add("OutsideSidewalkMarkedPoint", OutsideMarkedPointDefault)
        oParamsDouble.Add("Width", WidthDefault)
        oParamsDouble.Add("Slope", SlopeDefault)
        oParamsDouble.Add("Depth", DepthDefault)
        oParamsString.Add("MarkInsidePoint", MarkInsidePointDefault)
    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsDouble.Add("Slope", 0)
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.InputAndOutput

        oParam = oParamsDouble.Add("Depth", 0)
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.InputAndOutput
    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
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

        'On Error Resume Next


        Dim vSide As Long
        Try
            vSide = oParamsLong.Value("Side")
        Catch
            vSide = SideDefault
        End Try


        Dim vOutsideMarkedPoint As String
        Try
            vOutsideMarkedPoint = oParamsString.Value("OutsideSidewalkMarkedPoint")
        Catch
            vOutsideMarkedPoint = OutsideMarkedPointDefault
        End Try

        vOutsideMarkedPoint = UCase(vOutsideMarkedPoint)

        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try


        Dim vSlope As Double
        Try
            vSlope = oParamsDouble.Value("Slope")
        Catch
            vSlope = SlopeDefault
        End Try


        Dim vDepth As Double
        Try
            vDepth = oParamsDouble.Value("Depth")
        Catch
            vDepth = DepthDefault
        End Try


        Dim vMarkInsidePoint As String
        Try
            vMarkInsidePoint = oParamsString.Value("MarkInsidePoint")
        Catch
            vMarkInsidePoint = MarkInsidePointDefault
        End Try

        vMarkInsidePoint = UCase(vMarkInsidePoint)

        '-------------------------------------------------------------------
        ' check input parameters

        If (vDepth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Depth", "UrbanReplaceSidewalk")
            vDepth = DepthDefault
        End If

        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If


        'On Error GoTo ErrorHandler

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim dOutsideMarkedPointX As Double
        Dim dOutsideMarkedPointY As Double
        Dim dMarkInsidePointX As Double
        Dim dMarkInsidePointY As Double

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point
        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        '------------------------------------------------------------------------------------
        ' This SA's shape is determined by OutsideMarkedPoint and MarkInsidePoint
        ' so we calculate these two points first
        If (corridorState.Mode = CorridorMode.Layout) Then
            '---------------------------------------------------------
            ' In layout mode, calculate OutsideMarkedPoint,MarkInsidePoint
            dOutsideMarkedPointX = 0
            dOutsideMarkedPointY = 0

            dMarkInsidePointX = dFlip * vWidth
            dMarkInsidePointY = vSlope * vWidth

        Else
            '--------------------------------------------------------
            ' in corridor mode, calculate OutsideMarkedPoint and MarkInsidePoint
            'On Error Resume Next

            ' Get existing surface
            Dim oSurfaceId As ObjectId
            Try
                oSurfaceId = oParamsSurface.Value("EGTopSurf")
            Catch
                ' surface is mandatory
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "UrbanReplaceSidewalk")
                Exit Sub
            End Try

            ' temp variables
            Dim dTempElevation As Double
            Dim dTempOffset As Double
            Dim dMarkStation As Double 'markpoint's station, offset, elevation
            Dim dMarkOffset As Double
            Dim dMarkElevation As Double

            '------------------------------------------------------------------------
            ' calculate OutsideMarkedPointX
            Dim oMP_OutsideMarkedPoint As ParamPoint = Nothing
            Dim oHA_OutsideMarkedPoint As WidthOffsetTarget
            Try
                oHA_OutsideMarkedPoint = oParamsOffsetTarget.Value("Outside Edge Alignment")
            Catch
                oHA_OutsideMarkedPoint = Nothing
            End Try

            Dim oAlignment As Alignment
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

            If Not oHA_OutsideMarkedPoint Is Nothing Then
                Dim dXOnOutsideMarkedPoint As Double
                Dim dYOnOutsideMarkedPoint As Double
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oHA_OutsideMarkedPoint, Utilities.GetSide(vSide), dTempOffset, dXOnOutsideMarkedPoint, dYOnOutsideMarkedPoint) Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Edge Alignment", "UrbanReplaceSidewalk")
                    dOutsideMarkedPointX = 0 ' use default value if failed to get alignment
                Else
                    dOutsideMarkedPointX = dTempOffset - oOrigin.Offset
                End If
            Else
                ' if no alignment provided, get the marked point(to Left Flange)
                Try
                    oMP_OutsideMarkedPoint = Utilities.GetMarkedPoint(vOutsideMarkedPoint, corridorState)
                Catch
                    oMP_OutsideMarkedPoint = Nothing

                End Try

                If Not oMP_OutsideMarkedPoint Is Nothing Then
                    'get markpoint's station, offset, elevation and change to local coordinates ( station, offset, elevation )
                    Try
                        oAlignment.StationOffset(oMP_OutsideMarkedPoint.Station, oMP_OutsideMarkedPoint.Offset, dMarkStation, dMarkOffset)
                    Catch
                    End Try

                    dMarkElevation = oMP_OutsideMarkedPoint.Elevation

                    dOutsideMarkedPointX = dMarkOffset - oOrigin.Offset
                    dOutsideMarkedPointY = dMarkElevation - oOrigin.Elevation

                Else
                    ' if no alignment and no marked point, use the default value
                    dOutsideMarkedPointX = 0
                End If

            End If

            '------------------------------------------------------------------------
            ' calculate OutsideMarkedPointY

            Dim oVA_OutsideMarkedPoint As SlopeElevationTarget = Nothing
            Dim dOutsideMarkedPointElevation As Double
            Try
                oVA_OutsideMarkedPoint = oParamsElevationTarget.Value("Outside Edge Profile")
            Catch

            End Try

            If Not oVA_OutsideMarkedPoint Is Nothing Then
                Try
                    dOutsideMarkedPointElevation = oVA_OutsideMarkedPoint.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))

                    dOutsideMarkedPointY = dOutsideMarkedPointElevation - oOrigin.Elevation
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Edge Profile", "UrbanReplaceSidewalk")
                End Try
            Else
                ' if no profile, find out the surface elevation.
                If Not oSurfaceId = Nothing And oMP_OutsideMarkedPoint Is Nothing Then
                    Try
                        Utilities.CalcElevationOnSurface(oSurfaceId, oAlignmentId, corridorState.CurrentStation, dOutsideMarkedPointX + oOrigin.Offset, dTempElevation)
                    Catch
                    End Try
                    dOutsideMarkedPointY = dTempElevation - oOrigin.Elevation
                Else
                    ' no profile, no surface, no marked point, throws error message
                    If oMP_OutsideMarkedPoint Is Nothing Then
                        Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "EGTopSurf", "UrbanReplaceSidewalk")
                        Exit Sub
                    Else
                        ' dOutsideMarkedPointY has been set
                    End If
                End If
            End If

            ' calculate MarkInsidePoint
            dMarkInsidePointX = 0 + dFlip * vWidth
            dMarkInsidePointY = dOutsideMarkedPointY + vSlope * vWidth

            '---------------------------------------------------------------------
            ' Mark inside Point
            If vMarkInsidePoint <> "NONE" Then
                Dim oParamsPoint As ParamPointCollection
                oParamsPoint = corridorState.ParamsPoint
                Dim oParamPoint As ParamPoint = Nothing

                Try
                    oParamPoint = oParamsPoint.Add(vMarkInsidePoint)
                Catch
                End Try

                'to get origin point's world coordinate values and store into point's content (station, offset, elevation)
                Dim dx As Double
                Dim dy As Double
                Dim dZ As Double

                Try
                    oAlignment.PointLocation(oOrigin.Station, dMarkInsidePointX, dx, dy)
                Catch
                End Try

                dZ = oOrigin.Elevation + dMarkInsidePointY
                oParamPoint.SetPoint(dx, dy, dZ)
            End If

            ' On Error GoTo ErrorHandler


        End If ' end of if layout mode, we have got OutsideMarkedPoint and MarkInsidePoint

        '---------------------------------------------------------------------
        ' compute all points' coordinate

        Dim dHorzArray(0 To 4) As Double
        Dim dVertArray(0 To 4) As Double

        '------------------------------------------------------------
        ' calculate the position of all points

        dHorzArray(1) = dOutsideMarkedPointX
        dVertArray(1) = dOutsideMarkedPointY
        dHorzArray(2) = dMarkInsidePointX
        dVertArray(2) = dMarkInsidePointY
        dHorzArray(3) = dHorzArray(1)
        dVertArray(3) = dVertArray(1) - vDepth
        dHorzArray(4) = dHorzArray(2)
        dVertArray(4) = dVertArray(2) - vDepth

        '---------------------------------------------------------------
        ' add all points
        Dim oPointArray(0 To 4) As Point
        oPointArray(1) = corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.SidewalkOut.Code)
        oPointArray(2) = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.SidewalkIn.Code)
        oPointArray(3) = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        oPointArray(4) = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")

        Dim oLinkArray(0 To 3) As Link
        Dim oTempPointArray(1) As Point

        '-------------------------------------------------------
        ' Link array
        oTempPointArray(0) = oPointArray(1)
        oTempPointArray(1) = oPointArray(2)
        oLinkArray(0) = oCorridorLinks.Add(oTempPointArray, Codes.Top.Code) 'L1
        oLinkArray(0).Codes.TryAdd(Codes.Sidewalk.Code)

        oTempPointArray(0) = oPointArray(2)
        oTempPointArray(1) = oPointArray(4)
        oLinkArray(1) = oCorridorLinks.Add(oTempPointArray, "")

        oTempPointArray(0) = oPointArray(4)
        oTempPointArray(1) = oPointArray(3)
        oLinkArray(2) = oCorridorLinks.Add(oTempPointArray, Codes.Datum.Code) 'L2

        oTempPointArray(0) = oPointArray(3)
        oTempPointArray(1) = oPointArray(1)
        oLinkArray(3) = oCorridorLinks.Add(oTempPointArray, "")

        ' add a shape
        corridorShapes.Add(oLinkArray, Codes.Sidewalk.Code)


        '---------------------------------------------------------
        Dim dActualWidth As Double
        dActualWidth = Math.Abs(dOutsideMarkedPointX - dMarkInsidePointX)
        Dim dActualSlope As Double
        If 0 = dActualWidth Then
            dActualSlope = 0.0#
        Else
            dActualSlope = -Math.Abs(dOutsideMarkedPointY - dMarkInsidePointY) / dActualWidth
        End If

        ' output params
        If corridorState.Mode <> CorridorMode.Layout Then

            Dim oParam As IParam
            oParam = oParamsDouble.Add("Slope", dActualSlope) ' Not "vSlope"
            If Not oParam Is Nothing Then oParam.Access = ParamAccessType.InputAndOutput

            oParam = oParamsDouble.Add("Depth", vDepth)
            If Not oParam Is Nothing Then oParam.Access = ParamAccessType.InputAndOutput
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("Side", vSide)
        oParamsString.Add("OutsideSidewalkMarkedPoint", vOutsideMarkedPoint)
        oParamsDouble.Add("Width", dActualWidth) ' Not "vWidth"
        ' oParamsDouble.Add("Slope", vSlope) ' Note: Output Parameter
        ' oParamsDouble.Add("Depth", vDepth) ' Note: Output Parameter
        oParamsString.Add("MarkInsidePoint", vMarkInsidePoint)

    End Sub

End Class
