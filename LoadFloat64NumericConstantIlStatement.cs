
/*****************************************************************************
 *                                                                           *
 *  LoadFloat64NumericConstantIlStatement.cs                                 *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load float64 numeric constant il il".         *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public abstract class LoadFloat64NumericConstantIlStatement : IlStatement
	{
		public LoadFloat64NumericConstantIlStatement()
		{
		}

		public LoadFloat64NumericConstantIlStatement(double initialValue)
		{
			_value = initialValue;
		}


		public override ProjectElement Clone()
		{
			LoadFloat64NumericConstantIlStatement dest = (LoadFloat64NumericConstantIlStatement)base.Clone();
			CloneLoadFloat64NumericConstantIlStatement(dest, this);
			return dest;
		}

		public virtual double Value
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
			Value = double.Parse(lines.GetNext());
		}

		protected static void CloneLoadFloat64NumericConstantIlStatement(LoadFloat64NumericConstantIlStatement dest, LoadFloat64NumericConstantIlStatement source)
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
		private double _value;

	}
}


