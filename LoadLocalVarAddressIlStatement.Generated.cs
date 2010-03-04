
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVarAddressIlStatement.Generated.cs                              *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 2 March 2010                                             *
 *                                                                           *
 *   A class that represents a "load local var address".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadLocalVarAddressIlStatement : IlStatement
    {
        public LoadLocalVarAddressIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "ldloca"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

