''//
''// (C) Copyright 2026 by Autodesk, Inc.
''//
''// Permission to use, copy, modify, and distribute this software in
''// object code form for any purpose and without fee is hereby granted,
''// provided that the above copyright notice appears in all copies and
''// that both that copyright notice and the limited warranty and
''// restricted rights notice below appear in all supporting
''// documentation.
''//
''// AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
''// AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
''// MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
''// DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
''// UNINTERRUPTED OR ERROR FREE.
''//
''// Use, duplication, or disclosure by the U.S. Government is subject to
''// restrictions set forth in FAR 52.227-19 (Commercial Computer
''// Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
''// (Rights in Technical Data and Computer Software), as applicable.
''// 
''///////////////////////////////////////////////////////////////////////////////
Imports System
Imports AutoCAD = Autodesk.AutoCAD.Interop
Imports AeccLandLib = Autodesk.AECC.Interop.Land
Imports AeccUiLandLib = Autodesk.AECC.Interop.UiLand
Imports AecUIBase = Autodesk.AEC.Interop.UIBase

Public Class Form1

    Private m_oAcadApp As AutoCAD.IAcadApplication
    Private m_oAeccApp As AeccUiLandLib.IAeccApplication
    Private m_oAeccDb As AeccLandLib.IAeccDatabase
    Private m_sAcadProdID As String
    Private m_sAeccAppProgId As String
    Private m_sMessage As String

    Private Sub Launch_Civil_3D_btn_Click(sender As Object, e As EventArgs) Handles Launch_Civil_3D_btn.Click
        m_sAcadProdID = "AutoCAD.Application"
        m_sAeccAppProgId = "AeccXUiLand.AeccApplication.13.9"
        Try
            If IsNothing(m_oAcadApp) Then
                m_oAcadApp = GetObject(, "Autocad.Application")
            End If
            If IsNothing(m_oAcadApp) Then
                Dim AcadProg As System.Type
                AcadProg = System.Type.GetTypeFromProgID(m_sAcadProdID)
                m_oAcadApp = System.Activator.CreateInstance(AcadProg, True)
                'Instead above two lines of code, simply use following new (). 
                'However, this always creates an instance of the 
                'AutoCAD even if it is already running.
                'm_oAcadApp = new AutoCAD.AcadApplicationClass();
            End If
        Catch exc As Exception
            MessageBox.Show("Failed to launch: " & exc.Message, "Error")
        End Try

        If IsNothing(m_oAcadApp) = False Then
            m_oAcadApp.Visible = True
            Project_Statistics_Btn.Enabled = True
        End If
    End Sub

    Private Sub Project_Statistics_Btn_Click(sender As Object, e As EventArgs) Handles Project_Statistics_Btn.Click
        If IsNothing(m_oAcadApp) = False Then
            m_oAeccApp = m_oAcadApp.GetInterfaceObject(m_sAeccAppProgId)
            m_oAeccDb = m_oAeccApp.ActiveDocument.Database

            Dim lCount As Long
            lCount = m_oAeccDb.PointGroups.Count
            m_sMessage += "Number of PointGroups = " + lCount.ToString() + vbCrLf

            lCount = m_oAeccDb.Surfaces.Count
            m_sMessage += "Number of Surfaces = " + lCount.ToString() + vbCrLf + vbCrLf

            MessageBox.Show(m_sMessage)
            m_sMessage = ""
        End If
    End Sub
End Class
