
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectUInt16IlStatement.cs                                         *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load indirect u int16 il load indirect il".   *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class LoadIndirectUInt16IlStatement : LoadIndirectIlStatement
	{
		public LoadIndirectUInt16IlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0x49;
			}
		}

	}
}


