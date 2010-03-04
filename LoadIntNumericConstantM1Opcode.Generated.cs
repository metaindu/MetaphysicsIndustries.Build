
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstantM1Opcode.Generated.cs                              *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load int numeric constant m1".               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstantM1Opcode : Opcode
    {
        public LoadIntNumericConstantM1Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x15; }
        }
        public override string AssemblerName
        {
            get { return "ldc.i4.m1"; }
        }
    }
}

