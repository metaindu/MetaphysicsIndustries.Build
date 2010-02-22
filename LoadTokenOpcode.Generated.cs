
/*****************************************************************************
 *                                                                           *
 *  LoadTokenOpcode.Generated.cs                                             *
 *  8 February 2010                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2010 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load token".                                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadTokenOpcode : Opcode
    {
        public LoadTokenOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xD0; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "ldtoken"; }
        }
    }
}

