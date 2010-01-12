
/*****************************************************************************
 *                                                                           *
 *  LoadStringIlStatement.NotGenerated.cs                                    *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load string".                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadStringIlStatement : IlStatement
    {
        private string _value;
        public string Value
        {
            get { return _value; }
            set { _value = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            Value = disassemblyManager.ResolveString(opcode.GetExtraBytes());
        }
    }
}

