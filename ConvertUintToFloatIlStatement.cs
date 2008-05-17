
/*****************************************************************************
 *                                                                           *
 *  ConvertUIntToFloatIlStatement.cs                                         *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "convert u int to float il convert il".        *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class ConvertUIntToFloatIlStatement : ConvertIlStatement
	{
		public ConvertUIntToFloatIlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0x76;
			}
		}

	}
}


