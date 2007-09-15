/***************************************************************************

Copyright (c) Microsoft Corporation. All rights reserved.
This code is licensed under the Visual Studio SDK license terms.
THIS CODE IS PROVIDED *AS IS* WITHOUT WARRANTY OF
ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING ANY
IMPLIED WARRANTIES OF FITNESS FOR A PARTICULAR
PURPOSE, MERCHANTABILITY, OR NON-INFRINGEMENT.

***************************************************************************/

// stdafx.h : include file for standard system include files,
//      or project specific include files that are used frequently,
//      but are changed infrequently

#if !defined(AFX_STDAFX_H__6D862BD4_E14A_11D1_9D57_0060081840F3__INCLUDED_)
#define AFX_STDAFX_H__6D862BD4_E14A_11D1_9D57_0060081840F3__INCLUDED_

#if _MSC_VER >= 1000
#pragma once
#endif // _MSC_VER >= 1000

#define STRICT

#define _WIN32_WINNT 0x0400
#define _ATL_APARTMENT_THREADED
#define VSUTIL_NO_CSTRING
//#include <vsmematl.h>

#include <atlbase.h>
#include <comdef.h>
#include <atlstr.h>
#include <atlcom.h>


#include "vsassert.h"

#define VSASSERT_SET_DEFAULTS
// Use Visual Studio assert mechanism
#undef _ASSERT
#define _ASSERT(x) VSASSERT(x, "")

#ifndef ASSERT
#define ASSERT _ASSERTE
#endif //ASSERT


#define NUMBER_OF(x) (sizeof(x) / sizeof((x)[0]))




#include "oleipc.h"        // for ComponentUIManager

extern CComModule _Module;


#endif // !defined(AFX_STDAFX_H__6D862BD4_E14A_11D1_9D57_0060081840F3__INCLUDED)
