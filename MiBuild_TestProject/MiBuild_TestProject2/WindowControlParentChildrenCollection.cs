

/*****************************************************************************
 *                                                                           *
 *  WindowControlParentChildrenCollection.cs                                 *
 *  1 January 2008                                                           *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace Stuff
{
	class WindowControlParentChildrenCollection : ICollection<Control>, System.IDisposable
    {
		public WindowControlParentChildrenCollection(Window parent)
		{
			_parent = parent;
			_set = new Set<Control>();
		}

		public virtual void Dispose()
		{
			Clear();
		}

		public void Add(Control item)
		{
			if (!Contains(item))
			{
				item.ParentWindow = null;
				_set.Add(item);
				item.ParentWindow = _parent;
			}
		}

		public void Clear()
		{
			Control[] array;

			array = new Control[Count];
			CopyTo(array, 0);
			foreach (Control item in array)
			{
				Remove(item);
			}
			_set.Clear();
		}

		public bool Contains(Control item)
		{
			return _set.Contains(item);
		}

		public bool Remove(Control item)
		{
			bool ret;

			ret = _set.Remove(item);
			if (ret && item.ParentWindow == _parent)
			{
				item.ParentWindow = null;
			}
			return ret;
		}

		public void CopyTo(Control[] array, int arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public IEnumerator<Control> GetEnumerator()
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

		private Set<Control> _set;
		private Window _parent;
    }

}

