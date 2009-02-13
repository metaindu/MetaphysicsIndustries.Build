
/*****************************************************************************
 *                                                                           *
 *  StringLiteralExpression.cs                                               *
 *  12 April 2007                                                            *
 *  Date Generated: 9 February 2009                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "string literal expression expression".        *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class StringLiteralExpression : Expression
	{
		public StringLiteralExpression()
		{
		}

		public StringLiteralExpression(string initialValue)
		{

			Value = initialValue;
		}

		public override void Dispose()
		{

            base.Dispose();
		}

		public override ProjectElement Clone()
		{
			StringLiteralExpression dest = (StringLiteralExpression)base.Clone();
			CloneStringLiteralExpression(dest, this);
			return dest;
		}

		public virtual string Value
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

					_value = value;

					OnValueChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ValueChanging;
		public virtual event EventHandler ValueChanged;

		protected static void CloneStringLiteralExpression(StringLiteralExpression dest, StringLiteralExpression source)
		{
			dest.Value = source.Value;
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
		private string _value;

	}
}


