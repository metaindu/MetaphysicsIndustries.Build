
/*****************************************************************************
 *                                                                           *
 *  ForStatement.cs                                                          *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "for".                                         *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ForStatement : Statement, IExpressionContainer, IStatementContainerBase
	{
		public ForStatement()
		{
		}

		public ForStatement(Expression initialInitialization, Expression initialCondition, Expression initialIteration, Statement initialBlock)
		{
			_initialization = initialInitialization;
			_condition = initialCondition;
			_iteration = initialIteration;
			_block = initialBlock;
		}

		public override void Dispose()
		{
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
		public virtual Statement Block
		{
			get
			{
				return _block;
			}

			set
			{
				if (_block != value)
				{
					OnBlockChanging(new EventArgs());

					if (Block != null) { Block.ParentStatementContainerBase = null;
					} if (value != null) { value.ParentStatementContainerBase = this;
					};
					_block = value;

					OnBlockChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler InitializationChanging;
		public virtual event EventHandler InitializationChanged;
		public virtual event EventHandler ConditionChanging;
		public virtual event EventHandler ConditionChanged;
		public virtual event EventHandler IterationChanging;
		public virtual event EventHandler IterationChanged;
		public virtual event EventHandler BlockChanging;
		public virtual event EventHandler BlockChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Initialization).ToString());
			ser.WriteLine(ser.GetIdFromObject(Condition).ToString());
			ser.WriteLine(ser.GetIdFromObject(Iteration).ToString());
			ser.WriteLine(ser.GetIdFromObject(Block).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Initialization = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			Condition = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			Iteration = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			Block = (Statement)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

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
			if (source.Block != null){;
			dest.Block = (Statement)source.Block.Clone();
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
		protected virtual void OnBlockChanging(EventArgs e)
		{
			if (BlockChanging != null)
			{
				BlockChanging(this, e);
			}
		}
		protected virtual void OnBlockChanged(EventArgs e)
		{
			if (BlockChanged != null)
			{
				BlockChanged(this, e);
			}
		}
		private Expression _initialization;
		private Expression _condition;
		private Expression _iteration;
		private Statement _block;

	}
}


