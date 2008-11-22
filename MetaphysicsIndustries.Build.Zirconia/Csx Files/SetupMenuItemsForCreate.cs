using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using MetaphysicsIndustries.Build;
using System.Text.RegularExpressions;
using MetaphysicsIndustries.Collections;

namespace csx
{
    public class SetupMenuItemsForCreate
    {
        public static void Main()
        {
            string filename = "ZirconiaControl.SetupMenuItemsForCreate.Generated.cs";
            string path = "..\\" + filename;

            DateTime programTime = File.GetLastWriteTime("SetupMenuItemsForCreate.cs");
            DateTime inputTime = File.GetLastWriteTime("SetupMenuItemsForCreate.txt");
            DateTime outfileTime = File.GetLastWriteTime(path);

            if (programTime >= outfileTime || inputTime >= outfileTime)
            {
                Dictionary<string, string> pairs = new Dictionary<string, string>();
                Set<string> abstracts = new Set<string>();

                GetInput(pairs, abstracts);

                WriteOutput(filename, path, pairs, abstracts);
            }
            else
            {
                Console.WriteLine("ZirconiaControl.SetupMenuItemsForCreate.Generated.cs is up to date.");
            }
        }

        private static void WriteOutput(string filename, string path, Dictionary<string, string> pairs, Set<string> abstracts)
        {
            Set<string> bases = new Set<string>(pairs.Values);

            string project = "MetaphysicsIndustries.Build.Zirconia";
            string author = "Richard Sartor";
            string company = "Metaphysics Industries, Inc.";
            string genDate = "Date Generated: " + Project.GenerateDate(DateTime.Now);

            using (StreamWriter writer = new StreamWriter(path))
            {
                WriteHeader(filename, project, author, company, genDate, writer);

                WriteCodeSection1(writer);

                WriteBaseClassMenuItems(bases, writer);

                WriteCodeSection2(writer);

                WriteMenuItems(pairs, abstracts, writer);

                WriteCodeSection3(writer);

            }
        }

        private static void WriteCodeSection3(StreamWriter writer)
        {
            writer.WriteLine("        }");
            writer.WriteLine("    }");
            writer.WriteLine("}");
            writer.WriteLine();
            writer.WriteLine();
        }

        private static void WriteMenuItems(Dictionary<string, string> pairs, Set<string> abstracts, StreamWriter writer)
        {
            foreach (string className in pairs.Keys)
            {
                string baseClass = pairs[className];

                if (baseClass == "ProjectElement")
                {
                    baseClass = string.Empty;
                }

                writer.WriteLine();
                if (pairs.ContainsValue(className))
                {
                    writer.WriteLine("            item = _create" + className + "Item;");
                }
                else
                {
                    //writer.WriteLine("            item = _createNamespaceItem;");
                    writer.WriteLine("            item = new ToolStripMenuItem(\"" + className + "\");");
                }
                if (!abstracts.Contains(className))
                {
                    writer.WriteLine("            item.Click += new EventHandler(CreateItem_Click<" + className + ", " + className + "InfoManager>);");
                }
                writer.WriteLine("            _create" + baseClass + "Item.DropDownItems.Add(item);");
            }
        }

        private static void WriteCodeSection2(StreamWriter writer)
        {
            writer.WriteLine();
            writer.WriteLine("        private void SetupMenuItemsForCreate()");
            writer.WriteLine("        {");
            writer.WriteLine("            ContextMenuStrip menu = ContextMenuStrip;");
            writer.WriteLine("            ToolStripMenuItem item;");
            writer.WriteLine("            ToolStripMenuItem item2;");
            writer.WriteLine();
            writer.WriteLine("            item2 = _createItem;");
        }

        private static void WriteBaseClassMenuItems(Set<string> bases, StreamWriter writer)
        {
            foreach (string b in bases)
            {
                if (b != "ProjectElement")
                {
                    writer.WriteLine("        private ToolStripMenuItem _create" + b + "Item = new ToolStripMenuItem(\"" + b + "\");");
                }
            }
        }

        private static void WriteCodeSection1(StreamWriter writer)
        {
            writer.WriteLine("using System;");
            writer.WriteLine("using System.Collections.Generic;");
            writer.WriteLine("using System.ComponentModel;");
            writer.WriteLine("using System.Data;");
            writer.WriteLine("using System.Drawing;");
            writer.WriteLine("using System.Text;");
            writer.WriteLine("using System.Windows.Forms;");
            writer.WriteLine("using MetaphysicsIndustries.Crystalline;");
            writer.WriteLine();
            writer.WriteLine("namespace MetaphysicsIndustries.Build.Zirconia");
            writer.WriteLine("{");
            writer.WriteLine("    public partial class ZirconiaControl : CrystallineControl");
            writer.WriteLine("    {");
        }

        private static void WriteHeader(string filename, string project, string author, string company, string genDate, StreamWriter writer)
        {
            string[] header = Project.GenerateHeader(
                filename,
                project,
                author,
                company,
                "A specialized form of the Crystalline control that constructs Build projects.",
                new DateTime(2008, 8, 25),
                genDate);

            writer.WriteLine();

            foreach (string headerLine in header)
            {
                writer.WriteLine(headerLine);
            }
        }

        private static void GetInput(Dictionary<string, string> pairs, Set<string> abstracts)
        {
            using (StreamReader reader = new StreamReader("SetupMenuItemsForCreate.txt"))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();

                    if (line.StartsWith("#")) { continue; }

                    string[] parts = line.Split(':');
                    if (parts.Length > 1)
                    {
                        if (parts[0].StartsWith("!"))
                        {
                            parts[0] = parts[0].Remove(0, 1);
                            abstracts.Add(parts[0]);
                        }
                        pairs.Add(parts[0], parts[1]);
                    }
                    else
                    {
                        Console.WriteLine("parts array length <= 1: \"" + line + "\"");
                    }
                }
            }
        }
    }
}
