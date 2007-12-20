
/*****************************************************************************
 *                                                                           *
 *  Interlinking.cs                                                          *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that describes a regular, predictable way in which classes       *
 *    interact with each other.                                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class Interlinking : ProjectElement
	{
		public Interlinking()
		{
		}

        //public  void Dispose()
        //{
        //}

        private Project _parentProject;
        public override Project ParentProject
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }
    }
}
