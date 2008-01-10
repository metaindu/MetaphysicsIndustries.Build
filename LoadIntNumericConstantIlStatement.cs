
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstantIlStatement.cs                                     *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load int numeric constant il il".             *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public partial class LoadIntNumericConstantIlStatement : IlStatement
	{
		public LoadIntNumericConstantIlStatement()
		{
		}

		public LoadIntNumericConstantIlStatement(long initialValue)
		{
			_value = initialValue;
		}


		public override ProjectElement Clone()
		{
			LoadIntNumericConstantIlStatement dest = (LoadIntNumericConstantIlStatement)base.Clone();
			CloneLoadIntNumericConstantIlStatement(dest, this);
			return dest;
		}

		public virtual long Value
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
		public override bool HasExtraBytes
		{
			get
			{
				 return (Value < -1 || Value > 8);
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
			Value = long.Parse(lines.GetNext());
		}

		protected static void CloneLoadIntNumericConstantIlStatement(LoadIntNumericConstantIlStatement dest, LoadIntNumericConstantIlStatement source)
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
		private long _value;

	}
}


