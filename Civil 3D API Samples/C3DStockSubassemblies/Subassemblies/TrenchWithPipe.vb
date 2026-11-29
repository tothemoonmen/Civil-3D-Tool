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
'          Name: TrenchWithPipe
'
'   Description: The subassembly is used to create stone filled drain structure with a circular pipe inside as shown in the following illustration
'
' Logical Names: Name                       Type       Optional  Description
'                --------------------------------------------------------------
'                DepthProfile              Profile    Yes       Depth of the subassembly can be optionally be overriden from a profile elevation.
' Input Parameters: Name               Type     Optional   Default Value    Description
'                ------------------------------------------------------------------
'                Side                  long     no         g_iRight         Indicates which side the subassembly is inserted.
'                AttachmentPoint       long     No         2(Top Corner)    Specifies location of subassembly attachment point. String; (a) Top center; (b) Bottom center, (c) Top corner   Top corner
'                BottomWidth           double   No         1.0              Bottom width of trench
'                TopWidth              double   No         1.5              Top width of trench
'                Depth                 double   No         2.0              Depth of trench
'                BeddingDepth          double   No         0.6              Depth of the pipe bedding over trench bottom
'                DrainPipeDiameter     double   No         0.6              Diameter of drain pipe
'                PipeThickness         double   No         0.1              Thickness of the pipe material


