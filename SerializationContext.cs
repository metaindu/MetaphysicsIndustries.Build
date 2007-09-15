
/*****************************************************************************
 *                                                                           *
 *  SerializationContext.cs                                                  *
 *  17 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that stores the serialization information for a single object    *
 *    in the object graph.                                                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class SerializationContext
	{
		public SerializationContext(Serializer parentSerializer, ISerializable objectToSerialize)
		{
			if (parentSerializer == null) { throw new ArgumentNullException("parentSerializer" /*+ __WCODESIG__*/); }
			if (objectToSerialize == null) { throw new ArgumentNullException("objectToSerialize" /*+ __WCODESIG__*/); }
			_parentSerializer = parentSerializer;
			_objectToSerialize = objectToSerialize;
			_lines = new LinkedList<string>();
		}

		public  void Dispose()
		{
			_parentSerializer = null;
			_objectToSerialize = null;
			_lines.Clear();
            //_lines.Dispose();
			_lines = null;
		}

        public virtual void WriteCollection<T>(ICollection<T> collection) where T : class, ISerializable
        {
            WriteLine(collection.Count);
            foreach (T t in collection)
            {
                WriteLineId(t);
            }
        }

		public virtual void WriteLineId(ISerializable obj)
		{
            this.WriteLine(this.GetIdFromObject(obj));
		}

		public virtual Dictionary<string, object> GetMiscData(System.Type type)
		{
			return ParentSerializer.GetMiscData(type);
		}

		public virtual int GetIdFromObject(ISerializable o)
		{
			return ParentSerializer.GetIdFromObject(o);
		}

		public virtual void WriteLine(int line)
		{
			this.WriteLine(line.ToString());
		}

		public virtual void WriteLine(string line)
		{
			_lines.AddLast(line);
		}

		public virtual void Reset()
		{
			_lines.Clear();
		}

		public virtual LinkedList<string> Lines
		{
			get
			{
				return _lines;
			}
		}

		public virtual Serializer ParentSerializer
		{
			get
			{
				return _parentSerializer;
			}
		}

		public virtual ISerializable ObjectToSerialize
		{
			get
			{
				return _objectToSerialize;
			}
		}

		private  LinkedList<string> _lines;
		private  ISerializable      _objectToSerialize;
		private  Serializer         _parentSerializer;
	}
}
