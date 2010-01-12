
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt32Opcode.Generated.cs                                         *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "convert u int32".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertUInt32Opcode : Opcode
    {
        public ConvertUInt32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x6D; }
        }
        public override string AssemblerName
        {
            get { return "conv.u4"; }
        }
    }
}

