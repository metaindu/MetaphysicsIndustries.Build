
/*****************************************************************************
 *                                                                           *
 *  StoreElementInt16Opcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "store element int16".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementInt16Opcode : Opcode
    {
        public StoreElementInt16Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x9D; }
        }
        public override string AssemblerName
        {
            get { return "stelem.i2"; }
        }
    }
}

