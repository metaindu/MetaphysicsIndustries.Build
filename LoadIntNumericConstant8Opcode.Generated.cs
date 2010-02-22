
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstant8Opcode.Generated.cs                               *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load int numeric constant8".                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstant8Opcode : Opcode
    {
        public LoadIntNumericConstant8Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x1E; }
        }
        public override string AssemblerName
        {
            get { return "ldc.i4.8"; }
        }
    }
}

