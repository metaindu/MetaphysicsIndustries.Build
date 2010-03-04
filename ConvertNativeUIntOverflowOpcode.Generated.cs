
/*****************************************************************************
 *                                                                           *
 *  ConvertNativeUIntOverflowOpcode.Generated.cs                             *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "convert native u int overflow".              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertNativeUIntOverflowOpcode : Opcode
    {
        public ConvertNativeUIntOverflowOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xD5; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.u"; }
        }
    }
}

