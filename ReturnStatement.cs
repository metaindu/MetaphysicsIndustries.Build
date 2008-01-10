
/*****************************************************************************
 *                                                                           *
 *  ReturnStatement.cs                                                       *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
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
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ReturnStatement : Statement, IExpressionContainer
	{
		public ReturnStatement()
		{
		}

		public ReturnStatement(Expression initialValue)
		{
			_value = initialValue;
		}

		public override void Dispose()
		{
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

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Value).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Value = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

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


