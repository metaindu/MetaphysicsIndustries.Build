
/*****************************************************************************
 *                                                                           *
 *  Struct.cs                                                                *
 *  7 July 2007                                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  Renamed from ValueType to Struct on 18 December 2008.                    *
 *                                                                           *
 *  A class that represents value types.                                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
	public class Struct : Type
	{
        public override Class BaseClass
        {
            get
            {
                return SystemTypes.ValueType;
            }
            set { }
        }

        public override bool IsSealed
        {
            get { return true; }
            set { }
        }
    }
}
