using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Build;
using MetaphysicsIndustries.Collections;
using System.Reflection;
using System.Diagnostics;

namespace MetaphysicsIndustries.Build.Plugin
{
    public partial class TypeSelectionForm : Form
    {
        public TypeSelectionForm()
        {
            InitializeComponent();
        }

        public virtual Build.Project TheProject
        {
            get { return theproject; }
            set { theproject = value; }
        }
        protected Build.Project theproject;


        public virtual MetaphysicsIndustries.Build.Plugin.Type TheType
        {
            get { return thetype; }
            set { thetype = value; }
        }
        protected MetaphysicsIndustries.Build.Plugin.Type thetype;


        //protected virtual void SetupSimpleTypes();
        //protected virtual void SetupProjectTypes();
        //protected virtual void SetupLoadedTypes();

        protected List<Build.Type> projecttypes;
        protected List<List<System.Type>> loadedtypes;
        protected List<List<System.Type>> browsetypes;

        protected List<string> simpletypesdisplay;
        protected List<Build.Type> simpletypes;

        private void TypeSelectionForm_Load(object sender, EventArgs e)
        {
            //throw new NotImplementedException();
            projecttypes = new List<Build.Type>();
            loadedtypes = new List<List<System.Type>>();
            browsetypes = new List<List<System.Type>>();

            //load types into simple type list
            this.SetupSimpleTypes();

            //load types into project type list
            this.SetupProjectTypes();

            //load assemblies into loaded assembly list
            //  (we'll cache type lists later)
            this.SetupLoadedTypes();

            //don't need to do anything for browse page

            //events
            this.FormClosing += new FormClosingEventHandler(TypeSelectionForm_FormClosing);

            this.OkButton.Click += new EventHandler(OkButton_Click);
            this.TheCancelButton.Click += new EventHandler(TheCancelButton_Click);
            this.LoadedAssembliesAssemblyList.SelectedIndexChanged += new EventHandler(LoadedAssembliesAssemblyList_SelectedIndexChanged);
            //this.BasicAssembliesAssemblyList.SelectedIndexChanged +
            this.BrowseAssemblyFilename.SelectedIndexChanged += new EventHandler(BrowseAssemblyFilename_SelectedIndexChanged);
            this.BrowseAssemblyFilename.KeyDown += new KeyEventHandler(BrowseAssemblyFilename_KeyDown);
            this.BrowseButton.Click += new EventHandler(BrowseButton_Click);
        }

        void TypeSelectionForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //clear caches
            //clear lists
        }

        void OkButton_Click(object sender, EventArgs e)
        {
            MetaphysicsIndustries.Build.Plugin.Type type = null;
            int i;
            i = this.tabControl1.SelectedIndex;

            if (i == this.tabControl1.TabPages.IndexOf(this.SimpleTypePage))
            {
                //Assembly		a;
                //Object			o;
                //String			s;
                //System.Type	t;

                ////System.Void;
                ////System.Char;
                ////System.Byte;
                ////System.SByte;
                ////System.Int16

                //a = Assembly.GetAssembly(typeof(object));
                //o = this.SimpleTypeListBox.SelectedItem;
                //s = o.ToString();
                //t = a.GetType(s, false, true);

                Build.Type t2;
                t2 = this.simpletypes[this.SimpleTypeListBox.SelectedIndex];

                //type = new MetaphysicsIndustries.Exercise0006.Type(new Build.Type(t));

                type = new MetaphysicsIndustries.Build.Plugin.Type(t2);
            }
            else if (i == this.tabControl1.TabPages.IndexOf(this.ProjectTypePage))
            {
                throw new NotImplementedException();
                Build.Type it;
                it = this.projecttypes[this.ProjectTypeListBox.SelectedIndex];
                if (it is Build.Type)
                {
                    type = new MetaphysicsIndustries.Build.Plugin.Type(it as Build.Type);
                }
                else
                {
                    type = new MetaphysicsIndustries.Build.Plugin.Type(new TypeOfType(it));
                }
            }
            else if (i == this.tabControl1.TabPages.IndexOf(this.BrowsePage))
            {
                List<System.Type>	list;
                list = this.browsetypes[this.BrowseAssemblyFilename.SelectedIndex];
                type = new Plugin.Type(new SystemType(list[BrowseTypeList.SelectedIndex]));
            }
            else if (i == this.tabControl1.TabPages.IndexOf(this.LoadedAssembliesPage))
            {
                List<System.Type> list;
                list = this.loadedtypes[this.LoadedAssembliesAssemblyList.SelectedIndex];
                type = new MetaphysicsIndustries.Build.Plugin.Type(new SystemType(list[this.LoadedAssembliesTypeList.SelectedIndex]));
            }
            else
            {
                type = null;
                Debug.Fail("TypeSelectionForm.OkButton_Click");
            }

            this.TheType = type;
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        void TheCancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        void LoadedAssembliesAssemblyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            //throw new Exception("The method or operation is not implemented.");
            this.LoadedAssembliesTypeList.Items.Clear();
            foreach (System.Type t in this.loadedtypes[this.LoadedAssembliesAssemblyList.SelectedIndex])
            {
                this.LoadedAssembliesTypeList.Items.Add(t.Namespace + "." + t.Name);
            }
        }

