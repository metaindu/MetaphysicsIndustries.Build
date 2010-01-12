
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstantS8IlStatement.NotGenerated.cs                      *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load int numeric constant s8".               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstantS8IlStatement : IlStatement
    {
        private sbyte _value;
        public sbyte Value
        {
            get { return _value; }
            set { _value = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            Value = (sbyte)opcode.GetExtraBytes()[0];
        }
    }
}

