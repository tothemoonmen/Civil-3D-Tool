//(C) Copyright 2008 by Autodesk, Inc.
//
//
//By using this code, you are agreeing to the terms
//and conditions of the License Agreement that appeared
//and was accepted upon download or installation
//(or in connection with the download or installation)
//of the Autodesk software in which this code is included.
//All permissions on use of this code are as set forth
//in such License Agreement provided that the above copyright
//notice appears in all authorized copies and that both that
//copyright notice and the limited warranty and
//restricted rights notice below appear in all supporting 
//documentation.
//
//AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
//AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
//MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
//DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
//UNINTERRUPTED OR ERROR FREE.
//
//Use, duplication, or disclosure by the U.S. Government is subject to 
//restrictions set forth in FAR 52.227-19 (Commercial Computer
//Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
//(Rights in Technical Data and Computer Software), as applicable.
//

// StdAfx.h : include file for standard system include files,
//      or project specific include files that are used frequently,
//      but are changed infrequently

#if !defined(AFX_STDAFX_H__25E8220E_9ECE_40F8_9AFE_E1C46A54EFFE__INCLUDED_)
#define AFX_STDAFX_H__25E8220E_9ECE_40F8_9AFE_E1C46A54EFFE__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#pragma warning(disable: 4786)

// according to https://github.com/microsoft/onnxruntime/issues/9735, this is a workaround for debug build errors
#include <windows.h>
#include <vcclr.h>

#ifdef _DEBUG
#undef _DEBUG
#define _DEBUG_THIS_ONLY
#endif

#ifdef _DEBUG_THIS_ONLY
#undef _DEBUG_THIS_ONLY
#define _DEBUG
#endif

// RX Includes
#include "acdb.h"               // acdb definitions
#include "rxregsvc.h"           // ARX linker
#include "dbapserv.h"           // Host application services
#include "aced.h"               // aced stuff
#include "adslib.h"             // RXADS definitions
#include "acdocman.h"           // MDI document manager
#include "dbobjptr.h"
#include "dbents.h"

#endif // !defined(AFX_STDAFX_H__25E8220E_9ECE_40F8_9AFE_E1C46A54EFFE__INCLUDED)
