
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVar2Opcode.Generated.cs                                         *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load local var2".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadLocalVar2Opcode : Opcode
    {
        public LoadLocalVar2Opcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x08; }
        }
        public override string AssemblerName
        {
            get { return "ldloc.2"; }
        }
    }
}

