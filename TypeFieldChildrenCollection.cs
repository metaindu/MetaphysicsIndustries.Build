
/*****************************************************************************
 *                                                                           *
 *  TypeFieldChildrenCollection.cs                                           *
 *  22 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of Field objects.                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class TypeFieldChildrenCollection : ICollection<Field>
	{
        private TypeFieldChildrenCollection() { } 
        public TypeFieldChildrenCollection(Type _type)
		{
			_parent = _type;
			_set = new Set<Field>();
		}

		public  void Dispose()
		{
			Clear();
            //_set = null;
		}

		public virtual void Add(Field field)
		{
			if (!Contains(field))
			{
				field.ParentType = null;
				_set.Add(field);
				field.ParentType = _parent;
			}
		}

		public virtual void Clear()
		{
            Field[] r = new Field[Count];
            CopyTo(r, 0);
			foreach (Field field in r)
			{
				Remove(field);
			}
			_set.Clear();
		}

		public virtual bool Contains(Field field)
		{
			return _set.Contains(field);
		}

		public virtual bool Remove(Field field)
		{
			bool	b;
			b = _set.Remove(field);
			if (b && field.ParentType == _parent)
			{
				field.ParentType = null;
			}
			return b;
		}

		public virtual void CopyTo(Field[] r, int i)
		{
			_set.CopyTo(r, i);
		}

		public virtual IEnumerator<Field> GetEnumerator()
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

        private Type _parent;
        private Set<Field> _set;
	}
}
