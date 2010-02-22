
/*****************************************************************************
 *                                                                           *
 *  BranchOnGreaterEqual8Opcode.Generated.cs                                 *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "branch on greater equal8 branch8".           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnGreaterEqual8Opcode : Branch8Opcode
    {
        public BranchOnGreaterEqual8Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x2F; }
        }
        public override int ExtraByteCount
        {
            get { return 1; }
        }
        public override string AssemblerName
        {
            get { return "bge.s"; }
        }
    }
}

