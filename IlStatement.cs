
/*****************************************************************************
 *                                                                           *
 *  IlStatement.cs                                                           *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "il".                                         *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public abstract partial class IlStatement : ISerializable, IDisposable
	{
		public IlStatement()
		{
		}

		public virtual void Dispose()
		{
		}

		public virtual void Serialize(SerializationContext ser)
		{
			InternalSerialize(ser);
		}

		public virtual void Deserialize(DeserializationContext des)
		{
			InternalDeserialize(des);
		}

		protected virtual void InternalSerialize(SerializationContext ser)
		{
		}

		protected virtual void InternalDeserialize(DeserializationContext des)
		{
		}

	}
}


