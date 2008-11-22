using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Build.Emerald;
using MetaphysicsIndustries.Build.Ruby;
using MetaphysicsIndustries.Build.Zirconia;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;
using MetaphysicsIndustries.Build.Sapphire;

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
            OpenTestWindow<RubyControl>("Ruby");
        }

        private void emeraldToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenTestWindow<EmeraldControl>("Emerald");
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
            if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    Deserializer des = new Deserializer(openFileDialog1.FileName);
                    object[] objects = des.GenerateObjects();
                    //Set<ZirconiaElementBase> elements = new Set<ZirconiaElementBase>();
                    //foreach (object obj in objects)
                    //{
                    //    if (obj is ZirconiaElementBase)
                    //    {
                    //        elements.Add((ZirconiaElementBase)obj);
                    //    }
                    //}

                    //zirconiaControl1.ResetContent();
                    //foreach (ZirconiaElementBase elem in elements)
                    //{
                    //    zirconiaControl1.AddElement(elem);
                    //    foreach (Path path in elem.Inbound)
                    //    {
                    //        zirconiaControl1.AddPath(path);
                    //    }
                    //    foreach (Path path in elem.Outbound)
                    //    {
                    //        zirconiaControl1.AddPath(path);
                    //    }
                    //}

                    zirconiaControl1.ResetContent();
                    foreach (object obj in objects)
                    {
                        if (obj is ZirconiaElementBase)
                        {
                            ZirconiaElementBase elem = (ZirconiaElementBase)obj;

                            zirconiaControl1.AddElement(elem);
                            foreach (Path path in elem.Inbound)
                            {
                                zirconiaControl1.AddPath(path);
                            }
                            foreach (Path path in elem.Outbound)
                            {
                                zirconiaControl1.AddPath(path);
                            }

                            if (elem is ZirconiaElement<Project>)
                            {
                                zirconiaControl1.SetRootElement(elem);
                            }
                        }
                        else if (obj is ProjectElement)
                        {
                            //ignore for now
                        }
                    }
                }
                catch (Exception ee)
                {
                    MessageBox.Show(this, "There was an error: " + ee.ToString());
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog(this) == DialogResult.OK)
            {
                Serializer ser = new Serializer();
                ser.SerializeObjects(ProjectElement.DecideAssemblyVersion, zirconiaControl1.RootElement, zirconiaControl1.Root);
                ser.WriteContents(saveFileDialog1.FileName);
            }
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
            OpenTestWindow<SapphireControl>("Sapphire");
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
            if (saveFileDialog1.ShowDialog(this) == DialogResult.OK)
            {
                Serializer ser = new Serializer();
                ser.SerializeObjects(ProjectElement.DecideAssemblyVersion, _serializationTestObject);
                ser.WriteContents(saveFileDialog1.FileName);
            }
        }

        private void deserializationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    Deserializer des = new Deserializer(openFileDialog1.FileName);
                    object[] objects = des.GenerateObjects();
                    
                    _serializationTestObject = (SerializationTestClass)objects[0];
                }
                catch (Exception ee)
                {
                    MessageBox.Show(this, "There was an error: " + ee.ToString());
                }
            }
        }
    }
}