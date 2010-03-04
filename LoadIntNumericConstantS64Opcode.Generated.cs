
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstantS64Opcode.Generated.cs                             *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load int numeric constant s64".              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstantS64Opcode : Opcode
    {
        public LoadIntNumericConstantS64Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x21; }
        }
        public override int ExtraByteCount
        {
            get { return 8; }
        }
        public override string AssemblerName
        {
            get { return "ldc.i8"; }
        }
    }
}

