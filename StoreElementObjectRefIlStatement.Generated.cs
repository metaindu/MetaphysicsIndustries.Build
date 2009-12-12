
/*****************************************************************************
 *                                                                           *
 *  StoreElementObjectRefIlStatement.Generated.cs                            *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "store element object ref".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementObjectRefIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0xA2; }
        }
        public override string AssemblerName
        {
            get { return "stelem.ref"; }
        }
        public override int StackItemsPopped
        {
            get { return 3; }
        }
    }
}

