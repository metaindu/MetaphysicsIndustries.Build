
/*****************************************************************************
 *                                                                           *
 *  StoreElementInt64IlStatement.Generated.cs                                *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "store element int64".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementInt64IlStatement : IlStatement
    {
        public StoreElementInt64IlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "stelem.i8"; }
        }
        public override int StackItemsPopped
        {
            get { return 3; }
        }
    }
}

