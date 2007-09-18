/***************************************************************************

Copyright (c) Microsoft Corporation. All rights reserved.
This code is licensed under the Visual Studio SDK license terms.
THIS CODE IS PROVIDED *AS IS* WITHOUT WARRANTY OF
ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING ANY
IMPLIED WARRANTIES OF FITNESS FOR A PARTICULAR
PURPOSE, MERCHANTABILITY, OR NON-INFRINGEMENT.

***************************************************************************/

// Implementation of DLL Exports.

#include "stdafx.h"
#include "guids.h"
#include "ProjectAggregator2.h"

#include "resource.h"

CComModule _Module;

const GUID CLSID_ProjectAggregator2 =		CLSID_CProjectAggregator2;
const GUID GUID_LIBID_ProjectAggregator2 =	LIBID_ProjectAggregator2;

BEGIN_OBJECT_MAP(ObjectMap)
    OBJECT_ENTRY(CLSID_ProjectAggregator2,CProjectAggregator2)
END_OBJECT_MAP()

/////////////////////////////////////////////////////////////////////////////
// DLL Entry Point
extern "C"
BOOL WINAPI DllMain(HINSTANCE hInstance, DWORD dwReason, LPVOID /*lpReserved*/)
{
    if (dwReason == DLL_PROCESS_ATTACH)
    {
        _Module.Init(ObjectMap, hInstance);
        DisableThreadLibraryCalls(hInstance);
    }
    else if (dwReason == DLL_PROCESS_DETACH)
        _Module.Term();
    return TRUE;    // ok
}

/////////////////////////////////////////////////////////////////////////////
// Used to determine whether the DLL can be unloaded by OLE

STDAPI DllCanUnloadNow(void)
{
    return (_Module.GetLockCount()==0) ? S_OK : S_FALSE;
}

/////////////////////////////////////////////////////////////////////////////
// Returns a class factory to create an object of the requested type

STDAPI DllGetClassObject(REFCLSID rclsid, REFIID riid, LPVOID* ppv)
{
    return _Module.GetClassObject(rclsid, riid, ppv);
}

/////////////////////////////////////////////////////////////////////////////
// RegistrationHelper - Called by DllRegisterServer and DllUnregisterServer

HRESULT RegistrationHelper(BOOL bRegister)
{
    // Get the PATH to this module
    WCHAR szModulePath[MAX_PATH];
    WCHAR szDrive[_MAX_DRIVE];
    WCHAR szDir[_MAX_DIR];
    *szModulePath = 0;
    GetModuleFileNameW(_Module.GetModuleInstance(), szModulePath, sizeof(szModulePath)/sizeof(WCHAR));
    
    if( 0 != _wsplitpath_s(szModulePath, szDrive, _countof( szDrive ), szDir, _countof( szDir ), NULL, 0, NULL, 0) )
    {
        return E_FAIL;
    }

    if( 0 != _wmakepath_s(szModulePath, _countof(szModulePath), szDrive, szDir, NULL, NULL) ) // Path includes trailing slash
    {
        return E_FAIL;
    }

    CComBSTR cbstrCLSID_ProjectAggregator2(CLSID_ProjectAggregator2);
    if (!cbstrCLSID_ProjectAggregator2) 
        return E_OUTOFMEMORY;
    CComBSTR cbstrLIBRARYID_ProjectAggregator2(GUID_LIBID_ProjectAggregator2);
    if (!cbstrLIBRARYID_ProjectAggregator2) 
        return E_OUTOFMEMORY;

    _ATL_REGMAP_ENTRY MapEntries[] =
    {
        { OLESTR("MODULE_DIR"),						szModulePath },
        { OLESTR("CLSID_ProjectAggregator2"),		cbstrCLSID_ProjectAggregator2},
        { OLESTR("LIBRARYID_ProjectAggregator2"),	cbstrLIBRARYID_ProjectAggregator2},
        { NULL, NULL }
    };

    HRESULT hr = _Module.UpdateRegistryFromResource(IDR_WRAPPER, bRegister, MapEntries );

    return hr;
}

/////////////////////////////////////////////////////////////////////////////
// DllRegisterServer - Adds entries to the system registry

STDAPI DllRegisterServer(void)
{
    return RegistrationHelper(true);
}


/////////////////////////////////////////////////////////////////////////////
// DllUnregisterServer - Removes entries from the system registry

STDAPI DllUnregisterServer(void)
{
    return RegistrationHelper(false);
}
