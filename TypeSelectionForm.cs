using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.Diagnostics;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public partial class TypeSelectionForm : Form
    {
        public TypeSelectionForm()
            : this(DefaultTypeInclusionCheck)
        {
            InitializeComponent();
        }

        //public TypeSelectionForm(Type initialSelection)
        //    : this()
        //{
        //    _currentSelection = initialSelection;
        //}

        //private Type _currentSelection;

        //public Type CurrentSelection
        //{
        //    get { return _currentSelection; }
        //    set { _currentSelection = value; }
        //}

        public TypeSelectionForm(TypeInclusionCheck inclusionCheck)
        {
            if (inclusionCheck == null) { throw new ArgumentNullException("inclusionCheck"); }

            _inclusionCheck = inclusionCheck;
        }

        private TypeInclusionCheck _inclusionCheck;
        public delegate bool TypeInclusionCheck(Type type);
        protected static bool DefaultTypeInclusionCheck(Type type)
        {
            return true;
        }

        public class AssemblyByNameSorter : IComparer<System.Reflection.Assembly>
        {
            public AssemblyByNameSorter()
            {
                _comp = StringComparer.InvariantCultureIgnoreCase;
            }
            public AssemblyByNameSorter(IComparer<string> c)
            {
                _comp = c;
            }
            public virtual int Compare(Assembly x, Assembly y)
            {
                return _comp.Compare(x.GetName().Name, y.GetName().Name);
            }
            private IComparer<string> _comp;
        };

        public class TypeByNameSorter : IComparer<Build.Type>, IComparer<System.Type>
        {
            public TypeByNameSorter()
            {
                _comp = StringComparer.InvariantCultureIgnoreCase;
            }
            public TypeByNameSorter(IComparer<string> c)
            {
                _comp = c;
            }
            public virtual int Compare(Build.Type x, Build.Type y)
            {
                return _comp.Compare(x.NamespaceName + "." + x.Name,
                                     y.NamespaceName + "." + y.Name);
            }
            private IComparer<string> _comp;

            #region IComparer<Type> Members

            public int Compare(System.Type x, System.Type y)
            {
                return _comp.Compare(x.FullName, y.FullName);
            }

            #endregion
        };




        public Type Result
        {
            get { return _result; }
            set
            {
                if (_result != value)
                {
                    _result = value;
                }
            }
        }
        private Set<Build.Type> _projectTypes = new Set<Type>();
        public Set<Build.Type> ProjectTypes
        {
            get { return _projectTypes; }
        }

        private void addButton_Click(object sender, EventArgs e)
        {

        }

        private void simpleTypeListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void gtpRadio_CheckedChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void browseFilename_SelectedIndexChanged(object sender, EventArgs e)
        {

            this.okButton.Enabled = this.ConfirmValid();
        }

        private void projectTypeListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void editButton_Click(object sender, EventArgs e)
        {

        }

        private void moveUpButton_Click(object sender, EventArgs e)
        {

        }

        private void cancelButton_Click(object sender, EventArgs e)
        {

        }

        private void SetupSimpleTypes()
        {
            _simpleTypes.Clear();
            this.simpleTypeListBox.Items.Clear();
            _simpleTypes.Add(typeof(void));
            this.simpleTypeListBox.Items.Add("void");
            _simpleTypes.Add(typeof(System.Boolean));
            this.simpleTypeListBox.Items.Add("bool");
            _simpleTypes.Add(typeof(System.SByte));
            this.simpleTypeListBox.Items.Add("char");
            _simpleTypes.Add(typeof(System.Byte));
            this.simpleTypeListBox.Items.Add("unsigned char");
            _simpleTypes.Add(typeof(System.Int16));
            this.simpleTypeListBox.Items.Add("short");
            _simpleTypes.Add(typeof(System.UInt16));
            this.simpleTypeListBox.Items.Add("unsigned short");
            _simpleTypes.Add(typeof(System.Int32));
            this.simpleTypeListBox.Items.Add("int");
            _simpleTypes.Add(typeof(System.UInt32));
            this.simpleTypeListBox.Items.Add("unsigned int");
            _simpleTypes.Add(typeof(System.Int64));
            this.simpleTypeListBox.Items.Add("__int64");
            _simpleTypes.Add(typeof(System.UInt64));
            this.simpleTypeListBox.Items.Add("unsigned __int64");
            _simpleTypes.Add(typeof(System.Single));
            this.simpleTypeListBox.Items.Add("float");
            _simpleTypes.Add(typeof(System.Double));
            this.simpleTypeListBox.Items.Add("double");
            _simpleTypes.Add(typeof(System.Object));
            this.simpleTypeListBox.Items.Add("object");
            _simpleTypes.Add(typeof(System.String));
            this.simpleTypeListBox.Items.Add("string");
        }

        private void SetupProjectTypes()
        {
            _sortedProjectTypes.Clear();
            this.projectTypeListBox.Items.Clear();
            //if (ProjectTypes != null)
            //{
                foreach (Build.Type t in ProjectTypes)
                {
                    if (_inclusionCheck(t))
                    {
                        _sortedProjectTypes.Add(t);
                    }
                }
            //}
            _sortedProjectTypes.Sort(new TypeByNameSorter());
            foreach (Build.Type t in _sortedProjectTypes)
            {
                this.projectTypeListBox.Items.Add(t.NamespaceName + "." + t.Name);
            }
        }

        private void SetupLoadedAssemblies()
        {
            _loadedAssemblies.Clear();
            //_loadedAssemblyTypes.Clear();
            _loadedAssembliesTypes.Clear();

            this.loadedAssembliesAssemblyList.Items.Clear();
            Assembly[] r = AppDomain.CurrentDomain.GetAssemblies();
            foreach (Assembly a in r)
            {
                _loadedAssemblies.Add(a);
            }
            _loadedAssemblies.Sort(new AssemblyByNameSorter());
            foreach (Assembly a in _loadedAssemblies)
            {
                this.loadedAssembliesAssemblyList.Items.Add(a.GetName().Name);
            }
        }

        private bool ConfirmValidParameterConstraints(GenericTypeParameter gtp, Build.Type candidate)
        {
            Debug.WriteLine("Test constraints! ");
            return true;
        }

        private void constructedSelectButton_Click(object sender, EventArgs e)
        {
            TypeSelectionForm f = new TypeSelectionForm();
            if (f.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
            {
                _constructedSelection = f.Result;
                if (_constructedSelection != null)
                {
                    this.constructedBaseType.Text = _constructedSelection.Name;
                }
                else
                {
                    this.constructedBaseType.Text = string.Empty;
                }
                this.okButton.Enabled = this.ConfirmValid();
            }
        }

        private void TypeSelectionForm_Load(object sender, EventArgs e)
        {
            //_simpleTypes = new List<System.Type>();
            //_sortedProjectTypes = new List<Build.Type>();
            //_loadedAssemblies = new List<Assembly>();
            //_loadedAssemblyTypes = new List<System.Type>();
            //_browseAssembliesFilenames = new List<string>();
            //_browseAssemblyTypes = new List<System.Type>();
            //_constructedParameters = new List<Build.Type>();

            this.SetupSimpleTypes();
            this.SetupProjectTypes();
            this.SetupLoadedAssemblies();
            this.SetupBrowse();
            this.SetupAssemblyCache();
            this.SetupNamedTypes();
            this.SetupMisc();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void constructedTypeRadio_CheckedChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void typeOfRadio_CheckedChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void pointerSelectButton_Click(object sender, EventArgs e)
        {
            TypeSelectionForm f = new TypeSelectionForm();
            if (f.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
            {
                _pointerSelection = f.Result;
                if (_pointerSelection != null)
                {
                    this.pointerBaseType.Text = _pointerSelection.Name;
                }
                else
                {
                    this.pointerBaseType.Text = string.Empty;
                }
                this.okButton.Enabled = this.ConfirmValid();
            }
        }

        private void browseTypeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void loadedAssembliesAssemblyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetupAssemblyTypeList();
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void SetupAssemblyTypeList()
        {
            Assembly a = _loadedAssemblies[loadedAssembliesAssemblyList.SelectedIndex];

            if (!_loadedAssembliesTypes.ContainsKey(a))
            {
                System.Type[] typesInAssembly = a.GetTypes();
                List<System.Type> list = new List<System.Type>(typesInAssembly.Length);

                foreach (System.Type type in typesInAssembly)
                {
                    if (_inclusionCheck(SystemType.GetSystemType(type)))
                    {
                        list.Add(type);
                    }
                }

                list.Sort(TypeNameComparison);
                _loadedAssembliesTypes[a] = list;
            }

            loadedAssembliesTypeList.Items.Clear();
            loadedAssembliesTypeList.Items.AddRange(_loadedAssembliesTypes[a].ToArray());
        }

        private int TypeNameComparison(System.Type x, System.Type y)
        {
            return x.FullName.CompareTo(y.FullName);
        }

        private int AssemblyNameComparison(Assembly x, Assembly y)
        {
            int ret;
            AssemblyName xName = x.GetName();
            AssemblyName yName = y.GetName();

            ret = xName.Name.CompareTo(yName.Name);
            if (ret != 0) return ret;

            ret = xName.FullName.CompareTo(yName.FullName);
            return ret;
        }

        private void SetupAssemblyCache()
        {

        }

        private bool ConfirmValidConstructedParameters()
        {
            int i;
            int j = _constructedSelection.GenericTypeArguments.Count;
            for (i = 0; i < j; i++)
            {
                //if (!this.ConfirmValidParameterConstraints(_constructedSelection.TypeArguments[i], _constructedParameters[i]))
                //{
                //    return false;
                //}
            }
            return true;
        }

        private void SetupMisc()
        {

        }

        private void pointerRadio_CheckedChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void arrayOfRadio_CheckedChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void gtpSelectButton_Click(object sender, EventArgs e)
        {
            TypeSelectionForm f = new TypeSelectionForm();
            if (f.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
            {
                _gtpSelection = f.Result;
                if (_gtpSelection != null)
                {
                    this.gtpBaseType.Text = _gtpSelection.Name;
                }
                else
                {
                    this.gtpBaseType.Text = string.Empty;
                }
                this.okButton.Enabled = this.ConfirmValid();
            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            TabPage page = this.tabControl1.SelectedTab;
            if (page == this.simplePage)
            {
                Result = SystemType.GetSystemType(_simpleTypes[this.simpleTypeListBox.SelectedIndex]);
            }
            else if (page == this.projectPage)
            {
                Result = _sortedProjectTypes[this.projectTypeListBox.SelectedIndex];
            }
            else if (page == this.loadedPage)
            {
                Result = SystemType.GetSystemType(_loadedAssembliesTypes[_loadedAssemblies[loadedAssembliesAssemblyList.SelectedIndex]][this.loadedAssembliesTypeList.SelectedIndex]);
            }
            else if (page == this.browsePage)
            {
                Result = SystemType.GetSystemType(_browseAssemblyTypes[this.browseTypeList.SelectedIndex]);
            }
            else if (page == this.cachePage)
            {
                throw new NotImplementedException("Assembly cache selection is not implemented");
            }
            else if (page == this.namedPage)
            {
                throw new NotImplementedException("Named types are not implemented");
            }
            else if (page == this.miscPage)
            {
                if (this.constructedTypeRadio.Checked)
                {

                    throw new NotImplementedException("MakeConstructedType");
                }
                else if (this.arrayOfRadio.Checked)
                {
                    Result = ArrayOfType.GetArrayOfType(_arraySelection);
                }
                else if (this.gtpRadio.Checked)
                {
                    Result = _gtpSelection.GenericTypeArguments[this.gtpParameters.SelectedIndex];
                }
                else if (this.pointerRadio.Checked)
                {

                    throw new NotImplementedException("PointerToType");
                }
                else if (this.typeOfRadio.Checked)
                {
                    throw new NotImplementedException("TypeOf is not implemented");
                }
                else
                {
                    throw new InvalidOperationException("Unknown selected TabPage");
                }
            }
            else
            {
                throw new InvalidOperationException("Unknown selected TabPage");
            }
        }

        private void browseButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    Assembly a = Assembly.LoadFile(openFileDialog1.FileName);
                    foreach (System.Type t in a.GetTypes())
                    {
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "There was an error: \r\n" + ex.ToString());
                }
            }
        }

        private void arraySelectButton_Click(object sender, EventArgs e)
        {
            TypeSelectionForm f = new TypeSelectionForm();
            if (f.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
            {
                _arraySelection = f.Result;
                if (_arraySelection != null)
                {
                    this.arrayElementType.Text = _arraySelection.Name;
                }
                else
                {
                    this.arrayElementType.Text = string.Empty;
                }
                this.okButton.Enabled = this.ConfirmValid();
            }
        }

        private void removeButton_Click(object sender, EventArgs e)
        {

        }

        private void SetupBrowse()
        {
            this.browseFilename.Items.Clear();
            foreach (string s in _browseAssembliesFilenames)
            {
                this.browseFilename.Items.Add(s);
            }
        }

        private void SetupNamedTypes()
        {

        }

        private void constructedTypeParameters_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void gtpParameters_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private void loadedAssembliesTypeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.okButton.Enabled = this.ConfirmValid();
        }

        private bool ConfirmValid()
        {
            TabPage page = this.tabControl1.SelectedTab;
            if (page == this.simplePage)
            {
                return (this.simpleTypeListBox.SelectedIndex >= 0);
            }
            else if (page == this.projectPage)
            {
                return (this.projectTypeListBox.SelectedIndex >= 0);
            }
            else if (page == this.loadedPage)
            {
                return (this.loadedAssembliesAssemblyList.SelectedIndex >= 0 && this.loadedAssembliesTypeList.SelectedIndex >= 0);
            }
            else if (page == this.browsePage)
            {
                return ((this.browseFilename.SelectedIndex >= 0 || this.browseFilename.Text.Length > 0) && this.browseTypeList.SelectedIndex >= 0);
            }
            else if (page == this.cachePage)
            {

                return false;
            }
            else if (page == this.namedPage)
            {

                return false;
            }
            else if (page == this.miscPage)
            {
                if (this.constructedTypeRadio.Checked)
                {
                    return (_constructedSelection != null &&
                        _constructedSelection.GenericTypeArguments.Count == _constructedParameters.Count &&
                        this.ConfirmValidConstructedParameters());
                }
                else if (this.arrayOfRadio.Checked)
                {
                    return (_arraySelection != null);
                }
                else if (this.gtpRadio.Checked)
                {
                    return (_gtpSelection != null && this.gtpParameters.SelectedIndex >= 0);
                }
                else if (this.pointerRadio.Checked)
                {
                    return (_pointerSelection != null);
                }
                else if (this.typeOfRadio.Checked)
                {
                    return (_typeOfSelection != null);
                }
            }
            return false;
        }

        private void moveDownButton_Click(object sender, EventArgs e)
        {

        }

        private Build.Type _constructedSelection;
        private Type _result;
        private Build.Type _typeOfSelection = null;
        private List<System.Type> _browseAssemblyTypes = new List<System.Type>();
        //private List<System.Type> _loadedAssemblyTypes = new List<System.Type>();
        private List<System.Type> _simpleTypes = new List<System.Type>();
        private Build.Type _pointerSelection;
        private Build.Type _gtpSelection;
        private Build.Type _arraySelection;
        private List<Assembly> _loadedAssemblies = new List<Assembly>();
        private Dictionary<Assembly, List<System.Type>> _loadedAssembliesTypes = new Dictionary<Assembly,List<System.Type>>();
        //private IEnumerable<Build.Type> _projectTypes;
        private List<string> _browseAssembliesFilenames = new List<string>();
        private List<Build.Type> _constructedParameters = new List<Build.Type>();
        private List<Build.Type> _sortedProjectTypes = new List<Build.Type>();
    }
}