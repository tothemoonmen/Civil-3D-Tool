CustomDraw C++ ReadMe.

(C) Copyright 2026 by Autodesk, Inc.


By using this code, you are agreeing to the terms
and conditions of the License Agreement that appeared
and was accepted upon download or installation
(or in connection with the download or installation)
of the Autodesk software in which this code is included.
All permissions on use of this code are as set forth
in such License Agreement provided that the above copyright
notice appears in all authorized copies and that both that
copyright notice and the limited warranty and
restricted rights notice below appear in all supporting 
documentation.

AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
UNINTERRUPTED OR ERROR FREE.

Use, duplication, or disclosure by the U.S. Government is subject to 
restrictions set forth in FAR 52.227-19 (Commercial Computer
Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
(Rights in Technical Data and Computer Software), as applicable.


Trademarks

Autodesk Civil 3D and ObjectARX are trademarks of Autodesk, Inc., in the 
USA and/or other countries.

All other brand names, product names or trademarks belong to 
their respective holders.


======================================================================
SAMPLE CODE for Autodesk Civil 3D 2027 CustomDraw API
======================================================================

These ObjectARX(TM) source code samples are designed to demonstrate 
the ObjectARX API to Autodesk Civil 3D 2027. They are not polished, and
they do not constitute full tutorials, but they will give you some 
ideas about using this API to customize and extend Autodesk Civil 3D.

Installation steps
------------------

1. Load the project into Microsoft Visual Studio .NET.

2. In the Project Properties, make sure the path is set up correctly in the C/C++ section
   to have the Additional include directories pointing to where you installed
   AutoCAD ObjectARX 2027(For example C:\ObjectARX 2027\inc) and
   the Civil 3D ARX API(For example $(AcadShared)\Civil Engineering 138) in Sample.props file.
   Also include a path to the \inc directory included in this project: <install_dir>\Sample\Civil 3D API\COM\VC++\CustomDraw\inc\.

3. In the Project Properties, make sure the path is set up correctly in the Link section
   to have the Additional library path pointing to the lib directory: <install_dir>\Sample\Civil 3D API\COM\VC++\CustomDraw\lib\.

4. Rebuild the sample application which will creates the .ARX file.

Loading the CustomDraw sample application
----------------------------------------

To load the sample application
1. Enter "ARX" on the Command Line of Autodesk Civil 3D.
2. Choose Load, and then choose C3DCustomDraw.arx in the file browser.


Using the sample
------------------

This sample demonstrates numbering triangles in a surface.

1. Create or open an drawing with a TIN surface.  For example, you can open
   <install_directory>\Help\Civil 3D Tutorials\Drawings\Surface-4A.dwg

2. Load the sample application.

3. Enter "REGEN" on the Command Line to regenerate the drawing.  You'll see
numbers on the surface triangles.

You can remove the sample by entering "ARX" on the Command Line, choose Unload, then enter
"C3DCustomDraw.arx".
