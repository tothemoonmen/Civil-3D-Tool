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



Public Class OverlayWidenMatchSlope2
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    ' Name: OverlayWidenMatchSlope2
    '
    ' Description:  OverlayWidenMatchSlope2 subassembly is used to overlay an existing
    '               uncrowned road, and add one or more travel lanes to the left and right
    '               edges while matching the existing lane slope.
    '
    ' Logical Names: Name                       Type      Optional   Default value    Description
    '                ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                Existing Surface           Surface   no         none             Surface defining the existing road
    '                Left Insert Point          Alignment yes        none             Alignment defining the offset of the left insert point at each station along the corridor
    '                Right Insert Point         Alignment yes        none             Alignment defining the offset of the right insert point at each station along the corridor
    '                Left Width                 Alignment yes        none             Alignment defining the offset of the left widening lane's edge-of-traveled-way at each station along the corridor
    '                Right Width                Alignment yes        none             Alignment defining the offset of the right widening lane's edge-of-traveled-way at each station along the corridor
    '
    ' Parameters: Name          Type     Optional   Default Value    Description
    '             -----------------------------------------------------------------------------------------------------------
    '             LeftOffset    double   yes        0.0              Offset of the Left Insert Point
    '             RightOffset   double   yes        0.0              Offset of the Right Insert Point
    '             OverlayDepth  double   yes        0.3              Depth of the overlay above the existing finish grade
    '             LeftWidth     double   yes        12.0             Width of the left widening lane
    '             RightWidth    double   yes        12.0             Width of the right widening lane
    '             Pave1Depth    double   no         0.083            Depth between finish grade and Pave1
    '             Pave2Depth    double   no         0.083            Depth between Pave1 and Pave2
    '             BaseDepth     double   no         0.333            Depth between Pave2 and Base
    '             SubbaseDepth  double   no         1.0              Depth between the subbase and the top of the base layer
    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const OffsetDef = 0.0#
    Private Const OverlayDepthDef = 0.3
    Private Const WidthDef = 12.0#
    Private Const PaveDepthDef = 0.083
    Private Const BaseDepthDef = 0.333
    Private Const SubbaseDepthDef = 1.0#
    Private Const SlopeDef = -0.02
    Private Const OverlayWidthDef = 14.0#

    Private Const VerticalSlopeDefault = 3000 ' Vertical links have to be made slighly non vertical (300000% slope)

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

        oParamLong = oParamsLong.Add("Existing Surface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "5890"

        oParamLong = oParamsLong.Add("Left Insert Point", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5891"

        oParamLong = oParamsLong.Add("Right Insert Point", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5892"

        oParamLong = oParamsLong.Add("Left Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5893"

        oParamLong = oParamsLong.Add("Right Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5894"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble


        ' Add the input parameters we use in this script
        oParamsDouble.Add("LeftOffset", OffsetDef)
        oParamsDouble.Add("RightOffset", OffsetDef)
        oParamsDouble.Add("OverlayDepth", OverlayDepthDef)
        oParamsDouble.Add("LeftWidth", WidthDef)
        oParamsDouble.Add("RightWidth", WidthDef)
        oParamsDouble.Add("Pave1Depth", PaveDepthDef)
        oParamsDouble.Add("Pave2Depth", PaveDepthDef)
        oParamsDouble.Add("BaseDepth", BaseDepthDef)
        oParamsDouble.Add("SubbaseDepth", SubbaseDepthDef)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam
        oParam = oParamsDouble.Add("Slope", SlopeDef)
        oParam.DisplayName = "5880"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the OverlayWidenMatchSlope2
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface


        '---------------------------------------------------------
        ' now fetch the parameters we're interested in

        '*********************************************************
        'On Error Resume Next


        '---------------------------------------------------------
        ' Get OverlayWidenMatchSlope2 dimensions

        '---------------------------------------------------------
        ' Declare a variant used to get the value of parameters
        'Dim vParam As Double

        Dim dLeftOffset As Double
        Try
            dLeftOffset = oParamsDouble.Value("LeftOffset")
        Catch
            dLeftOffset = OffsetDef
        End Try

        Dim dRightOffset As Double
        Try
            dRightOffset = oParamsDouble.Value("RightOffset")
        Catch
            dRightOffset = OffsetDef
        End Try

        If dRightOffset < dLeftOffset Then
            corridorState.RecordError(CorridorError.Failure, CorridorErrorLevel.Severe, "Left Insert Point Offset should be lesCollection than Right Insert Point Offset. Use default value.", "OverlayWidenMatchSlope2", True)
            dLeftOffset = OffsetDef
            dRightOffset = OffsetDef
        End If

        Dim dOverlayDepth As Double
        Try
            dOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            dOverlayDepth = OverlayDepthDef
        End Try


        If dOverlayDepth < 0.0# Then
            corridorState.RecordError(CorridorError.Failure, CorridorErrorLevel.Severe, "Depth of overlay layer can not be lesCollection than 0! Use default value.", "OverlayWidenMatchSlope2", True)
            dOverlayDepth = OverlayDepthDef
        End If

        Dim dLeftWidth As Double
        Try
            dLeftWidth = oParamsDouble.Value("LeftWidth")
        Catch
            dLeftWidth = WidthDef
        End Try


        If dLeftWidth <= 0.0# Then
            corridorState.RecordError(CorridorError.Failure, CorridorErrorLevel.Severe, "Width of the left widening lane can not be lesCollection than or equal to 0! Use default value.", "OverlayWidenMatchSlope2", True)
            dLeftWidth = WidthDef
        End If

        Dim dRightWidth As Double
        Try
            dRightWidth = oParamsDouble.Value("RightWidth")
        Catch
            dRightWidth = WidthDef
        End Try


        If dRightWidth <= 0.0# Then
            corridorState.RecordError(CorridorError.Failure, CorridorErrorLevel.Severe, "Width of the right widening lane can not be lesCollection than or equal to 0! Use default value.", "OverlayWidenMatchSlope2", True)
            dRightWidth = WidthDef
        End If

        Dim dPave1Depth As Double
        Try
            dPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            dPave1Depth = PaveDepthDef
        End Try


        If dPave1Depth < 0.0# Then
            corridorState.RecordError(CorridorError.Failure, CorridorErrorLevel.Severe, "Depth of Pave1 can not be lesCollection than 0! Use default value.", "OverlayWidenMatchSlope2", True)
            dPave1Depth = PaveDepthDef
        End If

        Dim dPave2Depth As Double
        Try
            dPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            dPave2Depth = PaveDepthDef
        End Try


        If dPave2Depth < 0.0# Then
            corridorState.RecordError(CorridorError.Failure, CorridorErrorLevel.Severe, "Depth of Pave2 can not be lesCollection than 0! Use default value.", "OverlayWidenMatchSlope2", True)
            dPave2Depth = PaveDepthDef
        End If

        Dim dBaseDepth As Double
        Try
            dBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            dBaseDepth = BaseDepthDef
        End Try


        If dBaseDepth <= 0.0# Then
            corridorState.RecordError(CorridorError.Failure, CorridorErrorLevel.Severe, "Depth of Base can not be lesCollection than or equal to 0! Use default value.", "OverlayWidenMatchSlope2", True)
            dBaseDepth = BaseDepthDef
        End If

        Dim dSubbaseDepth As Double
        Try
            dSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch ex As Exception
            dSubbaseDepth = SubbaseDepthDef
        End Try


        If dSubbaseDepth <= 0.0# Then
            corridorState.RecordError(CorridorError.Failure, CorridorErrorLevel.Severe, "Depth of Subbase can not be lesCollection than or equal to 0! Use default value.", "OverlayWidenMatchSlope2", True)
            dSubbaseDepth = SubbaseDepthDef
        End If

        ' Get alignment we're currently working from
        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        '----------------------------------------------------------------------------
        ' adjust offset to main baseline if it is in fixed offset baseline
        dLeftOffset = Utilities.AdjustOffset(corridorState, dLeftOffset)
        dRightOffset = Utilities.AdjustOffset(corridorState, dRightOffset)

        '---------------------------------------------------------
        ' Update the values of parameters when it isn't in layout mode
        ' The value user input would be overwriten by the following code
        Dim dSlope As Double
        Dim dx As Double    'X
        Dim dy As Double    'Y
        Dim oES As Autodesk.Civil.DatabaseServices.surface = Nothing  'The superimposed surface
        Dim oESId As ObjectId

        dSlope = SlopeDef
        If Not corridorState.Mode = CorridorMode.Layout Then
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            'Get the "Left Insert Point" alignment
            Dim oLIPO As WidthOffsetTarget 'Offset target defining the left insert point

            Try
                oLIPO = oParamsOffsetTarget.Value("Left Insert Point")
            Catch
                oLIPO = Nothing
            End Try

            If Not oLIPO Is Nothing Then
                'Update the left insert point offset
                'Err.Clear()
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                                        corridorState.CurrentStation, _
                                                                        oLIPO, _
                                                                        AlignmentSide.Left, _
                                                                        dLeftOffset, dx, dy) Then
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Insert Point", "OverlayWidenMatchSlope2")
                    'leave the current value
                End If
            End If

            'Get the "Right Insert Point" alignment
            'Err.Clear()
            Dim oRIPO As WidthOffsetTarget 'Offset target defining the right insert point'

            Try
                oRIPO = oParamsOffsetTarget.Value("Right Insert Point")
            Catch
                oRIPO = Nothing
            End Try

            If Not oRIPO Is Nothing Then
                'Update the right insert point offset
                'Err.Clear()
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                                        corridorState.CurrentStation, _
                                                                        oRIPO, _
                                                                        AlignmentSide.Right, _
                                                                        dRightOffset, dx, dy) Then
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Insert Point", "OverlayWidenMatchSlope2")
                    'leave the current value
                End If
            End If

            If dLeftOffset > dRightOffset Then
                corridorState.RecordError(CorridorError.LogicalNameNotFound, CorridorErrorLevel.Severe, "Alignment defining the right insert point iCollection on the wrong side!", "OverlayWidenMatchSlope2", True)
                'dLeftOffset = c_dOffsetDef
                ' dRightOffset = c_dOffsetDef
                ' ----------------------------------------------------------------------------
                ' adjusted default values
                dLeftOffset = Utilities.AdjustOffset(corridorState, OffsetDef)
                dRightOffset = Utilities.AdjustOffset(corridorState, OffsetDef)
            End If

            'Get the "Left Width" alignment
            'Err.Clear()
            Dim oLW As WidthOffsetTarget 'Offset target defining the left width

            Try
                oLW = oParamsOffsetTarget.Value("Left Width")
            Catch
                oLW = Nothing
            End Try

            If Not oLW Is Nothing Then
                'Update the left width
                'Err.Clear()
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                                        corridorState.CurrentStation, _
                                                                        oLW, _
                                                                        AlignmentSide.Left, _
                                                                        dLeftWidth, dx, dy) Then
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Left Width", "OverlayWidenMatchSlope2")
                    'leave the current value
                End If

                'Check the value of the left width
                If dLeftWidth > dLeftOffset Then
                    corridorState.RecordError(CorridorError.LogicalNameNotFound, CorridorErrorLevel.Severe, "Alignment defining the left width iCollection on the wrong side!", "OverlayWidenMatchSlope2", True)
                    dLeftWidth = dLeftOffset - WidthDef
                End If
            End If

            'Get the "Right Width" alignment
            'Err.Clear()
            Dim oRW As WidthOffsetTarget 'Offset target defining the left width
            Try
                oRW = oParamsOffsetTarget.Value("Right Width")
            Catch
                oRW = Nothing
            End Try


            If Not oRW Is Nothing Then
                'Update the right width
                'Err.Clear()
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                                        corridorState.CurrentStation, _
                                                                        oRW, _
                                                                        AlignmentSide.Right, _
                                                                        dRightWidth, dx, dy) Then
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Right Width", "OverlayWidenMatchSlope2")
                    'leave the current value
                End If

                'Check the value of the right width
                If dRightWidth < dRightOffset Then
                    corridorState.RecordError(CorridorError.LogicalNameNotFound, CorridorErrorLevel.Severe, "Alignment defining the right width iCollection on the wrong side!", "OverlayWidenMatchSlope2", True)
                    dRightWidth = dRightOffset + WidthDef
                End If
            End If

            dLeftWidth = Abs(dLeftWidth - dLeftOffset)
            dRightWidth = Abs(dRightWidth - dRightOffset)

            'Get the "Existing Surface" surface
            'Err.Clear()
            Try
                oESId = oParamsSurface.Value("Existing Surface")
                oES = tm.GetObject(oESId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Catch
                oES = Nothing
            End Try

            If oES Is Nothing Then
                corridorState.RecordError(CorridorError.LogicalNameNotFound, CorridorErrorLevel.Severe, "Logical Name - 'TargetDTM' can not be found.", "OverlayWidenMatchSlope2", True)
                dSlope = SlopeDef
            Else
                Try
                    'Calculate the slope
                    dSlope = CalculateSlope(corridorState, oES, dLeftOffset, dRightOffset, oAlignment)
                Catch
                End Try
            End If
        Else
            'dLeftOffset = 0#
            'dRightOffset = c_dOverlayWidthDef

            If Utilities.IsProjectUnitsFeet() = True Then
                dLeftOffset = 0.0#
                dRightOffset = 14.0#
            Else
                dLeftOffset = 0.0#
                dRightOffset = 4.2
            End If
        End If 'End of Mode

        Dim oParamDouble As ParamDouble
        Try
            oParamDouble = oParamsDouble.Add("Slope", dSlope)
            oParamDouble.DisplayName = "5880"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        Catch
        End Try

        '---------------------------------------------------------
        ' Create the subassembly points
        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim dOffset As Double
        dOffset = dRightOffset - dLeftOffset

        Dim dStartHorz As Double
        Dim dStartVert As Double

        '---------------------------------------------------------
        ' Calculate the start point for drawing subassembly
        If Not corridorState.Mode = CorridorMode.Layout Then
            oAlignment.PointLocation(corridorState.CurrentStation, dLeftOffset, dx, dy)
            dStartVert = oES.FindElevationAtXY(dx, dy) - oOrigin.Elevation
            dStartHorz = dLeftOffset - oOrigin.Offset
        Else
            dStartHorz = dLeftOffset
            dStartVert = -dOverlayDepth
        End If

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(21) As Double
        Dim dVertArray(21) As Double
        Dim oPointArray(21) As Point     'Points array for the fixed points
        Dim dSuperimposedHorzArray() As Double = Nothing
        Dim dSuperimposedVertArray() As Double = Nothing
        Dim oSuperimposedPntArray() As Point = Nothing  'Points array of the superimposing links

        dHorzArray(0) = dStartHorz
        dVertArray(0) = dStartVert + dOverlayDepth
        dHorzArray(1) = dStartHorz + dOffset
        dVertArray(1) = dVertArray(0) + dOffset * dSlope

        If dOverlayDepth > 0.0# Then
            dHorzArray(2) = dHorzArray(0) - dOverlayDepth / VerticalSlopeDefault
            dVertArray(2) = dVertArray(0) - dOverlayDepth
            dHorzArray(3) = dHorzArray(1) + dOverlayDepth / VerticalSlopeDefault
            dVertArray(3) = dVertArray(1) - dOverlayDepth
        Else
            dHorzArray(2) = dHorzArray(0)
            dVertArray(2) = dVertArray(0)
            dHorzArray(3) = dHorzArray(1)
            dVertArray(3) = dVertArray(1)
        End If

        '-------------------------------------------------------
        ' Get the all points of links superimposed on the surface
        Dim iCount As Integer
        Dim i As Integer
        iCount = -1
        If corridorState.Mode <> CorridorMode.Layout And dOverlayDepth > 0 Then
            Dim oLeftPoint As New PointInMem
            Dim oRightPoint As New PointInMem
            ' added origin point's elevation and offset.
            oLeftPoint.Elevation = dVertArray(3) + oOrigin.Elevation
            oLeftPoint.Offset = dHorzArray(3) + oOrigin.Offset
            oLeftPoint.Station = corridorState.CurrentStation
            oRightPoint.Elevation = dVertArray(2) + oOrigin.Elevation
            oRightPoint.Offset = dHorzArray(2) + oOrigin.Offset
            oRightPoint.Station = corridorState.CurrentStation

            Dim oSectionLinks As SampledSectionLinkCollection
            oSectionLinks = corridorState.SampleSection(oESId, oAlignmentId, oLeftPoint, oRightPoint)
            Dim oSectionLink As SampledSectionLink
            iCount = 0
            For Each oSectionLink In oSectionLinks
                iCount = iCount + 1
            Next
            If iCount > 1 Then
                iCount = iCount - 2
                ReDim dSuperimposedHorzArray(iCount)
                ReDim dSuperimposedVertArray(iCount)
                ReDim oSuperimposedPntArray(iCount)
                i = 0
                For Each oSectionLink In oSectionLinks
                    If i <= iCount Then
                        dSuperimposedHorzArray(i) = oSectionLink.EndPointOffset - oOrigin.Offset
                        dSuperimposedVertArray(i) = oSectionLink.EndPointElevation - oOrigin.Elevation
                        i = i + 1
                    End If
                Next
            Else
                iCount = -1
            End If
        End If

        ' points diagrams
        ' P13----P0------P1------P4
        ' P15---P14/P2--P3/P5----P6       ' P2 is on line P0-P20, it can be anywhere
        ' P17---P16      P7------P8       ' P3 is on line P1-P11, it can be anywhere
        ' P19---P18      P9-----P10
        ' P21---P20      P11-----P12
        dHorzArray(4) = dHorzArray(1) + dRightWidth
        dVertArray(4) = dVertArray(1) + dRightWidth * dSlope
        dHorzArray(5) = dHorzArray(1) + dPave1Depth / VerticalSlopeDefault
        dVertArray(5) = dVertArray(1) - dPave1Depth
        dHorzArray(6) = dHorzArray(4)
        dVertArray(6) = dVertArray(4) - dPave1Depth
        dHorzArray(7) = dHorzArray(5) + dPave2Depth / VerticalSlopeDefault
        dVertArray(7) = dVertArray(5) - dPave2Depth
        dHorzArray(8) = dHorzArray(6)
        dVertArray(8) = dVertArray(6) - dPave2Depth
        dHorzArray(9) = dHorzArray(7) + dBaseDepth / VerticalSlopeDefault
        dVertArray(9) = dVertArray(7) - dBaseDepth
        dHorzArray(10) = dHorzArray(8)
        dVertArray(10) = dVertArray(8) - dBaseDepth
        dHorzArray(11) = dHorzArray(9) + dSubbaseDepth / VerticalSlopeDefault
        dVertArray(11) = dVertArray(9) - dSubbaseDepth
        dHorzArray(12) = dHorzArray(10)
        dVertArray(12) = dVertArray(10) - dSubbaseDepth
        dHorzArray(13) = dHorzArray(0) - dLeftWidth
        dVertArray(13) = dVertArray(0) - dLeftWidth * dSlope
        dHorzArray(14) = dHorzArray(0) - dPave1Depth / VerticalSlopeDefault
        dVertArray(14) = dVertArray(0) - dPave1Depth
        dHorzArray(15) = dHorzArray(13)
        dVertArray(15) = dVertArray(13) - dPave1Depth
        dHorzArray(16) = dHorzArray(14) - dPave2Depth / VerticalSlopeDefault
        dVertArray(16) = dVertArray(14) - dPave2Depth
        dHorzArray(17) = dHorzArray(15)
        dVertArray(17) = dVertArray(15) - dPave2Depth
        dHorzArray(18) = dHorzArray(16) - dBaseDepth / VerticalSlopeDefault
        dVertArray(18) = dVertArray(16) - dBaseDepth
        dHorzArray(19) = dHorzArray(17)
        dVertArray(19) = dVertArray(17) - dBaseDepth
        dHorzArray(20) = dHorzArray(18) - dSubbaseDepth / VerticalSlopeDefault
        dVertArray(20) = dVertArray(18) - dSubbaseDepth
        dHorzArray(21) = dHorzArray(19)
        dVertArray(21) = dVertArray(19) - dSubbaseDepth

        'Define codes for points and links
        Dim sPointCodesArray(0 To 22, 0) As String
        Dim sLinkCodesArray(0 To 7, 0 To 1) As String
        Dim sShapeCodesArray(0 To 5) As String

        'Fill the codes
        FillCodesFromTable(sPointCodesArray, sLinkCodesArray, sShapeCodesArray)

        'Add points
        For i = 0 To 21
            If dPave1Depth = 0.0# And (i = 5 Or i = 6 Or i = 14 Or i = 15) Then
                'Do not add the point6/7/14/15, if depth of Pave1 is 0.
            ElseIf dPave2Depth = 0.0# And (i = 7 Or i = 8 Or i = 16 Or i = 17) Then
                'Do not add the point8/9/16/17, if depth of Pave2 is 0.
            Else
                oPointArray(i) = corridorPoints.Add(dHorzArray(i), dVertArray(i), sPointCodesArray(i + 1, 0))
            End If
        Next i

        If corridorState.Mode <> CorridorMode.Layout And iCount > -1 Then
            For i = 0 To UBound(oSuperimposedPntArray)
                oSuperimposedPntArray(i) = corridorPoints.Add(dSuperimposedHorzArray(i), dSuperimposedVertArray(i), "")
            Next i
        End If

        '---------------------------------------------------------
        ' Create the subassembly links
        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkPntArray(1) As Point
        Dim oLinkArray(37) As Link             'The fixed links array
        Dim oSuperimposedLnkArray() As Link = Nothing   'The superimposing links array

        If dOverlayDepth <> 0.0# Then
            oLinkPntArray(0) = oPointArray(0)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(0) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(0).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(0).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If

            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(3)
            oLinkArray(1) = oCorridorLinks.Add(oLinkPntArray, "")

            If (corridorState.Mode <> CorridorMode.Layout) And (iCount > -1) Then
                ReDim oSuperimposedLnkArray(iCount)
                oLinkPntArray(0) = oPointArray(3)
                oLinkPntArray(1) = oSuperimposedPntArray(0)
                oLinkArray(2) = oCorridorLinks.Add(oLinkPntArray, "")
                ' if the length of the link is 0, do not add codes to it.
                If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
                Else
                    oLinkArray(2).Codes.TryAdd(sLinkCodesArray(2, 0))
                End If
                For i = 0 To iCount - 1
                    oLinkPntArray(0) = oSuperimposedPntArray(i)
                    oLinkPntArray(1) = oSuperimposedPntArray(i + 1)
                    oSuperimposedLnkArray(i) = oCorridorLinks.Add(oLinkPntArray, "")
                    ' if the length of the link is 0, do not add codes to it.
                    If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
                    Else
                        oSuperimposedLnkArray(i).Codes.TryAdd(sLinkCodesArray(2, 0))
                    End If
                Next i
                oLinkPntArray(0) = oSuperimposedPntArray(iCount)
                oLinkPntArray(1) = oPointArray(2)
                oSuperimposedLnkArray(iCount) = oCorridorLinks.Add(oLinkPntArray, "")
                ' if the length of the link is 0, do not add codes to it.
                If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
                Else
                    oSuperimposedLnkArray(iCount).Codes.TryAdd(sLinkCodesArray(2, 0))
                End If
            Else
                oLinkPntArray(0) = oPointArray(3)
                oLinkPntArray(1) = oPointArray(2)
                oLinkArray(2) = oCorridorLinks.Add(oLinkPntArray, "")
                ' if the length of the link is 0, do not add codes to it.
                If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
                Else
                    oLinkArray(2).Codes.TryAdd(sLinkCodesArray(2, 0))
                End If
            End If

            oLinkPntArray(0) = oPointArray(2)
            oLinkPntArray(1) = oPointArray(0)
            oLinkArray(3) = oCorridorLinks.Add(oLinkPntArray, "")
        ElseIf corridorState.Mode = CorridorMode.Layout Then
            oLinkPntArray(0) = oPointArray(0)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(0) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(0).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(0).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If
        End If

        '-----------------------------------------------
        ' Add the links of the right side
        If dPave1Depth = 0.0# And dPave2Depth = 0.0# Then
            'Without Pave1 and Pave2
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(12) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(12).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(12).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(13) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(14) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(14).Codes.TryAdd(sLinkCodesArray(5, 0))
            End If

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(15) = oCorridorLinks.Add(oLinkPntArray, "")
        ElseIf dPave1Depth = 0.0# Then
            'Just Pave2, without Pave1
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(8) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(8).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(8).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(9) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(10) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(10).Codes.TryAdd(sLinkCodesArray(4, 0))
            End If

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(11) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(12) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(13) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(14) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(14).Codes.TryAdd(sLinkCodesArray(5, 0))
            End If

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(15) = oCorridorLinks.Add(oLinkPntArray, "")
        ElseIf dPave2Depth = 0.0# Then
            'Just Pave1, without Pave2
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(4) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(4).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(4).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(6).Codes.TryAdd(sLinkCodesArray(3, 0))
            End If

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(7) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(12) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(13) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(14) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(14).Codes.TryAdd(sLinkCodesArray(5, 0))
            End If

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(15) = oCorridorLinks.Add(oLinkPntArray, "")
        Else
            'With Pave1 and Pave2
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(4) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(4).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(4).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(6).Codes.TryAdd(sLinkCodesArray(3, 0))
            End If

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(7) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(8) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(9) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(10) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(10).Codes.TryAdd(sLinkCodesArray(4, 0))
            End If

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(11) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(12) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(13) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(14) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(14).Codes.TryAdd(sLinkCodesArray(5, 0))
            End If

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(15) = oCorridorLinks.Add(oLinkPntArray, "")
        End If

        oLinkPntArray(0) = oPointArray(9)
        oLinkPntArray(1) = oPointArray(10)
        oLinkArray(16) = oCorridorLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(10)
        oLinkPntArray(1) = oPointArray(12)
        oLinkArray(17) = oCorridorLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(12)
        oLinkPntArray(1) = oPointArray(11)
        oLinkArray(18) = oCorridorLinks.Add(oLinkPntArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
        Else
            oLinkArray(18).Codes.TryAdd(sLinkCodesArray(6, 0))
            oLinkArray(18).Codes.TryAdd(sLinkCodesArray(6, 1))
        End If

        oLinkPntArray(0) = oPointArray(11)
        oLinkPntArray(1) = oPointArray(9)
        oLinkArray(19) = oCorridorLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(3)
        oLinkPntArray(1) = oPointArray(11)
        oLinkArray(20) = oCorridorLinks.Add(oLinkPntArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
        Else
            oLinkArray(20).Codes.TryAdd(sLinkCodesArray(7, 0))
        End If

        '---------------------------------------------------------
        ' Add the links of the left side
        If dPave1Depth = 0.0# And dPave2Depth = 0.0# Then
            'Without Pave1 and Pave2
            oLinkPntArray(0) = oPointArray(13)
            oLinkPntArray(1) = oPointArray(0)
            oLinkArray(29) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(29).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(29).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If

            oLinkPntArray(0) = oPointArray(0)
            oLinkPntArray(1) = oPointArray(18)
            oLinkArray(30) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(18)
            oLinkPntArray(1) = oPointArray(19)
            oLinkArray(31) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(31).Codes.TryAdd(sLinkCodesArray(5, 0))
            End If

            oLinkPntArray(0) = oPointArray(19)
            oLinkPntArray(1) = oPointArray(13)
            oLinkArray(32) = oCorridorLinks.Add(oLinkPntArray, "")
        ElseIf dPave1Depth = 0.0# Then
            'Just Pave2, without Pave1
            oLinkPntArray(0) = oPointArray(13)
            oLinkPntArray(1) = oPointArray(0)
            oLinkArray(25) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(25).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(25).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If

            oLinkPntArray(0) = oPointArray(0)
            oLinkPntArray(1) = oPointArray(16)
            oLinkArray(26) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(16)
            oLinkPntArray(1) = oPointArray(17)
            oLinkArray(27) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(27).Codes.TryAdd(sLinkCodesArray(4, 0))
            End If

            oLinkPntArray(0) = oPointArray(17)
            oLinkPntArray(1) = oPointArray(13)
            oLinkArray(28) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(17)
            oLinkPntArray(1) = oPointArray(16)
            oLinkArray(29) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(16)
            oLinkPntArray(1) = oPointArray(18)
            oLinkArray(30) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(18)
            oLinkPntArray(1) = oPointArray(19)
            oLinkArray(31) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(31).Codes.TryAdd(sLinkCodesArray(5, 0))
            End If

            oLinkPntArray(0) = oPointArray(19)
            oLinkPntArray(1) = oPointArray(17)
            oLinkArray(32) = oCorridorLinks.Add(oLinkPntArray, "")
        ElseIf dPave2Depth = 0.0# Then
            'Just Pave1, without Pave2
            oLinkPntArray(0) = oPointArray(13)
            oLinkPntArray(1) = oPointArray(0)
            oLinkArray(21) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(21).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(21).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If

            oLinkPntArray(0) = oPointArray(0)
            oLinkPntArray(1) = oPointArray(14)
            oLinkArray(22) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(14)
            oLinkPntArray(1) = oPointArray(15)
            oLinkArray(23) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(23).Codes.TryAdd(sLinkCodesArray(3, 0))
            End If

            oLinkPntArray(0) = oPointArray(15)
            oLinkPntArray(1) = oPointArray(13)
            oLinkArray(24) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(15)
            oLinkPntArray(1) = oPointArray(14)
            oLinkArray(29) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(14)
            oLinkPntArray(1) = oPointArray(18)
            oLinkArray(30) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(18)
            oLinkPntArray(1) = oPointArray(19)
            oLinkArray(31) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(31).Codes.TryAdd(sLinkCodesArray(5, 0))
            End If

            oLinkPntArray(0) = oPointArray(19)
            oLinkPntArray(1) = oPointArray(15)
            oLinkArray(32) = oCorridorLinks.Add(oLinkPntArray, "")
        Else
            oLinkPntArray(0) = oPointArray(13)
            oLinkPntArray(1) = oPointArray(0)
            oLinkArray(21) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(21).Codes.TryAdd(sLinkCodesArray(1, 0))
                oLinkArray(21).Codes.TryAdd(sLinkCodesArray(1, 1))
            End If

            oLinkPntArray(0) = oPointArray(0)
            oLinkPntArray(1) = oPointArray(14)
            oLinkArray(22) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(14)
            oLinkPntArray(1) = oPointArray(15)
            oLinkArray(23) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(23).Codes.TryAdd(sLinkCodesArray(3, 0))
            End If

            oLinkPntArray(0) = oPointArray(15)
            oLinkPntArray(1) = oPointArray(13)
            oLinkArray(24) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(15)
            oLinkPntArray(1) = oPointArray(14)
            oLinkArray(25) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(14)
            oLinkPntArray(1) = oPointArray(16)
            oLinkArray(26) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(16)
            oLinkPntArray(1) = oPointArray(17)
            oLinkArray(27) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(27).Codes.TryAdd(sLinkCodesArray(4, 0))
            End If

            oLinkPntArray(0) = oPointArray(17)
            oLinkPntArray(1) = oPointArray(15)
            oLinkArray(28) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(17)
            oLinkPntArray(1) = oPointArray(16)
            oLinkArray(29) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(16)
            oLinkPntArray(1) = oPointArray(18)
            oLinkArray(30) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(18)
            oLinkPntArray(1) = oPointArray(19)
            oLinkArray(31) = oCorridorLinks.Add(oLinkPntArray, "")
            ' if the length of the link is 0, do not add codes to it.
            If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
            Else
                oLinkArray(31).Codes.TryAdd(sLinkCodesArray(5, 0))
            End If

            oLinkPntArray(0) = oPointArray(19)
            oLinkPntArray(1) = oPointArray(17)
            oLinkArray(32) = oCorridorLinks.Add(oLinkPntArray, "")
        End If

        oLinkPntArray(0) = oPointArray(19)
        oLinkPntArray(1) = oPointArray(18)
        oLinkArray(33) = oCorridorLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(18)
        oLinkPntArray(1) = oPointArray(20)
        oLinkArray(34) = oCorridorLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(20)
        oLinkPntArray(1) = oPointArray(21)
        oLinkArray(35) = oCorridorLinks.Add(oLinkPntArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
        Else
            oLinkArray(35).Codes.TryAdd(sLinkCodesArray(6, 0))
            oLinkArray(35).Codes.TryAdd(sLinkCodesArray(6, 1))
        End If

        oLinkPntArray(0) = oPointArray(21)
        oLinkPntArray(1) = oPointArray(19)
        oLinkArray(36) = oCorridorLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(2)
        oLinkPntArray(1) = oPointArray(20)
        oLinkArray(37) = oCorridorLinks.Add(oLinkPntArray, "")
        ' if the length of the link is 0, do not add codes to it.
        If oLinkPntArray(0).Elevation = oLinkPntArray(1).Elevation And oLinkPntArray(0).Offset = oLinkPntArray(1).Offset Then
        Else
            oLinkArray(37).Codes.TryAdd(sLinkCodesArray(7, 0))
        End If

        '---------------------------------------------------------
        ' Create the subassembly shapes
        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oShapeArray(8) As Autodesk.Civil.DatabaseServices.Shape
        Dim oShapeLnkArray(3) As Link      'The fixed links
        Dim oOverlayLnkArray() As Link     'The superimposing links

        If dOverlayDepth > 0.0# Then
            If (corridorState.Mode <> CorridorMode.Layout) And (iCount > -1) Then
                ReDim oOverlayLnkArray(iCount + 4)
                oOverlayLnkArray(0) = oLinkArray(0)
                oOverlayLnkArray(1) = oLinkArray(1)
                oOverlayLnkArray(2) = oLinkArray(2)
                For i = 0 To iCount
                    oOverlayLnkArray(i + 3) = oSuperimposedLnkArray(i)
                Next i
                oOverlayLnkArray(iCount + 4) = oLinkArray(3)
                oShapeArray(0) = corridorShapes.Add(oOverlayLnkArray, sShapeCodesArray(1))
            Else
                oShapeLnkArray(0) = oLinkArray(0)
                oShapeLnkArray(1) = oLinkArray(1)
                oShapeLnkArray(2) = oLinkArray(2)
                oShapeLnkArray(3) = oLinkArray(3)
                oShapeArray(0) = corridorShapes.Add(oShapeLnkArray, sShapeCodesArray(1))
            End If
        End If

        '------------------------------------------------
        ' Surfaces of the right side
        If dPave1Depth <> 0.0# Then
            oShapeLnkArray(0) = oLinkArray(4)
            oShapeLnkArray(1) = oLinkArray(5)
            oShapeLnkArray(2) = oLinkArray(6)
            oShapeLnkArray(3) = oLinkArray(7)
            oShapeArray(1) = corridorShapes.Add(oShapeLnkArray, sShapeCodesArray(2))
        End If

        If dPave2Depth <> 0.0# Then
            oShapeLnkArray(0) = oLinkArray(8)
            oShapeLnkArray(1) = oLinkArray(9)
            oShapeLnkArray(2) = oLinkArray(10)
            oShapeLnkArray(3) = oLinkArray(11)
            oShapeArray(2) = corridorShapes.Add(oShapeLnkArray, sShapeCodesArray(3))
        End If

        oShapeLnkArray(0) = oLinkArray(12)
        oShapeLnkArray(1) = oLinkArray(13)
        oShapeLnkArray(2) = oLinkArray(14)
        oShapeLnkArray(3) = oLinkArray(15)
        oShapeArray(3) = corridorShapes.Add(oShapeLnkArray, sShapeCodesArray(4))

        oShapeLnkArray(0) = oLinkArray(16)
        oShapeLnkArray(1) = oLinkArray(17)
        oShapeLnkArray(2) = oLinkArray(18)
        oShapeLnkArray(3) = oLinkArray(19)
        oShapeArray(4) = corridorShapes.Add(oShapeLnkArray, sShapeCodesArray(5))

        '-------------------------------------------------
        ' Surfaces of the left side
        If dPave1Depth <> 0.0# Then
            oShapeLnkArray(0) = oLinkArray(21)
            oShapeLnkArray(1) = oLinkArray(22)
            oShapeLnkArray(2) = oLinkArray(23)
            oShapeLnkArray(3) = oLinkArray(24)
            oShapeArray(5) = corridorShapes.Add(oShapeLnkArray, sShapeCodesArray(2))
        End If

        If dPave2Depth <> 0.0# Then
            oShapeLnkArray(0) = oLinkArray(25)
            oShapeLnkArray(1) = oLinkArray(26)
            oShapeLnkArray(2) = oLinkArray(27)
            oShapeLnkArray(3) = oLinkArray(28)
            oShapeArray(6) = corridorShapes.Add(oShapeLnkArray, sShapeCodesArray(3))
        End If

        oShapeLnkArray(0) = oLinkArray(29)
        oShapeLnkArray(1) = oLinkArray(30)
        oShapeLnkArray(2) = oLinkArray(31)
        oShapeLnkArray(3) = oLinkArray(32)
        oShapeArray(7) = corridorShapes.Add(oShapeLnkArray, sShapeCodesArray(4))

        oShapeLnkArray(0) = oLinkArray(33)
        oShapeLnkArray(1) = oLinkArray(34)
        oShapeLnkArray(2) = oLinkArray(35)
        oShapeLnkArray(3) = oLinkArray(36)
        oShapeArray(8) = corridorShapes.Add(oShapeLnkArray, sShapeCodesArray(5))

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("LeftOffset", dLeftOffset)
        oParamsDouble.Add("RightOffset", dRightOffset)
        oParamsDouble.Add("OverlayDepth", dOverlayDepth)
        oParamsDouble.Add("LeftWidth", Math.Abs(dLeftWidth))
        oParamsDouble.Add("RightWidth", Math.Abs(dRightWidth))
        oParamsDouble.Add("Pave1Depth", dPave1Depth)
        oParamsDouble.Add("Pave2Depth", dPave2Depth)
        oParamsDouble.Add("BaseDepth", dBaseDepth)
        oParamsDouble.Add("SubbaseDepth", dSubbaseDepth)

    End Sub

    '------------------------------------------------
    ' Calculate the slope by the existing surface
    Private Function CalculateSlope(ByVal corridorState As CorridorState, ByVal oSurface As Autodesk.Civil.DatabaseServices.surface, ByVal dLeftOffset As Double, ByVal dRightOffset As Double, ByVal oAlignment As Alignment) As Double
        Dim dx As Double
        Dim dy As Double

        '*********************************************************
        'On Error GoTo ErrHandler

        'Get the coordiate of origin
        oAlignment.PointLocation(corridorState.CurrentStation, dLeftOffset, dx, dy)
        Dim dElevationLeft As Double
        dElevationLeft = oSurface.FindElevationAtXY(dx, dy)
        oAlignment.PointLocation(corridorState.CurrentStation, dRightOffset, dx, dy)
        Dim dElevationRight As Double
        dElevationRight = oSurface.FindElevationAtXY(dx, dy)
        Dim dWd As Double
        dWd = dRightOffset - dLeftOffset
        Dim dHt As Double
        dHt = dElevationRight - dElevationLeft
        If dWd <> 0.0# Then
            CalculateSlope = dHt / dWd
        Else
            'The slope is infinite
            CalculateSlope = 0.0#
        End If

    End Function


    '--------------------------------------------------
    ' Fill the codes of points/links/shapes
    Private Sub FillCodesFromTable(ByVal sPointCodesArray(,) As String, ByVal sLinkCodesArray(,) As String, ByVal sShapeCodesArray() As String)
        'Check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)
        'If Not g_AllCodes.g_bCodesStructureFilled Then
        '    FillCodeStructure()
        'End If

        'Define the code names of point
        Dim j As Integer
        For j = 1 To 22
            sPointCodesArray(j, 0) = ""
        Next j
        sPointCodesArray(5, 0) = Codes.ETW.Code
        sPointCodesArray(7, 0) = Codes.ETWPave1.Code
        sPointCodesArray(9, 0) = Codes.ETWPave2.Code
        sPointCodesArray(11, 0) = Codes.ETWBase.Code
        sPointCodesArray(13, 0) = Codes.ETWSub.Code
        sPointCodesArray(14, 0) = Codes.ETW.Code
        sPointCodesArray(16, 0) = Codes.ETWPave1.Code
        sPointCodesArray(18, 0) = Codes.ETWPave2.Code
        sPointCodesArray(20, 0) = Codes.ETWBase.Code
        sPointCodesArray(22, 0) = Codes.ETWSub.Code

        sLinkCodesArray(1, 0) = Codes.Top.Code
        sLinkCodesArray(1, 1) = Codes.Pave.Code
        sLinkCodesArray(2, 0) = Codes.Overlay.Code
        sLinkCodesArray(3, 0) = Codes.Pave1.Code
        sLinkCodesArray(4, 0) = Codes.Pave2.Code
        sLinkCodesArray(5, 0) = Codes.Base.Code
        sLinkCodesArray(6, 0) = Codes.SubBase.Code
        sLinkCodesArray(6, 1) = Codes.Datum.Code
        sLinkCodesArray(7, 0) = Codes.Datum.Code

        sShapeCodesArray(1) = Codes.Overlay.Code
        sShapeCodesArray(2) = Codes.Pave1.Code
        sShapeCodesArray(3) = Codes.Pave2.Code
        sShapeCodesArray(4) = Codes.Base.Code
        sShapeCodesArray(5) = Codes.SubBase.Code

    End Sub
End Class
