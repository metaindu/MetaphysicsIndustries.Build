
/*****************************************************************************
 *                                                                           *
 *  LoadStaticFieldAddressIlStatement.cs                                     *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load static field address il il".             *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class LoadStaticFieldAddressIlStatement : IlStatement
	{
		public LoadStaticFieldAddressIlStatement()
		{
		}

		public LoadStaticFieldAddressIlStatement(Field initialField)
		{
			_field = initialField;
		}


		public override byte IlByte
		{
			get
			{
				return 0x7F;
			}
		}
		public virtual Field Field
		{
			get
			{
				return _field;
			}

			set
			{
				if (_field != value)
				{
					OnFieldChanging(new EventArgs());

					_field = value;

					OnFieldChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler FieldChanging;
		public virtual event EventHandler FieldChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(this.Field).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Field = (Field)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected virtual void OnFieldChanging(EventArgs e)
		{
			if (FieldChanging != null)
			{
				FieldChanging(this, e);
			}
		}
		protected virtual void OnFieldChanged(EventArgs e)
		{
			if (FieldChanged != null)
			{
				FieldChanged(this, e);
			}
		}
		private Field _field;

	}
}


