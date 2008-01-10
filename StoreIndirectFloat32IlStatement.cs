
/*****************************************************************************
 *                                                                           *
 *  StoreIndirectFloat32IlStatement.cs                                       *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "store indirect float32 il store indirect      *
 *    il".                                                                   *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class StoreIndirectFloat32IlStatement : StoreIndirectIlStatement
	{
		public StoreIndirectFloat32IlStatement()
		{
		}


		public override Byte IlByte
		{
			get
			{
				return 0x56;
			}
		}

	}
}


