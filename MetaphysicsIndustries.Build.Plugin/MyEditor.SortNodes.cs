//
// MyEditor.SortNodes.cs
//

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

namespace MetaphysicsIndustries.Build.Plugin
{
    /// 
    /// Extension of a RichTextBox
    /// 
    public partial class MyEditor : UserControl//RichTextBox
    {

        private void SortNodes(TreeNode node)
        {
            NodeType type;
            List<TreeNode> list;

            object obj = node.Tag;
            if (obj is ObjectWrapper)
            {
                obj = (obj as ObjectWrapper).ProjectElement;
            }

            if (!(obj is IStatementContainer) &&
                !(node.Tag is PropertyRepWrapperBase && (node.Tag as PropertyRepWrapperBase).PropertyType == typeof(ParameterWrapperList)))
            {
                type = CalcNodeType(node);

                list = new List<TreeNode>();
                foreach (TreeNode tn in node.Nodes)
                {
                    list.Add(tn);
                }

                NodeComparer comp;
                comp = new NodeComparer(this);

                list.Sort(comp);

                node.Nodes.Clear();
                node.Nodes.AddRange(list.ToArray());
            }
        }

    }
}
