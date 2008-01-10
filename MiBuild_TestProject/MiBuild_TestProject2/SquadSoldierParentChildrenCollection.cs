

/*****************************************************************************
 *                                                                           *
 *  SquadSoldierParentChildrenCollection.cs                                  *
 *  7 January 2008                                                           *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class SquadSoldierParentChildrenCollection : ICollection<Soldier>, System.IDisposable
    {
		public SquadSoldierParentChildrenCollection(Squad parent)
		{
			_parent = parent;
			_set = new Set<Soldier>();
		}

		public virtual System.Void Dispose()
		{
			Clear();
		}

		public System.Void Add(Soldier item)
		{
			if (!Contains(item))
			{
				item.ParentSquad = null;
				_set.Add(item);
				item.ParentSquad = _parent;
			}
		}

		public System.Void Clear()
		{
			Soldier[] array;

			array = new Soldier[Count];
			CopyTo(array, 0);
			foreach (Soldier item in array)
			{
				Remove(item);
			}
			_set.Clear();
		}

		public System.Boolean Contains(Soldier item)
		{
			return _set.Contains(item);
		}

		public System.Boolean Remove(Soldier item)
		{
			System.Boolean ret;

			ret = _set.Remove(item);
			if (ret && item.ParentSquad == _parent)
			{
				item.ParentSquad = null;
			}
			return ret;
		}

		public System.Void CopyTo(Soldier[] array, System.Int32 arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public IEnumerator<Soldier> GetEnumerator()
		{
			return _set.GetEnumerator();
		}

		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public System.Boolean IsReadOnly
		{
			get
			{
				return _set.IsReadOnly;
			}
		}

		public System.Int32 Count
		{
			get
			{
				return _set.Count;
			}
		}

		private Set<Soldier> _set;
		private Squad _parent;
    }


