
/*****************************************************************************
 *                                                                           *
 *  BranchOnGreaterEqualUnsigned32IlStatement.Generated.cs                   *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "branch on greater equal unsigned32           *
 *   branch32".                                                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnGreaterEqualUnsigned32IlStatement : Branch32IlStatement
    {
        public BranchOnGreaterEqualUnsigned32IlStatement()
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

