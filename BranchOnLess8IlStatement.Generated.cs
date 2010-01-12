
/*****************************************************************************
 *                                                                           *
 *  BranchOnLess8IlStatement.Generated.cs                                    *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "branch on less8 branch8".                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnLess8IlStatement : Branch8IlStatement
    {
        public BranchOnLess8IlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "blt.s"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
    }
}

