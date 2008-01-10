
/*****************************************************************************
 *                                                                           *
 *  ConvertNativeUIntIlStatement.cs                                          *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "convert native u int il convert il".          *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ConvertNativeUIntIlStatement : ConvertIlStatement
	{
		public ConvertNativeUIntIlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0xE0;
			}
		}

	}
}


