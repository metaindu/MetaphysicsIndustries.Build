
/*****************************************************************************
 *                                                                           *
 *  CompareGreaterOpcode.Generated.cs                                        *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "compare greater".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CompareGreaterOpcode : Opcode
    {
        public CompareGreaterOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x02; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override string AssemblerName
        {
            get { return "cgt"; }
        }
    }
}

