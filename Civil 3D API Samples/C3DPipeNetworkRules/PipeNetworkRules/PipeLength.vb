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


Public Class PipeLength
    Inherits RuleTemplate

    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: PipeLength
    '
    '   Description: Checks the maximum pipe length
    '
    '
    '    Parameters: Name            Type    Optional    Default Value    Description
    '                --------------------------------------------------------------
    '                Maximum length  double  no          200.0            Maximum pipe length

    '

    ' --------------------------------------------------------------------------
    ' Default values for input parameters
    ' --------------------------------------------------------------------------
    Protected Overrides Sub ValidateRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If

        ' Get the current pipe
        Dim oPipe As Pipe = GetCurrentPipe(networkState)

        ' validate we have a pipe
        If oPipe Is Nothing Then
            Exit Sub
        End If


        ' Get the doubles parameters
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = networkState.ParamsDouble

        Dim strMaxLength As String = Nothing
        Dim strMinLength As String = Nothing

        strMaxLength = STR_MAXIMUM_LENGTH
        strMinLength = STR_MINIMUM_LENGTH


        ' Now get the MAximum pipe length value
        Dim dMaxLength As Double
        dMaxLength = oParamsDouble.Value(strMaxLength)

        Dim dDifference As Double

        If oPipe.Length3DCenterToCenter > dMaxLength Then

            dDifference = oPipe.Length3DCenterToCenter - dMaxLength
            dDifference = CDbl(Format(dDifference, "#.00"))

            Dim strErrorMsg As String = Nothing

            strErrorMsg = networkState.RuleResourceString(STR_EXCEEDS_THE_MAXIMUM_PIPE_LENGTH_BY) & CStr(dDifference)
            networkState.SetErrorMsgOnCurrentPart(strMaxLength, strErrorMsg)

        End If


        ' Now get the Minimum pipe length value
        Dim dMinLength As Double
        dMinLength = oParamsDouble.Value(strMinLength)

        Dim dDiff As Double

        If oPipe.Length3DCenterToCenter < dMinLength Then

            dDiff = dMinLength - oPipe.Length3DCenterToCenter

            dDiff = CDbl(Format(dDiff, "#.00"))

            Dim strErrorMsg As String = "Exceeds the minimum pipe length by " & CStr(dDiff)
            networkState.SetErrorMsgOnCurrentPart(strMinLength, strErrorMsg)

        End If

        Dim dlengthTwoDecimals As Double
        dlengthTwoDecimals = CDbl(Format(oPipe.Length3DCenterToCenter, "#.00"))

        networkState.SetDoubleOnCurrentPart(strMinLength, dlengthTwoDecimals)
        networkState.SetDoubleOnCurrentPart(strMaxLength, dlengthTwoDecimals)
    End Sub
End Class
