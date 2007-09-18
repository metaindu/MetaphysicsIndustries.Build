
/*****************************************************************************
 *                                                                           *
 *  Serializer.cs                                                            *
 *  18 December 2006                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that records an object graph for storage.                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.IO;
using System.Reflection;

namespace MetaphysicsIndustries.Build
{
	public class Serializer
	{
		public Serializer()
		{
			_contexts = new List<SerializationContext>();
			_indexes = new Dictionary<ISerializable, int>();
			_miscData = new Dictionary<System.Type, Dictionary<string, object>>();
			_systemTypes = new Dictionary<System.Type, Build.Type>();
		}

		public  void Dispose()
		{
			_contexts.Clear();
            //_contexts.Dispose();
			_contexts = null;
			_indexes.Clear();
            //_indexes.Dispose();
			_indexes = null;
			_miscData.Clear();
            //_miscData.Dispose();
			_miscData = null;
			_systemTypes.Clear();
            //_systemTypes.Dispose();
			_systemTypes = null;
		}

		public void WriteContentsToStream(Stream stream)
		{
            LinkedList<string> contents = ComposeContents();

            WriteContentsToStream(stream, contents);
		}

        protected virtual void WriteContentsToStream(Stream stream, LinkedList<string> contents)
        {
            using (StreamWriter writer = new System.IO.StreamWriter(stream))
            {
                WriteContentsToTextWriter(writer, contents);
            }
        }

		public virtual void Serialize(ISerializable objectToSerialize)
		{
			int	i;
			this.Reset();
			_contexts.Add(new SerializationContext(this, objectToSerialize));
			for (i = 0; i < _contexts.Count; i++)
			{
				_contexts[i].ObjectToSerialize.Serialize(_contexts[i]);
			}
		}

		public virtual Dictionary<string, object> GetMiscData(System.Type type)
		{
			if (!_miscData.ContainsKey(type))
			{
				_miscData[type] = new Dictionary<string, object>();
			}
			return _miscData[type];
		}

        protected virtual void WriteLineToTextWriter(TextWriter writer, string line)
        {
            writer.WriteLine(MakeHex(line));
        }

		public void WriteContentsToTextWriter(TextWriter writer)
		{
            LinkedList<string> contents = ComposeContents();

            WriteContentsToTextWriter(writer, contents);
		}

        protected virtual void WriteContentsToTextWriter(TextWriter writer, LinkedList<string> contents)
        {
            foreach (string line in contents)
            {
                WriteLineToTextWriter(writer, line);
            }
        }

        private LinkedList<string> ComposeContents()
        {
            SerializationContext sc;
            int i;

            LinkedList<string> lines = new LinkedList<string>();

            lines.AddLast(_contexts.Count.ToString());
            for (i = 0; i < _contexts.Count; i++)
            {
                sc = _contexts[i];
                System.Type t = sc.ObjectToSerialize.GetType();

                lines.AddLast(Serializer.FormatTypeName(t));
                lines.AddLast(sc.Lines.Count.ToString());
            }
            for (i = 0; i < _contexts.Count; i++)
            {
                sc = _contexts[i];
                foreach (string s in sc.Lines)
                {
                    lines.AddLast(s);
                }
            }
            return lines;
        }

        public void WriteContentsToFile(string filename)
		{
            LinkedList<string> contents = ComposeContents();

            WriteContentsToFile(filename, contents);
		}

        protected virtual void WriteContentsToFile(string filename, LinkedList<string> contents)
        {
            using (FileStream stream = new System.IO.FileStream(filename, System.IO.FileMode.Truncate, System.IO.FileAccess.ReadWrite))
            {
                WriteContentsToStream(stream, contents);
            }
        }

		public static System.Type ParseTypeName(string typeName)
		{
			return System.Type.GetType(typeName, true);
		}

		public static string UnMakeHex(string s)
		{
            if (string.IsNullOrEmpty(s)) { return string.Empty; }

            Char[] r;
			int	i;
			int	j;
			j = s.Length;
			r = new Char[j / 4];
			for (i = 0; i < j; i += 4)
			{
				Char	c;
                c = (Char)(s[i] - 0x30); if (c > 9) c = (Char)(c - 6);
				r[i/4]  = (Char)((c & 0x000f) << 12);
				c = (Char)(s[i+1] - 0x30); if (c > 9) c = (Char)(c - 6);
				r[i/4] += (Char)((c & 0x000f) <<  8);
				c = (Char)(s[i+2] - 0x30); if (c > 9) c = (Char)(c - 6);
				r[i/4] += (Char)((c & 0x000f) <<  4);
				c = (Char)(s[i+3] - 0x30); if (c > 9) c = (Char)(c - 6);
				r[i/4] += (Char)((c & 0x000f)      );
			}
			return new string(r);
		}

		public virtual int GetIdFromObject(ISerializable o)
		{
			ISerializable	_o = o;

            if (o == null)
            {
                return -1;
            }

			if (!_indexes.ContainsKey(o))
			{
				_indexes[o] = _contexts.Count;
				_contexts.Add(new SerializationContext(this, o));
			}
			return _indexes[o];
		}

		public static string FormatTypeName(System.Type type)
		{
			
			AssemblyName	an = type.Assembly.GetName();
			an.Version = null;
			return type.FullName + ", " + an.FullName;
		}

		public static string MakeHex(string s)
		{
            if (string.IsNullOrEmpty(s)) { return string.Empty; }

			Char[]	r;
			int	i;
			int	j;
			j = s.Length;
			r = new Char[4 * j];
			for (i = 0; i < j; i++)
			{
				r[4*i  ] = (Char)(((s[i] & 0xf000) >> 12) + 0x30); if (r[4*i  ] > 0x39) r[4*i  ] = (Char)(r[4*i  ] + 6);
				r[4*i+1] = (Char)(((s[i] & 0x0f00) >>  8) + 0x30); if (r[4*i+1] > 0x39) r[4*i+1] = (Char)(r[4*i+1] + 6);
				r[4*i+2] = (Char)(((s[i] & 0x00f0) >>  4) + 0x30); if (r[4*i+2] > 0x39) r[4*i+2] = (Char)(r[4*i+2] + 6);
				r[4*i+3] = (Char)(((s[i] & 0x000f)      ) + 0x30); if (r[4*i+3] > 0x39) r[4*i+3] = (Char)(r[4*i+3] + 6);
			}
			return new string(r);
		}

		public virtual void Reset()
		{
			_contexts.Clear();
			_indexes.Clear();
			_miscData.Clear();
			_systemTypes.Clear();
		}

		private  Dictionary<System.Type, Build.Type>                 _systemTypes;
		private  List<SerializationContext>                          _contexts;
		private  Dictionary<System.Type, Dictionary<string, object>> _miscData;
		private  Dictionary<ISerializable, int>                      _indexes;
	}
}
