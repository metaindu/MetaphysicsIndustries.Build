
/*****************************************************************************
 *                                                                           *
 *  Disassembler.cs                                                          *
 *  7 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  This class disassembles compiled CIL code into an array of IlStatement   *
 *    graph.                                                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Diagnostics;
using System.Text.RegularExpressions;
using MetaphysicsIndustries.Collections;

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

                    //NOTE: CLI spec, partition 3, says that the target count for a 
                    //      switch is a 32-bit unsigned integer. However, that many
                    //      jump targets would result in a method of astronomical 
                    //      size. Since it's all but impossible that we'll ever 
                    //      encounter such a thing, we're just going to say it's a 
                    //      signed int and pretend.

                    int targetCount = BitConverter.ToInt32(extraBytes, 0);

                    extraByteCount = 4 * targetCount + 4;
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

        public IlStatement[] Disassemble(MethodBase methodBase)
        {
            DisassemblyManager man = null;

            return Disassemble(methodBase, out man);
        }
        public IlStatement[] Disassemble(MethodBase methodBase, out DisassemblyManager disassemblyManager)
        {
            MethodBody body = methodBase.GetMethodBody();
            byte[] ilbytes = body.GetILAsByteArray();
            Opcode[] opcodes = Disassemble(ilbytes);

            return Disassemble(methodBase, opcodes, out disassemblyManager);
        }
        public IlStatement[] Disassemble(MethodBase methodBase, Opcode[] opcodes)
        {
            DisassemblyManager man = null;

            return Disassemble(methodBase, opcodes, out man);
        }
        public IlStatement[] Disassemble(MethodBase methodBase, Opcode[] opcodes, out DisassemblyManager disassemblyManager)
        {
            MethodBody methodBody = methodBase.GetMethodBody();
            DisassemblyManager man = new DisassemblyManager(methodBase);

            //byte[] ilBytes = methodBody.GetILAsByteArray();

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

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (KeyValuePair<int, IlStatement> pair in man.StatementsByByteOffset)
            {
                sb.AppendLine(string.Format("{0}, {1}", pair.Key.ToString("X4"), pair.Value.GetType().Name));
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

            foreach (string line in RenderDisassemblyLines(man))
            {
                sb.AppendLine(line);
            }

            return sb.ToString();
        }
        public static string[] RenderDisassemblyLines(DisassemblyManager man)
        {
            List<string> lines = new List<string>();

            lines.AddRange(RenderDisassemblyHeaderLines(man));
            lines.AddRange(RenderDisassemblyBodyLines(man));
            lines.AddRange(RenderDisassemblyFooterLines(man));

            return lines.ToArray();
        }

        public static string RenderDisassemblyHeader(DisassemblyManager man)
        {
            StringBuilder sb = new StringBuilder();
            string[] lines = RenderDisassemblyHeaderLines(man);
            foreach (string line in lines)
            {
                sb.AppendLine(line);
            }

            return sb.ToString();
        }
        public static string[] RenderDisassemblyHeaderLines(DisassemblyManager man)
        {
            int i;
            MethodBase methodBase = man.MethodBase;
            List<string> lines = new List<string>();

            byte[] ilBytes = methodBase.GetMethodBody().GetILAsByteArray();

            lines.Add(".method");

            bool first = true;
            string indent = new string(' ', 9 + methodBase.Name.Length);
            string str = string.Format("        {0}(", methodBase.Name);

            foreach (Parameter p in man.Parameters)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    str += ",";
                    lines.Add(str);
                    str = indent;
                }
                str += string.Format("{0} {1}", RenderTypeName(p.Type), p.Name);
            }
            str += ") cil managed";
            lines.Add(str);
            lines.Add("{");
            lines.Add(string.Format("  .param [{0}]", man.Parameters.Count));
            //attributes
            lines.Add(string.Format("  // Code size {0,9} (0x{1})", ilBytes.Length, ilBytes.Length.ToString("x")));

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

            lines.Add(string.Format("  .maxstack  {0}", maxstack));

            lines.AddRange(RenderDisassemblyLocalsLines(man));

            return lines.ToArray();
        }

        public static string[] RenderDisassemblyLocalsLines(DisassemblyManager man)
        {
            List<string> lines = new List<string>();

            string str = "  .locals init (";

            int i;
            for (i = 0; i < man.LocalVars.Count; i++)
            {
                LocalVar lv = man.LocalVars[i];
                if (i>0)
                {
                    str += ",";
                    lines.Add(str);
                    str = "           ";
                }
                str += string.Format("[{0}] {1} {2}", i, RenderTypeName(lv.Type), lv.Name);
            }
            lines.Add(str + ")");

            return lines.ToArray();
        }

        public static string RenderDisassemblyFooter(DisassemblyManager man)
        {
            StringBuilder sb = new StringBuilder();
            string[] lines = RenderDisassemblyFooterLines(man);
            foreach (string line in lines)
            {
                sb.AppendLine(line);
            }

            return sb.ToString();
        }
        public static string[] RenderDisassemblyFooterLines(DisassemblyManager man)
        {
            return new string[] {
                string.Format("} // end of method {0}::{1}", man.MethodBase.ReflectedType.FullName, man.MethodBase.Name),
                string.Empty,
                string.Empty,
            };
        }

        public static string RenderDisassemblyBody(DisassemblyManager man)
        {
            StringBuilder sb = new StringBuilder();
            string[] lines = RenderDisassemblyBodyLines(man);
            foreach (string line in lines)
            {
                sb.AppendLine(line);
            }

            return sb.ToString();
        }
        public static string[] RenderDisassemblyBodyLines(DisassemblyManager man)
        {
            List<string> lines = new List<string>();
            int i;
            //int stackCount = 0;

            for (i = 0; i < man.IlStatements.Count; i++)
            {
                IlStatement st = man.IlStatements[i];
                List<string> temp = new List<string>(RenderDisassemblyStatementLines(man, st, true, true));
                lines.Add(string.Format("  IL_{0}:  {1}",
                        man.ByteOffsetsByStatement[st].ToString("x4"),
                        temp[0]
                    ));

                temp.RemoveAt(0);
                lines.AddRange(temp);
            }

            return lines.ToArray();
        }

        //public static string RenderDisassemblyStatement(DisassemblyManager man, IlStatement st, bool newLines, bool tabs)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    RenderDisassemblyStatement(man, sb, st, newLines, tabs);
        //    return sb.ToString();
        //}
        public static void RenderDisassemblyStatement(DisassemblyManager man, StringBuilder sb, IlStatement st, bool newLines, bool tabs)
        {
            string[] lines = RenderDisassemblyStatementLines(man, st, newLines, tabs);
            foreach (string line in lines)
            {
                sb.AppendLine(line);
            }
        }
        public static string[] RenderDisassemblyStatementLines(DisassemblyManager man, IlStatement st, bool newLines, bool tabs)
        {
            List<string> lines = new List<string>();
            string str = string.Empty;

            if (tabs)
            {
                str += string.Format("{0,-10} ", st.AssemblerName);
            }
            else
            {
                str += string.Format("{0} ", st.AssemblerName);
            }

            if (st is BranchIlStatement)
            {
                int target = man.ByteOffsetsByStatement[((BranchIlStatement)st).Target];

                str += "IL_" + target.ToString("x4");
            }
            else if (st is LoadStringIlStatement)
            {
                string escape = (st as LoadStringIlStatement).Value;

                Set<char> set = new Set<char>(escape.ToCharArray());
                if (set.Contains('\\') ||
                    set.Contains('"') ||
                    set.Contains('\r') ||
                    set.Contains('\n') ||
                    set.Contains('\t'))
                {
                    List<char> chs = new List<char>(set.Count);
                    foreach (char ch in escape)
                    {
                        if (ch == '\\' ||
                            ch == '"')
                        {
                            chs.Add('\\');
                            chs.Add(ch);
                        }
                        else if (ch == '\r')
                        {
                            chs.Add('\\');
                            chs.Add('r');
                        }
                        else if (ch == '\n')
                        {
                            chs.Add('\\');
                            chs.Add('n');
                        }
                        else if (ch == '\t')
                        {
                            chs.Add('\\');
                            chs.Add('t');
                        }
                        else
                        {
                            chs.Add(ch);
                        }
                    }

                    escape = new string(chs.ToArray());
                }

                str += string.Format("\"{0}\"", escape);
            }
            else if (st is IParameterContainerIlStatement)
            {
                Parameter p = ((IParameterContainerIlStatement)st).Parameter;

                str += string.Format("{0}", p.Name);
            }
            else if (st is ILocalVarContainerIlStatement)
            {
                LocalVar localVar = ((ILocalVarContainerIlStatement)st).LocalVar;

                str += string.Format("{0}", localVar.Name);
            }
            else if (st is IMethodTokenContainerIlStatement)
            {
                Method method = ((IMethodTokenContainerIlStatement)st).Method;

                int linelen = 23;

                if (method.IsStatic)
                {
                    str += ("static");
                    linelen += 6;
                }
                else
                {
                    str += ("instance");
                    linelen += 8;
                }
                str += (" ");
                string s = RenderTypeName(method.ReturnType);
                str += (s);
                linelen += s.Length;
                str += (" ");
                s = RenderTypeName2(method.ParentType);
                str += (s);
                linelen += s.Length;
                str += ("::");
                linelen += 4;
                if (method is Constructor)
                {
                    str += (".ctor");
                    linelen += 5;
                }
                else
                {
                    str += (method.Name);
                    linelen += method.Name.Length;
                }
                str += ("(");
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
                        str += (",");
                        if (newLines)
                        {
                            lines.Add(str);
                            str = (indent);
                        }
                        else
                        {
                            str += (" ");
                        }
                    }
                    str += (RenderTypeName(p.Type));
                }
                str += (")");
            }
            else if (st is IFieldTokenContainerIlStatement)
            {
                Field field = (st as IFieldTokenContainerIlStatement).Field;

                str += string.Format("{0} {1}::{2}", RenderTypeName(field.FieldType), RenderTypeName2(field.ParentType), field.Name);
            }
            else if (st is ITypeTokenContainerIlStatement)
            {
                str += (RenderTypeName2((st as ITypeTokenContainerIlStatement).Type));
            }
            else if (st is LoadIntNumericConstantIlStatement)
            {
                str += ((st as LoadIntNumericConstantIlStatement).Value);
            }
            else if (st is LoadFloat32NumericConstantIlStatement)
            {
                str += ((st as LoadFloat32NumericConstantIlStatement).Value);
            }
            else if (st is LoadFloat64NumericConstantIlStatement)
            {
                str += ((st as LoadFloat64NumericConstantIlStatement).Value);
            }
            else
            {
                //sb.Append("        ");
            }

            lines.Add(str);

            return lines.ToArray();
        }

        private static string EscapeString(Match match)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char ch in match.Captures[0].Value)
            {
                if (ch == '\r')
                {
                    sb.Append("\\r");
                }
                if (ch == '\n')
                {
                    sb.Append("\\n");
                }
                if (ch == '\t')
                {
                    sb.Append("\\t");
                }
                else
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
                ArrayOfType arrayType = (type as ArrayOfType);
                return string.Format("{0}[{1}]", RenderTypeName(arrayType.ElementType), new string(',', arrayType.Rank - 1));
            }
            else if (type == SystemTypes.Single)
            {
                return "float32";
            }
            else if (type == SystemTypes.Double)
            {
                return "float64";
            }
            else if (type.IsPrimitive || type == SystemTypes.String || type == SystemTypes.Void || type == SystemTypes.Object)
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
