
/*****************************************************************************
 *                                                                           *
 *  StoreElementIlStatement.Generated.cs                                     *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 22 December 2009                                         *
 *                                                                           *
 *   A class that represents a "store element".                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementIlStatement : IlStatement
    {
        public StoreElementIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "stelem"; }
        }
        public override int StackItemsPopped
        {
            get { return 3; }
        }
    }
}

