
/*****************************************************************************
 *                                                                           *
 *  LeaveOpcode.Generated.cs                                                 *
 *  8 February 2010                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2010 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "leave branch32".                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LeaveOpcode : Branch32Opcode
    {
        public LeaveOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xDD; }
        }
        public override string AssemblerName
        {
            get { return "leave"; }
        }
    }
}

