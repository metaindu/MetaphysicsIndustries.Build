/***************************************************************************

Copyright (c) Microsoft Corporation. All rights reserved.
This code is licensed under the Visual Studio SDK license terms.
THIS CODE IS PROVIDED *AS IS* WITHOUT WARRANTY OF
ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING ANY
IMPLIED WARRANTIES OF FITNESS FOR A PARTICULAR
PURPOSE, MERCHANTABILITY, OR NON-INFRINGEMENT.

***************************************************************************/

// guids.h: definitions of GUIDs/IIDs/CLSIDs used in template services package

#ifndef ___GUIDS_H_
#define ___GUIDS_H_


#ifdef __MIDL__

#error Fill in the 3 different Guids below to build
#define LIBRARYID_ProjectAggregator2		xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
#define CLSID_ProjectAggregator2		xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
#define IID_IVsProjectAggregator2		xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx

#else

extern const GUID CLSID_ProjectAggregator2;

#endif

#endif	// __GUIDS_H_
