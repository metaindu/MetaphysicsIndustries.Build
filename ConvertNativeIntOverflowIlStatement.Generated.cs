
/*****************************************************************************
 *                                                                           *
 *  ConvertNativeIntOverflowIlStatement.Generated.cs                         *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 22 December 2009                                         *
 *                                                                           *
 *   A class that represents a "convert native int overflow".                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertNativeIntOverflowIlStatement : IlStatement
    {
        public ConvertNativeIntOverflowIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "conv.ovf.i"; }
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

