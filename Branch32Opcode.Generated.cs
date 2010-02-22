
/*****************************************************************************
 *                                                                           *
 *  Branch32Opcode.Generated.cs                                              *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "branch32 branch".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class Branch32Opcode : BranchOpcode
    {
        public Branch32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x38; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "br"; }
        }
    }
}

