
/*****************************************************************************
 *                                                                           *
 *  UnalignedPrefixIlStatement.Generated.cs                                  *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents an "unaligned prefix prefix".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class UnalignedPrefixIlStatement : PrefixIlStatement
    {
        public override byte IlByte
        {
            get { return 0x12; }
        }
        public override bool IsExtended
        {
            get { return true; }
        }
        public override int ExtraByteCount
        {
            get { return 1; }
        }
        public override string AssemblerName
        {
            get { return "unaligned."; }
        }
    }
}

