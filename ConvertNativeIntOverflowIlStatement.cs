
/*****************************************************************************
 *                                                                           *
 *  ConvertNativeIntOverflowIlStatement.cs                                   *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "convert native int overflow il convert il".   *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class ConvertNativeIntOverflowIlStatement : ConvertIlStatement
	{
		public ConvertNativeIntOverflowIlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0xD4;
			}
		}

	}
}


