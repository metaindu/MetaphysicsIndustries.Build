
/*****************************************************************************
 *                                                                           *
 *  StoreLocalVar1IlStatement.Generated.cs                                   *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "store local var1".                           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreLocalVar1IlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x0B; }
        }
        public override string AssemblerName
        {
            get { return "stloc.1"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
    }
}

