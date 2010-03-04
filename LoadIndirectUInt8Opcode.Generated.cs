
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectUInt8Opcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load indirect u int8".                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIndirectUInt8Opcode : Opcode
    {
        public LoadIndirectUInt8Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x47; }
        }
        public override string AssemblerName
        {
            get { return "ldind.u1"; }
        }
    }
}

