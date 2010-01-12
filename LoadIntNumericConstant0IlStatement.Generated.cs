
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstant0IlStatement.Generated.cs                          *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load int numeric constant0".                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstant0IlStatement : IlStatement
    {
        public LoadIntNumericConstant0IlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldc.i4.0"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

