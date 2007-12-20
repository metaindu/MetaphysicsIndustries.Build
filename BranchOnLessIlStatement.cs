
/*****************************************************************************
 *                                                                           *
 *  BranchOnLessIlStatement.cs                                               *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "branch on less il branch il".                 *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class BranchOnLessIlStatement : BranchIlStatement
	{
		public BranchOnLessIlStatement()
		{
		}

		public BranchOnLessIlStatement(IlStatement initialTarget) : base(initialTarget)
		{
		}


		public override byte ShortIlByte
		{
			get
			{
				return 0x32;
			}
		}
		public override byte LongIlByte
		{
			get
			{
				return 0x3F;
			}
		}

	}
}


