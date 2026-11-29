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

Imports PipeNetworkRule.Utilities
Imports PipeNetworkRule.RuleStringResource
Imports PipeNetworkRule.PipeElevationModifer

Public Class PipeToPipeMatch
    Inherits RuleTemplate

    ' *************************************************************************
    '   Name: PipeToPipeMatch
    '   Description: This rule is currently intended for laying out pipes only.
    '                It is intended to ensure that pipe ends match up at the same elevation
    Protected Overrides Sub ApplyRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If

        Dim oCurrentPipe As Pipe
        oCurrentPipe = CreateWritableEntity(networkState.CurrentPipeId)

        ' Check validity of Pipe

        If oCurrentPipe Is Nothing Then
            Exit Sub
        End If

        Dim oParamsDouble As ParamDoubleCollection = networkState.ParamsDouble

        If oParamsDouble Is Nothing Then
            Exit Sub
        End If

        Dim oParamsLong As ParamLongCollection
        oParamsLong = networkState.ParamsLong

        If oParamsLong Is Nothing Then
            Exit Sub
        End If

        ' Get the Match type and drop amount from the pipe.

        Dim dMatchType As Double

        Dim strDropValue As String
        strDropValue = STR_PIPETOPIPEMATCH_DROP_VALUE

        Dim strMatchLocation As String
        strMatchLocation = STR_MATCH_LOCATION


        dMatchType = oParamsLong.Value(strMatchLocation)
        ' Get the start structure so we can find the previous pipe

        Dim oStartStructure As [Structure]
        oStartStructure = CreateReadOnlyEntity(oCurrentPipe.StartStructureId)


        '''''''''''''''''''
        ' This is a Pipes only rule.  Check if the connecting
        ' structure is NULL.  If not null, we bail.
        ' If no starting structure, we're bailing too.
        ' kStructNull = 101

        If oStartStructure Is Nothing Then
            Exit Sub
        End If


        If oStartStructure.PartType <> 101 Then
            Exit Sub
        End If


        ' Get the lowest incoming pipe to our starting structure

        Dim oPipeToMatchAgainst As Pipe = Nothing
        Dim i As Integer
        For i = 0 To oStartStructure.ConnectedPipesCount - 1

            If oStartStructure.IsConnectedPipeFlowingIn(i) Then

                ' Do we need to initialize our lowest pipe?
                ' If not, compare the elevations

                If oPipeToMatchAgainst Is Nothing Then
                    oPipeToMatchAgainst = CreateReadOnlyEntity(oStartStructure.ConnectedPipe(i))
                Else
                    Dim oPipeIn As Pipe
                    oPipeIn = CreateReadOnlyEntity(oStartStructure.ConnectedPipe(i))

                    If oPipeIn.EndPoint.Z < oPipeToMatchAgainst.EndPoint.Z Then
                        oPipeToMatchAgainst = oPipeIn
                    End If
                End If
            End If

        Next i

        ' If we don't have a previous pipe to our starting structure
        ' then just bail out of here since we cannot match without another pipe

        If oPipeToMatchAgainst Is Nothing Then
            Exit Sub
        End If


        Dim dPipeGuideDropAmount As Double
        Dim dLastPipeOutHeight As Double
        Dim dLastPipeWallThick As Double

        ' Get the stored values, if applicable
        dPipeGuideDropAmount = networkState.ParamsDouble.Value(strDropValue)

        dLastPipeOutHeight = oPipeToMatchAgainst.OuterHeight
        dLastPipeWallThick = oPipeToMatchAgainst.WallThickness

        ' Calculate the inner radius of the last pipe made before this one

        Dim dInnerRadiusLastPipe As Double
        dInnerRadiusLastPipe = (dLastPipeOutHeight - (dLastPipeWallThick * 2)) / 2

        ' Calculate radius of current pipe

        Dim dInnerRadiusCurPipe As Double
        dInnerRadiusCurPipe = (oCurrentPipe.OuterHeight - (oCurrentPipe.WallThickness * 2)) / 2

        ' Drop Reference Location values:
        '   Match Crown 0
        '   Match Centerline 1
        '   Match Invert 2

        Dim dOriginalSlope As Double
        dOriginalSlope = oCurrentPipe.Slope

        If dMatchType = 0 Then ' Crown

            ' Get elevation of previous pipes crown
            Dim crownElevationToMatch As Double
            crownElevationToMatch = oPipeToMatchAgainst.EndPoint.Z + dInnerRadiusLastPipe

            ' Set the z for the current pipe to the previous pipes' crown
            startElevation(oCurrentPipe) = crownElevationToMatch

            ' Now subtract our inner radius and drop amount
            startElevation(oCurrentPipe) = oCurrentPipe.StartPoint.Z - dInnerRadiusCurPipe - dPipeGuideDropAmount

        End If

        ' If its centerline, just set the new pipes Z to the old one, then subtract drop

        If dMatchType = 1 Then ' Centerline

            startElevation(oCurrentPipe) = oPipeToMatchAgainst.EndPoint.Z - dPipeGuideDropAmount

        End If

        If dMatchType = 2 Then ' Invert

            ' Get elevation of previous pipes crown
            Dim invertElevationToMatch As Double
            invertElevationToMatch = oPipeToMatchAgainst.EndPoint.Z - dInnerRadiusLastPipe

            ' Set the z for the current pipe to the previous pipes' crown
            startElevation(oCurrentPipe) = invertElevationToMatch

            ' Now subtract our inner radius and drop amount
            startElevation(oCurrentPipe) = oCurrentPipe.StartPoint.Z + dInnerRadiusCurPipe - dPipeGuideDropAmount

        End If

        ' Do we want to preserve slope or just set the end point to the starts' Z?
        ' For now, we'll preserve existing slope.  Also, set the last pipe elevation

        If oCurrentPipe.FlowDirection = FlowDirectionType.EndToStart Then
            startElevation(oCurrentPipe) = oCurrentPipe.EndPoint.Z - (dOriginalSlope * oCurrentPipe.Length2DCenterToCenter)
            networkState.LastPipeElevation = oCurrentPipe.StartPoint.Z
        ElseIf oCurrentPipe.FlowDirection = FlowDirectionType.StartToEnd Then
            endElevation(oCurrentPipe) = oCurrentPipe.StartPoint.Z - (dOriginalSlope * oCurrentPipe.Length2DCenterToCenter)
            networkState.LastPipeElevation = oCurrentPipe.EndPoint.Z
        End If

        ' Now resize the structures
        oStartStructure.ResizeByPipeDepths()
    End Sub
    Protected Overrides Sub ValidateRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If

        Dim oCurrentPipe As Pipe
        oCurrentPipe = CreateReadOnlyEntity(networkState.CurrentPipeId)

        ' Check validity of Pipe

        If oCurrentPipe Is Nothing Then
            Exit Sub
        End If

        Dim oEndStructure As [Structure]
        Dim oStartStructure As [Structure]

        oEndStructure = CreateReadOnlyEntity(oCurrentPipe.EndStructureId)
        oStartStructure = CreateReadOnlyEntity(oCurrentPipe.StartStructureId)

        ' Should always have start and end structures (null if pipes only)

        If oStartStructure Is Nothing Then
            Exit Sub
        End If

        If oEndStructure Is Nothing Then
            Exit Sub
        End If

        ' Not sure if this validation is right?
        If oEndStructure.PartType <> 101 Or oStartStructure.PartType <> 101 Then
            networkState.SetErrorMsgOnCurrentPart(STR_PIPE_TO_PIPE_MATCH, networkState.RuleResourceString(STR_RULE_APPLIES_TO_PIPE_ONLY_RUNS))
        End If
    End Sub
End Class
