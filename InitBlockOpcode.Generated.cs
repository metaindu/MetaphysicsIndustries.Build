
/*****************************************************************************
 *                                                                           *
 *  InitBlockOpcode.Generated.cs                                             *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents an "init block".                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class InitBlockOpcode : Opcode
    {
        public InitBlockOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x18; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override string AssemblerName
        {
            get { return "initblk"; }
        }
    }
}

