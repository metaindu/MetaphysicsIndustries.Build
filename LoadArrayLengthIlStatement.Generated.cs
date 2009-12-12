
/*****************************************************************************
 *                                                                           *
 *  LoadArrayLengthIlStatement.Generated.cs                                  *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load array length".                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArrayLengthIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x8E; }
        }
        public override string AssemblerName
        {
            get { return "ldlen"; }
        }
        public override int StackItemsPopped
        {
            get { return 1; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

