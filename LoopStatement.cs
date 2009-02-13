
/*****************************************************************************
 *                                                                           *
 *  LoopStatement.cs                                                         *
 *  12 April 2007                                                            *
 *  Date Generated: 9 February 2009                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "loop statement container".                    *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public abstract partial class LoopStatement : StatementContainerStatement
	{
		public LoopStatement()
		{
		}

		public override void Dispose()
		{

            base.Dispose();
		}

	}
}


