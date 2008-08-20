
/*****************************************************************************
 *                                                                           *
 *  ShiftLeftIlStatement.cs                                                  *
 *  12 April 2007                                                            *
 *  Date Generated: 7 June 2008                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "shift left il il".                            *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class ShiftLeftIlStatement : IlStatement
	{
		public ShiftLeftIlStatement()
		{
		}


		public override byte IlByte
		{
			get
			{
				return 0x62;
			}
		}

	}
}


