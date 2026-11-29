''
'' (C) Copyright 2026 by Autodesk, Inc.
''
'' Permission to use, copy, modify, and distribute this software in
'' object code form for any purpose and without fee is hereby granted,
'' provided that the above copyright notice appears in all copies and
'' that both that copyright notice and the limited warranty and
'' restricted rights notice below appear in all supporting
'' documentation.
''
'' AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
'' AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
'' MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
'' DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
'' UNINTERRUPTED OR ERROR FREE.
''
'' Use, duplication, or disclosure by the U.S. Government is subject to
'' restrictions set forth in FAR 52.227-19 (Commercial Computer
'' Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
'' (Rights in Technical Data and Computer Software), as applicable.
''


This sample demonstrates the pipe network API functions, including
using the parts database, creating a pipe network out of pipes
and structures, setting styles, and performing an interference
check.

Make sure Microsoft Word is running before calling either of the
PerformSimplePipeDemonstration or PerformFullPipeDemonstration
subroutines.

Make sure Microsoft Excel is running before calling either of the
ImportFromExcel or ExportToExcel subroutines.


There are four subroutines:

PerformSimplePipeDemonstration - Gets the pipe base objects, sends
a report of all pipe and structure parts to an instance of Microsoft
Word, and creates a simple pipe network using entities.

PerformFullPipeDemonstration - Gets the pipe base objects, loads a
surface, draws an alignment, and creates a pipe network along the
alignment under the surface.  It then sends a report of all pipe and
structure parts to an instance of Microsoft Word, and performs an
interference check.  Finally, it demonstrates the use of dynamic
part properties.

ImportFromExcel - Import Pipes and Structures' data from a Excel file
to the current drawing.

ExportToExcel - Export Pipes and Structures' data in a current drawing 
to a Excel file.


----------------------------------------------------------------------
NOTE: These samples are designed to be run using the the "_Autocad
 Civil 3D (Imperial) NCS.dwt" template.  The sample will work in
 other templates, but certain style elements (such as shading) may not
 be visible and label style elements (text, tick marks, data bands)
 may have an incorrect size.
----------------------------------------------------------------------
----------------------------------------------------------------------
NOTE: You are now required to specify the version number when you
 create COM objects using the GetInterfaceObject method.  For example,
 to create a new AeccApplication object, you would use the following
 code:

 Dim g_oCivilApp As AeccApplication
 Set oApp = ThisDrawing.Application
 Const sAppName = "AeccXUiLand.AeccApplication.13.9"
 Set g_oCivilApp = oApp.GetInterfaceObject(sAppName)
----------------------------------------------------------------------