
/*****************************************************************************
 *                                                                           *
 *  ConvertInt32OverflowUnisgnedIlStatement.Generated.cs                     *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "convert int32 overflow unisgned".            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertInt32OverflowUnisgnedIlStatement : IlStatement
    {
        public ConvertInt32OverflowUnisgnedIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "conv.ovf.i4.un"; }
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

