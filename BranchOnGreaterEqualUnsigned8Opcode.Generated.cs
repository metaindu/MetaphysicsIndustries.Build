
/*****************************************************************************
 *                                                                           *
 *  BranchOnGreaterEqualUnsigned8Opcode.Generated.cs                         *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "branch on greater equal unsigned8 branch8".  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class BranchOnGreaterEqualUnsigned8Opcode : Branch8Opcode
    {
        public BranchOnGreaterEqualUnsigned8Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x34; }
        }
        public override int ExtraByteCount
        {
            get { return 1; }
        }
        public override string AssemblerName
        {
            get { return "bge.un.s"; }
        }
    }
}

