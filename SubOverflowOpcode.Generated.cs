
/*****************************************************************************
 *                                                                           *
 *  SubOverflowOpcode.Generated.cs                                           *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "sub overflow".                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class SubOverflowOpcode : Opcode
    {
        public SubOverflowOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xDA; }
        }
        public override string AssemblerName
        {
            get { return "sub.ovf"; }
        }
    }
}

