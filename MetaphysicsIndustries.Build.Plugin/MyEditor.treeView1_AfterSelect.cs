//
// MyEditor.treeView1_AfterSelect.cs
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
using Microsoft.VisualStudio.Shell;

namespace MetaphysicsIndustries.Build.Plugin
{
    /// <summary>
    /// Extension of a RichTextBox
    /// </summary>
    public partial class MyEditor : UserControl//RichTextBox
    {
        void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            NodeType nt;
            nt = this.CalcNodeType(treeView1.SelectedNode);

            if (treeView1.SelectedNode.Tag is NamespaceWrapper && (treeView1.SelectedNode.Tag as NamespaceWrapper).Namespace.ParentNamespace == null)
            {
                treeView1.LabelEdit = false;
            }
            else
            {
                treeView1.LabelEdit = true;
            }

            //switch (nt)
            //{
            //    case NodeType.Event:
            //        this.ContextMenuStrip = this.EventMenu;
            //        break;

            //    case NodeType.Method:
            //        this.ContextMenuStrip = this.MethodMenu;
            //        break;

            //    case NodeType.Namespace:
            //        this.ContextMenuStrip = this.NamespaceMenu;
            //        break;

            //    case NodeType.Class:
            //        this.ContextMenuStrip = this.ClassMenu;
            //        break;

            //    case NodeType.Property:
            //        this.ContextMenuStrip = this.PropertyMenu;
            //        break;

            //    case NodeType.Interface:
            //        this.ContextMenuStrip = this.InterfaceMenu;
            //        break;

            //    default:
            //        this.ContextMenuStrip = null;
            //        break;
            //}

            object obj = treeView1.SelectedNode.Tag;
            if (obj is ObjectWrapper)
            {
                obj = (obj as ObjectWrapper).ProjectElement;
            }
            ContextMenuStrip = GenerateMenu(obj);

            // update property browser
            UpdatePropertyBrowser();
        }
    }
}



