using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;
using MetaphysicsIndustries.Collections;
using System.Diagnostics;
using MetaphysicsIndustries.Build;

namespace csx
{
    public class GenerateIlStatementClasses
    {
        //public static string GenerateDate(DateTime date)
        //{
        //    string[] months = {	"January", "February", "March", "April",
        //                        "May", "June", "July", "August",
        //                        "September", "October", "November", "December" };
        //    return date.Day.ToString() + " " + months[date.Month - 1] + " " + date.Year.ToString();
        //}
        //public static string[] GenerateHeader(string filename, string project, string author, string company, string description, DateTime date, params string[] additionalItems)
        //{
        //    string dateString = GenerateDate(date);
        //    return GenerateHeader(filename, project, author, company, description, dateString, date.Year.ToString(), additionalItems);
        //}

        //public static string[] GenerateHeader(string filename, string project, string author, string company, string description, string dateString, string dateYear, string[] additionalItems)
        //{

        //    List<string> items = new List<string>();

        //    items.Add(string.Empty);
        //    items.Add(filename);
        //    items.Add(dateString);
        //    items.Add(string.Format("Project: {0}", project));
        //    items.Add(string.Format("Written by: {0}", author));
        //    items.Add(string.Format("Copyright © {0} {1}", dateYear, company));

        //    if (additionalItems != null)
        //    {
        //        items.AddRange(additionalItems);
        //    }

        //    return GenerateHeader(description, items);
        //}

        //private static string[] GenerateHeader(string description, List<string> items)
        //{
        //    string prefix = " *  ";
        //    string suffix = "*";


        //    string[] w;
        //    string s;
        //    string pad = new string(' ', 73);
        //    List<string> ret = new List<string>();


        //    ret.Add(string.Format("/{0}{1}", new string('*', 76), suffix));

        //    foreach (string item in items)
        //    {

        //        ret.Add(string.Format("{0}{1}{2}{3}", prefix, item, pad.Substring(item.Length), suffix));
        //    }

        //    if (!string.IsNullOrEmpty(description))
        //    {
        //        Char[] chars = { ' ', '\t', '\n', '\r' };
        //        Queue<string> words;
        //        ret.Add(string.Format("{0}{1}{2}", prefix, pad, suffix));

        //        w = description.Split(chars, StringSplitOptions.RemoveEmptyEntries);
        //        words = new Queue<string>(w.Length);
        //        foreach (string ss in w)
        //        {
        //            words.Enqueue(ss);
        //        }
        //        s = prefix;
        //        while (words.Count > 0)
        //        {
        //            if (s.Length + words.Peek().Length + 1 < 76)
        //            {
        //                s += " " + words.Dequeue();
        //            }
        //            else
        //            {
        //                break;
        //            }
        //        }
        //        if (words.Count > 0 && s == prefix && (s.Length + words.Peek().Length + 1) >= 76)
        //        {
        //            s += " " + words.Dequeue();
        //        }
        //        //sb.Append(' ', 77 - s.Length);
        //        string pad2 = new string(' ', 77);
        //        ret.Add(string.Format("{0}{1}{2}", s, pad2.Substring(s.Length), suffix));


        //        while (words.Count > 0)
        //        {
        //            s = prefix;

        //            while (words.Count > 0)
        //            {
        //                if (s.Length + words.Peek().Length + 1 < 74)
        //                {
        //                    s += " " + words.Dequeue();
        //                }
        //                else
        //                {
        //                    break;
        //                }
        //            }

        //            if (words.Count > 0 && s == prefix && s.Length + words.Peek().Length + 1 >= 74)
        //            {
        //                s += " " + words.Dequeue();
        //            }

        //            //sb.Append(' ', 77 - s.Length);
        //            ret.Add(string.Format("{0}{1}{2}", s, pad2.Substring(s.Length), suffix));

        //        }
        //    }

        //    ret.Add(string.Format("{0}{1}{2}", prefix, pad, suffix));
        //    ret.Add(string.Format(" {0}/", new string('*', 77)));

        //    return ret.ToArray();
        //}


