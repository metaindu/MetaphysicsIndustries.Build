
/*****************************************************************************
 *                                                                           *
 *  TypeConstructorChildrenCollection.cs                                     *
 *  22 December 2006                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of Constructor objects.                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class TypeConstructorChildrenCollection : ICollection<Constructor>
	{
		public TypeConstructorChildrenCollection(Class _class)
		{
			parent = _class;
			set = new Set<Constructor>();
		}

		public  void Dispose()
		{
			this.Clear();
			set = null;
		}

		public virtual void Add(Constructor r)
		{
			if (!this.Contains(r))
			{
				r.ParentClass = null;
				set.Add(r);
				r.ParentClass = parent;
			}
		}

		public virtual void Clear()
		{
			List<Constructor>	list;
			list = new List<Constructor>();
			foreach (Constructor r in this)
			{
				list.Add(r);
			}
			foreach (Constructor r in list)
			{
				this.Remove(r);
			}
			set.Clear();
		}

		public virtual bool Contains(Constructor r)
		{
			return set.Contains(r);
		}

		public virtual bool Remove(Constructor r)
		{
			bool	b;
			b = set.Remove(r);
			if (b && r.ParentClass == parent)
			{
				r.ParentClass = null;
			}
			return b;
		}

		public virtual void CopyTo(Constructor[] r, int i)
		{
			set.CopyTo(r, i);
		}

		public virtual IEnumerator<Constructor> GetEnumerator()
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

		protected  Class            parent;
		protected  Set<Constructor> set;
	}
}
