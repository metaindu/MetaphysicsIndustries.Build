
/*****************************************************************************
 *                                                                           *
 *  StoreIndirectInt8Opcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "store indirect int8".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreIndirectInt8Opcode : Opcode
    {
        public StoreIndirectInt8Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x52; }
        }
        public override string AssemblerName
        {
            get { return "stind.i1"; }
        }
    }
}

