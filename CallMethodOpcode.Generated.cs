
/*****************************************************************************
 *                                                                           *
 *  CallMethodOpcode.Generated.cs                                            *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "call method".                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CallMethodOpcode : Opcode
    {
        public CallMethodOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x28; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "call"; }
        }
    }
}

