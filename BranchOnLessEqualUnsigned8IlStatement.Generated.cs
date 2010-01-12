
/*****************************************************************************
 *                                                                           *
 *  BranchOnLessEqualUnsigned8IlStatement.Generated.cs                       *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "branch on less equal unsigned8 branch8".     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnLessEqualUnsigned8IlStatement : Branch8IlStatement
    {
        public BranchOnLessEqualUnsigned8IlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ble.un.s"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
    }
}

