
/*****************************************************************************
 *                                                                           *
 *  LoadArgument3Opcode.Generated.cs                                         *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load argument3".                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgument3Opcode : Opcode
    {
        public LoadArgument3Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x05; }
        }
        public override string AssemblerName
        {
            get { return "ldarg.3"; }
        }
    }
}

