

/*****************************************************************************
 *                                                                           *
 *  Soldier.cs                                                               *
 *  7 January 2008                                                           *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class Soldier
    {
		public virtual System.Void Dispose()
		{
			ParentSquad = null;
		}

		public Squad ParentSquad
		{
			get
			{
				return _parentSquad;
			}
			set
			{
				if (_parentSquad != value)
				{
					if (_parentSquad != null)
					{
						_parentSquad.Soldiers.Remove(this);
					}
					_parentSquad = value;
					if (_parentSquad != null)
					{
						_parentSquad.Soldiers.Add(this);
					}
				}
			}
		}

		public Squad _parentSquad;
    }


