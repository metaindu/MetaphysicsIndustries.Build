
/*****************************************************************************
 *                                                                           *
 *  CompareGreaterUnsignedOpcode.Generated.cs                                *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "compare greater unsigned".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CompareGreaterUnsignedOpcode : Opcode
    {
        public CompareGreaterUnsignedOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x03; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override string AssemblerName
        {
            get { return "cgt.un"; }
        }
    }
}

