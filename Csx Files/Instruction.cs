using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace csx
{
    [DebuggerDisplay("{AssemblerName}   {ClassName}")]
    public struct Instruction
    {
        public byte Opcode;
        public bool IsExtended;
        public bool OpcodeField;
        public int ExtraBytes;
        public int StackItemsPopped;
        public int StackItemsPushed;
        public string AssemblerName;
        public string ClassName;
        public string BaseClass;
        public string CreationDate;

        public override string ToString()
        {
            return AssemblerName + "   " + ClassName;
        }



        public static Instruction[] GetInstructions()//Set<Instruction> instructions, Dictionary<string, Instruction> instructionsByClassName, Dictionary<byte, Instruction> instructionsByOpcode, Dictionary<byte, Instruction> instructionsByExtendedOpcode)
        {
            Environment.CurrentDirectory = "C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\Csx Files\\";

            string[] lines = File.ReadAllLines("Opcodes.txt");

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
                    inst.BaseClass = "Opcode";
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
