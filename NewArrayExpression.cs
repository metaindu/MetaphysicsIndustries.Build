
/*****************************************************************************
 *                                                                           *
 *  NewArrayExpression.cs                                                    *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "new array expression expression".             *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class NewArrayExpression : Expression, IExpressionContainer
	{
		public NewArrayExpression()
		{
		}

		public NewArrayExpression(Type initialElementType, Expression initialLength)
		{

			ElementType = initialElementType;
			Length = initialLength;
		}

		public override void Dispose()
		{

            base.Dispose();
		}

		public override ProjectElement Clone()
		{
			NewArrayExpression dest = (NewArrayExpression)base.Clone();
			CloneNewArrayExpression(dest, this);
			return dest;
		}

		public virtual Type ElementType
		{
			get
			{
				return _elementType;
			}

			set
			{
				if (_elementType != value)
				{
					_elementType = value;
				}
			}
		}
		public virtual Expression Length
		{
			get
			{
				return _length;
			}

			set
			{
				if (_length != value)
				{
					if (Length != null) { Length.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_length = value;
				}
			}
		}

		protected static void CloneNewArrayExpression(NewArrayExpression dest, NewArrayExpression source)
		{
			dest.ElementType = source.ElementType;
			if (source.Length != null){;
			dest.Length = (Expression)source.Length.Clone();
			};
		}

		private Type _elementType;
		private Expression _length;

	}
}


