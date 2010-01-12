
/*****************************************************************************
 *                                                                           *
 *  XorOpcode.Generated.cs                                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "xor".                                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class XorOpcode : Opcode
    {
        public XorOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x61; }
        }
        public override string AssemblerName
        {
            get { return "xor"; }
        }
    }
}

