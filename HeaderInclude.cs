
/*****************************************************************************
 *                                                                           *
 *  HeaderInclude.cs                                                         *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An instance of one file #include'ing another.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
	public class HeaderInclude// : ISerializable
	{
		public HeaderInclude()
		{
		}

        //public  void Dispose()
        //{
        //}

        //public virtual void Serialize(SerializationContext tw)
        //{
        //    tw.WriteLine(IncludedFilename);
        //    tw.WriteLine(IsSystemInclude.ToString());
        //}

        //public virtual void Deserialize(DeserializationContext tr)
        //{
        //    StringEnumerator	lines = tr.GetLines();
        //    IncludedFilename = lines.GetNext();
        //    IsSystemInclude = bool.Parse(lines.GetNext());
        //}

		public virtual bool IsSystemInclude
		{
			get
			{
				return issysteminclude;
			}
			set
			{
                if (IsSystemInclude != value)
				{
                    issysteminclude = value;
				}
			}
		}

		public virtual HeaderFile IncludedFile
		{
			get
			{
				return includedfile;
			}
			set
			{
                if (IncludedFile != value)
				{
                    IncludedFile = value;
				}
			}
		}

		public virtual string IncludedFilename
		{
			get
			{
				if (IncludedFile != null)
				{
					return IncludedFile.Filename;
				}
				else
				{
					return includedfilename;
				}
			}
			set
			{
                if (IncludedFilename != value)
				{
                    includedfilename = value;
                    if (string.IsNullOrEmpty(value))
					{
						IncludedFile = null;
					}
				}
			}
		}

		public virtual CodeFile ParentCodeFile
		{
			get
			{
				return parentcodefile;
			}
			set
			{
                if (ParentCodeFile != value)
				{
					if (ParentCodeFile != null) { ParentCodeFile.HeaderIncludes.Remove(this); }
                    parentcodefile = value;
					if (ParentCodeFile != null) { ParentCodeFile.HeaderIncludes.Add(this); }
				}
			}
		}

		protected  bool       issysteminclude;
		protected  HeaderFile includedfile;
		protected  string     includedfilename;
		protected  CodeFile   parentcodefile;
	}
}
