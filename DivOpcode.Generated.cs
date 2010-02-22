
/*****************************************************************************
 *                                                                           *
 *  DivOpcode.Generated.cs                                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "div".                                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class DivOpcode : Opcode
    {
        public DivOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x5B; }
        }
        public override string AssemblerName
        {
            get { return "div"; }
        }
    }
}

