
/*****************************************************************************
 *                                                                           *
 *  MultiplicationAssignmentExpression.cs                                    *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "multiplication assignment expression binary   *
 *    operation expression".                                                 *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class MultiplicationAssignmentExpression : BinaryOperationExpression
	{
		public MultiplicationAssignmentExpression()
		{
		}

		public MultiplicationAssignmentExpression(Expression initialLeftOperand, Expression initialRightOperand) : base(initialLeftOperand, initialRightOperand)
		{
		}

		public override void Dispose()
		{
		}

		public override string Symbol
		{
			get
			{
				return "*=";
			}
		}

	}
}


