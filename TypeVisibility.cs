
/*****************************************************************************
 *                                                                           *
 *  TypeVisibility.cs                                                        *
 *  1 March 2007                                                             *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An enum that indicates whether a type is private to an assembly or       *
 *    exported (public).                                                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public enum TypeVisibility
	{
        Private,
        Public,
    }
}
