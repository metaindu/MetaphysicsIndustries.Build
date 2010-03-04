
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt8Opcode.Generated.cs                                          *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "convert u int8".                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertUInt8Opcode : Opcode
    {
        public ConvertUInt8Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xD2; }
        }
        public override string AssemblerName
        {
            get { return "conv.u1"; }
        }
    }
}

