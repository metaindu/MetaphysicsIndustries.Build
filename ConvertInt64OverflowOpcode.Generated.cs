
/*****************************************************************************
 *                                                                           *
 *  ConvertInt64OverflowOpcode.Generated.cs                                  *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "convert int64 overflow".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertInt64OverflowOpcode : Opcode
    {
        public ConvertInt64OverflowOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xB9; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.i8"; }
        }
    }
}

