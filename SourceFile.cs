
/*****************************************************************************
 *                                                                           *
 *  SourceFile.cs                                                            *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about a source file in the project.       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Diagnostics;

namespace MetaphysicsIndustries.Build
{
	public class SourceFile : CodeFile
	{
		public SourceFile()
		{
		}

        //public  void Dispose()
        //{
        //}

		public override string Extension
		{
			get
			{
				Debug.WriteLine("Change \"cpp\" to some kind of static field or something" /*+ __WCODESIG__*/);
				return "cpp";
			}
		}

	}
}
