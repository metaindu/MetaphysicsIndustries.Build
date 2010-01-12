
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstant3IlStatement.Generated.cs                          *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load int numeric constant3".                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstant3IlStatement : IlStatement
    {
        public LoadIntNumericConstant3IlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldc.i4.3"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

