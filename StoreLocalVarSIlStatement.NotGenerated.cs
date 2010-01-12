
/*****************************************************************************
 *                                                                           *
 *  StoreLocalVarSIlStatement.NotGenerated.cs                                *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "store local var s".                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreLocalVarSIlStatement : IlStatement, ILocalVarContainerIlStatement
    {
        private byte _localVarNumber;
        public byte LocalVarNumber
        {
            get { return _localVarNumber; }
            set { _localVarNumber = value; }
        }

        private LocalVar _localVar;
        public LocalVar LocalVar
        {
            get { return _localVar; }
            set { _localVar = value; }
        }


        public override void ProcessOpcode(DisassemblyManager disassemblyManager, Opcode opcode)
        {
            throw new NotImplementedException();
            LocalVarNumber = extraBytes[0];
        }

    }
}

