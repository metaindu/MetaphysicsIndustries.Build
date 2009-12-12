
/*****************************************************************************
 *                                                                           *
 *  LoadNullIlStatement.Generated.cs                                         *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load null".                                  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadNullIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x14; }
        }
        public override string AssemblerName
        {
            get { return "ldnull"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

