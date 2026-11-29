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



This sample demonstrates various method of loading TIN surfaces
and directly manipulating TIN surface points.  It also demonstrates
various features of points, including styles, label styles, and
description keys.


There are four subroutines:

AddPointsToSurfaceTest - Loads a surface from an XML file.  Creates
a point description key.  Assigns points to a point group using
QueryBuilder, adds the point group to the TIN surface, and sets the
point style of the new points using the point description key.

LoadPointsFromFileTest - Loads a series of points from a text file
in PENZ format.

CreateSurfaceFromFileTest - Creates a TIN surface by loading point
data from a text file.

SelectPointsWithMouseTest - Demonstrates the AeccDocument.SelectPoints
method, which allows the user to select points in the active
document.  Call this subroutine only if there are points in the
active document that can be selected.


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