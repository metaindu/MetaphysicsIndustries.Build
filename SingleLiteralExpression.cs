
/*****************************************************************************
 *                                                                           *
 *  SingleLiteralExpression.cs                                               *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "single literal expression expression".        *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class SingleLiteralExpression : Expression
	{
		public SingleLiteralExpression()
		{
		}

		public SingleLiteralExpression(float initialValue)
		{
			_value = initialValue;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			SingleLiteralExpression dest = (SingleLiteralExpression)base.Clone();
			CloneSingleLiteralExpression(dest, this);
			return dest;
		}

		public virtual float Value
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

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(Value.ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Value = float.Parse(lines.GetNext());
		}

		protected static void CloneSingleLiteralExpression(SingleLiteralExpression dest, SingleLiteralExpression source)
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
		private float _value;

	}
}