'Output Parameters: Name               Type              Description
'                ------------------------------------------------------------------
'                None
Public Class TrenchWithPipe
    Inherits SATemplate
    Private Const Side = Utilities.Right
    Private Const AttachmentPoint = 2
    Private Const BottomWidthDefault = 1.0#
    Private Const TopWidthDefault = 1.5
    Private Const DepthDefault = 2.0#
    Private Const BeddingDepthDefault = 0.6
    Private Const DrainPipeDiameterDefault = 0.6
    Private Const PipeThicknessDefault = 0.1

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong

        oParamLong = oParamsLong.Add("DepthProfile", ParamLogicalNameType.Profile)
        oParamLong.DisplayName = "8690"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsLong.Add("Side", Side)

        oParamsLong.Add("AttachmentPoint", AttachmentPoint)
        oParamsDouble.Add("BottomWidth", BottomWidthDefault)
        oParamsDouble.Add("TopWidth", TopWidthDefault)
        oParamsDouble.Add("Depth", DepthDefault)
        oParamsDouble.Add("BeddingDepth", BeddingDepthDefault)
        oParamsDouble.Add("DrainPipeDiameter", DrainPipeDiameterDefault)
        oParamsDouble.Add("PipeThickness", PipeThicknessDefault)
    End Sub

    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager

        Dim oParamsProfile As ParamProfileCollection
        oParamsProfile = corridorState.ParamsProfile

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble
        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

        '-------------------------------------------------------
        ' TrenchWithPipe dimensions
        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = Side
        End Try


        Dim vAttachmentPoint As Long
        Try
            vAttachmentPoint = oParamsLong.Value("AttachmentPoint")
        Catch
            vAttachmentPoint = AttachmentPoint
        End Try


        Dim vBottomWidth As Double
        Try
            vBottomWidth = oParamsDouble.Value("BottomWidth")
        Catch
            vBottomWidth = BottomWidthDefault
        End Try


        Dim vTopWidth As Double
        Try
            vTopWidth = oParamsDouble.Value("TopWidth")
        Catch
            vTopWidth = TopWidthDefault
        End Try


        Dim vDepth As Double
        Try
            vDepth = oParamsDouble.Value("Depth")
        Catch
            vDepth = DepthDefault
        End Try


        Dim vBeddingDepth As Double
        Try
            vBeddingDepth = oParamsDouble.Value("BeddingDepth")
        Catch
            vBeddingDepth = BeddingDepthDefault
        End Try


        Dim vDrainPipeDiameter As Double
        Try
            vDrainPipeDiameter = oParamsDouble.Value("DrainPipeDiameter")
        Catch
            vDrainPipeDiameter = DrainPipeDiameterDefault
        End Try


        Dim vPipeThickness As Double
        Try
            vPipeThickness = oParamsDouble.Value("PipeThickness")
        Catch
            vPipeThickness = PipeThicknessDefault
        End Try


        ' flip about Y-axis
        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
        Else
        End If

        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oCurrentAlignmentId As ObjectId
        Dim oOrigin As New PointInMem
        Utilities.GetAlignmentAndOrigin(corridorState, oCurrentAlignmentId, oOrigin)

        '----------------------------------------------------------------
        ' Get the Logical Assignments and the superElevation slope
        If corridorState.Mode <> CorridorMode.Layout Then
            'Dim oTargetVA As AeccProfile
            'oTargetVA = oParamsProfile.Value("DepthProfile")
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
            '        If vAttachmentPoint = 1 Then 'attachment point is on the bottom link, so the profile should be top link
            '            vDepth = dElevation - oOrigin.Elevation
            '        Else 'attachment point is on the top link, so the profile should be bottom link
            '            vDepth = oOrigin.Elevation - dElevation
            '        End If
            '    Else
            '        Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Depth Profile", "TrenchWithPipe")
            '    End If
            'End If
            Dim oTargetVAId As ObjectId = Nothing
            Try
                oTargetVAId = oParamsProfile.Value("DepthProfile")
            Catch
            End Try

            If Not oTargetVAId = Nothing Then
                Dim dOffsetToTargetVA As Double
                Dim dStationOnParentHA As Double
                Dim dElevation As Double
                Try
                    Dim oTargetVA As Profile
                    Dim oCurrentAlignment As Alignment
                    Dim oAlignmentParent As Alignment
                    oTargetVA = tm.GetObject(oTargetVAId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                    oCurrentAlignment = tm.GetObject(oCurrentAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                    oAlignmentParent = tm.GetObject(oTargetVA.AlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
                    oCurrentAlignment.DistanceToAlignment(oOrigin.Station, oAlignmentParent, Utilities.GetSide(vSide), dOffsetToTargetVA, dStationOnParentHA)

                    Try
                        dElevation = oTargetVA.ElevationAt(dStationOnParentHA)
                    Catch
                    End Try

                    If vAttachmentPoint = 1 Then 'attachment point is on the bottom link, so the profile should be top link
                        vDepth = dElevation - oOrigin.Elevation
                    Else 'attachment point is on the top link, so the profile should be bottom link
                        vDepth = oOrigin.Elevation - dElevation
                    End If
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Depth Profile", "TrenchWithPipe")
                End Try

            End If
        End If


        '---------------------------------------------------------
        ' Check user input
        If vBottomWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "BottomWidth", "TrenchWithPipe")
            vBottomWidth = BottomWidthDefault
        End If

        If vTopWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "TopWidth", "TrenchWithPipe")
            vTopWidth = TopWidthDefault
        End If

        If vDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Depth", "TrenchWithPipe")
            vDepth = DepthDefault
        End If

        If vBeddingDepth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "BeddingDepth", "TrenchWithPipe")
            vBeddingDepth = BeddingDepthDefault
        End If

        If vDrainPipeDiameter <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "DrainPipeDiameter", "TrenchWithPipe")
            vDrainPipeDiameter = DrainPipeDiameterDefault
        End If

        If vPipeThickness < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "PipeThickness", "TrenchWithPipe")
            vPipeThickness = PipeThicknessDefault
        End If


        'On Error GoTo ErrorHandler

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Create the subassembly points & links
        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points
        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links
        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim oPoint2 As Point
        Dim oPoint3 As Point
        Dim oPoint4 As Point
        Dim oPoint5 As Point

        Dim oLinkPointArray(1) As Point
        Dim oLink1 As Link
        Dim oLink2 As Link
        Dim oLink3 As Link
        Dim oLink4 As Link

        Dim oShape1LinkArray(0 To 3) As Link
        Dim oShape2LinkArray(0 To 39) As Link

        'cal the trench shape
        Dim dHorzArray(0 To 7) As Double
        Dim dVertArray(0 To 7) As Double

        If vAttachmentPoint = 0 Then 'Top Center
            dHorzArray(4) = -dFlip * vTopWidth / 2.0#
            dVertArray(4) = 0.0#
        ElseIf vAttachmentPoint = 1 Then 'Bottom Center
            dHorzArray(4) = -dFlip * vTopWidth / 2
            dVertArray(4) = vDepth
        Else 'Top Corner
            dHorzArray(4) = 0.0#
            dVertArray(4) = 0.0#
        End If

        dHorzArray(3) = dHorzArray(4) + dFlip * vTopWidth
        dVertArray(3) = dVertArray(4)
        dHorzArray(1) = dHorzArray(4) + dFlip * vTopWidth / 2.0#
        dVertArray(1) = dVertArray(4) - vDepth
        dHorzArray(5) = dHorzArray(1) - dFlip * vBottomWidth / 2.0#
        dVertArray(5) = dVertArray(1)
        dHorzArray(2) = dHorzArray(1) + dFlip * vBottomWidth / 2.0#
        dVertArray(2) = dVertArray(1)
        dHorzArray(6) = dHorzArray(1)
        dVertArray(6) = dVertArray(1) + vBeddingDepth + vDrainPipeDiameter / 2.0# + vPipeThickness
        dHorzArray(7) = dHorzArray(6)
        dVertArray(7) = dVertArray(6) - vDrainPipeDiameter / 2.0#

        corridorPoints.Add(dHorzArray(1), dVertArray(1), Codes.DrainBottom.Code)
        oPoint2 = corridorPoints.Add(dHorzArray(2), dVertArray(2), Codes.DrainBottomOutside.Code)
        oPoint3 = corridorPoints.Add(dHorzArray(3), dVertArray(3), Codes.DrainTopOutside.Code)
        oPoint4 = corridorPoints.Add(dHorzArray(4), dVertArray(4), Codes.DrainTopInside.Code)
        oPoint5 = corridorPoints.Add(dHorzArray(5), dVertArray(5), Codes.DrainBottomInside.Code)
        corridorPoints.Add(dHorzArray(6), dVertArray(6), Codes.DrainCenter.Code)
        corridorPoints.Add(dHorzArray(7), dVertArray(7), Codes.FlowLine.Code)

        oLinkPointArray(0) = oPoint4
        oLinkPointArray(1) = oPoint3
        oLink1 = oCorridorLinks.Add(oLinkPointArray, Codes.Top.Code)
        oLink1.Codes.TryAdd(Codes.DrainTop.Code)

        oLinkPointArray(0) = oPoint3
        oLinkPointArray(1) = oPoint2
        oLink4 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
        oLink4.Codes.TryAdd(Codes.DrainBottom.Code)

        oLinkPointArray(0) = oPoint2
        oLinkPointArray(1) = oPoint5
        oLink3 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
        oLink3.Codes.TryAdd(Codes.DrainBottom.Code)

        oLinkPointArray(0) = oPoint5
        oLinkPointArray(1) = oPoint4
        oLink2 = oCorridorLinks.Add(oLinkPointArray, Codes.Datum.Code)
        oLink2.Codes.TryAdd(Codes.DrainBottom.Code)

        oShape1LinkArray(0) = oLink1
        oShape1LinkArray(1) = oLink4
        oShape1LinkArray(2) = oLink3
        oShape1LinkArray(3) = oLink2

        corridorShapes.Add(oShape1LinkArray, Codes.DrainStructure.Code)

        'cal the pipe shape, the circle will be tesselated with 40
        Dim dAng As Double
        dAng = Utilities.PI / 20.0#
        Dim iIndex As Integer
        Dim dHorz As Double
        Dim dVert As Double

        dHorz = dHorzArray(6) + vDrainPipeDiameter / 2.0#
        dVert = dVertArray(6)
        oLinkPointArray(0) = corridorPoints.Add(dHorz, dVert, "")
        For iIndex = 1 To 40
            dHorz = dHorzArray(6) + vDrainPipeDiameter / 2.0# * Cos(iIndex * dAng)
            dVert = dVertArray(6) + vDrainPipeDiameter / 2.0# * Sin(iIndex * dAng)
            oLinkPointArray(1) = corridorPoints.Add(dHorz, dVert, "")
            oShape2LinkArray(iIndex - 1) = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oLinkPointArray(1)
        Next iIndex
        corridorShapes.Add(oShape2LinkArray, Codes.DrainArea.Code)

        dHorz = dHorzArray(6) + (vDrainPipeDiameter / 2.0# + vPipeThickness)
        dVert = dVertArray(6)
        oLinkPointArray(0) = corridorPoints.Add(dHorz, dVert, "")
        For iIndex = 1 To 40
            dHorz = dHorzArray(6) + (vDrainPipeDiameter / 2.0# + vPipeThickness) * Cos(iIndex * dAng)
            dVert = dVertArray(6) + (vDrainPipeDiameter / 2.0# + vPipeThickness) * Sin(iIndex * dAng)
            oLinkPointArray(1) = corridorPoints.Add(dHorz, dVert, "")
            oShape2LinkArray(iIndex - 1) = oCorridorLinks.Add(oLinkPointArray, "")

            oLinkPointArray(0) = oLinkPointArray(1)
        Next iIndex

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add("Side", vSide)
        oParamsLong.Add("AttachmentPoint", vAttachmentPoint)
        oParamsDouble.Add("BottomWidth", vBottomWidth)
        oParamsDouble.Add("TopWidth", vTopWidth)
        oParamsDouble.Add("Depth", vDepth)
        oParamsDouble.Add("BeddingDepth", vBeddingDepth)
        oParamsDouble.Add("DrainPipeDiameter", vDrainPipeDiameter)
        oParamsDouble.Add("PipeThickness", vPipeThickness)

    End Sub

End Class
