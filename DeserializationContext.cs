
/*****************************************************************************
 *                                                                           *
 *  DeserializationContext.cs                                                *
 *  20 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that stores the deserialization information for a single         *
 *    object in the object graph.                                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class DeserializationContext
	{
		public DeserializationContext(DeserializationManager parentDeserializationManager, ISerializable objectToDeserialize, IEnumerable<string> lines)
		{
			_parentDeserializationManager = parentDeserializationManager;
			_objectToDeserialize = objectToDeserialize;
			_lines = new LinkedList<string>(lines);
		}

		public  StringEnumerator GetLines()
		{
			return new StringEnumerator(_lines.GetEnumerator());
		}

		public virtual Dictionary<string, object> GetMiscData(string key)
		{
			return _parentDeserializationManager.GetMiscData(key);
		}

        public virtual ISerializable GetObjectFromId(string id)
        {
            return GetObjectFromId(int.Parse(id));
        }

		public virtual ISerializable GetObjectFromId(int id)
		{
			return _parentDeserializationManager.GetObjectFromId(id);
		}

		public virtual ISerializable ObjectToDeserialize
		{
			get
			{
				return _objectToDeserialize;
			}
		}

		public virtual int LineCount
		{
			get
			{
				return _lines.Count;
			}
		}

		private  LinkedList<string>     _lines;
		private  DeserializationManager _parentDeserializationManager;
		private  ISerializable          _objectToDeserialize;
	}
}
