
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectInt8Opcode.Generated.cs                                      *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load indirect int8".                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIndirectInt8Opcode : Opcode
    {
        public LoadIndirectInt8Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x46; }
        }
        public override string AssemblerName
        {
            get { return "ldind.i1"; }
        }
    }
}

