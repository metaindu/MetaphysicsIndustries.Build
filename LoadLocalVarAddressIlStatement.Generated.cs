
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVarAddressIlStatement.Generated.cs                              *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load local var address".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadLocalVarAddressIlStatement : IlStatement
    {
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
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

