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


This sample demonstrates how to select multiple alignment labels and batch edit their label text.

First the sample prompts to select multi-alignment labels.
Then it prompts for text to replace the original label text. Note that spaces are allowed as part of the text.
Then the sample tries to set override text for every selected label. 
There are some restrictions:
1. Any label without a text component is ignored;  text is not added in this case. 
2. Only the text in the first text component is replaced; if a label contains more than one text component, all except the first one are ignored.
3. Entities that are not an alignment label cannot be selected.


There is one command: BatchEditLabelText