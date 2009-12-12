
/*****************************************************************************
 *                                                                           *
 *  InitializeObjectIlStatement.Generated.cs                                 *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents an "initialize object".                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class InitializeObjectIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x15; }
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
            get { return "initobj"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
    }
}

