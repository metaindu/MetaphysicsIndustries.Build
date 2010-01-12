
/*****************************************************************************
 *                                                                           *
 *  UnalignedPrefixIlStatement.NotGenerated.cs                               *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents an "unaligned prefix".                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class UnalignedPrefixIlStatement : PrefixIlStatement
    {
        private byte _alignmentOffset;

        public byte AlignmentOffset
        {
            get { return _alignmentOffset; }
            set { _alignmentOffset = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            AlignmentOffset = opcode.GetExtraBytes()[0];
        }
    }
}

