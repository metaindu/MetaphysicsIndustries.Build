
/*****************************************************************************
 *                                                                           *
 *  CompareEqualOpcode.Generated.cs                                          *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "compare equal".                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CompareEqualOpcode : Opcode
    {
        public CompareEqualOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x01; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override string AssemblerName
        {
            get { return "ceq"; }
        }
    }
}

