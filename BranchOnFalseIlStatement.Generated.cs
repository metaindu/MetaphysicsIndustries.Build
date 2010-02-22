
/*****************************************************************************
 *                                                                           *
 *  BranchOnFalseIlStatement.Generated.cs                                    *
 *  21 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "branch on false branch".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnFalseIlStatement : BranchIlStatement
    {
        public BranchOnFalseIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "brfalse"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
    }
}

