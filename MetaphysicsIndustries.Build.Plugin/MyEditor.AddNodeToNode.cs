//
// MyEditor.AddNodeToNode.cs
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
        Dictionary<object, TreeNode> NodeTags;

		private void AddNamespaceToNamespace_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Namespace))
				{
					Debug.Fail("Selected node's tag is not a Namespace object");
				}
				else
				{
					MetaphysicsIndustries.Build.Namespace child;
					child = new MetaphysicsIndustries.Build.Namespace();
					child.Name = "UnnamedNamespace";
					(tn.Tag as NamespaceWrapper).Namespace.Namespaces.Add(child);

					TreeNode tn2 = GenerateNamespaceNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddClassToNamespace_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Namespace))
				{
					Debug.Fail("Selected node's tag is not a Namespace object");
				}
				else
				{
					MetaphysicsIndustries.Build.Class child;
					child = new MetaphysicsIndustries.Build.Class();
					child.Name = "UnnamedClass";
					(tn.Tag as NamespaceWrapper).Namespace.Interfaces.Add(child);

					TreeNode tn2 = GenerateClassNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddInterfaceToNamespace_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Namespace))
				{
					Debug.Fail("Selected node's tag is not a Namespace object");
				}
				else
				{
					MetaphysicsIndustries.Build.Interface child;
					child = new MetaphysicsIndustries.Build.Interface();
					child.Name = "UnnamedInterface";
					(tn.Tag as NamespaceWrapper).Namespace.Interfaces.Add(child);

					TreeNode tn2 = GenerateInterfaceNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddMethodToInterface_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Interface))
				{
					Debug.Fail("Selected node's tag is not a Interface object");
				}
				else
				{
					MetaphysicsIndustries.Build.Method child;
					child = new MetaphysicsIndustries.Build.Method();
					child.Name = "UnnamedMethod";
					(tn.Tag as InterfaceWrapper).Interface.Methods.Add(child);

					TreeNode tn2 = GenerateMethodNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddPropertyToInterface_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Interface))
				{
					Debug.Fail("Selected node's tag is not a Interface object");
				}
				else
				{
					MetaphysicsIndustries.Build.Property child;
					child = new MetaphysicsIndustries.Build.Property();
					child.Name = "UnnamedProperty";
					(tn.Tag as InterfaceWrapper).Interface.Properties.Add(child);

					TreeNode tn2 = GeneratePropertyNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddEventToInterface_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Interface))
				{
					Debug.Fail("Selected node's tag is not a Interface object");
				}
				else
				{
					MetaphysicsIndustries.Build.Event child;
					child = new MetaphysicsIndustries.Build.Event();
					child.Name = "UnnamedEvent";
					(tn.Tag as InterfaceWrapper).Interface.Events.Add(child);

					TreeNode tn2 = GenerateEventNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddMethodToClass_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Class))
				{
					Debug.Fail("Selected node's tag is not a Class object");
				}
				else
				{
					MetaphysicsIndustries.Build.Method child;
					child = new MetaphysicsIndustries.Build.Method();
					child.Name = "UnnamedMethod";
					(tn.Tag as ClassWrapper).Class.Methods.Add(child);

					TreeNode tn2 = GenerateMethodNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddPropertyToClass_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Class))
				{
					Debug.Fail("Selected node's tag is not a Class object");
				}
				else
				{
					MetaphysicsIndustries.Build.Property child;
					child = new MetaphysicsIndustries.Build.Property();
					child.Name = "UnnamedProperty";
					(tn.Tag as ClassWrapper).Class.Properties.Add(child);

					TreeNode tn2 = GeneratePropertyNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddEventToClass_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Class))
				{
					Debug.Fail("Selected node's tag is not a Class object");
				}
				else
				{
					MetaphysicsIndustries.Build.Event child;
					child = new MetaphysicsIndustries.Build.Event();
					child.Name = "UnnamedEvent";
					(tn.Tag as ClassWrapper).Class.Events.Add(child);

					TreeNode tn2 = GenerateEventNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddFieldToClass_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Class))
				{
					Debug.Fail("Selected node's tag is not a Class object");
				}
				else
				{
					MetaphysicsIndustries.Build.Field child;
					child = new MetaphysicsIndustries.Build.Field();
					child.Name = "UnnamedField";
					(tn.Tag as ClassWrapper).Class.Fields.Add(child);

					TreeNode tn2 = GenerateFieldNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddConstructorToClass_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Class))
				{
					Debug.Fail("Selected node's tag is not a Class object");
				}
				else
				{
					MetaphysicsIndustries.Build.Constructor child;
					child = new MetaphysicsIndustries.Build.Constructor();
					(tn.Tag as ClassWrapper).Class.Constructors.Add(child);

					TreeNode tn2 = GenerateConstructorNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddStaticConstructorToClass_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Class))
				{
					Debug.Fail("Selected node's tag is not a Class object");
				}
				else
				{
					MetaphysicsIndustries.Build.StaticConstructor child;
					child = new MetaphysicsIndustries.Build.StaticConstructor();
					(tn.Tag as ClassWrapper).Class.StaticConstructor = child;

					TreeNode tn2 = GenerateStaticConstructorNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddDestructorToClass_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Class))
				{
					Debug.Fail("Selected node's tag is not a Class object");
				}
				else
				{
					MetaphysicsIndustries.Build.Destructor child;
					child = new MetaphysicsIndustries.Build.Destructor();
					(tn.Tag as ClassWrapper).Class.Destructor = child;

					TreeNode tn2 = GenerateDestructorNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddGetPropertyAccessorToProperty_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Property))
				{
					Debug.Fail("Selected node's tag is not a Property object");
				}
				else
				{
					MetaphysicsIndustries.Build.PropertyAccessor child;
					child = new MetaphysicsIndustries.Build.PropertyAccessor();
					(tn.Tag as PropertyWrapper).Property.GetAccessor = child;

					TreeNode tn2 = GeneratePropertyAccessorNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddSetPropertyAccessorToProperty_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Property))
				{
					Debug.Fail("Selected node's tag is not a Property object");
				}
				else
				{
					MetaphysicsIndustries.Build.PropertyAccessor child;
					child = new MetaphysicsIndustries.Build.PropertyAccessor();
					(tn.Tag as PropertyWrapper).Property.SetAccessor = child;

					TreeNode tn2 = GeneratePropertyAccessorNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddAddEventAccessorToEvent_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Event))
				{
					Debug.Fail("Selected node's tag is not a Event object");
				}
				else
				{
					MetaphysicsIndustries.Build.EventAccessor child;
					child = new MetaphysicsIndustries.Build.EventAccessor();
					(tn.Tag as EventWrapper).Event.AddAccessor = child;

					TreeNode tn2 = GenerateEventAccessorNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddRemoveEventAccessorToEvent_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Event))
				{
					Debug.Fail("Selected node's tag is not a Event object");
				}
				else
				{
					MetaphysicsIndustries.Build.EventAccessor child;
					child = new MetaphysicsIndustries.Build.EventAccessor();
					(tn.Tag as EventWrapper).Event.RemoveAccessor = child;

					TreeNode tn2 = GenerateEventAccessorNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

		private void AddRaiseEventAccessorToEvent_Click(object sender, EventArgs e)
		{
			TreeNode tn;

			tn = treeView1.SelectedNode;

			if (tn != null)
			{
				if (!(CalcNodeType(tn) == NodeType.Event))
				{
					Debug.Fail("Selected node's tag is not a Event object");
				}
				else
				{
					MetaphysicsIndustries.Build.EventAccessor child;
					child = new MetaphysicsIndustries.Build.EventAccessor();
					(tn.Tag as EventWrapper).Event.RaiseAccessor = child;

					TreeNode tn2 = GenerateEventAccessorNode(child);
					tn.Nodes.Add(tn2);
					tn.Expand();
					SortNodes(tn);
				}
			}
		}

    }
}


