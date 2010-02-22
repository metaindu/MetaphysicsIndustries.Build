
/*****************************************************************************
 *                                                                           *
 *  SwitchIlStatement.NotGenerated.cs                                        *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "switch".                                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class SwitchIlStatement : IlStatement
    {
        //public override int ExtraByteCount
        //{
        //    get { return 4 * (int)TargetCount + 4; }
        //}

        private uint _targetCount;
        public uint TargetCount
        {
            get { return _targetCount; }
            set { _targetCount = value; }
        }

        private List<IlStatement> _targets = new List<IlStatement>();
        public List<IlStatement> Targets
        {
            get { return _targets; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            SwitchOpcode op2 = (SwitchOpcode)opcode;
            byte[] extraBytes = op2.GetExtraBytes();

            int currentLocation = disassemblyManager.ByteOffsetsByStatement[this];
            int size = opcode.TotalInstructionSize;

            Targets.Clear();

            int i;
            for (i = 0; i < op2.TargetCount; i++)
            {
                int offset = BitConverter.ToInt32(extraBytes, 4 * i + 4);
                int targetLocation = currentLocation + size + offset;

                Targets.Add(disassemblyManager.StatementsByByteOffset[targetLocation]);
            }
        }
    }
}

