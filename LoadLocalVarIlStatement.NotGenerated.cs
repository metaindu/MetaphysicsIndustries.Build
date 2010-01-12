
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVarIlStatement.NotGenerated.cs                                  *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load local var".                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadLocalVarIlStatement : IlStatement, ILocalVarContainerIlStatement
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

            if (opcode is LoadLocalVar0Opcode)
            {
                localVarNumber = 0;
            }
            else if (opcode is LoadLocalVar1Opcode)
            {
                localVarNumber = 1;
            }
            else if (opcode is LoadLocalVar2Opcode)
            {
                localVarNumber = 2;
            }
            else if (opcode is LoadLocalVar3Opcode)
            {
                localVarNumber = 3;
            }
            else if (opcode is LoadLocalVarSOpcode)
            {
                localVarNumber = opcode.GetExtraBytes()[0];
            }
            else if (opcode is LoadLocalVarOpcode)
            {
                localVarNumber = BitConverter.ToUInt16(opcode.GetExtraBytes(), 0);
            }
            else
            {
                throw new NotImplementedException();
            }

            LocalVar = disassemblyManager.LocalVars[localVarNumber];
        }
    }
}

