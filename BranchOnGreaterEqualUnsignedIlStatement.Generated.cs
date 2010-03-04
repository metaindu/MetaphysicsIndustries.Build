
/*****************************************************************************
 *                                                                           *
 *  BranchOnGreaterEqualUnsignedIlStatement.Generated.cs                     *
 *  21 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "branch on greater equal unsigned branch".    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnGreaterEqualUnsignedIlStatement : BranchIlStatement
    {
        public BranchOnGreaterEqualUnsignedIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "bge.un"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
    }
}

