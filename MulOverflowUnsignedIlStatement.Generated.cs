
/*****************************************************************************
 *                                                                           *
 *  MulOverflowUnsignedIlStatement.Generated.cs                              *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "mul overflow unsigned".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class MulOverflowUnsignedIlStatement : IlStatement
    {
        public MulOverflowUnsignedIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "mul.ovf.un"; }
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

