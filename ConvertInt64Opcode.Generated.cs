
/*****************************************************************************
 *                                                                           *
 *  ConvertInt64Opcode.Generated.cs                                          *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "convert int64".                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertInt64Opcode : Opcode
    {
        public ConvertInt64Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x6A; }
        }
        public override string AssemblerName
        {
            get { return "conv.i8"; }
        }
    }
}

