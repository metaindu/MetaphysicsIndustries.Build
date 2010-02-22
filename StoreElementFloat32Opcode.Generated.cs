
/*****************************************************************************
 *                                                                           *
 *  StoreElementFloat32Opcode.Generated.cs                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "store element float32".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementFloat32Opcode : Opcode
    {
        public StoreElementFloat32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xA0; }
        }
        public override string AssemblerName
        {
            get { return "stelem.r4"; }
        }
    }
}

