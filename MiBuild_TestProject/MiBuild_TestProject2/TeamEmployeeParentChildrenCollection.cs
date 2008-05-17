

/*****************************************************************************
 *                                                                           *
 *  TeamEmployeeParentChildrenCollection.cs                                  *
 *  27 January 2008                                                          *
 *  Project:                                                                 *
 *  Written by:                                                              *
 *  Copyright © 2008                                                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class TeamEmployeeParentChildrenCollection : ICollection<Employee>, System.IDisposable
    {
		public TeamEmployeeParentChildrenCollection(Team parent)
		{
			_parent = parent;
			_set = new Set<Employee>();
		}

		public virtual System.Void Dispose()
		{
			Clear();
		}

		public System.Void Add(Employee item)
		{
			if (!Contains(item))
			{
				item.ParentTeam = null;
				_set.Add(item);
				item.ParentTeam = _parent;
			}
		}

		public System.Void Clear()
		{
			Employee[] array;

			array = new Employee[Count];
			CopyTo(array, 0);
			foreach (Employee item in array)
			{
				Remove(item);
			}
			_set.Clear();
		}

		public System.Boolean Contains(Employee item)
		{
			return _set.Contains(item);
		}

		public System.Boolean Remove(Employee item)
		{
			System.Boolean ret;

			ret = _set.Remove(item);
			if (ret && item.ParentTeam == _parent)
			{
				item.ParentTeam = null;
			}
			return ret;
		}

		public System.Void CopyTo(Employee[] array, System.Int32 arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public IEnumerator<Employee> GetEnumerator()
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

		private Set<Employee> _set;
		private Team _parent;
    }


