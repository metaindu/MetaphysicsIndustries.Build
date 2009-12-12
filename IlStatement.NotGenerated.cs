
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
using System.Reflection;



namespace MetaphysicsIndustries.Build
{
    public abstract partial class IlStatement : ProjectElement, IDisposable//, ISerializable
    {
        static IlStatement()
        {
            RegisterSubClasses();
        }

        //public virtual Byte[] GetBytes(CilRenderingManager man)
        //{
        //    if (GetHasExtraBytes(man))
        //    {
        //        List<byte> bytes = new List<byte>();
        //        if (GetIsExtended(man))
        //        {
        //            bytes.Add(ExtendedByte);
        //        }

        //        bytes.Add(GetIlByte(man));
        //        bytes.AddRange(GetExtraBytes(man));
        //        return bytes.ToArray();
        //    }
        //    else
        //    {
        //        if (IsExtended)
        //        {
        //            return new byte[] { ExtendedByte, GetIlByte(man) };
        //        }
        //        else
        //        {
        //            return new byte[] { GetIlByte(man) };
        //        }
        //    }
        //}

        //public virtual bool GetHasExtraBytes(CilRenderingManager man)
        //{
        //    return (ExtraByteCount > 0);
        //}

        //public virtual byte GetIlByte(CilRenderingManager man)
        //{
        //    return IlByte;
        //}


        //public virtual byte[] GetExtraBytes(CilRenderingManager man)
        //{
        //    return new byte[] { 0x00 };
        //}

        //public virtual bool GetIsExtended(CilRenderingManager man)
        //{
        //    return IsExtended;
        //}

        public virtual int ExtraByteCount
        {
            get
            {
                return 0;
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

        public virtual string AssemblerName
        {
            get { return string.Empty; }
        }

        public virtual int StackItemsPopped
        {
            get { return 0; }
        }

        public virtual int StackItemsPushed
        {
            get { return 0; }
        }

        public override Project ParentProject
        {
            get { throw new Exception("The method or operation is not implemented."); }
            //set { throw new NotImplementedException(); }
        }


        //registration of sub-classes and decoding of CIL byte stream

        private static Dictionary<byte, System.Type> _ilStatementTypes = new Dictionary<byte, System.Type>();
        private static Dictionary<byte, System.Type> _extendedIlStatementTypes = new Dictionary<byte, System.Type>();

        public static void RegisterIlStatementType<T>()
            where T : IlStatement, new()
        {
            T t = new T();
            if (t.IsExtended)
            {
                _extendedIlStatementTypes.Add(t.IlByte, typeof(T));
            }
            else
            {
                _ilStatementTypes.Add(t.IlByte, typeof(T));
            }
        }

        public static IlStatement DecodeCilBytes(byte byte1, byte byte2)
        {
            System.Type type;
            if (byte1 == 0xFE)
            {
                //extended
                type = _extendedIlStatementTypes[byte2];
            }
            else
            {
                type = _ilStatementTypes[byte1];
            }

            return (IlStatement)type.InvokeMember(null, BindingFlags.CreateInstance, null, null, new object[0]);
        }

        public virtual void ProcessExtraBytes(byte[] extraBytes, DisassemblyManager disassemblyManager)
        {
        }

        public virtual int TotalInstructionSize
        {
            get { return 1 + (IsExtended ? 1 : 0) + ExtraByteCount; }
        }
    }
}