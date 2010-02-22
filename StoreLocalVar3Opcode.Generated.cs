
/*****************************************************************************
 *                                                                           *
 *  StoreLocalVar3Opcode.Generated.cs                                        *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "store local var3".                           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreLocalVar3Opcode : Opcode
    {
        public StoreLocalVar3Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x0D; }
        }
        public override string AssemblerName
        {
            get { return "stloc.3"; }
        }
    }
}

