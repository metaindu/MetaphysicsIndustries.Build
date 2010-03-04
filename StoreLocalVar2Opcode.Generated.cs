
/*****************************************************************************
 *                                                                           *
 *  StoreLocalVar2Opcode.Generated.cs                                        *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "store local var2".                           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreLocalVar2Opcode : Opcode
    {
        public StoreLocalVar2Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x0C; }
        }
        public override string AssemblerName
        {
            get { return "stloc.2"; }
        }
    }
}

