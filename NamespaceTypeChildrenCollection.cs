
/*****************************************************************************
 *                                                                           *
 *  NamespaceInterfaceChildrenCollection.cs                                  *
 *  16 December 2006                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of Interface objects.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class NamespaceTypeChildrenCollection : ICollection<Build.Type>
	{
        private NamespaceTypeChildrenCollection() { } 
		public NamespaceTypeChildrenCollection(Namespace _namespace)
		{
			_parent = _namespace;
            _set = new Set<Type>();
		}

		public  void Dispose()
		{
			Clear();
            //_set = null;
		}

        public void AddRange(IEnumerable<Type> items)
        {
            foreach (Type item in items)
            {
                Add(item);
            }
        }

        public virtual void Add(Type item)
		{
			if (!Contains(item))
			{
				item.ParentNamespace = null;
				_set.Add(item);
				item.ParentNamespace = _parent;
			}
		}

		public virtual void Clear()
		{
            Type[] r = new Type[Count];
            CopyTo(r, 0);
            foreach (Type item in r)
			{
				Remove(item);
			}
			_set.Clear();
		}

        public virtual bool Contains(Type item)
		{
			return _set.Contains(item);
		}

        public virtual bool Remove(Type item)
		{
			bool	b;
			b = _set.Remove(item);
			if (b && item.ParentNamespace == _parent)
			{
				item.ParentNamespace = null;
			}
			return b;
		}

        public virtual void CopyTo(Type[] r, int i)
		{
			_set.CopyTo(r, i);
		}

        public virtual IEnumerator<Type> GetEnumerator()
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

        private Namespace _parent;
        private Set<Build.Type> _set;
	}
}
