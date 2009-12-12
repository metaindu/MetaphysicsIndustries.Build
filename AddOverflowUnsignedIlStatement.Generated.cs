
/*****************************************************************************
 *                                                                           *
 *  AddOverflowUnsignedIlStatement.Generated.cs                              *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents an "add overflow unsigned".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class AddOverflowUnsignedIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0xD7; }
        }
        public override string AssemblerName
        {
            get { return "add.ovf.un"; }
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

