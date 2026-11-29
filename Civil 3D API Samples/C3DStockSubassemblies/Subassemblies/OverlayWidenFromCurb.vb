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

Option Explicit On
Option Strict Off







Imports System.Math
Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager

Public Class OverlayWidenFromCurb
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    ' Name: OverlayWidenFromCurb
    '
    ' Description: OverlayWidenFromCurb subassembly is used to overlay one side of an existing road,
    '          and add one or more travel lanes to the edge going around a curb return.  It is similar
    '          to OverlayWidenMatchSlope1, except that it extends inwards from an existing or proposed
    '          curb flange point.
    '
    ' Logical Names: Name                  Type      Optional   Default value    Description
    '                -------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                Existing Surface      Surface   no         none             Name of the Surface defining the existing roadway.
    '                Widening Offset       Alignment yes        none             May be used to override the fixed Widening Width and tie the inside edge of widening to an alignment
    '                Overlay Offset        Alignment yes        none             May be used to override the Overlay Width and tie the inside edge of overlay to an alignment
    '                Overlay Profile       Profile   yes        none             May be used to override the Slope and tie the elevation of the inside edge of overlay to a profile, resulting in a calculated slope
    '
    ' Parameters: Name          Type     Optional   Default Value    Description
    '             ----------------------------------------------------------------------------------------------------------
    '             Side          long     No         g_iRight         Indicates which side the subassembly is inserted.
    '             WideningWidth double   yes        12.0             Width of the widening lane.
    '             OverlayWidth  double   yes        12.0             Width of the pavement overlay.
    '             Slope         double   yes        -0.02            Slope of the overlay and widening
    '             Pave1Depth    double   no         0.083            Thickness of the Pave1 layer for the lane widening (zero to omit)
    '             Pave2Depth    double   no         0.083            Thickness of the Pave2 layer for the lane widening (zero to omit)
    '             BaseDepth     double   no         0.333            Thickness of the base layer for the lane widening
    '             SubbaseDepth  double   no         1.000            Thickness of the subbase layer for the lane widening
    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const c_iSide = Utilities.Right
    Private Const c_dWideningWidthDef = 12.0#
    Private Const c_dOverlayWidthDef = 12.0#
    Private Const c_dSlopeDef = -0.02
    Private Const c_dPave1DepthDef = 0.083
    Private Const c_dPave2DepthDef = 0.083
    Private Const c_dBaseDepthDef = 0.333
    Private Const c_dSubbaseDepthDef = 1.0#

    Private Const c_dVerticalSlope = 3000 ' Vertical links have to be made slighly non vertical (300000% slope)

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the roadway state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("Existing Surface", ParamLogicalNameType.Surface)
        oParamLong.DisplayName = "10190"

        oParamLong = oParamsLong.Add("Widening Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10191"

        oParamLong = oParamsLong.Add("Overlay Offset", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10192"

        oParamLong = oParamsLong.Add("Overlay Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "10193"

    End Sub

    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        ' Retrieve parameter buckets from the roadway state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the input parameters we use in this script
        oParamsLong.Add(Utilities.Side, c_iSide)

        oParamsDouble.Add("WideningWidth", c_dWideningWidthDef)
        oParamsDouble.Add("OverlayWidth", c_dOverlayWidthDef)
        oParamsDouble.Add("Slope", c_dSlopeDef)
        oParamsDouble.Add("Pave1Depth", c_dPave1DepthDef)
        oParamsDouble.Add("Pave2Depth", c_dPave2DepthDef)
        oParamsDouble.Add("BaseDepth", c_dBaseDepthDef)
        oParamsDouble.Add("SubbaseDepth", c_dSubbaseDepthDef)

    End Sub


    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam
        oParam = oParamsDouble.Add("Slope", c_dSlopeDef)
        If Not oParam Is Nothing Then
            oParam.Access = ParamAccessType.InputAndOutput
        End If

    End Sub


    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        'On Error GoTo ErrorHandler

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        ' Retrieve parameter buckets from the roadway state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsSurface As ParamSurfaceCollection
        oParamsSurface = corridorState.ParamsSurface


        '---------------------------------------------------------
        ' now fetch the parameters we're interested in

        'On Error Resume Next

        '---------------------------------------------------------
        ' Get OverlayWidenFromCurb dimensions

        '---------------------------------------------------------

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = c_iSide
        End Try


        Dim dWideningWidth As Double
        Try
            dWideningWidth = oParamsDouble.Value("WideningWidth")
        Catch
            dWideningWidth = c_dWideningWidthDef
        End Try

        Dim dOverlayWidth As Double
        Try
            dOverlayWidth = oParamsDouble.Value("OverlayWidth")
        Catch
            dOverlayWidth = c_dOverlayWidthDef
        End Try

        Dim dSlope As Double
        Try
            dSlope = oParamsDouble.Value("Slope")
        Catch
            dSlope = c_dSlopeDef
        End Try

        Dim dPave1Depth As Double
        Try
            dPave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            dPave1Depth = c_dPave1DepthDef
        End Try


        If dWideningWidth < 0.0# Then
            Utilities.RecordError(CorridorState, CorridorError.ValueShouldNotBeLessThanZero, "Widening Width", "OverlayWidenFromCurb")
            dWideningWidth = c_dWideningWidthDef
        End If

        If dOverlayWidth < 0.0# Then
            Utilities.RecordError(CorridorState, CorridorError.ValueShouldNotBeLessThanZero, "Overlay Width", "OverlayWidenFromCurb")
            dOverlayWidth = c_dOverlayWidthDef
        End If

        If dPave1Depth < 0.0# Then
            Utilities.RecordError(CorridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1 Depth", "OverlayWidenFromCurb")
            dPave1Depth = c_dPave1DepthDef
        End If

        Dim dPave2Depth As Double
        Try
            dPave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            dPave2Depth = c_dPave2DepthDef
        End Try

        If dPave2Depth < 0.0# Then
            Utilities.RecordError(CorridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2 Depth", "OverlayWidenFromCurb")
            dPave2Depth = c_dPave2DepthDef
        End If

        Dim dBaseDepth As Double
        Try
            dBaseDepth = oParamsDouble.Value("BaseDepth")
        Catch
            dBaseDepth = c_dBaseDepthDef
        End Try


        If dBaseDepth <= 0.0# Then
            Utilities.RecordError(CorridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Base Depth", "OverlayWidenFromCurb")
            dBaseDepth = c_dBaseDepthDef
        End If

        Dim dSubbaseDepth As Double
        Try
            dSubbaseDepth = oParamsDouble.Value("SubbaseDepth")
        Catch
            dSubbaseDepth = c_dSubbaseDepthDef
        End Try

        If dSubbaseDepth <= 0.0# Then
            Utilities.RecordError(CorridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Subbase Depth", "OverlayWidenFromCurb")
            dSubbaseDepth = c_dSubbaseDepthDef
        End If

        ' Get alignment we're currently working from
        Dim oAlignmentId As ObjectId
        Dim oAlignment As Alignment = Nothing
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        'Judge this subassembly is in right or in left of baseline
        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '---------------------------------------------------------
        ' Update the values of parameters when it isn't in layout mode
        ' The value user input would be overwriten by the following code
        Dim dX As Double    'X
        Dim dY As Double    'Y
        Dim oESId As ObjectId = Nothing
        Dim oES As Autodesk.Civil.DatabaseServices.surface = Nothing

        If Not corridorState.Mode = CorridorMode.Layout Then
            Dim dXOnTarget As Double
            Dim dYOnTarget As Double

            'Get the "Existing Surface" surface
            'Err.Clear()
            'On Error GoTo ErrorHandler
            Try
                oESId = oParamsSurface.Value("Existing Surface") 'The superimposed surface
                oES = tm.GetObject(oESId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            Catch
                oESId = Nothing
            End Try

            If oESId = Nothing Then
                Utilities.RecordError(corridorState, CorridorError.LogicalNameNotFound, "Existing Surface", "OverlayWidenFromCurb")
            End If
            'On Error Resume Next

            'Get the "Widening Offset" alignment
            'Dim oWideningOA As IAeccAlignment 'Alignment defining the Widening Offset
            Dim oWideningOA As WidthOffsetTarget
            Try
                oWideningOA = oParamsOffsetTarget.Value("Widening Offset")
            Catch
                oWideningOA = Nothing
            End Try

            If Not oWideningOA Is Nothing Then
                Dim dWideningOffset As Double
                If Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, oOrigin.Station, oWideningOA, Utilities.GetSide(vSide), dWideningOffset, dXOnTarget, dYOnTarget) = False Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Widening Offset", "OverlayWidenFromCurb")
                Else
                    If (vSide = Utilities.Right And dWideningOffset < oOrigin.Offset) Or (vSide = Utilities.Left And dWideningOffset > oOrigin.Offset) Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Widening Offset", "OverlayWidenFromCurb")
                    Else
                        dWideningWidth = Abs(oOrigin.Offset - dWideningOffset)
                    End If
                End If
            End If

            'Get the "Overlay Offset" alignment
            'Dim oOverlayOA As IAeccAlignment 'Alignment defining the Overlay Offset
            Dim oOverlayOA As WidthOffsetTarget
            Try
                oOverlayOA = oParamsOffsetTarget.Value("Overlay Offset")
            Catch
                oOverlayOA = Nothing
            End Try

            If Not oOverlayOA Is Nothing Then
                Dim dOverlayOffset As Double
                If Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, oOrigin.Station, oOverlayOA, Utilities.GetSide(vSide), dOverlayOffset, dXOnTarget, dYOnTarget) = False Then
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Overlay Offset", "OverlayWidenFromCurb")
                Else
                    If (vSide = Utilities.Right And dOverlayOffset < oOrigin.Offset + dWideningWidth) Or (vSide = Utilities.Left And dOverlayOffset > oOrigin.Offset - dWideningWidth) Then
                        Utilities.RecordWarning(corridorState, CorridorError.ValueInABadPosition, "Overlay Offset", "OverlayWidenFromCurb")
                    Else
                        dOverlayWidth = Abs(oOrigin.Offset - dOverlayOffset) - dWideningWidth
                    End If
                End If
            End If

            'Get the "Overlay Profile" Profile
            'Dim oOverlayOP As IAeccProfile 'override the Slope and tie the elevation of the inside edge of overlay to a profile, resulting in a calculated slope
            Dim oOverlayOP As SlopeElevationTarget
            Try
                oOverlayOP = oParamsElevationTarget.Value("Overlay Profile")
            Catch
                oOverlayOP = Nothing
            End Try

            If Not oOverlayOP Is Nothing Then
                'Err.Clear()
                Try
                    Dim dOverlayElev As Double
                    dOverlayElev = oOverlayOP.GetElevation(oAlignmentId, corridorState.CurrentStation, Utilities.GetSide(vSide))
                    If (vSide = Utilities.Right And oOrigin.Offset < 0) Or (vSide = Utilities.Left And oOrigin.Offset > 0) Then
                        dSlope = (oOrigin.Elevation - dOverlayElev) / (dOverlayWidth + dWideningWidth)
                    Else
                        dSlope = (dOverlayElev - oOrigin.Elevation) / (dOverlayWidth + dWideningWidth)
                    End If
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Overlay Profile", "OverlayWidenFromCurb")
                End Try
            End If
        End If 'End of Mode

        Dim oParamDouble As ParamDouble

        Try
            oParamDouble = oParamsDouble.Add("Slope", dSlope)
        Catch
            oParamDouble = Nothing
        End Try

        If Not oParamDouble Is Nothing Then
            oParamDouble.Access = ParamAccessType.InputAndOutput
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        'now change dSlope from overlay edge point to attachment Point
        If Not corridorState.Mode = CorridorMode.Layout Then
            If (vSide = Utilities.Right And oOrigin.Offset < 0) Or (vSide = Utilities.Left And oOrigin.Offset > 0) Then
            Else
                dSlope = -dSlope
            End If
        End If

        'On Error GoTo ErrorHandler

        'ensure this subassembly won't exceed the baseline
        'If (dOverlayWidth + dWideningWidth) > Abs(oOrigin.Offset) Then
        'RecordError aeccRoadwayErrorValueInABadPosition, "Overlay Width", "OverlayWidenFromCurb"
        'End If
        '---------------------------------------------------------
        ' Create the subassembly points

        '---------------------------------------------------
        ' Calculate the start point for drawing subassembly
        Dim oRoadwayPoints As PointCollection
        oRoadwayPoints = corridorState.Points

        Dim dHorzArray(12) As Double
        Dim dVertArray(12) As Double
        Dim oPointArray(12) As Point             'The fixed pointCollection

        dHorzArray(0) = dFlip * (dOverlayWidth + dWideningWidth)
        dVertArray(0) = -(dOverlayWidth + dWideningWidth) * dSlope
        dHorzArray(1) = dHorzArray(0) - dFlip * dOverlayWidth
        dVertArray(1) = dVertArray(0) + dOverlayWidth * dSlope

        If Not corridorState.Mode = CorridorMode.Layout Then
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)

            oAlignment.PointLocation(corridorState.CurrentStation, oOrigin.Offset + dFlip * dWideningWidth, dX, dY)
            dVertArray(2) = oES.FindElevationAtXY(dX, dY) - oOrigin.Elevation

            oAlignment.PointLocation(corridorState.CurrentStation, oOrigin.Offset + dFlip * (dOverlayWidth + dWideningWidth), dX, dY)
            dVertArray(3) = oES.FindElevationAtXY(dX, dY) - oOrigin.Elevation
        Else
            dVertArray(2) = dVertArray(1)
            dVertArray(3) = dVertArray(0)
        End If
        dHorzArray(2) = dHorzArray(1) + dFlip * (dVertArray(2) - dVertArray(1)) / c_dVerticalSlope
        dHorzArray(3) = dHorzArray(0)

        '-------------------------------------------------------
        ' Get the all points of links superimposed on the surface
        Dim dSuperimposedHorzArray() As Double = Nothing
        Dim dSuperimposedVertArray() As Double = Nothing
        Dim oSuperimposedPntArray() As Point = Nothing   'The points of the superimposing linkCollection

        Dim iCount As Integer
        Dim i As Integer    'Counter
        iCount = -1
        If corridorState.Mode <> CorridorMode.Layout Then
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
        dHorzArray(4) = dHorzArray(1) - dFlip * dWideningWidth
        dVertArray(4) = dVertArray(1) + dWideningWidth * dSlope
        dHorzArray(5) = dHorzArray(4)
        dVertArray(5) = dVertArray(4) - dPave1Depth
        dHorzArray(6) = dHorzArray(1) - dFlip * dPave1Depth / c_dVerticalSlope
        dVertArray(6) = dVertArray(1) - dPave1Depth
        dHorzArray(7) = dHorzArray(6) - dFlip * dPave2Depth / c_dVerticalSlope
        dVertArray(7) = dVertArray(6) - dPave2Depth
        dHorzArray(8) = dHorzArray(5)
        dVertArray(8) = dVertArray(5) - dPave2Depth
        dHorzArray(9) = dHorzArray(8)
        dVertArray(9) = dVertArray(8) - dBaseDepth
        dHorzArray(10) = dHorzArray(7) - dFlip * dBaseDepth / c_dVerticalSlope
        dVertArray(10) = dVertArray(7) - dBaseDepth
        dHorzArray(11) = dHorzArray(10) - dFlip * dSubbaseDepth / c_dVerticalSlope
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
                oPointArray(i) = oRoadwayPoints.Add(dHorzArray(i), dVertArray(i), sPointCodesArray(i + 1, 0))
            End If
        Next i

        If corridorState.Mode <> CorridorMode.Layout And iCount > -1 Then
            For i = 0 To UBound(oSuperimposedPntArray)
                oSuperimposedPntArray(i) = oRoadwayPoints.Add(dSuperimposedHorzArray(i), dSuperimposedVertArray(i), "")
            Next i
        End If

        '---------------------------------------------------------
        ' Create the subassembly links
        Dim oRoadwayLinks As LinkCollection
        oRoadwayLinks = corridorState.Links

        Dim oLinkPntArray(1) As Point
        Dim oLinkArray(20) As Link             'The fixed linkCollection
        Dim oSuperimposedLnkArray() As Link = Nothing   'The superimposing linkCollection

        oLinkPntArray(0) = oPointArray(0)
        oLinkPntArray(1) = oPointArray(1)
        oLinkArray(0) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
        oLinkArray(0).Codes.TryAdd(sLinkCodesArray(1, 1))

        If (corridorState.Mode <> CorridorMode.Layout) Then
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(2)
            oLinkArray(1) = oRoadwayLinks.Add(oLinkPntArray, "")

            If iCount > -1 Then
                ' Draw the superimposing links
                ReDim oSuperimposedLnkArray(iCount)

                oLinkPntArray(0) = oPointArray(2)
                oLinkPntArray(1) = oSuperimposedPntArray(0)
                oLinkArray(2) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(2, 0))
                For i = 0 To iCount - 1
                    oLinkPntArray(0) = oSuperimposedPntArray(i)
                    oLinkPntArray(1) = oSuperimposedPntArray(i + 1)
                    oSuperimposedLnkArray(i) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(2, 0))
                Next i
                oLinkPntArray(0) = oSuperimposedPntArray(iCount)
                oLinkPntArray(1) = oPointArray(3)
                oSuperimposedLnkArray(iCount) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(2, 0))
            Else
                oLinkPntArray(0) = oPointArray(2)
                oLinkPntArray(1) = oPointArray(3)
                oLinkArray(2) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(2, 0))
            End If

            oLinkPntArray(0) = oPointArray(3)
            oLinkPntArray(1) = oPointArray(0)
            oLinkArray(3) = oRoadwayLinks.Add(oLinkPntArray, "")
        End If

        If dPave1Depth = 0.0# And dPave2Depth = 0.0# Then
            'Without Pave1 and Pave2
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(12) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(12).Codes.TryAdd(sLinkCodesArray(1, 1))

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(13) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(14) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(5, 0))

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(15) = oRoadwayLinks.Add(oLinkPntArray, "")
        ElseIf dPave1Depth = 0.0# Then
            'Just Pave2, no Pave1
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(8) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(8).Codes.TryAdd(sLinkCodesArray(1, 1))

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(9) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(10) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(4, 0))

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(11) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(12) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(13) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(14) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(5, 0))

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(15) = oRoadwayLinks.Add(oLinkPntArray, "")
        ElseIf dPave2Depth = 0.0# Then
            'Just Pave1, no Pave2
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(4) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(4).Codes.TryAdd(sLinkCodesArray(1, 1))

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(5) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(6) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(3, 0))

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(1)
            oLinkArray(7) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(12) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(13) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(14) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(5, 0))

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(15) = oRoadwayLinks.Add(oLinkPntArray, "")
        Else
            'With Pave1 and Pave2
            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(4)
            oLinkArray(4) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(1, 0))
            oLinkArray(4).Codes.TryAdd(sLinkCodesArray(1, 1))

            oLinkPntArray(0) = oPointArray(4)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(5) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(6) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(3, 0))

            oLinkPntArray(0) = oPointArray(1)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(7) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(6)
            oLinkPntArray(1) = oPointArray(5)
            oLinkArray(8) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(5)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(9) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(10) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(4, 0))

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(6)
            oLinkArray(11) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(7)
            oLinkPntArray(1) = oPointArray(8)
            oLinkArray(12) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(8)
            oLinkPntArray(1) = oPointArray(9)
            oLinkArray(13) = oRoadwayLinks.Add(oLinkPntArray, "")

            oLinkPntArray(0) = oPointArray(9)
            oLinkPntArray(1) = oPointArray(10)
            oLinkArray(14) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(5, 0))

            oLinkPntArray(0) = oPointArray(10)
            oLinkPntArray(1) = oPointArray(7)
            oLinkArray(15) = oRoadwayLinks.Add(oLinkPntArray, "")
        End If

        oLinkPntArray(0) = oPointArray(10)
        oLinkPntArray(1) = oPointArray(9)
        oLinkArray(16) = oRoadwayLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(9)
        oLinkPntArray(1) = oPointArray(12)
        oLinkArray(17) = oRoadwayLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(12)
        oLinkPntArray(1) = oPointArray(11)
        oLinkArray(18) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(6, 0))
        oLinkArray(18).Codes.TryAdd(sLinkCodesArray(6, 1))

        oLinkPntArray(0) = oPointArray(11)
        oLinkPntArray(1) = oPointArray(10)
        oLinkArray(19) = oRoadwayLinks.Add(oLinkPntArray, "")

        oLinkPntArray(0) = oPointArray(2)
        oLinkPntArray(1) = oPointArray(11)
        oLinkArray(20) = oRoadwayLinks.Add(oLinkPntArray, sLinkCodesArray(7, 0))

        '---------------------------------------------------------
        ' Create the subassembly shapes
        Dim oRoadwayShapes As ShapeCollection
        oRoadwayShapes = corridorState.Shapes

        Dim oShapeArray(4) As Autodesk.Civil.DatabaseServices.Shape
        Dim oShapeLnkArray(3) As Link      'The fixed linkCollection
        Dim oOverlayLnkArray() As Link     'The superimposing linkCollection
        If (corridorState.Mode <> CorridorMode.Layout) Then
            ReDim oOverlayLnkArray(iCount + 4)
            oOverlayLnkArray(0) = oLinkArray(0)
            oOverlayLnkArray(1) = oLinkArray(1)
            oOverlayLnkArray(2) = oLinkArray(2)
            If iCount > -1 Then
                For i = 0 To iCount
                    oOverlayLnkArray(i + 3) = oSuperimposedLnkArray(i)
                Next i
                oOverlayLnkArray(iCount + 4) = oLinkArray(3)
            Else
                oOverlayLnkArray(3) = oLinkArray(3)
            End If

            oShapeArray(0) = oRoadwayShapes.Add(oOverlayLnkArray, sShapeCodesArray(1))
        Else
        End If

        If dPave1Depth <> 0.0# Then
            oShapeLnkArray(0) = oLinkArray(4)
            oShapeLnkArray(1) = oLinkArray(5)
            oShapeLnkArray(2) = oLinkArray(6)
            oShapeLnkArray(3) = oLinkArray(7)
            oShapeArray(1) = oRoadwayShapes.Add(oShapeLnkArray, sShapeCodesArray(2))
        End If

        If dPave2Depth <> 0.0# Then
            oShapeLnkArray(0) = oLinkArray(8)
            oShapeLnkArray(1) = oLinkArray(9)
            oShapeLnkArray(2) = oLinkArray(10)
            oShapeLnkArray(3) = oLinkArray(11)
            oShapeArray(2) = oRoadwayShapes.Add(oShapeLnkArray, sShapeCodesArray(3))
        End If

        oShapeLnkArray(0) = oLinkArray(12)
        oShapeLnkArray(1) = oLinkArray(13)
        oShapeLnkArray(2) = oLinkArray(14)
        oShapeLnkArray(3) = oLinkArray(15)
        oShapeArray(3) = oRoadwayShapes.Add(oShapeLnkArray, sShapeCodesArray(4))

        oShapeLnkArray(0) = oLinkArray(16)
        oShapeLnkArray(1) = oLinkArray(17)
        oShapeLnkArray(2) = oLinkArray(18)
        oShapeLnkArray(3) = oLinkArray(19)
        oShapeArray(4) = oRoadwayShapes.Add(oShapeLnkArray, sShapeCodesArray(5))

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("WideningWidth", dWideningWidth)
        oParamsDouble.Add("OverlayWidth", dOverlayWidth)
        ' oParamsDouble.Add("Slope", dSlope)  ' Note: "Slope" has been written back as a output parameter.
        oParamsDouble.Add("Pave1Depth", dPave1Depth)
        oParamsDouble.Add("Pave2Depth", dPave2Depth)
        oParamsDouble.Add("BaseDepth", dBaseDepth)
        oParamsDouble.Add("SubbaseDepth", dSubbaseDepth)

    End Sub

    Private Sub FillCodesFromTable(ByVal sPointCodesArray(,) As String, ByVal sLinkCodesArray(,) As String, ByVal sShapeCodesArray() As String)

        'check if the CodesStruct is filled in (will not be filled in two conditions:
        '1. the moment the VBA application is loaded for the very first time
        '2. the GC kicked-in and cleaned the global memory
        'this ensure us that the CodesFile is not being read all the time the
        'subassembly code(or different SAs code) are being called from the C++ code (Gabriel)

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




