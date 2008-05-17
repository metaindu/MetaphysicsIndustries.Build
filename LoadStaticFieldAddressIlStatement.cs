
/*****************************************************************************
 *                                                                           *
 *  LoadStaticFieldAddressIlStatement.cs                                     *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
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



namespace MetaphysicsIndustries.Build
{
	public class LoadStaticFieldAddressIlStatement : IlStatement
	{
		public LoadStaticFieldAddressIlStatement()
		{
		}

		public LoadStaticFieldAddressIlStatement(Field initialField)
		{

			Field = initialField;
		}


		public override ProjectElement Clone()
		{
			LoadStaticFieldAddressIlStatement dest = (LoadStaticFieldAddressIlStatement)base.Clone();
			CloneLoadStaticFieldAddressIlStatement(dest, this);
			return dest;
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

		protected static void CloneLoadStaticFieldAddressIlStatement(LoadStaticFieldAddressIlStatement dest, LoadStaticFieldAddressIlStatement source)
		{
			dest.Field = source.Field;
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


