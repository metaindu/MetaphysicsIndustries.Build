
/*****************************************************************************
 *                                                                           *
 *  BranchOnGreaterEqualIlStatement.Generated.cs                             *
 *  21 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "branch on greater equal branch".             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnGreaterEqualIlStatement : BranchIlStatement
    {
        public BranchOnGreaterEqualIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "bge"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
    }
}

