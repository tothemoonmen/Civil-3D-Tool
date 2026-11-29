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
Grading Working Planes VBA Sample

This VBA sample demonstrates several key techniques for
working with VBA within Autodesk Civil 3D, including surface creation, surface data
manipulation, and advanced prompting.

This sample contains four macros:

WorkingPlane.DefineBy2Point
This macro defines a temporary planar Civil 3D surface given a starting point, flow
direction and grade.

WorkingPlane.DefineBy3Point
This macro defines a temporary planar Civil 3D surface given 3 points.

WorkingPlane.Resize
This macro allows you to resize the existing working plane surface so that it is large
enough to include the newly picked 2d point, while maintaining the existing origin and
grade.

WorkingPlane.Move
This macro allows the existing working plane to easily be moved while translating a key
point on the surface to a new location.

The created surface planar is temporary in the sense that running each of these macros
will modify the existing working plane surface, if it exists instead of creating a new
one. It is a real Civil 3D surface that will be saved with the drawing, so if you want
to keep the surface rather than redefine it, just rename the working plane surface
before running one of the "DefineBy*" macros. Point selection prompts that offer the
"Surface" keyword option allow you to set the elevation of the picked point by
referencing a specified surface.


Details about how to install/use these macros:

You can set up the VBA application to automatically load on startup by using the
"Appload" command.
Select the "Contents..." button for the "Startup Suite" in the lower right-hand corner
of the dialog. When the "Startup Suite" dialog pops up, choose the "Add" button in the
lower left corner. When the file browser dialog pops up, choose "VBA Files (*.dvb)" for
the "Files of type" drop down, and browse to the macro file. After doing this, the app
will load every time you start Civil 3D.

To run the macros, you can either use the VBARUN command and select from the dialog, or
use the command line versions:

-vbarun WorkingPlane.DefineBy2Point
-vbarun WorkingPlane.DefineBy3Point
-vbarun WorkingPlane.Resize
-vbarun WorkingPlane.Move

Executing these commands from lisp, menu file or the CUI should do the trick

An example of using Lisp to define a command to launch the VBA macro:

(defun C:MyCmd2Pt () (command "-vbarun" "WorkingPlane.DefineBy2Point") (princ) )

Will create a command called "MyCmd2Pt" that will start the VBA macro.

You'll notice when the lisp version of the command is run, the first prompt repeats.
There's an extra bit of output being sent to the command line. It shouldn't affect 
how the macros work.

