
/*****************************************************************************
 *                                                                           *
 *  HeaderFile.cs                                                            *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about a header file in the project.       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class HeaderFile : CodeFile
	{
		public HeaderFile()
		{
		}

        //public  void Dispose()
        //{
        //}

		public override string Extension
		{
			get
			{
				return "h";
			}
		}

	}
}
