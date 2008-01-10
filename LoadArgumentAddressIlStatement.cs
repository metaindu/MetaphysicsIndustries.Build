
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentAddressIlStatement.cs                                        *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load argument address il il".                 *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class LoadArgumentAddressIlStatement : IlStatement
	{
		public LoadArgumentAddressIlStatement()
		{
		}

		public LoadArgumentAddressIlStatement(ushort initialArgument)
		{
			_argument = initialArgument;
		}


		public override bool GetIsExtended(CilRenderingManager man)
		{
			return !IsShort;
		}

		public override byte[] GetExtraBytes(CilRenderingManager man)
		{
			return IsShort ? man.RenderUInt8(Argument) : man.RenderUInt16(Argument);
		}

		public override ProjectElement Clone()
		{
			LoadArgumentAddressIlStatement dest = (LoadArgumentAddressIlStatement)base.Clone();
			CloneLoadArgumentAddressIlStatement(dest, this);
			return dest;
		}

		public virtual ushort Argument
		{
			get
			{
				return _argument;
			}

			set
			{
				if (_argument != value)
				{
					OnArgumentChanging(new EventArgs());

					_argument = value;

					OnArgumentChanged(new EventArgs());
				}
			}
		}
		public virtual bool IsShort
		{
			get
			{
				return (Argument < 256);
			}
		}
		public override byte IlByte
		{
			get
			{
				if(IsShort){return 0x0F;
				}else{return 0x0A;
				};
			}
		}

		public virtual event EventHandler ArgumentChanging;
		public virtual event EventHandler ArgumentChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(Argument.ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Argument = ushort.Parse(lines.GetNext());
		}

		protected static void CloneLoadArgumentAddressIlStatement(LoadArgumentAddressIlStatement dest, LoadArgumentAddressIlStatement source)
		{
			dest.Argument = source.Argument;
		}

		protected virtual void OnArgumentChanging(EventArgs e)
		{
			if (ArgumentChanging != null)
			{
				ArgumentChanging(this, e);
			}
		}
		protected virtual void OnArgumentChanged(EventArgs e)
		{
			if (ArgumentChanged != null)
			{
				ArgumentChanged(this, e);
			}
		}
		private ushort _argument;

	}
}


