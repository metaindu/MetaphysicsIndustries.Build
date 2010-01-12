
/*****************************************************************************
 *                                                                           *
 *  LoadStaticFieldAddressIlStatement.NotGenerated.cs                        *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load static field address".                  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadStaticFieldAddressIlStatement : IlStatement, IFieldTokenContainerIlStatement
    {
        private Field _field;
        public Field Field
        {
            get { return _field; }
            set { _field = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            Field = disassemblyManager.ResolveField(opcode.GetExtraBytes());
        }
    }
}

