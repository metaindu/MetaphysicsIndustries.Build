
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstantIlStatement.NotGenerated.cs                        *
 *  18 September 2007                                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstantIlStatement : IlStatement
    {
        private long _value;
        public virtual long Value
        {
            get { return _value; }
            set { _value = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            if (opcode is LoadIntNumericConstantM1Opcode)
            {
                Value = -1;
            }
            else if (opcode is LoadIntNumericConstant0Opcode)
            {
                Value = 0;
            }
            else if (opcode is LoadIntNumericConstant1Opcode)
            {
                Value = 1;
            }
            else if (opcode is LoadIntNumericConstant2Opcode)
            {
                Value = 2;
            }
            else if (opcode is LoadIntNumericConstant3Opcode)
            {
                Value = 3;
            }
            else if (opcode is LoadIntNumericConstant4Opcode)
            {
                Value = 4;
            }
            else if (opcode is LoadIntNumericConstant5Opcode)
            {
                Value = 5;
            }
            else if (opcode is LoadIntNumericConstant6Opcode)
            {
                Value = 6;
            }
            else if (opcode is LoadIntNumericConstant7Opcode)
            {
                Value = 7;
            }
            else if (opcode is LoadIntNumericConstant8Opcode)
            {
                Value = 8;
            }
            else if (opcode is LoadIntNumericConstantS8Opcode)
            {
                Value = (sbyte)opcode.GetExtraByte(0);
            }
            else if (opcode is LoadIntNumericConstantS32Opcode)
            {
                Value = BitConverter.ToInt32(opcode.GetExtraBytes(), 0);
            }
            else if (opcode is LoadIntNumericConstantS64Opcode)
            {
                Value = BitConverter.ToInt64(opcode.GetExtraBytes(), 0);
            }
            else
            {
                throw new InvalidOperationException("Unknown opcode: " + opcode.GetType().FullName);
            }
        }
    }
}
