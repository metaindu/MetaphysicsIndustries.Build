
/*****************************************************************************
 *                                                                           *
 *  BaseClassInheritance.cs                                                  *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automatically-created class's    *
 *    base class.                                                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Diagnostics;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class BaseClassInheritance : ProjectElement//, ISerializable
	{
		public BaseClassInheritance()
		{
		}

        //public  void Dispose()
        //{
        //}

		public virtual Class InheritedClass
		{
			get
			{
				return inheritedclass;
			}
			set
			{
				if (inheritedclass != value)
				{
                    inheritedclass = value;
				}
			}
		}

        public override Project ParentProject
		{
			get
			{

                return InheritedClass != null ? InheritedClass.ParentProject : null;
			}
		}

		protected  Class inheritedclass;
	}
}
