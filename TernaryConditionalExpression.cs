
/*****************************************************************************
 *                                                                           *
 *  TernaryConditionalExpression.cs                                          *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "ternary conditional expression expression".   *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class TernaryConditionalExpression : Expression, IExpressionContainer
	{
		public TernaryConditionalExpression()
		{
		}

		public TernaryConditionalExpression(Expression initialConditional, Expression initialTrueExpression, Expression initialFalseExpression)
		{
			_conditional = initialConditional;
			_trueExpression = initialTrueExpression;
			_falseExpression = initialFalseExpression;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			TernaryConditionalExpression dest = (TernaryConditionalExpression)base.Clone();
			CloneTernaryConditionalExpression(dest, this);
			return dest;
		}

		public virtual Expression Conditional
		{
			get
			{
				return _conditional;
			}

			set
			{
				if (_conditional != value)
				{
					OnConditionalChanging(new EventArgs());

					if (Conditional != null) { Conditional.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_conditional = value;

					OnConditionalChanged(new EventArgs());
				}
			}
		}
		public virtual Expression TrueExpression
		{
			get
			{
				return _trueExpression;
			}

			set
			{
				if (_trueExpression != value)
				{
					OnTrueExpressionChanging(new EventArgs());

					if (TrueExpression != null) { TrueExpression.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_trueExpression = value;

					OnTrueExpressionChanged(new EventArgs());
				}
			}
		}
		public virtual Expression FalseExpression
		{
			get
			{
				return _falseExpression;
			}

			set
			{
				if (_falseExpression != value)
				{
					OnFalseExpressionChanging(new EventArgs());

					if (FalseExpression != null) { FalseExpression.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_falseExpression = value;

					OnFalseExpressionChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ConditionalChanging;
		public virtual event EventHandler ConditionalChanged;
		public virtual event EventHandler TrueExpressionChanging;
		public virtual event EventHandler TrueExpressionChanged;
		public virtual event EventHandler FalseExpressionChanging;
		public virtual event EventHandler FalseExpressionChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Conditional).ToString());
			ser.WriteLine(ser.GetIdFromObject(TrueExpression).ToString());
			ser.WriteLine(ser.GetIdFromObject(FalseExpression).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Conditional = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			TrueExpression = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			FalseExpression = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneTernaryConditionalExpression(TernaryConditionalExpression dest, TernaryConditionalExpression source)
		{
			if (source.Conditional != null){;
			dest.Conditional = (Expression)source.Conditional.Clone();
			};
			if (source.TrueExpression != null){;
			dest.TrueExpression = (Expression)source.TrueExpression.Clone();
			};
			if (source.FalseExpression != null){;
			dest.FalseExpression = (Expression)source.FalseExpression.Clone();
			};
		}

		protected virtual void OnConditionalChanging(EventArgs e)
		{
			if (ConditionalChanging != null)
			{
				ConditionalChanging(this, e);
			}
		}
		protected virtual void OnConditionalChanged(EventArgs e)
		{
			if (ConditionalChanged != null)
			{
				ConditionalChanged(this, e);
			}
		}
		protected virtual void OnTrueExpressionChanging(EventArgs e)
		{
			if (TrueExpressionChanging != null)
			{
				TrueExpressionChanging(this, e);
			}
		}
		protected virtual void OnTrueExpressionChanged(EventArgs e)
		{
			if (TrueExpressionChanged != null)
			{
				TrueExpressionChanged(this, e);
			}
		}
		protected virtual void OnFalseExpressionChanging(EventArgs e)
		{
			if (FalseExpressionChanging != null)
			{
				FalseExpressionChanging(this, e);
			}
		}
		protected virtual void OnFalseExpressionChanged(EventArgs e)
		{
			if (FalseExpressionChanged != null)
			{
				FalseExpressionChanged(this, e);
			}
		}
		private Expression _conditional;
		private Expression _trueExpression;
		private Expression _falseExpression;

	}
}


