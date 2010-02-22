
/*****************************************************************************
 *                                                                           *
 *  InitializeObjectIlStatement.NotGenerated.cs                              *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents an "initialize object".                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class InitializeObjectIlStatement : IlStatement, ITypeTokenContainerIlStatement
    {
        private Type _type;
        public Type Type
        {
            get { return _type; }
            set { _type = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            Type = disassemblyManager.ResolveType(opcode.GetExtraBytes());
        }
    }
}

