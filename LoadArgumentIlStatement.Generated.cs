
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentIlStatement.Generated.cs                                     *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load argument".                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgumentIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x09; }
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
            get { return "ldarg"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

