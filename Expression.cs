//An abstract class that serves as the base class for all expression classes. Expressions are the smallest building blocks of functionality in a high-level programming language.

/*****************************************************************************
 *                                                                           *
 *  Expression.cs                                                            *
 *  11 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 16 August 2007                               *
 *                                                                           *
 *  An abstract class that serves as the base class for all expression       *
 *    classes. Expressions are the smallest building blocks of               *
 *    functionality in a high-level programming language.                    *
 *                                                                           *
 *****************************************************************************/



using System;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public abstract class Expression : ISerializable
	{
		public Expression()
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

        protected abstract void InternalSerialize(SerializationContext ser);
        protected abstract void InternalDeserialize(DeserializationContext des);
    }
}

