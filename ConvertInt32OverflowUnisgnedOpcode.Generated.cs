
/*****************************************************************************
 *                                                                           *
 *  ConvertInt32OverflowUnisgnedOpcode.Generated.cs                          *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "convert int32 overflow unisgned".            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertInt32OverflowUnisgnedOpcode : Opcode
    {
        public ConvertInt32OverflowUnisgnedOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x84; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.i4.un"; }
        }
    }
}

