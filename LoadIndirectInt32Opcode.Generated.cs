
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectInt32Opcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load indirect int32".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIndirectInt32Opcode : Opcode
    {
        public LoadIndirectInt32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x4A; }
        }
        public override string AssemblerName
        {
            get { return "ldind.i4"; }
        }
    }
}