        public static void Main()
        {
            Console.WriteLine("Beginning csx.GenerateIlStatementClasses.Main()");

            string inputFilename = "IlStatement_Table.txt";
            string scriptFilename = "Generate_IlStatement_Classes.cs";

            Instruction[] instructions = GetInstructions(inputFilename);

            DateTime tableTime = File.GetLastWriteTime(inputFilename);
            DateTime scriptTime = File.GetLastWriteTime(scriptFilename);
            DateTime changeTime = (tableTime > scriptTime ? tableTime : scriptTime);

            Environment.CurrentDirectory = "..\\..\\MetaphysicsIndustries.Build\\";

            string lastgen = "Csx Files\\lastgen.txt";
            if (File.Exists(lastgen) && changeTime < File.GetLastWriteTime(lastgen))
            {
                Console.WriteLine("    No changes since last build; skipping execution");
            }
            else
            {
                foreach (Instruction inst in instructions)
                {
                    string className = inst.ClassName;
                    string filename = className + ".Generated.cs";

                    if (!File.Exists(filename) || File.GetLastWriteTime(filename) < changeTime)
                    {
                        Console.WriteLine("    Generating {0}", filename);

                        DateTime date;
                        if (!string.IsNullOrEmpty(inst.CreationDate))
                        {
                            date = DateTime.Parse(inst.CreationDate);
                        }
                        else
                        {
                            date = DateTime.Today;
                        }



                        string classDesc = GenerateClassDescription(className, inst.BaseClass);

                        string generatedDate = "Date Generated: " + HeaderServices.GenerateDate(DateTime.Today);

                        string[] headerLines = HeaderServices.GenerateHeader(filename, "MetaphysicsIndustries.Build", "Richard Sartor", "Metaphysics Industries, Inc.", classDesc, date, generatedDate);

                        List<string> lines = new List<string>();

                        lines.Add(string.Empty);
                        lines.AddRange(headerLines);
                        lines.Add(string.Empty);

                        lines.Add("using System;");
                        lines.Add("using System.Collections.Generic;");
                        lines.Add(string.Empty);
                        lines.Add("namespace MetaphysicsIndustries.Build");
                        lines.Add("{");
                        lines.Add(string.Format("    public partial class {0} : {1}", className, inst.BaseClass));
                        lines.Add("    {");

                        //lines.Add(string.Format("        public {0}(byte byte1, byte byte2)", className));
                        //lines.Add("            : base(byte1, byte2)");
                        lines.Add(string.Format("        public {0}()", className));
                        lines.Add("        {");
                        lines.Add("        }");
                        lines.Add(string.Empty);

                        //if (inst.OpcodeField)
                        //{
                        //    lines.Add("        private byte _ilByte;");
                        //}
                        //lines.Add("        public override byte IlByte");
                        //lines.Add("        {");
                        //if (inst.OpcodeField)
                        //{
                        //    lines.Add("            get {{ return _ilByte; }}");
                        //}
                        //else
                        //{
                        //    lines.Add(string.Format("            get {{ return 0x{0}; }}", inst.Opcode.ToString("X2")));
                        //}
                        //lines.Add("        }");

                        //if (inst.IsExtended || inst.OpcodeField)
                        //{
                        //    lines.Add("        public override bool IsExtended");
                        //    lines.Add("        {");
                        //    lines.Add(string.Format("            get {{ return {0}; }}", inst.IsExtended.ToString().ToLower()));
                        //    lines.Add("        }");
                        //}

                        //if (inst.ExtraBytes > 0)
                        //{
                        //    lines.Add("        public override int ExtraByteCount");
                        //    lines.Add("        {");
                        //    lines.Add(string.Format("            get {{ return {0}; }}", inst.ExtraBytes.ToString()));
                        //    lines.Add("        }");
                        //}

                        if (!string.IsNullOrEmpty(inst.AssemblerName))
                        {
                            lines.Add("        public override string AssemblerName");
                            lines.Add("        {");
                            lines.Add(string.Format("            get {{ return \"{0}\"; }}", inst.AssemblerName)); //may need to escape it, if it has backslashes or double-quotes in it.
                            lines.Add("        }");
                        }

                        if (inst.StackItemsPopped != 0)
                        {
                            lines.Add("        public override int StackItemsPopped");
                            lines.Add("        {");
                            lines.Add(string.Format("            get {{ return {0}; }}", inst.StackItemsPopped));
                            lines.Add("        }");
                        }

                        if (inst.StackItemsPushed != 0)
                        {
                            lines.Add("        public override int StackItemsPushed");
                            lines.Add("        {");
                            lines.Add(string.Format("            get {{ return {0}; }}", inst.StackItemsPushed));
                            lines.Add("        }");
                        }

                        lines.Add("    }");
                        lines.Add("}");
                        lines.Add(string.Empty);



                        File.WriteAllLines(filename, lines.ToArray());

                        //if (inst.ExtraBytes > 0)
                        //{
                        //    List<string> lines2 = new List<string>();

                        //    string filename2 = className + ".NotGenerated.cs";
                        //    string[] headerLines2 =
                        //        Project.GenerateHeader(
                        //            filename2,
                        //            "MetaphysicsIndustries.Build",
                        //            "Richard Sartor",
                        //            "Metaphysics Industries, Inc.",
                        //            classDesc,
                        //            DateTime.Today);

                        //    lines2.Add(string.Empty);
                        //    lines2.AddRange(headerLines2);
                        //    lines2.Add(string.Empty);

                        //    lines2.Add("using System;");
                        //    lines2.Add("using System.Collections.Generic;");
                        //    lines2.Add(string.Empty);
                        //    lines2.Add("namespace MetaphysicsIndustries.Build");
                        //    lines2.Add("{");
                        //    lines2.Add(string.Format("    public partial class {0} : {1}", className, inst.BaseClass));
                        //    lines2.Add("    {");

                        //    lines2.Add("        public override void ProcessExtraBytes(byte[] extraBytes)");
                        //    lines2.Add("        {");
                        //    lines2.Add("        }");

                        //    lines2.Add("    }");
                        //    lines2.Add("}");
                        //    lines2.Add(string.Empty);

                        //    File.WriteAllLines(filename2, lines2.ToArray());
                        //}
                    }
                    else if (File.Exists(filename))
                    {
                        Console.WriteLine("    {0} is up to date", filename);
                    }
                }
            }
            Console.WriteLine("Ending csx.GenerateIlStatementClasses.Main()");
        }

