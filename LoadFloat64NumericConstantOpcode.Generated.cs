
/*****************************************************************************
 *                                                                           *
 *  LoadFloat64NumericConstantOpcode.Generated.cs                            *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load float64 numeric constant".              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadFloat64NumericConstantOpcode : Opcode
    {
        public LoadFloat64NumericConstantOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x23; }
        }
        public override int ExtraByteCount
        {
            get { return 8; }
        }
        public override string AssemblerName
        {
            get { return "ldc.r8"; }
        }
    }
}

