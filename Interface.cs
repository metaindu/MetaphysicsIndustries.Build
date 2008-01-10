
/*****************************************************************************
 *                                                                           *
 *  Interface.cs                                                             *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automatically-created            *
 *    interface.                                                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
	public class Interface : Type
	{
		public Interface()
		{
		}

        public override Class BaseClass
        {
            get
            {
                return null;
            }
            set { }
        }

        public override StaticConstructor StaticConstructor
        {
            get { return null; }
            set { }
        }
	}
}
