//
// MyEditor.SyncTreeToProject.cs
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
    /// <summary>
    /// Extension of a RichTextBox
    /// </summary>
    public partial class MyEditor : UserControl//RichTextBox
    {
        public void SyncTreeToProject(TreeNode node)
        {
            if (node != null)
            {
                node.Nodes.Clear();

                NodeType nt;
                nt = CalcNodeType(node);
                switch (nt)
                {
					case NodeType.Event:
						{
							MetaphysicsIndustries.Build.Event parent;
							TreeNode node2;

							parent = (node.Tag as EventWrapper).Event;

							if (parent.AddAccessor != null)
							{
								node2 = GenerateEventAccessorNode(parent.AddAccessor);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							if (parent.RemoveAccessor != null)
							{
								node2 = GenerateEventAccessorNode(parent.RemoveAccessor);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							if (parent.RaiseAccessor != null)
							{
								node2 = GenerateEventAccessorNode(parent.RaiseAccessor);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}

							SortNodes(node);
							node.Expand();
						}
						break;

					case NodeType.Namespace:
						{
							MetaphysicsIndustries.Build.Namespace parent;
							TreeNode node2;

							parent = (node.Tag as NamespaceWrapper).Namespace;

							foreach (MetaphysicsIndustries.Build.Namespace child in parent.Namespaces)
							{
								node2 = GenerateNamespaceNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							foreach (MetaphysicsIndustries.Build.Interface child in parent.Types)
							{
								if (child.GetType() != typeof(MetaphysicsIndustries.Build.Class)) { continue; }
								node2 = GenerateClassNode(child as MetaphysicsIndustries.Build.Class);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							foreach (MetaphysicsIndustries.Build.Interface child in parent.Types)
							{
								if (child.GetType() != typeof(MetaphysicsIndustries.Build.Interface)) { continue; }
								node2 = GenerateInterfaceNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}

							SortNodes(node);
							node.Expand();
						}
						break;

					case NodeType.Class:
						{
							MetaphysicsIndustries.Build.Class parent;
							TreeNode node2;

							parent = (node.Tag as ClassWrapper).Class;

							foreach (MetaphysicsIndustries.Build.Method child in parent.Methods)
							{
								node2 = GenerateMethodNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							foreach (MetaphysicsIndustries.Build.Property child in parent.Properties)
							{
								node2 = GeneratePropertyNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							foreach (MetaphysicsIndustries.Build.Event child in parent.Events)
							{
								node2 = GenerateEventNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							foreach (MetaphysicsIndustries.Build.Field child in parent.Fields)
							{
								node2 = GenerateFieldNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							foreach (MetaphysicsIndustries.Build.Constructor child in parent.Constructors)
							{
								node2 = GenerateConstructorNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							if (parent.StaticConstructor != null)
							{
								node2 = GenerateStaticConstructorNode(parent.StaticConstructor);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							if (parent.Destructor != null)
							{
								node2 = GenerateDestructorNode(parent.Destructor);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}

							SortNodes(node);
							node.Expand();
						}
						break;

					case NodeType.Property:
						{
							MetaphysicsIndustries.Build.Property parent;
							TreeNode node2;

							parent = (node.Tag as PropertyWrapper).Property;

							if (parent.GetAccessor != null)
							{
								node2 = GeneratePropertyAccessorNode(parent.GetAccessor);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							if (parent.SetAccessor != null)
							{
								node2 = GeneratePropertyAccessorNode(parent.SetAccessor);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}

							SortNodes(node);
							node.Expand();
						}
						break;

					case NodeType.Interface:
						{
							MetaphysicsIndustries.Build.Interface parent;
							TreeNode node2;

							parent = (node.Tag as InterfaceWrapper).Interface;

							foreach (MetaphysicsIndustries.Build.Method child in parent.Methods)
							{
								node2 = GenerateMethodNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							foreach (MetaphysicsIndustries.Build.Property child in parent.Properties)
							{
								node2 = GeneratePropertyNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}
							foreach (MetaphysicsIndustries.Build.Event child in parent.Events)
							{
								node2 = GenerateEventNode(child);
								node.Nodes.Add(node2);
								SyncTreeToProject(node2);
							}

							SortNodes(node);
							node.Expand();
						}
						break;


                }
            }
            else
            {
                this.treeView1.Nodes.Clear();
                NodeTags.Clear();

                TreeNode    n;
                n = new TreeNode();
                n.Text = "[Global Namespace]";
                n.ImageIndex = NodeImageIndex[NodeType.Namespace];
                n.SelectedImageIndex = NodeImageIndex[NodeType.Namespace];
                n.Tag = new NamespaceWrapper(this.Project.GlobalNamespace);
                NodeTags[this.Project.GlobalNamespace] = n;
                treeView1.Nodes.Add(n);

                this.SyncTreeToProject(n);
            }
        }
    }
}



