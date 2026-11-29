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


This sample illustrates how to access pipe networks in Civil 3D using the .NET
API. It shows you how to:

* Create pipe network-related styles
* Create parts lists
* Create a new pipe network
  - Use the CommandMethod "PipeSample" to perform the above two creation operations in succession
* Break a pipe which needs to be broken:
  - Use the CommandMethod "BreakPipe"
* Print out the hierarchy of parts lists available:
  - Use the CommandMethod "PrintPartsList"
* Print out all the objects of a network:
  - Use the CommandMethod "PrintObjectsOfNetwork"
