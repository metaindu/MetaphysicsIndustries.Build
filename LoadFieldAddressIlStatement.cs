
/*****************************************************************************
 *                                                                           *
 *  LoadFieldAddressIlStatement.cs                                           *
 *  12 April 2007                                                            *
 *  Date Generated: 7 June 2008                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load field address il il".                    *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class LoadFieldAddressIlStatement : IlStatement
	{
		public LoadFieldAddressIlStatement()
		{
		}

		public LoadFieldAddressIlStatement(Field initialField)
		{

			Field = initialField;
		}


		public override ProjectElement Clone()
		{
			LoadFieldAddressIlStatement dest = (LoadFieldAddressIlStatement)base.Clone();
			CloneLoadFieldAddressIlStatement(dest, this);
			return dest;
		}

		public override byte IlByte
		{
			get
			{
				return 0x7C;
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

		protected static void CloneLoadFieldAddressIlStatement(LoadFieldAddressIlStatement dest, LoadFieldAddressIlStatement source)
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


