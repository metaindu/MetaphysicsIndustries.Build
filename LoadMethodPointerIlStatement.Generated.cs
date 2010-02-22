
/*****************************************************************************
 *                                                                           *
 *  LoadMethodPointerIlStatement.Generated.cs                                *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load method pointer".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadMethodPointerIlStatement : IlStatement
    {
        public LoadMethodPointerIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldftn"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

