
/*****************************************************************************
 *                                                                           *
 *  CodeFile.cs                                                              *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about a file in the project.              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public abstract class CodeFile// : ISerializable
	{
		public  void Dispose()
		{
			headerincludes.Dispose();
		}

        //public virtual void Serialize(SerializationContext tw)
        //{
        //    tw.WriteLine(Filename);
        //    tw.WriteLine(HeaderIncludes.Count.ToString());
        //    foreach (HeaderInclude hi in HeaderIncludes)
        //    {
        //        tw.WriteLine(tw.GetIdFromObject(hi).ToString());
        //    }
        //}

        //public virtual void Deserialize(DeserializationContext tr)
        //{
        //    int				i;
        //    int				j;
        //    HeaderInclude	hi;
        //    StringEnumerator	lines = tr.GetLines();
        //    Filename = lines.GetNext();
        //    HeaderIncludes.Clear();
        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        hi = (HeaderInclude)tr.GetObjectFromId(int.Parse(lines.GetNext()));
        //        HeaderIncludes.Add(hi);
        //    }
        //}

		public virtual CodeFileHeaderIncludeChildrenCollection HeaderIncludes
		{
			get
			{
				return headerincludes;
			}
		}

        public abstract string Extension
        {
            get;
        }

		public virtual string Filename
		{
			get
			{
				return filename;
			}
			set
			{
                if (Filename != value)
				{
                    filename = value;
				}
			}
		}

		public virtual string Text
		{
			get
			{
				return text;
			}
			set
			{
                if (Text != value)
				{
                    text = value;
				}
			}
		}

		protected CodeFile()
		{
			headerincludes = new CodeFileHeaderIncludeChildrenCollection(this);
		}

		protected  CodeFileHeaderIncludeChildrenCollection headerincludes;
		protected  string                                  filename;
		protected  string                                  text;
	}
}
