
/*****************************************************************************
 *                                                                           *
 *  DecrementExpression.cs                                                   *
 *  12 April 2007                                                            *
 *  Date Generated: 9 February 2009                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "decrement expression unary operation          *
 *    expression".                                                           *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class DecrementExpression : UnaryOperationExpression
	{
		public DecrementExpression()
		{
		}

		public DecrementExpression(Expression initialOperand) : base(initialOperand)
		{

		}

		public override void Dispose()
		{

            base.Dispose();
		}

		public override string Symbol
		{
			get
			{
				return "--";
			}
		}
		public override bool IsPrefix
		{
			get
			{
				return false;
			}
		}

	}
}


