
/*****************************************************************************
 *                                                                           *
 *  LoadVirtualMethodPointerIlStatement.cs                                   *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load virtual method pointer il il".           *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class LoadVirtualMethodPointerIlStatement : IlStatement
	{
		public LoadVirtualMethodPointerIlStatement()
		{
		}

		public LoadVirtualMethodPointerIlStatement(Method initialMethod)
		{
			_method = initialMethod;
		}


		public override ProjectElement Clone()
		{
			LoadVirtualMethodPointerIlStatement dest = (LoadVirtualMethodPointerIlStatement)base.Clone();
			CloneLoadVirtualMethodPointerIlStatement(dest, this);
			return dest;
		}

		public override byte IlByte
		{
			get
			{
				return 0x6F;
			}
		}
		public virtual Method Method
		{
			get
			{
				return _method;
			}

			set
			{
				if (_method != value)
				{
					OnMethodChanging(new EventArgs());

					_method = value;

					OnMethodChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler MethodChanging;
		public virtual event EventHandler MethodChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Method).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Method = (Method)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneLoadVirtualMethodPointerIlStatement(LoadVirtualMethodPointerIlStatement dest, LoadVirtualMethodPointerIlStatement source)
		{
			dest.Method = source.Method;
		}

		protected virtual void OnMethodChanging(EventArgs e)
		{
			if (MethodChanging != null)
			{
				MethodChanging(this, e);
			}
		}
		protected virtual void OnMethodChanged(EventArgs e)
		{
			if (MethodChanged != null)
			{
				MethodChanged(this, e);
			}
		}
		private Method _method;

	}
}


