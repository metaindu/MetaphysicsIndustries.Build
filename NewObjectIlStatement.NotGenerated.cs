
/*****************************************************************************
 *                                                                           *
 *  NewObjectIlStatement.NotGenerated.cs                                     *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "new object".                                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class NewObjectIlStatement : IlStatement, IMethodTokenContainerIlStatement
    {
        private Constructor _ctor;

        public Constructor Ctor
        {
            get { return _ctor; }
            set { _ctor = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            Ctor = (Constructor)disassemblyManager.ResolveMethod(opcode.GetExtraBytes());
        }

        #region IMethodTokenContainerIlStatement Members

        Method IMethodTokenContainerIlStatement.Method
        {
            get { return Ctor; }
        }

        #endregion

        public override int StackItemsPopped
        {
            get { return (Ctor == null ? 0 : Ctor.Parameters.Count); }
        }
    }
}

