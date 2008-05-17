
/*****************************************************************************
 *                                                                           *
 *  StoreElementNativeIntIlStatement.cs                                      *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "store element native int il il".              *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class StoreElementNativeIntIlStatement : IlStatement
	{
		public StoreElementNativeIntIlStatement()
		{
		}


		public override byte IlByte
		{
			get
			{
				return 0x9B;
			}
		}

	}
}


