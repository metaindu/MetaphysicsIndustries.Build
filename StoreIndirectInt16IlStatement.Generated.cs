
/*****************************************************************************
 *                                                                           *
 *  StoreIndirectInt16IlStatement.Generated.cs                               *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "store indirect int16".                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreIndirectInt16IlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x53; }
        }
        public override string AssemblerName
        {
            get { return "stind.i2"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
    }
}

