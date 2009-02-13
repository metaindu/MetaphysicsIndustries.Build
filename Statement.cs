
/*****************************************************************************
 *                                                                           *
 *  Statement.cs                                                             *
 *  12 April 2007                                                            *
 *  Date Generated: 9 February 2009                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "project element".                             *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public abstract partial class Statement : ProjectElement, IDisposable
	{
		public Statement()
		{
		}


		public IStatementContainer ParentStatementContainer
		{
			get
			{
				return _parentStatementContainer;
			}

			set
			{
				if (_parentStatementContainer != value)
				{
					OnParentStatementContainerChanging(new EventArgs());

					_parentStatementContainer = value;

					OnParentStatementContainerChanged(new EventArgs());
				}
			}
		}

		public event EventHandler ParentStatementContainerChanging;
		public event EventHandler ParentStatementContainerChanged;

		protected void OnParentStatementContainerChanging(EventArgs e)
		{
			if (ParentStatementContainerChanging != null)
			{
				ParentStatementContainerChanging(this, e);
			}
		}
		protected void OnParentStatementContainerChanged(EventArgs e)
		{
			if (ParentStatementContainerChanged != null)
			{
				ParentStatementContainerChanged(this, e);
			}
		}
		private IStatementContainer _parentStatementContainer;

	}
}


