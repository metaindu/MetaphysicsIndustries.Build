
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectUInt8IlStatement.cs                                          *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load indirect u int8 il load indirect il".    *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class LoadIndirectUInt8IlStatement : LoadIndirectIlStatement
	{
		public LoadIndirectUInt8IlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0x47;
			}
		}

	}
}


