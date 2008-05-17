

/*****************************************************************************
 *                                                                           *
 *  Department.cs                                                            *
 *  11 January 2008                                                          *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class Department
    {
		public Department()
		{
			_teams = new DepartmentTeamParentChildrenCollection(this);
		}

		public virtual System.Void Dispose()
		{
			Teams.Clear();
			Teams.Dispose();
		}

		public DepartmentTeamParentChildrenCollection Teams
		{
			get
			{
				return _teams;
			}
		}

		public System.String Name
		{
			get
			{
				return Teams.Count.ToString();
			}
		}

		public DepartmentTeamParentChildrenCollection _teams;
		public System.String _name;
    }


