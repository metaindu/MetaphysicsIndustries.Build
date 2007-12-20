
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt16OverflowIlStatement.cs                                      *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "convert u int16 overflow il convert           *
 *    overflow il".                                                          *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ConvertUInt16OverflowIlStatement : ConvertOverflowIlStatement
	{
		public ConvertUInt16OverflowIlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0xB6;
			}
		}

	}
}


