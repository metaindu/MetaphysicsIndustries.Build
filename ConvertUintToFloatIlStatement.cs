
/*****************************************************************************
 *                                                                           *
 *  ConvertUIntToFloatIlStatement.cs                                         *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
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
using MetaphysicsIndustries.Serialization;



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


