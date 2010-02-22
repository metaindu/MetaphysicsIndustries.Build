
/*****************************************************************************
 *                                                                           *
 *  ConvertNativeUIntOpcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "convert native u int".                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertNativeUIntOpcode : Opcode
    {
        public ConvertNativeUIntOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xE0; }
        }
        public override string AssemblerName
        {
            get { return "conv.u"; }
        }
    }
}

