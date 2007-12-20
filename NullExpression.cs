
/*****************************************************************************
 *                                                                           *
 *  NullExpression.cs                                                        *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "null expression expression".                  *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class NullExpression : Expression
	{
		public NullExpression()
		{
		}

		public override void Dispose()
		{
		}

		protected override void InternalSerialize(SerializationContext ser)
		{
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
		}

	}
}


