
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstantS32IlStatement.NotGenerated.cs                     *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load int numeric constant s32".              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstantS32IlStatement : IlStatement
    {
        private int _value;

        public int Value
        {
            get { return _value; }
            set { _value = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            Value = BitConverter.ToInt32(opcode.GetExtraBytes(), 0);
        }
    }
}

