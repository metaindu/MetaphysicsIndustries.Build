
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentSIlStatement.Generated.cs                                    *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load argument s".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgumentSIlStatement : IlStatement
    {
        public LoadArgumentSIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldarg.s"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