        void BrowseAssemblyFilename_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.BrowseTypeList.Items.Clear();
            foreach (System.Type t in this.browsetypes[this.BrowseAssemblyFilename.SelectedIndex])
            {
                this.BrowseTypeList.Items.Add(t.Namespace + "." + t.Name);
            }
        }

        void BrowseAssemblyFilename_KeyDown(object sender, KeyEventArgs e)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        void BrowseButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd;
            System.Windows.Forms.DialogResult dr;

            ofd = new OpenFileDialog();
            ofd.Filter = "Assemblies (*.dll;*.exe)|*.dll;*.exe";

            dr = ofd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                Assembly a;
                try
                {
                    a = Assembly.LoadFrom(ofd.FileName);
                }
                catch (Exception ee)
                {
                    a = null;
                    MessageBox.Show(this, "There was an error while loading the assembly: " + ee.Message, "MI::Build");
                }

                if (a == null) { return; }

                List<System.Type> types;
                System.Type[]   r;

                r = a.GetExportedTypes();
                types = new List<System.Type>(r.Length);

                foreach (System.Type t in r)
                {
                    types.Add(t);
                }

                types.Sort(new TypeByNameSorter());

                this.browsetypes.Add(types);
                this.BrowseAssemblyFilename.Items.Add(ofd.FileName);
                this.BrowseAssemblyFilename.Text = ofd.FileName;
                this.BrowseAssemblyFilename.SelectedIndex = this.BrowseAssemblyFilename.Items.Count - 1;
            }

        }

        public class TypeByNameSorter : IComparer<System.Type>
        {
            public TypeByNameSorter()
            {
                comp = StringComparer.InvariantCultureIgnoreCase;
            }

            public TypeByNameSorter(IComparer<String> c)
            {
                comp = c;
            }

            public int  Compare(System.Type x, System.Type y)
            {
                //if ((x == typeof(AssemblyByNameSorter) && y == typeof(TypeByNameSorter)) ||
                //    (x == typeof(TypeByNameSorter) && y == typeof(AssemblyByNameSorter)))
                //{
                //    x = x;
                //}

                return comp.Compare(x.FullName, y.FullName);
            }

            protected IComparer<string> comp;
        }

        public class AssemblyByNameSorter : IComparer<System.Reflection.Assembly>
        {
            public AssemblyByNameSorter()
            {
                comp = StringComparer.InvariantCultureIgnoreCase;
            }

            public AssemblyByNameSorter(IComparer<string> c)
            {
                comp = c;
            }

            public int  Compare(Assembly x, Assembly y)
            {
                return comp.Compare(x.GetName().Name, y.GetName().Name);
            }

            protected IComparer<string> comp;
        }


        protected void SetupSimpleTypes()
        {
            this.SetupSimpleTypeLists();

            this.SimpleTypeListBox.Items.Clear();
            //foreach (string s in this.simpletypesdisplay)
            foreach (Build.Type t in this.simpletypes)
            {
                //this.SimpleTypeListBox.Items.Add(s);
                this.SimpleTypeListBox.Items.Add(t.NamespaceName + "." + t.Name);
            }
            //this.SimpleTypeListBox.Items.Add("void");
            //this.SimpleTypeListBox.Items.Add("bool");
            //this.SimpleTypeListBox.Items.Add("char");
            //this.SimpleTypeListBox.Items.Add("unsigned char");
            //this.SimpleTypeListBox.Items.Add("short");
            //this.SimpleTypeListBox.Items.Add("unsigned short");
            //this.SimpleTypeListBox.Items.Add("int");
            //this.SimpleTypeListBox.Items.Add("unsigned int");
            //this.SimpleTypeListBox.Items.Add("__int64");
            //this.SimpleTypeListBox.Items.Add("unsigned __int64");
            //this.SimpleTypeListBox.Items.Add("float");
            //this.SimpleTypeListBox.Items.Add("double");
        }

        protected void SetupProjectTypes()
        {
            this.projecttypes.Clear();
            this.ProjectTypeListBox.Items.Clear();
            if (this.TheProject != null)
            {
                Queue<Namespace> q;
                Set<Namespace> s;

                q = new Queue<Namespace>();
                s = new Set<Namespace>();

                q.Enqueue(this.TheProject.GlobalNamespace);
                while (q.Count > 0)
                {
                    Namespace ns;
                    ns = q.Dequeue();
                    s.Add(ns);
                    foreach (Namespace ns2 in ns.Namespaces)
                    {
                        q.Enqueue(ns2);
                    }
                }
                foreach (Namespace ns in s)
                {
                    Set<Class> classes;
                    Set<Interface> interfaces;

                    classes = new Set<Class>();
                    interfaces = new Set<Interface>();

                    foreach (Interface i in ns.Types)
                    {
                        Class c;
                        c = i as Class;
                        if (c != null)
                        {
                            classes.Add(c);
                        }
                        else
                        {
                            interfaces.Add(i);
                        }
                    }

                    foreach (Class c in classes)
                    {
                        this.ProjectTypeListBox.Items.Add(ns.CalcExpression() + "." + c.NameForDeclaration);
                        this.projecttypes.Add(c);
                    }
                    foreach (Interface i in interfaces)
                    {
                        this.ProjectTypeListBox.Items.Add(ns.CalcExpression() + "." + i.NameForDeclaration);
                        this.projecttypes.Add(i);
                    }
                    //same for value type
                    //and enums
                }

                //		this.ProjectTypeListBox.Items.Add("qwerty"
            }
        }

        protected void SetupLoadedTypes()
        {
            Assembly[] r;
            List<Assembly> list;
            r = AppDomain.CurrentDomain.GetAssemblies();
            list = new List<Assembly>();
            foreach (Assembly a in r)
            {
                list.Add(a);
            }

            list.Sort(new AssemblyByNameSorter());

            int i;
            int j;

            this.LoadedAssembliesAssemblyList.Items.Clear();
            this.loadedtypes.Clear();

            j = list.Count;
            for (i = 0; i < j; i++)
            {
                List<System.Type> tlist;
                tlist = new List<System.Type>();

                this.LoadedAssembliesAssemblyList.Items.Add(list[i].GetName().Name);
                this.loadedtypes.Add(tlist);

                //System.Type[] types;
                List<System.Type> types;
                types = new List<System.Type>();
                try
                {
                    types.AddRange(list[i].GetExportedTypes());
                }
                catch (Exception e)
                {
                    string s = e.Message + "\r\n" + e.Source + "\r\n";
                    Debug.Fail("There was an error while getting a list of the assembly's types: \r\n" + e.Message + "\r\n" + list[i].FullName);
                    MessageBox.Show(s);
                }
                types.Sort(new TypeByNameSorter());
                foreach (System.Type t in types)
                {
                    //if (t.IsPublic)
                    //{
                        tlist.Add(t);
                    //}
                }
            }
        }



    }
}