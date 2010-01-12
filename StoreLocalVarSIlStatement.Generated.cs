
/*****************************************************************************
 *                                                                           *
 *  StoreLocalVarSIlStatement.Generated.cs                                   *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "store local var s".                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreLocalVarSIlStatement : IlStatement
    {
        public StoreLocalVarSIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "stloc.s"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
    }
}

