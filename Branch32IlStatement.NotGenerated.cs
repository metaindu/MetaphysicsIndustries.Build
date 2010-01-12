
/*****************************************************************************
 *                                                                           *
 *  Branch32IlStatement.NotGenerated.cs                                      *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "branch32".                                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class Branch32IlStatement : BranchIlStatement
    {
        public override void ProcessExtraBytes(byte[] extraBytes, DisassemblyManager disassemblyManager)
        {
            int offset = BitConverter.ToInt32(extraBytes, 0);
            int currentLocation = disassemblyManager.ByteOffsetsByStatement[this];

            throw new NotImplementedException();

            //int size = TotalInstructionSize;
            //int targetLocation = currentLocation + size + offset;

            //Target = disassemblyManager.StatementsByByteOffset[targetLocation];
        }
    }
}

