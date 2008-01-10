
/*****************************************************************************
 *                                                                           *
 *  ForeachStatement.cs                                                      *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "foreach".                                     *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ForeachStatement : Statement, IExpressionContainer, IStatementContainerBase
	{
		public ForeachStatement()
		{
		}

		public ForeachStatement(LocalVar initialVariable, Expression initialCollection, Statement initialBlock)
		{
			_variable = initialVariable;
			_collection = initialCollection;
			_block = initialBlock;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			ForeachStatement dest = (ForeachStatement)base.Clone();
			CloneForeachStatement(dest, this);
			return dest;
		}

		public virtual LocalVar Variable
		{
			get
			{
				return _variable;
			}

			set
			{
				if (_variable != value)
				{
					OnVariableChanging(new EventArgs());

					_variable = value;

					OnVariableChanged(new EventArgs());
				}
			}
		}
		public virtual Expression Collection
		{
			get
			{
				return _collection;
			}

			set
			{
				if (_collection != value)
				{
					OnCollectionChanging(new EventArgs());

					if (Collection != null) { Collection.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_collection = value;

					OnCollectionChanged(new EventArgs());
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

		public virtual event EventHandler VariableChanging;
		public virtual event EventHandler VariableChanged;
		public virtual event EventHandler CollectionChanging;
		public virtual event EventHandler CollectionChanged;
		public virtual event EventHandler BlockChanging;
		public virtual event EventHandler BlockChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Variable).ToString());
			ser.WriteLine(ser.GetIdFromObject(Collection).ToString());
			ser.WriteLine(ser.GetIdFromObject(Block).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Variable = (LocalVar)des.GetObjectFromId(int.Parse(lines.GetNext()));
			Collection = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			Block = (Statement)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneForeachStatement(ForeachStatement dest, ForeachStatement source)
		{
			dest.Variable = source.Variable;
			if (source.Collection != null){;
			dest.Collection = (Expression)source.Collection.Clone();
			};
			if (source.Block != null){;
			dest.Block = (Statement)source.Block.Clone();
			};
		}

		protected virtual void OnVariableChanging(EventArgs e)
		{
			if (VariableChanging != null)
			{
				VariableChanging(this, e);
			}
		}
		protected virtual void OnVariableChanged(EventArgs e)
		{
			if (VariableChanged != null)
			{
				VariableChanged(this, e);
			}
		}
		protected virtual void OnCollectionChanging(EventArgs e)
		{
			if (CollectionChanging != null)
			{
				CollectionChanging(this, e);
			}
		}
		protected virtual void OnCollectionChanged(EventArgs e)
		{
			if (CollectionChanged != null)
			{
				CollectionChanged(this, e);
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
		private LocalVar _variable;
		private Expression _collection;
		private Statement _block;

	}
}


