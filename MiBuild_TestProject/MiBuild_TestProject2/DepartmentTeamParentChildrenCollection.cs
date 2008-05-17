

/*****************************************************************************
 *                                                                           *
 *  DepartmentTeamParentChildrenCollection.cs                                *
 *  11 January 2008                                                          *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class DepartmentTeamParentChildrenCollection : ICollection<Team>, System.IDisposable
    {
		public DepartmentTeamParentChildrenCollection(Department parent)
		{
			_parent = parent;
			_set = new Set<Team>();
		}

		public virtual System.Void Dispose()
		{
			Clear();
		}

		public System.Void Add(Team item)
		{
			if (!Contains(item))
			{
				item.ParentDepartment = null;
				_set.Add(item);
				item.ParentDepartment = _parent;
			}
		}

		public System.Void Clear()
		{
			Team[] array;

			array = new Team[Count];
			CopyTo(array, 0);
			foreach (Team item in array)
			{
				Remove(item);
			}
			_set.Clear();
		}

		public System.Boolean Contains(Team item)
		{
			return _set.Contains(item);
		}

		public System.Boolean Remove(Team item)
		{
			System.Boolean ret;

			ret = _set.Remove(item);
			if (ret && item.ParentDepartment == _parent)
			{
				item.ParentDepartment = null;
			}
			return ret;
		}

		public System.Void CopyTo(Team[] array, System.Int32 arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public IEnumerator<Team> GetEnumerator()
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

		private Set<Team> _set;
		private Department _parent;
    }


