
/*****************************************************************************
 *                                                                           *
 *  SwitchIlStatement.Generated.cs                                           *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "switch".                                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class SwitchIlStatement : IlStatement
    {
        public SwitchIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "switch"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
    }
}

