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
    public class GenerateIlStatementOpcodeConversion
    {
        public static void Main()
        {
            Console.WriteLine("Beginning csx.GenerateIlStatementOpcodeConversion.Main()");

            string outputFilename = "C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\IlStatement.OpcodeConversion.Generated.cs";

            DateTime tableTime = File.GetLastWriteTime("C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\IlStatement_from_Opcode.txt");
            DateTime scriptTime = File.GetLastWriteTime("C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\Generate_IlStatement_Opcode_Conversion.cs");
            DateTime changeTime = (tableTime > scriptTime ? tableTime : scriptTime);

            DateTime outputTime = File.GetLastWriteTime(outputFilename);

            if (outputTime < changeTime)
            {
                Console.WriteLine("    Generating {0}", outputFilename);

                List<string> lines = new List<string>();

                string[] headerLines = HeaderServices.GenerateHeader(
                    "IlStatement.OpcodeConversion.Generated.cs",
                    "MetaphysicsIndustries.Build",
                    "Richard Sartor",
                    "Metaphysics Industries, Inc.",
                    "This file contains a single static method that is called by the IlStatement static initializer to register all of the conversions from Opcode classes to their associated IlStatement classes. This information is then used in the CIL disassembly process. This file is generated from a csx script.",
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
                lines.Add("    public abstract partial class IlStatement");
                lines.Add("    {");
                lines.Add("        private static void RegisterOpcodeConversions()");
                lines.Add("        {");

                Console.WriteLine("Generating conversion code:");

                string[] conversions = File.ReadAllLines("IlStatement_from_Opcode.txt");

                foreach (string conv in conversions)
                {
                    if (Regex.IsMatch(conv, @"^\s*#")) { continue; }
                    if (string.IsNullOrEmpty(conv)) { continue; }

                    string[] parts = conv.Split('`');

                    if (parts.Length < 2)
                    {
                        Console.WriteLine("    Warning: no conversion specified for \"{0}\"", parts[0]);
                    }

                    Console.WriteLine("    {0} --> {1}", parts[0], parts[1]);

                    lines.Add(string.Format("            RegisterOpcodeConversion<{0}, {1}>();", parts[0],parts[1]));
                }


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

            Console.WriteLine("Ending csx.GenerateIlStatementOpcodeConversion.Main()");

        }
    }
}

