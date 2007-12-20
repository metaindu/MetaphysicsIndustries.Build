
/*****************************************************************************
 *                                                                           *
 *  CppCliRenderer.cs                                                        *
 *  20 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that converts the project tree into C++/CLI source code.         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class CppCliRenderer : IRenderer
	{
		public CppCliRenderer()
		{
			
		}

        //public  void Dispose()
        //{
			
        //}


        #region IRenderer Members

        public object RenderProject(Project project)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        #endregion
    }
}
