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

Public Class PipeEndLocation
    Inherits RuleTemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: PipeEndLocation
    '
    '   Description: Set the endpoints of a pipe on inner wall, outer wall, center of structure, etc, 
    '                when the rule is run. The rule would have two parameters, one for structure location just mentioned
    '                and a second parameter that the user can state for offset from the location 
    '                (ie, 1 foot longer than outside wall, etc). The default will be 0.0 for offset 
    '                and Center structure for location.
    '
    '
    '    Parameters: Name            Type    Optional    Default Value    Description
    '                --------------------------------------------------------------
    '                Start Location  Enum    no          Structure Center Specifies the location where the pipe start inserts into the structure
    '                Start Offset    double  no          0.0              Specifies the offset from pipe start to connect location
    '                End Location    Enum    no          Structure Center Specifies the location where the pipe end inserts into the structure
    '                End Offset      double  no          0.0              Specifies the offset from pipe end to connect location
    '
    ' --------------------------------------------------------------------------

    Protected Overrides Sub ApplyRuleImplement(ByVal networkState As PipeNetworkState)

        If networkState Is Nothing Then
            Exit Sub
        End If

        ' get the current pipe to work on
        '
        Dim oPipe As Pipe
        oPipe = GetCurrentPipe(networkState)

        If oPipe Is Nothing Then
            Exit Sub
        End If

        If Not networkState.IsInLayoutMode Then

            Dim oParamsDouble As ParamDoubleCollection
            oParamsDouble = networkState.ParamsDouble

            Dim oParamsLong As ParamLongCollection
            oParamsLong = networkState.ParamsLong

            If oParamsDouble Is Nothing Or oParamsLong Is Nothing Then
                Exit Sub
            End If

            ' Cache all parameters from network state at beginning, before update geometry
            ' Since network state is global structure, later startElevation may call validateRules to override it
            Dim lStartLocation As Long = oParamsLong.Value(STR_PIPE_START_LOCATION)
            Dim dStartOffset As Double = oParamsDouble.Value(STR_PIPE_START_OFFSET)
            Dim lEndLocation As Long = oParamsLong.Value(STR_PIPE_END_LOCATION)
            Dim dEndOffset As Double = oParamsDouble.Value(STR_PIPE_END_OFFSET)

            Dim bHoldInvert As Boolean = False
            Try
                Dim lOffsetOption As Long = oParamsLong.Value(STR_PIPE_HOLD_OPTION)
                bHoldInvert = (lOffsetOption = 1)
            Catch ex As Exception
                bHoldInvert = False
            End Try

            Dim oStartStructure As [Structure]
            oStartStructure = CreateReadOnlyEntity(oPipe.StartStructureId)
            If Not oStartStructure Is Nothing Then
                ' Convert to 3D offset
                dStartOffset *= Math.Sqrt(1 + Math.Pow(oPipe.Slope, 2.0))

                Dim dOriginalElevation As Double = oPipe.StartPoint.Z

                oPipe.AdjustEndpoint(ConnectorPositionType.Start, lStartLocation, dStartOffset)

                If bHoldInvert Then
                    startElevation(oPipe) = dOriginalElevation
                End If
            End If

            Dim oEndStructure As [Structure]
            oEndStructure = CreateReadOnlyEntity(oPipe.EndStructureId)
            If Not oEndStructure Is Nothing Then
                ' Convert to 3D offset
                dEndOffset *= Math.Sqrt(1 + Math.Pow(oPipe.Slope, 2.0))

                Dim dOriginalElevation As Double = oPipe.EndPoint.Z

                oPipe.AdjustEndpoint(ConnectorPositionType.End, lEndLocation, dEndOffset)

                If bHoldInvert Then
                    endElevation(oPipe) = dOriginalElevation
                End If
            End If

        End If

    End Sub

End Class
