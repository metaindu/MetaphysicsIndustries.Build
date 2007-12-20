
/*****************************************************************************
 *                                                                           *
 *  CompareLessUnsignedIlStatement.cs                                        *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "compare less unsigned il il".                 *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class CompareLessUnsignedIlStatement : IlStatement
	{
		public CompareLessUnsignedIlStatement()
		{
		}


		public override bool IsExtended
		{
			get
			{
				return true;
			}
		}
		public override byte IlByte
		{
			get
			{
				return 0x05;
			}
		}

	}
}


