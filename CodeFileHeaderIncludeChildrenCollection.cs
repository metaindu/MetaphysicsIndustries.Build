
/*****************************************************************************
 *                                                                           *
 *  CodeFileHeaderIncludeChildrenCollection.cs                               *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of HeaderInclude objects.                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class CodeFileHeaderIncludeChildrenCollection : ICollection<HeaderInclude>
    {
        private CodeFileHeaderIncludeChildrenCollection() { } 
		public CodeFileHeaderIncludeChildrenCollection(CodeFile cf)
		{
			parent = cf;
			set = new Set<HeaderInclude>();
		}

		public  void Dispose()
		{
			Clear();
			set = null;
		}

		public virtual void Add(HeaderInclude hi)
		{
			if (!Contains(hi))
			{
				hi.ParentCodeFile = null;
				set.Add(hi);
				hi.ParentCodeFile = parent;
			}
		}

		public virtual void Clear()
		{
			List<HeaderInclude>	list;
			list = new List<HeaderInclude>();
			foreach (HeaderInclude hi in this)
			{
				list.Add(hi);
			}
			foreach (HeaderInclude hi in list)
			{
				Remove(hi);
			}
			set.Clear();
		}

		public virtual bool Contains(HeaderInclude hi)
		{
			return set.Contains(hi);
		}

		public virtual bool Remove(HeaderInclude hi)
		{
			bool	b;
			b = set.Remove(hi);
			if (b && hi.ParentCodeFile == parent)
			{
				hi.ParentCodeFile = null;
			}
			return b;
		}

		public virtual void CopyTo(HeaderInclude[] r, int i)
		{
			set.CopyTo(r, i);
		}

		public virtual IEnumerator<HeaderInclude> GetEnumerator()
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

		protected  CodeFile           parent;
		protected  Set<HeaderInclude> set;
	}
}
