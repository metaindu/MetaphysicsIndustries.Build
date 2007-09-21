
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstantIlStatement.NotGenerated.cs                        *
 *  18 September 2007                                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
    public partial class LoadIntNumericConstantIlStatement : IlStatement
    {
        public override byte[] GetExtraBytes(CilRenderingManager man)
        {
            if (Value <= 8 && Value >= -1)
            {
                return new byte[] { };
            }
            else if (Value <= sbyte.MaxValue && Value >= sbyte.MinValue)
            {
                return man.RenderInt8((int)Value);
            }
            else if (Value <= int.MaxValue && Value >= int.MinValue)
            {
                return man.RenderInt32((int)Value);
            }
            else
            {
                return man.RenderInt64(Value);
            };
        }

        public override byte IlByte
        {
            get
            {
                if (Value == -1)
                {
                    return 0x15;
                }
                else if (Value == 0)
                {
                    return 0x16;
                }
                else if (Value == 1)
                {
                    return 0x17;
                }
                else if (Value == 2)
                {
                    return 0x18;
                }
                else if (Value == 3)
                {
                    return 0x19;
                }
                else if (Value == 4)
                {
                    return 0x1A;
                }
                else if (Value == 5)
                {
                    return 0x1B;
                }
                else if (Value == 6)
                {
                    return 0x1C;
                }
                else if (Value == 7)
                {
                    return 0x1D;
                }
                else if (Value == 8)
                {
                    return 0x1E;
                }
                else if (Value <= sbyte.MaxValue && Value >= sbyte.MinValue)
                {
                    return 0x1F;
                }
                else if (Value <= int.MaxValue && Value >= int.MinValue)
                {
                    return 0x20;
                }
                else
                {
                    return 0x21;
                };
            }
        }
    }
}
