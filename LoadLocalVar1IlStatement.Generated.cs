
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVar1IlStatement.Generated.cs                                    *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 21 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load local var1".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadLocalVar1IlStatement : IlStatement
    {
        public LoadLocalVar1IlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldloc.1"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

