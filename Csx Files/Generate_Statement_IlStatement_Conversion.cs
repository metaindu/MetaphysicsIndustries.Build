using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using MetaphysicsIndustries.Build;
using System.Text.RegularExpressions;

namespace csx
{
    public class Generate_Statement_IlStatement_Conversion
    {   
        public static void Main()
        {
            Console.WriteLine("Beginning csx.Generate_Statement_IlStatement_Conversion.Main()");

            string inputFilename = "C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\Statement_from_IlStatement.txt";
            string outputFilename = "C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Decompiler.StatementConversion.Generated.cs";
            string scriptFilename = "C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\Generate_Statement_IlStatement_Conversion.cs";

            DateTime tableTime = File.GetLastWriteTime(inputFilename);
            DateTime scriptTime = File.GetLastWriteTime(scriptFilename);
            DateTime changeTime = (tableTime > scriptTime ? tableTime : scriptTime);

            DateTime outputTime = File.GetLastWriteTime(outputFilename);

            if (outputTime < changeTime)
            {
                Console.WriteLine("    Generating {0}", outputFilename);



                List<string> lines = new List<string>();

                string[] headerLines = HeaderServices.GenerateHeader(
                    "Decompiler.StatementConversion.Generated.cs",
                    "MetaphysicsIndustries.Build",
                    "Richard Sartor",
                    "Metaphysics Industries, Inc.",
                    "This file contains code used to convert individual IlStatements into complexes of Statements and Expressions during the decompilation process. This file is generated from a csx script.",
                    new DateTime(2009, 12, 21),
                    string.Format("DateGenerated: {0}", HeaderServices.GenerateDate(DateTime.Today)));

                lines.Add(string.Empty);
                lines.AddRange(headerLines);

                lines.Add(string.Empty);
                lines.Add("using System;");
                lines.Add("using System.Collections.Generic;");
                lines.Add(string.Empty);
                lines.Add("namespace MetaphysicsIndustries.Build");
                lines.Add("{");
                lines.Add("    public partial class Decompiler");
                lines.Add("    {");
                lines.Add("        private static Expression ExpressionFromIlStatementEx(IlStatement ilst, Expression[] stackItems)");
                lines.Add("        {");

                Console.WriteLine("    Generating conversion code:");

                string[] conversions = File.ReadAllLines(inputFilename);

                Parser parser = new Parser();

                bool first = true;
                foreach (string conv in conversions)
                {
                    if (string.IsNullOrEmpty(conv)) { continue; }
                    if (Regex.IsMatch(conv, @"^\s*(#|$)")) { continue; }

                    Console.WriteLine("    {0}", conv);
                    Conversion c = parser.ParseConversion(conv);

                    lines.Add(string.Format("            {0}if (ilst is {1})", (first?string.Empty:"else "), c.Name));

                    //bool first2 = true;
                    //int i;
                    //for (i=0;i<c.Names.Count;i++)
                    //{
                    //    string name = c.Names[i];
                    //    bool last = (i == c.Names.Count - 1);
                    //
                    //    string prefix;
                    //    if (first)
                    //    {
                    //        if (first2)
                    //        {
                    //            prefix = "if (";
                    //        }
                    //        else
                    //        {
                    //            prefix = "    ";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (first2)
                    //        {
                    //            prefix = "else if (";
                    //        }
                    //        else
                    //        {
                    //            prefix = "         ";
                    //        }
                    //    }
                    //
                    //    lines.Add(
                    //        string.Format(
                    //            "            {1}ilst is {0}{2}",
                    //            name,
                    //            prefix,
                    //            (last ? ")" : " || ")));
                    //
                    //    first2 = false;
                    //}

                    lines.Add("            {");
                    lines.AddRange(RenderConversion(c, "                "));
                    lines.Add("            }");

                    first = false;
                }

                lines.Add(string.Empty);
                lines.Add("            throw new InvalidOperationException(\"Unknown statement type: \" + ilst.GetType().FullName);");
                lines.Add("        }");
                lines.Add("    }");
                lines.Add("}");
                lines.Add(string.Empty);

                File.WriteAllLines(outputFilename, lines.ToArray());
            }
            else
            {
                Console.WriteLine("    {0} is up to date", outputFilename);
            }

            Console.WriteLine("Ending csx.Generate_Statement_IlStatement_Conversion.Main()");

        }

