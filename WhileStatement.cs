
/*****************************************************************************
 *                                                                           *
 *  WhileStatement.cs                                                        *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "while".                                       *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class WhileStatement : Statement, IExpressionContainer, IStatementContainerBase
	{
		public WhileStatement()
		{
		}

		public WhileStatement(Expression initialCondition, Statement initialBlock)
		{
			_condition = initialCondition;
			_block = initialBlock;
		}

		public override void Dispose()
		{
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

		public virtual event EventHandler ConditionChanging;
		public virtual event EventHandler ConditionChanged;
		public virtual event EventHandler BlockChanging;
		public virtual event EventHandler BlockChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Condition).ToString());
			ser.WriteLine(ser.GetIdFromObject(Block).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Condition = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			Block = (Statement)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneWhileStatement(WhileStatement dest, WhileStatement source)
		{
			if (source.Condition != null){;
			dest.Condition = (Expression)source.Condition.Clone();
			};
			if (source.Block != null){;
			dest.Block = (Statement)source.Block.Clone();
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
		private Expression _condition;
		private Statement _block;

	}
}


