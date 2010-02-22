
/*****************************************************************************
 *                                                                           *
 *  JumpOpcode.Generated.cs                                                  *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "jump".                                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class JumpOpcode : Opcode
    {
        public JumpOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x27; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "jmp"; }
        }
    }
}

