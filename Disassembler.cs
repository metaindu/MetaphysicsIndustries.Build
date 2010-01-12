
/*****************************************************************************
 *                                                                           *
 *  Disassembler.cs                                                          *
 *  7 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  This class disassembles compiled CIL code into an array of IlStatement   *
 *    objects.                                                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace MetaphysicsIndustries.Build
{
    public class Disassembler
    {
        public Opcode[] Disassemble(byte[] ilBytes)
        {
            List<Opcode> opcodes = new List<Opcode>();

            int i;
            int j;

            //List<IlStatement> statements = new List<IlStatement>();
            //Dictionary<int, IlStatement> statementsByByteOffset = new Dictionary<int, IlStatement>();
            //Dictionary<IlStatement, int> byteOffsetsByStatement = new Dictionary<IlStatement, int>();
            Dictionary<IlStatement, byte[]> extraBytesByStatement = new Dictionary<IlStatement, byte[]>();

            byte[] extraBytes;

            for (i = 0; i < ilBytes.Length; i++)
            {
                byte byte1 = ilBytes[i];
                byte byte2;
                Opcode op;
                int extraByteCount;

                bool isExtended = (byte1 == 0xFE);

                if (i == ilBytes.Length - 1)
                {
                    if (isExtended)
                    {
                        throw new InvalidOperationException("Not enough bytes to complete an extended CIL instruction.");
                    }
                    byte2 = 0;
                }
                else
                {
                    byte2 = ilBytes[i + 1];
                }

                op = Opcode.DecodeOpcode(byte1, byte2);
                extraByteCount = op.ExtraByteCount;// Opcode.DecodeExtraByteCount(byte1, byte2);

                opcodes.Add(op);

                if (isExtended)
                {
                    i++;
                }

                if (op is SwitchOpcode)
                {
                    //switch statements have variable ExtraByteCount

                    SwitchOpcode sw = (SwitchOpcode)op;

                    extraBytes = new byte[4];
                    extraBytes[0] = ilBytes[i + 1];
                    extraBytes[1] = ilBytes[i + 2];
                    extraBytes[2] = ilBytes[i + 3];
                    extraBytes[3] = ilBytes[i + 4];

                    uint targetCount = BitConverter.ToUInt32(extraBytes, 0);
                    if ((4 * (int)targetCount + 4) < 0 || (4 * (long)targetCount + 4) > int.MaxValue)
                    {
                        //actually, this may be unnecessary
                        //check the CIL docs to see if switch can have more than 65535 jump targets
                        throw new InvalidOperationException("The switch statement has too many jump targets.");
                    }

                    extraByteCount = 4 * (int)targetCount + 4;
                }

                if (extraByteCount > ilBytes.Length - i - 1)
                {
                    throw new InvalidOperationException("Not enough bytes to complete a CIL instruction with extra bytes.");
                }

                extraBytes = new byte[extraByteCount];
                for (j = 0; j < extraByteCount; j++, i++)
                {
                    extraBytes[j] = ilBytes[i + 1];
                }

                op.SetExtraBytes(extraBytes);
            }

            return opcodes.ToArray();
        }

        public IlStatement[] Disassemble(MethodInfo methodInfo)
        {
            DisassemblyManager man = null;

            return Disassemble(methodInfo, out man);
        }
        public IlStatement[] Disassemble(MethodInfo methodInfo, out DisassemblyManager disassemblyManager)
        {
            Opcode[] opcodes = Disassemble(methodInfo.GetMethodBody().GetILAsByteArray());

            return Disassemble(methodInfo, opcodes, out disassemblyManager);
        }
        public IlStatement[] Disassemble(MethodInfo methodInfo, Opcode[] opcodes)
        {
            DisassemblyManager man = null;

            return Disassemble(methodInfo, opcodes, out man);
        }
        public IlStatement[] Disassemble(MethodInfo methodInfo, Opcode[] opcodes, out DisassemblyManager disassemblyManager)
        {
            MethodBody methodBody = methodInfo.GetMethodBody();
            DisassemblyManager man = new DisassemblyManager(methodInfo);

            byte[] ilBytes = methodBody.GetILAsByteArray();

            int i;
            int j;

            //List<IlStatement> statements = new List<IlStatement>();
            //Dictionary<int, IlStatement> statementsByByteOffset = new Dictionary<int, IlStatement>();
            //Dictionary<IlStatement, int> byteOffsetsByStatement = new Dictionary<IlStatement, int>();
            Dictionary<IlStatement, byte[]> extraBytesByStatement = new Dictionary<IlStatement, byte[]>();

            byte[] extraBytes;

            int k = 0;

            Dictionary<Opcode, IlStatement> matchup1 = new Dictionary<Opcode, IlStatement>();
            Dictionary<IlStatement, Opcode> matchup2 = new Dictionary<IlStatement, Opcode>();

            //for (i = 0; i < ilBytes.Length; i++)
            foreach (Opcode op in opcodes)
            {
                IlStatement st = IlStatement.Convert(op);
                matchup1[op] = st;
                matchup2[st] = op;

                man.IlStatements.Add(st);
                man.StatementsByByteOffset[k] = st;
                man.ByteOffsetsByStatement[st] = k;

                k += op.TotalInstructionSize;
            }

            //connect prefixes here
            for (i = 0; i < man.IlStatements.Count; i++)
            {
                IlStatement ilst = man.IlStatements[i];
                if (ilst is PrefixIlStatement)
                {
                    if (i == man.IlStatements.Count - 1)
                    {
                        throw new InvalidOperationException("A prefix was given as the last instruction");
                    }

                    if (ilst is ConstrainedPrefixIlStatement)
                    {
                        //next instruction has to be a call of some kind, i forget which exactly
                    }

                    (ilst as PrefixIlStatement).IlStatement = man.IlStatements[i + 1];
                    //remove?
                }
            }

            k = 0;
            foreach (Opcode op in opcodes)
            {
                matchup1[op].ProcessOpcode(op, man);
                k++;
            }


            disassemblyManager = man;

            return man.IlStatements.ToArray();
        }

        public static string RenderOpcodes(Opcode[] opcodes)
        {
            int k = 0;

            StringBuilder sb = new StringBuilder();

            foreach (Opcode op in opcodes)
            {

                sb.AppendFormat(RenderOpcode(op, k));
                sb.AppendLine();
                k += op.TotalInstructionSize;
            }

            return sb.ToString();
        }

        public static string RenderOpcode(Opcode op, int offset)
        {
            return string.Format(
                            " IL_{0,X4}: {1,-12} {2}", 
                            offset, 
                            op.AssemblerName, 
                            BitConverter.ToString(op.GetExtraBytes()));
        }

        public static string RenderDisassembly(DisassemblyManager man)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(RenderDisassemblyHeader(man));
            sb.Append(RenderDisassemblyBody(man));
            sb.Append(RenderDisassemblyFooter(man));

            string content = sb.ToString();

            return content;
        }

        public static string RenderDisassemblyHeader(DisassemblyManager man)
        {
            int i;
            MethodBase methodBase = man.MethodBase;
            StringBuilder sb = new StringBuilder();

            byte[] ilBytes = methodBase.GetMethodBody().GetILAsByteArray();

            sb.AppendLine(".method");
            sb.AppendFormat("        {0}(", methodBase.Name);

            bool first = true;
            string indent = new string(' ', 9 + methodBase.Name.Length);

            foreach (Parameter p in man.Parameters)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    sb.Append(",");
                    sb.AppendLine();
                    sb.Append(indent);
                }
                sb.AppendFormat("{0} {1}", RenderTypeName(p.Type), p.Name);
            }
            sb.AppendLine(") cil managed");
            sb.AppendLine("{");
            sb.AppendFormat("  .param [{0}]", man.Parameters.Count);
            sb.AppendLine();
            //attributes
            sb.AppendFormat("  // Code size {0,9} (0x{1})", ilBytes.Length, ilBytes.Length.ToString("x"));
            sb.AppendLine();

            int maxstack = 0;
            int stackCount = 0;
            for (i = 0; i < man.IlStatements.Count; i++)
            {
                IlStatement il = man.IlStatements[i];
                stackCount += il.StackItemsPushed - il.StackItemsPopped;
                if (stackCount > maxstack)
                {
                    maxstack = stackCount;
                }
            }

            sb.AppendFormat("  .maxstack  {0}", maxstack);
            sb.AppendLine();
            sb.Append("  .locals init (");
            first = true;
            for (i = 0; i < man.LocalVars.Count; i++)
            {
                LocalVar lv = man.LocalVars[i];
                if (first)
                {
                    first = false;
                }
                else
                {
                    sb.Append(",");
                    sb.AppendLine();
                    sb.Append("           ");
                }
                sb.AppendFormat("[{0}] {1} {2}", i, RenderTypeName(lv.Type), lv.Name);
            }
            sb.AppendLine(")");

            return sb.ToString();
        }

        public static string RenderDisassemblyFooter(DisassemblyManager man)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("} // end of method DisassemblerTestMethodContainerClass::TestMethod");//, methodInfo.DeclaringType.Name, methodInfo.Name);
            sb.AppendLine();
            sb.AppendLine();

            return sb.ToString();
        }


        public static string RenderDisassemblyBody(DisassemblyManager man)
        {
            int i;
            //int stackCount = 0;

            StringBuilder sb = new StringBuilder();

            for (i = 0; i < man.IlStatements.Count; i++)
            {
                IlStatement st = man.IlStatements[i];
                sb.Append("  IL_");
                sb.Append(man.ByteOffsetsByStatement[st].ToString("x4"));

                sb.Append(":  ");

                RenderDisassemblyStatement(man, sb, st, true, true);

                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static void RenderDisassemblyStatement(DisassemblyManager man, StringBuilder sb, IlStatement st, bool newLines, bool tabs)
        {
            if (tabs)
            {
                sb.AppendFormat("{0,-10} ", st.AssemblerName);
            }
            else
            {
                sb.AppendFormat("{0} ", st.AssemblerName);
            }

            //stackCount += st.StackItemsPushed-st.StackItemsPopped;
            //sb.AppendFormat("Stack = {0,3} {1,3} {2,3} {3,3} ", st.StackItemsPopped, st.StackItemsPushed, st.StackItemsPushed - st.StackItemsPopped, stackCount);

            if (st is BranchIlStatement)
            {
                //sb.Append(new string(' ', 11 - st.AssemblerName.Length));
                int target = man.ByteOffsetsByStatement[((BranchIlStatement)st).Target];

                sb.Append("IL_");
                sb.Append(target.ToString("x4"));
                //sb.Append(" ");
            }
            else if (st is LoadStringIlStatement)
            {
                //sb.Append(new string(' ', 11 - st.AssemblerName.Length));
                string escape = Regex.Replace((st as LoadStringIlStatement).Value, "([\\\\\\\"?])", EscapeString);
                sb.AppendFormat("\"{0}\"", escape);
            }
            else if (st is IParameterContainerIlStatement)
            {
                Parameter p = ((IParameterContainerIlStatement)st).Parameter;

                sb.AppendFormat("{0}", p.Name);
            }
            else if (st is ILocalVarContainerIlStatement)
            {
                //sb.Append(new string(' ', 11 - st.AssemblerName.Length));

                LocalVar localVar = ((ILocalVarContainerIlStatement)st).LocalVar;

                sb.AppendFormat("{0}", localVar.Name);
            }
            else if (st is IMethodTokenContainerIlStatement)
            {
                //sb.Append(new string(' ', 11 - st.AssemblerName.Length));
                Method method = ((IMethodTokenContainerIlStatement)st).Method;

                int linelen = 23;

                if (method.IsStatic)
                {
                    sb.Append("static");
                    linelen += 6;
                }
                else
                {
                    sb.Append("instance");
                    linelen += 8;
                }
                sb.Append(" ");
                string s = RenderTypeName(method.ReturnType);
                sb.Append(s);
                linelen += s.Length;
                sb.Append(" ");
                s = RenderTypeName2(method.ParentType);
                sb.Append(s);
                linelen += s.Length;
                sb.Append("::");
                linelen += 4;
                if (method is Constructor)
                {
                    sb.Append(".ctor");
                    linelen += 5;
                }
                else
                {
                    sb.Append(method.Name);
                    linelen += method.Name.Length;
                }
                sb.Append("(");
                linelen += 1;
                bool first = true;
                string indent;
                indent = new string(' ', linelen);
                foreach (Parameter p in method.Parameters)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        sb.Append(",");
                        if (newLines)
                        {
                            sb.AppendLine();
                            sb.Append(indent);
                        }
                        else
                        {
                            sb.Append(" ");
                        }
                    }
                    sb.Append(RenderTypeName(p.Type));
                }
                sb.Append(")");
            }
            else if (st is IFieldTokenContainerIlStatement)
            {
                //sb.Append(new string(' ', 11 - st.AssemblerName.Length));

                Field field = (st as IFieldTokenContainerIlStatement).Field;

                sb.AppendFormat("{0} {1}::{2}", RenderTypeName(field.FieldType), RenderTypeName2(field.ParentType), field.Name);
            }
            else if (st is ITypeTokenContainerIlStatement)
            {
                //sb.Append(new string(' ', 11 - st.AssemblerName.Length));

                sb.Append(RenderTypeName2((st as ITypeTokenContainerIlStatement).Type));
            }
            else if (st is LoadIntNumericConstantIlStatement)
            {
                sb.Append((st as LoadIntNumericConstantIlStatement).Value);
            }
            else if (st is LoadFloat32NumericConstantIlStatement)
            {
                sb.Append((st as LoadFloat32NumericConstantIlStatement).Value);
            }
            else if (st is LoadFloat64NumericConstantIlStatement)
            {
                sb.Append((st as LoadFloat64NumericConstantIlStatement).Value);
            }
            else
            {
                //sb.Append("        ");
            }

            //if (st.IsExtended)
            //{
            //    sb.Append(st.ExtendedByte.ToString("X2"));
            //    sb.Append("-");
            //}
            //sb.Append(st.IlByte.ToString("X2"));
            //if (st.ExtraByteCount > 0)
            //{
            //    sb.Append("-");
            //    sb.Append(BitConverter.ToString(extraBytesByStatement[st]));
            //}
        }

        private static string EscapeString(Match match)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char ch in match.Captures[0].Value)
            {
                byte x = (byte)ch;

                //if (x > 255)
                //{
                //    sb.Append("\\");
                //    sb.Append((x & 0xc000) >> 14);
                //    sb.Append((x & 0x3800) >> 11);
                //    sb.Append((x & 0x0700) >> 8);
                //}
                sb.Append("\\");
                //sb.Append((x & 0xc0) >> 6);
                //sb.Append((x & 0x38) >> 3);
                //sb.Append((x & 0x07) >> 0);
                sb.Append(ch.ToString());
            }

            return sb.ToString();
        }

        private static string RenderTypeName(Type type)
        {
            if (type == null)
            {
                return "void";
            }
            else if (type is ArrayOfType)
            {
                return string.Format("{0}[]", RenderTypeName((type as ArrayOfType).ElementType));
            }
            else if (type == SystemTypes.Single)
            {
                return "float32";
            }
            else if (type == SystemTypes.Double)
            {
                return "float64";
            }
            else if (type.IsPrimitive || type == SystemTypes.String || type == SystemTypes.Void|| type == SystemTypes.Object)
            {
                return type.Name.ToLower();
            }
            else if (string.IsNullOrEmpty(type.NamespaceName))
            {
                return type.Name;
            }
            else
            {
                string prefix;

                if (type is Class)
                {
                    prefix = "class";
                }
                else if (type is Interface)
                {
                    prefix = "interface";
                }
                else if (type is Struct)
                {
                    prefix = "valuetype";
                }
                else if (type is EnumType)
                {
                    prefix = "enum";
                }
                else
                {
                    throw new InvalidOperationException("Unknown kind");
                }

                return string.Format("{0} {1}", prefix, RenderTypeName2(type));
            }
        }
        private static string RenderTypeName2(Type type)
        {
            string assembly = string.Empty;

            if (type is ISystemType)
            {
                assembly = string.Format("[{0}]", (type as ISystemType).InternalType.Assembly.GetName().Name);
            }

            return string.Format("{0}{1}.{2}", assembly, type.NamespaceName, type.Name);
        }



    }
}
