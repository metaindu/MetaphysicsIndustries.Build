
/*****************************************************************************
 *                                                                           *
 *  StoreElementFloat32IlStatement.Generated.cs                              *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "store element float32".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreElementFloat32IlStatement : IlStatement
    {
        public StoreElementFloat32IlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "stelem.r4"; }
        }
        public override int StackItemsPopped
        {
            get { return 3; }
        }
    }
}

