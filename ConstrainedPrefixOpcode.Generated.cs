
/*****************************************************************************
 *                                                                           *
 *  ConstrainedPrefixOpcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "constrained prefix prefix".                  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConstrainedPrefixOpcode : PrefixOpcode
    {
        public ConstrainedPrefixOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x16; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "constrained."; }
        }
    }
}

