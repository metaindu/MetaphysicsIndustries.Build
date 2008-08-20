
/*****************************************************************************
 *                                                                           *
 *  ConvertInt64OverflowUnisgnedIlStatement.cs                               *
 *  12 April 2007                                                            *
 *  Date Generated: 7 June 2008                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "convert int64 overflow unisgned il convert    *
 *    over flow unisgned il".                                                *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class ConvertInt64OverflowUnisgnedIlStatement : ConvertOverFlowUnisgnedIlStatement
	{
		public ConvertInt64OverflowUnisgnedIlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0x85;
			}
		}

	}
}


