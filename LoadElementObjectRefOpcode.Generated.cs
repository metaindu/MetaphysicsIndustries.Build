
/*****************************************************************************
 *                                                                           *
 *  LoadElementObjectRefOpcode.Generated.cs                                  *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load element object ref".                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadElementObjectRefOpcode : Opcode
    {
        public LoadElementObjectRefOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x9A; }
        }
        public override string AssemblerName
        {
            get { return "ldelem.ref"; }
        }
    }
}

