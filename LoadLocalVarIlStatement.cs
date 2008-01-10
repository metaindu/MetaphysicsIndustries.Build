
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVarIlStatement.cs                                               *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load local var il il".                        *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class LoadLocalVarIlStatement : IlStatement
	{
		public LoadLocalVarIlStatement()
		{
		}

		public LoadLocalVarIlStatement(ushort initialIndex)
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
			LoadLocalVarIlStatement dest = (LoadLocalVarIlStatement)base.Clone();
			CloneLoadLocalVarIlStatement(dest, this);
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
				 return (Index > 3);
			}
		}
		public override byte IlByte
		{
			get
			{
				if (Index == 0) { return 0x06;
				}else if (Index == 1) { return 0x07;
				}else if (Index == 2) { return 0x08;
				}else if (Index == 3) { return 0x09;
				}else if (Index < 256) { return 0x11;
				}else { return 0x0C;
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

		protected static void CloneLoadLocalVarIlStatement(LoadLocalVarIlStatement dest, LoadLocalVarIlStatement source)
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


