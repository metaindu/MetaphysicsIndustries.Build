
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentIlStatement.Generated.cs                                     *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load argument".                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgumentIlStatement : IlStatement
    {
        public LoadArgumentIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldarg"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

