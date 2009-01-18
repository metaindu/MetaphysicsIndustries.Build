
/*****************************************************************************
 *                                                                           *
 *  ForeachStatement.cs                                                      *
 *  12 April 2007                                                            *
 *  Date Generated: 10 January 2009                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "foreach loop".                                *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public partial class ForeachStatement : LoopStatement, IExpressionContainer
	{
		public ForeachStatement()
		{
		}

		public ForeachStatement(LocalVar initialVariable, Expression initialCollection)
		{

			Variable = initialVariable;
			Collection = initialCollection;
		}

		public override void Dispose()
		{

            base.Dispose();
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

		public virtual event EventHandler VariableChanging;
		public virtual event EventHandler VariableChanged;
		public virtual event EventHandler CollectionChanging;
		public virtual event EventHandler CollectionChanged;

		protected static void CloneForeachStatement(ForeachStatement dest, ForeachStatement source)
		{
			dest.Variable = source.Variable;
			if (source.Collection != null){;
			dest.Collection = (Expression)source.Collection.Clone();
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
		private LocalVar _variable;
		private Expression _collection;

	}
}


