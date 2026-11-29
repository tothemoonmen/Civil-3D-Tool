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

Public Class MaximumPipeSize
    Inherits RuleTemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: MaximumPipeSize
    '
    '   Description: Checks the maximum pipe width or diameter.
    '
    '    Parameters: Maximum pipe diameter or width
    '    Type:       double
    ' --------------------------------------------------------------------------
    Protected Overrides Sub ValidateRuleImplement(ByVal networkState As PipeNetworkState)
        If networkState Is Nothing Then
            Exit Sub
        End If

        Dim oStructure As [Structure]
        oStructure = CreateReadOnlyEntity(networkState.CurrentStructureId)

        If oStructure Is Nothing Then
            Exit Sub
        End If

        Dim oParamsDouble As ParamDoubleCollection = networkState.ParamsDouble

        ' Ensure params are valid

        If oParamsDouble Is Nothing Then
            Exit Sub
        End If

        Dim strMaxDiameter As String
        strMaxDiameter = STR_MAXIMUM_PIPE_DIAMETER_OR_WIDTH

        ' Now get the Maximum pipe width or diameter parameter value

        Dim dMaxWidth As Double
        dMaxWidth = oParamsDouble.Value(strMaxDiameter)

        Dim i As Integer
        Dim dHighestDifference As Double
        dHighestDifference = 0.0#

        Dim dFoundMaxSize As Double
        dFoundMaxSize = 0.0#

        ' Loop through all the connected pipes and find the greatest
        ' violation and report that particular one

        Dim bViolation As Boolean
        bViolation = False

        For i = 0 To oStructure.ConnectedPipesCount - 1

            Dim iterPipe As Pipe
            iterPipe = CreateReadOnlyEntity(oStructure.ConnectedPipe(i))

            If iterPipe.InnerDiameterOrWidth > dFoundMaxSize Then
                dFoundMaxSize = iterPipe.InnerDiameterOrWidth
            End If

            If iterPipe.InnerDiameterOrWidth > dMaxWidth Then

                bViolation = True

                Dim dDifference As Double
                dDifference = iterPipe.InnerDiameterOrWidth - dMaxWidth

                If dDifference > dHighestDifference Then
                    dHighestDifference = dDifference
                    Dim dWidthTwoPlaces As Double
                    dWidthTwoPlaces = CDbl(Format(iterPipe.InnerDiameterOrWidth, "#.00"))
                    networkState.SetDoubleOnCurrentPart(strMaxDiameter, dWidthTwoPlaces)
                End If
            End If

        Next i

        networkState.SetDoubleOnCurrentPart(strMaxDiameter, dFoundMaxSize)
        ' Report findings

        Dim strErrorMsg As String

        If (bViolation = True) Then
            strErrorMsg = networkState.RuleResourceString(STR_MAXIMUM_PIPE_SIZE_IS_EXCEEDED)
            networkState.SetErrorMsgOnCurrentPart(strMaxDiameter, strErrorMsg)
        End If
    End Sub
End Class
