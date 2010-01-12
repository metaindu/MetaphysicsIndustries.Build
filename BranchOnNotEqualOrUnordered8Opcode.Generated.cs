
/*****************************************************************************
 *                                                                           *
 *  BranchOnNotEqualOrUnordered8Opcode.Generated.cs                          *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "branch on not equal or unordered8 branch8".  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnNotEqualOrUnordered8Opcode : Branch8Opcode
    {
        public BranchOnNotEqualOrUnordered8Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x33; }
        }
        public override int ExtraByteCount
        {
            get { return 1; }
        }
        public override string AssemblerName
        {
            get { return "bne.un.s"; }
        }
    }
}

