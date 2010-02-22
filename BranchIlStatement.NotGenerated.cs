
/*****************************************************************************
 *                                                                           *
 *  BranchIlStatement.NotGenerated.cs                                        *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  The abstract base class for all branch instructions. Provides the Target *
 *    property. This class is further divided into the 32-bit and 8-bit      *
 *    variations, which each process the extra bytes in the correct way.     *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
    public abstract partial class BranchIlStatement : IlStatement
    {
        private IlStatement _target;
        public IlStatement Target
        {
            get { return _target; }
            set { _target = value; }
        }

        //public override void ProcessExtraBytes(byte[] extraBytes, DisassemblyManager disassemblyManager)
        //{
        //    int offset = BitConverter.ToInt32(extraBytes, 0);
        //    int currentLocation = disassemblyManager.ByteOffsetsByStatement[this];

        //    throw new NotImplementedException();

        //    //int size = TotalInstructionSize;
        //    //int targetLocation = currentLocation + size + offset;

        //    //Target = disassemblyManager.StatementsByByteOffset[targetLocation];
        //}
        //public override void ProcessExtraBytes(byte[] extraBytes, DisassemblyManager disassemblyManager)
        //{
        //    sbyte offset = (sbyte)extraBytes[0];
        //    int currentLocation = disassemblyManager.ByteOffsetsByStatement[this];

        //    throw new NotImplementedException();

        //    //int size = TotalInstructionSize;
        //    //int targetLocation = currentLocation + size + offset;

        //    //Target = disassemblyManager.StatementsByByteOffset[targetLocation];
        //}

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            int offset;

            if (opcode is Branch8Opcode)
            {
                offset = (sbyte)opcode.GetExtraBytes()[0];

            }
            else if (opcode is Branch32Opcode)
            {
                offset = BitConverter.ToInt32(opcode.GetExtraBytes(), 0);
            }
            else
            {
                throw new InvalidOperationException("Unknown opcode: " + opcode.GetType().FullName);
            }


            int currentLocation = disassemblyManager.ByteOffsetsByStatement[this];
            int size = opcode.TotalInstructionSize;
            int targetLocation = currentLocation + size + offset;



            Target = disassemblyManager.StatementsByByteOffset[targetLocation];
        }
    }
}
