using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class CilRenderingManager
    {
        public CilRenderingManager(Project project)
        {
            _project = project;
        }

        public Byte[] GetToken(Type type)
        {
            return null;
        }

        public Byte[] GetToken(Method method)
        {
            return null;
        }

        public Byte[] GetToken(Field field)
        {
            return null;
        }

        public Byte[] GetToken(string str)
        {
            return null;
        }

        public int GetStatementLocation(IlStatement statement)
        {
            throw new ArgumentException("Unknown statement object");
        }

        private Project _project;
        public Project Project
        {
            get { return _project; }
        }




        //replace these with BitConverter
        public Byte[] RenderInt8(Int32 value)
        {
            return RenderInt8((SByte)(value & 0xFF));
        }

        public Byte[] RenderInt8(SByte value)
        {
            return new Byte[] { (byte)value };
        }

        public Byte[] RenderInt16(Int32 value)
        {
            return RenderInt16((Int16)(value & 0xFFFF));
        }

        public Byte[] RenderInt16(Int16 value)
        {
            return new Byte[]   {
                                    (byte)((value & 0xFF00) >> 8), 
                                    (byte)((value & 0xFF  )     )
                                };
        }

        public Byte[] RenderInt32(Int32 value)
        {
            return new Byte[]   {
                                    (byte)((value & 0xFF000000) >> 24),
                                    (byte)((value & 0xFF0000  ) >> 16),
                                    (byte)((value & 0xFF00    ) >>  8),
                                    (byte)((value & 0xFF      )      )
                                };
        }

        public Byte[] RenderInt64(Int64 value)
        {
            return new Byte[]   {
                                    (byte)((value >> 56) & 0xFF),
                                    (byte)((value >> 48) & 0xFF),
                                    (byte)((value >> 40) & 0xFF),
                                    (byte)((value >> 32) & 0xFF),
                                    (byte)((value >> 24) & 0xFF),
                                    (byte)((value >> 16) & 0xFF),
                                    (byte)((value >>  8) & 0xFF),
                                    (byte)((value >>  0) & 0xFF)
                                };
        }

        public Byte[] RenderUInt8(UInt32 value)
        {
            return RenderUInt8((Byte)(value & 0xFF));
        }

        public Byte[] RenderUInt8(Byte value)
        {
            return new Byte[] { (byte)(value & 0xFF) };
        }

        public Byte[] RenderUInt16(UInt32 value)
        {
            return RenderUInt16((UInt16)(value & 0xFFFF));
        }

        public Byte[] RenderUInt16(UInt16 value)
        {
            return new Byte[]   { 
                                    (byte)((value & 0xFF00) >> 8), 
                                    (byte)((value & 0xFF  )     )
                                };
        }

        public Byte[] RenderUInt32(UInt32 value)
        {
            return new Byte[]   { 
                                    (byte)((value & 0xFF000000) >> 24), 
                                    (byte)((value & 0xFF0000  ) >> 16), 
                                    (byte)((value & 0xFF00    ) >> 8), 
                                    (byte)((value & 0xFF      )     )
                                };
        }

        public Byte[] RenderUInt64(UInt64 value)
        {
            return new Byte[]   {
                                    (byte)((value >> 56) & 0xFF), 
                                    (byte)((value >> 48) & 0xFF), 
                                    (byte)((value >> 40) & 0xFF), 
                                    (byte)((value >> 32) & 0xFF), 
                                    (byte)((value >> 24) & 0xFF), 
                                    (byte)((value >> 16) & 0xFF), 
                                    (byte)((value >>  8) & 0xFF), 
                                    (byte)((value >>  0) & 0xFF) 
                                };
        }

    }
}
