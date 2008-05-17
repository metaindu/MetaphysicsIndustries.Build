

/*****************************************************************************
 *                                                                           *
 *  ExpressionElement.cs                                                     *
 *  25 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for ExpressionElement<T>.      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class ExpressionElement<T> : ZirconiaElement<T>
        where T : Expression
    {
        public ExpressionElement(T projectElement, InfoManager<T> infoManager)
            : base(projectElement, infoManager)
        {
        }
    }
}


