
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstantS32Opcode.Generated.cs                             *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load int numeric constant s32".              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstantS32Opcode : Opcode
    {
        public LoadIntNumericConstantS32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x20; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "ldc.i4"; }
        }
    }
}

