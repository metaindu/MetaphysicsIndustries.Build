
/*****************************************************************************
 *                                                                           *
 *  GtpcSetEventArgs.cs                                                      *
 *  22 June 2007                                                             *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  Args class for events that are invoked when one of a                     *
 *    GenericTypeParameterCollection's elements is set explicitly.           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class GtpcSetEventArgs : GtpcEventArgs
	{
		public GtpcSetEventArgs(Build.GenericTypeParameter newGenericTypeParameter, Build.GenericTypeParameter oldGenericTypeParameter, int index) : base(newGenericTypeParameter, index)
		{
            _oldGenericTypeParameter = oldGenericTypeParameter;
		}

		public Build.GenericTypeParameter NewGenericTypeParameter
		{
			get
			{
				return base.GenericTypeParameter;
			}
		}

		public Build.GenericTypeParameter OldGenericTypeParameter
		{
			get
			{
				return _oldGenericTypeParameter;
			}
		}

		private  Build.GenericTypeParameter _oldGenericTypeParameter;
	}

	public delegate void GtpcSetEventHandler(object sender, GtpcEventArgs e);

}
