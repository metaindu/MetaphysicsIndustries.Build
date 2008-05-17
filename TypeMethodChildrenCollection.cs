
/*****************************************************************************
 *                                                                           *
 *  InterfaceMethodChildrenCollection.cs                                     *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of Method objects.                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class TypeMethodChildrenCollection : ICollection<Method>
	{
        private TypeMethodChildrenCollection() { } 
		public TypeMethodChildrenCollection(Type parentType)
		{
			_parentType = parentType;
			_set = new Set<Method>();
		}

		public  void Dispose()
		{
			Clear();
            //_set = null;
		}

		public virtual void Add(Method method)
		{
			if (!Contains(method))
			{
				method.ParentType = null;
				_set.Add(method);
				method.ParentType = _parentType;
			}
		}

		public virtual void Clear()
		{
            Method[] r = new Method[Count];
            CopyTo(r, 0);
			foreach (Method method in r)
			{
				Remove(method);
			}
			_set.Clear();
		}

		public virtual bool Contains(Method method)
		{
			return _set.Contains(method);
		}

		public virtual bool Remove(Method method)
		{
			bool	b;
			b = _set.Remove(method);
			if (b && method.ParentType == _parentType)
			{
				method.ParentType = null;
			}
			return b;
		}

		public virtual void CopyTo(Method[] r, int i)
		{
			_set.CopyTo(r, i);
		}

		public virtual IEnumerator<Method> GetEnumerator()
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

        private Type _parentType;
        private Set<Method> _set;
	}
}
