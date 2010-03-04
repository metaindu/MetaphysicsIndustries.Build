
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt64OverflowOpcode.Generated.cs                                 *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "convert u int64 overflow".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertUInt64OverflowOpcode : Opcode
    {
        public ConvertUInt64OverflowOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xBA; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.u8"; }
        }
    }
}

