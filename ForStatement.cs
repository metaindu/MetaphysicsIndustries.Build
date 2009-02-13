
/*****************************************************************************
 *                                                                           *
 *  ForStatement.cs                                                          *
 *  12 April 2007                                                            *
 *  Date Generated: 9 February 2009                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "for loop".                                    *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public partial class ForStatement : LoopStatement, IExpressionContainer
	{
		public ForStatement()
		{
		}

		public ForStatement(Expression initialInitialization, Expression initialCondition, Expression initialIteration)
		{

			Initialization = initialInitialization;
			Condition = initialCondition;
			Iteration = initialIteration;
		}

		public override void Dispose()
		{

            base.Dispose();
		}

		public override ProjectElement Clone()
		{
			ForStatement dest = (ForStatement)base.Clone();
			CloneForStatement(dest, this);
			return dest;
		}

		public virtual Expression Initialization
		{
			get
			{
				return _initialization;
			}

			set
			{
				if (_initialization != value)
				{
					OnInitializationChanging(new EventArgs());

					if (Initialization != null) { Initialization.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_initialization = value;

					OnInitializationChanged(new EventArgs());
				}
			}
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
		public virtual Expression Iteration
		{
			get
			{
				return _iteration;
			}

			set
			{
				if (_iteration != value)
				{
					OnIterationChanging(new EventArgs());

					if (Iteration != null) { Iteration.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_iteration = value;

					OnIterationChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler InitializationChanging;
		public virtual event EventHandler InitializationChanged;
		public virtual event EventHandler ConditionChanging;
		public virtual event EventHandler ConditionChanged;
		public virtual event EventHandler IterationChanging;
		public virtual event EventHandler IterationChanged;

		protected static void CloneForStatement(ForStatement dest, ForStatement source)
		{
			if (source.Initialization != null){;
			dest.Initialization = (Expression)source.Initialization.Clone();
			};
			if (source.Condition != null){;
			dest.Condition = (Expression)source.Condition.Clone();
			};
			if (source.Iteration != null){;
			dest.Iteration = (Expression)source.Iteration.Clone();
			};
		}

		protected virtual void OnInitializationChanging(EventArgs e)
		{
			if (InitializationChanging != null)
			{
				InitializationChanging(this, e);
			}
		}
		protected virtual void OnInitializationChanged(EventArgs e)
		{
			if (InitializationChanged != null)
			{
				InitializationChanged(this, e);
			}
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
		protected virtual void OnIterationChanging(EventArgs e)
		{
			if (IterationChanging != null)
			{
				IterationChanging(this, e);
			}
		}
		protected virtual void OnIterationChanged(EventArgs e)
		{
			if (IterationChanged != null)
			{
				IterationChanged(this, e);
			}
		}
		private Expression _initialization;
		private Expression _condition;
		private Expression _iteration;

	}
}


