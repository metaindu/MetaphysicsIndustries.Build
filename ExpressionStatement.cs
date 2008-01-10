
/*****************************************************************************
 *                                                                           *
 *  ExpressionStatement.cs                                                   *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "expression".                                 *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ExpressionStatement : Statement, IExpressionContainer
	{
		public ExpressionStatement()
		{
		}

		public ExpressionStatement(Expression initialExpression)
		{
			_expression = initialExpression;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			ExpressionStatement dest = (ExpressionStatement)base.Clone();
			CloneExpressionStatement(dest, this);
			return dest;
		}

		public virtual Expression Expression
		{
			get
			{
				return _expression;
			}

			set
			{
				if (_expression != value)
				{
					OnExpressionChanging(new EventArgs());

					if (Expression != null) { Expression.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_expression = value;

					OnExpressionChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ExpressionChanging;
		public virtual event EventHandler ExpressionChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Expression).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Expression = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneExpressionStatement(ExpressionStatement dest, ExpressionStatement source)
		{
			if (source.Expression != null){;
			dest.Expression = (Expression)source.Expression.Clone();
			};
		}

		protected virtual void OnExpressionChanging(EventArgs e)
		{
			if (ExpressionChanging != null)
			{
				ExpressionChanging(this, e);
			}
		}
		protected virtual void OnExpressionChanged(EventArgs e)
		{
			if (ExpressionChanged != null)
			{
				ExpressionChanged(this, e);
			}
		}
		private Expression _expression;

	}
}


