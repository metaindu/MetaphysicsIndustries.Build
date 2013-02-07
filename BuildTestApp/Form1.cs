using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Serialization;
using System.Reflection;
using MetaphysicsIndustries.Collections;
//using MetaphysicsIndustries.Zirconia;
using Microsoft.VisualStudio.Shell.Interop;
//using MetaphysicsIndustries.Build.ZirconiaTreeControl;

namespace MetaphysicsIndustries.Build.TestApp
{
    public partial class Form1 : Form//, IZirconiaContainer
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Deserializer des = new Deserializer("C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\MiBuild_TestProject\\MiBuild_TestProject2\\csharp.mibuild");

            //Project proj = (Project)des.Deserialize();



            //System.Type type = typeof(Set<>);

            //System.Type baseType = type.BaseType;
            //bool containsGenericParameters = type.ContainsGenericParameters;
            ////GenericParameterAttributes gpa = type.GenericParameterAttributes;
            ////int gpp = type.GenericParameterPosition;
            //bool hasElementType = type.HasElementType;
            //bool isGenericParameter = type.IsGenericParameter;
            //bool isGenericType = type.IsGenericType;
            //bool isGenericTypeDefinition = type.IsGenericTypeDefinition;
            //bool isSpecialName = type.IsSpecialName;
            //int metadataToken = type.MetadataToken;
            //string name = type.Name;
            //string ns = type.Namespace;
            //System.Type underlyingSystemType = type.UnderlyingSystemType;

            //System.Type elementType = type.GetElementType();
            //System.Type[] genericArguments = type.GetGenericArguments();
            ////System.Type[] genericParameterConstraints = type.GetGenericParameterConstraints();
            //System.Type genericTypeDefinition = type.GetGenericTypeDefinition();

            //Build.Type unconstructedType = SystemType.GetSystemType(type);

            //type = typeof(int);
            //genericArguments = type.GetGenericArguments();

            //Build.Type type = SystemType.GetSystemType2(typeof(List<>));
            //type = SystemType.GetSystemType2(typeof(List<int>));
            System.Type type;
            //type = (typeof(TreeList<>));
            //type = (typeof(TreeList<string>));
            //type = (typeof(TreeList<>.Node));
            //type = (typeof(TreeList<string>.Node));
            //type = typeof(Dictionary<,>);
            ////type = typeof(Dictionary<int,>);
            ////type = typeof(Dictionary<,float>);
            //type = typeof(Dictionary<int, float>);
            ////type = typeof(Dictionary<,>);
            //type = typeof(Dictionary<int, TreeList<int>>);

            type = typeof(Set<>);
            Build.Type type2 = SystemType.GetSystemType(type);

            type = typeof(Set<Build.Type>);
            type2 = SystemType.GetSystemType(type);

            type = typeof(TestClass);

            StringBuilder sb = new StringBuilder();
            foreach (MethodInfo m in type.GetMethods())
            {
                sb.AppendLine(m.Name);
            }

            MessageBox.Show(sb.ToString());
        }

        private void loadFromAssemblyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
            {
                Assembly a = Assembly.LoadFile(openFileDialog1.FileName);

                System.Type[] types = a.GetTypes();
                List<Build.Type> systemTypes = new List<Type>();
                foreach (System.Type t in types)
                {
                    Build.Type bt = SystemType.GetSystemType(t);
                    systemTypes.Add(bt);
                }
            }
        }

        #region IZirconiaContainer Members

        public void MarkAsDirty()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public void MarkAsNotDirty()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public uint ItemId
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        public object GetVsService(System.Type serviceType)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public bool ProvidesExtendedServices
        {
            get { return false; }
        }

        public IVsHierarchy Hier
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        #endregion
    }
}