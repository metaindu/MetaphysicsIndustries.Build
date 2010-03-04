
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVarAddressOpcode.Generated.cs                                   *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load local var address".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadLocalVarAddressOpcode : Opcode
    {
        public LoadLocalVarAddressOpcode()
        {
        }

        public override byte IlByte
        {
            get { return 0x0D; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override int ExtraByteCount
        {
            get { return 2; }
        }
        public override string AssemblerName
        {
            get { return "ldloca"; }
        }
    }
}

