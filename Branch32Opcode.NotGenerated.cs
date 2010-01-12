
/*****************************************************************************
 *                                                                           *
 *  Branch32Opcode.Generated.cs                                              *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 17 December 2009                                         *
 *                                                                           *
 *   A class that represents a "branch32 branch".                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class Branch32Opcode : BranchOpcode
    {
        private int _offset;
        public int Offset
        {
            get { return _offset; }
        }

        public override void SetExtraBytes(byte[] value)
        {
            _offset = BitConverter.ToInt32(value, 0);

            base.SetExtraBytes(value);
        }
    }
}

