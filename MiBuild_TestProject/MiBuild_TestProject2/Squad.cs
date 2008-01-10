

/*****************************************************************************
 *                                                                           *
 *  Squad.cs                                                                 *
 *  7 January 2008                                                           *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

	class Squad
    {
		public Squad()
		{
			_soldiers = new SquadSoldierParentChildrenCollection(this);
		}

		public virtual System.Void Dispose()
		{
			Soldiers.Clear();
			Soldiers.Dispose();
		}

		public SquadSoldierParentChildrenCollection Soldiers
		{
			get
			{
				return _soldiers;
			}
		}

		public SquadSoldierParentChildrenCollection _soldiers;
    }


