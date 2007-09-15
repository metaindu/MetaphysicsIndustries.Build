
/*****************************************************************************
 *                                                                           *
 *  ClassAutomatorChildrenCollection.cs                                      *
 *  22 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of Automator objects.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class ClassAutomatorChildrenCollection : ICollection<Automator>
	{
		public ClassAutomatorChildrenCollection(Class _class)
		{
			parent = _class;
			set = new Set<Automator>();
		}

		public  void Dispose()
		{
			this.Clear();
            set = null;
		}

		public virtual void Add(Automator automator)
		{
			if (!this.Contains(automator))
			{
				automator.ParentClass = null;
				set.Add(automator);
				automator.ParentClass = parent;
			}
		}

		public virtual void Clear()
		{
			List<Automator>	list;
			list = new List<Automator>();
			foreach (Automator automator in this)
			{
				list.Add(automator);
			}
			foreach (Automator automator in list)
			{
				this.Remove(automator);
			}
			set.Clear();
		}

		public virtual bool Contains(Automator automator)
		{
			return set.Contains(automator);
		}

		public virtual bool Remove(Automator automator)
		{
			bool	b;
			b = set.Remove(automator);
			if (b && automator.ParentClass == parent)
			{
				automator.ParentClass = null;
			}
			return b;
		}

		public virtual void CopyTo(Automator[] r, int i)
		{
			set.CopyTo(r, i);
		}

		public virtual IEnumerator<Automator> GetEnumerator()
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

		protected  Class          parent;
		protected  Set<Automator> set;
	}
}
