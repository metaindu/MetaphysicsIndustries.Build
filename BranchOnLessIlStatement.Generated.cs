
/*****************************************************************************
 *                                                                           *
 *  BranchOnLessIlStatement.Generated.cs                                     *
 *  21 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 22 December 2009                                         *
 *                                                                           *
 *   A class that represents a "branch on less branch".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnLessIlStatement : BranchIlStatement
    {
        public BranchOnLessIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "blt"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
    }
}

