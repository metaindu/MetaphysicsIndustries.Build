
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentAddressIlStatement.NotGenerated.cs                           *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load argument address".                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgumentAddressIlStatement : IlStatement, IParameterContainerIlStatement
    {
        private Parameter _parameter;
        public Parameter Parameter
        {
            get { return _parameter; }
            set { _parameter = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            int argumentNumber;

            if (opcode is LoadArgumentAddressSOpcode)
            {
                argumentNumber = opcode.GetExtraBytes()[0];
            }
            else if (opcode is LoadArgumentAddressOpcode)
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
                //placeholder for accesses to "this"
                parameter = LoadArgumentIlStatement.ThisParameter;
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



        //from LoadArgumentAddressSIlStatement:

        //private byte _argumentNumber;
        //public byte ArgumentNumber
        //{
        //    get { return _argumentNumber; }
        //    set { _argumentNumber = value; }
        //}

        //public override void ProcessExtraBytes(byte[] extraBytes, DisassemblyManager disassemblyManager)
        //{
        //    ArgumentNumber = extraBytes[0];
        //}

        //#region IArgumentContainerIlStatement Members

        //ushort IArgumentContainerIlStatement.ArgumentNumber
        //{
        //    get { return ArgumentNumber; }
        //}

        //#endregion
    }
}

