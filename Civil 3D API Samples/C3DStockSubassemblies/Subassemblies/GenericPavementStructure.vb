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


Public Class GenericPavementStructure
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: GenericPavementStructure
    '
    '   Description: The GenaricPavementStructure subassembly is used to create a simple pavement structure
    '          with user definable point, link and shape codes. This subassembly can be stacked (a) one below
    '          another to form multiple layers and/or (b) side by side to form multiple lanes with/without gradebreaks.
    '
    '
    ' Logical Names: Name                   Type       Optional   Default value    Description
    '                --------------------------------------------------------------
    '                TargetHA               Alignment  yes        none             May be used to override the fixed width and tie the point on the top link which defines “width?to an offset alignment.
    '                TargetVA               Profile    yes        none             May be used to override the fixed slope and tie the point on the top link which defines “width?to an offset profile.

    ' Input Parameters: Name               Type     Optional    Default Value    Description
    '                ------------------------------------------------------------------
    '                Side                  long     no          g_iRight         Indicates which side the subassembly is inserted towards.
    '                Width                 double   no          12.0             Width of the subassembly.
    '                ShiftWidth            double   no          0.67             Specifies optional additional width to add
    '                DefaultCrossSlope     double   no          -0.02(-2%)       Default slope of the top link, when superelevation slope for the alignment is not specified.
    '                UseSuperelevationSlope  long   no          0(no)            Specifies to use slope from superelevation specification defined on the baseline alignment. List of options (a) No (b) Outside lane slope (c) Inside lane slope (d) Outside shoulder  slope (e) Inside shoulder slope   No
    '                Depth                 double   no          0.67             Depth from top link to the bottom link of the subassembly.
    '                DeflectOuterVerticalFace Boolean no        g_iFalse         Indicates to deflect outside vertical face to a specified slope.
    '                OuterEdgeSlope        double   no          1.0(1:1)         Specifies the slope of the outer edge if choose not to be vertical.
    '                InsideTopPointCodes   String   yes         none             Specifies point codes to the inside point on the top link.
    '                OutsideTopPointCodes  String   yes         none             Specifies point codes to the outside point on the top link.
    '                OutsideBottomPointCodes String yes         none             Specifies point codes to the outside point on the bottom link.
    '                InsideBottomPointCodes  String yes         none             Specifies point codes to the inside point on the bottom link.
    '                TopLinkCodes          String   yes         none             Specifies codes to the top link.
    '                BottomLinkCodes       String   yes         none             Specifies codes to the bottom link.
    '                RightLinkCodes        String   yes         none             Specifies codes to the right link.
    '                LeftLinkCodes         String   yes         none             Specifies codes to the left link.
    '                ShapeCodes            String   yes         none             Specifies codes for the enclosed shape of the structure.

    'Output Parameters: Name               Type              Description
    '                ------------------------------------------------------------------
    '                Side                  long(Left/Right)  Indicates which side the subassembly is inserted towards.
    '                TopWidth              double            Total width of the top link including the effective shift width.    Numeric, positive
    '                BottomWidth           double            Total bottom width of the pavement structure including the shift width and width due to the deflected outer face.   Numeric, positive
    '                Depth                 double            Depth from top link to to the bottom
    '                CrossSlope            double            Cross slope of the structure.

    Private Const SideDefault = Utilities.Right
    Private Const WidthDefault = 12.0#
    Private Const ShiftWidthDefault = 0.67
    Private Const DefaultCrossSlope = -0.02
    Private Const UseSuperelevationSlopeDefault = 0
    Private Const DepthDefault = 0.67
    Private Const DeflectOuterVerticalFaceDefault = Utilities.IFalse
    Private Const OuterEdgeSlopeDefault = 1.0#
    Private Const InsideTopPointCodes = "none"
    Private Const OutsideTopPointCodes = "none"
    Private Const OutsideBottomPointCodes = "none"
    Private Const InsideBottomPointCodes = "none"
    Private Const TopLinkCodes = ""
    Private Const BottomLinkCodes = "none"
    Private Const RightLinkCodes = "none"
    Private Const LeftLinkCodes = "none"
    Private Const ShapeCodes = "none"

    ' --------------------------------------------------------------------------
    ' Returns logical names used by this script
    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)

        MyBase.GetLogicalNamesImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetHA", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "7590"

        oParamLong = oParamsLong.Add("TargetVA", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "7591"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        oParamsLong.Add("Side", SideDefault)
        oParamsDouble.Add("Width", WidthDefault)
        oParamsDouble.Add("ShiftWidth", ShiftWidthDefault)
        oParamsDouble.Add("DefaultCrossSlope", DefaultCrossSlope)
        oParamsLong.Add("UseSuperelevationSlope", UseSuperelevationSlopeDefault)
        oParamsLong.Add("SlopeDirection", Utilities.SlopeDirection.AwayFromCrown)
        oParamsDouble.Add("Depth", DepthDefault)
        oParamsLong.Add("DeflectOuterVerticalFace", DeflectOuterVerticalFaceDefault)
        oParamsDouble.Add("OuterEdgeSlope", OuterEdgeSlopeDefault)
        oParamsString.Add("InsideTopPointCodes", InsideTopPointCodes)
        oParamsString.Add("OutsideTopPointCodes", OutsideTopPointCodes)
        oParamsString.Add("OutsideBottomPointCodes", OutsideBottomPointCodes)
        oParamsString.Add("InsideBottomPointCodes", InsideBottomPointCodes)
        oParamsString.Add("TopLinkCodes", TopLinkCodes)
        oParamsString.Add("BottomLinkCodes", BottomLinkCodes)
        oParamsString.Add("RightLinkCodes", RightLinkCodes)
        oParamsString.Add("LeftLinkCodes", LeftLinkCodes)
        oParamsString.Add("ShapeCodes", ShapeCodes)

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetOutputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam

        oParam = oParamsLong.Add("Side", 0.0#)
        oParam.DisplayName = "7580"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("TopWidth", 0.0#)
        oParam.DisplayName = "7581"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("BottomWidth", 0.0#)
        oParam.DisplayName = "7582"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Depth", 0.0#)
        oParam.DisplayName = "7583"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("CrossSlope", 0.0#)
        oParam.DisplayName = "7584"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

    End Sub

    ' --------------------------------------------------------------------------
    ' Computes the Lane
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------

        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in
        '*********************************************************
        'On Error Resume Next
        '---------------------------------------------------------
        ' flip about Y-axis

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If


        '-------------------------------------------------------
        ' GenericPavementStructure dimensions
        Dim vWidth As Double
        Try
            vWidth = oParamsDouble.Value("Width")
        Catch
            vWidth = WidthDefault
        End Try


        Dim vShiftWidth As Double
        Try
            vShiftWidth = oParamsDouble.Value("ShiftWidth")
        Catch
            vShiftWidth = ShiftWidthDefault
        End Try


        Dim vCrossSlope As Double
        Try
            vCrossSlope = oParamsDouble.Value("DefaultCrossSlope")
        Catch
            vCrossSlope = DefaultCrossSlope
        End Try
        Dim vDefaultCrossSlope As Double
        vDefaultCrossSlope = vCrossSlope


        Dim vUseSuperelevationSlope As Long
        Try
            vUseSuperelevationSlope = oParamsLong.Value("UseSuperelevationSlope")
        Catch
            vUseSuperelevationSlope = UseSuperelevationSlopeDefault
        End Try

        Dim vSlopeDirection As Long = Utilities.SlopeDirection.AwayFromCrown
        Try
            vSlopeDirection = oParamsLong.Value("SlopeDirection")
        Catch
            vSlopeDirection = Utilities.SlopeDirection.AwayFromCrown
        End Try

        Dim vDepth As Double
        Try
            vDepth = oParamsDouble.Value("Depth")
        Catch
            vDepth = DepthDefault
        End Try


        Dim vDeflectOuterVerticalFace As Long
        Try
            vDeflectOuterVerticalFace = oParamsLong.Value("DeflectOuterVerticalFace")
        Catch
            vDeflectOuterVerticalFace = DeflectOuterVerticalFaceDefault
        End Try


        Dim vOuterEdgeSlope As Double
        Try
            vOuterEdgeSlope = oParamsDouble.Value("OuterEdgeSlope")
        Catch
            vOuterEdgeSlope = OuterEdgeSlopeDefault
        End Try


        Dim vInsideTopPointCodes As String
        Try
            vInsideTopPointCodes = oParamsString.Value("InsideTopPointCodes")
        Catch
            vInsideTopPointCodes = InsideTopPointCodes
        End Try

        If UCase(vInsideTopPointCodes) = "NONE" Then
            vInsideTopPointCodes = ""
        End If

        Dim vOutsideTopPointCodes As String
        Try
            vOutsideTopPointCodes = oParamsString.Value("OutsideTopPointCodes")
        Catch
            vOutsideTopPointCodes = OutsideTopPointCodes
        End Try

        If UCase(vOutsideTopPointCodes) = "NONE" Then
            vOutsideTopPointCodes = ""
        End If

        Dim vOutsideBottomPointCodes As String
        Try
            vOutsideBottomPointCodes = oParamsString.Value("OutsideBottomPointCodes")
        Catch
            vOutsideBottomPointCodes = OutsideBottomPointCodes
        End Try

        If UCase(vOutsideBottomPointCodes) = "NONE" Then
            vOutsideBottomPointCodes = ""
        End If

        Dim vInsideBottomPointCodes As String
        Try
            vInsideBottomPointCodes = oParamsString.Value("InsideBottomPointCodes")
        Catch
            vInsideBottomPointCodes = InsideBottomPointCodes
        End Try

        If UCase(vInsideBottomPointCodes) = "NONE" Then
            vInsideBottomPointCodes = ""
        End If

        Dim vTopLinkCodes As String
        Try
            vTopLinkCodes = oParamsString.Value("TopLinkCodes")
        Catch
            vTopLinkCodes = TopLinkCodes
        End Try

        If UCase(vTopLinkCodes) = "NONE" Then
            vTopLinkCodes = ""
        End If

        Dim vBottomLinkCodes As String
        Try
            vBottomLinkCodes = oParamsString.Value("BottomLinkCodes")
        Catch
            vBottomLinkCodes = BottomLinkCodes
        End Try

        If UCase(vBottomLinkCodes) = "NONE" Then
            vBottomLinkCodes = ""
        End If

        Dim vRightLinkCodes As String
        Try
            vRightLinkCodes = oParamsString.Value("RightLinkCodes")
        Catch
            vRightLinkCodes = RightLinkCodes
        End Try

        If UCase(vRightLinkCodes) = "NONE" Then
            vRightLinkCodes = ""
        End If

        Dim vLeftLinkCodes As String
        Try
            vLeftLinkCodes = oParamsString.Value("LeftLinkCodes")
        Catch
            vLeftLinkCodes = LeftLinkCodes
        End Try

        If UCase(vLeftLinkCodes) = "NONE" Then
            vLeftLinkCodes = ""
        End If

        Dim vShapeCodes As String
        Try
            vShapeCodes = oParamsString.Value("ShapeCodes")
        Catch
            vShapeCodes = ShapeCodes
        End Try

        If UCase(vShapeCodes) = "NONE" Then
            vShapeCodes = ""
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oCurrentAlignment As Alignment = Nothing
        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem
        Try
            Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)
            oCurrentAlignment = tm.GetObject(oCurrentAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
        Catch
        End Try

        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        '----------------------------------------------------------------
        ' Get the Logical Assignments and the superElevation slope
        If corridorState.Mode <> CorridorMode.Layout Then
            Try
                If vUseSuperelevationSlope <> 0 Then
                    Dim nVersion As Integer
                    nVersion = Utilities.GetVersionInt(corridorState)

                    If nVersion < 2012 Then
                        If (vSide = Utilities.Left) Then
                            Select Case vUseSuperelevationSlope
                                Case 1
                                    vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                                Case 2
                                    vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                                Case 3
                                    vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope
                                Case 4
                                    vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.LeftInShoulderCrossSlope
                            End Select
                        Else
                            Select Case vUseSuperelevationSlope
                                Case 1
                                    vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                                Case 2
                                    vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                                Case 3
                                    vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.RightOutShoulderCrossSlope
                                Case 4
                                    vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                                    slopeType = SuperelevationCrossSegmentType.RightInShoulderCrossSlope
                            End Select
                        End If
                        slopeForAOR = vCrossSlope
                        supportAOR = True
                    Else
                        ' 0 - No; 1 - Left Inside Lane; 2 - Left Outside Lane; 3 - Right Inside Lane; 4 - Right Outside Lane; 5 - Left Inside Shoulder; 6 - Left Outside Shoulder; 7 - Right Inside Shoulder; 8 - Right Outside Shoulder
                        Select Case vUseSuperelevationSlope
                            Case 1
                                vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInLaneCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.LeftInLaneCrossSlope
                            Case 2
                                vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                            Case 3
                                vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInLaneCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.RightInLaneCrossSlope
                            Case 4
                                vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                            Case 5
                                vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftInShoulderCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.LeftInShoulderCrossSlope
                            Case 6
                                vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope
                            Case 7
                                vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightInShoulderCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.RightInShoulderCrossSlope
                            Case 8
                                vCrossSlope = oCurrentAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutShoulderCrossSlope, True)
                                slopeType = SuperelevationCrossSegmentType.RightOutShoulderCrossSlope
                        End Select
                        slopeForAOR = vCrossSlope
                        supportAOR = True
                    End If
                End If
            Catch
            End Try

            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vCrossSlope = -vCrossSlope
            End If

            'Dim oTargetHA As Alignment
            Dim offsetTarget As WidthOffsetTarget 'width or offset target
            offsetTarget = Nothing
            Try
                offsetTarget = oParamsOffsetTarget.Value("TargetHA")
            Catch
                offsetTarget = Nothing
            End Try

            If Not offsetTarget Is Nothing Then
                Dim dTempOffset As Double
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oCurrentAlignmentId, _
                                                                       oOrigin.Station, _
                                                                       offsetTarget, _
                                                                       Utilities.GetSide(vSide), _
                                                                       dTempOffset, _
                                                                       dXOnTarget, dYOnTarget) Then
                    If (dTempOffset = oOrigin.Offset) Or _
                            ((dTempOffset > oOrigin.Offset) And (vSide = Utilities.Left)) Or _
                            ((dTempOffset < oOrigin.Offset) And (vSide = Utilities.Right)) Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Width alignment", "GenericPavementStructure")
                    Else
                        vWidth = Abs(dTempOffset - oOrigin.Offset)
                    End If
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Width", "GenericPavementStructure")
                End If
            End If

            'Dim oTargetVA As AeccProfile
            'oTargetVA = oParamsProfile.Value("TargetVA")
            'If Not oTargetVA Is Nothing Then
            '    Dim oAlignmentParent As AeccAlignment
            '    oAlignmentParent = oTargetVA.Alignment
            '    Dim dOffsetToTargetVA As Double
            '    Dim dStationOnParentHA As Double
            '    Dim dElevation As Double
            '    Err.Clear()
            '    oCurrentAlignment.DistanceToAlignment(oOrigin.Station, oAlignmentParent, dOffsetToTargetVA, dStationOnParentHA)
            '    If Err.Number = 0 Then
            '        dElevation = oTargetVA.ElevationAt(dStationOnParentHA)
            '        Dim dDeltaH As Double
            '        dDeltaH = dElevation - oOrigin.Elevation
            '        vCrossSlope = dDeltaH / CDbl(vWidth)
            '    Else
            '        RecordWarning(aeccCorridorErrorLogicalNameNotFound, "Elevation", "GenericPavementStructure")
            '    End If
            'End If
            Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
            elevationTarget = Nothing
            Try
                elevationTarget = oParamsElevationTarget.Value("TargetVA")
            Catch
                elevationTarget = Nothing
            End Try

            If Not elevationTarget Is Nothing Then
                Dim dElevation As Double
                Try
                    dElevation = elevationTarget.GetElevation(oCurrentAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))

                    Dim dDeltaH As Double
                    dDeltaH = dElevation - oOrigin.Elevation
                    vCrossSlope = dDeltaH / CDbl(vWidth)
                    supportAOR = False
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Elevation", "GenericPavementStructure")
                End Try
            End If
        Else
            'in layout mode
            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vCrossSlope = -vCrossSlope
            End If
        End If

        '---------------------------------------------------------
        ' Check user input
        If vWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Width", "GenericPavementStructure")
            vWidth = WidthDefault
        End If

        If vShiftWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "ShiftWidth", "GenericPavementStructure")
            vShiftWidth = ShiftWidthDefault
        End If

        If vDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Depth", "GenericPavementStructure")
            vDepth = DepthDefault
        End If

        '*********************************************************
        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        ' Define codes for points, links, shapes
        Dim sInsideTopPointCodesArr() As String
        sInsideTopPointCodesArr = Split(vInsideTopPointCodes, ",")
        Dim sOutsideTopPointCodesArr() As String
        sOutsideTopPointCodesArr = Split(vOutsideTopPointCodes, ",")
        Dim sOutsideBottomPointCodesArr() As String
        sOutsideBottomPointCodesArr = Split(vOutsideBottomPointCodes, ",")
        Dim sInsideBottomPointCodesArr() As String
        sInsideBottomPointCodesArr = Split(vInsideBottomPointCodes, ",")
        Dim sTopLinkCodesArr() As String
        sTopLinkCodesArr = Split(vTopLinkCodes, ",")
        Dim sBottomLinkCodesArr() As String
        sBottomLinkCodesArr = Split(vBottomLinkCodes, ",")
        Dim sRightLinkCodesArr() As String
        sRightLinkCodesArr = Split(vRightLinkCodes, ",")
        Dim sLeftLinkCodesArr() As String
        sLeftLinkCodesArr = Split(vLeftLinkCodes, ",")
        Dim sShapeCodesArr() As String
        sShapeCodesArr = Split(vShapeCodes, ",")

        '---------------------------------------------------------
        ' Create the subassembly points
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim dHorzArray(0 To 4) As Double
        Dim dVertArray(0 To 4) As Double

        dHorzArray(1) = 0.0#
        dVertArray(1) = 0.0#

        dHorzArray(2) = dFlip * (vWidth + vShiftWidth)
        dVertArray(2) = (vWidth + vShiftWidth) * vCrossSlope

        dHorzArray(3) = dHorzArray(1)
        dVertArray(3) = dVertArray(1) - vDepth

        If vDeflectOuterVerticalFace = Utilities.ITrue Then
            dHorzArray(4) = dHorzArray(2) + dFlip * vDepth / Abs(vOuterEdgeSlope)
            dVertArray(4) = dVertArray(3) + Abs(dHorzArray(4)) * vCrossSlope
        Else
            dHorzArray(4) = dHorzArray(2)
            dVertArray(4) = dVertArray(2) - vDepth
        End If

        Dim oPoint1 As Point
        oPoint1 = corridorPoints.Add(dHorzArray(1), dVertArray(1), "")
        Dim iIndex As Integer
        For iIndex = 0 To UBound(sInsideTopPointCodesArr)
            Try
                oPoint1.Codes.TryAdd(sInsideTopPointCodesArr(iIndex))
            Catch
            End Try
        Next iIndex

        Dim oPoint2 As Point
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), "")
        For iIndex = 0 To UBound(sOutsideTopPointCodesArr)
            Try
                oPoint2.Codes.TryAdd(sOutsideTopPointCodesArr(iIndex))
            Catch
            End Try
        Next iIndex

        'defect 1011477
        Dim oPoint3 As Point
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), "")
        For iIndex = 0 To UBound(sInsideBottomPointCodesArr)
            Try
                oPoint3.Codes.TryAdd(sInsideBottomPointCodesArr(iIndex))
            Catch
            End Try
        Next iIndex

        'defect 1011477
        Dim oPoint4 As Point
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), "")
        For iIndex = 0 To UBound(sOutsideBottomPointCodesArr)
            Try
                oPoint4.Codes.TryAdd(sOutsideBottomPointCodesArr(iIndex))
            Catch
            End Try
        Next iIndex

        '---------------------------------------------------------
        ' Create the subassembly links

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim oLinkPointArray(1) As Point
        Dim oLinkArray(3) As Link

        oLinkPointArray(0) = oPoint1
        oLinkPointArray(1) = oPoint2
        oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")
        For iIndex = 0 To UBound(sTopLinkCodesArr)
            Try
                oLinkArray(0).Codes.TryAdd(sTopLinkCodesArr(iIndex))
            Catch
            End Try
        Next iIndex

        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint4
        oLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, "")
        For iIndex = 0 To UBound(sRightLinkCodesArr)
            Try
                oLinkArray(1).Codes.TryAdd(sRightLinkCodesArr(iIndex))
            Catch
            End Try
        Next iIndex

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint3
        oLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, "")
        For iIndex = 0 To UBound(sBottomLinkCodesArr)
            Try
                oLinkArray(2).Codes.TryAdd(sBottomLinkCodesArr(iIndex))
            Catch
            End Try
        Next iIndex

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint1
        oLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, "")
        For iIndex = 0 To UBound(sLeftLinkCodesArr)
            Try
                oLinkArray(3).Codes.TryAdd(sLeftLinkCodesArr(iIndex))
            Catch
            End Try
        Next iIndex

        '---------------------------------------------------------
        ' Create the subassembly shapes

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oShape1 As Autodesk.Civil.DatabaseServices.Shape
        oShape1 = corridorShapes.Add(oLinkArray, "")
        For iIndex = 0 To UBound(sShapeCodesArr)
            Try
                oShape1.Codes.TryAdd(sShapeCodesArr(iIndex))
            Catch
            End Try
        Next iIndex

        '---------------------------------------------------------
        ' Create the output parameter
        Dim oParam As IParam

        oParam = oParamsLong.Add("Side", vSide)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7580"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("TopWidth", Abs(dHorzArray(2)))
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7581"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("BottomWidth", Abs(dHorzArray(4)))
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7582"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("Depth", vDepth)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7583"
            oParam.Access = ParamAccessType.Output
        End If

        oParam = oParamsDouble.Add("CrossSlope", vCrossSlope)
        If Not oParam Is Nothing Then
            oParam.DisplayName = "7584"
            oParam.Access = ParamAccessType.Output
        End If

        'save AOR(Axis of Rotation) information to CorridorState

        If (supportAOR) Then

            Dim vReverseSE As Boolean = False
            If vSlopeDirection = Utilities.SlopeDirection.TowardsCrown Then
                vReverseSE = True
            End If

            corridorState.SetAxisOfRotationInformation(False, slopeForAOR, slopeType, vReverseSE)

        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("Side", vSide)
        oParamsDouble.Add("Width", Math.Abs(vWidth))
        oParamsDouble.Add("ShiftWidth", vShiftWidth)
        oParamsDouble.Add("DefaultCrossSlope", vDefaultCrossSlope) 'Not "vCrossSlope"
        oParamsLong.Add("UseSuperelevationSlope", vUseSuperelevationSlope)
        oParamsDouble.Add("Depth", vDepth)
        oParamsLong.Add("DeflectOuterVerticalFace", vDeflectOuterVerticalFace)
        oParamsDouble.Add("OuterEdgeSlope", vOuterEdgeSlope)

    End Sub
End Class
