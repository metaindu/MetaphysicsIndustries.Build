
/*****************************************************************************
 *                                                                           *
 *  AddOverflowUnsignedOpcode.Generated.cs                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents an "add overflow unsigned".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class AddOverflowUnsignedOpcode : Opcode
    {
        public AddOverflowUnsignedOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0xD7; }
        }
        public override string AssemblerName
        {
            get { return "add.ovf.un"; }
        }
    }
}

