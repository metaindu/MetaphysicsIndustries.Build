
/*****************************************************************************
 *                                                                           *
 *  CopyBlockOpcode.Generated.cs                                             *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "copy block".                                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CopyBlockOpcode : Opcode
    {
        public CopyBlockOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x17; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override string AssemblerName
        {
            get { return "cpblk"; }
        }
    }
}

