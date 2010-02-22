
/*****************************************************************************
 *                                                                           *
 *  LoadFloat64NumericConstantIlStatement.Generated.cs                       *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "load float64 numeric constant".              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadFloat64NumericConstantIlStatement : IlStatement
    {
        public LoadFloat64NumericConstantIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldc.r8"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

