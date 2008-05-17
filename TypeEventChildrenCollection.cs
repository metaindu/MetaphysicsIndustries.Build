
/*****************************************************************************
 *                                                                           *
 *  TypeEventChildrenCollection.cs                                           *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An unordered collection of Event objects.                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class TypeEventChildrenCollection : ICollection<Event>
	{
        private TypeEventChildrenCollection() { } 
		public TypeEventChildrenCollection(Type parentType)
		{
			_parentType = parentType;
			set = new Set<Event>();
		}

		public  void Dispose()
		{
			Clear();
            //set = null;
		}

		public virtual void Add(Event __event)
		{
			if (!Contains(__event))
			{
				__event.ParentType = null;
				set.Add(__event);
				__event.ParentType = _parentType;
			}
		}

		public virtual void Clear()
		{
            Event[] r = new Event[Count];
            CopyTo(r, 0);
			foreach (Event _event in r)
			{
				Remove(_event);
			}
			set.Clear();
		}

		public virtual bool Contains(Event __event)
		{
			return set.Contains(__event);
		}

		public virtual bool Remove(Event __event)
		{
			bool	b;
			b = set.Remove(__event);
			if (b && __event.ParentType == _parentType)
			{
				__event.ParentType = null;
			}
			return b;
		}

		public virtual void CopyTo(Event[] r, int i)
		{
			set.CopyTo(r, i);
		}

		public virtual IEnumerator<Event> GetEnumerator()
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

        private Type _parentType;
        private Set<Event> set;
	}
}
