using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;
//using MetaphysicsIndustries.Emerald;
//using MetaphysicsIndustries.Ruby;
using MetaphysicsIndustries.Zirconia;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;
using System.Reflection;
using MetaphysicsIndustries.Emerald;
using MetaphysicsIndustries.Utilities;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Runtime.Serialization;
//using MetaphysicsIndustries.Sapphire;

namespace MetaphysicsIndustries.Build.TestApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        //private void flowChartToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    OpenTestWindow<FlowCharterControl>("FlowCharter");
        //}

        private void rubyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //OpenTestWindow<RubyControl>("Ruby");
        }

        private void emeraldToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //OpenTestWindow<EmeraldControl>("Emerald");
        }

        protected void OpenTestWindow<T>(string caption)
            where T : CrystallineControl, new()
        {
            CrystallineContainerForm form;

            form = new CrystallineContainerForm(new T(), caption);

            form.ShowDialog(this);
        }

        private void generateCodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //get a folder to put the files
            //select language?

            //gather types in project
            //create renderer

            //foreach type
            //open file
            //overwrite?
            //write to file
            //close file
        }

        private void verifyProjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VerifyProject();
        }

        private void generateCodeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (VerifyProject())
            {
                CSharpRenderer renderer = new CSharpRenderer();
                Dictionary<Type, string> result;

                result = (Dictionary<Type, string>)renderer.RenderProject(zirconiaControl1.Project);

                string pwd1 = System.IO.Directory.GetCurrentDirectory();

                FolderBrowserDialog folders = new FolderBrowserDialog();
                folders.Description = "Select the destination folder for the files.";
                if (folders.ShowDialog(this) == DialogResult.OK)
                {
                    string path = folders.SelectedPath;
                    System.IO.Directory.SetCurrentDirectory(folders.SelectedPath);

                    foreach (Type type in result.Keys)
                    {
                        string fileContents = result[type];

                        using (System.IO.StreamWriter writer = new System.IO.StreamWriter(path + "\\" + type.Name + ".cs"))
                        {
                            writer.Write(fileContents);
                        }
                    }

                    System.IO.Directory.SetCurrentDirectory(pwd1);
                }
            }
        }

        private bool VerifyProject()
        {
            ClearVerificationNotifiers();

            CSharpVerifier verifier = new CSharpVerifier();

            VerificationReport report;

            report = verifier.VerifyProject(zirconiaControl1.Project);

            if (report.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("There were errors:");
                foreach (VerificationReportEntry entry in report)
                {
                    sb.AppendLine(entry.Description);
                }
                MessageBox.Show(this, sb.ToString());
                return false;
            }

            return true;
        }

        private void ClearVerificationNotifiers()
        {
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
            //{
            //    try
            //    {
            //        Deserializer des = new Deserializer();
            //        des.LoadFile(openFileDialog1.FileName);
            //        object[] graph = des.GenerateObjects();
            //        //Set<ZirconiaElementBase> _activeLayoutCalc_elements = new Set<ZirconiaElementBase>();
            //        //foreach (object obj in graph)
            //        //{
            //        //    if (obj is ZirconiaElementBase)
            //        //    {
            //        //        _activeLayoutCalc_elements.Add((ZirconiaElementBase)obj);
            //        //    }
            //        //}

            //        //zirconiaControl1.ResetContent();
            //        //foreach (ZirconiaElementBase ent in _activeLayoutCalc_elements)
            //        //{
            //        //    zirconiaControl1.AddElement(ent);
            //        //    foreach (Path path in ent.Inbound)
            //        //    {
            //        //        zirconiaControl1.AddPath(path);
            //        //    }
            //        //    foreach (Path path in ent.Outbound)
            //        //    {
            //        //        zirconiaControl1.AddPath(path);
            //        //    }
            //        //}

            //        zirconiaControl1.ResetContent();
            //        foreach (object obj in graph)
            //        {
            //            if (obj is ZirconiaElementBase)
            //            {
            //                ZirconiaElementBase ent = (ZirconiaElementBase)obj;

            //                zirconiaControl1.AddElement(ent);
            //                foreach (Path path in ent.Inbound)
            //                {
            //                    zirconiaControl1.AddPath(path);
            //                }
            //                foreach (Path path in ent.Outbound)
            //                {
            //                    zirconiaControl1.AddPath(path);
            //                }

            //                if (ent is ZirconiaElement<Project>)
            //                {
            //                    zirconiaControl1.SetRootElement(ent);
            //                }
            //            }
            //            else if (obj is ProjectElement)
            //            {
            //                //ignore for now
            //            }
            //        }
            //    }
            //    catch (Exception ee)
            //    {
            //        MessageBox.Show(this, "There was an error: " + ee.ToString());
            //    }
            //}
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (saveFileDialog1.ShowDialog(this) == DialogResult.OK)
            //{
            //    Serializer ser = new Serializer();
            //    ser.SerializeObjects(ProjectElement.DecideAssemblyVersion, zirconiaControl1.RootElement, zirconiaControl1.Root);
            //    ser.WriteContents(saveFileDialog1.FileName);
            //}
        }

        private void renderAssemblyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (VerifyProject())
            {
                CilRenderer renderer = new CilRenderer();
                byte[] result;

                result = (byte[])renderer.RenderProject(zirconiaControl1.Project);

                string pwd1 = System.IO.Directory.GetCurrentDirectory();

                if (saveFileDialogForAssemblies.ShowDialog(this) == DialogResult.OK)
                {
                    System.IO.File.WriteAllBytes(saveFileDialogForAssemblies.FileName, result);
                }
            }
        }

        private void parseCodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CodeParserForm form = new CodeParserForm();
            form.ShowDialog(this);
        }

        private void sapphireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //OpenTestWindow<SapphireControl>("Sapphire");
        }

        public class SerializationTestClass
        {
            public SerializationTestClass()
            {
                Objects[0] = "asdf";
                Objects[1] = 45;
                Objects[2] = 1.2345f;
                Objects[3] = new TestClass();
                Objects[4] = new int[] { 1, 2, 3 };

                dictionary["qwerty"] = 1234;
            }

            public Dictionary<string, int> dictionary = new Dictionary<string, int>();
            public object[] Objects = new object[5];
            public string str = "zxcv";
            public int number = 5678;
        }

        SerializationTestClass _serializationTestObject = new SerializationTestClass();

        private void serializationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (saveFileDialog1.ShowDialog(this) == DialogResult.OK)
            //{
            //    Serializer ser = new Serializer();
            //    ser.SerializeObjects(ProjectElement.DecideAssemblyVersion, _serializationTestObject);
            //    ser.WriteContents(saveFileDialog1.FileName);
            //}
        }

        private void deserializationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
            //{
            //    try
            //    {
            //        Deserializer des = new Deserializer();
            //        des.LoadFile(openFileDialog1.FileName);
            //        object[] graph = des.GenerateObjects();

            //        _serializationTestObject = (SerializationTestClass)graph[0];
            //    }
            //    catch (Exception ee)
            //    {
            //        MessageBox.Show(this, "There was an error: " + ee.ToString());
            //    }
            //}
        }

        private void testCsxMethodToolStripMenuItem_Click(object sender, EventArgs e)
        {
            csx.GenerateIlStatementClasses.Main();
        }

        public interface ITestInterface
        {
            int Value { get; }
        }

        public struct TestStruct : ITestInterface
        {
            public TestStruct(int value)
            {
                _value = value;
            }

            private int _value;

            public int Value
            {
                get { return _value; }
                set { _value = value; }
            }

        }
        public class DisassemblerTestMethodContainerClass
        {
            public string TheField = "asdf";

            public string MethodCalls(int x, string y, params float[] numbers)
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine();
                sb.AppendLine(TheField);
                sb.AppendLine();
                sb.AppendLine("abcdefghijklmnopqrstuvwxyz");
                sb.AppendLine("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
                sb.AppendLine("0123456789");
                sb.AppendLine("`~!@#$%^&*()-_=+\\|");
                sb.AppendLine("[{]};:\'\",<.>/?");
                sb.AppendLine();
                sb.AppendLine(x.ToString());
                sb.AppendLine();
                sb.AppendLine(y);
                sb.AppendLine();

                return sb.ToString();
            }

            public string ForeachArray(int x, string y, params float[] numbers)
            {
                StringBuilder sb = new StringBuilder();

                foreach (float num in numbers)
                {
                    sb.AppendLine(num.ToString());
                }

                return sb.ToString();
            }

            public string If(int x, string y, params float[] numbers)
            {
                StringBuilder sb = new StringBuilder();

                RectangleF rect = new RectangleF(new PointF(1, 2), new SizeF(3, 4));
                if (rect.X > 0)
                {
                    sb.AppendFormat("{{ {0}, {1}, {2}, {3} }}", rect.X, rect.Y, rect.Width, rect.Height);
                }

                return sb.ToString();
            }

            public string IfElse(int x, string y, params float[] numbers)
            {
                string value;

                if (x % 2 == 0)
                {
                    value = ("even");
                }
                else
                {
                    value = ("odd");
                }

                return value;
            }

            public string ForLoop(int x, string y, params float[] numbers)
            {
                StringBuilder sb = new StringBuilder();
                int i;
                int j;
                int k;
                string comment;

                for (i = 0; i < numbers.Length; i++)
                {
                    sb.AppendLine(i.ToString());
                }

                return sb.ToString();
            }

            public string ForeachList(int x, string y, params float[] numbers)
            {
                StringBuilder sb = new StringBuilder();
                List<float> numbers2 = new List<float>();

                numbers2.Add(1.5f);
                numbers2.Add(1.15f);
                numbers2.Add(4.5f);

                foreach (float num in numbers2)
                {
                    sb.AppendLine(num.ToString());
                }

                return sb.ToString();
            }

            //public string TestMethod(int x, string y, params float[] numbers)
            //{
            //    string comment = "Starting the method";
            //    StringBuilder sb = new StringBuilder();
            //    ITestInterface iti = new TestStruct(5);
            //    List<float> numbers2 = new List<float>();

            //    comment = "Method calls";

            //    comment = "foreach array";

            //    comment = "if";

            //    comment = "for loop array";
            //    int i;
            //    for (i = 0; i < numbers.Length; i++)
            //    {
            //        sb.Append(i);
            //        sb.Append(" is ");
            //        comment = "if else";
            //        if (i % 2 == 0)
            //        {
            //            sb.Append("even");
            //        }
            //        else
            //        {
            //            sb.Append("odd");
            //        }
            //        comment = "if else complete";
            //    }

            //    comment = "Adding numbers to the node";

            //    comment = "return";
            //    return sb.ToString();
            //}
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            fortran();

            this.Close();

            //MethodInfo mb = typeof(DisassemblerTestMethodContainerClass).GetMethod("MethodCalls");
            //MethodInfo mb = typeof(DisassemblerTestMethodContainerClass).GetMethod("ForeachArray");
            //MethodInfo mb = typeof(DisassemblerTestMethodContainerClass).GetMethod("If");
            MethodInfo mi = typeof(DisassemblerTestMethodContainerClass).GetMethod("IfElse");
            //MethodInfo mb = typeof(DisassemblerTestMethodContainerClass).GetMethod("ForLoop");
            //MethodInfo mb = typeof(DisassemblerTestMethodContainerClass).GetMethod("ForeachList");



            //DecompilerJewel control = new DecompilerJewel(mb);
            //CrystallineContainerForm form = new CrystallineContainerForm(control, "Decompiler Jewel");
            //form.ShowDialog(this);

            //decompilerToolStripMenuItem_Click(sender, e);
            //disassemblerToolStripMenuItem_Click(sender, e);
            decompiler2ToolStripMenuItem_Click(sender, e);

            //this.Close();
        }

        private void fortran()
        {
            while (true)
            {
                try
                {
                    List<string> lines = new List<string>();

                    lines.AddRange(System.IO.File.ReadAllLines(@"C:\Metaphysics Industries\Projects\clients\Givler Engineering\hmr52\COPYIN.for"));

                    Dictionary<int, int> matchup = new Dictionary<int, int>();
                    Dictionary<int, int> matchup2 = new Dictionary<int, int>();

                    int i;
                    for (i = 0; i < lines.Count; i++)
                    {
                        string line = lines[i];

                        if (line[0] == 'C' || Regex.IsMatch(line, @"^\s*$"))
                        {
                            lines.RemoveAt(i);
                            i--;
                            continue;
                        }

                        if (char.IsDigit(line[1]))
                        {
                            //label
                            int label = int.Parse(line.Substring(1, 4).Trim());

                            matchup[label] = i;
                            matchup2[i] = label;
                        }

                        while (i < lines.Count - 1 && lines[i + 1].Length > 5 && char.IsDigit(lines[i + 1][5]))
                        {
                            line += lines[i + 1].Substring(6);
                            lines[i] = line;
                            lines.RemoveAt(i + 1);
                        }

                        line = line.Substring(6).Trim();
                        lines[i] = line;
                    }

                    System.IO.File.WriteAllLines(@"C:\Documents and Settings\izrik\Desktop\New Folder (3)\hmr52\COPYIN_2.for", lines.ToArray());

                    Dictionary<int, int> doStatements = new Dictionary<int, int>();

                    List<EmeraldElement> elems = new List<EmeraldElement>();
                    for (i = 0; i < lines.Count; i++)
                    {
                        string label = lines[i];
                        if (matchup2.ContainsKey(i))
                        {
                            label = matchup2[i].ToString() + " " + label;
                        }
                        EmeraldElement elem = new EmeraldElement(label);
                        elems.Add(elem);
                        elem.Location = new PointF(0, i * 100);

                        if (i > 0 && !lines[i - 1].StartsWith("GO TO") && !lines[i - 1].StartsWith("CONTINUE"))
                        {
                            EmeraldPath path = new EmeraldPath();
                            path.From = elems[i - 1];
                            path.To = elem;
                        }

                        Match m = Regex.Match(lines[i], @"DO\s+(\d+)");
                        if (m != null && m.Success)
                        {
                            int labelindex = int.Parse(m.Groups[1].Value);
                            doStatements[i] = labelindex;
                        }
                    }

                    for (i = 0; i < lines.Count; i++)
                    {
                        string line = lines[i];

                        Match m = Regex.Match(line, @"GO\s+TO\s+(\d+)");
                        if (m != null && m.Success)
                        {
                            int label = int.Parse(m.Groups[1].Value);
                            int index = matchup[label];

                            EmeraldPath path = new EmeraldPath();
                            path.From = elems[i];
                            path.To = elems[index];
                        }

                        m = Regex.Match(line, @"GO TO \(([\d ,]+)\)");
                        if(m!=null&&m.Success)
                        {
                            string[] labels = m.Groups[1].Value.Replace(" ", string.Empty).Split(',');
                            foreach (string str in labels)
                            {
                                int label = int.Parse(str);
                                int labelindex = matchup[label];

                                EmeraldPath path = new EmeraldPath();
                                path.From = elems[i];
                                path.To = elems[labelindex];
                            }
                        }
                    }

                    foreach (int index in doStatements.Keys)
                    {
                        int label = doStatements[index];
                        int targetindex = matchup[label];

                        EmeraldPath path = new EmeraldPath();
                        path.From = elems[targetindex];
                        path.To = elems[index];

                        if (targetindex < lines.Count - 1)
                        {
                            path = new EmeraldPath();
                            path.From = elems[index];
                            path.To = elems[targetindex + 1];
                        }
                    }

                    for (i = 0; i < elems.Count - 1; i++)
                    {
                        EmeraldElement elem1 = elems[i];
                        EmeraldElement elem2 = elems[i + 1];

                        elem1.Location = new PointF(100, 100 + 100 * i);

                        if (elem1.Outbound.Count == 1 &&
                            elem2.Inbound.Count == 1 &&
                            Collection.GetFirst<Path>(elem1.Outbound).To == elem2)
                        {
                            elem1.Text += "\r\n" + elem2.Text;
                            elem1.Outbound.Clear();
                            Collection.AddRange<Path, Path>(elem1.Outbound, elem2.Outbound);
                            elem2.Outbound.Clear();
                            elems.RemoveAt(i + 1);
                            i--;
                        }
                    }

                    foreach (EmeraldElement elem in elems)
                    {
                        foreach (Path path in elem.Inbound)
                        {
                            if (path is EmeraldPath)
                            {
                                (path as EmeraldPath).PlaceBox();
                            }
                        }
                        foreach (Path path in elem.Outbound)
                        {
                            if (path is EmeraldPath)
                            {
                                (path as EmeraldPath).PlaceBox();
                            }
                        }
                    }

                    Set<Entity> entities = new Set<Entity>();
                    entities.AddRange(elems);
                    foreach (EmeraldElement elem in elems)
                    {
                        entities.AddRange(elem.Inbound);
                        entities.AddRange(elem.Outbound);
                    }

                    EmeraldControl control = new EmeraldControl();
                    CrystallineContainerForm form = new CrystallineContainerForm(control, "Fortran map");

                    ImportEntities(entities.ToArray(), control);

                    form.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "There was an error: \r\n" + ex);
                }
            }
        }

        private void disassemblerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Disassembler dis = new Disassembler();

            MethodInfo mi = typeof(DisassemblerTestMethodContainerClass).GetMethod("TestMethod");

            DisassemblyManager man;
            IlStatement[] il = dis.Disassemble(mi, out man);

            string content = Disassembler.RenderDisassembly(man);
            System.IO.File.WriteAllText("C:\\Documents and Settings\\izrik\\Desktop\\zirconia\\disasm\\st.txt", content);


            this.Close();
        }

        private void decompiler2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VersionTolerantSerializationBinder binder = new VersionTolerantSerializationBinder();

            System.Type __BinaryParser = binder.BindToType("mscorlib", "System.Runtime.Serialization.Formatters.Binary.__BinaryParser");
            System.Type ObjectReader = binder.BindToType("mscorlib", "System.Runtime.Serialization.Formatters.Binary.ObjectReader");
            System.Type DelegateSerializationHolder = binder.BindToType("mscorlib", "System.DelegateSerializationHolder");

            BindingFlags flags =
                BindingFlags.Instance |
                BindingFlags.Static |
                BindingFlags.Public |
                BindingFlags.NonPublic;

            MethodInfo[] mis =
                new MethodInfo[]{
                    __BinaryParser.GetMethod("Run", flags, null, System.Type.EmptyTypes,null),

                    ObjectReader.GetMethod("Deserialize", flags, null , new System.Type[]{
                        typeof(System.Runtime.Remoting.Messaging.HeaderHandler ),
                        __BinaryParser,
                        typeof(bool), 
                        typeof(bool), 
                        typeof(System.Runtime.Remoting.Messaging.IMethodCallMessage)},null),

                    typeof(System.Runtime.Serialization.Formatters.Binary.BinaryFormatter).GetMethod("Deserialize", flags, null , new System.Type[]{
                        typeof(System.IO.Stream ),
                        typeof(System.Runtime.Remoting.Messaging.HeaderHandler ),
                        typeof(bool),
                        typeof(bool),
                        typeof(System.Runtime.Remoting.Messaging.IMethodCallMessage )},null),

                    DelegateSerializationHolder.GetMethod("GetDelegateSerializationInfo", flags, null, new System.Type[] { 
                        typeof(SerializationInfo), 
                        typeof(System.Type), 
                        typeof(object), 
                        typeof(MethodInfo), 
                        typeof(int)},null),
                };

            DisassemblyManager man;
            Disassembler dis = new Disassembler();

            foreach (MethodInfo mi in mis)
            {
                IlStatement[] il = dis.Disassemble(mi, out man);
                //Entity[] entites = EmeraldGraphFromIlStatements(il, man);

                //EmeraldControl control = new EmeraldControl();
                //ImportEntities(entites, control);
                //CrystallineContainerForm form = new CrystallineContainerForm(control, "Disassembly for " + mi.ReflectedType.Name + "." + mi.Name);

                //form.ShowDialog(this);
                DisplayIlStatementDiagram(il);
            }
        }

        private static void ImportEntities(Entity[] entities, CrystallineControl control)
        {
            control.ImportEntities(entities);

            //Set<Element> elements = new Set<Element>();
            //Set<Path> paths = new Set<Path>();

            //foreach (Entity ent in entities)
            //{
            //    if (ent is EmeraldElement)
            //    {
            //        elements.Add((EmeraldElement)ent);
            //    }
            //    else if (ent is EmeraldPath)
            //    {
            //        paths.Add((EmeraldPath)ent);
            //    }
            //}

            //Dictionary<Element, Path[]> outbound = new Dictionary<Element, Path[]>();
            //Dictionary<Element, Path[]> inbound = new Dictionary<Element, Path[]>();

            //foreach (Element elem in elements)
            //{
            //    outbound[elem] = Collection.ToArray(elem.Outbound);
            //    inbound[elem] = Collection.ToArray(elem.Inbound);
            //}

            //control.Elements.AddRange(elements);
            //control.Paths.AddRange(paths);

            //foreach (Element elem in elements)
            //{
            //    Collection.AddRange(elem.Outbound, outbound[elem]);
            //    Collection.AddRange(elem.Inbound, inbound[elem]);
            //}
        }

        private Entity[] EmeraldGraphFromIlStatements(IlStatement[] statements, DisassemblyManager man)
        {
            throw new NotImplementedException();
            //Set<Entity> entities = new Set<Entity>();

            //foreach (IlStatement ilst in statements)
            //{
            //}
        }

        private void decompilerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Disassembler dis = new Disassembler();
            DisassemblyManager man;
            Decompiler dec = new Decompiler();

            MethodInfo mi = typeof(DisassemblerTestMethodContainerClass).GetMethod("TestMethod");

            IlStatement[] il = dis.Disassemble(mi, out man);


            //DisplayIlStatementDiagram(il);




            Statement[] st = dec.Decompile(il, Callback2, this);

            Namespace n = new Namespace();
            n.Name = "MetaphysicsIndustries.Build.TestApp";
            Class c = new Class();
            c.Name = "DisassemblerTestMethodContainerClass";
            c.Visibility = TypeVisibility.Public;
            n.Types.Add(c);
            Method method = new Method();
            method.Accessibility = MemberAccessibility.Public;
            method.ReturnType = SystemTypes.String;
            method.Name = "TestMethod";
            Collection.AddRange<Parameter, Parameter>(method.Parameters, man.Parameters);
            Collection.AddRange<LocalVar, LocalVar>(method.LocalVars, man.LocalVars);
            method.Statements.AddRange(st);

            CSharpRenderer csr = new CSharpRenderer();
            string content = csr.RenderType(c);
            System.IO.File.WriteAllText("C:\\Documents and Settings\\izrik\\Desktop\\zirconia\\decomp\\st.txt", content);


        }

        private string GetAssemblerName(IlStatement ilst)
        {
            return ilst.AssemblerName;
        }

        private void DisplayIlStatementDiagram(IlStatement[] il)
        {
            EmeraldControl control = new EmeraldControl();
            CrystallineContainerForm form = new CrystallineContainerForm(control, "IlStatements");

            Dictionary<IlStatement, EmeraldElement> matchup = new Dictionary<IlStatement, EmeraldElement>();

            int i = 1;
            foreach (IlStatement ilst in il)
            {
                EmeraldElement elem = new EmeraldElement(ilst.AssemblerName);
                matchup[ilst] = elem;

                elem.Location = new PointF(i * 100, 100);
                control.Entities.Add(elem);
                i++;
            }

            for (i = 0; i < il.Length; i++)
            {
                IlStatement ilst = il[i];
                EmeraldElement cur = matchup[ilst];

                IlStatement prev = null;
                if (i > 0)
                {
                    prev = il[i - 1];
                    if (!(prev is BranchUnconditionalIlStatement) &&
                        !(prev is ThrowIlStatement) &&
                        !(prev is ReturnIlStatement))
                    {
                        EmeraldPath path = new EmeraldPath();
                        control.Entities.Add(path);
                        //path.StateTransitionBox.Visible = false
                        path.From = matchup[il[i - 1]];
                        path.To = cur;
                    }
                }

                if (ilst is BranchIlStatement)
                {
                    EmeraldElement target = matchup[(ilst as BranchIlStatement).Target];
                    float dist = (cur.Location - target.Location).Length;
                    EmeraldPath path = new EmeraldPath();
                    control.Entities.Add(path);
                    path.From = cur;
                    path.To = target;
                    path.StateTransitionBox.Location = new PointF(Math.Min(cur.Left, target.Left) + dist / 2, 100 + dist / 2);
                }
                else if (ilst is SwitchIlStatement)
                {
                    int k = 0;
                    SwitchIlStatement sw = (ilst as SwitchIlStatement);
                    foreach (IlStatement target in sw.Targets)
                    {
                        EmeraldElement targetElem = matchup[target];
                        float dist = (cur.Location - targetElem.Location).Length;
                        EmeraldPath path = new EmeraldPath();
                        control.Entities.Add(path);
                        path.From = cur;
                        path.To = targetElem;
                        path.StateTransitionBox.Location = new PointF(Math.Min(cur.Left, targetElem.Left) + dist / 2, 100 *(k+1));
                        k++;
                    }
                }
                
            }

            form.ShowDialog(this);
        }
        private int GetTotalInstructionSize(IlStatement ilst)
        {
            throw new NotImplementedException();
        }

        public static void Callback2(IlStatement[] statements, DecompilerFlow[] flows, object param)
        {
            IWin32Window window = (IWin32Window)param;

            EmeraldControl control = new EmeraldControl();
            CrystallineContainerForm form = new CrystallineContainerForm(control, "Decompiler Flows");

            EmeraldElement[] elements = new EmeraldElement[flows.Length];

            int i;
            Dictionary<DecompilerFlow, int> indexes = new Dictionary<DecompilerFlow, int>();
            for (i = 0; i < flows.Length; i++)
            {
                indexes[flows[i]] = i;
            }

            for (i = 0; i < flows.Length; i++)
            {
                EmeraldElement elem = new EmeraldElement(flows[i].Label);
                elements[i] = elem;
                elem.Location = new PointF(100 * (i + 1), 100);
                control.Entities.Add(elem);
            }

            for (i = 0; i < flows.Length; i++)
            {
                EmeraldElement elem = elements[i];
                DecompilerFlow flow = flows[i];
                foreach (DecompilerFlow target in flow.Targets)
                {
                    EmeraldPath path = new EmeraldPath();
                    path.From = elem;
                    int index = indexes[target];
                    path.To = elements[index];
                    control.Entities.Add(path);
                    if (index == i + 1)
                    {
                    }
                    else if (index > i + 1)
                    {
                        path.StateTransitionBox.Y += 50 * (float)Math.Log10(Math.Abs(index - i));
                    }
                    else if (index < i)
                    {
                        path.StateTransitionBox.Y -= 50 * (float)Math.Log10(Math.Abs(index - i));
                    }
                    else if (index == i)
                    {
                        Debug.Fail("Instruction targets itself");
                        path.StateTransitionBox.Location = path.From.Location + new Vector(0, -25);
                    }
                }
            }


            form.ShowDialog(window);
        }

        public static void Callback(IlStatement[] statements, Set<IlStatement> nodesOfIntereset, Set<List<IlStatement>> bags, Dictionary<IlStatement, List<IlStatement>> bagFromIlStatement, object param)
        {
            IWin32Window window = (IWin32Window)param;

            EmeraldControl control = new EmeraldControl();
            CrystallineContainerForm form = new CrystallineContainerForm(control, "Disassembly Control Flow");

            Dictionary<IlStatement, int> index = new Dictionary<IlStatement, int>();
            Dictionary<List<IlStatement>, EmeraldElement> matchup = new Dictionary<List<IlStatement>, EmeraldElement>();

            Dictionary<List<IlStatement>, IlStatement> lastStatementInBag = new Dictionary<List<IlStatement>, IlStatement>();

            foreach (IlStatement il in statements)
            {
                lastStatementInBag[bagFromIlStatement[il]] = il;
            }

            int i;
            for (i = 0; i < statements.Length; i++)
            {
                index[statements[i]] = i;
            }

            List<List<IlStatement>> bagsInOrder = new List<List<IlStatement>>(bags);
            bagsInOrder.Sort(delegate(List<IlStatement> x, List<IlStatement> y) { return index[lastStatementInBag[x]].CompareTo(index[lastStatementInBag[y]]); });

            List<List<IlStatement>> orderedBagsInOrder = new List<List<IlStatement>>();


            i = 1;
            MethodInfo mi = typeof(DisassemblerTestMethodContainerClass).GetMethod("TestMethod");
            DisassemblyManager man = new DisassemblyManager(mi);

            int k = 0;

            foreach (List<IlStatement> bag in bagsInOrder)
            {
                List<IlStatement> statementsInOrder = new List<IlStatement>(bag);
                statementsInOrder.Sort(delegate(IlStatement x, IlStatement y) { return index[x].CompareTo(index[y]); });

                orderedBagsInOrder.Add(statementsInOrder);

                foreach (IlStatement ilst in statementsInOrder)
                {
                    man.ByteOffsetsByStatement[ilst] = k;
                    k++;// += ilst.TotalInstructionSize;
                }
            }

            List<EmeraldElement> elements = new List<EmeraldElement>();
            foreach (List<IlStatement> bag in orderedBagsInOrder)
            {
                int stack = 0;
                foreach (IlStatement ilst in bag)
                {
                    stack += ilst.StackItemsPushed - ilst.StackItemsPopped;
                }

                //List<IlStatement> statementsInOrder = new List<IlStatement>(bag);
                //statementsInOrder.Sort(delegate(IlStatement x, IlStatement y) { return index[x].CompareTo(index[y]); });

                man.IlStatements.Clear();
                man.IlStatements.AddRange(bag);

                string text = Disassembler.RenderDisassemblyBody(man);

                //text = "[" + stack.ToString() + "] " + string.Join("\r\n", GetAssemblerNames(statementsInOrder.ToArray()));

                EmeraldElement elem = new EmeraldElement(text);
                matchup[bagsInOrder[i - 1]] = elem;
                //_activeLayoutCalc_elements.Add(ent);
                elem.Location = new PointF(i * 100, 100);
                control.Entities.Add(elem);
                i++;
            }

            foreach (IlStatement il in nodesOfIntereset)
            {
                if (il is BranchIlStatement)
                {
                    EmeraldElement source = //_activeLayoutCalc_elements[index[il]];
                        matchup[bagFromIlStatement[il]];
                    EmeraldElement target = //_activeLayoutCalc_elements[index[(il as BranchIlStatement).Target]];
                        matchup[bagFromIlStatement[(il as BranchIlStatement).Target]];
                    EmeraldPath path = new EmeraldPath();
                    control.Entities.Add(path);
                    path.From = source;
                    path.To = target;
                    path.StateTransitionBox.Text = "b";
                }
            }

            foreach (List<IlStatement> bag in bags)
            {
                IlStatement last = lastStatementInBag[bag];
                if (!(last is BranchUnconditionalIlStatement))
                //last.IlByte != 0x2b && last.IlByte != 0x38)
                {
                    //everything but unconditional branches
                    i = index[last];
                    if (i < statements.Length - 1)
                    {
                        EmeraldPath path = new EmeraldPath();
                        control.Entities.Add(path);
                        path.From = matchup[bag];
                        path.To = matchup[bagFromIlStatement[statements[i + 1]]];
                    }
                }
            }

            form.ShowDialog(window);
        }

        public string[] GetAssemblerNames(IlStatement[] ilStatements)
        {
            return Array.ConvertAll<IlStatement, string>(ilStatements, delegate(IlStatement st) { return GetAssemblerName(st); });
        }

        private void sortaDecompileAnAssemblyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (//_assemblyOpenFileDialog.ShowDialog(this) == DialogResult.OK && 
                folderBrowserDialog1.ShowDialog(this) == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();

                Assembly a = null;
                //Assembly.LoadFile(_assemblyOpenFileDialog.FileName);
                foreach (Assembly aa in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (aa.FullName.Contains("mscorlib"))
                    {
                        a = aa;
                        break;
                    }
                }

                int time = Environment.TickCount;

                try
                {
                    SortaDecompileAssembly(a, folderBrowserDialog1.SelectedPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("There was an error: \r\n" + ex.ToString());
                }

                time = Environment.TickCount - time;

                Debug.WriteLine(string.Format("The operation took {0} ms", time));
            }
        }

        Disassembler _dis = new Disassembler();
        CSharpRenderer _renderer = new CSharpRenderer();

        private void SortaDecompileAssembly(Assembly a, string targetPath)
        {
            StringBuilder sb = new StringBuilder();

            System.Type[] types = a.GetTypes();

            string namespaceFilter = "System";

            foreach (System.Type type in types)
            {
                //if (type.Namespace != namespaceFilter)
                //{
                //    continue;
                //}

                //if (type.Name.Contains("SZGenericArrayEnumerator"))
                //{
                //}

                sb.Length = 0;
                sb.AppendLine("using System;");
                sb.AppendLine();

                try
                {
                    SortaDecompileType(type, sb, targetPath);
                }
                catch (Exception ex)
                {
                    sb.AppendLine();
                    sb.AppendLine("There was an error:");
                    string[] lines = ex.ToString().Split('\r', '\n');
                    foreach (string line in lines)
                    {
                        sb.AppendLine(line);
                    }
                }


                string foldername = targetPath + (string.IsNullOrEmpty(type.Namespace) ? string.Empty : "\\" + EscapePath(type.Namespace));
                string filename = EscapePath(type.Name) + ".cs";
                    //EscapePath(Regex.Replace(type.Name, @"`\d+", string.Empty)) + ".cs";

                System.IO.Directory.CreateDirectory(foldername);
                System.IO.File.WriteAllText(foldername + "\\" + filename, sb.ToString());
            }
        }

        private string EscapePath(string path)
        {
            List<char> chs = new List<char>();
            Set<char> invalid = new Set<char>(System.IO.Path.GetInvalidFileNameChars());
            invalid.Add('%');

            foreach (char ch in path)
            {
                if (invalid.Contains(ch))
                {
                    chs.Add('%');
                    chs.AddRange(((ushort)ch).ToString("X4").ToCharArray());
                }
                else
                {
                    chs.Add(ch);
                }
            }

            return new string(chs.ToArray());
        }

        private void SortaDecompileType(System.Type type, StringBuilder sb, string targetPath)
        {
            //Namespace currentNamespace = SystemNamespace.GetSystemNamespace(type.Namespace);

            CSharpRenderContext context = new CSharpRenderContext();
            context.CurrentType = SystemType.GetSystemType(type);
            context.Usings.Add(SystemNamespace.GetSystemNamespace("System"));

            if (!string.IsNullOrEmpty(type.Namespace))
            {
                sb.Append("namespace ");
                sb.AppendLine(type.Namespace);
                sb.AppendLine("{");
            }

            SortaDecompileTypeBody(type, sb, type.Namespace);

            if (!string.IsNullOrEmpty(type.Namespace))
            {
                sb.AppendLine("}");
            }
        }

        private void SortaDecompileTypeBody(System.Type type, StringBuilder sb, string currentNamespace)
        {
            SortaDecompileTypeBody(type, sb, currentNamespace, "    ");
        }
        private void SortaDecompileTypeBody(System.Type type, StringBuilder sb, string currentNamespace, string indent)
        {
            string indent2 = indent + "    ";
            try
            {
                BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

                sb.Append(indent);

                if (type.IsPublic)
                {
                    sb.Append("public ");
                }
                //else //if (type.IsNotPublic
                //{
                //    sb.Append("private ");
                //}
                //nested public
                //nested private

                if (type.IsAbstract && !type.IsInterface)
                {
                    sb.Append("abstract ");
                }

                sb.Append("partial ");

                if (type.IsClass || type == typeof(Enum))
                {
                    sb.Append("class ");
                }
                else if (type.IsInterface)
                {
                    sb.Append("interface ");
                }
                else if (type.IsValueType)
                {
                    sb.Append("struct ");
                }
                else if (type.IsEnum)
                {
                    sb.Append("enum ");
                }
                else
                {
                    throw new InvalidOperationException("Unknown kind");
                }

                RenderTypeReferenceNoKeyword(type, sb);

                bool first = true;

                if (type.BaseType != null && type.BaseType != typeof(object) && type.BaseType != typeof(ValueType) && type.BaseType != typeof(Enum))
                {
                    first = false;
                    sb.Append(" : ");
                    RenderTypeReference(type.BaseType, sb, type.Namespace);
                }

                System.Type[] interfaces = type.GetInterfaces();
                foreach (System.Type ii in interfaces)
                {
                    if (first)
                    {
                        sb.Append(" : ");
                        first = false;
                    }
                    else
                    {
                        sb.Append(", ");
                    }

                    RenderTypeReference(ii, sb, type.Namespace);
                }

                sb.AppendLine();
                sb.Append(indent);
                sb.AppendLine("{");

                //constructors 

                ConstructorInfo[] constructors = type.GetConstructors(flags);

                first = true;
                foreach (ConstructorInfo ci in constructors)
                {
                    if (first) { first = false; } else { sb.AppendLine(); }
                    SortaDecompileMethod(type, sb, ci, indent2);
                }

                //fields

                FieldInfo[] fields = type.GetFields(flags);
                foreach (FieldInfo fi in fields)
                {
                    RenderField(fi, sb, indent2, currentNamespace);
                }

                if (fields.Length > 0)
                {
                    sb.AppendLine();
                }

                //properties

                //events

                //methods 

                MethodInfo[] methods = type.GetMethods(flags);

                first = true;
                foreach (MethodInfo mi in methods)
                {
                    if (first) { first = false; } else { sb.AppendLine(); }
                    SortaDecompileMethod(type, sb, mi, indent2);
                }

                //nested types 

                System.Type[] types = type.GetNestedTypes(flags);

                foreach (System.Type t in types)
                {
                    SortaDecompileNestedType(t, sb, currentNamespace, indent2);
                }

                sb.AppendLine();
                sb.Append(indent);
                sb.Append("}");
                sb.AppendLine();
            }
            catch (Exception ex)
            {
                sb.AppendLine();
                sb.Append(indent);
                sb.AppendLine("//There was an error:");
                string[] lines = ex.ToString().Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string line in lines)
                {
                    sb.Append(indent);
                    sb.Append("//");
                    sb.AppendLine(line);
                }
            }
        }

        private void RenderField(FieldInfo fi, StringBuilder sb, string indent, string currentNamespace)
        {
            sb.Append(indent);

            if (fi.IsPublic)
            {
                sb.AppendFormat("public ");
            }
            else if (fi.IsPrivate)
            {
                sb.AppendFormat("private ");
            }
            else if (fi.IsFamily)
            {
                sb.AppendFormat("protected ");
            }
            else if (fi.IsFamilyAndAssembly)
            {
                sb.AppendFormat("IsFamilyAndAssembly ");
            }
            else if (fi.IsFamilyOrAssembly)
            {
                sb.AppendFormat("IsFamilyOrAssembly ");
            }
            else
            {
            }

            if (fi.IsStatic)
            {
                sb.Append("static ");
            }
            else if (fi.IsInitOnly)
            {
                sb.Append("initonly ");
            }
            else if (fi.IsLiteral)
            {
                sb.Append("literal ");
            }

            RenderTypeReference(fi.FieldType, sb, currentNamespace);

            sb.Append(" ");

            sb.Append(fi.Name);
            //if (fi.GetRawConstantValue() != null)
            //{
            //    sb.Append(" = ");
            //    sb.Append(fi.GetRawConstantValue().ToString());
            //}
            sb.AppendLine(";");
        }

        private void SortaDecompileMethod(System.Type type, StringBuilder sb, MethodBase mb, string indent)
        {
            if (type.Name == "Decimal" && mb.Name.Contains("FCallAdd"))
            {
            }

            bool first;

            sb.Append(indent);

            if (!type.IsInterface)
            {
                if (mb.IsPublic)
                {
                    sb.AppendFormat("public ");
                }
                else if (mb.IsPrivate)
                {
                    sb.AppendFormat("private ");
                }
                else if (mb.IsFamily)
                {
                    sb.AppendFormat("protected ");
                }
                else if (mb.IsFamilyAndAssembly)
                {
                    sb.AppendFormat("IsFamilyAndAssembly ");
                }
                else if (mb.IsFamilyOrAssembly)
                {
                    sb.AppendFormat("IsFamilyOrAssembly ");
                }
                else if (mb.IsAssembly)
                {
                    sb.Append("internal ");
                }
                else
                {
                }


                if (mb.IsStatic)
                {
                    sb.Append("static ");
                }
                //else if (mb.IsOverridden)
                //{
                //    sb.Append("override ");
                //}
                else if (mb.IsAbstract)
                {
                    sb.Append("abstract ");
                }
                else if (mb.IsVirtual)
                {
                    sb.Append("virtual ");
                }
                if (mb.IsFinal)
                {
                    sb.Append("sealed ");
                }
            }
            if (mb.IsGenericMethod)
            {
                sb.Append("/*IsGenericMethod*/ ");
            }
            if (mb.IsGenericMethodDefinition)
            {
                sb.Append("/*IsGenericMethodDefinition*/ ");
            }
            if (mb.IsHideBySig)
            {
                sb.Append("/*IsHideBySig*/ ");
            }
            if (mb.IsSpecialName)
            {
                sb.Append("/*IsSpecialName*/ ");
            }

            MethodInfo mi = mb as MethodInfo;
            ConstructorInfo ci = mb as ConstructorInfo;

            if (mi != null)
            {
                RenderTypeReference(mi.ReturnType, sb, type.Namespace);
                sb.Append(" ");
                sb.Append(mb.Name);
            }
            else
            {
                sb.Append(Regex.Replace(type.Name, @"`\d+", string.Empty));
            }

            sb.Append("(");

            first = true;
            ParameterInfo[] parameters = mb.GetParameters();
            foreach (ParameterInfo pi in parameters)
            {
                System.Type parameterType = pi.ParameterType;

                if (first)
                {
                    first = false;
                }
                else
                {
                    sb.AppendFormat(", ");
                }

                if (pi.IsOut && !pi.IsIn)
                {
                    sb.Append("out ");
                    if (parameterType.HasElementType)
                    {
                        parameterType = parameterType.GetElementType();
                    }
                }
                else if (pi.IsIn || pi.IsOut || pi.ParameterType.IsByRef)
                {
                    sb.Append("ref ");
                    if (parameterType.HasElementType)
                    {
                        parameterType = parameterType.GetElementType();
                    }
                }

                if (pi.IsLcid || pi.IsOptional || pi.IsRetval)
                {
                }

                RenderTypeReference(parameterType, sb, type.Namespace);
                sb.Append(" ");
                if (IsKeyword(pi.Name))
                {
                    sb.Append("_");
                }
                sb.Append(pi.Name);
            }
            sb.Append(")");

            if (mb.IsAbstract)
            {
                sb.AppendLine(";");
            }
            else
            {
                sb.AppendLine();
                sb.Append(indent);
                sb.AppendLine("{");
                string[] lines;
                if (mb != null && mb.GetMethodBody() != null && mb.GetMethodBody().GetILAsByteArray() != null)
                {
                    try
                    {
                        DisassemblyManager man;
                        _dis.Disassemble(mb, out man);
                        List<string> list = new List<string>();
                        list.AddRange(Disassembler.RenderDisassemblyLocalsLines(man));
                        if (list.Count > 0)
                        {
                            list.Add(string.Empty);
                        }
                        list.AddRange(Disassembler.RenderDisassemblyBodyLines(man));
                        lines = list.ToArray();
                    }
                    catch (Exception ex)
                    {
                        List<string> list = new List<string>();
                        list.Add("There was an error:");
                        list.AddRange(ex.ToString().Split(new string[] { "\r\n", "\r", "\n", "\n\r" }, StringSplitOptions.None));
                        lines = list.ToArray();
                    }
                }
                else
                {
                    lines = new string[] { "Method body not available" };
                }
                foreach (string line in lines)
                {
                    sb.Append(indent);
                    sb.Append("    //");
                    sb.AppendLine(line);
                }

                sb.AppendLine();
                sb.Append(indent);
                sb.AppendLine("    throw new NotImplementedException();");
                sb.Append(indent);
                sb.AppendLine("}");
            }
        }

        Set<string> _keywords;
        private bool IsKeyword(string str)
        {
            if (_keywords==null)
            {
                _keywords = new Set<string>();
                _keywords.AddRange("object",    "string",   "void",     "int",
                                    "uint",     "short",    "ushort",   "long",
                                    "ulong",    "byte",     "sbyte",    "char",
                                    "decimal",  "bool",     "in",       "while",
                                    "if",       "for",      "foreach",  "do",
                                    "return",   "out",      "ref",      "class",
                                    "interface","enum",     "struct",   "event",
                                    "public",   "private",  "protected","internal",
                                    "static",   "virtual",  "override", "sealed",
                                    "new",      "typeof",   "else",     "true",
                                    "false",    "throw",    "params",   "null");
            }

            return _keywords.Contains(str);
        }

        private static void RenderTypeReference(System.Type type, StringBuilder sb)
        {
            RenderTypeReference(type, sb, string.Empty);
        }
        private static void RenderTypeReference(System.Type type, StringBuilder sb, string currentNamespace)
        {
            if (type == typeof(void))
            {
                sb.Append("void");
            }
            else if (type == typeof(object))
            {
                sb.Append("object");
            }
            else if (type == typeof(string))
            {
                sb.Append("string");
            }
            else if (type == typeof(int))
            {
                sb.Append("int");
            }
            else if (type == typeof(char))
            {
                sb.Append("char");
            }
            else if (type == typeof(byte))
            {
                sb.Append("byte");
            }
            else if (type == typeof(sbyte))
            {
                sb.Append("sbyte");
            }
            else if (type == typeof(ulong))
            {
                sb.Append("ulong");
            }
            else if (type == typeof(long))
            {
                sb.Append("long");
            }
            else if (type == typeof(ushort))
            {
                sb.Append("ushort");
            }
            else if (type == typeof(short))
            {
                sb.Append("short");
            }
            else if (type == typeof(uint))
            {
                sb.Append("uint");
            }
            else if (type == typeof(bool))
            {
                sb.Append("bool");
            }
            else if (type == typeof(decimal))
            {
                sb.Append("decimal");
            }
            else
            {
                if (type.Namespace != currentNamespace && !type.IsGenericParameter)
                {
                    sb.Append(type.Namespace);
                    sb.Append(".");
                }
                RenderTypeReferenceNoKeyword(type, sb);
            }
        }

        private static void RenderTypeReferenceNoKeyword(System.Type type, StringBuilder sb)
        {
            sb.Append(Regex.Replace(type.Name, @"`\d+", string.Empty));

            System.Type[] gtas = type.GetGenericArguments();
            if (gtas.Length > 0)
            {
                sb.Append("<");
                bool first2 = true;

                foreach (System.Type gta in gtas)
                {
                    if (first2) { first2 = false; } else { sb.Append(", "); }

                    RenderTypeReference(gta, sb);
                }

                sb.Append(">");
            }
        }

        private void SortaDecompileNestedType(System.Type type, StringBuilder sb, string currentNamespace, string indent)
        {
            SortaDecompileTypeBody(type, sb, currentNamespace, indent);
        }
    }
}

