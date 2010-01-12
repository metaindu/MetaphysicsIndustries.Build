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
    public class Generate_IlStatement_DecodeOpcodeType
    {
        public static void Main()
        {
            Console.WriteLine("Beginning csx.Generate_IlStatement_DecodeOpcodeType.Main()");

            string filename = "IlStatement.DecodeOpcodeType.Generated.cs";

            Instruction[] instructions = GenerateIlStatementClasses.GetInstructions();

            DateTime tableTime = File.GetLastWriteTime("C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\IlStatement_OpcodeTable.txt");
            DateTime scriptTime = File.GetLastWriteTime("C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\Generate_IlStatement_DecodeOpcodeType.cs");
            DateTime changeTime = (tableTime > scriptTime ? tableTime : scriptTime);

            throw new NotImplementedException();

            if (!File.Exists(filename) || File.GetLastWriteTime(filename) < changeTime)
            {
                Console.WriteLine("    Generating {0}", filename);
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

                //Instruction[] instructions = GenerateIlStatementClasses.GetInstructions();
                foreach (Instruction inst in instructions)
                {
                    Console.WriteLine("    {0}", inst.ClassName);

                    lines.Add(string.Format("            RegisterIlStatementType<{0}>();", inst.ClassName));
                }


                lines.Add("        }");
                lines.Add("    }");
                lines.Add("}");
                lines.Add(string.Empty);

                File.WriteAllLines(filename, lines.ToArray());
            }
            else //if (File.Exists(filename))
            {
                Console.WriteLine("    {0} is up to date", filename);
            }

            Console.WriteLine("Ending csx.GenerateIlStatementClasses.Main()");
        }
    }
}