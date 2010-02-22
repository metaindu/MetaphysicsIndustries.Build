
/*****************************************************************************
 *                                                                           *
 *  ReadOnlyPrefixIlStatement.Generated.cs                                   *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 8 February 2010                                          *
 *                                                                           *
 *   A class that represents a "read only prefix prefix".                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class ReadOnlyPrefixIlStatement : PrefixIlStatement
    {
        public ReadOnlyPrefixIlStatement()
        {
        }

        public override string AssemblerName
        {
            get { return "readonly."; }
        }
    }
}

