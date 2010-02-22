
/*****************************************************************************
 *                                                                           *
 *  TailPrefixOpcode.Generated.cs                                            *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "tail prefix prefix".                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class TailPrefixOpcode : PrefixOpcode
    {
        public TailPrefixOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x14; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override string AssemblerName
        {
            get { return "tail."; }
        }
    }
}

