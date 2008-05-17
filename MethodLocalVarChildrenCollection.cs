
/*****************************************************************************
 *                                                                           *
 *  MethodLocalVarChildrenCollection.cs                                      *
 *  1 September 2007                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 1 September 2007                             *
 *                                                                           *
 *  An unordered collection of LocalVar objects.                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class MethodLocalVarChildrenCollection : ICollection<LocalVar>
	{
        private MethodLocalVarChildrenCollection() { } 
		public MethodLocalVarChildrenCollection(Method method)
		{
			parent = method;
			set = new Set<LocalVar>();
		}

		public  void Dispose()
		{
			Clear();
            //set.Dispose();
            //set = null;
		}

		public virtual void Add(LocalVar lv)
		{
			if (!Contains(lv))
			{
				lv.ParentMethod = null;
				set.Add(lv);
				lv.ParentMethod = parent;
			}
		}

		public virtual void Clear()
		{
			List<LocalVar>	r;
			r = new List<LocalVar>();
			foreach (LocalVar lv in this)
			{
				r.Add(lv);
			}
			foreach (LocalVar lv in r)
			{
				Remove(lv);
			}
			set.Clear();
		}

		public virtual bool Contains(LocalVar lv)
		{
			return set.Contains(lv);
		}

		public virtual bool Remove(LocalVar lv)
		{
			bool	b;
			b = set.Remove(lv);
			if (b && lv.ParentMethod == parent)
			{
				lv.ParentMethod = null;
			}
			return b;
		}

		public virtual void CopyTo(LocalVar[] r, int i)
		{
			set.CopyTo(r, i);
		}

		public virtual IEnumerator<LocalVar> GetEnumerator()
		{
			return set.GetEnumerator();
		}

		public virtual bool IsReadOnly
		{
			get
			{
				return ((ICollection<LocalVar>)(set)).IsReadOnly;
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

		protected  Method        parent;
		protected  Set<LocalVar> set;
	}
}
