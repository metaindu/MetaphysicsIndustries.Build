
/*****************************************************************************
 *                                                                           *
 *  LoadFloat64NumericConstantIlStatement.NotGenerated.cs                    *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load float64 numeric constant".              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadFloat64NumericConstantIlStatement : IlStatement
    {
        private double _value;

        public double Value
        {
            get { return _value; }
            set { _value = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            Value = BitConverter.ToDouble(opcode.GetExtraBytes(), 0);
        }
    }
}

