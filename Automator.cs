
/*****************************************************************************
 *                                                                           *
 *  Automator.cs                                                             *
 *  22 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automator, an object that        *
 *    implements one of a class's interfaces.                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Diagnostics;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class Automator : ProjectElement, ISerializable
	{
		public Automator()
		{
		}

		public override void Dispose()
		{
			ParentClass = null;

            base.Dispose();
		}

		public virtual void Serialize(SerializationContext tw)
		{
			Debug.WriteLine("Automator.Serialize not implemented" /*+ __WCODESIG__*/);
		}

		public virtual void Deserialize(DeserializationContext tr)
		{
			Debug.WriteLine("Automator.Deserialize not implemented" /*+ __WCODESIG__*/);
		}

		public virtual Class ParentClass
		{
			get
			{
				return parentclass;
			}
			set
			{
                //if (ParentClass != value)
                //{
                //    if (ParentClass != null)
                //    {
                //        ParentClass.Automators.Remove(this);
                //    }
                //    parentclass = value;
                //    if (ParentClass != null)
                //    {
                //        ParentClass.Automators.Add(this);
                //    }
                //}
			}
		}

        public override Project ParentProject
		{
			get
			{
				return ParentClass.ParentProject;
			}
		}

		protected  Class parentclass;
	}
}
