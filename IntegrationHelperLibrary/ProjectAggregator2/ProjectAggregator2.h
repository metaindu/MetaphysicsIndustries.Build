/***************************************************************************

Copyright (c) Microsoft Corporation. All rights reserved.
This code is licensed under the Visual Studio SDK license terms.
THIS CODE IS PROVIDED *AS IS* WITHOUT WARRANTY OF
ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING ANY
IMPLIED WARRANTIES OF FITNESS FOR A PARTICULAR
PURPOSE, MERCHANTABILITY, OR NON-INFRINGEMENT.

***************************************************************************/

/*************************************************
This class is a native wrapper for managed IVsHierarchy
to enable variants returned from GetProperty to have
the VT type expected by VS (some VT type cannot be
returned directly from managed code).
**************************************************/

#ifndef __ProjectAggregator2_h
#define __ProjectAggregator2_h
	#include "IProjectAggregator2.h"
	#include "IVsSccProject2.h"
	#include "vsshell.h"
	#include "vsshell2.h"
	#include "vsshell80.h"
	#include "guids.h"

	HRESULT WINAPI GetSccProjectIfSupported(void* pv, REFIID riid, LPVOID* ppv, DWORD_PTR dw);

	// Implements IVsProjectAggregator2 interface
	class CProjectAggregator2 :
		public CComObjectRootEx<CComSingleThreadModel>,
		public CComCoClass<CProjectAggregator2,&CLSID_ProjectAggregator2>, 
		public IVsProjectAggregator2,
		public IVsSccProject2,
		public IVsUIHierarchy // This interface derives from IVsHierarchy
	{
public:
		BEGIN_COM_MAP(CProjectAggregator2)
				COM_INTERFACE_ENTRY(IVsProjectAggregator2)
				COM_INTERFACE_ENTRY(IVsUIHierarchy)
				COM_INTERFACE_ENTRY(IVsHierarchy)
				// Only support the interface (IVsSccProject2) if one of our inner project supports it
				COM_INTERFACE_ENTRY_FUNC(IID_IVsSccProject2, 0, GetSccProjectIfSupported)
				COM_INTERFACE_ENTRY_AGGREGATE( IID_IDispatch, m_srpInner.p )
				COM_INTERFACE_ENTRY_AGGREGATE_BLIND(m_srpMyProject.p)
				COM_INTERFACE_ENTRY_AGGREGATE_BLIND(m_srpInner.p)
		END_COM_MAP()
		DECLARE_POLY_AGGREGATABLE(CProjectAggregator2)
		DECLARE_NO_REGISTRY();

	public:
		CProjectAggregator2()
		{
			m_isSccSupported = false;
			m_fZombie = false;

		}

		~CProjectAggregator2()
		{
		}

		bool IsSccSupported()
		{
			return m_isSccSupported;
		}

public:
	// IVsProjectAggregator2
	public:
	    STDMETHOD(SetMyProject)(IUnknown *punkProject);
		STDMETHOD(SetInner)(IUnknown *punkInner);
	private:
		CComPtr<IUnknown> m_srpInner;
		CComPtr<IUnknown> m_srpMyProject;
		CComPtr<IVsHierarchy> m_srpInnerHierarchy;
		CComPtr<IVsUIHierarchy> m_srpInnerUIHierarchy;
		CComPtr<IVsSccProject2> m_srpInnerIVsSccProject2;
		bool m_isSccSupported;
		bool m_fZombie;

	// IVsHierarchy
	public:
	STDMETHOD(SetSite)(
			/* [in] */ IServiceProvider *pSP);

	STDMETHOD(GetSite)(
			/* [out] */ IServiceProvider **ppSP);

	STDMETHOD(QueryClose)(
			/* [out] */ BOOL *pfCanClose);

	STDMETHOD(Close)(void);

	STDMETHOD(GetGuidProperty)(
			/* [in] */ VSITEMID itemid,
			/* [in] */ VSHPROPID propid,
			/* [out] */ GUID *pguid);

	STDMETHOD(SetGuidProperty)(
			/* [in] */ VSITEMID itemid,
			/* [in] */ VSHPROPID propid,
			/* [in] */ REFGUID guid);

	STDMETHOD(GetProperty)(
			/* [in] */ VSITEMID itemid,
			/* [in] */ VSHPROPID propid,
			/* [out] */ VARIANT *pvar);

	STDMETHOD(SetProperty)(
			/* [in] */ VSITEMID itemid,
			/* [in] */ VSHPROPID propid,
			/* [in] */ VARIANT var);

	STDMETHOD(GetNestedHierarchy)(
			/* [in] */ VSITEMID itemid,
			/* [in] */ REFIID riid,
			/* [out] */ void **ppHierarchyNested,
			/* [out] */ VSITEMID *pitemidNested);

	STDMETHOD(GetCanonicalName)(
			/* [in] */ VSITEMID itemid,
			/* [out] */ BSTR *ppszName);

	STDMETHOD(ParseCanonicalName)(
			/* [in] */ LPCOLESTR pszName,
			/* [out] */ VSITEMID *pitemid);

	STDMETHOD(Unused0)(void);

	STDMETHOD(AdviseHierarchyEvents)(
			/* [in] */ IVsHierarchyEvents *pEventSink,
			/* [out] */ VSCOOKIE *pdwCookie);

	STDMETHOD(UnadviseHierarchyEvents)(
			/* [in] */ VSCOOKIE dwCookie);

	STDMETHOD(Unused1)(void);
	STDMETHOD(Unused2)(void);
	STDMETHOD(Unused3)(void);
	STDMETHOD(Unused4)(void);

    STDMETHOD(QueryStatusCommand)( 
            /* [in] */ VSITEMID itemid,
            /* [unique][in] */ const GUID __RPC_FAR *pguidCmdGroup,
            /* [in] */ ULONG cCmds,
            /* [size_is][out][in] */ OLECMD __RPC_FAR prgCmds[  ],
            /* [unique][out][in] */ OLECMDTEXT __RPC_FAR *pCmdText);

    STDMETHOD(ExecCommand)( 
            /* [in] */ VSITEMID itemid,
            /* [unique][in] */ const GUID __RPC_FAR *pguidCmdGroup,
            /* [in] */ DWORD nCmdID,
            /* [in] */ DWORD nCmdexecopt,
            /* [unique][in] */  VARIANT __RPC_FAR *pvaIn,
            /* [unique][out][in] */ VARIANT __RPC_FAR *pvaOut);


	// IVsSccProject2
	// We implement this interface because the SCC code will try to QI for
	// it after we are closed (at which point we will have released our inner
	// pointers). Our implementation simply delegate to the inner implementation
	// if there is one.
	STDMETHOD(SccGlyphChanged)
	(
		/* [in] */ int cAffectedNodes,
		/* [in, size_is(cAffectedNodes)] */ const VSITEMID rgitemidAffectedNodes[],
		/* [in, size_is(cAffectedNodes)] */ const VsStateIcon rgsiNewGlyphs[],
		/* [in, size_is(cAffectedNodes)] */ const DWORD rgdwNewSccStatus[]
	);

	STDMETHOD(SetSccLocation)
	(
		/* [in] */ LPCOLESTR pszSccProjectName,	// opaque to project
		/* [in] */ LPCOLESTR pszSccAuxPath,		// opaque to project
		/* [in] */ LPCOLESTR pszSccLocalPath,	// opaque to project
		/* [in] */ LPCOLESTR pszSccProvider		// opaque to project
	);

	STDMETHOD(GetSccFiles)
	(
		/* [in] */ VSITEMID itemid,				// Node in project hierarchy
		/* [out] */ CALPOLESTR *pCaStringsOut,	// Files associated with node
		/* [out] */ CADWORD *pCaFlagsOut		// Flags per file
	);

	STDMETHOD(GetSccSpecialFiles)
	(
		/* [in] */ VSITEMID itemid,				// node in project hierarchy
		/* [in] */ LPCOLESTR pszSccFile,		// one of the files associated with the node
		/* [out] */ CALPOLESTR *pCaStringsOut,	// special files associated with above file
		/* [out] */ CADWORD *pCaFlagsOut		// flags per special file
	);
	};


#endif
