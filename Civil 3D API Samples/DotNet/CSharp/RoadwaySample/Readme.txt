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

Corridor sample
This sample demonstrates how to use the Civil 3D roadway related .NET API
to manipulate subassemblies, assemblies, corridors, etc.

The commands in this dll can be loaded into AcCoreConsole.exe to do batch
operation as needed.

* SubassemblyCommands.cs
- DumpSubassemblies: dump subassembly files, class names, versions and status
in the drawing.

- PackageDrawingWithSA: package the drawing together with the subassemblies
used in the drawing. The subassembly files will be placed in the drawing folder,
or sub folders of the drawing folder. And the subassebmlies will be changed to be
pointing at them.

- UpdateAllSubassemblies: update all out-of-date subassemblies in the drawing. 
You can use "Batch save utility" tool and load "updateAllSubassemblies.scr" file
to update subassemblies from multiple drawings.
