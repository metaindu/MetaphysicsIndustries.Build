
/*****************************************************************************
 *                                                                           *
 *  EventAccessorType.cs                                                     *
 *  24 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An indicator of which of a event's three accessors a particular method   *
 *    is.                                                                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public enum EventAccessorType
	{
        Add,
        Remove,
        Raise,
        Unknown,
    }
}