        private static string GenerateClassDescription(string className, string baseClass)
        {
            string classDesc = className;
            classDesc = Regex.Replace(classDesc, "IlStatement$", string.Empty, RegexOptions.IgnoreCase);
            if (!string.IsNullOrEmpty(baseClass))
            {
                classDesc += baseClass;
                classDesc = Regex.Replace(classDesc, "IlStatement$", string.Empty, RegexOptions.IgnoreCase);
            }
            classDesc = Regex.Replace(classDesc, "([A-Z])", SplitWordsOnCapitalization);
            classDesc = Regex.Replace(classDesc, "^\\s+", string.Empty);
            Set<char> vowels = new Set<char>(new char[] { 'a', 'e', 'i', 'o', 'u' });
            classDesc = string.Format("A class that represents a{0} \"{1}\".", (vowels.Contains(char.ToLower(classDesc[0])) ? "n" : string.Empty), classDesc);
            return classDesc;
        }


        private static string SplitWordsOnCapitalization(Match match)
        {
            return " " + match.Captures[0].Value.ToLower();
        }

        public static Instruction[] GetInstructions(string inputFilename)//Set<Instruction> instructions, Dictionary<string, Instruction> instructionsByClassName, Dictionary<byte, Instruction> instructionsByOpcode, Dictionary<byte, Instruction> instructionsByExtendedOpcode)
        {
            //Environment.CurrentDirectory = "C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\";

            string[] lines = File.ReadAllLines(inputFilename);

            List<Instruction> instructions = new List<Instruction>();

            foreach (string line in lines)
            {
                if (Regex.IsMatch(line, @"^\s*(\#|$)")) { continue; }

                string[] parts = line.Split('`');

                Instruction inst = new Instruction();

                if (parts.Length < 5) { continue; }
                if (string.IsNullOrEmpty(parts[0])) { continue; }   //opcode
                if (string.IsNullOrEmpty(parts[1])) { continue; }   //is extended?
                if (string.IsNullOrEmpty(parts[2])) { continue; }   //extra bytes
                if (string.IsNullOrEmpty(parts[3])) { continue; }   //stack items popped
                if (string.IsNullOrEmpty(parts[4])) { continue; }   //stack items pushed
                if (string.IsNullOrEmpty(parts[5])) { continue; }   //assembler name
                if (string.IsNullOrEmpty(parts[6])) { continue; }   //class name
                //parts[7]                                          //base class
                //parts[8]                                          //creation date

                if (parts[0][0] == '*')
                {
                    inst.OpcodeField = true;
                }
                else
                {
                    inst.Opcode = byte.Parse(parts[0], System.Globalization.NumberStyles.HexNumber);
                    inst.IsExtended = int.Parse(parts[1]) > 0;
                }
                inst.ExtraBytes = int.Parse(parts[2]);
                inst.StackItemsPopped = int.Parse(parts[3]);
                inst.StackItemsPushed = int.Parse(parts[4]);
                inst.AssemblerName = parts[5];
                inst.ClassName = parts[6];

                if (parts.Length < 7 || string.IsNullOrEmpty(parts[7]))
                {
                    inst.BaseClass = "IlStatement";
                }
                else
                {
                    inst.BaseClass = parts[7];
                }

                if (parts.Length < 8 || string.IsNullOrEmpty(parts[8]))
                {
                }
                else
                {
                    inst.CreationDate = parts[8];
                }

                instructions.Add(inst);
                //instructionsByClassName.Add(inst.ClassName, inst);
                //if (inst.IsExtended)
                //{
                //    instructionsByExtendedOpcode.Add(inst.Opcode, inst);
                //}
                //else
                //{
                //    instructionsByOpcode.Add(inst.Opcode, inst);
                //}
            }

            return instructions.ToArray();
        }
    }
}
