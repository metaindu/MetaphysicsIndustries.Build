
/*****************************************************************************
 *                                                                           *
 *  ConvertInt64OverflowUnisgnedOpcode.Generated.cs                          *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "convert int64 overflow unisgned".            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertInt64OverflowUnisgnedOpcode : Opcode
    {
        public ConvertInt64OverflowUnisgnedOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x85; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.i8.un"; }
        }
    }
}

