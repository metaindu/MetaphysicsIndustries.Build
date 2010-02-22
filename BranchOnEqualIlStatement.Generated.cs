
/*****************************************************************************
 *                                                                           *
 *  BranchOnEqualIlStatement.Generated.cs                                    *
 *  21 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "branch on equal branch".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnEqualIlStatement : BranchIlStatement
    {
        public BranchOnEqualIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "beq"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
    }
}

