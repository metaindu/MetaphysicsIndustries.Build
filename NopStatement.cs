
/*****************************************************************************
 *                                                                           *
 *  NopStatement.cs                                                          *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "nop".                                         *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public partial class NopStatement : Statement
	{
		public NopStatement()
		{
		}

		public override void Dispose()
		{

            base.Dispose();
		}

	}
}


