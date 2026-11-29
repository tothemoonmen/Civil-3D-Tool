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


Public Class OverlayWidenMatchSlope1
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    ' Name: OverlayWidenMatchSlope1
    '
    ' Description: OverlayWidenMatchSlope1 subassembly is used to overlay one side
    '              of an existing road, and add one or more travel lanes to the
    '              edge while matching the existing lane slopes.
    '
    ' Logical Names: Name                  Type      Optional   Default value    Description
    '                -------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                Existing Surface      Surface   no         none             Surface defining the existing road
    '                Sample Point          Alignment yes        none             Alignment defining the offset of the sample point at each station along the corridor
    '                Insert Point          Alignment yes        none             Alignment defining the offset of the insert point at each station along the corridor
    '                Width                 Alignment yes        none             Alignment defining the offset of the widening lane's edge-of-traveled-way at each station along the corridor
    '
    ' Parameters: Name          Type     Optional   Default Value    Description
    '             ----------------------------------------------------------------------------------------------------------
    '             SampleOffset  double   yes        0.0              Offset of the Sample Point
    '             InsertOffset  double   yes        0.0              Offset of the Insert Point
    '             OverlayDepth  double   yes        0.3              Depth of the overlay above the existing finish grade
    '             Width         double   yes        12.0             Width of the widening lane
    '             Pave1Depth    double   no         0.083            Depth between finish grade and Pave1
    '             Pave2Depth    double   no         0.083            Depth between Pave1 and Pave2
    '             BaseDepth     double   no         0.500            Depth between Pave2 and Base
    '             SubbaseDepth  double   no         1.000            Depth between the subbase and the top of the base layer
    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const OffsetDef = 0.0#
    Private Const OverlayDepthDef = 0.3
    Private Const WidthDef = 12.0#
    Private Const PaveDepthDef = 0.083
    Private Const BaseDepthDef = 0.5
    Private Const SubbaseDepthDef = 1.0#
    Private Const SlopeDef = -0.02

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
        oParamLong.DisplayName = "5790"

        oParamLong = oParamsLong.Add("Sample Point", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5791"

        oParamLong = oParamsLong.Add("Insert Point", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5792"

        oParamLong = oParamsLong.Add("Width", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "5793"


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
        oParamsDouble.Add("SampleOffset", OffsetDef)
        oParamsDouble.Add("InsertOffset", OffsetDef)
        oParamsDouble.Add("OverlayDepth", OverlayDepthDef)
        oParamsDouble.Add("Width", WidthDef)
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
        oParam.DisplayName = "5780"
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.Output
        End If

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the OverlayWidenMatchSlope1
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
        ' Get OverlayWidenMatchSlope1 dimensions

        '---------------------------------------------------------
        ' Declare a variant used to get the value of parameters
        'Dim vParam As Object

        Dim dSampleOffset As Double
        Try
            dSampleOffset = oParamsDouble.Value("SampleOffset")
        Catch
            dSampleOffset = OffsetDef
        End Try

        Dim dInsertOffset As Double
        Try
            dInsertOffset = oParamsDouble.Value("InsertOffset")
        Catch
            dInsertOffset = OffsetDef
        End Try


        Dim dOverlayDepth As Double
        Try
            dOverlayDepth = oParamsDouble.Value("OverlayDepth")
        Catch
            dOverlayDepth = OverlayDepthDef
        End Try


        If dOverlayDepth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Overlay Depth", "OverlayWidenMatchSlope1")
            dOverlayDepth = OverlayDepthDef
        End If

        Dim dWidth As Double
        Try
            dWidth = oParamsDouble.Value("Width")
        Catch
            dWidth = WidthDef
        End Try

        If dWidth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Width", "OverlayWidenMatchSlope1")
            dWidth = WidthDef
        End If

        Dim dPave1Depth As Double
        Try
            dPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            dPave1Depth = PaveDepthDef
        End Try


        If dPave1Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1 Depth", "OverlayWidenMatchSlope1")
            dPave1Depth = PaveDepthDef
        End If

        Dim dPave2Depth As Double
        Try
            dPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            dPave2Depth = PaveDepthDef
        End Try

        If dPave2Depth < 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2 Depth", "OverlayWidenMatchSlope1")
            dPave2Depth = PaveDepthDef
        End If

        Dim dBaseDepth As Double
        Try
            dBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            dBaseDepth = BaseDepthDef
        End Try


        If dBaseDepth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Base Depth", "OverlayWidenMatchSlope1")
            dBaseDepth = BaseDepthDef
        End If

        Dim dSubbaseDepth As Double
        Try
            dSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            dSubbaseDepth = SubbaseDepthDef
        End Try


        If dSubbaseDepth <= 0.0# Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Subbase Depth", "OverlayWidenMatchSlope1")
            dSubbaseDepth = SubbaseDepthDef
        End If

        ' Get alignment we're currently working from
        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        '----------------------------------------------------------------------------
        ' adjust offset to main baseline if it is in fixed offset baseline
        dSampleOffset = Utilities.AdjustOffset(corridorState, dSampleOffset)
        dInsertOffset = Utilities.AdjustOffset(corridorState, dInsertOffset)

        '---------------------------------------------------------
        ' Update the values of parameters when it isn't in layout mode
        ' The value user input would be overwriten by the following code
        Dim dSlope As Double
        Dim dx As Double    'X
        Dim dy As Double    'Y
        Dim oES As Autodesk.Civil.DatabaseServices.surface = Nothing
        Dim oESId As ObjectId
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        dSlope = SlopeDef
        If Not corridorState.Mode = CorridorMode.Layout Then
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

            'Get the "Sample Point" alignment
            Dim oSPOOffsetTarget As WidthOffsetTarget = Nothing

            Try
                oSPOOffsetTarget = oParamsOffsetTarget.Value("Sample Point")
            Catch
                oSPOOffsetTarget = Nothing
            End Try

            If Not oSPOOffsetTarget Is Nothing Then
                'Update the left insert point offset
                'Err.Clear()
                'Fix defect#880023.
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oSPOOffsetTarget, dSampleOffset, dXOnTarget, dYOnTarget) Then
                    'reportwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Sample Point", "OverlayWidenMatchSlope1")
                    'using default input value
                End If
            End If

            'Get the "Insert Point" alignment
            'Err.Clear()
            Dim oIPOOffsetTarget As WidthOffsetTarget = Nothing
            Try
                oIPOOffsetTarget = oParamsOffsetTarget.Value("Insert Point")
            Catch
                oIPOOffsetTarget = Nothing
            End Try

            If Not oIPOOffsetTarget Is Nothing Then
                'Update the right insert point offset
                'Err.Clear()
                'Fix defect#880023.
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oIPOOffsetTarget, dInsertOffset, dXOnTarget, dYOnTarget) Then
                    'reportwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Insert Point", "OverlayWidenMatchSlope1")
                    'using default input value
                End If
            End If

            'Get the "Width" alignment
            'Err.Clear()
            Dim oWDOffsetTarget As WidthOffsetTarget = Nothing
            Try
                oWDOffsetTarget = oParamsOffsetTarget.Value("Width")
            Catch
                oWDOffsetTarget = Nothing
            End Try

            If Not oWDOffsetTarget Is Nothing Then
                'Update the left width.
                'Err.Clear()
                'Fix defect#880023.
                If False = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oWDOffsetTarget, dWidth, dXOnTarget, dYOnTarget) Then
                    'reportwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Width", "OverlayWidenMatchSlope1")
                    'using default input value
                End If

                If (dInsertOffset >= dSampleOffset And dWidth >= dInsertOffset) Or _
                    (dInsertOffset <= dSampleOffset And dWidth <= dInsertOffset) Then
                    dWidth = dWidth - dInsertOffset
                Else
                    Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Alignment is on the wrong side!", "OverlayWidenMatchSlope1")
                    dWidth = WidthDef
                End If
            End If

            'Get the "Existing Surface" surface
            'Err.Clear()
            Try
                oESId = oParamsSurface.Value("Existing Surface") 'The superimposed surface
                oES = HostApplicationServices.WorkingDatabase.TransactionManager.GetObject(oESId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                'Calculate the slope
                dSlope = CalculateSlope(corridorState, oES, dSampleOffset, dInsertOffset, oAlignment)
            Catch
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Existing Surface", "OverlayWidenMatchSlope1")
                dSlope = SlopeDef
            End Try
        Else

            ' which side was the sa at?
            Dim dSide As Integer
            dSide = IIf(dInsertOffset >= dSampleOffset, 1.0#, -1.0#)
            'In layout mode the subassembly is attached to any convenient point.  The overlay layer is shown at
            'a uniform depth for a width of 3.6 meters or 12 ft at a slope of -2%.
            If Utilities.IsProjectUnitsFeet() = True Then
                dSampleOffset = 0.0#
                dInsertOffset = 12.0# * dSide  ' adjusted offset according to side.
            Else
                dSampleOffset = 0.0#
                dInsertOffset = 3.6 * dSide
            End If
        End If 'End of Mode


        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Slope", dSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "5780"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        '---------------------------------------------------------
        ' Create the subassembly points
        '*********************************************************
        'On Error GoTo ErrorHandler

        Dim dRight As Double
        dRight = 1.0#
        If dSampleOffset > dInsertOffset Then
            dRight = -1.0#
        ElseIf dSampleOffset = dInsertOffset Then
            If dWidth < 0 Then
                dRight = -1.0#
            End If
        End If

        dWidth = Abs(dWidth)

        Dim dOffset As Double
        dOffset = dInsertOffset - dSampleOffset

        Dim dStartHorz As Double
        Dim dStartVert As Double

        '---------------------------------------------------
        ' Calculate the start point for drawing subassembly
        If Not corridorState.Mode = CorridorMode.Layout Then
            oAlignment.PointLocation(corridorState.CurrentStation, dSampleOffset, dx, dy)
            dStartVert = oES.FindElevationAtXY(dx, dy) - oOrigin.Elevation
            dStartHorz = dSampleOffset - oOrigin.Offset
        Else
            dStartHorz = dSampleOffset
            dStartVert = -dOverlayDepth
        End If

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(12) As Double
        Dim dVertArray(12) As Double
        Dim oPointArray(12) As Point             'The fixed points

        Dim dSuperimposedHorzArray() As Double = Nothing
        Dim dSuperimposedVertArray() As Double = Nothing
        Dim oSuperimposedPntArray() As Point = Nothing   'The points of the superimposing links

        dHorzArray(0) = dStartHorz
        dVertArray(0) = dStartVert + dOverlayDepth
        dHorzArray(1) = dStartHorz + dOffset
        dVertArray(1) = dVertArray(0) + Abs(dOffset) * dSlope

        If dOverlayDepth > 0.0# Then
            dHorzArray(2) = dHorzArray(1) + dRight * dOverlayDepth / VerticalSlopeDefault
            dVertArray(2) = dVertArray(1) - dOverlayDepth
            dHorzArray(3) = dHorzArray(0)
            dVertArray(3) = dVertArray(0) - dOverlayDepth
        Else
            dHorzArray(2) = dHorzArray(1)
            dVertArray(2) = dVertArray(1)
            dHorzArray(3) = dHorzArray(0)
            dVertArray(3) = dVertArray(0)
        End If

        '-------------------------------------------------------
        ' Get the all points of links superimposed on the surface
        Dim iCount As Integer
        Dim i As Integer    'Counter
        iCount = -1
        If corridorState.Mode <> CorridorMode.Layout And dOverlayDepth > 0 Then
            Dim oPointInsert As New PointInMem
            Dim oPointSample As New PointInMem
            ' added origin point's elevation and offset.
            oPointInsert.Elevation = dVertArray(2) + oOrigin.Elevation
            oPointInsert.Offset = dHorzArray(2) + oOrigin.Offset
            oPointInsert.Station = corridorState.CurrentStation
            oPointSample.Elevation = dVertArray(3) + oOrigin.Elevation
            oPointSample.Offset = dHorzArray(3) + oOrigin.Offset
            oPointSample.Station = corridorState.CurrentStation

            Dim oSectionLinks As SampledSectionLinkCollection
            oSectionLinks = corridorState.SampleSection(oESId, oAlignmentId, oPointInsert, oPointSample)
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
        ' P0----P1------P4
        ' P3---P2/P6----P5       ' P2 is on line P1-P11, it can be anywhere
        '       P7------P8
        '       P10-----P9
        '       P11-----P12
        dHorzArray(4) = dHorzArray(1) + dWidth * dRight
        dVertArray(4) = dVertArray(1) + Abs(dWidth * dRight) * dSlope
        dHorzArray(5) = dHorzArray(4)
        dVertArray(5) = dVertArray(4) - dPave1Depth
        dHorzArray(6) = dHorzArray(1) + dRight * dPave1Depth / VerticalSlopeDefault
        dVertArray(6) = dVertArray(1) - dPave1Depth
        dHorzArray(7) = dHorzArray(6) + dRight * dPave2Depth / VerticalSlopeDefault
        dVertArray(7) = dVertArray(6) - dPave2Depth
        dHorzArray(8) = dHorzArray(5)
        dVertArray(8) = dVertArray(5) - dPave2Depth
        dHorzArray(9) = dHorzArray(8)
        dVertArray(9) = dVertArray(8) - dBaseDepth
        dHorzArray(10) = dHorzArray(7) + dRight * dBaseDepth / VerticalSlopeDefault
        dVertArray(10) = dVertArray(7) - dBaseDepth
        dHorzArray(11) = dHorzArray(10) + dRight * dSubbaseDepth / VerticalSlopeDefault
        dVertArray(11) = dVertArray(10) - dSubbaseDepth
        dHorzArray(12) = dHorzArray(9)
        dVertArray(12) = dVertArray(9) - dSubbaseDepth

        'Define codes for points and links
        Dim sPointCodesArray(0 To 13, 0) As String
        Dim sLinkCodesArray(0 To 7, 0 To 1) As String
        Dim sShapeCodesArray(0 To 5) As String

        'Fill the codes
        FillCodesFromTable(sPointCodesArray, sLinkCodesArray, sShapeCodesArray)

        'Add the points
        For i = 0 To 12
            If dPave1Depth = 0 And (i = 5 Or i = 6) Then
                'Do not add the point6/7, if depth of Pave1 is 0.
            ElseIf dPave2Depth = 0 And (i = 7 Or i = 8) Then
                'Do not add the point8/9, if depth of Pave2 is 0.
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
        Dim oLinkArray(20) As Link             'The fixed links
        Dim oSuperimposedLnkArray() As Link = Nothing    'The superimposing links

        If dOverlayDepth <> 0.0# Then
            oLinkPntArray(0) = oPointArray(0)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(0) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(0).Codes.TryAdd(sLinkCodesArray(1, 1))

            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(2)
            oLinkArray(1) = oCorridorLinks.Add(oLinkPntArray, "")

            If (corridorState.Mode <> CorridorMode.Layout) And (iCount > -1) Then
                '---------------------------------------------------------
                ' Draw the superimposing links
                ReDim oSuperimposedLnkArray(iCount)
                oLinkPntArray(0) = oPointArray(2)
                oLinkPntArray(1) = oSuperimposedPntArray(0)
                oLinkArray(2) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(2, 0))
                For i = 0 To iCount - 1
                    oLinkPntArray(0) = oSuperimposedPntArray(i)
                    oLinkPntArray(1) = oSuperimposedPntArray(i + 1)
                    oSuperimposedLnkArray(i) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(2, 0))
                Next i
                oLinkPntArray(0) = oSuperimposedPntArray(iCount)
                oLinkPntArray(1) = oPointArray(3)
                oSuperimposedLnkArray(iCount) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(2, 0))
            Else
                oLinkPntArray(0) = oPointArray(2)
                oLinkPntArray(1) = oPointArray(3)
                oLinkArray(2) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(2, 0))
            End If

            oLinkPntArray(0) = oPointArray(3)
            oLinkPntArray(1) = oPointArray(0)
            oLinkArray(3) = oCorridorLinks.Add(oLinkPntArray, "")

        ElseIf corridorState.Mode = CorridorMode.Layout Then
            oLinkPntArray(0) = oPointArray(0)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(0) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(0).Codes.TryAdd(sLinkCodesArray(1, 1))
        End If

        If dPave1Depth = 0.0# And dPave2Depth = 0.0# Then
            'Without Pave1 and Pave2
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(12) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(12).Codes.TryAdd(sLinkCodesArray(1, 1))

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(13) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(14) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(5, 0))

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(15) = oCorridorLinks.Add(oLinkPntArray, "")
        ElseIf dPave1Depth = 0.0# Then
            'Just Pave2, no Pave1
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(8) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(8).Codes.TryAdd(sLinkCodesArray(1, 1))

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(9) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(10) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(4, 0))

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(11) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(12) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(13) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(14) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(5, 0))

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(15) = oCorridorLinks.Add(oLinkPntArray, "")
        ElseIf dPave2Depth = 0.0# Then
            'Just Pave1, no Pave2
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(4) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(4).Codes.TryAdd(sLinkCodesArray(1, 1))

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(3, 0))

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(7) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(12) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(13) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(14) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(5, 0))

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(15) = oCorridorLinks.Add(oLinkPntArray, "")
        Else
            'With Pave1 and Pave2
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(4) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(4).Codes.TryAdd(sLinkCodesArray(1, 1))

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(5) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(6) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(3, 0))

            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(7) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(8) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(9) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(10) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(4, 0))

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(11) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(12) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(13) = oCorridorLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(14) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(5, 0))

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(15) = oCorridorLinks.Add(oLinkPntArray, "")
        End If

        oLinkPntArray(0) = oPointArray(10)
        oLinkPntArray(1) = oPointArray(9)
        oLinkArray(16) = oCorridorLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(9)
        oLinkPntArray(1) = oPointArray(12)
        oLinkArray(17) = oCorridorLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(12)
        oLinkPntArray(1) = oPointArray(11)
        oLinkArray(18) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(6, 0))
        oLinkArray(18).Codes.TryAdd(sLinkCodesArray(6, 1))

        oLinkPntArray(0) = oPointArray(11)
        oLinkPntArray(1) = oPointArray(10)
        oLinkArray(19) = oCorridorLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(2)
        oLinkPntArray(1) = oPointArray(11)
        oLinkArray(20) = oCorridorLinks.Add(oLinkPntArray, sLinkCodesArray(7, 0))

        '---------------------------------------------------------
        ' Create the subassembly shapes
        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oShapeArray(4) As Autodesk.Civil.DatabaseServices.Shape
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

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsDouble.Add("SampleOffset", dSampleOffset)
        oParamsDouble.Add("InsertOffset", dInsertOffset)
        oParamsDouble.Add("OverlayDepth", dOverlayDepth)
        oParamsDouble.Add("Width", Math.Abs(dWidth))
        oParamsDouble.Add("Pave1Depth", dPave1Depth)
        oParamsDouble.Add("Pave2Depth", dPave2Depth)
        oParamsDouble.Add("BaseDepth", dBaseDepth)
        oParamsDouble.Add("SubbaseDepth", dSubbaseDepth)

    End Sub

    '------------------------------------------------
    ' Calculate the slope by the existing surface
    Private Function CalculateSlope(ByVal corridorState As CorridorState, ByVal oSurface As Autodesk.Civil.DatabaseServices.surface, ByVal dSampleOffset As Double, ByVal dInsertOffset As Double, ByVal oAlignment As Alignment) As Double
        Dim dx As Double
        Dim dy As Double

        '*********************************************************
        'On Error GoTo ErrHandler

        'Get the coordiate of origin
        oAlignment.PointLocation(corridorState.CurrentStation, dSampleOffset, dx, dy)
        Dim dElevationSample As Double
        dElevationSample = oSurface.FindElevationAtXY(dx, dy)
        oAlignment.PointLocation(corridorState.CurrentStation, dInsertOffset, dx, dy)
        Dim dElevationInsert As Double
        dElevationInsert = oSurface.FindElevationAtXY(dx, dy)
        Dim dWd As Double
        dWd = Abs(dInsertOffset - dSampleOffset)
        Dim dHt As Double
        dHt = dElevationInsert - dElevationSample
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

        sPointCodesArray(1, 0) = ""
        sPointCodesArray(2, 0) = ""
        sPointCodesArray(3, 0) = ""
        sPointCodesArray(4, 0) = ""
        sPointCodesArray(5, 0) = Codes.ETW.Code
        sPointCodesArray(6, 0) = Codes.ETWPave1.Code
        sPointCodesArray(7, 0) = ""
        sPointCodesArray(8, 0) = ""
        sPointCodesArray(9, 0) = Codes.ETWPave2.Code
        sPointCodesArray(10, 0) = Codes.ETWBase.Code
        sPointCodesArray(11, 0) = ""
        sPointCodesArray(12, 0) = ""
        sPointCodesArray(13, 0) = Codes.ETWSub.Code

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
