
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt16OverflowOpcode.Generated.cs                                 *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "convert u int16 overflow".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertUInt16OverflowOpcode : Opcode
    {
        public ConvertUInt16OverflowOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xB6; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.u2"; }
        }
    }
}

