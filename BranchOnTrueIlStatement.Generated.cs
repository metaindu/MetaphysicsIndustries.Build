
/*****************************************************************************
 *                                                                           *
 *  BranchOnTrueIlStatement.Generated.cs                                     *
 *  21 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "branch on true branch".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnTrueIlStatement : BranchIlStatement
    {
        public BranchOnTrueIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "brtrue"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
    }
}

