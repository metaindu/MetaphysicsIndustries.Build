
/*****************************************************************************
 *                                                                           *
 *  ShiftRightUnsignedOpcode.Generated.cs                                    *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "shift right unsigned".                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ShiftRightUnsignedOpcode : Opcode
    {
        public ShiftRightUnsignedOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x64; }
        }
        public override string AssemblerName
        {
            get { return "shr.un"; }
        }
    }
}

