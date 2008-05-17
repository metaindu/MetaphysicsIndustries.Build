

/*****************************************************************************
 *                                                                           *
 *  Team.cs                                                                  *
 *  27 January 2008                                                          *
 *  Project:                                                                 *
 *  Written by:                                                              *
 *  Copyright © 2008                                                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class Team
    {
		public Team()
		{
			_employees = new TeamEmployeeParentChildrenCollection(this);
		}

		public System.Void DoSomething()
		{
		}

		public virtual System.Void Dispose()
		{
			Employees.Clear();
			Employees.Dispose();
		}

		public System.String Name
		{
			get
			{
				return _name;
			}
		}

		public TeamEmployeeParentChildrenCollection Employees
		{
			get
			{
				return _employees;
			}
		}

		private System.String _name;
		private TeamEmployeeParentChildrenCollection _employees;
    }


