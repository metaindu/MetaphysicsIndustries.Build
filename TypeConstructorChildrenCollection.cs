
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
        private TypeConstructorChildrenCollection() { } 
		public TypeConstructorChildrenCollection(Type parent)
		{
			_parent = parent;
			_set = new Set<Constructor>();
		}

		public virtual void Dispose()
		{
			Clear();
            //_set = null;
		}

		public virtual void Add(Constructor r)
		{
			if (!Contains(r))
			{
				r.ParentType = null;
				_set.Add(r);
				r.ParentType = _parent;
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
				Remove(r);
			}
			_set.Clear();
		}

		public virtual bool Contains(Constructor r)
		{
			return _set.Contains(r);
		}

		public virtual bool Remove(Constructor r)
		{
			bool	b;
			b = _set.Remove(r);
			if (b && r.ParentType == _parent)
			{
				r.ParentType = null;
			}
			return b;
		}

		public virtual void CopyTo(Constructor[] r, int i)
		{
			_set.CopyTo(r, i);
		}

		public virtual IEnumerator<Constructor> GetEnumerator()
		{
			return _set.GetEnumerator();
		}

		public virtual bool IsReadOnly
		{
			get
			{
				return _set.IsReadOnly;
			}
		}

		public virtual int Count
		{
			get
			{
				return _set.Count;
			}
		}

		  System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
            return GetEnumerator();
		}

		private  Type            _parent;
        private Set<Constructor> _set;
	}
}
