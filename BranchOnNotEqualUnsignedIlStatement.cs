
/*****************************************************************************
 *                                                                           *
 *  BranchOnNotEqualUnsignedIlStatement.cs                                   *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "branch on not equal unsigned il branch il".   *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class BranchOnNotEqualUnsignedIlStatement : BranchIlStatement
	{
		public BranchOnNotEqualUnsignedIlStatement()
		{
		}

		public BranchOnNotEqualUnsignedIlStatement(IlStatement initialTarget) : base(initialTarget)
		{
		}


		public override byte ShortIlByte
		{
			get
			{
				return 0x33;
			}
		}
		public override byte LongIlByte
		{
			get
			{
				return 0x40;
			}
		}

	}
}


