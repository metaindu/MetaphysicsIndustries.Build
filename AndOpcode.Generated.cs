
/*****************************************************************************
 *                                                                           *
 *  AndOpcode.Generated.cs                                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents an "and".                                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class AndOpcode : Opcode
    {
        public AndOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x5F; }
        }
        public override string AssemblerName
        {
            get { return "and"; }
        }
    }
}

