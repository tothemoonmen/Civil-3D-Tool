'//(C) Copyright 2025 by Autodesk, Inc.
'//
'//
'//By using this code, you are agreeing to the terms
'//and conditions of the License Agreement that appeared
'//and was accepted upon download or installation
'//(or in connection with the download or installation)
'//of the Autodesk software in which this code is included.
'//All permissions on use of this code are as set forth
'//in such License Agreement provided that the above copyright
'//notice appears in all authorized copies and that both that
'//copyright notice and the limited warranty and
'//restricted rights notice below appear in all supporting 
'//documentation.
'//
'//AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
'//AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
'//MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
'//DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
'//UNINTERRUPTED OR ERROR FREE.
'//
'//Use, duplication, or disclosure by the U.S. Government is subject to 
'//restrictions set forth in FAR 52.227-19 (Commercial Computer
'//Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
'//(Rights in Technical Data and Computer Software), as applicable.
'//

Option Explicit On
Option Strict Off

Imports System.Collections.Generic
Imports PipeNetworkRule.Utilities
Imports PipeNetworkRule.RuleStringResource
Imports PipeNetworkRule.PipeElevationModifer


Public Class StructureDrop
    Inherits RuleTemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: StructureDrop
    '
    '   Description: Enforce a drop rule for each pipe
    '
    '
    '    Parameters: Name            Type    Optional    Default Value    Description
    '                --------------------------------------------------------------
    '                Drop Value      double  no          0.5              specifies drop amount for the structure
    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    Private Const c_dDropAmount = 0.5

    Protected Overrides Sub ApplyRuleImplement(ByVal networkState As PipeNetworkState)
        Dim sDropValue As String
        Dim sDropReferenceLocation As String

        If networkState Is Nothing Then
            Exit Sub
        End If

        sDropValue = STR_STRUCTUREDROP_DROP_VALUE
        sDropReferenceLocation = STR_DROP_REFERENCE_LOCATION

        Dim oStructure As [Structure]
        oStructure = CreateWritableEntity(networkState.CurrentStructureId)

        ' Ensure we have a valid structure
        If oStructure Is Nothing Then
            Exit Sub
        End If

        ' Rule spec states that any activity for this rule is for junction structures only.
        ' I've added the kStruct* enum values above for reference but anything here forward
        ' should be junction structure only. TODO: Expose PartType Enum in COM  => kStructJunction=102

        If oStructure.PartType <> 102 Then
            Exit Sub
        End If

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = networkState.ParamsDouble

        Dim oParamsLong As ParamLongCollection
        oParamsLong = networkState.ParamsLong


        If oParamsDouble Is Nothing Or oParamsLong Is Nothing Then
            Exit Sub
        End If

        Dim dDropReferenceLocation As Integer
        Dim dDropValue As Double

        ' Get the User preferences for drop.
        ' Note, we should probably have a COM enum for the drop reference
        ' location (Crown, Centerline, Invert) although thats hardcoding the
        ' the enum values for this rule, it would be beneficial for readability.

        dDropValue = oParamsDouble.Value(sDropValue)
        dDropReferenceLocation = oParamsLong.Value(sDropReferenceLocation)


        ' If we are in layout mode and we have one pipe connected
        ' then setup a param for the Cover and Slope rule to use later

        If networkState.IsInLayoutMode Then
            Dim oCurPipe As Pipe
            oCurPipe = CreateReadOnlyEntity(networkState.CurrentPipeId)
            If Not oCurPipe Is Nothing Then
                oStructure.ParamsDouble.Add("LastPipeOuterHeight", oCurPipe.OuterHeight)
                oStructure.ParamsDouble.Add("LastPipeWallThickness", oCurPipe.WallThickness)
            End If
        End If

        oStructure.ParamsLong.Add(sDropReferenceLocation, dDropReferenceLocation) ' set these 2 params no matter in layout or not, they would be used in next pipes' 'CoverAndSlope' rule
        oStructure.ParamsDouble.Add(sDropValue, dDropValue)

        'Dim dHighestOutgoing As Double
        'Dim dLowestIncoming As Double
        Dim oLowPipeComingIn As Pipe
        Dim nOutPipe As Integer
        Dim lowElevationComingIn As Double
        oLowPipeComingIn = GetLowestFlowInPipeElevation(oStructure, nOutPipe, lowElevationComingIn)

        If oLowPipeComingIn Is Nothing Or nOutPipe = 0 Then
            Exit Sub
        End If

        ' Drop the out going pipes
        Dim dInnerRadiusLastPipe As Double = GetRadiusOfPipe(oLowPipeComingIn)
        DropPipesFlowingOut(networkState, dDropValue, dDropReferenceLocation, dInnerRadiusLastPipe, lowElevationComingIn)

        ' Last thing to do is resize the structure
        ' based on new Pipe elevations

        oStructure.ResizeByPipeDepths()
    End Sub

    Protected Overrides Sub ValidateRuleImplement(ByVal networkState As PipeNetworkState)
        Dim sMaximumDropValue As String

        If networkState Is Nothing Then
            Exit Sub
        End If

        sMaximumDropValue = STR_MAXIMUM_DROP_VALUE

        Dim oStructure As [Structure]
        oStructure = CreateReadOnlyEntity(networkState.CurrentStructureId)

        ' Ensure we have a valid structure
        If oStructure Is Nothing Then
            Exit Sub
        End If

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = networkState.ParamsDouble

        If oParamsDouble Is Nothing Then
            Exit Sub
        End If

        ' ParamsLong has the Drop Reference Location value.

        Dim oParamsLong As ParamLongCollection
        oParamsLong = networkState.ParamsLong
        If oParamsDouble Is Nothing Or oParamsLong Is Nothing Then
            Exit Sub
        End If

        Dim dMaximumDropValue As Double

        ' Note, we should probably have a COM enum for the drop reference
        ' location (Crown, Centerline, Invert) although thats hardcoding the
        ' the enum values for this rule, it would be beneficial for readability.

        dMaximumDropValue = oParamsDouble.Value(sMaximumDropValue)

        ' Rule spec states that any activity for this rule is for junction structures only.
        ' I've added the kStruct* enum values above for reference but anything here forward
        ' should be junction structure only. TODO: Expose PartType Enum in COM => kStructJunction=102

        If oStructure.PartType <> 102 Then
            Dim strNotification As String
            strNotification = networkState.RuleResourceString(STR_RULE_APPLIES_TO_JUNCTION_STRUCTURES_ONLY)
            networkState.SetErrorMsgOnCurrentPart(sMaximumDropValue, strNotification)
            Exit Sub
        End If

        ' Ensure we have at least two connected pipes
        ' If we have one pipe, theres no in\out conflict

        Dim lPipesCount As Long
        lPipesCount = oStructure.ConnectedPipesCount

        If lPipesCount < 2 Then
            Exit Sub
        End If

        ' Now collect the array of outgoing pipes
        ' and array of incoming pipes

        'TODO_Review    
        Dim inPipes As New List(Of Pipe)
        Dim outPipes As New List(Of Pipe)


        Dim i As Integer
        For i = 0 To lPipesCount - 1

            Dim bFlowOut As Boolean
            Dim bFlowIn As Boolean

            ' Is this pipe going in or out of the structure?

            bFlowIn = oStructure.IsConnectedPipeFlowingIn(i)
            bFlowOut = oStructure.IsConnectedPipeFlowingOut(i)


            ' Add a pipe to the flowing in array if incoming

            If bFlowIn Then
                Dim oPipeIn As Pipe
                oPipeIn = CreateReadOnlyEntity(oStructure.ConnectedPipe(i))
                inPipes.Add(oPipeIn)
            End If

            ' Add a pipe to the flowing out array if outgoing

            If bFlowOut Then
                Dim oPipeOut As Pipe
                oPipeOut = CreateReadOnlyEntity(oStructure.ConnectedPipe(i))
                outPipes.Add(oPipeOut)
            End If

        Next i

        ' Check our in\out pipe counts

        Dim inPipeCount As Long
        Dim outPipeCount As Long

        inPipeCount = inPipes.Count
        outPipeCount = outPipes.Count

        ' If we have no pipes going in or no pipes going out, we're done

        If inPipeCount = 0 Or outPipeCount = 0 Then
            Exit Sub
        End If

        ' For validation, we need to be sure that our highest outgoing pipe elevation
        ' plus the maximum drop value is less than the lowest incoming pipe elevation

        Dim dHighestOutgoing As Double
        Dim dLowestIncoming As Double

        GetHighestFlowOutPipeElevation(outPipes, dHighestOutgoing)
        GetLowestFlowInPipeElevation(inPipes, dLowestIncoming)

        Dim dActualDropValue As Double
        dActualDropValue = dLowestIncoming - dHighestOutgoing

        networkState.SetDoubleOnCurrentPart(sMaximumDropValue, dActualDropValue)
        ' Violation?
        If (dActualDropValue > dMaximumDropValue) Then

            Dim strErrorMsg As String
            strErrorMsg = networkState.RuleResourceString(STR_MAXIMUM_DROP_EXCEEDED)
            networkState.SetErrorMsgOnCurrentPart(sMaximumDropValue, strErrorMsg)
        End If
    End Sub
    Private Sub DropPipesFlowingOut(ByVal networkState As PipeNetworkState, ByVal dDropAmount As Double, ByVal iPreference As Integer, ByVal dInnerRadiusLastPipe As Double, ByVal dElevationFlowIn As Double)
        Dim oStructure As [Structure]
        oStructure = CreateReadOnlyEntity(networkState.CurrentStructureId)

        ' Ensure we have something
        If oStructure Is Nothing Then
            Exit Sub
        End If

        Dim lPipesCount As Long
        lPipesCount = oStructure.ConnectedPipesCount



        Dim i As Integer
        For i = 0 To lPipesCount - 1

            If oStructure.IsConnectedPipeFlowingOut(i) Then



                Dim oOutPipe As Pipe
                oOutPipe = CreateWritableEntity(oStructure.ConnectedPipe(i))

                ' Check to make sure we are starting at equal ending points
                ' before adjusting drop preferences.

                Dim eOutFlowDir As FlowDirectionType
                eOutFlowDir = oOutPipe.FlowDirection

                Dim dInnerRadiusCurPipe As Double
                dInnerRadiusCurPipe = GetRadiusOfPipe(oOutPipe)

                Dim dElevationCurPipe As Double = GetPipeDropElevation(dInnerRadiusCurPipe, dInnerRadiusLastPipe, iPreference, dElevationFlowIn, dDropAmount)

                ' set the end point to the same if the endpoint is higher

                If eOutFlowDir = FlowDirectionType.EndToStart Then
                    endElevation(oOutPipe) = dElevationCurPipe

                    If oOutPipe.StartPoint.Z > oOutPipe.EndPoint.Z Then
                        startElevation(oOutPipe) = oOutPipe.EndPoint.Z
                    End If
                Else
                    startElevation(oOutPipe) = dElevationCurPipe

                    If oOutPipe.EndPoint.Z > oOutPipe.StartPoint.Z Then
                        endElevation(oOutPipe) = oOutPipe.StartPoint.Z
                    End If
                End If

                ' Set the last pipe elevation on network state
                networkState.LastPipeElevation = dElevationCurPipe
            End If
        Next i
    End Sub

    Private Function GetHighestFlowOutPipeElevation(ByVal arrayPipes As List(Of Pipe), ByRef highestElevation As Double) As Pipe
        Dim highestPipe As Pipe = Nothing
        Dim dHighestDouble As Double
        Dim i As Integer
        Dim curElevation As Double

        For i = 0 To arrayPipes.Count - 1

            Dim oPipe As Pipe
            oPipe = arrayPipes(i)

            'Find the point which connect the structure
            If oPipe.FlowDirection = FlowDirectionType.EndToStart Then
                curElevation = oPipe.EndPoint.Z
            ElseIf oPipe.FlowDirection = FlowDirectionType.StartToEnd Then
                curElevation = oPipe.StartPoint.Z
            Else
                'can't be here
                System.Diagnostics.Debug.Assert(False, "FlowOut Pipe's direction can't be bidrectional")
                curElevation = oPipe.StartPoint.Z
            End If
            If i = 0 Then
                dHighestDouble = curElevation
                highestPipe = oPipe
            ElseIf curElevation > dHighestDouble Then
                dHighestDouble = curElevation
                highestPipe = oPipe
            End If


        Next
        highestElevation = dHighestDouble
        Return highestPipe
    End Function

    Public Shared Function GetPipeDropElevation(ByVal dInnerRadiusCurPipe As Double, ByVal dInnerRadiusLastPipe As Double, ByVal iPreference As Integer, ByVal dElevationFlowIn As Double, ByVal dDropAmount As Double) As Double

        Dim dElevationOut As Double = dElevationFlowIn

        ' Now, depending on the drop preference (crown, centerline, invert)
        ' we may need to adjust the drop value amount. We determined the violation
        ' based on Z so that would be the centerline.  If the user chose invert
        ' or crown, we adjust the drop value by adding or subtracting half the diameter
        ' or height (depending on pipe type).


        If (iPreference = 0) Then ' CROWN
            dElevationOut = dElevationFlowIn + dInnerRadiusLastPipe - dInnerRadiusCurPipe - dDropAmount
        ElseIf (iPreference = 1) Then ' CENTERLINE
            dElevationOut = dElevationFlowIn - dDropAmount
        ElseIf (iPreference = 2) Then 'INVERT
            dElevationOut = dElevationFlowIn - dInnerRadiusLastPipe + dInnerRadiusCurPipe - dDropAmount
        End If

        Return dElevationOut
    End Function

    Public Shared Function GetLowestFlowInPipeElevation(ByVal oStructure As [Structure], ByRef nOutPipe As Integer, ByRef lowElevationComingIn As Double) As Pipe

        If oStructure Is Nothing Then
            Return Nothing
        End If

        Dim lPipesCount As Long = oStructure.ConnectedPipesCount

        ' Now collect the array of outgoing pipes
        ' and array of incoming pipes

        Dim inPipes As New List(Of Pipe)
        Dim outPipes As New List(Of Pipe)

        Dim i As Integer
        For i = 0 To lPipesCount - 1

            Dim bFlowOut As Boolean
            Dim bFlowIn As Boolean

            ' Is this pipe going in or out of the structure?

            bFlowIn = oStructure.IsConnectedPipeFlowingIn(i)
            bFlowOut = oStructure.IsConnectedPipeFlowingOut(i)


            ' Add a pipe to the flowing in array if incoming

            If bFlowIn Then
                Dim oPipeIn As Pipe
                oPipeIn = CreateReadOnlyEntity(oStructure.ConnectedPipe(i))
                inPipes.Add(oPipeIn)
            End If

            ' Add a pipe to the flowing out array if outgoing

            If bFlowOut Then
                Dim oPipeOut As Pipe
                oPipeOut = CreateReadOnlyEntity(oStructure.ConnectedPipe(i))
                outPipes.Add(oPipeOut)
            End If

        Next i

        If inPipes.Count = 0 Then
            Return Nothing
        End If

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' If we're here then we need to analyze our incoming pipes
        ' versus our outgoing pipes.  All incoming pipes should be
        ' higher in elevation than our outgoing pipes.

        ' Specifically, our lowest incoming pipe should be higher
        ' than our highest outgoing pipe.  Any movement of pipes
        ' should be pushed DOWN and not up so that our structure
        ' does not resize above ground.  Any pushing of pipes down
        ' should still seperate the neighboring pipe by the Drop
        ' Value provided by the user.

        nOutPipe = outPipes.Count

        Return GetLowestFlowInPipeElevation(inPipes, lowElevationComingIn)

    End Function

    Private Shared Function GetLowestFlowInPipeElevation(ByVal arrayPipes As List(Of Pipe), ByRef lowestElevation As Double) As Pipe
        Dim lowestPipe As Pipe = Nothing
        Dim dLowestDouble As Double
        Dim i As Integer
        Dim curElevation As Double
        For i = 0 To arrayPipes.Count - 1

            Dim oPipe As Pipe
            oPipe = arrayPipes(i)

            'Find the point which connect the structure
            If oPipe.FlowDirection = FlowDirectionType.EndToStart Then
                curElevation = oPipe.StartPoint.Z
            ElseIf oPipe.FlowDirection = FlowDirectionType.StartToEnd Then
                curElevation = oPipe.EndPoint.Z
            Else
                'can't be here
                System.Diagnostics.Debug.Assert(False, "FlowIn Pipe's direction can't be bidrectional")
                curElevation = oPipe.EndPoint.Z
            End If

            If i = 0 Then
                dLowestDouble = curElevation
                lowestPipe = oPipe
            ElseIf curElevation < dLowestDouble Then
                dLowestDouble = curElevation
                lowestPipe = oPipe
            End If
        Next
        lowestElevation = dLowestDouble
        Return lowestPipe
    End Function


End Class
