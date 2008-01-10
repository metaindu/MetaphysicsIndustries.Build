

/*****************************************************************************
 *                                                                           *
 *  ParentParentParentChildrenCollection.cs                                  *
 *  31 December 2007                                                         *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class ParentParentParentChildrenCollection
    {
		public ParentParentParentChildrenCollection(Parent parent)
		{
			_parent = parent;
			_set = new Set<Parent>();
		}

		public virtual void Dispose()
		{
			Clear();
		}

		public void Add(Parent item)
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
			Parent[] array;

			array = new Parent[Count];
			CopyTo(array, 0);
			foreach (Parent item in array)
			{
				Remove(item);
			}
			_set.Clear();
		}

		public bool Contains(Parent item)
		{
			return _set.Contains(item);
		}

		public bool Remove(Parent item)
		{
			bool ret;

			ret = _set.Remove(item);
			if (ret && item.ParentParent == _parent)
			{
				item.ParentParent = null;
			}
			return ret;
		}

		public void CopyTo(Parent[] array, int arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public IEnumerator<Parent> GetEnumerator()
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

		private Set<Parent> _set;
		private Parent _parent;
    }


