
/*****************************************************************************
 *                                                                           *
 *  LoadArgument1IlStatement.Generated.cs                                    *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load argument1".                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgument1IlStatement : IlStatement
    {
        public LoadArgument1IlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldarg.1"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

