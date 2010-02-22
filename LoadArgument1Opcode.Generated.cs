
/*****************************************************************************
 *                                                                           *
 *  LoadArgument1Opcode.Generated.cs                                         *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load argument1".                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgument1Opcode : Opcode
    {
        public LoadArgument1Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x03; }
        }
        public override string AssemblerName
        {
            get { return "ldarg.1"; }
        }
    }
}

