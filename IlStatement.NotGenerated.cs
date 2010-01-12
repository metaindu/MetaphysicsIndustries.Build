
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
    public abstract partial class IlStatement : ProjectElement//, IDisposable//, ISerializable
    {
        static IlStatement()
        {
            RegisterOpcodeConversions();
        }

        public IlStatement()
        {
        }

        //public IlStatement(byte byte1, byte byte2)
        //{
        //    Init(byte1,byte2);
        //}

        //protected virtual void Init(byte byte1, byte byte2)
        //{
        //}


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

        //public virtual int ExtraByteCount
        //{
        //    get
        //    {
        //        return 0;
        //    }
        //}
        //public virtual bool IsExtended
        //{
        //    get
        //    {
        //        return false;
        //    }
        //}
        //public virtual byte ExtendedByte
        //{
        //    get
        //    {
        //        return 0xFE;
        //    }
        //}
        //public abstract byte IlByte
        //{
        //    get;
        //}

        public virtual string AssemblerName
        {
            get { return this.GetType().Name.Replace("IlStatement", string.Empty); }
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

        //public delegate int DecodeExtraByteCount(byte byte1, byte byte2);
        //public delegate IlStatement Decode(byte byte1, byte byte2, DisassemblyManager disassemblyManager, byte[] extraBytes);

        public static readonly byte ExtendedByte = 0xFE;

        private static Dictionary<byte, System.Type> _ilStatementTypes = new Dictionary<byte, System.Type>();
        private static Dictionary<byte, System.Type> _extendedIlStatementTypes = new Dictionary<byte, System.Type>();

        //private static Dictionary<byte, DecodeExtraByteCount> _extraByteCountDecoders = new Dictionary<byte, DecodeExtraByteCount>();
        //private static Dictionary<byte, DecodeExtraByteCount> _extendedExtraByteCountDecoders = new Dictionary<byte, DecodeExtraByteCount>();
        //private static Dictionary<byte, Decode> _decoders = new Dictionary<byte, Decode>();
        //private static Dictionary<byte, Decode> _extendedDecoders = new Dictionary<byte, Decode>();

        public static void RegisterExtendedIlStatementType<T>(byte ilByte)
            where T : IlStatement
        {
            _extendedIlStatementTypes.Add(ilByte, typeof(T));
        }
        public static void RegisterIlStatementType<T>(byte ilByte)
            where T : IlStatement
        {
            _ilStatementTypes.Add(ilByte, typeof(T));
        }

        //public static int DecodeExtraByteCount(byte byte1, byte byte2)
        //{
        //    System.Type type = DecodeIlStatementType(byte1, byte2);

        //    int extraByteCount = (int)type.InvokeMember("DecodeExtraByteCount", BindingFlags.InvokeMethod | BindingFlags.Static | BindingFlags.FlattenHierarchy, null, null, new object[2] { byte1, byte2 });
        //    return extraByteCount;
        //}

        //public static IlStatement DecodeIlStatement(byte byte1, byte byte2)
        //{
        //    System.Type type = DecodeIlStatementType(byte1, byte2);

        //    return (IlStatement)type.InvokeMember(null, BindingFlags.CreateInstance, null, null, new object[0]);
        //}

        //private static System.Type DecodeIlStatementType(byte byte1, byte byte2)
        //{
        //    System.Type type;
        //    if (byte1 == 0xFE)
        //    {
        //        //extended
        //        type = _extendedIlStatementTypes[byte2];
        //    }
        //    else
        //    {
        //        type = _ilStatementTypes[byte1];
        //    }
        //    return type;
        //}

        //public virtual void Decode(DisassemblyManager disassemblyManager, byte byte1, byte byte2, byte[] extraBytes)
        //{
        //}

        public virtual void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
        }

        //public virtual int TotalInstructionSize
        //{
        //    get { return 1 + (IsExtended ? 1 : 0) + ExtraByteCount; }
        //}

        private static Dictionary<System.Type, System.Type> _conversions = new Dictionary<System.Type, System.Type>();

        public static void RegisterOpcodeConversion<TOpcode, TIlStatement>()
            where TOpcode : Opcode
            where TIlStatement : IlStatement
        {
            _conversions[typeof(TOpcode)] = typeof(TIlStatement);
        }

        public static IlStatement Convert(Opcode op)
        {
            System.Type ilstType = _conversions[op.GetType()];

            IlStatement ilst = (IlStatement)ilstType.InvokeMember(null, BindingFlags.CreateInstance, null, null, new object[0]);

            return ilst;
        }
    }
}