
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentOpcode.Generated.cs                                          *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load argument".                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgumentOpcode : Opcode
    {
        public LoadArgumentOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x09; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override int ExtraByteCount
        {
            get { return 2; }
        }
        public override string AssemblerName
        {
            get { return "ldarg"; }
        }
    }
}

