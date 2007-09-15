
/*****************************************************************************
 *                                                                           *
 *  ISerializable.cs                                                         *
 *  17 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An interface for serializable objects that hold references to others     *
 *    in an object graph.                                                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public interface ISerializable
	{
		  void Serialize(SerializationContext ser);
		  void Deserialize(DeserializationContext des);
	}
}
