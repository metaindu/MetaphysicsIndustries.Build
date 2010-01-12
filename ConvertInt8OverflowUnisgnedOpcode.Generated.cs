
/*****************************************************************************
 *                                                                           *
 *  ConvertInt8OverflowUnisgnedOpcode.Generated.cs                           *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "convert int8 overflow unisgned".             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertInt8OverflowUnisgnedOpcode : Opcode
    {
        public ConvertInt8OverflowUnisgnedOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x82; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.i1.un"; }
        }
    }
}

