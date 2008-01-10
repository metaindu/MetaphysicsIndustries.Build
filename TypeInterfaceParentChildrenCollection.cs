/*****************************************************************************
 *                                                                           *
 *  TypeInterfaceParentChildrenCollection.cs                                 *
 *  31 December 2007                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An unordered collection of Interface objects.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class TypeInterfaceParentChildrenCollection : ICollection<Interface>, IDisposable
	{
		public TypeInterfaceParentChildrenCollection(Type parent)
		{
			_parent = parent;
		}

		public virtual void Dispose()
		{
			Clear();
			//this._set.Dispose();
			_set = null;
		}


		//ICollection<Interface>
		public virtual void Add(Interface item)
		{
			if (!Contains(item))
			{
				item.ParentType = null;
				_set.Add(item);
				item.ParentType = _parent;
			}
		}

		public virtual bool Contains(Interface item)
		{
			return _set.Contains(item);
		}

		public virtual bool Remove(Interface item)
		{
			if (Contains(item))
			{
				item.ParentType = null;
				return _set.Remove(item);
			}

			return false;
		}

		public virtual void Clear()
		{
			Interface[] r = new Interface[Count];

			CopyTo(r, 0);

			foreach (Interface item in r)
			{
				Remove(item);
			}

			_set.Clear();
		}

		public virtual void CopyTo(Interface[] array, int arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public virtual IEnumerator<Interface> GetEnumerator()
		{
			return _set.GetEnumerator();
		}


		//ICollection<Interface>
		public virtual int Count
		{
			get
			{
				return _set.Count;
			}
		}

		public virtual bool IsReadOnly
		{
			get
			{
				return (_set as ICollection<Interface>).IsReadOnly;
			}
		}

		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}


		private Type _parent;
		private Set<Interface> _set = new Set<Interface>();
	}
}



