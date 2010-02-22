
/*****************************************************************************
 *                                                                           *
 *  SwitchOpcode.NotGenerated.cs                                             *
 *  18 February 2010                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2010 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "switch".                                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class SwitchOpcode : Opcode
    {
        public override int ExtraByteCount
        {
            get
            {
                //4 bytes for the number of jump targets 
                //4 bytes for each jump target

                //the extra byte count for a switch statement is awkward 
                //because a switch basically has two sets of extra bytes,
                //one contingent upon the other. That's why this property
                //doesn't just return a literal.

                return GetExtraBytes().Length;
            }
        }

        //NOTE: CLI spec, partition 3, says that the target count for a 
        //      switch is a 32-bit unsigned integer. However, that many
        //      jump targets would result in a method of astronomical 
        //      size. Since it's all but impossible that we'll ever 
        //      encounter such a thing, we're just going to say it's a 
        //      signed int and pretend.

        private int _targetCount;
        public int TargetCount
        {
            get { return _targetCount; }
        }

        public override void SetExtraBytes(byte[] value)
        {
            base.SetExtraBytes(value);

            if (value == null || value.Length < 4)
            {
                _targetCount = 0;
            }
            else
            {
                _targetCount = BitConverter.ToInt32(value, 0);
            }
        }
    }
}

