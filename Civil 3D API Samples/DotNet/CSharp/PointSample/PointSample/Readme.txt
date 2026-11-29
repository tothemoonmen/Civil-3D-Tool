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


This sample demonstrates how to work with CogoPoint objects.

There are two parts to this sample.

PointDescriptionFile.cs : This sample illustrates a simple method to export COGO Point information to an Excel file,
and then import the same information back into the document.  A user can export points, update Northing, Easting, Elevation,
Raw Description, and Full Description information for points, and then re-import that information to bulk-edit points.

The sample requires that Excel is installed, and the Import sample requires the file created by the Export sample to 
be opened.

There are two commands: ExportPointsToExcel and ImportPointsFromExcel.

PointParcelSample.cs : This sample illustrates adding COGO Points to the vertices of parcels, and creates a point group to
organize them.  It can be adapted to add COGO Points to any Civil drawing object.

There are two commands: AddPointsToParcel (prompt user to select a parcel) and AddPointsToAllParcels (add points to all
parcels in the drawing).