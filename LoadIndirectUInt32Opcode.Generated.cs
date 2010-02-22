
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectUInt32Opcode.Generated.cs                                    *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load indirect u int32".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIndirectUInt32Opcode : Opcode
    {
        public LoadIndirectUInt32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x4B; }
        }
        public override string AssemblerName
        {
            get { return "ldind.u4"; }
        }
    }
}

