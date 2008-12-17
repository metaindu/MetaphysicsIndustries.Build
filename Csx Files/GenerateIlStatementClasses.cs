using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;
using MetaphysicsIndustries.Collections;

namespace csx
{
    public class GenerateIlStatementClasses
    {
        public struct Instruction
        {
            public string Opcode;
            public int ExtraBytes;
            public string AssemblerName;
            public string ClassName;
        }

        public static void Main()
        {
            Set<Instruction> instructions = new Set<Instruction>();
            Dictionary<string, Set<Instruction>> instructionsByClassName = new Dictionary<string, Set<Instruction>>();
            Dictionary<string, Set<Instruction>> instructionsByOpcode = new Dictionary<string, Set<Instruction>>();

            GetInstructions(instructions, instructionsByClassName, instructionsByOpcode);
        }

        private static void GetInstructions(Set<Instruction> instructions, Dictionary<string, Set<Instruction>> instructionsByClassName, Dictionary<string, Set<Instruction>> instructionsByOpcode)
        {
            string[] lines = File.ReadAllLines("IlStatement_OpcodeTable.txt");

            foreach (string line in lines)
            {
                if (Regex.IsMatch(line, @"^\s*(\#|$)")) { continue; }

                string[] parts = line.Split('`');

                Instruction inst = new Instruction();

                if (parts.Length < 4) { continue; }
                if (string.IsNullOrEmpty(parts[0])) { continue; }
                if (string.IsNullOrEmpty(parts[1])) { continue; }
                if (string.IsNullOrEmpty(parts[2])) { continue; }
                if (string.IsNullOrEmpty(parts[3])) { continue; }

                inst.Opcode = parts[0];
                inst.ExtraBytes = int.Parse(parts[1]);
                inst.AssemblerName = parts[2];
                inst.ClassName = parts[3];

                instructions.Add(inst);

                if (!instructionsByClassName.ContainsKey(inst.ClassName))
                {
                    instructionsByClassName[inst.ClassName] = new Set<Instruction>();
                }
                instructionsByClassName[inst.ClassName].Add(inst);

                if (!instructionsByOpcode.ContainsKey(inst.Opcode))
                {
                    instructionsByOpcode[inst.Opcode] = new Set<Instruction>();
                }
                instructionsByOpcode[inst.Opcode].Add(inst);
            }
        }
    }
}
