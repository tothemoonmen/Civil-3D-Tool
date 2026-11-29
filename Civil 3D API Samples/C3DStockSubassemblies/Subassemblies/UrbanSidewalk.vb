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
' *************************************************************************
' *************************************************************************
' *************************************************************************
'          Name: UrbanSideWalk
'
'   Description: The UrbanSidewalk subassembly inserts links for a concrete
'                sidewalk with inside and outside grass boulevards.
'
' Logical Names: Name                   Type        Optional   Default value    Description
'                ----------------------------------------------------------------------------------------------------------------
'                TargetHA_Alignment      Alignment   yes        none             May be used to override the fixed Inside Boulevard Width and tie the inside edge-of-sidewalk to an offset alignment.
'                TargetHA_Alignment2     Alignment   yes        none             May be used to override the fixed Width of Sidewalk and tie the outside edge-of-sidewalk to an offset alignment.
'                TargetHA_Alignment3     Alignment   yes        none             May be used to override the fixed outside Boulevard Width with an offset alignment.
'                TargetVA_Profile        Profile     yes        none             May be used to override the fixed outside Boulevard Width with an offset alignment.
'
'    Parameters: Name                          Type     Optional   Default Value    Description
'                ----------------------------------------------------------------------------------
'                Side                    Integer     yes       g_iRight            Indicates which side the subassembly is inserted towards
'                InsideBoulevardWidth       double      yes       0.0ft             Width of the inside grass boulevard
'                SidewalkWidth              double      yes       5.0ft             Width of the concrete sidewalk
'                OutsideBoulevardWidth      double      yes       0.0ft             Width of the outside grass boulevard
'                %Slope                     double      yes       0.02                %slope of the sidewalk and grass strips
'                Depth                      double      yes       0.333ft           Depth of concrete for the sidewalk
'                ------------------------------------------------------------------------------------
Public Class UrbanSidewalk
    Inherits SATemplate

    Private Const SideDefault = Utilities.Right
    Private Const InsideBoulevardWidthDefault = 0
    Private Const SidewalkWidthDefault = 5
    Private Const OutsideBoulevardWidthDefault = 0
    Private Const SlopeDefault = 0.02
    Private Const DepthDefault = 0.333

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        '----------------------------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("TargetHA_Alignment", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "7190"
        oParamLong = oParamsLong.Add("TargetHA_Alignment2", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "7191"
        oParamLong = oParamsLong.Add("TargetHA_Alignment3", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "7192"
        oParamLong = oParamsLong.Add("TargetVA_Profile", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "7193"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong
        ' Add the input parameters we use in this script

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("InsideBoulevardWidth", InsideBoulevardWidthDefault)
        oParamsDouble.Add("SidewalkWidth", SidewalkWidthDefault)
        oParamsDouble.Add("OutsideBoulevardWidth", OutsideBoulevardWidthDefault)
        oParamsDouble.Add("Slope", SlopeDefault)
        oParamsDouble.Add("Depth", DepthDefault)
    End Sub

    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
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

        Dim vInsideBoulevardWidth As Double
        Try
            vInsideBoulevardWidth = oParamsDouble.Value("InsideBoulevardWidth")
        Catch
            vInsideBoulevardWidth = InsideBoulevardWidthDefault
        End Try


        Dim vSidewalkWidth As Double
        Try
            vSidewalkWidth = oParamsDouble.Value("SidewalkWidth")
        Catch
            vSidewalkWidth = SidewalkWidthDefault
        End Try


        Dim vOutsideBoulevardWidth As Double
        Try
            vOutsideBoulevardWidth = oParamsDouble.Value("OutsideBoulevardWidth")
        Catch
            vOutsideBoulevardWidth = OutsideBoulevardWidthDefault
        End Try


        Dim vSlope As Double
        Try
            vSlope = oParamsDouble.Value("Slope")
        Catch
            vSlope = SlopeDefault
        End Try


        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'converting slope to X:1 format
            vSlope = 1 / vSlope
        Else
            'R2005
            'converting slope to X:1 format
            vSlope = 100 / vSlope
        End If

        Dim vDepth As Double
        Try
            vDepth = oParamsDouble.Value("Depth")
        Catch
            vDepth = DepthDefault
        End Try


        'Checking input parameter
        If (vInsideBoulevardWidth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Inside Boulevard Width", "UrbanSidewalk")
            vInsideBoulevardWidth = InsideBoulevardWidthDefault
        End If

        If (vOutsideBoulevardWidth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Outside Boulevard Width", "UrbanSidewalk")
            vOutsideBoulevardWidth = OutsideBoulevardWidthDefault
        End If

        If (vDepth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Depth", "UrbanSidewalk")
            vDepth = DepthDefault
        End If

        If (vSidewalkWidth < 0) Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Sidewalk Width ", "UrbanSidewalk")
            vSidewalkWidth = SidewalkWidthDefault
        End If

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignmentId As ObjectId
        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        Dim dInsideBoulevardWidth As Double
        Dim dSidewalkWidth As Double
        Dim dOutsideBoulevardWidth As Double
        Dim dSlope As Double
        dInsideBoulevardWidth = vInsideBoulevardWidth
        dSidewalkWidth = vSidewalkWidth
        dOutsideBoulevardWidth = vOutsideBoulevardWidth
        dSlope = vSlope

        If (corridorState.Mode <> CorridorMode.Layout) Then

            Dim oTargetHA_OffsetTarget As WidthOffsetTarget = Nothing
            Try
                oTargetHA_OffsetTarget = oParamsOffsetTarget.Value("TargetHA_Alignment")
            Catch
            End Try

            If Not oTargetHA_OffsetTarget Is Nothing Then
                Dim dXOnTarget As Double
                Dim dYOnTarget As Double
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oTargetHA_OffsetTarget, Utilities.GetSide(vSide), dInsideBoulevardWidth, dXOnTarget, dYOnTarget) Then
                    ' -----------------------------------------------------------------------------------
                    ' verify alignment
                    If vSide = Utilities.Right And dInsideBoulevardWidth < oOrigin.Offset _
                        Or vSide = Utilities.Left And dInsideBoulevardWidth > oOrigin.Offset Then

                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "TargetHA_Alignment", "UrbanSidewalk")
                        ' Exit sub
                        Exit Sub
                    Else
                        dInsideBoulevardWidth = dInsideBoulevardWidth - oOrigin.Offset
                        dInsideBoulevardWidth = Abs(dInsideBoulevardWidth)
                    End If
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_Alignment", "UrbanSidewalk")
                    dInsideBoulevardWidth = vInsideBoulevardWidth
                End If
            End If

            Dim dXOnTarget2 As Double
            Dim dYOnTarget2 As Double
            Dim oTargetHA_OffsetTarget2 As WidthOffsetTarget = Nothing
            Try
                oTargetHA_OffsetTarget2 = oParamsOffsetTarget.Value("TargetHA_Alignment2")
            Catch

            End Try

            If Not oTargetHA_OffsetTarget2 Is Nothing Then

                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oTargetHA_OffsetTarget2, Utilities.GetSide(vSide), dSidewalkWidth, dXOnTarget2, dYOnTarget2) Then
                    ' -----------------------------------------------------------------------------------
                    ' verify alignment
                    If Abs(dSidewalkWidth) < Abs(dInsideBoulevardWidth) + Abs(oOrigin.Offset) Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "TargetHA_Alignment2", "UrbanSidewalk")
                        ' Exit sub
                        Exit Sub
                    Else
                        dSidewalkWidth = Abs(dSidewalkWidth) - Abs(dInsideBoulevardWidth) - Abs(oOrigin.Offset)
                    End If
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_Alignment2", "UrbanSidewalk")
                    dSidewalkWidth = vSidewalkWidth
                End If
            End If

            Dim dXOnTarget3 As Double
            Dim dYOnTarget3 As Double
            Dim oTargetHA_OffsetTarget3 As WidthOffsetTarget = Nothing
            Try
                oTargetHA_OffsetTarget3 = oParamsOffsetTarget.Value("TargetHA_Alignment3")
            Catch

            End Try

            If Not oTargetHA_OffsetTarget3 Is Nothing Then
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, corridorState.CurrentStation, oTargetHA_OffsetTarget3, Utilities.GetSide(vSide), dOutsideBoulevardWidth, dXOnTarget3, dYOnTarget3) Then
                    ' -----------------------------------------------------------------------------------
                    ' verify alignment
                    If Abs(dOutsideBoulevardWidth) < Abs(dSidewalkWidth) + Abs(dInsideBoulevardWidth) + Abs(oOrigin.Offset) Then
                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "TargetHA_Alignment3", "UrbanSidewalk")
                        ' Exit sub
                        Exit Sub
                    Else
                        dOutsideBoulevardWidth = Abs(dOutsideBoulevardWidth) - Abs(dSidewalkWidth) - Abs(dInsideBoulevardWidth) - Abs(oOrigin.Offset)
                    End If
                Else
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetHA_Alignment3", "UrbanSidewalk")
                    dOutsideBoulevardWidth = vOutsideBoulevardWidth
                End If
            End If

            Dim oTargetVA_ElevationTarget As SlopeElevationTarget = Nothing
            Try
                oTargetVA_ElevationTarget = oParamsElevationTarget.Value("TargetVA_Profile")
            Catch

            End Try
            If Not oTargetVA_ElevationTarget Is Nothing Then
                Dim dOffsetElev As Double
                Try
                    dOffsetElev = oTargetVA_ElevationTarget.GetElevation(oAlignmentId, corridorState.CurrentStation, Utilities.GetSide(vSide)) - oOrigin.Elevation

                    dSlope = dOffsetElev / (dInsideBoulevardWidth + dSidewalkWidth + dOutsideBoulevardWidth)
                    If sVersion <> Utilities.R2005 Then
                        dSlope = 1 / dSlope
                    Else
                        dSlope = 100 / dSlope
                    End If
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "TargetVA_Profile", "UrbanSidewalk")
                End Try
            End If

        End If


        '---------------------------------------------------------
        ' flip about Y-axis

        'On Error GoTo ErrorHandler

        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        Dim oLinkPointArray(0 To 1) As Point
        Dim oShapeLinkArray(0 To 3) As Link

        Dim nLink1 As Link

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        '--------------------------------------------------------
        Dim vOffsetForVerticalFace As Double
        vOffsetForVerticalFace = 0

        Dim dHorzArray(0 To 6) As Double
        Dim dVertArray(0 To 6) As Double

        'from 1 to 6 corresponding to P1 to P6
        dHorzArray(1) = oOrigin.Offset - oOrigin.Offset
        dVertArray(1) = oOrigin.Elevation - oOrigin.Elevation

        dHorzArray(2) = dFlip * dInsideBoulevardWidth
        dVertArray(2) = dInsideBoulevardWidth / dSlope

        dHorzArray(3) = dFlip * (dInsideBoulevardWidth + dSidewalkWidth)
        dVertArray(3) = (dInsideBoulevardWidth + dSidewalkWidth) / dSlope

        dHorzArray(4) = dFlip * (dInsideBoulevardWidth + dSidewalkWidth + dOutsideBoulevardWidth)
        dVertArray(4) = (dInsideBoulevardWidth + dSidewalkWidth + dOutsideBoulevardWidth) / dSlope

        dHorzArray(5) = dHorzArray(2) + dFlip * vOffsetForVerticalFace
        dVertArray(5) = dVertArray(2) - vDepth

        dHorzArray(6) = dHorzArray(3) - dFlip * vOffsetForVerticalFace
        dVertArray(6) = dVertArray(3) - vDepth

        Dim oPointArray(0 To 6) As Point
        Dim iLoop As Integer

        For iLoop = 1 To 6 ' the total number of points in this subassembly is 6
            oPointArray(iLoop) = corridorPoints.Add(dHorzArray(iLoop), dVertArray(iLoop), "")
        Next
        'Add code for point2 and point3
        oPointArray(2).Codes.TryAdd(Codes.SidewalkIn.Code)
        oPointArray(3).Codes.TryAdd(Codes.SidewalkOut.Code)

        oLinkPointArray(0) = oPointArray(1)
        oLinkPointArray(1) = oPointArray(2)
        nLink1 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        nLink1.Codes.TryAdd(Codes.Datum.Code)
        nLink1.Codes.TryAdd(Codes.Sod.Code)

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(4)
        nLink1 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        nLink1.Codes.TryAdd(Codes.Datum.Code)
        nLink1.Codes.TryAdd(Codes.Sod.Code)

        oLinkPointArray(0) = oPointArray(2)
        oLinkPointArray(1) = oPointArray(3)
        oShapeLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oShapeLinkArray(0).Codes.TryAdd(Codes.Sidewalk.Code)

        oLinkPointArray(0) = oPointArray(3)
        oLinkPointArray(1) = oPointArray(6)
        oShapeLinkArray(1) = oCorridorLinks.Add(oLinkPointArray, Codes.Sidewalk.Code)
        oShapeLinkArray(1).Codes.TryAdd(Codes.Datum.Code)

        oLinkPointArray(0) = oPointArray(6)
        oLinkPointArray(1) = oPointArray(5)
        oShapeLinkArray(2) = oCorridorLinks.Add(oLinkPointArray, Codes.Sidewalk.Code)
        oShapeLinkArray(2).Codes.TryAdd(Codes.Datum.Code)

        oLinkPointArray(0) = oPointArray(5)
        oLinkPointArray(1) = oPointArray(2)
        oShapeLinkArray(3) = oCorridorLinks.Add(oLinkPointArray, Codes.Sidewalk.Code)
        oShapeLinkArray(3).Codes.TryAdd(Codes.Datum.Code)

        corridorShapes.Add(oShapeLinkArray, Codes.Sidewalk.Code)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("InsideBoulevardWidth", dInsideBoulevardWidth) ' Not "vInsideBoulevardWidth"
        oParamsDouble.Add("SidewalkWidth", dSidewalkWidth) ' Not "vSidewalkWidth"
        oParamsDouble.Add("OutsideBoulevardWidth", dOutsideBoulevardWidth) ' Not "vOutsideBoulevardWidth"
        oParamsDouble.Add("Depth", vDepth)
        If sVersion <> Utilities.R2005 Then
            'converting slope to 1:X format
            dSlope = 1 / dSlope
        Else
            'R2005
            'converting slope to 1:X format
            dSlope = 100 / dSlope
        End If
        oParamsDouble.Add("Slope", dSlope) ' Not "vSlope"

    End Sub

End Class
