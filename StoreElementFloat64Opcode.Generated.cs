
/*****************************************************************************
 *                                                                           *
 *  StoreElementFloat64Opcode.Generated.cs                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "store element float64".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementFloat64Opcode : Opcode
    {
        public StoreElementFloat64Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xA1; }
        }
        public override string AssemblerName
        {
            get { return "stelem.r8"; }
        }
    }
}

