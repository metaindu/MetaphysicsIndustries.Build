
/*****************************************************************************
 *                                                                           *
 *  TypePropertyChildrenCollection.cs                                        *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of Property objects.                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class TypePropertyChildrenCollection : ICollection<Property>
	{
        private TypePropertyChildrenCollection() { } 
		public TypePropertyChildrenCollection(Type parentType)
		{
			_parentType = parentType;
			_set = new Set<Property>();
		}

		public  void Dispose()
		{
			Clear();
            //_set = null;
		}

		public virtual void Add(Property property)
		{
			if (!Contains(property))
			{
				property.ParentType = null;
				_set.Add(property);
				property.ParentType = _parentType;
			}
		}

		public virtual void Clear()
		{
            Property[] r = new Property[Count];
            CopyTo(r, 0);
			foreach (Property property in r)
			{
				Remove(property);
			}
			_set.Clear();
		}

		public virtual bool Contains(Property property)
		{
			return _set.Contains(property);
		}

		public virtual bool Remove(Property property)
		{
			bool	b;
			b = _set.Remove(property);
			if (b && property.ParentType == _parentType)
			{
				property.ParentType = null;
			}
			return b;
		}

		public virtual void CopyTo(Property[] r, int i)
		{
			_set.CopyTo(r, i);
		}

		public virtual IEnumerator<Property> GetEnumerator()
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
        private Set<Property> _set;
	}
}
