
/*****************************************************************************
 *                                                                           *
 *  IlStatement.NotGenerated.cs                                              *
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
    public abstract partial class IlStatement : ProjectElement, IDisposable//, ISerializable
    {
        public virtual Byte[] GetBytes(CilRenderingManager man)
        {
            if (GetHasExtraBytes(man))
            {
                List<byte> bytes = new List<byte>();
                if (GetIsExtended(man))
                {
                    bytes.Add(ExtendedByte);
                }

                bytes.Add(GetIlByte(man));
                bytes.AddRange(GetExtraBytes(man));
                return bytes.ToArray();
            }
            else
            {
                if (IsExtended)
                {
                    return new byte[] { ExtendedByte, GetIlByte(man) };
                }
                else
                {
                    return new byte[] { GetIlByte(man) };
                }
            }
        }

        public virtual bool GetHasExtraBytes(CilRenderingManager man)
        {
            return HasExtraBytes;
        }

        public virtual byte GetIlByte(CilRenderingManager man)
        {
            return IlByte;
        }


        public virtual byte[] GetExtraBytes(CilRenderingManager man)
        {
            return new byte[] { 0x00 };
        }

        public virtual bool GetIsExtended(CilRenderingManager man)
        {
            return IsExtended;
        }

        public virtual bool HasExtraBytes
        {
            get
            {
                return false;
            }
        }
        public virtual bool IsExtended
        {
            get
            {
                return false;
            }
        }
        public virtual byte ExtendedByte
        {
            get
            {
                return 0xFE;
            }
        }
        public abstract byte IlByte
        {
            get;
        }

        public override Project ParentProject
        {
            get { throw new Exception("The method or operation is not implemented."); }
            //set { throw new NotImplementedException(); }
        }
    }
}