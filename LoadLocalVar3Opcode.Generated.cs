
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVar3Opcode.Generated.cs                                         *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load local var3".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadLocalVar3Opcode : Opcode
    {
        public LoadLocalVar3Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x09; }
        }
        public override string AssemblerName
        {
            get { return "ldloc.3"; }
        }
    }
}

