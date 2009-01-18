using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;
using MetaphysicsIndustries.Collections;
using System.Diagnostics;

namespace csx
{
    public class GenerateIlStatementClasses
    {
        [DebuggerDisplay("{AssemblerName}   {ClassName}")]
        public struct Instruction
        {
            public byte Opcode;
            public bool IsExtended;
            public int ExtraBytes;
            public string AssemblerName;
            public string ClassName;

            public override string ToString()
            {
                return AssemblerName + "   " + ClassName;
            }
        }

        public static void Main()
        {
            Console.WriteLine("Beginning csx.GenerateIlStatementClasses.Main()");

            Set<Instruction> instructions = new Set<Instruction>();
            Dictionary<string, Instruction> instructionsByClassName = new Dictionary<string, Instruction>();
            Dictionary<byte, Instruction> instructionsByOpcode = new Dictionary<byte, Instruction>();
            Dictionary<byte, Instruction> instructionsByExtendedOpcode = new Dictionary<byte, Instruction>();

            GetInstructions(instructions, instructionsByClassName, instructionsByOpcode, instructionsByExtendedOpcode);


            Console.WriteLine("Ending csx.GenerateIlStatementClasses.Main()");
        }

        private static void GetInstructions(Set<Instruction> instructions, Dictionary<string, Instruction> instructionsByClassName, Dictionary<byte, Instruction> instructionsByOpcode, Dictionary<byte,Instruction> instructionsByExtendedOpcode)
        {
            Environment.CurrentDirectory = "C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\";

            string[] lines = File.ReadAllLines("IlStatement_OpcodeTable.txt");

            foreach (string line in lines)
            {
                if (Regex.IsMatch(line, @"^\s*(\#|$)")) { continue; }

                string[] parts = line.Split('`');

                Instruction inst = new Instruction();

                if (parts.Length < 5) { continue; }
                if (string.IsNullOrEmpty(parts[0])) { continue; }
                if (string.IsNullOrEmpty(parts[1])) { continue; }
                if (string.IsNullOrEmpty(parts[2])) { continue; }
                if (string.IsNullOrEmpty(parts[3])) { continue; }
                if (string.IsNullOrEmpty(parts[4])) { continue; }

                inst.Opcode = byte.Parse(parts[0], System.Globalization.NumberStyles.HexNumber);
                inst.IsExtended = int.Parse(parts[1]) > 0;
                inst.ExtraBytes = int.Parse(parts[2]);
                inst.AssemblerName = parts[3];
                inst.ClassName = parts[4];

                instructions.Add(inst);
                instructionsByClassName.Add(inst.ClassName, inst);
                if (inst.IsExtended)
                {
                    instructionsByExtendedOpcode.Add(inst.Opcode, inst);
                }
                else
                {
                    instructionsByOpcode.Add(inst.Opcode, inst);
                }
            }
        }
    }
}
