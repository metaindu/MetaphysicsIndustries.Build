
/*****************************************************************************
 *                                                                           *
 *  StoreIndirectInt64Opcode.Generated.cs                                    *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "store indirect int64".                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreIndirectInt64Opcode : Opcode
    {
        public StoreIndirectInt64Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x55; }
        }
        public override string AssemblerName
        {
            get { return "stind.i8"; }
        }
    }
}

