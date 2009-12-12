
/*****************************************************************************
 *                                                                           *
 *  StoreElementInt16IlStatement.Generated.cs                                *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "store element int16".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementInt16IlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x9D; }
        }
        public override string AssemblerName
        {
            get { return "stelem.i2"; }
        }
        public override int StackItemsPopped
        {
            get { return 3; }
        }
    }
}

