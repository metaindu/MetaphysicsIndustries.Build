
/*****************************************************************************
 *                                                                           *
 *  ArgListIlStatement.Generated.cs                                          *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents an "arg list".                                  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ArgListIlStatement : IlStatement
    {
        public ArgListIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "arglist"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

