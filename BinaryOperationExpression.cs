
/*****************************************************************************
 *                                                                           *
 *  BinaryOperationExpression.cs                                             *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "binary operation expression expression".      *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public abstract class BinaryOperationExpression : Expression, IExpressionContainer
	{
		public BinaryOperationExpression()
		{
		}

		public BinaryOperationExpression(Expression initialLeftOperand, Expression initialRightOperand)
		{
			_leftOperand = initialLeftOperand;
			_rightOperand = initialRightOperand;
		}

		public override void Dispose()
		{
		}

		public virtual Expression LeftOperand
		{
			get
			{
				return _leftOperand;
			}

			set
			{
				if (_leftOperand != value)
				{
					OnLeftOperandChanging(new EventArgs());

					if (LeftOperand != null) { LeftOperand.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_leftOperand = value;

					OnLeftOperandChanged(new EventArgs());
				}
			}
		}
		public virtual Expression RightOperand
		{
			get
			{
				return _rightOperand;
			}

			set
			{
				if (_rightOperand != value)
				{
					OnRightOperandChanging(new EventArgs());

					if (RightOperand != null) { RightOperand.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_rightOperand = value;

					OnRightOperandChanged(new EventArgs());
				}
			}
		}
		public abstract string Symbol
		{
			get;
		}

		public virtual event EventHandler LeftOperandChanging;
		public virtual event EventHandler LeftOperandChanged;
		public virtual event EventHandler RightOperandChanging;
		public virtual event EventHandler RightOperandChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(this.LeftOperand).ToString());
			ser.WriteLine(ser.GetIdFromObject(this.RightOperand).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			LeftOperand = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			RightOperand = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected virtual void OnLeftOperandChanging(EventArgs e)
		{
			if (LeftOperandChanging != null)
			{
				LeftOperandChanging(this, e);
			}
		}
		protected virtual void OnLeftOperandChanged(EventArgs e)
		{
			if (LeftOperandChanged != null)
			{
				LeftOperandChanged(this, e);
			}
		}
		protected virtual void OnRightOperandChanging(EventArgs e)
		{
			if (RightOperandChanging != null)
			{
				RightOperandChanging(this, e);
			}
		}
		protected virtual void OnRightOperandChanged(EventArgs e)
		{
			if (RightOperandChanged != null)
			{
				RightOperandChanged(this, e);
			}
		}
		private Expression _leftOperand;
		private Expression _rightOperand;

	}
}


