' Copyright 2026 by Autodesk, Inc.
'
' Permission to use, copy, modify, and distribute this software for
' any purpose and without fee is hereby granted, provided that the
' above copyright notice appears in all copies and  that both that
' copyright notice and the limited warranty and  restricted rights
' notice below appear in all supporting  documentation.
'
' AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
' AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
' MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE. AUTODESK, INC.
' DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
' UNINTERRUPTED OR ERROR FREE.
'
' Use, duplication, or disclosure by the U.S. Government is subject to
' restrictions set forth in FAR 52.227-19 (Commercial Computer
' Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
' (Rights in Technical Data and Computer Software), as applicable.
'
'
'
------------------------------------------------------------

Development Environment: Microsoft Visual Studio 2026
Language: VB.NET
Autodesk Application: Autodesk Civil 3D 2027

This sample demonstrates how to create a VB.NET client EXE application and how to 
access the top level civil 3D objects from the Civil 3D ActiveX/COM objects model. 
It creates and invokes Civil 3D if it is not instantiated already. If there is 
an existing instance of the Civil 3D, it is used.

UI introduction:

Button: Launch Autodesk Civil 3D
Invokes the Civil 3D (or instance of last invoked AutoCAD 2025 based application).

Button: Project Details 
Accesses the top level civil 3D objects. It will display information related to 
the prospector pane, such as Number of Points, Point Groups, and Surfaces.

Steps to build & run the application:

1: Build the application using Visual Studio 2026

2: Click on "Launch Autodesk Civil 3D" to invoke the Civil 3D.

Note:
Before running this application, make sure to set the following support path if 
it doesn't exists. Tools-->Options-->"Support File Search Path" to 
Drive:\Program Files\Autodesk\AutoCAD Sequoia\C3D

