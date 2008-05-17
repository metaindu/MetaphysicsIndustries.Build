/***************************************************************************

Copyright (c) Microsoft Corporation. All rights reserved.
This code is licensed under the Visual Studio SDK license terms.
THIS CODE IS PROVIDED *AS IS* WITHOUT WARRANTY OF
ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING ANY
IMPLIED WARRANTIES OF FITNESS FOR A PARTICULAR
PURPOSE, MERCHANTABILITY, OR NON-INFRINGEMENT.

***************************************************************************/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.Shell;
using System.Runtime.InteropServices;
using System.Reflection; // to retrieve version info....
using Microsoft.VisualStudio.ProjectAggregator2.Interop;

namespace Microsoft.VisualStudio.Package 
{
    //[CLSCompliant(false)]
	[ComVisible(true)]
	public abstract class ProjectFactory : IVsProjectFactory
	{
		#region fields
		private Microsoft.VisualStudio.Shell.Package package;
		private IServiceProvider site;

		#endregion

		#region properties
		protected Microsoft.VisualStudio.Shell.Package Package
		{
			get
			{
				return this.package;
			}
		}

		protected IServiceProvider Site
		{
			get
			{
				return this.site;
			}
		}

	
		#endregion

		#region ctor
		protected ProjectFactory(Microsoft.VisualStudio.Shell.Package package) 
		{
			this.package = package;
			this.site = package;
		}
		#endregion

		#region abstract methods
		protected abstract ProjectNode CreateProject();
		#endregion

		#region IVsProjectFactory methods
		public virtual int CanCreateProject(string filename, uint flags, out int canCreate) 
		{
			canCreate = 1;
			return VSConstants.S_OK;
		}
		
		public virtual int Close() 
		{
			this.package = null;
			return VSConstants.S_OK;
		}

		int IVsProjectFactory.CreateProject(string filename, string location, string name, uint flags, ref Guid iidProject, out IntPtr ptrProject, out int canceled) 
		{
			//Init output params
			ptrProject = IntPtr.Zero;
			canceled = 0;

			//Verify that the location is not null and it is not a relative path when a new project is created
			//based on an existing project template
			if ((VSConstants.CEF_CLONEFILE & flags) != 0)
			{
				if (string.IsNullOrEmpty(location))
				{
					return VSConstants.E_INVALIDARG;
				}
				else if (!Path.IsPathRooted(location))
				{
					return VSConstants.E_INVALIDARG;
				}
			}

			ProjectNode project = CreateProject();

			// Aggregate the project with a native wrapper to set the VARIANT returned from
			// GetProperty to the correct variant type (VT).
			Type wrapperType = Type.GetTypeFromProgID("VisualStudio.ProjectAggregator2");
			object wrapperObject = Activator.CreateInstance(wrapperType);
			IVsProjectAggregator2 wrapper = (IVsProjectAggregator2)wrapperObject;
			IntPtr wrapperUnknown = IntPtr.Zero;
			IntPtr innerUnknown = IntPtr.Zero;
			try
			{
				wrapperUnknown = Marshal.GetIUnknownForObject(wrapper);
				innerUnknown = Marshal.CreateAggregatedObject(wrapperUnknown, project);

				if (innerUnknown == IntPtr.Zero)
				{
					return NativeMethods.E_FAIL;
				}

				wrapper.SetInner(innerUnknown);

				project.Load(filename, location, name, flags, ref iidProject, out canceled);

				// Get a native pointer to the project
				// Note: we need to return an AddRef'ed IUnknown (AddRef comes from CreateInstance call).
				ptrProject = wrapperUnknown;
				wrapperUnknown = IntPtr.Zero;
			}
			catch (ArgumentException error)
			{
				// If the reason you are here is that the project object already had a CCW before the call
				// to CreateAggregatedObject, then the solution is to find what operation you made between
				// that caused a CCW to be created and move it after the call to CreateAggregatedObject.
				// The most common way to cause the CCW to be created are to call GetIUnknownForObject
				// on the project object, or to pass it to a method implemented in native C++ (such as many
				// of the VS methods). An example of the later would be passing it to register for some events.
				Debug.Fail(error.Message);
				throw;
			}
			finally 
			{
				if (innerUnknown != IntPtr.Zero)
				{
					Marshal.Release(innerUnknown);
				}
				if (wrapperUnknown != IntPtr.Zero)
				{
					Marshal.Release(wrapperUnknown);
				}
			}

			return VSConstants.S_OK;
		}


		public virtual int SetSite(Microsoft.VisualStudio.OLE.Interop.IServiceProvider site) 
		{
			this.site = new ServiceProvider(site);

			return VSConstants.S_OK;
		}
		#endregion 
	}
} // namespace end
