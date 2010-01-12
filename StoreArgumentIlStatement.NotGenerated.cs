
/*****************************************************************************
 *                                                                           *
 *  StoreArgumentIlStatement.NotGenerated.cs                                 *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "store argument".                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreArgumentIlStatement : IlStatement, IParameterContainerIlStatement
    {
        //private ushort _argumentNumber;
        //public ushort ArgumentNumber
        //{
        //    get { return _argumentNumber; }
        //    set { _argumentNumber = value; }
        //}

        private Parameter _parameter;
        public Parameter Parameter
        {
            get { return _parameter; }
            set { _parameter = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            int argumentNumber;

            if (opcode is StoreArgumentSOpcode)
            {
                argumentNumber = opcode.GetExtraByte(0);
            }
            else if (opcode is StoreArgumentOpcode)
            {
                argumentNumber = BitConverter.ToUInt16(opcode.GetExtraBytes(), 0);
            }
            else
            {
                throw new InvalidOperationException("Unknown opcode: " + opcode.GetType().FullName);
            }

            Parameter parameter;
            if (argumentNumber == 0 && !disassemblyManager.MethodBase.IsStatic)
            {
                throw new InvalidOperationException("\"starg\" can't set the instance object.");
            }
            else if (disassemblyManager.MethodBase.IsStatic)
            {
                parameter = disassemblyManager.Parameters[argumentNumber];
            }
            else
            {
                parameter = disassemblyManager.Parameters[argumentNumber - 1];
            }

            this.Parameter = parameter;
        }

    }
}

