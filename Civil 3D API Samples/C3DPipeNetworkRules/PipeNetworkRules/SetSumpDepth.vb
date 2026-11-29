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

Public Class SetSumpDepth
    Inherits RuleTemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: SetSumpDepth
    '
    '   Description: Sets the sump depth on a structure, plus sets the Sump Behavior property to "Control Sump by Depth".
    '

    ' --------------------------------------------------------------------------
    Protected Overrides Sub ApplyRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If

        ' Get the current structure
        Dim oStructure As [Structure]
        oStructure = CreateWritableEntity(networkState.CurrentStructureId)

        ' validate we have a structure
        If oStructure Is Nothing Then
            Exit Sub
        End If

        ' Get the doubles parameters
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = networkState.ParamsDouble

        ' Get the integer parameters
        Dim oParamsLong As ParamLongCollection
        oParamsLong = networkState.ParamsLong

        Dim strSumpDepth As String
        strSumpDepth = STR_SUMP_DEPTH

        Dim dSumpDepth As Double
        dSumpDepth = oParamsDouble.Value(strSumpDepth)

        ' Set control sump by
        If oParamsLong.Count > 0 Then
            Dim strControlSumpBy As String
            strControlSumpBy = STR_CONTROL_SUMP_BY
            oStructure.ControlSumpBy = oParamsLong.Value(strControlSumpBy)
        End If

        ' Now set the new sump depth value
        oStructure.SumpDepth = dSumpDepth

        ' Resize the structure
        oStructure.ResizeByPipeDepths()

    End Sub
    Protected Overrides Sub ValidateRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If
        Dim oStructure As [Structure]
        oStructure = CreateReadOnlyEntity(networkState.CurrentStructureId)
        ' validate we have a structure
        If oStructure Is Nothing Then
            Exit Sub
        End If
        Dim strSumpDepth As String
        strSumpDepth = networkState.RuleResourceString(STR_SUMP_DEPTH)
        Dim dActualSumpDepth As Double
        dActualSumpDepth = oStructure.SumpDepth
        networkState.SetDoubleOnCurrentPart(strSumpDepth, dActualSumpDepth)
    End Sub
End Class
