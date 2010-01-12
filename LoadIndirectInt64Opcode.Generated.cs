
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectInt64Opcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load indirect int64".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIndirectInt64Opcode : Opcode
    {
        public LoadIndirectInt64Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x4C; }
        }
        public override string AssemblerName
        {
            get { return "ldind.i8"; }
        }
    }
}

