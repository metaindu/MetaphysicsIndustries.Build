

/*****************************************************************************
 *                                                                           *
 *  Employee.cs                                                              *
 *  27 January 2008                                                          *
 *  Project:                                                                 *
 *  Written by:                                                              *
 *  Copyright © 2008                                                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class Employee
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
						_parentTeam.Employees.Remove(this);
					}
					_parentTeam = value;
					if (_parentTeam != null)
					{
						_parentTeam.Employees.Add(this);
					}
				}
			}
		}

		private Team _parentTeam;
    }


