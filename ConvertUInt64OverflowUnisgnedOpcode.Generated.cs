
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt64OverflowUnisgnedOpcode.Generated.cs                         *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "convert u int64 overflow unisgned".          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertUInt64OverflowUnisgnedOpcode : Opcode
    {
        public ConvertUInt64OverflowUnisgnedOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x89; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.u8.un"; }
        }
    }
}

