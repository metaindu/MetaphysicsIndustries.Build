
/*****************************************************************************
 *                                                                           *
 *  Parameter.cs                                                             *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A parameter to a method.                                                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class Parameter : Variable
	{
		public Parameter()
		{
		}

		public Parameter(Type type, string name) : base(type, name)
		{
		}

        public override Method ParentMethod
        {
            set
            {
                if (ParentMethod != value)
                {
                    if (ParentMethod != null)
                    {
                        ParentMethod.Parameters.Remove(this);
                    }
                    base.ParentMethod = value;
                    if (ParentMethod != null)
                    {
                        ParentMethod.Parameters.Add(this);
                    }
                }
            }
        }
	}
}
