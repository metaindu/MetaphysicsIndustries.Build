
/*****************************************************************************
 *                                                                           *
 *  GtpcEventArgs.cs                                                         *
 *  7 June 2007                                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  Args class for events that are invoked after a                           *
 *    GenericTypeParameterCollection gains or loses an element.              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class GtpcEventArgs : EventArgs
	{
		public GtpcEventArgs(Build.GenericTypeParameter genericTypeParameter, int index)
		{
			if (genericTypeParameter == null) { throw new ArgumentNullException("genericTypeParameter"); }
			_genericTypeParameter = genericTypeParameter;
			_index = index;
		}

		public GtpcEventArgs(Build.GenericTypeParameter genericTypeParameter) : this(genericTypeParameter, -1)
		{
		}

		public virtual Build.GenericTypeParameter GenericTypeParameter
		{
			get
			{
				return _genericTypeParameter;
			}
		}

		public int Index
		{
			get
			{
				return _index;
			}
		}

		private  int                        _index;
		private  Build.GenericTypeParameter _genericTypeParameter;
	}

	public delegate void GtpcEventHandler(object sender, GtpcEventArgs e);

}
