
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt64OverflowIlStatement.cs                                      *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "convert u int64 overflow il convert           *
 *    overflow il".                                                          *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ConvertUInt64OverflowIlStatement : ConvertOverflowIlStatement
	{
		public ConvertUInt64OverflowIlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0xBA;
			}
		}

	}
}


