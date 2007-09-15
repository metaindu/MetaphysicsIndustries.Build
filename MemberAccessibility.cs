
/*****************************************************************************
 *                                                                           *
 *  MemberAccessibility.cs                                                   *
 *  24 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An indicator of what classes can access the members of other classes.    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public enum MemberAccessibility
	{
        Public = 0,
        Protected,
        Private,
        PublicProtected,
        ProtectedPrivate,
        Internal,
    }
}
