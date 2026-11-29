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

Imports Autodesk.AutoCAD.DatabaseServices
Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager

Imports PipeNetworkRule.Utilities

Public MustInherit Class RuleTemplate
    ' --------------------------------------------------------------------------  
    Public Sub ApplyRule()
        ApplyRuleImplement(GetNetworkState())
    End Sub

    ' --------------------------------------------------------------------------
    ' Returns input parameters required by this script
    Public Sub GetInputParameters()

        Dim trans As Transaction = Nothing

        Try
            ' Start transaction
            trans = StartTransaction()
            GetInputParametersImplement(GetNetworkState())
            trans.Commit()
        Catch e As System.Exception
            'Utilities.RecordError(corridorState, e)
            If trans IsNot Nothing Then trans.Abort()
        Finally
            If trans IsNot Nothing Then trans.Dispose()
        End Try

    End Sub

    ' --------------------------------------------------------------------------
    ' Returns output parameters returned by this script
    Public Sub GetOutputParameters()

        Dim trans As Transaction = Nothing

        Try
            ' Start transaction
            trans = StartTransaction()

            GetOutputParametersImplement(GetNetworkState())

            trans.Commit()
        Catch e As System.Exception
            'Utilities.RecordError(corridorState, e)
            If trans IsNot Nothing Then trans.Abort()
        Finally
            If trans IsNot Nothing Then trans.Dispose()
        End Try

    End Sub

    Public Sub ValidateRule()
        ValidateRuleImplement(GetNetworkState())
    End Sub



    Protected Overridable Sub ApplyRuleImplement(ByVal networkState As PipeNetworkState)
        'default do nothing
    End Sub
    Protected Overridable Sub GetInputParametersImplement(ByVal networkState As PipeNetworkState)
        'default do nothing
    End Sub
    Protected Overridable Sub GetOutputParametersImplement(ByVal networkState As PipeNetworkState)
        'default do nothing
    End Sub
    Protected Overridable Sub ValidateRuleImplement(ByVal networkState As PipeNetworkState)
        'default do nothing
    End Sub


    Protected Function StartTransaction() As Transaction
        Dim db As Database = HostApplicationServices.WorkingDatabase
        Dim tm As DBTransactionManager = db.TransactionManager
        Dim trans As Transaction = tm.StartTransaction()
        Return trans
    End Function

    Protected Sub New()

    End Sub
End Class
