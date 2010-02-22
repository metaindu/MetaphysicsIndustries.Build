
/*****************************************************************************
 *                                                                           *
 *  LoadVirtualMethodPointerOpcode.Generated.cs                              *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load virtual method pointer".                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadVirtualMethodPointerOpcode : Opcode
    {
        public LoadVirtualMethodPointerOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x07; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "ldvirtftn"; }
        }
    }
}

