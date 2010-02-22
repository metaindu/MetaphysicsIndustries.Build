
/*****************************************************************************
 *                                                                           *
 *  ConvertFloat32Opcode.Generated.cs                                        *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "convert float32".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertFloat32Opcode : Opcode
    {
        public ConvertFloat32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x6B; }
        }
        public override string AssemblerName
        {
            get { return "conv.r4"; }
        }
    }
}

