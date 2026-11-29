#pragma once
#ifndef CUSTOM_TOOLSPACE_PALETTE_H
#define CUSTOM_TOOLSPACE_PALETTE_H
// (C) Copyright 2008-2009 by Autodesk, Inc.
//
// Permission to use, copy, modify, and distribute this software in
// object code form for any purpose and without fee is hereby granted,
// provided that the above copyright notice appears in all copies and
// that both that copyright notice and the limited warranty and
// restricted rights notice below appear in all supporting
// documentation.
//
// AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
// AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
// MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
// DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
// UNINTERRUPTED OR ERROR FREE.
//
// Use, duplication, or disclosure by the U.S. Government is subject to
// restrictions set forth in FAR 52.227-19 (Commercial Computer
// Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
// (Rights in Technical Data and Computer Software), as applicable.
//

extern void cmdShowCustomToolspacePalette();
extern void cmdHideCustomToolspacePalette();

/// <summary>
/// This is a macro to indicate when a string does not get translated.
/// </summary>
#ifndef _DNT
#define _DNT(x) _T(x)
#endif


#endif // CUSTOM_TOOLSPACE_PALETTE_H


