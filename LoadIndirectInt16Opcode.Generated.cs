
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectInt16Opcode.Generated.cs                                     *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load indirect int16".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIndirectInt16Opcode : Opcode
    {
        public LoadIndirectInt16Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x48; }
        }
        public override string AssemblerName
        {
            get { return "ldind.i2"; }
        }
    }
}

