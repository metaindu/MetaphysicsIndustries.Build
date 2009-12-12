
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentSIlStatement.NotGenerated.cs                                 *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load argument s".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgumentSIlStatement : IlStatement
    {
        private byte _argumentNumber;
        public byte ArgumentNumber
        {
            get { return _argumentNumber; }
            set { _argumentNumber = value; }
        }

        public override void ProcessExtraBytes(byte[] extraBytes, DisassemblyManager disassemblyManager)
        {
            ArgumentNumber = extraBytes[0];
        }
    }
}

