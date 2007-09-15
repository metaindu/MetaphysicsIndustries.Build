/***************************************************************************

Copyright (c) Microsoft Corporation. All rights reserved.
This code is licensed under the Visual Studio SDK license terms.
THIS CODE IS PROVIDED *AS IS* WITHOUT WARRANTY OF
ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING ANY
IMPLIED WARRANTIES OF FITNESS FOR A PARTICULAR
PURPOSE, MERCHANTABILITY, OR NON-INFRINGEMENT.

***************************************************************************/

using System;
using System.Xml;
using System.Text;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.TextManager.Interop;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.Designer.Interfaces;
using Microsoft.VisualStudio.Shell;
using IOleServiceProvider = Microsoft.VisualStudio.OLE.Interop.IServiceProvider;
using IServiceProvider = System.IServiceProvider;
using ShellConstants = Microsoft.VisualStudio.Shell.Interop.Constants;
using OleConstants = Microsoft.VisualStudio.OLE.Interop.Constants;

namespace Microsoft.VisualStudio.Package
{
	#region structures
	[StructLayoutAttribute(LayoutKind.Sequential)]
	internal struct _DROPFILES
	{
		public Int32 pFiles;
		public Int32 X;
		public Int32 Y;
		public Int32 fNC;
		public Int32 fWide;
	}
	#endregion

	#region enums
	[PropertyPageTypeConverterAttribute(typeof(OutputTypeConverter))]
	public enum OutputType { Library, WinExe, Exe }

	[PropertyPageTypeConverterAttribute(typeof(DebugModeConverter))]
	public enum DebugMode { Project, Program, URL }

	[PropertyPageTypeConverterAttribute(typeof(BuildActionConverter))]
	public enum BuildAction { None, Compile, Content, EmbeddedResource }


	[PropertyPageTypeConverterAttribute(typeof(PlatformTypeConverter))]
	public enum PlatformType { notSpecified, v1, v11, v2, cli1 }

	[Flags]
	public enum PropPageStatus
	{

		Dirty = 0x1,

		Validate = 0x2,

		Clean = 0x4
	}

	[Flags]
	public enum ModuleKindFlags
	{

		ConsoleApplication,

		WindowsApplication,

		DynamicallyLinkedLibrary,

		ManifestResourceFile,

		UnmanagedDynamicallyLinkedLibrary
	}

	[Flags]
	public enum QueryStatusResult
	{
		NOTSUPPORTED = 0,
		SUPPORTED = 1,
		ENABLED = 2,
		LATCHED = 4,
		NINCHED = 8,
		INVISIBLE = 16
	}

	public enum HierarchyAddType
	{

		AddNewItem,

		AddExistingItem
	}

	public enum CommandOrigin
	{
		UiHierarchy,
		OleCommandTarget
	}

	public enum MSBuildResult
	{ 		
		Suspended,
		Resumed,
		Failed,
		Sucessful,
	}

	public enum WindowFrameShowAction
	{ 
		DontShow,
		Show,
		ShowNoActivate,
		Hide,
	}

	internal enum DropDataType
	{//Drop types
		None,
		Shell,
		VsStg,
		VsRef
	}

	/// <summary>
	/// Used by the hierrachy node to decide which element to redraw.
	/// </summary>
	[Flags]
	public enum UIHierarchyElement
	{ 
		None = 0,
		/// <summary>
		/// This will be translated to VSHPROPID_IconIndex
		/// </summary>
		Icon = 1,
		/// <summary>
		/// This will be translated to VSHPROPID_StateIconIndex
		/// </summary>
		SccState = 2,
		/// <summary>
		/// This will be translated to VSHPROPID_Caption
		/// </summary>
		Caption = 4
	}
	#endregion
} 
