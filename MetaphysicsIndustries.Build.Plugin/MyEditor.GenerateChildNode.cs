//
// MyEditor.GenerateChildNode.cs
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
		public TreeNode GenerateEventNode(MetaphysicsIndustries.Build.Event _event)
		{
			TreeNode	node;

			if (_event == null) { throw new ArgumentNullException("_event"); }

			node = new TreeNode();
			(new EventWrapper(_event)).Node = node;
			NodeTags[_event] = node;
			node.Text = _event.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Event))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Event];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Event];
			}

			return node;
		}

		public TreeNode GenerateMethodNode(MetaphysicsIndustries.Build.Method method)
		{
			TreeNode	node;

			if (method == null) { throw new ArgumentNullException("method"); }

			node = new TreeNode();
			(new MethodWrapper(method)).Node = node;
			NodeTags[method] = node;
			node.Text = method.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Method))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Method];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Method];
			}

			return node;
		}

		public TreeNode GeneratePropertyAccessorNode(MetaphysicsIndustries.Build.PropertyAccessor pa)
		{
			TreeNode	node;

			if (pa == null) { throw new ArgumentNullException("pa"); }

			node = new TreeNode();
			(new PropertyAccessorWrapper(pa)).Node = node;
			NodeTags[pa] = node;
			node.Text = pa.Name;
			if (NodeImageIndex.ContainsKey(NodeType.PropertyAccessor))
			{
				node.ImageIndex = NodeImageIndex[NodeType.PropertyAccessor];
				node.SelectedImageIndex = NodeImageIndex[NodeType.PropertyAccessor];
			}

			return node;
		}

		public TreeNode GenerateConstructorNode(MetaphysicsIndustries.Build.Constructor constructor)
		{
			TreeNode	node;

			if (constructor == null) { throw new ArgumentNullException("constructor"); }

			node = new TreeNode();
			(new ConstructorWrapper(constructor)).Node = node;
			NodeTags[constructor] = node;
			node.Text = constructor.ParentClass.Name + "()";
			if (NodeImageIndex.ContainsKey(NodeType.Constructor))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Constructor];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Constructor];
			}

			return node;
		}

		public TreeNode GeneratePropertyNode(MetaphysicsIndustries.Build.Property _property)
		{
			TreeNode	node;

			if (_property == null) { throw new ArgumentNullException("_property"); }

			node = new TreeNode();
			(new PropertyWrapper(_property)).Node = node;
			NodeTags[_property] = node;
			node.Text = _property.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Property))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Property];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Property];
			}

			return node;
		}

		public TreeNode GenerateEventAccessorNode(MetaphysicsIndustries.Build.EventAccessor ea)
		{
			TreeNode	node;

			if (ea == null) { throw new ArgumentNullException("ea"); }

			node = new TreeNode();
			(new EventAccessorWrapper(ea)).Node = node;
			NodeTags[ea] = node;
			node.Text = ea.Name;
			if (NodeImageIndex.ContainsKey(NodeType.EventAccessor))
			{
				node.ImageIndex = NodeImageIndex[NodeType.EventAccessor];
				node.SelectedImageIndex = NodeImageIndex[NodeType.EventAccessor];
			}

			return node;
		}

		public TreeNode GenerateInterfaceNode(MetaphysicsIndustries.Build.Interface _interface)
		{
			TreeNode	node;

			if (_interface == null) { throw new ArgumentNullException("_interface"); }

			node = new TreeNode();
			(new InterfaceWrapper(_interface)).Node = node;
			NodeTags[_interface] = node;
			node.Text = _interface.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Interface))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Interface];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Interface];
			}

			return node;
		}

		public TreeNode GenerateFieldNode(MetaphysicsIndustries.Build.Field field)
		{
			TreeNode	node;

			if (field == null) { throw new ArgumentNullException("field"); }

			node = new TreeNode();
			(new FieldWrapper(field)).Node = node;
			NodeTags[field] = node;
			node.Text = field.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Field))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Field];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Field];
			}

			return node;
		}

		public TreeNode GenerateNamespaceNode(MetaphysicsIndustries.Build.Namespace _namespace)
		{
			TreeNode	node;

			if (_namespace == null) { throw new ArgumentNullException("_namespace"); }

			node = new TreeNode();
			(new NamespaceWrapper(_namespace)).Node = node;
			NodeTags[_namespace] = node;
			node.Text = _namespace.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Namespace))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Namespace];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Namespace];
			}

			return node;
		}

		public TreeNode GenerateDestructorNode(MetaphysicsIndustries.Build.Destructor destructor)
		{
			TreeNode	node;

			if (destructor == null) { throw new ArgumentNullException("destructor"); }

			node = new TreeNode();
			(new DestructorWrapper(destructor)).Node = node;
			NodeTags[destructor] = node;
			node.Text = "~" + destructor.ParentClass.Name + "()";
			if (NodeImageIndex.ContainsKey(NodeType.Destructor))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Destructor];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Destructor];
			}

			return node;
		}

		public TreeNode GenerateStaticConstructorNode(MetaphysicsIndustries.Build.StaticConstructor sc)
		{
			TreeNode	node;

			if (sc == null) { throw new ArgumentNullException("sc"); }

			node = new TreeNode();
			(new StaticConstructorWrapper(sc)).Node = node;
			NodeTags[sc] = node;
			node.Text = "static " + sc.ParentClass.Name + "()";
			if (NodeImageIndex.ContainsKey(NodeType.StaticConstructor))
			{
				node.ImageIndex = NodeImageIndex[NodeType.StaticConstructor];
				node.SelectedImageIndex = NodeImageIndex[NodeType.StaticConstructor];
			}

			return node;
		}

		public TreeNode GenerateClassNode(MetaphysicsIndustries.Build.Class _class)
		{
			TreeNode	node;

			if (_class == null) { throw new ArgumentNullException("_class"); }

			node = new TreeNode();
			(new ClassWrapper(_class)).Node = node;
			NodeTags[_class] = node;
			node.Text = _class.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Class))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Class];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Class];
			}

			return node;
		}

    }
}



