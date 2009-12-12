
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
        public IlStatement[] Disassemble(MethodInfo methodInfo)
        {
            DisassemblyManager man = null;

            return Disassemble(methodInfo, out man);
        }
        public IlStatement[] Disassemble(MethodInfo methodInfo, out DisassemblyManager disassemblyManager)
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

            for (i = 0; i < ilBytes.Length; i++)
            {
                IlStatement st;

                if (i == ilBytes.Length - 1)
                {
                    if (ilBytes[i] == 0xFE)
                    {
                        throw new InvalidOperationException("Not enough bytes to complete an extended CIL instruction.");
                    }
                    st = IlStatement.DecodeCilBytes(ilBytes[i], 0);
                }
                else
                {
                    st = IlStatement.DecodeCilBytes(ilBytes[i], ilBytes[i + 1]);
                }

                man.IlStatements.Add(st);
                man.StatementsByByteOffset[i] = st;
                man.ByteOffsetsByStatement[st] = i;

                if (st.IsExtended)
                {
                    i++;
                }

                if (st is SwitchIlStatement)
                {
                    //switch statements have variable ExtraByteCount

                    SwitchIlStatement sw = (SwitchIlStatement)st;

                    extraBytes = new byte[4];
                    extraBytes[0] = ilBytes[i + 1];
                    extraBytes[1] = ilBytes[i + 2];
                    extraBytes[2] = ilBytes[i + 3];
                    extraBytes[3] = ilBytes[i + 4];

                    uint tc = BitConverter.ToUInt32(extraBytes, 0);
                    if ((4 * (int)tc + 4) < 0 || (4 * (long)tc + 4) > int.MaxValue)
                    {
                        throw new InvalidOperationException("The switch statement has too many jump targets.");
                    }
                    sw.TargetCount = tc;
                }

                if (st.ExtraByteCount > ilBytes.Length - i - 1)
                {
                    throw new InvalidOperationException("Not enough bytes to complete a CIL instruction with extra bytes.");
                }

                extraBytes = new byte[st.ExtraByteCount];
                for (j = 0; j < st.ExtraByteCount; j++, i++)
                {
                    extraBytes[j] = ilBytes[i + 1];
                }

                extraBytesByStatement[st] = extraBytes;
            }

            //connect refixes here
            for (i = 0; i < man.IlStatements.Count; i++)
            {
                if (man.IlStatements[i] is PrefixIlStatement)
                {
                }
            }

            int k = 0;
            foreach (IlStatement st in man.IlStatements)
            {
                if (st.ExtraByteCount>0)
                {
                    st.ProcessExtraBytes(extraBytesByStatement[st], man);
                }
                k++;
            }


            disassemblyManager = man;

            //throw new NotImplementedException();
            return man.IlStatements.ToArray();
        }

        public static string RenderDisassembly(DisassemblyManager man)
        {
            MethodBase methodBase = man.MethodBase;
            byte[] ilBytes = methodBase.GetMethodBody().GetILAsByteArray();
            int i;

            StringBuilder sb = new StringBuilder();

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

            stackCount = 0;
            for (i = 0; i < man.IlStatements.Count; i++)
            {
                IlStatement st = man.IlStatements[i];
                sb.Append("  IL_");
                sb.Append(man.ByteOffsetsByStatement[st].ToString("x4"));
                sb.AppendFormat(":  {0,-11}", st.AssemblerName);

                //stackCount += st.StackItemsPushed-st.StackItemsPopped;
                //sb.AppendFormat("Stack = {0,3} {1,3} {2,3} {3,3} ", st.StackItemsPopped, st.StackItemsPushed, st.StackItemsPushed - st.StackItemsPopped, stackCount);
                

                if (st is BranchIlStatement)
                {
                    sb.Append(new string(' ', 11 - st.AssemblerName.Length));
                    int target = man.ByteOffsetsByStatement[((BranchIlStatement)st).Target];

                    sb.Append("IL_");
                    sb.Append(target.ToString("x4"));
                    //sb.Append(" ");
                }
                else if (st is LoadStringIlStatement)
                {
                    sb.Append(new string(' ', 11 - st.AssemblerName.Length));
                    string escape = Regex.Replace((st as LoadStringIlStatement).Value, "([\\\\\\\"?])", EscapeString);
                    sb.AppendFormat("\"{0}\"", escape);
                }
                else if (st is IArgumentContainerIlStatement)
                {
                    sb.Append(new string(' ', 11 - st.AssemblerName.Length));
                    int argnum = ((IArgumentContainerIlStatement)st).ArgumentNumber;
                    string s;
                    if (argnum == 0)
                    {
                        s = "this";
                    }
                    else
                    {
                        s = man.Parameters[argnum - 1].Name;
                    }
                    sb.AppendFormat("{0}", s);
                }
                else if (st is ILocalVarContainerIlStatement)
                {
                    sb.Append(new string(' ', 11 - st.AssemblerName.Length));
                    int locnum = ((ILocalVarContainerIlStatement)st).LocalVarNumber;

                    sb.AppendFormat("{0}", man.LocalVars[locnum].Name);
                }
                //else if (st is LoadArgumentAddressIlStatement)
                //{
                //    string s = ((LoadArgumentAddressIlStatement)st).ArgumentNumber.ToString();
                //    sb.AppendFormat("{0,-8}", s);
                //}
                //else if (st is LoadArgumentAddressSIlStatement)
                //{
                //    string s = ((LoadArgumentAddressSIlStatement)st).ArgumentNumber.ToString();
                //    sb.AppendFormat("{0,-8}", s);
                //}
                else if (st is IMethodTokenContainerIlStatement)
                {
                    sb.Append(new string(' ', 11 - st.AssemblerName.Length));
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
                    first = true;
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
                            sb.AppendLine();
                            sb.Append(indent);
                        }
                        sb.Append(RenderTypeName(p.Type));
                    }
                    sb.Append(")");
                }
                else if (st is IFieldTokenContainerIlStatement)
                {
                    sb.Append(new string(' ', 11 - st.AssemblerName.Length));

                    Field field = (st as IFieldTokenContainerIlStatement).Field;

                    sb.AppendFormat("{0} {1}::{2}", RenderTypeName(field.FieldType), RenderTypeName2(field.ParentType), field.Name);
                }
                else if (st is ITypeTokenContainerIlStatement)
                {
                    sb.Append(new string(' ', 11 - st.AssemblerName.Length));

                    sb.Append(RenderTypeName2((st as ITypeTokenContainerIlStatement).Type));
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
                sb.AppendLine();
            }

            sb.Append("} // end of method DisassemblerTestMethodContainerClass::TestMethod");//, methodInfo.DeclaringType.Name, methodInfo.Name);
            sb.AppendLine();
            sb.AppendLine();

            string content = sb.ToString();
            return content;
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
