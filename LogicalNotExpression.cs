
/*****************************************************************************
 *                                                                           *
 *  LogicalNotExpression.cs                                                  *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "logical not expression unary operation        *
 *    expression".                                                           *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class LogicalNotExpression : UnaryOperationExpression
	{
		public LogicalNotExpression()
		{
		}

		public LogicalNotExpression(Expression initialOperand) : base(initialOperand)
		{
		}

		public override void Dispose()
		{
		}

		public override string Symbol
		{
			get
			{
				return "!";
			}
		}
		public override bool IsPrefix
		{
			get
			{
				return true;
			}
		}

	}
}


