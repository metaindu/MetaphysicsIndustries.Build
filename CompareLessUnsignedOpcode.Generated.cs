
/*****************************************************************************
 *                                                                           *
 *  CompareLessUnsignedOpcode.Generated.cs                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "compare less unsigned".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CompareLessUnsignedOpcode : Opcode
    {
        public CompareLessUnsignedOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x05; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override string AssemblerName
        {
            get { return "clt.un"; }
        }
    }
}

