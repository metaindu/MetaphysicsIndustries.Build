
/*****************************************************************************
 *                                                                           *
 *  ConvertUInt64OverflowUnisgnedIlStatement.Generated.cs                    *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "convert u int64 overflow unisgned".          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ConvertUInt64OverflowUnisgnedIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x89; }
        }
        public override string AssemblerName
        {
            get { return "conv.ovf.u8.un"; }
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

