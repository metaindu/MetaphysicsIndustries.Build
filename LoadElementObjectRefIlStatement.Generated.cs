
/*****************************************************************************
 *                                                                           *
 *  LoadElementObjectRefIlStatement.Generated.cs                             *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load element object ref".                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadElementObjectRefIlStatement : IlStatement
    {
        public LoadElementObjectRefIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldelem.ref"; }
        }
        public override int StackItemsPopped
        {
            get { return 2; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

