
/*****************************************************************************
 *                                                                           *
 *  LoadElementUInt32Opcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load element u int32".                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadElementUInt32Opcode : Opcode
    {
        public LoadElementUInt32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x95; }
        }
        public override string AssemblerName
        {
            get { return "ldelem.u4"; }
        }
    }
}

