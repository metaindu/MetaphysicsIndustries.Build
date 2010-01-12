
/*****************************************************************************
 *                                                                           *
 *  RethrowOpcode.Generated.cs                                               *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "rethrow".                                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class RethrowOpcode : Opcode
    {
        public RethrowOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x1A; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override string AssemblerName
        {
            get { return "rethrow"; }
        }
    }
}

