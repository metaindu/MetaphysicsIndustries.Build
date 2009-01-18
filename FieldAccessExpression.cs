
/*****************************************************************************
 *                                                                           *
 *  FieldAccessExpression.cs                                                 *
 *  12 April 2007                                                            *
 *  Date Generated: 10 January 2009                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "field access expression expression".          *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class FieldAccessExpression : Expression, IExpressionContainer
	{
		public FieldAccessExpression()
		{
		}

		public FieldAccessExpression(Expression initialValue, Field initialMemberField)
		{

			Value = initialValue;
			MemberField = initialMemberField;
		}

		public override void Dispose()
		{

            base.Dispose();
		}

		public override ProjectElement Clone()
		{
			FieldAccessExpression dest = (FieldAccessExpression)base.Clone();
			CloneFieldAccessExpression(dest, this);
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
		public virtual Field MemberField
		{
			get
			{
				return _memberField;
			}

			set
			{
				if (_memberField != value)
				{
					OnMemberFieldChanging(new EventArgs());

					_memberField = value;

					OnMemberFieldChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ValueChanging;
		public virtual event EventHandler ValueChanged;
		public virtual event EventHandler MemberFieldChanging;
		public virtual event EventHandler MemberFieldChanged;

		protected static void CloneFieldAccessExpression(FieldAccessExpression dest, FieldAccessExpression source)
		{
			if (source.Value != null){;
			dest.Value = (Expression)source.Value.Clone();
			};
			dest.MemberField = source.MemberField;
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
		protected virtual void OnMemberFieldChanging(EventArgs e)
		{
			if (MemberFieldChanging != null)
			{
				MemberFieldChanging(this, e);
			}
		}
		protected virtual void OnMemberFieldChanged(EventArgs e)
		{
			if (MemberFieldChanged != null)
			{
				MemberFieldChanged(this, e);
			}
		}
		private Expression _value;
		private Field _memberField;

	}
}


