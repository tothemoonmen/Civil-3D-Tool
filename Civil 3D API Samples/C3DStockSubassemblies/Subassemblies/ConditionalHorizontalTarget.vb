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


Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager
Imports System.Math


Public Class ConditionalHorizontalTarget
    Inherits SATemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: ConditionalHorizontalTarget
    '
    '   Description: The Conditional subassembly is used to conditionally control the continued processing of an assembly being 
    '          applied at each application station in a corridor model.  The conditional logic is based on a determination if at 
    '          subassembly's current station, a target alignment, feature line, or polyline can be located and is within
    '          an maximum offset distance.
    '
    '
    ' Logical Names: Name              Type      Optional   Default value    Description
    '                -------------------------------------------------------------------
    '                Target            Alignment no         none             Alignment, feature line, or polyline that is used
    '                                                                        to determine if it exists at the current station
    '                                                                        being processed.
    '
    '    Parameters: Name                   Type             Optional   Default Value    Description
    '                ------------------------------------------------------------------
    '                Side	                Side             No         Right            Indicates which side the subassembly is inserted towards.	Left/Right
    '                LayoutWidth	        double,positive  No         12.0'            Sets the layout mode width.(Subassembly does not create any design mode points, links, or shapes.)	
    '                LayoutGrade	        double,positive  No         4:1              Sets the layout mode grade. Defined as run-over-rise. (Subassembly does not create any design mode points, links, or shapes.)
    '                Type	                Enum             No         Found            Indicates the type of situation that the subassembly should check itself against the target. (Found / Not Found)
    '                MaximumDistance	    double,positive  No         9999.0'          Specifies the maximum distance that is to be used when a target is found (and still be considered the Found situation.)

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const SideDefault = Utilities.Right
    Private Const LayoutWidthDefault = 12.0
    Private Const LayoutGradeDefault = 1.0
    Private Const TypeDefault = Utilities.FoundOrNotFound.FoundSituation
    Private Const MaximumDistanceDefault = 9999.0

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

        oParamLong = oParamsLong.Add("Target", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "12290"

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)

        MyBase.GetInputParametersImplement(corridorState)
        'On Error GoTo ErrorHandler ''

        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsDouble.Add("LayoutWidth", LayoutWidthDefault)
        oParamsDouble.Add("LayoutGrade", LayoutGradeDefault)
        oParamsLong.Add("Type", TypeDefault)
        oParamsDouble.Add("MaximumDistance", MaximumDistanceDefault)

    End Sub

    ' --------------------------------------------------------------------------
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        '************************************************
        'On Error GoTo ErrorHandler

        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes

        Dim db As Database = HostApplicationServices.WorkingDatabase
        Dim tm As DBTransactionManager = db.TransactionManager

        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        '************************************************

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try

        Dim vLayoutWidth As Double
        Try
            vLayoutWidth = oParamsDouble.Value("LayoutWidth")
        Catch
            vLayoutWidth = LayoutWidthDefault
        End Try

        Dim vLayoutGrade As Double
        Try
            vLayoutGrade = oParamsDouble.Value("LayoutGrade")
        Catch
            vLayoutGrade = LayoutGradeDefault
        End Try

        Dim vType As Long
        Try
            vType = oParamsLong.Value("Type")
            If vType = 0 Then
                vType = Utilities.FoundOrNotFound.NotFoundSituation
            Else
                vType = Utilities.FoundOrNotFound.FoundSituation
            End If
        Catch
            vType = TypeDefault
        End Try

        Dim vMaximumDistance As Double
        Try
            vMaximumDistance = oParamsDouble.Value("MaximumDistance")
        Catch
            vMaximumDistance = MaximumDistanceDefault
        End Try

        '---------------------------------------------------------
        ' Check user input
        If vLayoutWidth <= 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanOrEqualToZero, "Layout Width", "ConditionalHorizontalTarget")
            vLayoutWidth = LayoutWidthDefault
        End If

        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        'Dim oAlignment As AeccAlignment
        Dim oAlignmentId As ObjectId
        Dim oOrigin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)

        '---------------------------------------------------------
        '---------------------------------------------------------

        Dim flip As Double
        flip = 1.0#
        If vSide = Utilities.Left Then
            flip = -1.0#
        End If

        If (corridorState.Mode = CorridorMode.Layout) Then

            '---------------------------------------------------------
            'add a couple of points, the second of which will be the loop point for subsequent subassemblies,
            'we update the coordinates of the loop point depending on where the point ends up being drawn

            Dim yFlip As Double
            yFlip = 1.0#
            If vType = Utilities.FoundOrNotFound.FoundSituation Then
                yFlip = -1.0#
            End If

            Dim oPoint1 As Point
            oPoint1 = corridorPoints.Add(0.0#, 0.0#, "")
            oPoint1.IsHidden = True


            Dim oPoint2 As Point
            oPoint2 = corridorPoints.Add(flip * vLayoutWidth, yFlip * vLayoutWidth * Abs(vLayoutGrade), "")

            Dim oLinkPointArray(1) As Point
            Dim oLinkArray(1) As Link

            oLinkPointArray(0) = oPoint1
            oLinkPointArray(1) = oPoint2
            oLinkArray(0) = oCorridorLinks.Add(oLinkPointArray, "")

            corridorState.LayoutModeDisplayType = CorridorLayoutModeDisplay.Conditional
            corridorState.RecordError(CorridorError.CouldNotSolveInLayoutMode, CorridorErrorLevel.Informational, "", "ConditionalHorizontalTarget", False)
            Exit Sub
        End If

        'in design mode
        ' Get offset target we'll be checking for
        Dim oTargetId As WidthOffsetTarget
        Try
            oTargetId = oParamsOffsetTarget.Value("Target")
        Catch
            ' target does not exist...
            If (vType = Utilities.FoundOrNotFound.NotFoundSituation) Then
                'if mode is "Not Found", then continue processing if offset target does not exist
            Else
                'if mode is "Found", and offset doesn't exist, then stop processing
                corridorState.RecordError(CorridorError.StopProcessingConditional, CorridorErrorLevel.None, "", "ConditionalHorizontalTarget", False)
            End If
            Exit Sub
        End Try


        ' target exists...
        Dim oAlignment As ObjectId
        Dim dOffsetHoriz As Double
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double
        Dim bFound As Boolean

        Utilities.GetAlignmentAndOrigin(corridorState, oAlignment, oOrigin)
        bFound = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignment, oOrigin.Station, oTargetId, AlignmentSide.Both, dOffsetHoriz, dXOnTarget, dYOnTarget)

        If (vType = Utilities.FoundOrNotFound.FoundSituation) Then
            ' looking for offset target
            If bFound And (Abs(dOffsetHoriz) < vMaximumDistance) Then
                ' found it, and within maximum distance, continue processing...
                Exit Sub
            Else
                ' didn't find it, or found it but outside maximum distance, quit processing...
                corridorState.RecordError(CorridorError.StopProcessingConditional, CorridorErrorLevel.None, "", "ConditionalHorizontalTarget", False)
                Exit Sub
            End If
        Else
            ' not looking for offset
            If bFound And (Abs(dOffsetHoriz) < vMaximumDistance) Then
                ' but found it, and within maximum distance, quit processing...
                corridorState.RecordError(CorridorError.StopProcessingConditional, CorridorErrorLevel.None, "", "ConditionalHorizontalTarget", False)
                Exit Sub
            End If
        End If

    End Sub

End Class
