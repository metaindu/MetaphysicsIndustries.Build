
/*****************************************************************************
 *                                                                           *
 *  WhileStatement.cs                                                        *
 *  12 April 2007                                                            *
 *  Date Generated: 7 June 2008                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "while loop".                                  *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public partial class WhileStatement : LoopStatement, IExpressionContainer
	{
		public WhileStatement()
		{
		}

		public WhileStatement(Expression initialCondition)
		{

			Condition = initialCondition;
		}

		public override void Dispose()
		{

            base.Dispose();
		}

		public override ProjectElement Clone()
		{
			WhileStatement dest = (WhileStatement)base.Clone();
			CloneWhileStatement(dest, this);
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

		public virtual event EventHandler ConditionChanging;
		public virtual event EventHandler ConditionChanged;

		protected static void CloneWhileStatement(WhileStatement dest, WhileStatement source)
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

	}
}


