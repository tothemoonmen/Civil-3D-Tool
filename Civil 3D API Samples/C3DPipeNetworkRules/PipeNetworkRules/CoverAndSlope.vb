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
Imports PipeNetworkRule.StructureDrop


Public Class CoverAndSlope
    Inherits RuleTemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: CoverAndSlope
    '
    '   Description: Creates a simple cross-sectional representation of a network
    '                lane composed of a single closed shape.  Attachment origin
    '                is at top, most inside portion of lane.
    '
    '
    '    Parameters: Name            Type    Optional    Default Value    Description
    '                --------------------------------------------------------------
    '                Minimum Slope   double  no          0.05         specifies side to place SA on
    '                Maximum Slope   double  no          1.0             width of lane
    '                Preferred Slope double  no          10.0           depth of coarse
    '                Minimum Cover   double  no          4.0            slope of the lane.
    '                Maximum Cover   double  no          30.0            slope of the lane.
    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    ' the following default values seem never to be used.
    'Private Const c_dMinSlope = 12.0#
    'Private Const c_dMaxSlope = 0.667
    'Private Const c_dPreferredSlope = 12.0#
    'Private Const c_dMinCover = 12.0#
    'Private Const c_dMaxCover = 0.667


    Protected Overrides Sub ApplyRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If

        ' get the current pipe to work on
        '
        Dim oPipe As Pipe
        oPipe = GetCurrentPipe(networkState)

        ' Check if we are in layout mode.  If so, we need to see if the structure drop rule
        ' exists on the upstream connecting structure, and honor its drop preference.  All this boils
        ' down to is to see if the network state has params from the drop rule, then adjust
        ' the LastPipeElevation property accordingly.

        Dim upstreamStructure As [Structure]
        upstreamStructure = GetUpstreamStructureReadOnly(oPipe)

        If Not upstreamStructure Is Nothing Then
            SetupElevationFromStructureDrop(networkState, oPipe, upstreamStructure)
        End If

        Dim oSurface As Surface
        oSurface = CreateReadOnlyEntity(oPipe.RefSurfaceId)

        If oSurface Is Nothing Then
            ApplyWithoutSurface(networkState, oPipe, False)
        Else
            ApplyForSurface(networkState, oPipe, oSurface, False)

        End If
    End Sub
    Protected Overrides Sub ValidateRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If


        ' get the current pipe to work on
        '
        Dim oPipe As Pipe
        oPipe = CreateReadOnlyEntity(networkState.CurrentPipeId)

        If oPipe Is Nothing Then
            Exit Sub
        End If

        'Get the double parameter collection
        '
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = networkState.ParamsDouble


        ' Now get the parameter value for the rule
        '
        Dim dMinimumSlope As Double
        Dim dMaximumSlope As Double
        Dim dMinimumCover As Double
        Dim dMaximumCover As Double


        Dim strMaxSlope As String
        strMaxSlope = STR_MAXIMUM_SLOPE

        Dim strMinSlope As String
        strMinSlope = STR_MINIMUM_SLOPE

        Dim strMaxCover As String
        strMaxCover = STR_MAXIMUM_COVER

        Dim strMinCover As String
        strMinCover = STR_MINIMUM_COVER


        dMinimumSlope = oParamsDouble.Value(strMinSlope) / 100.0#
        dMaximumSlope = oParamsDouble.Value(strMaxSlope) / 100.0#
        dMinimumCover = oParamsDouble.Value(strMinCover)
        dMaximumCover = oParamsDouble.Value(strMaxCover)

        ' Vars aren't scoped in VB so we will declare the one and only errMsg string here
        Dim sErrMsg As String

        ' Check minimum cover of pipe

        Dim dActualMinCover As Double
        dActualMinCover = oPipe.MinimumCover

        dActualMinCover = CDbl(Format(dActualMinCover, "#.00"))
        networkState.SetDoubleOnCurrentPart(strMinCover, dActualMinCover)

        If (FuzzyLessThan(dActualMinCover, dMinimumCover)) Then
            sErrMsg = networkState.RuleResourceString(STR_MINIMUM_COVER_IS_EXCEEDED)
            networkState.SetErrorMsgOnCurrentPart(strMinCover, sErrMsg)
        End If

        ' Check maximum cover of pipe

        Dim dActualMaxCover As Double
        dActualMaxCover = oPipe.MaximumCover

        dMaximumCover = CDbl(Format(dMaximumCover, "#.00"))
        networkState.SetDoubleOnCurrentPart(strMaxCover, dActualMaxCover)

        If (FuzzyGreaterThan(dActualMaxCover, dMaximumCover)) Then
            sErrMsg = networkState.RuleResourceString(STR_MAXIMUM_COVER_IS_EXCEEDED)
            networkState.SetErrorMsgOnCurrentPart(strMaxCover, sErrMsg)
        End If

        ' Slope

        Dim dFormattedSlope As Double
        dFormattedSlope = CDbl(Format(oPipe.Slope, "#.0000"))
        dMinimumSlope = Format(dMinimumSlope, "#.0000")
        dMaximumSlope = Format(dMaximumSlope, "#.0000")

        networkState.SetDoubleOnCurrentPart(strMaxSlope, dFormattedSlope * 100)

        Dim dAbsoluteSlope As Double
        dAbsoluteSlope = Math.Abs(dFormattedSlope)
        If (FuzzyGreaterThan(dAbsoluteSlope, dMaximumSlope)) Then
            sErrMsg = networkState.RuleResourceString(STR_MAXIMUM_SLOPE_IS_EXCEEDED)
            networkState.SetErrorMsgOnCurrentPart(strMaxSlope, sErrMsg)
        End If

        networkState.SetDoubleOnCurrentPart(strMinSlope, dFormattedSlope * 100)

        dAbsoluteSlope = Math.Abs(dFormattedSlope)
        If (FuzzyLessThan(dAbsoluteSlope, dMinimumSlope)) Then
            sErrMsg = networkState.RuleResourceString(STR_MINIMUM_SLOPE_IS_EXCEEDED)
            networkState.SetErrorMsgOnCurrentPart(strMinSlope, sErrMsg)
        End If
    End Sub

    Public Shared Sub SetupElevationFromStructureDrop(ByVal networkState As PipeNetworkState, ByVal oPipe As [Pipe], ByVal upStreamStructure As [Structure])

        If networkState Is Nothing Or upStreamStructure Is Nothing Then
            Exit Sub
        End If

        Dim bLastPipeElevationOK As Boolean = False
        Dim dDropValue As Double
        Dim lDropRef As Long
        Dim dInnerRadiusCurPipe As Double
        Dim dInnerRadiusLastPipe As Double
        If (LongMapContainsKey(upStreamStructure.ParamsLong, STR_DROP_REFERENCE_LOCATION)) Then
            lDropRef = upStreamStructure.ParamsLong.Value(STR_DROP_REFERENCE_LOCATION) ' if the structure has rule 'StructureDrop' applied, we can retrive these 2 values
        Else
            lDropRef = 2 ' by default, we align  current pipe's invert to last pipe's invert
        End If

        If (DoubleMapContainsKey(upStreamStructure.ParamsDouble, STR_STRUCTUREDROP_DROP_VALUE)) Then
            dDropValue = upStreamStructure.ParamsDouble.Value(STR_STRUCTUREDROP_DROP_VALUE)
        Else
            dDropValue = 0.0
        End If

        If Not networkState.IsInLayoutMode Or Not IsValidElevation(networkState.LastPipeElevation) Then

            Dim nPipeOut As Integer
            Dim oPipeLast As Pipe
            Dim dElevationLastPipe As Double

            oPipeLast = StructureDrop.GetLowestFlowInPipeElevation(upStreamStructure, nPipeOut, dElevationLastPipe)

            If Not oPipeLast Is Nothing Then
                dInnerRadiusLastPipe = (oPipeLast.OuterHeight - (oPipeLast.WallThickness * 2)) / 2
                dInnerRadiusCurPipe = (oPipe.OuterHeight - (oPipe.WallThickness * 2)) / 2
                networkState.LastPipeElevation = StructureDrop.GetPipeDropElevation(dInnerRadiusCurPipe, dInnerRadiusLastPipe, lDropRef, dElevationLastPipe, dDropValue)
                bLastPipeElevationOK = True
            End If
        Else
            If DoubleMapContainsKey(upStreamStructure.ParamsDouble, "LastPipeOuterHeight") And
           DoubleMapContainsKey(upStreamStructure.ParamsDouble, "LastPipeWallThickness") Then
                Dim dLastPipeOuterHeight As Double = upStreamStructure.ParamsDouble.Value("LastPipeOuterHeight")
                Dim dLastPipeWallThick As Double = upStreamStructure.ParamsDouble.Value("LastPipeWallThickness")
                dInnerRadiusLastPipe = (dLastPipeOuterHeight - (dLastPipeWallThick * 2)) / 2
                dInnerRadiusCurPipe = (oPipe.OuterHeight - (oPipe.WallThickness * 2)) / 2
                networkState.LastPipeElevation = StructureDrop.GetPipeDropElevation(dInnerRadiusCurPipe, dInnerRadiusLastPipe, lDropRef, networkState.LastPipeElevation, dDropValue)
                bLastPipeElevationOK = True
            End If
        End If

        ' The maps don't have a "contains key" method, but rather it throws
        ' an exception if we lookup something that doesn't exist so we need
        ' to do key loop lookups before accessing them

        If Not bLastPipeElevationOK Then
            networkState.LastPipeElevation = Utilities.c_INVALID_ELEVATION ' set to invalid so that starting elevation of this pipe would be set to 'min cover'
        End If
    End Sub

End Class
