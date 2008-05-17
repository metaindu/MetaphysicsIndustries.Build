using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using Microsoft.VisualStudio.Shell.Interop;
//using MetaphysicsIndustries.Crystalline;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    public partial class ZirconiaTreeControl : UserControl
    {
        public ZirconiaTreeControl()
        {
            _random = new Random();

            NodeTags = new Dictionary<object, TreeNode>();

            InitializeComponent();

            //BackColor = Color.Red;

        }

        private Project _project = new Project();
        public Project Project
        {
            get { return _project; }
        }















        //this.Controls.Add(this.treeView1);
        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            //e.Location
        }

        private void ZirconiaControl_Load(object sender, EventArgs e)
        {
            this.ParentPane = GetZirconiaContainer();
            Debug.Assert(ParentPane != null);

            SetupImageLists();

            TreeNode node = GenerateNamespaceNode(Project.GlobalNamespace);
            node.Text = "[Global Namespace]";
            treeView1.Nodes.Add(node);

            treeView1.AfterSelect += new TreeViewEventHandler(treeView1_AfterSelect);
            treeView1.AfterLabelEdit += new NodeLabelEditEventHandler(treeView1_AfterLabelEdit);
            treeView1.MouseUp += new MouseEventHandler(treeView1_MouseUp);

            //SetupMenus();

            //if (true)
            //{
            //    ToolStripMenuItem item;
            //    item = new ToolStripMenuItem("Serialize");
            //    item.Click += new EventHandler(Serialize_Click);
            //    this.NamespaceMenu.Items.Add(item);
            //}

            //if (true)
            //{
            //    ToolStripMenuItem item;
            //    item = new ToolStripMenuItem("Add Item to Hierarchy");
            //    item.Click += new EventHandler(AddHierItem_Click);
            //    this.NamespaceMenu.Items.Add(item);
            //}

            //if (true)
            //{
            //    ToolStripMenuItem item;
            //    item = new ToolStripMenuItem("Select Type");
            //    item.Click += new EventHandler(SelectTypeItem_Click);
            //    this.NamespaceMenu.Items.Add(item);
            //}
        }

        private IZirconiaContainer GetZirconiaContainer()
        {
            Control c = Parent;
            while (c != null && !(c is IZirconiaContainer))
            {
                if (c == c.Parent) { return null; }

                c = c.Parent;
            }

            return c as IZirconiaContainer;
        }

        void SelectTypeItem_Click(object sender, EventArgs e)
        {
            //Form f;
            //f = new MetaphysicsIndustries.Build.TypeSelectionForm();
            //f.ShowDialog(this);
        }

        void AddHierItem_Click(object sender, EventArgs e)
        {
            string s;
            s = "c:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\MetaphysicsIndustries_Build_TestApp\\test.cpp";
            string[] sr = { s };
            VSADDRESULT[] ar = new VSADDRESULT[1];
            int ret;

            IVsProject p;
            p = (this.ParentPane.Hier as IVsProject);
            ret = p.AddItem(this.ParentPane.ItemId, VSADDITEMOPERATION.VSADDITEMOP_OPENFILE, null, 1, sr, (IntPtr)0, ar);
        }

        void Serialize_Click(object sender, EventArgs e)
        {
            //System.IO.StringWriter sw;
            //System.Text.StringBuilder sb;
            //sb = new System.Text.StringBuilder();
            //sw = new System.IO.StringWriter(sb);

            //Serializer ser;
            //ser = new Serializer();
            ////this.Project.Serialize(ser);
            //ser.Serialize(this.Project, null);

            //MessageBox.Show(sb.ToString());
        }

        private void AddFileItem_Click(object sender, EventArgs e)
        {
            IZirconiaContainer ep;
            IVsProject proj;

            ep = Parent as IZirconiaContainer;

            proj = ep.Hier as IVsProject;
            if (proj != null)
            {
                string s;
                int ret;
                ret = proj.GenerateUniqueItemName(ep.ItemId, ".cpp", "NewFile", out s);

                string s2;
                ret = ep.Hier.GetCanonicalName(ep.ItemId, out s2);
                s2 = System.IO.Path.GetDirectoryName(s2);
                s2 += "\\" + s;
                System.IO.File.Create(s2).Close();

                VSADDRESULT[] ar;
                ar = new VSADDRESULT[1];
                ret = proj.AddItem(ep.ItemId, VSADDITEMOPERATION.VSADDITEMOP_OPENFILE, s, 1, new string[] { s }, (IntPtr)0, ar);
                ret = ep.Hier.ParseCanonicalName(s, out this.itemid);
            }
        }

        private void RenameFileItem_Click(object sender, EventArgs e)
        {
            string s;
            int ret;

            IZirconiaContainer ep;
            IVsProject2 proj;

            ep = Parent as IZirconiaContainer;

            if (ep != null)
            {
                proj = ep.Hier as IVsProject2;
                if (proj != null)
                {
                    //object o;
                    //ret = ep.Hier.GetProperty(itemid, (int)__VSHPROPID.VSHPROPID_Name, out o);
                    //s = o.ToString();
                    //s += ".txt";
                    //ret = ep.Hier.SetProperty(itemid, (int)__VSHPROPID.VSHPROPID_Name, s);

                    ep.Hier.GetCanonicalName(this.itemid, out s);
                    string s2;
                    s2 = s + ".cpp";

                    int result;

                    ret = proj.RemoveItem(0, this.itemid, out result);
                    System.IO.File.Move(s, s2);
                    VSADDRESULT[] res;
                    res = new VSADDRESULT[1];
                    ret = proj.AddItem(ep.ItemId, VSADDITEMOPERATION.VSADDITEMOP_OPENFILE, s2, 1, new string[] { s2 }, (IntPtr)0, res);
                }
            }
        }

        public void MarkAsDirty()
        {
            if (ParentPane.ProvidesExtendedServices)
            {
                ParentPane.MarkAsDirty();
            }
        }
        public void MarkAsNotDirty()
        {
            if (ParentPane.ProvidesExtendedServices)
            {
                ParentPane.MarkAsNotDirty();
            }
        }

        public void UpdateDisplayForVerificationErrors(VerificationReport report)
        {
            ResetDisplayForVerificationErrors();

            foreach (VerificationReportEntry entry in report)
            {
                if (NodeTags.ContainsKey(entry.ObjectOfInterest))
                {
                    NodeTags[entry.ObjectOfInterest].BackColor = Color.Red;
                }
            }
        }

        private void ResetDisplayForVerificationErrors()
        {
            foreach (TreeNode node in treeView1.Nodes)
            {
                ResetDisplayForVerificationErrors(node);
            }
        }

        private void ResetDisplayForVerificationErrors(TreeNode node)
        {
            node.BackColor = treeView1.BackColor;

            foreach (TreeNode node2 in node.Nodes)
            {
                ResetDisplayForVerificationErrors(node2);
            }
        }

        private void treeView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                if (treeView1.SelectedNode != null)
                {
                    treeView1.SelectedNode.BeginEdit();
                }
            }
        }

        public class PropertyRepMenuItemResponse
        {
            private ZirconiaTreeControl _editor;
            private object _obj;
            public PropertyRepMenuItemResponse(ZirconiaTreeControl editor, object obj)
            {
                if (editor == null) { throw new ArgumentNullException("treeView"); }
                if (obj == null) { throw new ArgumentNullException("obj"); }
                _editor = editor;
                _obj = obj;
            }

            public void PropertyRepMenuHandler_Click(object sender, EventArgs e)
            {
                PropertyRepWrapperBase rep = (_editor.TreeView.SelectedNode.Tag as PropertyRepWrapperBase);
                if (rep.PropertyBase != _obj)
                {
                    rep.PropertyBase = _obj;
                    _editor.MarkAsDirty();
                }
            }

        }

        public TreeView TreeView
        {
            get
            {
                return treeView1;
            }
        }

        private void PropertyRepMethodMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
            ToolStripMenuItem root = (ToolStripMenuItem)(ContextMenuStrip.Items[0]);
            ToolStripMenuItem item;

            root.DropDownItems.Clear();

            object obj = treeView1.SelectedNode.Tag;

            obj = UnwrapObject(obj);

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            object parent = UnwrapObject(rep.ParentObject);

            MethodCallExpression mce = parent as MethodCallExpression;

            CSharpVerifier verifier = new CSharpVerifier();
            CSharpRenderer renderer = new CSharpRenderer();

            Build.Type type = verifier.GetExpressionType(mce.Value);

            if (type.Methods.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (Method m in type.Methods)
                {
                    sb.Length = 0;

                    sb.Append(m.ReturnType.Name);
                    sb.Append(" ");
                    sb.Append(m.Name);
                    sb.Append("(");
                    int i = m.Parameters.Count;
                    foreach (Parameter parameter in m.Parameters)
                    {
                        if (parameter.Type != null)
                        {
                            sb.Append(parameter.Type.Name);
                        }
                        else
                        {
                            sb.Append("{No Type Specified}");
                        }
                        sb.Append(" ");
                        sb.Append(parameter.Name);
                        i--;
                        if (i > 0)
                        {
                            sb.Append(", ");
                        }
                    }
                    sb.Append(")");

                    item = new ToolStripMenuItem(sb.ToString().Replace("&", "&&"));
                    if (rep.PropertyBase == m)
                    {
                        item.Checked = true;
                    }
                    item.Click += new EventHandler((new PropertyRepMenuItemResponse(this, m)).PropertyRepMenuHandler_Click);
                    root.DropDownItems.Add(item);
                }
            }
            else
            {
                item = new ToolStripMenuItem("No methods available");
                item.Enabled = false;
                root.DropDownItems.Add(item);
            }
        }

        private void PropertyRepPropertyMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
            ToolStripMenuItem root = (ToolStripMenuItem)(ContextMenuStrip.Items[0]);
            ToolStripMenuItem item;

            root.DropDownItems.Clear();

            object obj = treeView1.SelectedNode.Tag;

            obj = UnwrapObject(obj);

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            object parent = UnwrapObject(rep.ParentObject);

            PropertyAccessExpression pae = parent as PropertyAccessExpression;

            CSharpVerifier verifier = new CSharpVerifier();
            CSharpRenderer renderer = new CSharpRenderer();

            Build.Type type = verifier.GetExpressionType(pae.Value);

            if (type.Properties.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (Property prop in type.Properties)
                {
                    sb.Length = 0;

                    //sb.Append(prop.PropertyType.Name);
                    //sb.Append(" ");
                    sb.Append(prop.Name);

                    //int i = prop.Parameters.Count;
                    //if (i > 0)
                    //{
                    //    sb.Append("[");
                    //    foreach (Parameter parameter in prop.Parameters)
                    //    {
                    //        sb.Append(parameter.Type.Name);
                    //        sb.Append(" ");
                    //        sb.Append(parameter.Name);
                    //        i--;
                    //        if (i > 0)
                    //        {
                    //            sb.Append(", ");
                    //        }
                    //    }
                    //    sb.Append("]");
                    //}

                    item = new ToolStripMenuItem(sb.ToString().Replace("&", "&&"));
                    if (rep.PropertyBase == prop)
                    {
                        item.Checked = true;
                    }
                    item.Click += new EventHandler((new PropertyRepMenuItemResponse(this, prop)).PropertyRepMenuHandler_Click);
                    root.DropDownItems.Add(item);
                }
            }
            else
            {
                item = new ToolStripMenuItem("No properties available");
                item.Enabled = false;
                root.DropDownItems.Add(item);
            }
        }
        private void PropertyRepEventMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
            ToolStripMenuItem root = (ToolStripMenuItem)(ContextMenuStrip.Items[0]);
            ToolStripMenuItem item;

            root.DropDownItems.Clear();

            object obj = treeView1.SelectedNode.Tag;

            obj = UnwrapObject(obj);

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            object parent = UnwrapObject(rep.ParentObject);

            EventAccessExpression eae = parent as EventAccessExpression;

            CSharpVerifier verifier = new CSharpVerifier();
            CSharpRenderer renderer = new CSharpRenderer();

            Build.Type type = verifier.GetExpressionType(eae.Value);

            if (type != null && type.Events.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (Event ev in type.Events)
                {
                    sb.Length = 0;

                    //sb.Append(prop.EventType.Name);
                    //sb.Append(" ");
                    sb.Append(ev.Name);

                    item = new ToolStripMenuItem(sb.ToString().Replace("&", "&&"));
                    if (rep.PropertyBase == ev)
                    {
                        item.Checked = true;
                    }
                    item.Click += new EventHandler((new PropertyRepMenuItemResponse(this, ev)).PropertyRepMenuHandler_Click);
                    root.DropDownItems.Add(item);
                }
            }
            else
            {
                item = new ToolStripMenuItem("No events available");
                item.Enabled = false;
                root.DropDownItems.Add(item);
            }
        }
        private void PropertyRepFieldMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
            ToolStripMenuItem root = (ToolStripMenuItem)(ContextMenuStrip.Items[0]);
            ToolStripMenuItem item;

            root.DropDownItems.Clear();

            object obj = treeView1.SelectedNode.Tag;

            obj = UnwrapObject(obj);

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            object parent = UnwrapObject(rep.ParentObject);

            FieldAccessExpression fae = parent as FieldAccessExpression;

            CSharpVerifier verifier = new CSharpVerifier();
            CSharpRenderer renderer = new CSharpRenderer();

            Build.Type type = verifier.GetExpressionType(fae.Value);

            if (type.Fields.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (Field field in type.Fields)
                {
                    sb.Length = 0;

                    //sb.Append(prop.FieldType.Name);
                    //sb.Append(" ");
                    sb.Append(field.Name);

                    item = new ToolStripMenuItem(sb.ToString().Replace("&", "&&"));
                    if (rep.PropertyBase == field)
                    {
                        item.Checked = true;
                    }
                    item.Click += new EventHandler((new PropertyRepMenuItemResponse(this, field)).PropertyRepMenuHandler_Click);
                    root.DropDownItems.Add(item);
                }
            }
            else
            {
                item = new ToolStripMenuItem("No fields available");
                item.Enabled = false;
                root.DropDownItems.Add(item);
            }
        }

        private void PropertyRepLocalVarMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
            ToolStripMenuItem root = (ToolStripMenuItem)(ContextMenuStrip.Items[0]);
            ToolStripMenuItem item;

            root.DropDownItems.Clear();

            object obj = treeView1.SelectedNode.Tag;

            obj = UnwrapObject(obj);

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            object parent = UnwrapObject(rep.ParentObject);

            CSharpVerifier verifier = new CSharpVerifier();
            CSharpRenderer renderer = new CSharpRenderer();

            Method parentMethod;
            if (parent is Expression)
            {

                //LocalVarAccessExpression lvae = parent as LocalVarAccessExpression;
                parentMethod = (parent as Expression).ParentStatement.ParentMethod;
                //Build.Type type = verifier.GetExpressionType(pae.Value);
            }
            else if (parent is Statement)
            {
                parentMethod = (parent as Statement).ParentMethod;
            }
            else
            {
                throw new InvalidOperationException("");
            }

            if (parentMethod.LocalVars.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (LocalVar localVar in parentMethod.LocalVars)
                {
                    sb.Length = 0;

                    if (localVar.Type != null)
                    {
                        sb.Append(localVar.Type.Name);
                        sb.Append(" ");
                    }
                    sb.Append(localVar.Name);

                    item = new ToolStripMenuItem(sb.ToString().Replace("&", "&&"));
                    if (rep.PropertyBase == localVar)
                    {
                        item.Checked = true;
                    }
                    item.Click += new EventHandler((new PropertyRepMenuItemResponse(this, localVar)).PropertyRepMenuHandler_Click);
                    root.DropDownItems.Add(item);
                }
            }
            else
            {
                item = new ToolStripMenuItem("No local variables available");
                item.Enabled = false;
                root.DropDownItems.Add(item);
            }
        }
        private void PropertyRepParameterMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
            ToolStripMenuItem root = (ToolStripMenuItem)(ContextMenuStrip.Items[0]);
            ToolStripMenuItem item;

            root.DropDownItems.Clear();

            object obj = treeView1.SelectedNode.Tag;

            obj = UnwrapObject(obj);

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            object parent = UnwrapObject(rep.ParentObject);

            ParameterAccessExpression lvae = parent as ParameterAccessExpression;

            CSharpVerifier verifier = new CSharpVerifier();
            CSharpRenderer renderer = new CSharpRenderer();

            Method parentMethod = lvae.ParentStatement.ParentMethod;
            //Build.Type type = verifier.GetExpressionType(pae.Value);

            if (parentMethod.Parameters.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (Parameter parameter in parentMethod.Parameters)
                {
                    sb.Length = 0;

                    if (parameter.Type != null)
                    {
                        sb.Append(parameter.Type.Name);
                        sb.Append(" ");
                    }
                    sb.Append(parameter.Name);

                    item = new ToolStripMenuItem(sb.ToString().Replace("&", "&&"));
                    if (rep.PropertyBase == parameter)
                    {
                        item.Checked = true;
                    }
                    item.Click += new EventHandler((new PropertyRepMenuItemResponse(this, parameter)).PropertyRepMenuHandler_Click);
                    root.DropDownItems.Add(item);
                }
            }
            else
            {
                item = new ToolStripMenuItem("No local variables available");
                item.Enabled = false;
                root.DropDownItems.Add(item);
            }
        }

        private void PropertRepClassMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
            ToolStripMenuItem root = (ToolStripMenuItem)(ContextMenuStrip.Items[0]);
            ToolStripMenuItem item;

            root.DropDownItems.Clear();

            object obj = treeView1.SelectedNode.Tag;

            obj = UnwrapObject(obj);

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            object parent = UnwrapObject(rep.ParentObject);
            Interlinking interlinking = parent as Interlinking;

            ParameterAccessExpression lvae = parent as ParameterAccessExpression;

            CSharpVerifier verifier = new CSharpVerifier();
            CSharpRenderer renderer = new CSharpRenderer();

            Project parentProject = interlinking.ParentProject;
            List<Type> types = new List<Type>();
            parentProject.GatherTypes(types);

            List<Class> classes = new List<Class>();
            foreach (Type t in types)
            {
                if (t is Class /* && !(t is SystemClass)*/)
                {
                    classes.Add((Class)t);
                }
            }

            if (classes.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (Class c in classes)
                {
                    sb.Length = 0;

                    renderer.RenderTypeReference(c, null, sb);

                    item = new ToolStripMenuItem(sb.ToString().Replace("&", "&&"));
                    if (rep.PropertyBase == c)
                    {
                        item.Checked = true;
                    }
                    item.Click += new EventHandler((new PropertyRepMenuItemResponse(this, c)).PropertyRepMenuHandler_Click);
                    root.DropDownItems.Add(item);
                }
            }
            else
            {
                item = new ToolStripMenuItem("No classes available");
                item.Enabled = false;
                root.DropDownItems.Add(item);
            }
        }

        private void ZirconiaControl_MethodCallExpression_MemberMethodChanged(object sender, EventArgs e)
        {
            MethodCallExpressionWrapper mcew = sender as MethodCallExpressionWrapper;
            if (mcew.MemberMethod == null)
            {
                mcew.MemberMethodNode.Text = "MemberMethod";
            }
            else
            {
                mcew.MemberMethodNode.Text = "MemberMethod: " + mcew.MemberMethod.Name;
            }
        }
        private void ZirconiaControl_PropertyAccessExpression_MemberPropertyChanged(object sender, EventArgs e)
        {
            PropertyAccessExpressionWrapper paew = sender as PropertyAccessExpressionWrapper;
            if (paew.MemberProperty == null)
            {
                paew.MemberPropertyNode.Text = "MemberProperty";
            }
            else
            {
                paew.MemberPropertyNode.Text = "MemberProperty: " + paew.MemberProperty.Name;
            }
        }
        private void ZirconiaControl_EventAccessExpression_MemberEventChanged(object sender, EventArgs e)
        {
            EventAccessExpressionWrapper eaew = sender as EventAccessExpressionWrapper;
            if (eaew.MemberEvent == null)
            {
                eaew.MemberEventNode.Text = "MemberEvent";
            }
            else
            {
                eaew.MemberEventNode.Text = "MemberEvent: " + eaew.MemberEvent.Name;
            }
        }
        private void ZirconiaControl_FieldAccessExpression_MemberFieldChanged(object sender, EventArgs e)
        {
            FieldAccessExpressionWrapper faew = sender as FieldAccessExpressionWrapper;
            if (faew.MemberField == null)
            {
                faew.MemberFieldNode.Text = "MemberField";
            }
            else
            {
                faew.MemberFieldNode.Text = "MemberField: " + faew.MemberField.Name;
            }
        }
        private void ZirconiaControl_ParameterAccessExpression_ParamChanged(object sender, EventArgs e)
        {
            ParameterAccessExpressionWrapper paew = sender as ParameterAccessExpressionWrapper;
            if (paew.Param == null)
            {
                paew.ParamNode.Text = "Parameter";
            }
            else
            {
                paew.ParamNode.Text = "Parameter: " + paew.Param.Name;
            }
        }
        private void ZirconiaControl_LocalVarAccessExpression_VariableChanged(object sender, EventArgs e)
        {
            LocalVarAccessExpressionWrapper lvaew = sender as LocalVarAccessExpressionWrapper;
            if (lvaew.Variable == null)
            {
                lvaew.VariableNode.Text = "MemberLocalVar";
            }
            else
            {
                lvaew.VariableNode.Text = "MemberLocalVar: " + lvaew.Variable.Name;
            }
        }

        private static object UnwrapObject(object obj)
        {
            while (obj is ObjectWrapper)
            {
                object obj2 = (obj as ObjectWrapper).ProjectElement;

                if (obj != obj2)
                {
                    obj = obj2;
                }
                else
                {
                    break;
                }
            }
            return obj;
        }

        protected void GenerateMenuNotGenerated(object obj, ContextMenuStrip menu, ToolStripMenuItem item)
        {
            if (obj is Namespace && (obj as Namespace).ParentNamespace == null)
            {
                //item = new ToolStripMenuItem("Add Interlinking");
                //item.
            }
        }















        //private TreeView treeView1;
        private Random _random;
        private uint itemid;
        private IZirconiaContainer ParentPane;
        //private TreeView treeView1;
        //private ResourceManager NodeImagesResMan;
        private Dictionary<NodeType, int> NodeImageIndex;












    }
}
