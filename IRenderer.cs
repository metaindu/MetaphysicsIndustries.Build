
/*****************************************************************************
 *                                                                           *
 *  IRenderer.cs                                                             *
 *  20 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A interface for classes whose objects convert a project tree into some   *
 *    form of source code or other output.                                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public interface IRenderer
    {
        object RenderProject(Project project);
    }
}
