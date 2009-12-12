
/*****************************************************************************
 *                                                                           *
 *  LoadFloat32NumericConstantIlStatement.Generated.cs                       *
 *  12 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *  Date Generated: 10 December 2009                                         *
 *                                                                           *
 *   A class that represents a "load float32 numeric constant".              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadFloat32NumericConstantIlStatement : IlStatement
    {
        public override byte IlByte
        {
            get { return 0x22; }
        }
        public override int ExtraByteCount
        {
            get { return 4; }
        }
        public override string AssemblerName
        {
            get { return "ldc.r4"; }
        }
        public override int StackItemsPushed
        {
            get { return 1; }
        }
    }
}

