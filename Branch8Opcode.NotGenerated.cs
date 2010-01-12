
/*****************************************************************************
 *                                                                           *
 *  Branch8Opcode.Generated.cs                                               *
 *  16 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  Date Generated: 17 December 2009                                         *
 *                                                                           *
 *   A class that represents a "branch8 branch".                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class Branch8Opcode : BranchOpcode
    {
        private sbyte _offset;
        public sbyte Offset
        {
            get { return _offset; }
        }

        public override void SetExtraBytes(byte[] value)
        {
            _offset = (sbyte)value[0];

            base.SetExtraBytes(value);
        }
    }
}

