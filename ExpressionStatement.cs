
/*****************************************************************************
 *                                                                           *
 *  ExpressionStatement.cs                                                   *
 *  12 April 2007                                                            *
 *  Date Generated: 15 September 2007                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "expression".                                 *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{

	public class ExpressionStatement : Statement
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

					_expression = value;

					OnExpressionChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ExpressionChanging;
		public virtual event EventHandler ExpressionChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(this.Expression).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Expression = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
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


