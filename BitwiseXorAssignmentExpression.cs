
/*****************************************************************************
 *                                                                           *
 *  BitwiseXorAssignmentExpression.cs                                        *
 *  12 April 2007                                                            *
 *  Date Generated: 9 February 2009                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "bitwise xor assignment expression binary      *
 *    operation expression".                                                 *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class BitwiseXorAssignmentExpression : BinaryOperationExpression
	{
		public BitwiseXorAssignmentExpression()
		{
		}

		public BitwiseXorAssignmentExpression(Expression initialLeftOperand, Expression initialRightOperand) : base(initialLeftOperand, initialRightOperand)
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
				return "^=";
			}
		}

	}
}


