using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using MetaphysicsIndustries.Build;
using System.Text.RegularExpressions;

namespace csx
{
    public class GenerateValueManagers
    {
        struct ValueManagerInfo
        {
            public ValueManagerInfo(bool ise, bool ize, int o, string t, string t2, string pn, string itn, string mis)
            {
                isSubElement = ise;
                isZirconiaElement = ize;
                over = o;
                type = t;
                text = t2;
                propertyName = pn;
                itemTypeName = itn;
                menuItemSource = mis;
            }

            public bool isSubElement;
            public bool isZirconiaElement;
            public int over;
            public string type;
            public string text;
            public string propertyName;
            public string itemTypeName;
            public string menuItemSource;
        }

        public static void Main()
        {
            using (StreamReader reader = new StreamReader("GenerateValueManagers.txt"))
            {
                //Console.WriteLine(DateTime.Now.Ticks.ToString());

                string project = "MetaphysicsIndustries.Build.Zirconia";
                string author = "Richard Sartor";
                string company = "Metaphysics Industries, Inc.";
                string genDate = "Date Generated: " + Project.GenerateDate(DateTime.Now);

                DateTime programTime = File.GetLastWriteTime("GenerateValueManagers.cs");
                DateTime inputTime = File.GetLastWriteTime("GenerateValueManagers.txt");

                while (!reader.EndOfStream)
                {
                    //break;
                    string line = reader.ReadLine();

                    if (string.IsNullOrEmpty(line) || line.Trim()[0] == '#')
                    {
                        continue;
                    }

                    //time`ClassName`abstract`inheritance`constraints`properties

                    string[] items = line.Split('`');

                    if (items.Length < 6) { continue; }

                    DateTime time = new DateTime(long.Parse(items[0]));
                    string className = items[1];
                    bool isAbstract = int.Parse(items[2]) > 0;
                    string inheritance = items[3].Trim();
                    string initGtp = items[4];
                    char[] sep = new char[]{'@'};
                    string[] constraints = items[5].Split(sep, StringSplitOptions.RemoveEmptyEntries);
                    string[] properties = items[6].Split(sep, StringSplitOptions.RemoveEmptyEntries);

                    List<ValueManagerInfo> infos = new List<ValueManagerInfo>();

                    foreach (string prop in properties)
                    {
                        string[] x = prop.Split('|');

                        if (x.Length < 6) { continue; }

                        bool isSubElement = int.Parse(x[0]) > 0;
                        bool isZirconiaElement = int.Parse(x[1]) > 0;
                        int over = int.Parse(x[2]);
                        string type = x[3];
                        string text = x[4];
                        string propertyName = x[5];
                        string itemTypeName = "";
                        string menuItemSource = type + "MenuItemSource";

                        if (x.Length >= 7 && !string.IsNullOrEmpty(x[6]))
                        {
                            itemTypeName = x[6];
                        }
                        if (x.Length >= 8 && !string.IsNullOrEmpty(x[7]))
                        {
                            menuItemSource = x[7];
                        }

                        ValueManagerInfo info;
                        info = new ValueManagerInfo(isSubElement, isZirconiaElement, over, type, text, propertyName, itemTypeName, menuItemSource);
                        infos.Add(info);
                    }

                    string cleanClassName = Regex.Replace(className, "\\<.*\\>", string.Empty);
                    string filename = cleanClassName + ".ValueManagers.Generated.cs";
                    string path = "..\\" + filename;

                    if (File.Exists(path))
                    {
                        DateTime outfileTime = File.GetLastWriteTime(path);
                        if (programTime < outfileTime && inputTime < outfileTime)
                        {
                            Console.WriteLine("Up to date: " + path);
                            continue;
                        }
                    }

                    Console.WriteLine("Generating file: " + path);
                    string[] header = Project.GenerateHeader(filename, project, author, company, "Sections, SubElements, and ValueManagers for " + className + ".", time, genDate);

                    using (StreamWriter writer = new StreamWriter(path))
                    {
                        writer.WriteLine();
                        foreach (string headerLine in header)
                        {
                            writer.WriteLine(headerLine);
                        }
                        writer.WriteLine();
                        writer.WriteLine("using System;");
                        writer.WriteLine("using System.Collections.Generic;");
                        writer.WriteLine("using System.Text;");
                        writer.WriteLine();
                        writer.WriteLine("namespace MetaphysicsIndustries.Build.Zirconia");
                        writer.WriteLine("{");
                        writer.Write("    public ");
                        if (isAbstract)
                        {
                            writer.Write("abstract ");
                        }
                        writer.Write("partial class ");
                        writer.Write(className);
                            writer.Write(" : ");
                            writer.Write(inheritance);
                        writer.WriteLine();
                        foreach (ValueManagerInfo info in infos)
                        {
                            if (info.isSubElement)
                            {
                                if (info.over <= 1)
                                {
                                    writer.Write("        , IValueContainer<");
                                    writer.Write(info.type);
                                    writer.Write(", ");
                                    writer.Write(className);
                                    writer.Write(".");
                                    //if (info.over > 1)
                                    //{
                                    //    writer.Write(cleanClassName);
                                    //}
                                    writer.Write(info.propertyName);
                                    writer.Write("DummyType>");
                                    writer.WriteLine();
                                }
                            }
                            else
                            {
                                if (info.over <= 1)
                                {
                                    writer.Write("        , ICollectionContainer<");
                                    writer.Write(info.type);
                                    writer.Write(", ");
                                    writer.Write(className);
                                    writer.Write(".");
                                    writer.Write(info.propertyName);
                                    writer.Write("DummyType>");
                                    writer.WriteLine();
                                }
                            }
                        } 
                        foreach (string constraint in constraints)
                        {
                            writer.Write("        where ");
                            writer.WriteLine(constraint);
                        }
                        writer.WriteLine("    {");

                        string elementName = className;

                        elementName = elementName.Replace("InfoManager", string.Empty);

                        writer.WriteLine("        public override string ElementName");
                        writer.WriteLine("        {");
                        writer.Write("            get { return \"");
                        writer.Write(elementName);
                        writer.WriteLine("\"; }");
                        writer.WriteLine("        }");

                        writer.Write("        public override void InitSections(ZirconiaElement<");
                        writer.Write(initGtp);
                        writer.WriteLine("> elem)");
                        writer.WriteLine("        {");
                        writer.WriteLine("            base.InitSections(elem);");
                        writer.WriteLine();
                        foreach (ValueManagerInfo info in infos)
                        {
                            if (info.isSubElement)
                            {
                            }
                            else
                            {
                                if (info.over == 0)
                                {
                                    AddSection(writer, info);
                                }
                                else if (info.over == 1)
                                {
                                    //call to overridable method
                                    writer.WriteLine("            AddSectionFor" + info.propertyName + "(elem);");
                                }
                                else if (info.over == 2)
                                {
                                    //we'll be overriding the method
                                }
                            }
                        }
                        writer.WriteLine("        }");
                        writer.WriteLine();

                        writer.Write("        public override void InitSubElements(ZirconiaElement<");
                        writer.Write(initGtp);
                        writer.WriteLine("> elem)");
                        writer.WriteLine("        {");
                        writer.WriteLine("            base.InitSubElements(elem);");
                        writer.WriteLine();
                        foreach (ValueManagerInfo info in infos)
                        {
                            if (info.isSubElement)
                            {
                                if (info.over == 0)
                                {
                                    AddSubElement(writer, info);
                                }
                                else if (info.over == 1)
                                {
                                    //call to overridable method
                                    writer.WriteLine("            AddSubElementFor" + info.propertyName + "(elem);");
                                }
                                else if (info.over == 2)
                                {
                                    //we'll be overriding the method
                                }
                            }
                            else
                            {
                                //section
                            }
                        }
                        writer.WriteLine("        }");
                        foreach (ValueManagerInfo info in infos)
                        {
                            if (info.isSubElement)
                            {
                                if (info.over == 1)
                                {
                                    //call to overridable method
                                    writer.WriteLine("        protected virtual void AddSubElementFor" + info.propertyName + "(ZirconiaElement<" + initGtp + "> elem)");
                                    writer.WriteLine("        {");
                                    AddSubElement(writer, info);
                                    writer.WriteLine("        }");
                                }
                                else if (info.over == 2)
                                {
                                    //we'll be overriding the method
                                    writer.WriteLine("        protected override void AddSubElementFor" + info.propertyName + "(ZirconiaElement<" + initGtp + "> elem)");
                                    writer.WriteLine("        {");
                                    writer.WriteLine("        }");
                                }
                                else if (info.over == 3)
                                {
                                    //override to add?
                                }
                            }
                            else
                            {
                                if (info.over == 1)
                                {
                                    //call to overridable method
                                    writer.WriteLine("        protected virtual void AddSectionFor" + info.propertyName + "(ZirconiaElement<" + initGtp + "> elem)");
                                    writer.WriteLine("        {");
                                    AddSection(writer, info);
                                    writer.WriteLine("        }");
                                }
                                else if (info.over == 2)
                                {
                                    //we'll be overriding the method
                                    writer.WriteLine("        protected override void AddSectionFor" + info.propertyName + "(ZirconiaElement<" + initGtp + "> elem)");
                                    writer.WriteLine("        {");
                                    writer.WriteLine("        }");
                                }
                                else if (info.over == 3)
                                {
                                    //override to add?
                                }
                            }
                        }

                        writer.WriteLine();
                        foreach (ValueManagerInfo info in infos)
                        {
                            if (info.over <= 1)
                            {
                                writer.Write("        public class ");
                                //if (info.over > 1)
                                //{
                                //    writer.Write(cleanClassName);
                                //}
                                writer.Write(info.propertyName);
                                writer.Write("DummyType { }");
                                writer.WriteLine();

                                //if (info.isSubElement && info.over <= 1)
                                //{
                                //    writer.Write("        public class ");
                                //    //if (info.over > 1)
                                //    //{
                                //    //    writer.Write(cleanClassName);
                                //    //}
                                //    writer.Write(info.propertyName);
                                //    writer.Write("DummyType { }");
                                //    writer.WriteLine();
                                //}
                                //else
                                //{
                                //    //section
                                //}
                            }
                        }
                        writer.WriteLine();
                        foreach (ValueManagerInfo info in infos)
                        {
                            if (info.isSubElement)
                            {
                                if (info.over <= 1)
                                {
                                    writer.Write("        ");
                                    writer.Write(info.type);
                                    writer.Write(" IValueContainer<");
                                    writer.Write(info.type);
                                    writer.Write(", ");
                                    writer.Write(className);
                                    writer.Write(".");
                                    writer.Write(info.propertyName);
                                    writer.Write("DummyType>.");

                                    writer.Write("Value");
                                    writer.WriteLine();
                                    writer.WriteLine("        {");
                                    writer.WriteLine("            get");
                                    writer.WriteLine("            {");
                                    writer.Write("                return ProjectElement.");
                                    writer.Write(info.propertyName);
                                    writer.Write(";");
                                    writer.WriteLine();
                                    writer.WriteLine("            }");
                                    writer.WriteLine("            set");
                                    writer.WriteLine("            {");
                                    writer.Write("                ProjectElement.");
                                    writer.Write(info.propertyName);
                                    writer.Write(" = value;");
                                    writer.WriteLine();
                                    writer.WriteLine("            }");
                                    writer.WriteLine("        }");

                                    //writer.Write("ApplyValue(");
                                    //writer.Write(info.type);
                                    //writer.Write(" value)");
                                    //writer.WriteLine();
                                    //writer.WriteLine("        {");
                                    //writer.Write("                ProjectElement.");
                                    //writer.Write(info.propertyName);
                                    //writer.WriteLine(" = value;");
                                    //writer.WriteLine("        }");
                                }
                            }
                            else
                            {
                                if (info.over <= 1)
                                {
                                    writer.Write("        ICollection<");
                                    writer.Write(info.type);
                                    writer.Write("> ICollectionContainer<");
                                    writer.Write(info.type);
                                    writer.Write(", ");
                                    writer.Write(className);
                                    writer.Write(".");
                                    writer.Write(info.propertyName);
                                    writer.Write("DummyType>.");

                                    writer.Write("Collection");
                                    writer.WriteLine();
                                    writer.WriteLine("        {");
                                    writer.WriteLine("            get");
                                    writer.WriteLine("            {");
                                    writer.Write("                return ProjectElement.");
                                    writer.Write(info.propertyName);
                                    writer.Write(";");
                                    writer.WriteLine();
                                    writer.WriteLine("            }");
                                    //writer.WriteLine("            set");
                                    //writer.WriteLine("            {");
                                    //writer.Write("                ProjectElement.");
                                    //writer.Write(info.propertyName);
                                    //writer.Write(" = value;");
                                    //writer.WriteLine();
                                    //writer.WriteLine("            }");
                                    writer.WriteLine("        }");
                                }
                            }
                        }
                        
                        writer.WriteLine("    }");
                        writer.WriteLine("}");
                        writer.WriteLine();
                        writer.WriteLine();
                    }
                }
            }
        }

