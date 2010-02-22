
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectObjectRefOpcode.Generated.cs                                 *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load indirect object ref".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIndirectObjectRefOpcode : Opcode
    {
        public LoadIndirectObjectRefOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x50; }
        }
        public override string AssemblerName
        {
            get { return "ldind.ref"; }
        }
    }
}

