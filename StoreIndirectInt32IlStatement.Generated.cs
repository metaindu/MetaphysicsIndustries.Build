
/*****************************************************************************
 *                                                                           *
 *  StoreIndirectInt32IlStatement.Generated.cs                               *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "store indirect int32".                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreIndirectInt32IlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x54; }
        }
        public override string AssemblerName
        {
            get { return "stind.i4"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
    }
}

