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

Imports Surface = Autodesk.Civil.DatabaseServices.Surface
Imports PipeNetworkRule.Utilities
Imports PipeNetworkRule.RuleStringResource
Imports PipeNetworkRule.CoverAndSlope

Public Class PipeCover
    Inherits RuleTemplate

    ' *************************************************************************
    '   Name: PipeCover
    '
    '   Description: Checks the maximum pipe length
    ' --------------------------------------------------------------------------

    ' Default values for input parameters



    ' This is a validate rule only but the ApplyRule method is expected here

    Protected Overrides Sub ApplyRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If

        ' get the current pipe to work on
        '
        Dim oPipe As Pipe = GetCurrentPipe(networkState)


        ' Check if we are in layout mode.  If so, we need to see if the structure drop rule
        ' exists on the upstream connecting structure, and honor its drop preference.  All this boils
        ' down to is to see if the network state has params from the drop rule, then adjust
        ' the LastPipeElevation property accordingly.

        Dim upstreamStructure As [Structure]
        upstreamStructure = GetUpstreamStructureReadOnly(oPipe)

        If Not upstreamStructure Is Nothing Then
            CoverAndSlope.SetupElevationFromStructureDrop(networkState, oPipe, upstreamStructure)
        End If

        Dim oSurface As Surface
        oSurface = CreateReadOnlyEntity(oPipe.RefSurfaceId)

        If oSurface Is Nothing Then
            ApplyWithoutSurface(networkState, oPipe, True)
        Else
            ApplyForSurface(networkState, oPipe, oSurface, True)
        End If
    End Sub

    Protected Overrides Sub ValidateRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If

        ' Get the current pipe
        Dim oPipe As Pipe = GetCurrentPipe(networkState)

        ' Check pipe validity

        If oPipe Is Nothing Then
            Exit Sub
        End If

        ' Get the doubles parameters

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = networkState.ParamsDouble

        ' Ensure params are valid

        If oParamsDouble Is Nothing Then
            Exit Sub
        End If

        ' Cover is only applicable to surfaces so ensure we have one of those..

        Dim oSurface As Surface
        oSurface = CreateReadOnlyEntity(oPipe.RefSurfaceId)

        If oSurface Is Nothing Then
            Exit Sub
        End If

        ' Now get the Minimum and Maximum pipe cover values

        Dim dMinCover As Double
        Dim dMaxCover As Double

        Dim strMaxCover As String
        Dim strMinCover As String

        strMaxCover = STR_MAXIMUM_COVER
        strMinCover = STR_MINIMUM_COVER

        dMaxCover = oParamsDouble.Value(strMaxCover)
        dMinCover = oParamsDouble.Value(strMinCover)

        ' Now let's check the minimum cover
        '
        Dim bIsMinViolated
        Dim bIsMaxViolated

        Dim arrMinPoints As Object = Nothing
        Dim arrMinDifferences As Object = Nothing
        Dim arrMinParams As Object = Nothing

        Dim arrMaxPoints As Object = Nothing
        Dim arrMaxDifferences As Object = Nothing
        Dim arrMaxParams As Object = Nothing

        bIsMinViolated = oPipe.IsMinCoverViolated(dMinCover, arrMinPoints, arrMinDifferences, arrMinParams)
        bIsMaxViolated = oPipe.IsMaxCoverViolated(dMaxCover, arrMaxPoints, arrMaxDifferences, arrMaxParams)

        networkState.SetDoubleOnCurrentPart(strMinCover, oPipe.MinimumCover)
        networkState.SetDoubleOnCurrentPart(strMaxCover, oPipe.MaximumCover)

        ' Check for minimum cover violation and report pass or fail

        Dim strMinErrorMsg As String = ""

        If bIsMinViolated Then
            strMinErrorMsg = networkState.RuleResourceString(STR_MINIMUM_COVER_IS_EXCEEDED)
        End If

        networkState.SetErrorMsgOnCurrentPart(strMinCover, strMinErrorMsg)


        ' Check for maximum cover violation and report pass or fail

        Dim strMaxErrorMsg As String = ""

        If bIsMaxViolated Then
            strMaxErrorMsg = networkState.RuleResourceString(STR_MAXIMUM_COVER_IS_EXCEEDED)
        End If

        networkState.SetErrorMsgOnCurrentPart(strMaxCover, strMaxErrorMsg)
    End Sub
End Class
