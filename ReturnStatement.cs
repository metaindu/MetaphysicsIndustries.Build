
/*****************************************************************************
 *                                                                           *
 *  ReturnStatement.cs                                                       *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "return".                                      *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public partial class ReturnStatement : Statement, IExpressionContainer
	{
		public ReturnStatement()
		{
		}

		public ReturnStatement(Expression initialValue)
		{

			Value = initialValue;
		}

		public override void Dispose()
		{

            base.Dispose();
		}

		public override ProjectElement Clone()
		{
			ReturnStatement dest = (ReturnStatement)base.Clone();
			CloneReturnStatement(dest, this);
			return dest;
		}

		public virtual Expression Value
		{
			get
			{
				return _value;
			}

			set
			{
				if (_value != value)
				{
					OnValueChanging(new EventArgs());

					if (Value != null) { Value.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_value = value;

					OnValueChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ValueChanging;
		public virtual event EventHandler ValueChanged;

		protected static void CloneReturnStatement(ReturnStatement dest, ReturnStatement source)
		{
			if (source.Value != null){;
			dest.Value = (Expression)source.Value.Clone();
			};
		}

		protected virtual void OnValueChanging(EventArgs e)
		{
			if (ValueChanging != null)
			{
				ValueChanging(this, e);
			}
		}
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (ValueChanged != null)
			{
				ValueChanged(this, e);
			}
		}
		private Expression _value;

	}
}


