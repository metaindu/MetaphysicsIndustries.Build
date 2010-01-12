
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentIlStatement.NotGenerated.cs                                  *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load argument".                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadArgumentIlStatement : IlStatement, IParameterContainerIlStatement
    {

        private static Parameter _thisParameter = new Parameter(SystemTypes.Object, "this");
        public static Parameter ThisParameter
        {
            get { return _thisParameter; }
        }

        //public static int DecodeExtraByteCount(byte byte1, byte byte2)
        //{
        //    if (byte1 == 0xfe && byte2 == 0x09) { return 2; }
        //    if (byte1 == 0x0e) { return 1; }
        //    return 0;
        //}

        //public LoadArgumentIlStatement(Parameter parameter)
        //{
        //    _parameter = parameter;
        //}

        //public override void Decode(DisassemblyManager disassemblyManager, byte byte1, byte byte2, byte[] extraBytes)
        //{
        //    ushort argnum = 0;

        //    switch (byte1)
        //    {
        //        case 0xfe:
        //            if (byte2 != 0x09) { throw new InvalidOperationException("Invalid bytes"); }
        //            argnum = BitConverter.ToUInt16(extraBytes, 0);
        //            break;

        //        case 0x0e: argnum = extraBytes[0]; break;
        //        case 0x02: argnum = 0; break;
        //        case 0x03: argnum = 1; break;
        //        case 0x04: argnum = 2; break;
        //        case 0x05: argnum = 3; break;

        //        default:
        //            throw new InvalidOperationException("Invalid bytes");
        //    }

        //    Parameter parameter;
        //    if (argnum == 0 && !disassemblyManager.MethodBase.IsStatic)
        //    {
        //        //placeholder for accesses to "this"
        //        parameter = LoadArgumentIlStatement.ThisParameter;
        //    }
        //    else if (disassemblyManager.MethodBase.IsStatic)
        //    {
        //        parameter = disassemblyManager.Parameters[argnum];
        //    }
        //    else
        //    {
        //        parameter = disassemblyManager.Parameters[argnum - 1];
        //    }

        //    this.Parameter = parameter;
        //}

        //public void Encode(DisassemblyManager disassemblyManager, out byte byte1, out byte byte2, out byte[] extraBytes)
        //{
        //    if (disassemblyManager == null) { throw new ArgumentNullException("disassemblyManager"); }

        //    if (Parameter == null)
        //    {
        //        throw new InvalidOperationException("The Parameter property cannot be null");
        //    }

        //    ushort argnum;
        //    if (Parameter == LoadArgumentIlStatement.ThisParameter)
        //    {
        //        argnum = 0;
        //    }
        //    else
        //    {
        //        int index = disassemblyManager.Parameters.IndexOf(Parameter);
        //        if (index < 0)
        //        {
        //            throw new InvalidOperationException("The indicated Parameter is not a part of the method signature");
        //        }

        //        argnum = (ushort)index;
        //        if (!disassemblyManager.MethodBase.IsStatic)
        //        {
        //            argnum++;
        //        }
        //    }

        //    byte2 = 0x00;
        //    extraBytes = new byte[0];
        //    if (argnum == 0)
        //    {
        //        byte1 = 0x02;
        //    }
        //    else if (argnum == 1)
        //    {
        //        byte1 = 0x03;
        //    }
        //    else if (argnum == 2)
        //    {
        //        byte1 = 0x04;
        //    }
        //    else if (argnum == 3)
        //    {
        //        byte1=0x05;
        //    }
        //    else if (argnum < 256)
        //    {
        //        byte1 = 0x0e;
        //        extraBytes = new byte[1] { (byte)argnum };
        //    }
        //    else
        //    {
        //        byte1 = 0xFE;
        //        byte2 = 0x09;
        //        extraBytes = BitConverter.GetBytes(argnum);
        //    }
        //}

        //public int GetStackItemsPushed(DisassemblyManager disassemblyManager)
        //{
        //    return 1;
        //}

        //public int GetStackItemsPopped(DisassemblyManager disassemblyManager)
        //{
        //    return 0;
        //}


        //from LoadArgumentSIlStatement:

        //private byte _argumentNumber;
        //public byte ArgumentNumber
        //{
        //    get { return _argumentNumber; }
        //    set { _argumentNumber = value; }
        //}

        private Parameter _parameter;
        public Parameter Parameter
        {
            get { return _parameter; }
            set { _parameter = value; }
        }

        public override void ProcessOpcode(Opcode opcode, DisassemblyManager disassemblyManager)
        {
            int argumentNumber;
            if (opcode is LoadArgument0Opcode)
            {
                argumentNumber = 0;
            }
            else if (opcode is LoadArgument1Opcode)
            {
                argumentNumber = 1;
            }
            else if (opcode is LoadArgument2Opcode)
            {
                argumentNumber = 2;
            }
            else if (opcode is LoadArgument3Opcode)
            {
                argumentNumber = 3;
            }
            else if (opcode is LoadArgumentSOpcode)
            {
                argumentNumber = opcode.GetExtraBytes()[0];
            }
            else if (opcode is LoadArgumentOpcode)
            {
                argumentNumber = BitConverter.ToUInt16(opcode.GetExtraBytes(), 0);
            }
            else
            {
                throw new InvalidOperationException("Unknown opcode: " + opcode.GetType().FullName);
            }

            Parameter parameter;
            if (argumentNumber == 0 && !disassemblyManager.MethodBase.IsStatic)
            {
                //placeholder for accesses to "this"
                parameter = LoadArgumentIlStatement.ThisParameter;
            }
            else if (disassemblyManager.MethodBase.IsStatic)
            {
                parameter = disassemblyManager.Parameters[argumentNumber];
            }
            else
            {
                parameter = disassemblyManager.Parameters[argumentNumber - 1];
            }

            this.Parameter = parameter;
        }
    }
}

