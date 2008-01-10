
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

    public class MemberAccessibilityUtil
    {
        public MemberAccessibility Combine(MemberAccessibility x, MemberAccessibility y)
        {
            MemberAccessibility insideAssembly = MemberAccessibility.Private;
            MemberAccessibility outsideAssembly = MemberAccessibility.Private;

            if (x == MemberAccessibility.Public || y == MemberAccessibility.Public ||
                x == MemberAccessibility.PublicProtected || y == MemberAccessibility.PublicProtected ||
                x == MemberAccessibility.Internal || y == MemberAccessibility.Internal)
            {
                insideAssembly = MemberAccessibility.Public;
            }
            else if (x == MemberAccessibility.Protected || y == MemberAccessibility.Protected ||
                     x == MemberAccessibility.ProtectedPrivate || y == MemberAccessibility.ProtectedPrivate)
            {
                insideAssembly = MemberAccessibility.Protected;
            }
            else if (x == MemberAccessibility.Private || y == MemberAccessibility.Private)
            {
                return MemberAccessibility.Private;
            }

            if (x == MemberAccessibility.Public || y == MemberAccessibility.Public)
            {
                return MemberAccessibility.Public;
            }
            else if (x == MemberAccessibility.Protected || y == MemberAccessibility.Protected ||
                x == MemberAccessibility.PublicProtected || y == MemberAccessibility.PublicProtected)
            {
                outsideAssembly = MemberAccessibility.Protected;
            }
            else if (x == MemberAccessibility.Private || y == MemberAccessibility.Private ||
                     x == MemberAccessibility.ProtectedPrivate || y == MemberAccessibility.ProtectedPrivate || 
                     x == MemberAccessibility.Internal || y == MemberAccessibility.Internal)
            {
                outsideAssembly = MemberAccessibility.Private;
            }

            if (insideAssembly == MemberAccessibility.Public)
            {
                if (outsideAssembly == MemberAccessibility.Protected)
                {
                    return MemberAccessibility.PublicProtected;
                }
                else
                {
                    return MemberAccessibility.Internal;
                }
            }
            else if (outsideAssembly == MemberAccessibility.Protected)
            {
                return MemberAccessibility.Protected;
            }
            else
            {
                return MemberAccessibility.ProtectedPrivate;
            }
        }
    }
}
