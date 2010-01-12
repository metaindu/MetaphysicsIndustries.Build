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
    public class GenerateIlStatementRegistration
    {
        public static void Main()
        {
            Console.WriteLine("Beginning csx.GenerateIlStatementRegistration.Main()");

            string outputFilename = "C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\IlStatement.Registration.Generated.cs";

            DateTime tableTime = File.GetLastWriteTime("C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\IlStatement_OpcodeTable.txt");
            DateTime scriptTime = File.GetLastWriteTime("C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\GenerateIlStatementRegistration.cs");
            DateTime changeTime = (tableTime > scriptTime ? tableTime : scriptTime);

            DateTime outputTime = File.GetLastWriteTime(outputFilename);

            if (outputTime < changeTime)
            {
                Console.WriteLine("    Generating IlStatement.Registration.Generated.cs");

                List<string> lines = new List<string>();

                string[] headerLines = Project.GenerateHeader(
                    "IlStatement.Registration.Generated.cs",
                    "MetaphysicsIndustries.Build",
                    "Richard Sartor",
                    "Metaphysics Industries, Inc.",
                    "This file contains a single static method that is called by the IlStatement static initializer to register all of the classes that inherit from IlStatement. This information is then used in the CIL disassembly process. This file is generated from a csx script.",
                    new DateTime(2009, 12, 7),
                    string.Format("DateGenerated: {0}", Project.GenerateDate(DateTime.Today)));

                lines.Add(string.Empty);
                lines.AddRange(headerLines);

                lines.Add(string.Empty);
                lines.Add("using System;");
                lines.Add("using System.Collections.Generic;");
                lines.Add(string.Empty);
                lines.Add("namespace MetaphysicsIndustries.Build");
                lines.Add("{");
                lines.Add("    public abstract partial class IlStatement : ProjectElement, IDisposable");
                lines.Add("    {");
                lines.Add("        private static void RegisterSubClasses()");
                lines.Add("        {");

                Console.WriteLine("Generating registration code:");

                Instruction[] instructions = GenerateIlStatementClasses.GetInstructions();
                foreach (Instruction inst in instructions)
                {
                    Console.WriteLine("    {0}", inst.ClassName);

                    lines.Add(string.Format("            Register{2}IlStatementType<{0}>(0x{1});", inst.ClassName, inst.Opcode.ToString("X2"), (inst.IsExtended ? "Extended" : string.Empty)));
                }


                lines.Add("        }");
                lines.Add("    }");
                lines.Add("}");
                lines.Add(string.Empty);

                File.WriteAllLines(outputFilename, lines.ToArray());
            }
            else
            {
                Console.WriteLine("    IlStatement.Registration.Generated.cs is up to date");
            }

            Console.WriteLine("Ending csx.GenerateIlStatementClasses.Main()");

        }
    }
}

