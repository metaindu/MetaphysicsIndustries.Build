
/*****************************************************************************
 *                                                                           *
 *  IfStatement.cs                                                           *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "if statement container".                     *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public partial class IfStatement : StatementContainerStatement, IExpressionContainer
	{
		public IfStatement()
		{
			_else = new ElseBlock(this);
		}

		public IfStatement(Expression initialCondition)
		{
			_else = new ElseBlock(this);

			Condition = initialCondition;
		}

		public override void Dispose()
		{

            base.Dispose();
		}

		public override ProjectElement Clone()
		{
			IfStatement dest = (IfStatement)base.Clone();
			CloneIfStatement(dest, this);
			return dest;
		}

		public virtual Expression Condition
		{
			get
			{
				return _condition;
			}

			set
			{
				if (_condition != value)
				{
					OnConditionChanging(new EventArgs());

					if (Condition != null) { Condition.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_condition = value;

					OnConditionChanged(new EventArgs());
				}
			}
		}
		public virtual ElseBlock Else
		{
			get
			{
				return _else;
			}
		}

		public virtual event EventHandler ConditionChanging;
		public virtual event EventHandler ConditionChanged;

		protected static void CloneIfStatement(IfStatement dest, IfStatement source)
		{
			if (source.Condition != null){;
			dest.Condition = (Expression)source.Condition.Clone();
			};
		}

		protected virtual void OnConditionChanging(EventArgs e)
		{
			if (ConditionChanging != null)
			{
				ConditionChanging(this, e);
			}
		}
		protected virtual void OnConditionChanged(EventArgs e)
		{
			if (ConditionChanged != null)
			{
				ConditionChanged(this, e);
			}
		}
		private Expression _condition;
		private ElseBlock _else;

	}
}


