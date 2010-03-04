
/*****************************************************************************
 *                                                                           *
 *  LeaveIlStatement.Generated.cs                                            *
 *  8 February 2010                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2010 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "leave".                                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LeaveIlStatement : IlStatement
    {
        public LeaveIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "leave"; }
        }
        public override int StackItemsPopped
        {
            get { return -1; }
        }
    }
}

