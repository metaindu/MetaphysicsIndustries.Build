
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt32OverflowUnisgnedIlStatement.cs                              *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "convert u int32 overflow unisgned il          *
 *    convert over flow unisgned il".                                        *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ConvertUInt32OverflowUnisgnedIlStatement : ConvertOverFlowUnisgnedIlStatement
	{
		public ConvertUInt32OverflowUnisgnedIlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0x88;
			}
		}

	}
}


