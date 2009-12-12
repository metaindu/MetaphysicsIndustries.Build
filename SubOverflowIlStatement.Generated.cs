
/*****************************************************************************
 *                                                                           *
 *  SubOverflowIlStatement.Generated.cs                                      *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "sub overflow".                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class SubOverflowIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0xDA; }
        }
        public override string AssemblerName
        {
            get { return "sub.ovf"; }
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

