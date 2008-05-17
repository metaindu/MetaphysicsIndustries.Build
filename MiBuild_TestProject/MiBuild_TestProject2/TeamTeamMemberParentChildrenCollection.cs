

/*****************************************************************************
 *                                                                           *
 *  TeamTeamMemberParentChildrenCollection.cs                                *
 *  11 January 2008                                                          *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace Test
{
	class TeamTeamMemberParentChildrenCollection : ICollection<TeamMember>, System.IDisposable
    {
		public TeamTeamMemberParentChildrenCollection(Team parent)
		{
			_parent = parent;
			_set = new Set<TeamMember>();
		}

		public virtual System.Void Dispose()
		{
			Clear();
		}

		public System.Void Add(TeamMember item)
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
			TeamMember[] array;

			array = new TeamMember[Count];
			CopyTo(array, 0);
			foreach (TeamMember item in array)
			{
				Remove(item);
			}
			_set.Clear();
		}

		public System.Boolean Contains(TeamMember item)
		{
			return _set.Contains(item);
		}

		public System.Boolean Remove(TeamMember item)
		{
			System.Boolean ret;

			ret = _set.Remove(item);
			if (ret && item.ParentTeam == _parent)
			{
				item.ParentTeam = null;
			}
			return ret;
		}

		public System.Void CopyTo(TeamMember[] array, System.Int32 arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public IEnumerator<TeamMember> GetEnumerator()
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

		private Set<TeamMember> _set;
		private Team _parent;
    }

}

