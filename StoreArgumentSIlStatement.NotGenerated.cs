
/*****************************************************************************
 *                                                                           *
 *  StoreArgumentSIlStatement.NotGenerated.cs                                *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "store argument s".                           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class StoreArgumentSIlStatement : IlStatement, IArgumentContainerIlStatement
    {
        private byte _argumentNumber;
        public byte ArgumentNumber
        {
            get { return _argumentNumber; }
            set { _argumentNumber = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            ArgumentNumber = opcode.GetExtraBytes()[0];
        }

        #region IArgumentContainerIlStatement Members

        ushort IArgumentContainerIlStatement.ArgumentNumber
        {
            get { return ArgumentNumber; }
        }

        #endregion
    }
}

