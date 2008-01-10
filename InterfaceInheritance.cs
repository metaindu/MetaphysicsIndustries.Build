
/*****************************************************************************
 *                                                                           *
 *  InterfaceInheritance.cs                                                  *
 *  22 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automatically-created class's    *
 *    inheritance of a particular interface.                                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Diagnostics;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class InterfaceInheritance : ProjectElement, ISerializable
	{
		public InterfaceInheritance()
		{
		}

        //public  void Dispose()
        //{
        //}

		public virtual void Serialize(SerializationContext tw)
		{
			Debug.WriteLine("InterfaceInheritance.Serialize not implemented" /*+ __WCODESIG__*/);
		}

		public virtual void Deserialize(DeserializationContext tr)
		{
			Debug.WriteLine("InterfaceInheritance.Deserialize not implemented" /*+ __WCODESIG__*/);
		}

		public virtual Interface InheritedInterface
		{
			get
			{
				return _inheritedInterface;
			}
			set
			{
                if (InheritedInterface != value)
				{
                    _inheritedInterface = value;
				}
			}
		}

		public virtual Interface ParentInterface
		{
			get
			{
				return _parentInterface;
			}
			set
			{
                //if (_parentInterface != value)
                //{
                //    if (_parentInterface != null)
                //    {
                //        _parentInterface.InterfaceInheritances.Remove(this);
                //    }
                //    _parentInterface = value;
                //    if (_parentInterface != null)
                //    {
                //        _parentInterface.InterfaceInheritances.Add(this);
                //    }
                //}
			}
		}

        public override Project ParentProject
		{
			get
			{
				return ParentInterface.ParentProject;
			}
		}

        private Interface _parentInterface = null;
        private Interface _inheritedInterface;
	}
}
