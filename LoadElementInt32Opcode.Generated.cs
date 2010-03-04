
/*****************************************************************************
 *                                                                           *
 *  LoadElementInt32Opcode.Generated.cs                                      *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load element int32".                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadElementInt32Opcode : Opcode
    {
        public LoadElementInt32Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x94; }
        }
        public override string AssemblerName
        {
            get { return "ldelem.i4"; }
        }
    }
}

