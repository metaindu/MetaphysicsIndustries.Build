

/*****************************************************************************
 *                                                                           *
 *  TeamMember.cs                                                            *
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
	class TeamMember
    {
		public virtual System.Void Dispose()
		{
			ParentTeam = null;
		}

		public Team ParentTeam
		{
			get
			{
				return _parentTeam;
			}
			set
			{
				if (_parentTeam != value)
				{
					if (_parentTeam != null)
					{
						_parentTeam.TeamMembers.Remove(this);
					}
					_parentTeam = value;
					if (_parentTeam != null)
					{
						_parentTeam.TeamMembers.Add(this);
					}
				}
			}
		}

		public System.String Name
		{
			get
			{
				return _name;
			}
			set
			{
			}
		}

		public Team _parentTeam;

		private System.String _name;
    }

}

