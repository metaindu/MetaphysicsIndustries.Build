
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVarAddressIlStatement.NotGenerated.cs                           *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load local var address".                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadLocalVarAddressIlStatement : IlStatement, ILocalVarContainerIlStatement
    {
        //private ushort _localVarNumber;
        //public ushort LocalVarNumber
        //{
        //    get { return _localVarNumber; }
        //    set { _localVarNumber = value; }
        //}

        private LocalVar _localVar;
        public LocalVar LocalVar
        {
            get { return _localVar; }
            set { _localVar = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            int localVarNumber;

            if (opcode is LoadLocalVarAddressSOpcode)
            {
                localVarNumber = opcode.GetExtraBytes()[0];
            }
            else if (opcode is LoadLocalVarAddressOpcode)
            {
                localVarNumber = BitConverter.ToUInt16(opcode.GetExtraBytes(), 0);
            }
            else
            {
                throw new InvalidOperationException("Unknown opcode: " + opcode.GetType().FullName);
            }

            LocalVar = disassemblyManager.LocalVars[localVarNumber];
        }
    }
}

