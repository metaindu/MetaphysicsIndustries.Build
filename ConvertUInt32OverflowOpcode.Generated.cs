
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt32OverflowOpcode.Generated.cs                                 *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "convert u int32 overflow".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertUInt32OverflowOpcode : Opcode
    {
        public ConvertUInt32OverflowOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xB8; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.u4"; }
        }
    }
}