        private static string[] RenderConversion(Conversion c, string indent)
        {
            List<string> lines = new List<string>();
            string varname;
            lines.AddRange(RenderExpr(c.Expr, indent, null, out varname, c.Name));
            lines.Add(string.Format("{0}return {1};", indent, varname));

            return lines.ToArray();
        }

        
        private static string[] RenderExpr(Expr expr, string indent, Dictionary<string,int> counts, out string varname, string ilstclass)
        {
            if (counts == null) { counts = new Dictionary<string, int>(); }

            List<string> lines = new List<string>();

            varname = char.ToLower(expr.Name[0]) + expr.Name.Substring(1);

            if (!counts.ContainsKey(expr.Name))
            {
                counts[expr.Name] = 1;
            }
            else
            {
                counts[expr.Name]++;
            }

            varname += counts[expr.Name].ToString();

            lines.Add(string.Format("{0}{1} {2} = new {1}();", indent, expr.Name, varname));
            if (expr.Assignments.Count > 0)
            {
                lines.Add(string.Format("{0}{{", indent));
                foreach (Assignment a in expr.Assignments)
                {
                    lines.AddRange(RenderAssignment(a, indent + "    ", counts, varname, ilstclass));
                }
                lines.Add(string.Format("{0}}}", indent));
            }

            counts[expr.Name]--;

            return lines.ToArray();
        }

        private static string[] RenderAssignment(Assignment a, string indent, Dictionary<string, int> counts, string varname, string ilstclass)
        {
            List<string> lines = new List<string>();

            string value;
            if (a.Expr != null)
            {
                lines.AddRange(RenderExpr(a.Expr, indent, counts, out value, ilstclass));
            }
            else if (!string.IsNullOrEmpty(a.Prop))
            {
                value = string.Format("(ilst as {0}).{1}", ilstclass, a.Prop);
            }
            else
            {
                value = string.Format("stackItems[{0}]", a.Number);
            }
            lines.Add(string.Format("{0}{1}.{2} = {3};", indent, varname, a.Name, value));

            return lines.ToArray();
        }

        private class Conversion
        {
            //public List<string> Names = new List<string>();
            public string Name = string.Empty;
            public Expr Expr;
        }

        private class Assignment
        {
            public string Name = string.Empty;
            public int Number;
            public Expr Expr;
            public string Prop = string.Empty;
        }

        private class Expr
        {
            public string Name = string.Empty;
            public List<Assignment> Assignments = new List<Assignment>();
        }

        private class Parser
        {
            enum ConversionState
            {
                start,

                name,
                //pipe,
                equal,
                expr,

                end,
            }

            enum ExprState
            {
                start, 

                name,
                oparen,
                assign,
                comma,
                cparen,

                end,
            }

            enum AssignState
            {
                start,

                name,
                equal,
                expr,
                dollar,
                number,
                prop,

                end,
            }

            public Conversion ParseConversion(string conversion)
            {
                conversion = conversion.Replace(" ", string.Empty);

                ConversionState state = ConversionState.start;
                int i;
                Conversion conv = new Conversion();
                //string name = string.Empty;

                for (i = 0; i < conversion.Length; i++)
                {
                    char ch = conversion[i];

                    if (char.IsWhiteSpace(ch)) { continue; }

                    switch (state)
                    {
                        case ConversionState.start:
                            if (!IsNameChar(ch))
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            //name += ch;
                            conv.Name += ch;
                            state = ConversionState.name;
                            break;
                        case ConversionState.name:
                            if (!IsNameChar(ch) && ch != '=')// && ch!='|')
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            if (ch == '=')
                            {
                                //conv.Names.Add(name);
                                state = ConversionState.equal;
                            }
                            //else if (ch == '|')
                            //{
                            //    conv.Names.Add(name);
                            //    name = string.Empty;
                            //    state = ConversionState.pipe;
                            //}
                            else
                            {
                                //name += ch;
                                conv.Name += ch;
                            }
                            break;
                        //case ConversionState.pipe:
                        //    if (!IsNameChar(ch))
                        //    {
                        //        throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                        //    }
                        //    name += ch;
                        //    state = ConversionState.name;
                        //    break;
                        case ConversionState.equal:
                            if (!IsNameChar(ch))
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            conv.Expr = GetExpr(conversion, ref i);
                            state = ConversionState.expr;
                            break;
                        case ConversionState.expr:
                            state = ConversionState.end;
                            break;
                        case ConversionState.end:
                            break;
                        default:
                            throw new InvalidOperationException("Unknown state");
                    }
                    if (state == ConversionState.end)
                    {
                        break;
                    }
                }

                return conv;
            }

