
/*****************************************************************************
 *                                                                           *
 *  ExpressionStatement.cs                                                   *
 *  12 April 2007                                                            *
 *  Date Generated: 10 January 2009                                          *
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



namespace MetaphysicsIndustries.Build
{
	public partial class ExpressionStatement : Statement, IExpressionContainer
	{
		public ExpressionStatement()
		{
		}

		public ExpressionStatement(Expression initialExpression)
		{

			Expression = initialExpression;
		}

		public override void Dispose()
		{

            base.Dispose();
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


