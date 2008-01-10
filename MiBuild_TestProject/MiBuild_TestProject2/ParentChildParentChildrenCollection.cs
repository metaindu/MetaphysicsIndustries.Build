

/*****************************************************************************
 *                                                                           *
 *  ParentChildParentChildrenCollection.cs                                   *
 *  1 January 2008                                                           *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class ParentChildParentChildrenCollection : ICollection<Child>, System.IDisposable
    {
		public ParentChildParentChildrenCollection(Parent parent)
		{
			_parent = parent;
			_set = new Set<Child>();
		}

		public virtual void Dispose()
		{
			Clear();
		}

		public void Add(Child item)
		{
			if (!Contains(item))
			{
				item.ParentParent = null;
				_set.Add(item);
				item.ParentParent = _parent;
			}
		}

		public void Clear()
		{
			Child[] array;

			array = new Child[Count];
			CopyTo(array, 0);
			foreach (Child item in array)
			{
				Remove(item);
			}
			_set.Clear();
		}

		public bool Contains(Child item)
		{
			return _set.Contains(item);
		}

		public bool Remove(Child item)
		{
			bool ret;

			ret = _set.Remove(item);
			if (ret && item.ParentParent == _parent)
			{
				item.ParentParent = null;
			}
			return ret;
		}

		public void CopyTo(Child[] array, int arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public IEnumerator<Child> GetEnumerator()
		{
			return _set.GetEnumerator();
		}

		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public bool IsReadOnly
		{
			get
			{
				return _set.IsReadOnly;
			}
		}

		public int Count
		{
			get
			{
				return _set.Count;
			}
		}

		private Set<Child> _set;
		private Parent _parent;
    }