            private Expr GetExpr(string conversion, ref int i)
            {
                int i_start = i;
                i = i_start;

                ExprState state = ExprState.start;

                Expr expr = new Expr();

                for (; i < conversion.Length; i++)
                {
                    char ch = conversion[i];
                    if (char.IsWhiteSpace(ch)) { continue; }

                    Assignment a;

                    switch (state)
                    {
                        case ExprState.start:
                            if (!IsNameChar(ch))
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            expr.Name += ch;
                            state = ExprState.name;
                            break;
                        case ExprState.name:
                            if (!IsNameChar(ch) && ch != '(')
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            if (ch == '(')
                            {
                                state = ExprState.oparen;
                            }
                            else
                            {
                                expr.Name += ch;
                            }
                            break;
                        case ExprState.oparen:
                            if (!IsNameChar(ch) && ch !=')')
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            if (ch == ')')
                            {
                                state = ExprState.cparen;
                            }
                            else
                            {
                                a = GetAssignment(conversion, ref i);
                                expr.Assignments.Add(a);
                                state = ExprState.assign;
                            }
                            break;
                        case ExprState.assign:
                            if (ch != ',' && ch != ')')
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            if (ch == ',')
                            {
                                state = ExprState.comma;
                            }
                            else
                            {
                                state = ExprState.cparen;
                            }
                            break;
                        case ExprState.comma:
                            if (!IsNameChar(ch))
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            a = GetAssignment(conversion, ref i);
                            expr.Assignments.Add(a);
                            state = ExprState.assign;
                            break;
                        case ExprState.cparen:
                            state = ExprState.end;
                            break;
                        case ExprState.end:
                            break;
                        default:
                            throw new InvalidOperationException("Unknown state");
                    }

                    if (state == ExprState.end)
                    {
                        break;
                    }
                }

                i--;
                return expr;
            }

            private Assignment GetAssignment(string conversion, ref int i)
            {
                int i_start = i;
                i = i_start;

                AssignState state = AssignState.start;

                Assignment a = new Assignment();
                string number = string.Empty;


                for (; i < conversion.Length; i++)
                {
                    char ch = conversion[i];
                    if (char.IsWhiteSpace(ch)) { continue; }

                    switch (state)
                    {
                        case AssignState.start:
                            if (!IsNameChar(ch))
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            a.Name += ch;
                            state = AssignState.name;
                            break;
                        case AssignState.name:
                            if (!IsNameChar(ch) && ch != '=')
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }

                            if (ch == '=')
                            {
                                state = AssignState.equal;
                            }
                            else
                            {
                                a.Name += ch;
                            }

                            break;
                        case AssignState.equal:
                            if (!IsNameChar(ch) && ch != '$')
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            if (ch == '$')
                            {
                                state = AssignState.dollar;
                            }
                            else
                            {
                                a.Expr = GetExpr(conversion, ref i);
                                state = AssignState.expr;
                            }
                            break;
                        case AssignState.expr:
                            state = AssignState.end;
                            break;
                        case AssignState.dollar:
                            if (!char.IsDigit(ch) && !IsNameChar(ch))
                            {
                                throw new InvalidOperationException(string.Format("Invalid character at index {0}, char \"{2}\", state {1}", i, state, ch.ToString()));
                            }
                            if (char.IsDigit(ch))
                            {
                                number += ch;
                                state = AssignState.number;
                            }
                            else
                            {
                                a.Prop += ch;
                                state = AssignState.prop;
                            }
                            break;
                        case AssignState.number:
                            if (!char.IsDigit(ch))
                            {
                                a.Number = int.Parse(number);
                                state = AssignState.end;
                                break;
                            }
                            number += ch;
                            break;
                        case AssignState.prop:
                            if (!IsNameChar(ch))
                            {
                                state = AssignState.end;
                                break;
                            }
                            a.Prop += ch;
                            break;
                        case AssignState.end:
                            break;
                        default:
                            throw new InvalidOperationException("Unknown state");
                    }

                    if (state == AssignState.end)
                    {
                        break;
                    }
                }

                i--;
                return a;
            }

            private bool IsNameChar(char ch)
            {
                return
                    char.IsLetterOrDigit(ch) ||
                    ch == '.' ||
                    ch == '+' ||
                    ch == '_' ||
                    ch == '<' ||
                    ch == '>'
                ;
            }
        }
    }
}

