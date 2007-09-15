
/*****************************************************************************
 *                                                                           *
 *  DeserializationManager.cs                                                *
 *  22 June 2007                                                             *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that governs an occurance of deserialization. This class is      *
 *    meant to be used solely by Deserializaer and not outside code.         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class DeserializationManager
	{
		public DeserializationManager() : this(1)
		{
		}

		public DeserializationManager(int initialCapacity)
		{
			_contexts = new List<DeserializationContext>(initialCapacity);
		}

		public  Dictionary<string, object> GetMiscData(string key)
		{
			if (!_miscData.ContainsKey(key))
			{
				_miscData.Add(key, new Dictionary<string, object>());
			}
			return _miscData[key];
		}

		public  ISerializable GetObjectFromId(int id)
		{
			if (id >= _contexts.Count || id < 0)
			{
				return null;
			}
			ISerializable	o;
			o = _contexts[id].ObjectToDeserialize;
			return o;
		}

		public  void AddObject(System.Type type, IEnumerable<string> lines)
		{
			ISerializable	obj;
            obj = (type.Assembly.CreateInstance(type.FullName) as ISerializable);
            _contexts.Add(new DeserializationContext(this, obj, lines));
		}

		public  ISerializable Deserialize()
		{
            if (_contexts.Count > 0)
            {
                foreach (DeserializationContext c in _contexts)
                {
                    c.ObjectToDeserialize.Deserialize(c);
                }
                return _contexts[0].ObjectToDeserialize;
            }
            else
            {
                return null;
            }
		}

		private  List<DeserializationContext>                   _contexts;
		private  Dictionary<string, Dictionary<string, object>> _miscData = new Dictionary<string,Dictionary<string,object>>();
	}
}
