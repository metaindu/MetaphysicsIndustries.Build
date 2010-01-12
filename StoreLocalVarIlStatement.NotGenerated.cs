
/*****************************************************************************
 *                                                                           *
 *  StoreLocalVarIlStatement.NotGenerated.cs                                 *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "store local var".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreLocalVarIlStatement : IlStatement, ILocalVarContainerIlStatement
    {
        private LocalVar _localVar;
        public LocalVar LocalVar
        {
            get { return _localVar; }
            set { _localVar = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            int localVarNumber;

            if (opcode is StoreLocalVar0Opcode)
            {
                localVarNumber = 0;
            }
            else if (opcode is StoreLocalVar1Opcode)
            {
                localVarNumber = 1;
            }
            else if (opcode is StoreLocalVar2Opcode)
            {
                localVarNumber = 2;
            }
            else if (opcode is StoreLocalVar3Opcode)
            {
                localVarNumber = 3;
            }
            else if (opcode is StoreLocalVarSOpcode)
            {
                localVarNumber = opcode.GetExtraBytes()[0];
            }
            else if (opcode is StoreLocalVarOpcode)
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

