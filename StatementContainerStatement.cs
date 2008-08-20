
/*****************************************************************************
 *                                                                           *
 *  StatementContainerStatement.cs                                           *
 *  12 April 2007                                                            *
 *  Date Generated: 7 June 2008                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "statement container".                         *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public abstract partial class StatementContainerStatement : Statement, IStatementContainer
	{
		public StatementContainerStatement()
		{
			_statements = new IStatementContainerStatementOrderedChildrenCollection(this);
		}

		public override void Dispose()
		{
			_statements.Clear();
			_statements.Dispose();

            base.Dispose();
		}

		public virtual IStatementContainerStatementOrderedChildrenCollection Statements
		{
			get
			{
				return _statements;
			}
		}

		private IStatementContainerStatementOrderedChildrenCollection _statements;

	}
}


