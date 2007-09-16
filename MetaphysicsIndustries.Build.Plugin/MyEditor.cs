using System;
//using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell.Interop;
//using MetaphysicsIndustries.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Resources;
using MetaphysicsIndustries.Serialization;
using System.Text;

namespace MetaphysicsIndustries.Build.Plugin
{
    /// <summary>
    /// Extension of a RichTextBox
    /// </summary>
    public partial class MyEditor : UserControl//RichTextBox
    {
        private TreeView treeView1;
        private Random r;
        private uint itemid;
        internal MetaphysicsIndustries.Build.Project Project;
        private EditorPane ParentPane;
        //private ResourceManager NodeImagesResMan;
        private Dictionary<NodeType, int> NodeImageIndex;

        public MyEditor()
        {
            r = new Random();

            Project = new MetaphysicsIndustries.Build.Project();
            NodeTags = new Dictionary<object, TreeNode>();

            InitializeComponent();

            //BackColor = Color.Red;

        }

        private void InitializeComponent()
        {
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.SuspendLayout();
            // 
            // treeView1
            // 
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView1.LabelEdit = true;
            this.treeView1.Location = new System.Drawing.Point(0, 0);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(150, 150);
            this.treeView1.TabIndex = 0;
            this.treeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView1_NodeMouseClick);
            this.treeView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.treeView1_KeyDown);
            // 
            // MyEditor
            // 
            this.Controls.Add(this.treeView1);
            this.Name = "MyEditor";
            this.Load += new System.EventHandler(this.MyEditor_Load);
            this.ResumeLayout(false);

        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            //e.Location
        }

        private void MyEditor_Load(object sender, EventArgs e)
        {
            this.ParentPane = this.Parent as EditorPane;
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

            EditorPane ep;
            IVsProject p;
            ep = (this.Parent as EditorPane);
            p = (ep.Hier as IVsProject);
            ret = p.AddItem(ep.ItemId, VSADDITEMOPERATION.VSADDITEMOP_OPENFILE, null, 1, sr, (IntPtr)0, ar);
        }

        void Serialize_Click(object sender, EventArgs e)
        {
            System.IO.StringWriter sw;
            System.Text.StringBuilder sb;
            sb = new System.Text.StringBuilder();
            sw = new System.IO.StringWriter(sb);

            Serializer ser;
            ser = new Serializer();
            //this.Project.Serialize(ser);
            ser.Serialize(this.Project, null);

            MessageBox.Show(sb.ToString());
        }

        private void AddFileItem_Click(object sender, EventArgs e)
        {
            EditorPane ep;
            IVsProject proj;

            ep = Parent as EditorPane;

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

            EditorPane ep;
            IVsProject2 proj;

            ep = Parent as EditorPane;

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
            ParentPane.MarkAsDirty();
        }
        public void MarkAsNotDirty()
        {
            ParentPane.MarkAsNotDirty();
        }

        public void UpdateDisplayForVerificationErrors(VerificationReport report)
        {
            foreach (VerificationReportEntry entry in report)
            {
                NodeTags[entry.ObjectOfInterest].BackColor = Color.Red;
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
            private object _obj;
            private TreeView _treeView;
            public PropertyRepMenuItemResponse(object obj, TreeView treeView)
            {
                if (obj == null) { throw new ArgumentNullException("obj"); }
                if (treeView == null) { throw new ArgumentNullException("treeView"); }
                _obj = obj;
                _treeView = treeView;
            }

            public void PropertyRepMethodMenuHandler_Click(object sender, EventArgs e)
            {
                (_treeView.SelectedNode.Tag as PropertyRepWrapperBase).PropertyBase = (_obj as Method);


//                rep.PropertyBase = child;
//                treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

                //TreeNode tn2 = GenerateAdditionAssignmentExpressionNode(child);
                //tn.Nodes.Add(tn2);
                //tn.Expand();
                //SortNodes(tn);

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
                    sb.Append(parameter.Type.Name);
                    sb.Append(" ");
                    sb.Append(parameter.Name);
                    i--;
                    if (i > 1)
                    {
                        sb.Append(", ");
                    }
                }
                sb.Append(")");

                item = new ToolStripMenuItem(sb.ToString());
                item.Click += new EventHandler((new PropertyRepMenuItemResponse(m, treeView1)).PropertyRepMethodMenuHandler_Click);
                root.DropDownItems.Add(item);
            }


        }

        private static object UnwrapObject(object obj)
        {
            while (obj is ObjectWrapper)
            {
                object obj2 = (obj as ObjectWrapper).Object;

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

        private void PropertyRepPropertyMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
        }
        private void PropertyRepEventMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
        }
        private void PropertyRepFieldMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
        }
        private void PropertyRepLocalVarMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
        }
        private void PropertyRepParameterMenuHandler_DropDownOpening(object sender, EventArgs e)
        {
        }

    }
}
