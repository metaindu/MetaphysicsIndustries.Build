
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt32OverflowUnisgnedOpcode.Generated.cs                         *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "convert u int32 overflow unisgned".          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertUInt32OverflowUnisgnedOpcode : Opcode
    {
        public ConvertUInt32OverflowUnisgnedOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x88; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.u4.un"; }
        }
    }
}

