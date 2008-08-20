
/*****************************************************************************
 *                                                                           *
 *  NamespaceNamespaceChildrenCollection.cs                                  *
 *  24 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of Namespace objects.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class NamespaceNamespaceChildrenCollection : ICollection<Namespace>
	{
        private NamespaceNamespaceChildrenCollection() { } 
		public NamespaceNamespaceChildrenCollection(Namespace _namespace)
		{
			parent = _namespace;
			set = new Set<Namespace>();
		}

		public  void Dispose()
		{
			Clear();
            //set = null;
		}

        public void AddRange(IEnumerable<Namespace> items)
        {
            foreach (Namespace item in items)
            {
                Add(item);
            }
        }

		public virtual void Add(Namespace _namespace)
		{
			if (!Contains(_namespace))
			{
				_namespace.ParentNamespace = null;
				set.Add(_namespace);
				_namespace.ParentNamespace = parent;
			}
		}

		public virtual void Clear()
		{
			List<Namespace>	list;
			list = new List<Namespace>();
			foreach (Namespace _namespace in this)
			{
				list.Add(_namespace);
			}
			foreach (Namespace _namespace in list)
			{
				Remove(_namespace);
			}
			set.Clear();
		}

		public virtual bool Contains(Namespace _namespace)
		{
			return set.Contains(_namespace);
		}

		public virtual bool Remove(Namespace _namespace)
		{
			bool	b;
			b = set.Remove(_namespace);
			if (b && _namespace.ParentNamespace == parent)
			{
				_namespace.ParentNamespace = null;
			}
			return b;
		}

		public virtual void CopyTo(Namespace[] r, int i)
		{
			set.CopyTo(r, i);
		}

		public virtual IEnumerator<Namespace> GetEnumerator()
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

		protected  Namespace      parent;
		protected  Set<Namespace> set;
	}
}
