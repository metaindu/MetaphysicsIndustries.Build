
/*****************************************************************************
 *                                                                           *
 *  StoreArgumentIlStatement.cs                                              *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "store argument il il".                        *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class StoreArgumentIlStatement : IlStatement
	{
		public StoreArgumentIlStatement()
		{
		}

		public StoreArgumentIlStatement(ushort initialIndex)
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
			StoreArgumentIlStatement dest = (StoreArgumentIlStatement)base.Clone();
			CloneStoreArgumentIlStatement(dest, this);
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
		public override byte IlByte
		{
			get
			{
				if (Index > 255){return 0x0B;
				}else{return 0x10;
				};
			}
		}
		public override bool IsExtended
		{
			get
			{
				 return (Index > 255);
			}
		}
		public override bool HasExtraBytes
		{
			get
			{
				 return true;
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

		protected static void CloneStoreArgumentIlStatement(StoreArgumentIlStatement dest, StoreArgumentIlStatement source)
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


