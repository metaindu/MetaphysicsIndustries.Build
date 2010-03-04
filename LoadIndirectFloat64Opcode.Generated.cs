
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectFloat64Opcode.Generated.cs                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load indirect float64".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIndirectFloat64Opcode : Opcode
    {
        public LoadIndirectFloat64Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x4F; }
        }
        public override string AssemblerName
        {
            get { return "ldind.r8"; }
        }
    }
}

