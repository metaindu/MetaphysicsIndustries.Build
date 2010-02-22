
/*****************************************************************************
 *                                                                           *
 *  AddOpcode.Generated.cs                                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents an "add".                                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class AddOpcode : Opcode
    {
        public AddOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x58; }
        }
        public override string AssemblerName
        {
            get { return "add"; }
        }
    }
}

