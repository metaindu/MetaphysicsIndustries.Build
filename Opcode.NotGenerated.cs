using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace MetaphysicsIndustries.Build
{
    public abstract partial class Opcode
    {
        static Opcode()
        {
            RegisterSubClasses();
        }

        public virtual int ExtraByteCount
        {
            get
            {
                //We have to have a separate property for ExtraByteCount, 
                //rather than just using something like ExtraBytes.Length,
                //because we need to know how many extra bytes there are 
                //for a particular instruction before we can extract them
                //from the il byte stream.

                return 0;
            }
        }

        public virtual bool IsExtended
        {
            get { return false; }
        }

        public virtual byte ExtendedByte
        {
            get { return 0xFE; }
        }

        public abstract byte IlByte
        {
            get;
        }

        public virtual string AssemblerName
        {
            get { return string.Empty; }
        }

        private byte[] _extraBytes = new byte[0];

        public virtual byte[] GetExtraBytes()
        {
            return (byte[])_extraBytes.Clone();
        }

        public byte GetExtraByte(int index)
        {
            return _extraBytes[index];
        }

        public virtual void SetExtraBytes(byte[] value)
        {
            if (value == null) { throw new ArgumentNullException("value"); }

            _extraBytes = (byte[])value.Clone();	
        }

        public int TotalInstructionSize
        {
            get { return 1 + (IsExtended ? 1 : 0) + ExtraByteCount; }
        }



        //registration of sub-classes and decoding of CIL byte stream

        //public delegate int DecodeExtraByteCount(byte byte1, byte byte2);
        //public delegate IlStatement Decode(byte byte1, byte byte2, DisassemblyManager disassemblyManager, byte[] extraBytes);

        //public static readonly byte ExtendedByte = 0xFE;

        private static Dictionary<byte, System.Type> _opcodeTypes = new Dictionary<byte, System.Type>();
        private static Dictionary<byte, System.Type> _extendedOpcodeTypes = new Dictionary<byte, System.Type>();

        //private static Dictionary<byte, DecodeExtraByteCount> _extraByteCountDecoders = new Dictionary<byte, DecodeExtraByteCount>();
        //private static Dictionary<byte, DecodeExtraByteCount> _extendedExtraByteCountDecoders = new Dictionary<byte, DecodeExtraByteCount>();
        //private static Dictionary<byte, Decode> _decoders = new Dictionary<byte, Decode>();
        //private static Dictionary<byte, Decode> _extendedDecoders = new Dictionary<byte, Decode>();

        public static void RegisterExtendedOpcodeType<T>(byte ilByte)
            where T : Opcode
        {
            _extendedOpcodeTypes.Add(ilByte, typeof(T));
        }
        public static void RegisterOpcodeType<T>(byte ilByte)
            where T : Opcode
        {
            _opcodeTypes.Add(ilByte, typeof(T));
        }

        //public static int DecodeExtraByteCount(byte byte1, byte byte2)
        //{
        //    System.Type type = DecodeOpcodeType(byte1, byte2);

        //    int extraByteCount = (int)type.InvokeMember("DecodeExtraByteCount", BindingFlags.InvokeMethod | BindingFlags.Static | BindingFlags.FlattenHierarchy, null, null, new object[2] { byte1, byte2 });
        //    return extraByteCount;
        //}

        public static Opcode DecodeOpcode(byte byte1, byte byte2)
        {
            System.Type type = DecodeOpcodeType(byte1, byte2);

            return (Opcode)type.InvokeMember(null, BindingFlags.CreateInstance, null, null, new object[0]);
        }

        private static System.Type DecodeOpcodeType(byte byte1, byte byte2)
        {
            System.Type type;
            if (byte1 == 0xFE)
            {
                //extended
                try
                {
                    type = _extendedOpcodeTypes[byte2];
                }
                catch (KeyNotFoundException ex)
                {
                    System.Diagnostics.Debug.WriteLine(string.Format("Failed to decode extended opcode \"{0:X2} {1:X2}\"", byte1, byte2));
                    throw ex;
                }
            }
            else
            {
                try
                {
                    type = _opcodeTypes[byte1];
                }
                catch (KeyNotFoundException ex)
                {
                    System.Diagnostics.Debug.WriteLine(string.Format("Failed to decode opcode \"{0:X2}\"", byte1));
                    throw ex;
                }
            }
            return type;
        }


    }
}
