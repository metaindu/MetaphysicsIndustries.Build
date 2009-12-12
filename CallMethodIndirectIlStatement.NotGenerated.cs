
/*****************************************************************************
 *                                                                           *
 *  CallMethodIndirectIlStatement.NotGenerated.cs                            *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "call method indirect".                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class CallMethodIndirectIlStatement : IlStatement
    {
        public override void ProcessExtraBytes(byte[] extraBytes, DisassemblyManager disassemblyManager)
        {
            throw new NotImplementedException();
        }

        public override int StackItemsPopped
        {
            get { throw new NotImplementedException(); }
        }
        public override int StackItemsPushed
        {
            get { throw new NotImplementedException(); }
        }

    }
}

