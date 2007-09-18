/***************************************************************************

Copyright (c) Microsoft Corporation. All rights reserved.
This code is licensed under the Visual Studio SDK license terms.
THIS CODE IS PROVIDED *AS IS* WITHOUT WARRANTY OF
ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING ANY
IMPLIED WARRANTIES OF FITNESS FOR A PARTICULAR
PURPOSE, MERCHANTABILITY, OR NON-INFRINGEMENT.

***************************************************************************/

#include "stdafx.h"
#include "ProjectAggregator2.h"

	// ********************************************************************
	// IVsProjectAggregator2::SetInner method.
	// ********************************************************************
	STDMETHODIMP CProjectAggregator2::SetMyProject(IUnknown *punkProject)
	{
		ASSERT(punkProject != NULL);
		if (NULL == punkProject)
		{
			return E_POINTER;
		}

		if (!m_srpMyProject)
		{
			m_srpMyProject = punkProject;

			// Check if the managed project implements IVsUIHierarchy.
			// If so, then we delegate to the managed project, else
			// we will delegate to the innerProject later when SetInner is called.
			// Implementing IVsUIHierarchy on the managed project is optional;
			// it is not considered an error if it is not implemented. 
			HRESULT hr = m_srpMyProject.QueryInterface(&m_srpInnerHierarchy);
			if (SUCCEEDED(hr))
			{
				(void)m_srpMyProject.QueryInterface(&m_srpInnerIVsSccProject2);
				if (m_srpInnerIVsSccProject2 != NULL)
					m_isSccSupported = true;
				hr = m_srpMyProject.QueryInterface(&m_srpInnerUIHierarchy);
			}
			else
				hr = S_OK;	// this is not considered an error here
			
			return hr;
		}
		return E_FAIL;
	}

	// ********************************************************************
	// IVsProjectAggregator2::SetInner method.
	// ********************************************************************
	STDMETHODIMP CProjectAggregator2::SetInner(IUnknown *punkInner)
	{
		ASSERT(punkInner != NULL);
		if (NULL == punkInner)
		{
			return E_POINTER;
		}

		if (!m_srpInner)
		{
			m_srpInner = punkInner;

			// If we don't have cached IVsHierarchy and IVsUIHierarchy
			// pointers yet because the managed project did not implement them,
			// then cache them from the inner project. It is considered an error
			// now if the inner project also does not have these interfaces.
			HRESULT hr = S_OK;
			if (m_srpInnerIVsSccProject2 == NULL)
			{
				(void)m_srpInner.QueryInterface(&m_srpInnerIVsSccProject2);
				if (m_srpInnerIVsSccProject2 != NULL)
					m_isSccSupported = true;
			}
			if (m_srpInnerHierarchy == NULL)
				hr = m_srpInner.QueryInterface(&m_srpInnerHierarchy);
			if (m_srpInnerUIHierarchy == NULL)
				hr = m_srpInner.QueryInterface(&m_srpInnerUIHierarchy);

			ASSERT(m_srpInnerHierarchy.p != NULL);
			ASSERT(m_srpInnerUIHierarchy.p != NULL);
			ASSERT(m_srpInner.p != (IUnknown*)(IVsProjectAggregator2*)this);
			ASSERT(m_srpInnerHierarchy.p != (IUnknown*)(IVsProjectAggregator2*)this);
			return hr;
		}
		else
		{
			// This is used in case of multiple managed
			// flavors agregating each other.
			CComPtr<IVsProjectAggregator2> srpPass;
			HRESULT hr = m_srpInner->QueryInterface(IID_IVsProjectAggregator2, (void**)&srpPass);
			if (SUCCEEDED(hr))
				hr = srpPass->SetInner(punkInner);
			return hr;
		}
		return E_FAIL;
	}

	HRESULT WINAPI GetSccProjectIfSupported(void* pv, REFIID riid, LPVOID* ppv, DWORD_PTR dw)
	{
		*ppv = NULL;
		if (riid == IID_IVsSccProject2 && pv != NULL && ((CProjectAggregator2*)pv)->IsSccSupported())
		{
			*ppv = (IVsSccProject2*)(CProjectAggregator2*)pv;
			((IUnknown*)*ppv)->AddRef();
			return S_OK;
		}
		return E_NOINTERFACE;
	}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Called to set the IServerProvider site.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::SetSite(
			/* [in] */ IServiceProvider *pSP)
{
	HRESULT hr = m_srpInnerHierarchy->SetSite(pSP);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Called to get the IServerProvider site.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::GetSite(
			/* [out] */ IServiceProvider **ppSP)
{
	HRESULT hr = m_srpInnerHierarchy->GetSite(ppSP);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::QueryClose(BOOL *pfCanClose)
{
	HRESULT hr = m_srpInnerHierarchy->QueryClose(pfCanClose);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Called to close the web hierarchy.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::Close(void)
{
	HRESULT hr = S_OK;

	if (!m_fZombie)
	{
		m_fZombie = true;

		hr = m_srpInnerHierarchy->Close();

		if (m_srpInnerUIHierarchy)
		{
			m_srpInnerUIHierarchy = NULL;
		}
		if (m_srpInnerHierarchy)
		{
			m_srpInnerHierarchy = NULL;
		}
		if (m_srpInnerIVsSccProject2)
		{
			m_srpInnerIVsSccProject2 = NULL;
		}
		if (m_srpMyProject)
		{
			m_srpMyProject = NULL;
		}
		if (m_srpInner)
		{
			m_srpInner = NULL;
		}
	}
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Returns the guidType for the itemid.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::GetGuidProperty(
			/* [in] */ VSITEMID itemid,
			/* [in] */ VSHPROPID propid,
			/* [out] */ GUID *pguid)
{
	HRESULT hr = m_srpInnerHierarchy->GetGuidProperty(itemid, propid, pguid);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Returns the guidType for the itemid.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::SetGuidProperty(
			/* [in] */ VSITEMID itemid,
			/* [in] */ VSHPROPID propid,
			/* [in] */ REFGUID guid)
{
	HRESULT hr = m_srpInnerHierarchy->SetGuidProperty(itemid, propid, guid);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Returns the requested property for the itemid.
// This method is the main reason for the existance of this class. It
// ensure that the variant type returned is the one expected by VS.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::GetProperty(
			/* [in] */ VSITEMID itemid,
			/* [in] */ VSHPROPID propid,
			/* [out] */ VARIANT *pvar)
{
	// Delegate to inner hierarchy
	HRESULT hr = m_srpInnerHierarchy->GetProperty(itemid, propid, pvar);

	if (SUCCEEDED(hr))
	{
		// Ensure the VT type match what is expected by VS
		switch (propid)
		{
		case VSHPROPID_Parent:
			V_VT(pvar) = VT_INT_PTR;
			break;

		case VSHPROPID_FirstVisibleChild:
			V_VT(pvar) = VT_INT_PTR;
			break;

		case VSHPROPID_NextVisibleSibling:
			V_VT(pvar) = VT_INT_PTR;
			break;

		case VSHPROPID_FirstChild:
			V_VT(pvar) = VT_INT_PTR;
			break;

		case VSHPROPID_NextSibling:
			V_VT(pvar) = VT_INT_PTR;
			break;

		case VSHPROPID_Root:
			V_VT(pvar) = VT_INT_PTR;				
			break;

		case VSHPROPID_ParentHierarchyItemid:
			V_VT(pvar) = VT_INT_PTR;
			break;

		case VSHPROPID_IsHiddenItem:
			V_VT(pvar)   = VT_BOOL;
			break;

		case VSHPROPID_Caption:
			V_VT(pvar) = VT_BSTR;
			break;

		case VSHPROPID_IconImgList:
			V_VT(pvar) = VT_INT_PTR;		
			break;

		case VSHPROPID_IconIndex:
			V_VT(pvar) = VT_I4;
			break;

		case VSHPROPID_Expandable:
			V_VT(pvar) = VT_I4;
			break;

		case VSHPROPID_ExpandByDefault:
			V_VT(pvar)   = VT_BOOL;
			break;

		case VSHPROPID_Name:
			V_VT(pvar) = VT_BSTR;
			break;

		case VSHPROPID_OpenFolderIconIndex:
			V_VT(pvar) = VT_I4;
			break;

		case VSHPROPID_SelContainer:
			V_VT(pvar) = VT_UNKNOWN;
			break;

		case VSHPROPID_ConfigurationProvider:
			V_VT(pvar) = VT_UNKNOWN;
			break;

		case VSHPROPID_BrowseObject:
			V_VT(pvar) = VT_DISPATCH;
			break;

		case VSHPROPID_AltHierarchy:
			V_VT(pvar) = VT_UNKNOWN;
			break;

		case VSHPROPID_AltItemid:
			V_VT(pvar) = VT_I4;
			break;

		case VSHPROPID_SortPriority:
			V_VT(pvar) = VT_I4;
			break;

		case VSHPROPID_EditLabel:
			V_VT(pvar)   = VT_BSTR;
			break;

		case VSHPROPID_StateIconIndex:
			V_VT(pvar) = VT_I4;
			break;

		case VSHPROPID_ParentHierarchy:
			V_VT(pvar) = VT_UNKNOWN;
			break;

		case VSHPROPID_UserContext:
			V_VT(pvar)   = VT_UNKNOWN;
			break;

		case VSHPROPID_OwnerKey:
			V_VT(pvar) = VT_BSTR;
			break;

		case VSHPROPID_Container:
			V_VT(pvar) = VT_BOOL;
			break;

		default:
			break;
		}
	}

	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Set's the given property on the item specified by itemid.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::SetProperty(
			/* [in] */ VSITEMID itemid,
			/* [in] */ VSHPROPID propid,
			/* [in] */ VARIANT var)
{
	HRESULT hr = m_srpInnerHierarchy->SetProperty(itemid, propid, var);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Returns the nested hierarchy for item id.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::GetNestedHierarchy(
			/* [in] */ VSITEMID itemid,
			/* [in] */ REFIID iidHierarchyNested,
			/* [iid_is][out] */ void  **ppHierarchyNested,
			/* [out] */ VSITEMID *pitemidNested)
{
	HRESULT hr = m_srpInnerHierarchy->GetNestedHierarchy(itemid, iidHierarchyNested, ppHierarchyNested, pitemidNested);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Returns the canonical name for itemid.
//
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::GetCanonicalName(
			/* [in] */ VSITEMID itemid,
			/* [out] */ BSTR *pbstrName)
{
	HRESULT hr = m_srpInnerHierarchy->GetCanonicalName(itemid, pbstrName);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Returns the itemid for the canonical name pszName. The canonical name for
// Web hierarchies is it's absolute url??
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::ParseCanonicalName(
			/* [in] */ LPCOLESTR pszName,
			/* [out] */ VSITEMID *pitemid)
{
	HRESULT hr = m_srpInnerHierarchy->ParseCanonicalName(pszName, pitemid);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Allows for a binary-comapatible change.  Needed since IVsUIHierarchy
// derives from IVsHierarchy
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::Unused0(void)
{
	HRESULT hr = m_srpInnerHierarchy->Unused0();
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Returns our toplevel project automation object
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::AdviseHierarchyEvents(
			/* [in] */ IVsHierarchyEvents *pEventSink,
			/* [out] */ VSCOOKIE *pdwCookie)
{
	HRESULT hr = m_srpInnerHierarchy->AdviseHierarchyEvents(pEventSink, pdwCookie);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Returns our toplevel project automation object
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::UnadviseHierarchyEvents(
			/* [in] */ VSCOOKIE dwCookie)
{
	HRESULT hr = m_srpInnerHierarchy->UnadviseHierarchyEvents(dwCookie);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Allows for a binary-comapatible change.  Needed since IVsUIHierarchy
// derives from IVsHierarchy
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::Unused1(void)
{
	HRESULT hr = m_srpInnerHierarchy->Unused1();
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Allows for a binary-comapatible change.  Needed since IVsUIHierarchy
// derives from IVsHierarchy
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::Unused2(void)
{
	HRESULT hr = m_srpInnerHierarchy->Unused2();
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Allows for a binary-comapatible change.  Needed since IVsUIHierarchy
// derives from IVsHierarchy
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::Unused3(void)
{
	HRESULT hr = m_srpInnerHierarchy->Unused3();
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsHierarchy
// Allows for a binary-comapatible change.  Needed since IVsUIHierarchy
// derives from IVsHierarchy
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::Unused4(void)
{
	HRESULT hr = m_srpInnerHierarchy->Unused4();
	return hr;
}


//---------------------------------------------------------------------------
// interface: IVsUIHierarchy
// Called to update status on a command
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::QueryStatusCommand(
			/* [in] */ VSITEMID itemid,
			/* [unique][in] */ const GUID __RPC_FAR *pguidCmdGroup,
			/* [in] */ ULONG cCmds,
			/* [size_is][out][in] */ OLECMD __RPC_FAR prgCmds[  ],
			/* [unique][out][in] */ OLECMDTEXT __RPC_FAR *pCmdText)
{
	HRESULT hr = m_srpInnerUIHierarchy->QueryStatusCommand(itemid, pguidCmdGroup, cCmds, prgCmds, pCmdText);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsUIHierarchy
// Called to execute the cmdid from the guidCmdSet on the itemid. If itemid =
// VSITEMID_SELECTED (the normal case), the command is applied to the selected
// items.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::ExecCommand(
			/* [in] */		  VSITEMID itemid,
			/* [unique][in] */  const GUID __RPC_FAR *pguidCmdGroup,
			/* [in] */		  DWORD nCmdID,
			/* [in] */		  DWORD nCmdexecopt,
			/* [unique][in] */  VARIANT __RPC_FAR *pvaIn,
			/* [unique][out][in] */ VARIANT __RPC_FAR *pvaOut)
{
	HRESULT hr = m_srpInnerUIHierarchy->ExecCommand(itemid, pguidCmdGroup, nCmdID, nCmdexecopt, pvaIn, pvaOut);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsSccProject2
// Called by the source-control package to inform the project of changes to 
// the SCC glyph on various nodes -- the glyphs are denoted by the shell's icon 
// index (i.e. VsStateIcon enumeration).
// 
// This method can also be called with cAffectedNodes == 0, which indicates
// that the glyph(s) on some file(s), somewhere in the project, changed. In
// this case all the array pointers will be NULL. The project must act as if
// every glyph on every node has potentially changed.  The project should call 
// IVsSccManager2::GetSccGlyph on the SVsSccManager service to retrieve the glyphs 
// for its files. 
//
// NOTE: the source control status per file/node is also passed as an
// annotation; however, projects are encouraged to NOT use these status
// bits, and to only look at the glyphs.
//
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::SccGlyphChanged
	(
		/* [in] */ int cAffectedNodes,
		/* [in, size_is(cAffectedNodes)] */ const VSITEMID rgitemidAffectedNodes[],
		/* [in, size_is(cAffectedNodes)] */ const VsStateIcon rgsiNewGlyphs[],
		/* [in, size_is(cAffectedNodes)] */ const DWORD rgdwNewSccStatus[]
	)
{
	HRESULT hr = S_OK;
	if (m_srpInnerIVsSccProject2)
		hr = m_srpInnerIVsSccProject2->SccGlyphChanged(cAffectedNodes, rgitemidAffectedNodes, rgsiNewGlyphs, rgdwNewSccStatus);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsSccProject2
// Called by the source-control package to inform the project of its source-control
// settings -- this information is used to identify the source-control provider for the
// project, figure out the mapping between the server and disk location
// of the project, etc.
//
// These location settings should be stored in the project file.  When the project
// is opened, use these settings to register the project with the source-control package.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::SetSccLocation
	(
		/* [in] */ LPCOLESTR pszSccProjectName,	// opaque to project
		/* [in] */ LPCOLESTR pszSccAuxPath,		// opaque to project
		/* [in] */ LPCOLESTR pszSccLocalPath,		// opaque to project
		/* [in] */ LPCOLESTR pszSccProvider		// opaque to project
	)
{
	HRESULT hr = S_OK;
	if (m_srpInnerIVsSccProject2)
		hr = m_srpInnerIVsSccProject2->SetSccLocation(pszSccProjectName, pszSccAuxPath, pszSccLocalPath, pszSccProvider);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsSccProject2
	// Called to discover the source-controllable files associated with a node in
	// the project hierarchy.
	//
	// If project returns E_NOTIMPL, IVsProject::GetMkDocument will be called to
	// discover the file associated with the node.  If all project nodes refer to
	// a single file, and there are no special files, then a project can safely
	// always return E_NOTIMPL.
	//
	// If SFF_HasSpecialFiles is set for any of the files associated with the
	// node, GetSccSpecialFiles will be called for those files.
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::GetSccFiles
	(
		/* [in] */ VSITEMID itemid,				// Node in project hierarchy
		/* [out] */ CALPOLESTR *pCaStringsOut,	// Files associated with node
		/* [out] */ CADWORD *pCaFlagsOut			// Flags per file
	)
{
	HRESULT hr = S_OK;
	if (m_srpInnerIVsSccProject2)
		hr = m_srpInnerIVsSccProject2->GetSccFiles(itemid, pCaStringsOut, pCaFlagsOut);
	return hr;
}

//---------------------------------------------------------------------------
// interface: IVsSccProject2
// Called to discover special/hidden files associated with a file on a node
// in the project hierarchy.  This is called when GetSccFiles returns
// that a node is SFF_HasSpecialFiles.
//
// If there are no special files, project can return E_NOTIMPL (or E_FAIL if
// it never expects to be called on this method).
//
// NOTE: this method is normally only called if a project indicates via
// GetSccFiles that a file has special files associated with it. If the
// project subsequently returns E_NOTIMPL, that would be a bit weird...
//---------------------------------------------------------------------------
STDMETHODIMP CProjectAggregator2::GetSccSpecialFiles
	(
		/* [in] */ VSITEMID itemid,				// node in project hierarchy
		/* [in] */ LPCOLESTR pszSccFile,			// one of the files associated with the node
		/* [out] */ CALPOLESTR *pCaStringsOut,	// special files associated with above file
		/* [out] */ CADWORD *pCaFlagsOut			// flags per special file
	)
{
	HRESULT hr = S_OK;
	if (m_srpInnerIVsSccProject2)
		hr = m_srpInnerIVsSccProject2->GetSccSpecialFiles(itemid, pszSccFile, pCaStringsOut, pCaFlagsOut);
	return hr;
}
