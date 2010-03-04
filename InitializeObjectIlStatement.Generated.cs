
/*****************************************************************************
 *                                                                           *
 *  InitializeObjectIlStatement.Generated.cs                                 *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents an "initialize object".                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class InitializeObjectIlStatement : IlStatement
    {
        public InitializeObjectIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "initobj"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
    }
}

