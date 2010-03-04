
/*****************************************************************************
 *                                                                           *
 *  LoadTokenIlStatement.Generated.cs                                        *
 *  8 February 2010                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2010 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load token".                                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadTokenIlStatement : IlStatement
    {
        public LoadTokenIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldtoken"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

