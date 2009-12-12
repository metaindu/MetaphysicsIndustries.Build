
/*****************************************************************************
 *                                                                           *
 *  LoadStaticFieldIlStatement.Generated.cs                                  *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load static field".                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadStaticFieldIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x7E; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "ldsfld"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

