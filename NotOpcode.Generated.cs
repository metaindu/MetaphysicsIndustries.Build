
/*****************************************************************************
 *                                                                           *
 *  NotOpcode.Generated.cs                                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "not".                                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class NotOpcode : Opcode
    {
        public NotOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x66; }
        }
        public override string AssemblerName
        {
            get { return "not"; }
        }
    }
}

