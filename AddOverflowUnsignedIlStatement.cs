
/*****************************************************************************
 *                                                                           *
 *  AddOverflowUnsignedIlStatement.cs                                        *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "add overflow unsigned il il".                *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class AddOverflowUnsignedIlStatement : IlStatement
	{
		public AddOverflowUnsignedIlStatement()
		{
		}


		public override byte IlByte
		{
			get
			{
				return 0x58;
			}
		}

	}
}


