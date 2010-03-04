
/*****************************************************************************
 *                                                                           *
 *  CompareGreaterUnsignedIlStatement.Generated.cs                           *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "compare greater unsigned".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CompareGreaterUnsignedIlStatement : IlStatement
    {
        public CompareGreaterUnsignedIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "cgt.un"; }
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

