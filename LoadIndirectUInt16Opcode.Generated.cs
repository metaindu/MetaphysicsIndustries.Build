
/*****************************************************************************
 *                                                                           *
 *  LoadIndirectUInt16Opcode.Generated.cs                                    *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load indirect u int16".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIndirectUInt16Opcode : Opcode
    {
        public LoadIndirectUInt16Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x49; }
        }
        public override string AssemblerName
        {
            get { return "ldind.u2"; }
        }
    }
}

