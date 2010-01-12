
/*****************************************************************************
 *                                                                           *
 *  MakeRefAnyOpcode.Generated.cs                                            *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "make ref any".                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class MakeRefAnyOpcode : Opcode
    {
        public MakeRefAnyOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xC6; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "mkrefany"; }
        }
    }
}