        private static void AddSection(StreamWriter writer, ValueManagerInfo info)
        {
            writer.Write("            elem.Sections.Add(new ");

            string sectionTypeName = info.type + "ElementSection";

            if (!(string.IsNullOrEmpty(info.itemTypeName)))
            {
                sectionTypeName = info.itemTypeName;
            }

            writer.Write(sectionTypeName);
            writer.Write("(new CollectionValueManager<");
            writer.Write(info.type);
            writer.Write(", ");
            writer.Write(info.propertyName);
            writer.Write("DummyType>(this)));");

            writer.WriteLine();
        }

        private static void AddSubElement(StreamWriter writer, ValueManagerInfo info)
        {
            writer.Write("            elem.SubElements.Add(new ");

            string subElementTypeName = "SubElement<" + info.type + ">";

            if (!string.IsNullOrEmpty(info.itemTypeName))
            {
                subElementTypeName = info.itemTypeName;
            }
            else if (info.isZirconiaElement)
            {
                subElementTypeName = "ZirconiaSubElement<" + info.type + ">";
            }
            else
            {
            }

            writer.Write(subElementTypeName);

            writer.Write("(\"");
            writer.Write(info.text);
            writer.Write("\", new ValueManager<");
            writer.Write(info.type);
            writer.Write(", ");
            writer.Write(info.propertyName);
            writer.Write("DummyType>(this)");
            if (info.isZirconiaElement)
            {
                writer.Write(", new ");
                writer.Write(info.menuItemSource);
                //writer.Write(info.type);
                //writer.Write("MenuItemSource()");
                writer.Write("()");
            }
            writer.Write("));");

            writer.WriteLine();
        }
    }
}
