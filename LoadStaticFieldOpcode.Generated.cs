
/*****************************************************************************
 *                                                                           *
 *  LoadStaticFieldOpcode.Generated.cs                                       *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load static field".                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadStaticFieldOpcode : Opcode
    {
        public LoadStaticFieldOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x7E; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "ldsfld"; }
        }
    }
}

