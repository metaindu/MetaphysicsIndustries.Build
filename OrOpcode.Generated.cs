
/*****************************************************************************
 *                                                                           *
 *  OrOpcode.Generated.cs                                                    *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents an "or".                                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class OrOpcode : Opcode
    {
        public OrOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x60; }
        }
        public override string AssemblerName
        {
            get { return "or"; }
        }
    }
}

