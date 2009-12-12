
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentIlStatement.NotGenerated.cs                                  *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load argument".                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgumentIlStatement : IlStatement
    {
        private ushort _argumentNumber;
        public ushort ArgumentNumber
        {
            get { return _argumentNumber; }
            set { _argumentNumber = value; }
        }

        public override void ProcessExtraBytes(byte[] extraBytes, DisassemblyManager disassemblyManager)
        {
            ArgumentNumber = BitConverter.ToUInt16(extraBytes, 0);
        }
    }
}

