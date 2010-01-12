
/*****************************************************************************
 *                                                                           *
 *  CallVirtualOpcode.Generated.cs                                           *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "call virtual".                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CallVirtualOpcode : Opcode
    {
        public CallVirtualOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x6F; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "callvirt"; }
        }
    }
}

