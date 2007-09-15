
/*****************************************************************************
 *                                                                           *
 *  IlStatement.cs                                                           *
 *  12 April 2007                                                            *
 *  Date Generated: 13 September 2007                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "il i serializable, i disposable".            *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{

	public abstract class IlStatement : ISerializable, IDisposable
	{
		public IlStatement()
		{
		}

		public virtual void Dispose()
		{
		}

		public virtual Byte[] GetBytes(CilRenderingManager man)
		{
			if (GetHasExtraBytes(man)){List<byte> bytes = new List<byte>();
			if (GetIsExtended(man)){bytes.Add(ExtendedByte);
			}bytes.Add(GetIlByte(man));
			bytes.AddRange(GetExtraBytes(man));
			return bytes.ToArray();
			}else{if (IsExtended){return new byte[] { ExtendedByte, GetIlByte(man) };
			}else{return new byte[] { GetIlByte(man) };
			}};
		}

		public virtual bool GetHasExtraBytes(CilRenderingManager man)
		{
			return HasExtraBytes;
		}

		public virtual byte GetIlByte(CilRenderingManager man)
		{
			return IlByte;
		}

		public virtual void Serialize(SerializationContext ser)
		{
			InternalSerialize(ser);
		}

		public virtual void Deserialize(DeserializationContext des)
		{
			InternalDeserialize(des);
		}

		public virtual byte[] GetExtraBytes(CilRenderingManager man)
		{
			return new byte[]{0x00};
		}

		public virtual bool GetIsExtended(CilRenderingManager man)
		{
			return IsExtended;
		}

		public virtual bool HasExtraBytes
		{
			get
			{
				return false;
			}
		}
		public virtual bool IsExtended
		{
			get
			{
				return false;
			}
		}
		public virtual byte ExtendedByte
		{
			get
			{
				return 0xFE;
			}
		}
		public abstract byte IlByte
		{
			get;
		}

		protected virtual void InternalSerialize(SerializationContext ser)
		{
		}

		protected virtual void InternalDeserialize(DeserializationContext des)
		{
		}

	}
}


