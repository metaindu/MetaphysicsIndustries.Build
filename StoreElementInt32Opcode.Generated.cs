
/*****************************************************************************
 *                                                                           *
 *  StoreElementInt32Opcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "store element int32".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementInt32Opcode : Opcode
    {
        public StoreElementInt32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x9E; }
        }
        public override string AssemblerName
        {
            get { return "stelem.i4"; }
        }
    }
}

