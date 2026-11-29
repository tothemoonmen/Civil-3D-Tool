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
Language: C#
Autodesk Application: Autodesk Civil 3D 2027

DotNetComInterop Sample

This sample demonstrates how to access both the .NET and COM Civil
APIs from a .NET application.   The project has references to the
required .NET libraries (acdbmgd, acmgd, AecBaseMgd, and AeccDbMgd).
It also has references to the AutoCAD interop libraries (AutoCAD 2011 Type Library,
and AutoCAD/ObjectDBX Common 18.0 Type Library), as well as the Civil 3D
AeccXlandLib and AeccXUiLandLib libraries.

There are two methods:
- useNet: accesses the active document, and prints out the number of alignments
and sites to the command line.
- useCom: accesses the active document, and prints out the number of point groups
and surfaces to a dialog box.

One command: "Interop".








