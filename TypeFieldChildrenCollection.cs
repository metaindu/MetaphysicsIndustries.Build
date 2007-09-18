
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
        public TypeFieldChildrenCollection(Type _type)
		{
			parent = _type;
			set = new Set<Field>();
		}

		public  void Dispose()
		{
			this.Clear();
			set = null;
		}

		public virtual void Add(Field field)
		{
			if (!this.Contains(field))
			{
				field.ParentType = null;
				set.Add(field);
				field.ParentType = parent;
			}
		}

		public virtual void Clear()
		{
            Field[] r = new Field[Count];
            CopyTo(r, 0);
			foreach (Field field in r)
			{
				this.Remove(field);
			}
			set.Clear();
		}

		public virtual bool Contains(Field field)
		{
			return set.Contains(field);
		}

		public virtual bool Remove(Field field)
		{
			bool	b;
			b = set.Remove(field);
			if (b && field.ParentType == parent)
			{
				field.ParentType = null;
			}
			return b;
		}

		public virtual void CopyTo(Field[] r, int i)
		{
			set.CopyTo(r, i);
		}

		public virtual IEnumerator<Field> GetEnumerator()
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

		protected  Type      parent;
		protected  Set<Field> set;
	}
}
