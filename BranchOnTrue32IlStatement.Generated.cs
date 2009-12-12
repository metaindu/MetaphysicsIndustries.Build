
/*****************************************************************************
 *                                                                           *
 *  BranchOnTrue32IlStatement.Generated.cs                                   *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "branch on true32 branch32".                  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnTrue32IlStatement : Branch32IlStatement
    {
        public override byte IlByte
        {
            get { return 0x3A; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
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

