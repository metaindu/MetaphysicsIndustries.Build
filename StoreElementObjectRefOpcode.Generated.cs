
/*****************************************************************************
 *                                                                           *
 *  StoreElementObjectRefOpcode.Generated.cs                                 *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "store element object ref".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementObjectRefOpcode : Opcode
    {
        public StoreElementObjectRefOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xA2; }
        }
        public override string AssemblerName
        {
            get { return "stelem.ref"; }
        }
    }
}

