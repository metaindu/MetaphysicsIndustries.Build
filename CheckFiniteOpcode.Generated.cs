
/*****************************************************************************
 *                                                                           *
 *  CheckFiniteOpcode.Generated.cs                                           *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "check finite".                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CheckFiniteOpcode : Opcode
    {
        public CheckFiniteOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xC3; }
        }
        public override string AssemblerName
        {
            get { return "ckfinite"; }
        }
    }
}

