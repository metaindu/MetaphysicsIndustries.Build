
/*****************************************************************************
 *                                                                           *
 *  LoadMethodPointerIlStatement.NotGenerated.cs                             *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load method pointer".                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadMethodPointerIlStatement : IlStatement
    {
        private Method _method;
        public Method Method
        {
            get { return _method; }
            set { _method = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            Method = disassemblyManager.ResolveMethod(opcode.GetExtraBytes());
        }
    }
}

