
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstant1IlStatement.Generated.cs                          *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load int numeric constant1".                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstant1IlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x17; }
        }
        public override string AssemblerName
        {
            get { return "ldc.i4.1"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

