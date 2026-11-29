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

Surfaces CalculateWaterdrop sample
This sample demonstrates how to use the Civil 3D Surfaces .NET API to 
calculate waterdrops. In the Civil 3D GUI, the Waterdrop command is a 
tool to verify flow paths of a surface. You select or enter a point on a 
surface, and Civil draws a polyline representing the flow path of water 
from that point. This example creates a water-drop path from the 
centroid of all triangles in a surface, which can help you visualize the 
path rainwater runoff takes across a surface. There are a few reasons to 
perform this sort of analysis: 

* The collection of water-drop endpoints could be used as Discharge 
Points for the Catchment Command. 

* This command can provide a visualization of the surface and Civil 3D 
Inlets locations- Does the surface drain to the inlet, or is the inlet 
in the incorrect location? 

* The density of flow paths provides a visualization of flow 
accumulation. An interruption of that flow might be a "sink" or a 
watershed term for a "puddle", or simply the need to verify the TIN 
triangles and/or the need to add break-lines along valleys. 

This sample: 
- Prompts for a TIN surface to operate on.
- Iterates through all triangles on the surface, calculating the 
centroid of the triangle, and creating a waterdrop there.
- Saves each resulting waterdrop polyline to a "drops" collection.
- Calculates a collection of waterdrop endpoints, called "sinks".
- Marks each sink with a marker in modelspace. 

There is one command: CDS_CalculateWaterdrops 
