
/*****************************************************************************
 *                                                                           *
 *  StoreLocalVarIlStatement.Generated.cs                                    *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "store local var".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreLocalVarIlStatement : IlStatement
    {
        public StoreLocalVarIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "stloc"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
    }
}

