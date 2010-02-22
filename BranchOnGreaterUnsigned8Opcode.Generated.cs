
/*****************************************************************************
 *                                                                           *
 *  BranchOnGreaterUnsigned8Opcode.Generated.cs                              *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "branch on greater unsigned8 branch8".        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnGreaterUnsigned8Opcode : Branch8Opcode
    {
        public BranchOnGreaterUnsigned8Opcode()
        {
        }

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
    }
}

