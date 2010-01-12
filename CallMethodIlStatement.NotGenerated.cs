
/*****************************************************************************
 *                                                                           *
 *  CallMethodIlStatement.NotGenerated.cs                                    *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "call method".                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CallMethodIlStatement : IlStatement, IMethodTokenContainerIlStatement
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

        public override int StackItemsPopped
        {
            get
            {
                if (Method == null)
                {
                    return 0;
                }

                int count = Method.Parameters.Count;

                if (Method.IsValueTypeConstructor)
                {
                    count++;
                }

                if (!(Method is Constructor) && !Method.IsStatic)
                {
                    count++;
                }

                return count;
            }
        }
        public override int StackItemsPushed
        {
            get { return (Method == null ? 0 : (Method.ReturnType == null || Method.ReturnType == SystemTypes.Void ? 0 : 1)); }
        }

    }
}

