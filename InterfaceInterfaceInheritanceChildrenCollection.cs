
/*****************************************************************************
 *                                                                           *
 *  InterfaceInterfaceInheritanceChildrenCollection.cs                       *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of InterfaceInheritance objects.                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class InterfaceInterfaceInheritanceChildrenCollection : ICollection<InterfaceInheritance>
	{
		public InterfaceInterfaceInheritanceChildrenCollection(Interface parentInterface)
		{
			parent = parentInterface;
			set = new Set<InterfaceInheritance>();
		}

		public virtual void Dispose()
		{
			this.Clear();
            set = null;
		}

		public virtual void Add(InterfaceInheritance inheritance)
		{
			if (!this.Contains(inheritance))
			{
				inheritance.ParentInterface = null;
				set.Add(inheritance);
				inheritance.ParentInterface = parent;
			}
		}

		public virtual void Clear()
		{
			List<InterfaceInheritance>	list;
			list = new List<InterfaceInheritance>();
			foreach (InterfaceInheritance inheritance in this)
			{
				list.Add(inheritance);
			}
			foreach (InterfaceInheritance inheritance in list)
			{
				this.Remove(inheritance);
			}
			set.Clear();
		}

		public virtual bool Contains(InterfaceInheritance inheritance)
		{
			return set.Contains(inheritance);
		}

		public virtual bool Remove(InterfaceInheritance inheritance)
		{
			bool	b;
			b = set.Remove(inheritance);
			if (b && inheritance.ParentInterface == parent)
			{
				inheritance.ParentInterface = null;
			}
			return b;
		}

		public virtual void CopyTo(InterfaceInheritance[] r, int i)
		{
			set.CopyTo(r, i);
		}

		public virtual IEnumerator<InterfaceInheritance> GetEnumerator()
		{
			return set.GetEnumerator();
		}

		public virtual bool IsReadOnly
		{
			get
			{
				return set.IsReadOnly;
			}
		}

		public virtual int Count
		{
			get
			{
				return set.Count;
			}
		}

		  System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
            return GetEnumerator();
		}

		protected  Interface                 parent;
		protected  Set<InterfaceInheritance> set;
	}
}
