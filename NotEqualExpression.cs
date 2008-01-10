
/*****************************************************************************
 *                                                                           *
 *  NotEqualExpression.cs                                                    *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "not equal expression binary operation         *
 *    expression".                                                           *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class NotEqualExpression : BinaryOperationExpression
	{
		public NotEqualExpression()
		{
		}

		public NotEqualExpression(Expression initialLeftOperand, Expression initialRightOperand) : base(initialLeftOperand, initialRightOperand)
		{
		}

		public override void Dispose()
		{
		}

		public override string Symbol
		{
			get
			{
				return "!=";
			}
		}

	}
}


