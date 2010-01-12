
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstant6Opcode.Generated.cs                               *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load int numeric constant6".                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstant6Opcode : Opcode
    {
        public LoadIntNumericConstant6Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x1C; }
        }
        public override string AssemblerName
        {
            get { return "ldc.i4.6"; }
        }
    }
}

