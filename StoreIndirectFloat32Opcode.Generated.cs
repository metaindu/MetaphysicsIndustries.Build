
/*****************************************************************************
 *                                                                           *
 *  StoreIndirectFloat32Opcode.Generated.cs                                  *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "store indirect float32".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreIndirectFloat32Opcode : Opcode
    {
        public StoreIndirectFloat32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x56; }
        }
        public override string AssemblerName
        {
            get { return "stind.r4"; }
        }
    }
}

