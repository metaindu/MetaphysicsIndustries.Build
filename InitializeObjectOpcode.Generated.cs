
/*****************************************************************************
 *                                                                           *
 *  InitializeObjectOpcode.Generated.cs                                      *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents an "initialize object".                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class InitializeObjectOpcode : Opcode
    {
        public InitializeObjectOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x15; }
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
            get { return "initobj"; }
        }
    }
}

