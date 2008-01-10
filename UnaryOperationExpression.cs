
/*****************************************************************************
 *                                                                           *
 *  UnaryOperationExpression.cs                                              *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "unary operation expression expression".      *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public abstract class UnaryOperationExpression : Expression, IExpressionContainer
	{
		public UnaryOperationExpression()
		{
		}

		public UnaryOperationExpression(Expression initialOperand)
		{
			_operand = initialOperand;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			UnaryOperationExpression dest = (UnaryOperationExpression)base.Clone();
			CloneUnaryOperationExpression(dest, this);
			return dest;
		}

		public virtual Expression Operand
		{
			get
			{
				return _operand;
			}

			set
			{
				if (_operand != value)
				{
					OnOperandChanging(new EventArgs());

					if (Operand != null) { Operand.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_operand = value;

					OnOperandChanged(new EventArgs());
				}
			}
		}
		public abstract bool IsPrefix
		{
			get;
		}
		public abstract string Symbol
		{
			get;
		}

		public virtual event EventHandler OperandChanging;
		public virtual event EventHandler OperandChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Operand).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Operand = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneUnaryOperationExpression(UnaryOperationExpression dest, UnaryOperationExpression source)
		{
			if (source.Operand != null){;
			dest.Operand = (Expression)source.Operand.Clone();
			};
		}

		protected virtual void OnOperandChanging(EventArgs e)
		{
			if (OperandChanging != null)
			{
				OperandChanging(this, e);
			}
		}
		protected virtual void OnOperandChanged(EventArgs e)
		{
			if (OperandChanged != null)
			{
				OperandChanged(this, e);
			}
		}
		private Expression _operand;

	}
}


