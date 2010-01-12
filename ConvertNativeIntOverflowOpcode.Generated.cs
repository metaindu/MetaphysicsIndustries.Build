
/*****************************************************************************
 *                                                                           *
 *  ConvertNativeIntOverflowOpcode.Generated.cs                              *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "convert native int overflow".                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertNativeIntOverflowOpcode : Opcode
    {
        public ConvertNativeIntOverflowOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xD4; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.i"; }
        }
    }
}

