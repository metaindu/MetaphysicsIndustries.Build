
/*****************************************************************************
 *                                                                           *
 *  PopIlStatement.Generated.cs                                              *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "pop".                                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class PopIlStatement : IlStatement
    {
        public PopIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "pop"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
    }
}

