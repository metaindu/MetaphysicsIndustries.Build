
/*****************************************************************************
 *                                                                           *
 *  BranchOnGreaterUnsigned8IlStatement.Generated.cs                         *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "branch on greater unsigned8 branch8".        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnGreaterUnsigned8IlStatement : Branch8IlStatement
    {
        public override byte IlByte
        {
            get { return 0x35; }
        }
        public override int ExtraByteCount
        {
            get { return 1; }
        }
        public override string AssemblerName
        {
            get { return "bgt.un.s"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
    }
}

