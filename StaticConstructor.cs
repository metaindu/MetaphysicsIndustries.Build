
/*****************************************************************************
 *                                                                           *
 *  StaticConstructor.cs                                                     *
 *  25 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A constructor that initializes a classes static members.                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class StaticConstructor : Constructor
	{
		public StaticConstructor()
		{
			
		}

        //public  void Dispose()
        //{
			
        //}

        //public override ProjectElement BeginClone()
        //{
        //    return new StaticConstructor();
        //}

        //public override string CalcBodyStatic()
        //{
        //    return "static ";
        //}

		public override bool IsStatic
		{
			get
			{
				return true;
			}
			set
			{
                //if (value)
                //{
                //    //Method.IsStatic = true;
                //}
                //else
                //{
                //    throw new InvalidOperationException("A static constructor must be static" /*+ __WCODESIG__*/);
                //}
			}
		}

        public override Type ParentType
		{
			set
			{
                if (ParentType != value)
                {
                    Type temp = ParentType;

                    SetParentType(value);

                    if (temp != null)
                    {
                        temp.StaticConstructor = null;
                    }

                    if (ParentType != null)
                    {
                        ParentType.StaticConstructor = this;
                    }
                }
			}
		}

		public override MemberAccessibility Accessibility
		{
			get
			{
				return MemberAccessibility.Private;
			}
			set
			{
                //if (value != MemberAccessibility.Private)
                //{
                //    throw new InvalidOperationException("Accessibility of a static constructor must be private" /*+ __WCODESIG__*/);
                //}
			}
		}

	}
}
