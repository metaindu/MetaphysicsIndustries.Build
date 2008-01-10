
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVarAddressIlStatement.cs                                        *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load local var address il il".                *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class LoadLocalVarAddressIlStatement : IlStatement
	{
		public LoadLocalVarAddressIlStatement()
		{
		}

		public LoadLocalVarAddressIlStatement(ushort initialIndex)
		{
			_index = initialIndex;
		}


		public override byte[] GetExtraBytes(CilRenderingManager man)
		{
			if (Index > 255){return man.RenderUInt16(Index);
			}else{return man.RenderUInt8(Index);
			};
		}

		public override ProjectElement Clone()
		{
			LoadLocalVarAddressIlStatement dest = (LoadLocalVarAddressIlStatement)base.Clone();
			CloneLoadLocalVarAddressIlStatement(dest, this);
			return dest;
		}

		public virtual ushort Index
		{
			get
			{
				return _index;
			}

			set
			{
				if (_index != value)
				{
					OnIndexChanging(new EventArgs());

					_index = value;

					OnIndexChanged(new EventArgs());
				}
			}
		}
		public override bool HasExtraBytes
		{
			get
			{
				 return true;
			}
		}
		public override bool IsExtended
		{
			get
			{
				 return (Index > 255);
			}
		}
		public override byte IlByte
		{
			get
			{
				if (Index > 255){return 0x0D;
				}else{return 0x12;
				};
			}
		}

		public virtual event EventHandler IndexChanging;
		public virtual event EventHandler IndexChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(Index.ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Index = ushort.Parse(lines.GetNext());
		}

		protected static void CloneLoadLocalVarAddressIlStatement(LoadLocalVarAddressIlStatement dest, LoadLocalVarAddressIlStatement source)
		{
			dest.Index = source.Index;
		}

		protected virtual void OnIndexChanging(EventArgs e)
		{
			if (IndexChanging != null)
			{
				IndexChanging(this, e);
			}
		}
		protected virtual void OnIndexChanged(EventArgs e)
		{
			if (IndexChanged != null)
			{
				IndexChanged(this, e);
			}
		}
		private ushort _index;

	}
}


