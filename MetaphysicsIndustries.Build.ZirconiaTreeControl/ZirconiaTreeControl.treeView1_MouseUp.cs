//
// ZirconiaTreeControl.treeView1_MouseUp.cs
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

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    /// <summary>
    /// Extension of a RichTextBox
    /// </summary>
    public partial class ZirconiaTreeControl : UserControl//RichTextBox
    {

        void treeView1_MouseUp(object sender, MouseEventArgs e)
        {
            if ((e.Button | MouseButtons.Right) == MouseButtons.Right && treeView1.SelectedNode != null)
            {
                //NodeType nt;
                //nt = CalcNodeType(treeView1.SelectedNode);
                //switch (nt)
                //{
					//case NodeType.Event:
						//UpdateEventMenu();
						//break;

					//case NodeType.Namespace:
						//UpdateNamespaceMenu();
						//break;

					//case NodeType.Class:
						//UpdateClassMenu();
						//break;

					//case NodeType.Property:
						//UpdatePropertyMenu();
						//break;

					//case NodeType.Interface:
						//UpdateInterfaceMenu();
						//break;

                //}
            }
        }
    }
}



