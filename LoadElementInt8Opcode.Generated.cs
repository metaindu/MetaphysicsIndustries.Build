
/*****************************************************************************
 *                                                                           *
 *  LoadElementInt8Opcode.Generated.cs                                       *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load element int8".                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadElementInt8Opcode : Opcode
    {
        public LoadElementInt8Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x90; }
        }
        public override string AssemblerName
        {
            get { return "ldelem.i1"; }
        }
    }
}

