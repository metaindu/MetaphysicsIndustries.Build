//
// ZirconiaControl.AddNodeToNode.cs
//

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell.Interop;
//using MetaphysicsIndustries.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Resources;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ZirconiaControl : UserControl
    {
        Dictionary<object, TreeNode> NodeTags;

		private void AddNamespaceToNamespace_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Namespace))
			{
				Debug.Fail("Selected node's tag is not a Namespace object");
				return;
			}

			Namespace child;
			child = new Namespace();

			child.Name = "UnnamedNamespace";

			(obj as Namespace).Namespaces.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateNamespaceNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddClassToNamespace_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Namespace))
			{
				Debug.Fail("Selected node's tag is not a Namespace object");
				return;
			}

			Class child;
			child = new Class();

			child.Name = "UnnamedClass";

			(obj as Namespace).Types.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateClassNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddInterfaceToNamespace_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Namespace))
			{
				Debug.Fail("Selected node's tag is not a Namespace object");
				return;
			}

			Interface child;
			child = new Interface();

			child.Name = "UnnamedInterface";

			(obj as Namespace).Types.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateInterfaceNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddInterlinkingToNamespace_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Namespace))
			{
				Debug.Fail("Selected node's tag is not a Namespace object");
				return;
			}

			Interlinking child;
			child = new Interlinking();

			(obj as Namespace).ParentProject.Interlinkings.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateInterlinkingNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddFieldToClass_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Class))
			{
				Debug.Fail("Selected node's tag is not a Class object");
				return;
			}

			Field child;
			child = new Field();

			child.Name = "UnnamedField";

			(obj as Class).Fields.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateFieldNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddMethodToType_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Type))
			{
				Debug.Fail("Selected node's tag is not a Type object");
				return;
			}

			Method child;
			child = new Method();

			child.Name = "UnnamedMethod";

			(obj as Type).Methods.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateMethodNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddPropertyToType_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Type))
			{
				Debug.Fail("Selected node's tag is not a Type object");
				return;
			}

			Property child;
			child = new Property();

			child.Name = "UnnamedProperty";

			(obj as Type).Properties.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GeneratePropertyNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddEventToType_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Type))
			{
				Debug.Fail("Selected node's tag is not a Type object");
				return;
			}

			Event child;
			child = new Event();

			child.Name = "UnnamedEvent";

			(obj as Type).Events.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateEventNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddConstructorToType_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Type))
			{
				Debug.Fail("Selected node's tag is not a Type object");
				return;
			}

			Constructor child;
			child = new Constructor();

			(obj as Type).Constructors.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateConstructorNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddStaticConstructorToType_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Type))
			{
				Debug.Fail("Selected node's tag is not a Type object");
				return;
			}

			StaticConstructor child;
			child = new StaticConstructor();

			child.Name = "UnnamedStaticConstructor";

			(obj as Type).StaticConstructor = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateStaticConstructorNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddParameterToMethod_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Method))
			{
				Debug.Fail("Selected node's tag is not a Method object");
				return;
			}

			Parameter child;
			child = new Parameter();

			child.Name = "UnnamedParameter";

			(obj as Method).Parameters.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateParameterNode(child);
			(tn.Tag as MethodWrapper).ParametersNode.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddLocalVarToMethod_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Method))
			{
				Debug.Fail("Selected node's tag is not a Method object");
				return;
			}

			LocalVar child;
			child = new LocalVar();

			child.Name = "UnnamedLocalVar";

			(obj as Method).LocalVars.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateLocalVarNode(child);
			(tn.Tag as MethodWrapper).LocalVarsNode.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToDoWhileStatement_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			DoWhileStatement child;
			child = new DoWhileStatement();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateDoWhileStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToExpressionStatement_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ExpressionStatement child;
			child = new ExpressionStatement();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateExpressionStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToForeachStatement_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ForeachStatement child;
			child = new ForeachStatement();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateForeachStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToForStatement_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ForStatement child;
			child = new ForStatement();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateForStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToIfStatement_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			IfStatement child;
			child = new IfStatement();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateIfStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToNopStatement_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			NopStatement child;
			child = new NopStatement();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateNopStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToWhileStatement_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			WhileStatement child;
			child = new WhileStatement();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateWhileStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToStatementList_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			StatementList child;
			child = new StatementList();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateStatementListNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToReturnStatement_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ReturnStatement child;
			child = new ReturnStatement();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateReturnStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToNullExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			NullExpression child;
			child = new NullExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateNullExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToThisExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ThisExpression child;
			child = new ThisExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateThisExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToValueExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ValueExpression child;
			child = new ValueExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateValueExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBooleanLiteralExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BooleanLiteralExpression child;
			child = new BooleanLiteralExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBooleanLiteralExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToStringLiteralExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			StringLiteralExpression child;
			child = new StringLiteralExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateStringLiteralExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToCharLiteralExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			CharLiteralExpression child;
			child = new CharLiteralExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateCharLiteralExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToIntegerLiteralExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			IntegerLiteralExpression child;
			child = new IntegerLiteralExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateIntegerLiteralExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToDoubleLiteralExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			DoubleLiteralExpression child;
			child = new DoubleLiteralExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateDoubleLiteralExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToSingleLiteralExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			SingleLiteralExpression child;
			child = new SingleLiteralExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateSingleLiteralExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToMethodCallExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			MethodCallExpression child;
			child = new MethodCallExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateMethodCallExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToPropertyAccessExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			PropertyAccessExpression child;
			child = new PropertyAccessExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GeneratePropertyAccessExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToEventAccessExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			EventAccessExpression child;
			child = new EventAccessExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateEventAccessExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToFieldAccessExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			FieldAccessExpression child;
			child = new FieldAccessExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateFieldAccessExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToLocalVarAccessExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			LocalVarAccessExpression child;
			child = new LocalVarAccessExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateLocalVarAccessExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToParameterAccessExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ParameterAccessExpression child;
			child = new ParameterAccessExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateParameterAccessExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToArrayElementAccessExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ArrayElementAccessExpression child;
			child = new ArrayElementAccessExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateArrayElementAccessExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToTernaryConditionalExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			TernaryConditionalExpression child;
			child = new TernaryConditionalExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateTernaryConditionalExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToClass_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			Class child;
			child = new Class();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateClassNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToAdditionAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			AdditionAssignmentExpression child;
			child = new AdditionAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateAdditionAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToAdditionExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			AdditionExpression child;
			child = new AdditionExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateAdditionExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			AssignmentExpression child;
			child = new AssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitshiftLeftAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitshiftLeftAssignmentExpression child;
			child = new BitshiftLeftAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitshiftLeftAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitshiftLeftExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitshiftLeftExpression child;
			child = new BitshiftLeftExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitshiftLeftExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitshiftRightAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitshiftRightAssignmentExpression child;
			child = new BitshiftRightAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitshiftRightAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitshiftRightExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitshiftRightExpression child;
			child = new BitshiftRightExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitshiftRightExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitwiseAndAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitwiseAndAssignmentExpression child;
			child = new BitwiseAndAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitwiseAndAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitwiseAndExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitwiseAndExpression child;
			child = new BitwiseAndExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitwiseAndExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitwiseOrAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitwiseOrAssignmentExpression child;
			child = new BitwiseOrAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitwiseOrAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitwiseOrExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitwiseOrExpression child;
			child = new BitwiseOrExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitwiseOrExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitwiseXorAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitwiseXorAssignmentExpression child;
			child = new BitwiseXorAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitwiseXorAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitwiseXorExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitwiseXorExpression child;
			child = new BitwiseXorExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitwiseXorExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToDivisionAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			DivisionAssignmentExpression child;
			child = new DivisionAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateDivisionAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToDivisionExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			DivisionExpression child;
			child = new DivisionExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateDivisionExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToEqualExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			EqualExpression child;
			child = new EqualExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateEqualExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToGreaterOrEqualExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			GreaterOrEqualExpression child;
			child = new GreaterOrEqualExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateGreaterOrEqualExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToGreaterThanExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			GreaterThanExpression child;
			child = new GreaterThanExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateGreaterThanExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToLessOrEqualExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			LessOrEqualExpression child;
			child = new LessOrEqualExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateLessOrEqualExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToLessThanExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			LessThanExpression child;
			child = new LessThanExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateLessThanExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToLogicalAndExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			LogicalAndExpression child;
			child = new LogicalAndExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateLogicalAndExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToLogicalOrExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			LogicalOrExpression child;
			child = new LogicalOrExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateLogicalOrExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToModAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ModAssignmentExpression child;
			child = new ModAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateModAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToModExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			ModExpression child;
			child = new ModExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateModExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToMultiplicationAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			MultiplicationAssignmentExpression child;
			child = new MultiplicationAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateMultiplicationAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToMultiplicationExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			MultiplicationExpression child;
			child = new MultiplicationExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateMultiplicationExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToNotEqualExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			NotEqualExpression child;
			child = new NotEqualExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateNotEqualExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToSubtractionAssignmentExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			SubtractionAssignmentExpression child;
			child = new SubtractionAssignmentExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateSubtractionAssignmentExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToSubtractionExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			SubtractionExpression child;
			child = new SubtractionExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateSubtractionExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToBitwiseNotExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			BitwiseNotExpression child;
			child = new BitwiseNotExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateBitwiseNotExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToLogicalNotExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			LogicalNotExpression child;
			child = new LogicalNotExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateLogicalNotExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToTypeOfExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			TypeOfExpression child;
			child = new TypeOfExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateTypeOfExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToIncrementExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			IncrementExpression child;
			child = new IncrementExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateIncrementExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void SetPropertyRepWrapperBaseToDecrementExpression_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is PropertyRepWrapperBase))
			{
				Debug.Fail("Selected node's tag is not a PropertyRepWrapperBase object");
				return;
			}

            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

            if (rep.PropertyBase != null)
            {
                object oldObject = rep.PropertyBase;
                rep.PropertyBase = null;
                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);
                NodeTags.Remove(oldObject);
            }

			DecrementExpression child;
			child = new DecrementExpression();

			rep.PropertyBase = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateDecrementExpressionNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private ToolStripMenuItem PropertyRepMethodMenuHandler()
		{
            ToolStripMenuItem item = new ToolStripMenuItem("Methods");
            item.DropDownItems.Add(new ToolStripMenuItem("Dummy Placeholder"));
            item.DropDownOpening += new EventHandler(PropertyRepMethodMenuHandler_DropDownOpening);
            return item;
		}

		private ToolStripMenuItem PropertyRepPropertyMenuHandler()
		{
            ToolStripMenuItem item = new ToolStripMenuItem("Properties");
            item.DropDownItems.Add(new ToolStripMenuItem("Dummy Placeholder"));
            item.DropDownOpening += new EventHandler(PropertyRepPropertyMenuHandler_DropDownOpening);
            return item;
		}

		private ToolStripMenuItem PropertyRepEventMenuHandler()
		{
            ToolStripMenuItem item = new ToolStripMenuItem("Events");
            item.DropDownItems.Add(new ToolStripMenuItem("Dummy Placeholder"));
            item.DropDownOpening += new EventHandler(PropertyRepEventMenuHandler_DropDownOpening);
            return item;
		}

		private ToolStripMenuItem PropertyRepFieldMenuHandler()
		{
            ToolStripMenuItem item = new ToolStripMenuItem("Fields");
            item.DropDownItems.Add(new ToolStripMenuItem("Dummy Placeholder"));
            item.DropDownOpening += new EventHandler(PropertyRepFieldMenuHandler_DropDownOpening);
            return item;
		}

		private ToolStripMenuItem PropertyRepLocalVarMenuHandler()
		{
            ToolStripMenuItem item = new ToolStripMenuItem("Local Variables");
            item.DropDownItems.Add(new ToolStripMenuItem("Dummy Placeholder"));
            item.DropDownOpening += new EventHandler(PropertyRepLocalVarMenuHandler_DropDownOpening);
            return item;
		}

		private ToolStripMenuItem PropertyRepParameterMenuHandler()
		{
            ToolStripMenuItem item = new ToolStripMenuItem("Parameters");
            item.DropDownItems.Add(new ToolStripMenuItem("Dummy Placeholder"));
            item.DropDownOpening += new EventHandler(PropertyRepParameterMenuHandler_DropDownOpening);
            return item;
		}

		private ToolStripMenuItem PropertRepClassMenuHandler()
		{
            ToolStripMenuItem item = new ToolStripMenuItem("Classes");
            item.DropDownItems.Add(new ToolStripMenuItem("Dummy Placeholder"));
            item.DropDownOpening += new EventHandler(PropertRepClassMenuHandler_DropDownOpening);
            return item;
		}

		private void AddDoWhileStatementToIStatementContainer_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is IStatementContainer))
			{
				Debug.Fail("Selected node's tag is not a IStatementContainer object");
				return;
			}

			DoWhileStatement child;
			child = new DoWhileStatement();

			(obj as IStatementContainer).Statements.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateDoWhileStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddExpressionStatementToIStatementContainer_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is IStatementContainer))
			{
				Debug.Fail("Selected node's tag is not a IStatementContainer object");
				return;
			}

			ExpressionStatement child;
			child = new ExpressionStatement();

			(obj as IStatementContainer).Statements.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateExpressionStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddForeachStatementToIStatementContainer_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is IStatementContainer))
			{
				Debug.Fail("Selected node's tag is not a IStatementContainer object");
				return;
			}

			ForeachStatement child;
			child = new ForeachStatement();

			(obj as IStatementContainer).Statements.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateForeachStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddForStatementToIStatementContainer_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is IStatementContainer))
			{
				Debug.Fail("Selected node's tag is not a IStatementContainer object");
				return;
			}

			ForStatement child;
			child = new ForStatement();

			(obj as IStatementContainer).Statements.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateForStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddIfStatementToIStatementContainer_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is IStatementContainer))
			{
				Debug.Fail("Selected node's tag is not a IStatementContainer object");
				return;
			}

			IfStatement child;
			child = new IfStatement();

			(obj as IStatementContainer).Statements.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateIfStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddNopStatementToIStatementContainer_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is IStatementContainer))
			{
				Debug.Fail("Selected node's tag is not a IStatementContainer object");
				return;
			}

			NopStatement child;
			child = new NopStatement();

			(obj as IStatementContainer).Statements.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateNopStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddWhileStatementToIStatementContainer_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is IStatementContainer))
			{
				Debug.Fail("Selected node's tag is not a IStatementContainer object");
				return;
			}

			WhileStatement child;
			child = new WhileStatement();

			(obj as IStatementContainer).Statements.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateWhileStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddStatementListToIStatementContainer_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is IStatementContainer))
			{
				Debug.Fail("Selected node's tag is not a IStatementContainer object");
				return;
			}

			StatementList child;
			child = new StatementList();

			(obj as IStatementContainer).Statements.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateStatementListNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddReturnStatementToIStatementContainer_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is IStatementContainer))
			{
				Debug.Fail("Selected node's tag is not a IStatementContainer object");
				return;
			}

			ReturnStatement child;
			child = new ReturnStatement();

			(obj as IStatementContainer).Statements.Add(child);
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateReturnStatementNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddGetPropertyAccessorToProperty_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Property))
			{
				Debug.Fail("Selected node's tag is not a Property object");
				return;
			}

			PropertyAccessor child;
			child = new PropertyAccessor();

			child.Name = "UnnamedPropertyAccessor";

			(obj as Property).GetAccessor = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GeneratePropertyAccessorNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddSetPropertyAccessorToProperty_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Property))
			{
				Debug.Fail("Selected node's tag is not a Property object");
				return;
			}

			PropertyAccessor child;
			child = new PropertyAccessor();

			child.Name = "UnnamedPropertyAccessor";

			(obj as Property).SetAccessor = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GeneratePropertyAccessorNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddAddEventAccessorToEvent_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Event))
			{
				Debug.Fail("Selected node's tag is not a Event object");
				return;
			}

			EventAccessor child;
			child = new EventAccessor();

			child.Name = "UnnamedEventAccessor";

			(obj as Event).AddAccessor = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateEventAccessorNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		private void AddRemoveEventAccessorToEvent_Click(object sender, EventArgs e)
		{
			MarkAsDirty();

			TreeNode tn = treeView1.SelectedNode;

			if (tn == null)
			{
				return;
			}

			object obj = tn.Tag;
			obj = UnwrapObject(obj);

			if (!(obj is Event))
			{
				Debug.Fail("Selected node's tag is not a Event object");
				return;
			}

			EventAccessor child;
			child = new EventAccessor();

			child.Name = "UnnamedEventAccessor";

			(obj as Event).RemoveAccessor = child;
			treeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));

			TreeNode tn2 = GenerateEventAccessorNode(child);
			tn.Nodes.Add(tn2);
			tn.Expand();
			SortNodes(tn);
		}

		public TreeNode GenerateInterlinkingNode(MetaphysicsIndustries.Build.Interlinking interlinking)
		{
			TreeNode	node;

			if (interlinking == null) { throw new ArgumentNullException("interlinking"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new InterlinkingWrapper(interlinking, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[interlinking] = node;
			node.Text = objectWrapper.GetNodeText();
			if (NodeImageIndex.ContainsKey(NodeType.Interlinking))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Interlinking];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Interlinking];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateThisExpressionNode(MetaphysicsIndustries.Build.ThisExpression te)
		{
			TreeNode	node;

			if (te == null) { throw new ArgumentNullException("te"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ThisExpressionWrapper(te, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[te] = node;
			node.Text = "this";
			if (NodeImageIndex.ContainsKey(NodeType.ThisExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ThisExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ThisExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateIfStatementNode(MetaphysicsIndustries.Build.IfStatement _is)
		{
			TreeNode	node;

			if (_is == null) { throw new ArgumentNullException("_is"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new IfStatementWrapper(_is, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[_is] = node;
			node.Text = "if (...) {...} else {...}";
			if (NodeImageIndex.ContainsKey(NodeType.IfStatement))
			{
				node.ImageIndex = NodeImageIndex[NodeType.IfStatement];
				node.SelectedImageIndex = NodeImageIndex[NodeType.IfStatement];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GeneratePropertyAccessorNode(MetaphysicsIndustries.Build.PropertyAccessor pa)
		{
			TreeNode	node;

			if (pa == null) { throw new ArgumentNullException("pa"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new PropertyAccessorWrapper(pa, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[pa] = node;
			node.Text = pa.Name;
			if (NodeImageIndex.ContainsKey(NodeType.PropertyAccessor))
			{
				node.ImageIndex = NodeImageIndex[NodeType.PropertyAccessor];
				node.SelectedImageIndex = NodeImageIndex[NodeType.PropertyAccessor];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateConstructorNode(MetaphysicsIndustries.Build.Constructor constructor)
		{
			TreeNode	node;

			if (constructor == null) { throw new ArgumentNullException("constructor"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ConstructorWrapper(constructor, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[constructor] = node;
			node.Text = constructor.ParentType.Name + "()";
			if (NodeImageIndex.ContainsKey(NodeType.Constructor))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Constructor];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Constructor];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateMultiplicationExpressionNode(MetaphysicsIndustries.Build.MultiplicationExpression me)
		{
			TreeNode	node;

			if (me == null) { throw new ArgumentNullException("me"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new MultiplicationExpressionWrapper(me, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[me] = node;
			node.Text = "*";
			if (NodeImageIndex.ContainsKey(NodeType.MultiplicationExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.MultiplicationExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.MultiplicationExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateParameterAccessExpressionNode(MetaphysicsIndustries.Build.ParameterAccessExpression pae)
		{
			TreeNode	node;

			if (pae == null) { throw new ArgumentNullException("pae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ParameterAccessExpressionWrapper(pae, node, NodeImageIndex);
			(objectWrapper as ParameterAccessExpressionWrapper).ParamChanged += new EventHandler(ZirconiaControl_ParameterAccessExpression_ParamChanged);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[pae] = node;
			node.Text = "ParameterAccessExpression";
			if (NodeImageIndex.ContainsKey(NodeType.ParameterAccessExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ParameterAccessExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ParameterAccessExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateLogicalAndExpressionNode(MetaphysicsIndustries.Build.LogicalAndExpression lae)
		{
			TreeNode	node;

			if (lae == null) { throw new ArgumentNullException("lae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new LogicalAndExpressionWrapper(lae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[lae] = node;
			node.Text = "&&";
			if (NodeImageIndex.ContainsKey(NodeType.LogicalAndExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.LogicalAndExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.LogicalAndExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateFieldNode(MetaphysicsIndustries.Build.Field field)
		{
			TreeNode	node;

			if (field == null) { throw new ArgumentNullException("field"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new FieldWrapper(field, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[field] = node;
			node.Text = field.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Field))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Field];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Field];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateEqualExpressionNode(MetaphysicsIndustries.Build.EqualExpression ee)
		{
			TreeNode	node;

			if (ee == null) { throw new ArgumentNullException("ee"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new EqualExpressionWrapper(ee, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ee] = node;
			node.Text = "==";
			if (NodeImageIndex.ContainsKey(NodeType.EqualExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.EqualExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.EqualExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateReturnStatementNode(MetaphysicsIndustries.Build.ReturnStatement rs)
		{
			TreeNode	node;

			if (rs == null) { throw new ArgumentNullException("rs"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ReturnStatementWrapper(rs, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[rs] = node;
			node.Text = "return";
			if (NodeImageIndex.ContainsKey(NodeType.ReturnStatement))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ReturnStatement];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ReturnStatement];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitwiseOrAssignmentExpressionNode(MetaphysicsIndustries.Build.BitwiseOrAssignmentExpression boae)
		{
			TreeNode	node;

			if (boae == null) { throw new ArgumentNullException("boae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitwiseOrAssignmentExpressionWrapper(boae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[boae] = node;
			node.Text = "|=";
			if (NodeImageIndex.ContainsKey(NodeType.BitwiseOrAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitwiseOrAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitwiseOrAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateMethodNode(MetaphysicsIndustries.Build.Method method)
		{
			TreeNode	node;

			if (method == null) { throw new ArgumentNullException("method"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new MethodWrapper(method, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[method] = node;
			node.Text = method.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Method))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Method];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Method];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateLessOrEqualExpressionNode(MetaphysicsIndustries.Build.LessOrEqualExpression loee)
		{
			TreeNode	node;

			if (loee == null) { throw new ArgumentNullException("loee"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new LessOrEqualExpressionWrapper(loee, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[loee] = node;
			node.Text = "<=";
			if (NodeImageIndex.ContainsKey(NodeType.LessOrEqualExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.LessOrEqualExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.LessOrEqualExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateDoWhileStatementNode(MetaphysicsIndustries.Build.DoWhileStatement dws)
		{
			TreeNode	node;

			if (dws == null) { throw new ArgumentNullException("dws"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new DoWhileStatementWrapper(dws, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[dws] = node;
			node.Text = "do {...} while (...)";
			if (NodeImageIndex.ContainsKey(NodeType.DoWhileStatement))
			{
				node.ImageIndex = NodeImageIndex[NodeType.DoWhileStatement];
				node.SelectedImageIndex = NodeImageIndex[NodeType.DoWhileStatement];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateStringLiteralExpressionNode(MetaphysicsIndustries.Build.StringLiteralExpression sle)
		{
			TreeNode	node;

			if (sle == null) { throw new ArgumentNullException("sle"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new StringLiteralExpressionWrapper(sle, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[sle] = node;
			node.Text = "StringLiteralExpression";
			if (NodeImageIndex.ContainsKey(NodeType.StringLiteralExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.StringLiteralExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.StringLiteralExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GeneratePropertyNode(MetaphysicsIndustries.Build.Property _property)
		{
			TreeNode	node;

			if (_property == null) { throw new ArgumentNullException("_property"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new PropertyWrapper(_property, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[_property] = node;
			node.Text = _property.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Property))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Property];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Property];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateDivisionExpressionNode(MetaphysicsIndustries.Build.DivisionExpression de)
		{
			TreeNode	node;

			if (de == null) { throw new ArgumentNullException("de"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new DivisionExpressionWrapper(de, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[de] = node;
			node.Text = "/";
			if (NodeImageIndex.ContainsKey(NodeType.DivisionExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.DivisionExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.DivisionExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateAssignmentExpressionNode(MetaphysicsIndustries.Build.AssignmentExpression ae)
		{
			TreeNode	node;

			if (ae == null) { throw new ArgumentNullException("ae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new AssignmentExpressionWrapper(ae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ae] = node;
			node.Text = "=";
			if (NodeImageIndex.ContainsKey(NodeType.AssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.AssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.AssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateClassNode(MetaphysicsIndustries.Build.Class _class)
		{
			TreeNode	node;

			if (_class == null) { throw new ArgumentNullException("_class"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ClassWrapper(_class, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[_class] = node;
			node.Text = _class.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Class))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Class];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Class];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateValueExpressionNode(MetaphysicsIndustries.Build.ValueExpression ve)
		{
			TreeNode	node;

			if (ve == null) { throw new ArgumentNullException("ve"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ValueExpressionWrapper(ve, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ve] = node;
			node.Text = "this";
			if (NodeImageIndex.ContainsKey(NodeType.ValueExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ValueExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ValueExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GeneratePropertyAccessExpressionNode(MetaphysicsIndustries.Build.PropertyAccessExpression pae)
		{
			TreeNode	node;

			if (pae == null) { throw new ArgumentNullException("pae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new PropertyAccessExpressionWrapper(pae, node, NodeImageIndex);
			(objectWrapper as PropertyAccessExpressionWrapper).MemberPropertyChanged += new EventHandler(ZirconiaControl_PropertyAccessExpression_MemberPropertyChanged);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[pae] = node;
			node.Text = "PropertyAccessExpression";
			if (NodeImageIndex.ContainsKey(NodeType.PropertyAccessExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.PropertyAccessExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.PropertyAccessExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateEventAccessorNode(MetaphysicsIndustries.Build.EventAccessor ea)
		{
			TreeNode	node;

			if (ea == null) { throw new ArgumentNullException("ea"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new EventAccessorWrapper(ea, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ea] = node;
			node.Text = ea.Name;
			if (NodeImageIndex.ContainsKey(NodeType.EventAccessor))
			{
				node.ImageIndex = NodeImageIndex[NodeType.EventAccessor];
				node.SelectedImageIndex = NodeImageIndex[NodeType.EventAccessor];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateModAssignmentExpressionNode(MetaphysicsIndustries.Build.ModAssignmentExpression mae)
		{
			TreeNode	node;

			if (mae == null) { throw new ArgumentNullException("mae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ModAssignmentExpressionWrapper(mae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[mae] = node;
			node.Text = "%=";
			if (NodeImageIndex.ContainsKey(NodeType.ModAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ModAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ModAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateLogicalOrExpressionNode(MetaphysicsIndustries.Build.LogicalOrExpression loe)
		{
			TreeNode	node;

			if (loe == null) { throw new ArgumentNullException("loe"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new LogicalOrExpressionWrapper(loe, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[loe] = node;
			node.Text = "||";
			if (NodeImageIndex.ContainsKey(NodeType.LogicalOrExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.LogicalOrExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.LogicalOrExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateIncrementExpressionNode(MetaphysicsIndustries.Build.IncrementExpression ie)
		{
			TreeNode	node;

			if (ie == null) { throw new ArgumentNullException("ie"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new IncrementExpressionWrapper(ie, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ie] = node;
			node.Text = "typeof";
			if (NodeImageIndex.ContainsKey(NodeType.IncrementExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.IncrementExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.IncrementExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateNopStatementNode(MetaphysicsIndustries.Build.NopStatement ns)
		{
			TreeNode	node;

			if (ns == null) { throw new ArgumentNullException("ns"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new NopStatementWrapper(ns, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ns] = node;
			node.Text = "nop";
			if (NodeImageIndex.ContainsKey(NodeType.NopStatement))
			{
				node.ImageIndex = NodeImageIndex[NodeType.NopStatement];
				node.SelectedImageIndex = NodeImageIndex[NodeType.NopStatement];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateMethodCallExpressionNode(MetaphysicsIndustries.Build.MethodCallExpression mce)
		{
			TreeNode	node;

			if (mce == null) { throw new ArgumentNullException("mce"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new MethodCallExpressionWrapper(mce, node, NodeImageIndex);
			(objectWrapper as MethodCallExpressionWrapper).MemberMethodChanged += new EventHandler(ZirconiaControl_MethodCallExpression_MemberMethodChanged);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[mce] = node;
			node.Text = objectWrapper.GetNodeText();
			if (NodeImageIndex.ContainsKey(NodeType.MethodCallExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.MethodCallExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.MethodCallExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateStaticConstructorNode(MetaphysicsIndustries.Build.StaticConstructor sc)
		{
			TreeNode	node;

			if (sc == null) { throw new ArgumentNullException("sc"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new StaticConstructorWrapper(sc, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[sc] = node;
            node.Text = "static " + sc.ParentType.Name + "()";
			if (NodeImageIndex.ContainsKey(NodeType.StaticConstructor))
			{
				node.ImageIndex = NodeImageIndex[NodeType.StaticConstructor];
				node.SelectedImageIndex = NodeImageIndex[NodeType.StaticConstructor];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateParameterNode(MetaphysicsIndustries.Build.Parameter parameter)
		{
			TreeNode	node;

			if (parameter == null) { throw new ArgumentNullException("parameter"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ParameterWrapper(parameter, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[parameter] = node;
			node.Text = parameter.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Parameter))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Parameter];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Parameter];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateSingleLiteralExpressionNode(MetaphysicsIndustries.Build.SingleLiteralExpression sle)
		{
			TreeNode	node;

			if (sle == null) { throw new ArgumentNullException("sle"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new SingleLiteralExpressionWrapper(sle, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[sle] = node;
			node.Text = "SingleLiteralExpression";
			if (NodeImageIndex.ContainsKey(NodeType.SingleLiteralExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.SingleLiteralExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.SingleLiteralExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateUnaryOperationExpressionNode(MetaphysicsIndustries.Build.UnaryOperationExpression uoe)
		{
			TreeNode	node;

			if (uoe == null) { throw new ArgumentNullException("uoe"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new UnaryOperationExpressionWrapper(uoe, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[uoe] = node;
			node.Text = "UnaryOperationExpression";
			if (NodeImageIndex.ContainsKey(NodeType.UnaryOperationExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.UnaryOperationExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.UnaryOperationExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateFieldAccessExpressionNode(MetaphysicsIndustries.Build.FieldAccessExpression fae)
		{
			TreeNode	node;

			if (fae == null) { throw new ArgumentNullException("fae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new FieldAccessExpressionWrapper(fae, node, NodeImageIndex);
			(objectWrapper as FieldAccessExpressionWrapper).MemberFieldChanged += new EventHandler(ZirconiaControl_FieldAccessExpression_MemberFieldChanged);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[fae] = node;
			node.Text = "FieldAccessExpression";
			if (NodeImageIndex.ContainsKey(NodeType.FieldAccessExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.FieldAccessExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.FieldAccessExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateTypeOfExpressionNode(MetaphysicsIndustries.Build.TypeOfExpression toe)
		{
			TreeNode	node;

			if (toe == null) { throw new ArgumentNullException("toe"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new TypeOfExpressionWrapper(toe, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[toe] = node;
			node.Text = "typeof";
			if (NodeImageIndex.ContainsKey(NodeType.TypeOfExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.TypeOfExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.TypeOfExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateModExpressionNode(MetaphysicsIndustries.Build.ModExpression me)
		{
			TreeNode	node;

			if (me == null) { throw new ArgumentNullException("me"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ModExpressionWrapper(me, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[me] = node;
			node.Text = "%";
			if (NodeImageIndex.ContainsKey(NodeType.ModExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ModExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ModExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateInterfaceNode(MetaphysicsIndustries.Build.Interface _interface)
		{
			TreeNode	node;

			if (_interface == null) { throw new ArgumentNullException("_interface"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new InterfaceWrapper(_interface, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[_interface] = node;
			node.Text = _interface.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Interface))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Interface];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Interface];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateLocalVarAccessExpressionNode(MetaphysicsIndustries.Build.LocalVarAccessExpression lvae)
		{
			TreeNode	node;

			if (lvae == null) { throw new ArgumentNullException("lvae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new LocalVarAccessExpressionWrapper(lvae, node, NodeImageIndex);
			(objectWrapper as LocalVarAccessExpressionWrapper).VariableChanged += new EventHandler(ZirconiaControl_LocalVarAccessExpression_VariableChanged);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[lvae] = node;
			node.Text = "LocalVarAccessExpression";
			if (NodeImageIndex.ContainsKey(NodeType.LocalVarAccessExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.LocalVarAccessExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.LocalVarAccessExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateWhileStatementNode(MetaphysicsIndustries.Build.WhileStatement ws)
		{
			TreeNode	node;

			if (ws == null) { throw new ArgumentNullException("ws"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new WhileStatementWrapper(ws, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ws] = node;
			node.Text = "while (...) {...}";
			if (NodeImageIndex.ContainsKey(NodeType.WhileStatement))
			{
				node.ImageIndex = NodeImageIndex[NodeType.WhileStatement];
				node.SelectedImageIndex = NodeImageIndex[NodeType.WhileStatement];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateTernaryConditionalExpressionNode(MetaphysicsIndustries.Build.TernaryConditionalExpression tce)
		{
			TreeNode	node;

			if (tce == null) { throw new ArgumentNullException("tce"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new TernaryConditionalExpressionWrapper(tce, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[tce] = node;
			node.Text = "TernaryConditionalExpression";
			if (NodeImageIndex.ContainsKey(NodeType.TernaryConditionalExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.TernaryConditionalExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.TernaryConditionalExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateNamespaceNode(MetaphysicsIndustries.Build.Namespace _namespace)
		{
			TreeNode	node;

			if (_namespace == null) { throw new ArgumentNullException("_namespace"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new NamespaceWrapper(_namespace, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[_namespace] = node;
			node.Text = _namespace.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Namespace))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Namespace];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Namespace];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateStatementListNode(MetaphysicsIndustries.Build.StatementList sl)
		{
			TreeNode	node;

			if (sl == null) { throw new ArgumentNullException("sl"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new StatementListWrapper(sl, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[sl] = node;
			node.Text = "statements...";
			if (NodeImageIndex.ContainsKey(NodeType.StatementList))
			{
				node.ImageIndex = NodeImageIndex[NodeType.StatementList];
				node.SelectedImageIndex = NodeImageIndex[NodeType.StatementList];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitwiseXorAssignmentExpressionNode(MetaphysicsIndustries.Build.BitwiseXorAssignmentExpression bxae)
		{
			TreeNode	node;

			if (bxae == null) { throw new ArgumentNullException("bxae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitwiseXorAssignmentExpressionWrapper(bxae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[bxae] = node;
			node.Text = "^=";
			if (NodeImageIndex.ContainsKey(NodeType.BitwiseXorAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitwiseXorAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitwiseXorAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBinaryOperationExpressionNode(MetaphysicsIndustries.Build.BinaryOperationExpression boe)
		{
			TreeNode	node;

			if (boe == null) { throw new ArgumentNullException("boe"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BinaryOperationExpressionWrapper(boe, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[boe] = node;
			node.Text = "BinaryOperationExpression";
			if (NodeImageIndex.ContainsKey(NodeType.BinaryOperationExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BinaryOperationExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BinaryOperationExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateForeachStatementNode(MetaphysicsIndustries.Build.ForeachStatement fs)
		{
			TreeNode	node;

			if (fs == null) { throw new ArgumentNullException("fs"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ForeachStatementWrapper(fs, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[fs] = node;
			node.Text = "foreach (...) {...}";
			if (NodeImageIndex.ContainsKey(NodeType.ForeachStatement))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ForeachStatement];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ForeachStatement];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitshiftLeftAssignmentExpressionNode(MetaphysicsIndustries.Build.BitshiftLeftAssignmentExpression blae)
		{
			TreeNode	node;

			if (blae == null) { throw new ArgumentNullException("blae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitshiftLeftAssignmentExpressionWrapper(blae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[blae] = node;
			node.Text = "<<=";
			if (NodeImageIndex.ContainsKey(NodeType.BitshiftLeftAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitshiftLeftAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitshiftLeftAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitshiftRightAssignmentExpressionNode(MetaphysicsIndustries.Build.BitshiftRightAssignmentExpression brae)
		{
			TreeNode	node;

			if (brae == null) { throw new ArgumentNullException("brae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitshiftRightAssignmentExpressionWrapper(brae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[brae] = node;
			node.Text = ">>=";
			if (NodeImageIndex.ContainsKey(NodeType.BitshiftRightAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitshiftRightAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitshiftRightAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitwiseOrExpressionNode(MetaphysicsIndustries.Build.BitwiseOrExpression boe)
		{
			TreeNode	node;

			if (boe == null) { throw new ArgumentNullException("boe"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitwiseOrExpressionWrapper(boe, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[boe] = node;
			node.Text = "|";
			if (NodeImageIndex.ContainsKey(NodeType.BitwiseOrExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitwiseOrExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitwiseOrExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateSubtractionAssignmentExpressionNode(MetaphysicsIndustries.Build.SubtractionAssignmentExpression sae)
		{
			TreeNode	node;

			if (sae == null) { throw new ArgumentNullException("sae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new SubtractionAssignmentExpressionWrapper(sae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[sae] = node;
			node.Text = "-=";
			if (NodeImageIndex.ContainsKey(NodeType.SubtractionAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.SubtractionAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.SubtractionAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateLocalVarNode(MetaphysicsIndustries.Build.LocalVar lv)
		{
			TreeNode	node;

			if (lv == null) { throw new ArgumentNullException("lv"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new LocalVarWrapper(lv, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[lv] = node;
			node.Text = lv.Name;
			if (NodeImageIndex.ContainsKey(NodeType.LocalVar))
			{
				node.ImageIndex = NodeImageIndex[NodeType.LocalVar];
				node.SelectedImageIndex = NodeImageIndex[NodeType.LocalVar];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateLessThanExpressionNode(MetaphysicsIndustries.Build.LessThanExpression lte)
		{
			TreeNode	node;

			if (lte == null) { throw new ArgumentNullException("lte"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new LessThanExpressionWrapper(lte, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[lte] = node;
			node.Text = "<";
			if (NodeImageIndex.ContainsKey(NodeType.LessThanExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.LessThanExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.LessThanExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateNullExpressionNode(MetaphysicsIndustries.Build.NullExpression ne)
		{
			TreeNode	node;

			if (ne == null) { throw new ArgumentNullException("ne"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new NullExpressionWrapper(ne, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ne] = node;
			node.Text = "null";
			if (NodeImageIndex.ContainsKey(NodeType.NullExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.NullExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.NullExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitshiftLeftExpressionNode(MetaphysicsIndustries.Build.BitshiftLeftExpression ble)
		{
			TreeNode	node;

			if (ble == null) { throw new ArgumentNullException("ble"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitshiftLeftExpressionWrapper(ble, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ble] = node;
			node.Text = "<<";
			if (NodeImageIndex.ContainsKey(NodeType.BitshiftLeftExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitshiftLeftExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitshiftLeftExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitwiseAndExpressionNode(MetaphysicsIndustries.Build.BitwiseAndExpression bae)
		{
			TreeNode	node;

			if (bae == null) { throw new ArgumentNullException("bae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitwiseAndExpressionWrapper(bae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[bae] = node;
			node.Text = "&";
			if (NodeImageIndex.ContainsKey(NodeType.BitwiseAndExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitwiseAndExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitwiseAndExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateExpressionStatementNode(MetaphysicsIndustries.Build.ExpressionStatement es)
		{
			TreeNode	node;

			if (es == null) { throw new ArgumentNullException("es"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ExpressionStatementWrapper(es, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[es] = node;
			node.Text = "expr";
			if (NodeImageIndex.ContainsKey(NodeType.ExpressionStatement))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ExpressionStatement];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ExpressionStatement];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateSubtractionExpressionNode(MetaphysicsIndustries.Build.SubtractionExpression se)
		{
			TreeNode	node;

			if (se == null) { throw new ArgumentNullException("se"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new SubtractionExpressionWrapper(se, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[se] = node;
			node.Text = "-";
			if (NodeImageIndex.ContainsKey(NodeType.SubtractionExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.SubtractionExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.SubtractionExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateMultiplicationAssignmentExpressionNode(MetaphysicsIndustries.Build.MultiplicationAssignmentExpression mae)
		{
			TreeNode	node;

			if (mae == null) { throw new ArgumentNullException("mae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new MultiplicationAssignmentExpressionWrapper(mae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[mae] = node;
			node.Text = "*=";
			if (NodeImageIndex.ContainsKey(NodeType.MultiplicationAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.MultiplicationAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.MultiplicationAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateDivisionAssignmentExpressionNode(MetaphysicsIndustries.Build.DivisionAssignmentExpression dae)
		{
			TreeNode	node;

			if (dae == null) { throw new ArgumentNullException("dae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new DivisionAssignmentExpressionWrapper(dae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[dae] = node;
			node.Text = "/=";
			if (NodeImageIndex.ContainsKey(NodeType.DivisionAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.DivisionAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.DivisionAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateAdditionAssignmentExpressionNode(MetaphysicsIndustries.Build.AdditionAssignmentExpression aae)
		{
			TreeNode	node;

			if (aae == null) { throw new ArgumentNullException("aae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new AdditionAssignmentExpressionWrapper(aae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[aae] = node;
			node.Text = "+=";
			if (NodeImageIndex.ContainsKey(NodeType.AdditionAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.AdditionAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.AdditionAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateDecrementExpressionNode(MetaphysicsIndustries.Build.DecrementExpression de)
		{
			TreeNode	node;

			if (de == null) { throw new ArgumentNullException("de"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new DecrementExpressionWrapper(de, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[de] = node;
			node.Text = "typeof";
			if (NodeImageIndex.ContainsKey(NodeType.DecrementExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.DecrementExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.DecrementExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateCharLiteralExpressionNode(MetaphysicsIndustries.Build.CharLiteralExpression cle)
		{
			TreeNode	node;

			if (cle == null) { throw new ArgumentNullException("cle"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new CharLiteralExpressionWrapper(cle, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[cle] = node;
			node.Text = "CharLiteralExpression";
			if (NodeImageIndex.ContainsKey(NodeType.CharLiteralExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.CharLiteralExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.CharLiteralExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitshiftRightExpressionNode(MetaphysicsIndustries.Build.BitshiftRightExpression bre)
		{
			TreeNode	node;

			if (bre == null) { throw new ArgumentNullException("bre"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitshiftRightExpressionWrapper(bre, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[bre] = node;
			node.Text = ">>";
			if (NodeImageIndex.ContainsKey(NodeType.BitshiftRightExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitshiftRightExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitshiftRightExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitwiseNotExpressionNode(MetaphysicsIndustries.Build.BitwiseNotExpression bne)
		{
			TreeNode	node;

			if (bne == null) { throw new ArgumentNullException("bne"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitwiseNotExpressionWrapper(bne, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[bne] = node;
			node.Text = "~";
			if (NodeImageIndex.ContainsKey(NodeType.BitwiseNotExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitwiseNotExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitwiseNotExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBooleanLiteralExpressionNode(MetaphysicsIndustries.Build.BooleanLiteralExpression ble)
		{
			TreeNode	node;

			if (ble == null) { throw new ArgumentNullException("ble"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BooleanLiteralExpressionWrapper(ble, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ble] = node;
			node.Text = "BooleanLiteralExpression";
			if (NodeImageIndex.ContainsKey(NodeType.BooleanLiteralExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BooleanLiteralExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BooleanLiteralExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitwiseXorExpressionNode(MetaphysicsIndustries.Build.BitwiseXorExpression bxe)
		{
			TreeNode	node;

			if (bxe == null) { throw new ArgumentNullException("bxe"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitwiseXorExpressionWrapper(bxe, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[bxe] = node;
			node.Text = "^";
			if (NodeImageIndex.ContainsKey(NodeType.BitwiseXorExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitwiseXorExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitwiseXorExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateEventNode(MetaphysicsIndustries.Build.Event _event)
		{
			TreeNode	node;

			if (_event == null) { throw new ArgumentNullException("_event"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new EventWrapper(_event, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[_event] = node;
			node.Text = _event.Name;
			if (NodeImageIndex.ContainsKey(NodeType.Event))
			{
				node.ImageIndex = NodeImageIndex[NodeType.Event];
				node.SelectedImageIndex = NodeImageIndex[NodeType.Event];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateIntegerLiteralExpressionNode(MetaphysicsIndustries.Build.IntegerLiteralExpression ile)
		{
			TreeNode	node;

			if (ile == null) { throw new ArgumentNullException("ile"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new IntegerLiteralExpressionWrapper(ile, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ile] = node;
			node.Text = "IntegerLiteralExpression";
			if (NodeImageIndex.ContainsKey(NodeType.IntegerLiteralExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.IntegerLiteralExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.IntegerLiteralExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateBitwiseAndAssignmentExpressionNode(MetaphysicsIndustries.Build.BitwiseAndAssignmentExpression baae)
		{
			TreeNode	node;

			if (baae == null) { throw new ArgumentNullException("baae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new BitwiseAndAssignmentExpressionWrapper(baae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[baae] = node;
			node.Text = "&=";
			if (NodeImageIndex.ContainsKey(NodeType.BitwiseAndAssignmentExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.BitwiseAndAssignmentExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.BitwiseAndAssignmentExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateGreaterThanExpressionNode(MetaphysicsIndustries.Build.GreaterThanExpression gte)
		{
			TreeNode	node;

			if (gte == null) { throw new ArgumentNullException("gte"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new GreaterThanExpressionWrapper(gte, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[gte] = node;
			node.Text = ">";
			if (NodeImageIndex.ContainsKey(NodeType.GreaterThanExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.GreaterThanExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.GreaterThanExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateDoubleLiteralExpressionNode(MetaphysicsIndustries.Build.DoubleLiteralExpression dle)
		{
			TreeNode	node;

			if (dle == null) { throw new ArgumentNullException("dle"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new DoubleLiteralExpressionWrapper(dle, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[dle] = node;
			node.Text = "DoubleLiteralExpression";
			if (NodeImageIndex.ContainsKey(NodeType.DoubleLiteralExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.DoubleLiteralExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.DoubleLiteralExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateEventAccessExpressionNode(MetaphysicsIndustries.Build.EventAccessExpression eae)
		{
			TreeNode	node;

			if (eae == null) { throw new ArgumentNullException("eae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new EventAccessExpressionWrapper(eae, node, NodeImageIndex);
			(objectWrapper as EventAccessExpressionWrapper).MemberEventChanged += new EventHandler(ZirconiaControl_EventAccessExpression_MemberEventChanged);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[eae] = node;
			node.Text = "EventAccessExpression";
			if (NodeImageIndex.ContainsKey(NodeType.EventAccessExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.EventAccessExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.EventAccessExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateNotEqualExpressionNode(MetaphysicsIndustries.Build.NotEqualExpression nee)
		{
			TreeNode	node;

			if (nee == null) { throw new ArgumentNullException("nee"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new NotEqualExpressionWrapper(nee, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[nee] = node;
			node.Text = "!=";
			if (NodeImageIndex.ContainsKey(NodeType.NotEqualExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.NotEqualExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.NotEqualExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateLogicalNotExpressionNode(MetaphysicsIndustries.Build.LogicalNotExpression lne)
		{
			TreeNode	node;

			if (lne == null) { throw new ArgumentNullException("lne"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new LogicalNotExpressionWrapper(lne, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[lne] = node;
			node.Text = "!";
			if (NodeImageIndex.ContainsKey(NodeType.LogicalNotExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.LogicalNotExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.LogicalNotExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateGreaterOrEqualExpressionNode(MetaphysicsIndustries.Build.GreaterOrEqualExpression goee)
		{
			TreeNode	node;

			if (goee == null) { throw new ArgumentNullException("goee"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new GreaterOrEqualExpressionWrapper(goee, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[goee] = node;
			node.Text = ">=";
			if (NodeImageIndex.ContainsKey(NodeType.GreaterOrEqualExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.GreaterOrEqualExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.GreaterOrEqualExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateForStatementNode(MetaphysicsIndustries.Build.ForStatement fs)
		{
			TreeNode	node;

			if (fs == null) { throw new ArgumentNullException("fs"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ForStatementWrapper(fs, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[fs] = node;
			node.Text = "for (...) {...}";
			if (NodeImageIndex.ContainsKey(NodeType.ForStatement))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ForStatement];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ForStatement];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateArrayElementAccessExpressionNode(MetaphysicsIndustries.Build.ArrayElementAccessExpression aeae)
		{
			TreeNode	node;

			if (aeae == null) { throw new ArgumentNullException("aeae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new ArrayElementAccessExpressionWrapper(aeae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[aeae] = node;
			node.Text = "ArrayElementAccessExpression";
			if (NodeImageIndex.ContainsKey(NodeType.ArrayElementAccessExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.ArrayElementAccessExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.ArrayElementAccessExpression];
			}

			node.ExpandAll();

			return node;
		}

		public TreeNode GenerateAdditionExpressionNode(MetaphysicsIndustries.Build.AdditionExpression ae)
		{
			TreeNode	node;

			if (ae == null) { throw new ArgumentNullException("ae"); }

			node = new TreeNode();
			ObjectWrapper objectWrapper = new AdditionExpressionWrapper(ae, node, NodeImageIndex);
			//objectWrapper.Node = node;
			//objectWrapper.InitExtraNodes(node);
			NodeTags[ae] = node;
			node.Text = "+";
			if (NodeImageIndex.ContainsKey(NodeType.AdditionExpression))
			{
				node.ImageIndex = NodeImageIndex[NodeType.AdditionExpression];
				node.SelectedImageIndex = NodeImageIndex[NodeType.AdditionExpression];
			}

			node.ExpandAll();

			return node;
		}

		private ContextMenuStrip GenerateMenu(object obj)
		{
			ContextMenuStrip menu = new ContextMenuStrip();
			ToolStripMenuItem item;



			if (obj is Event)
			{
				item = new ToolStripMenuItem("Add add");
				item.Click += new EventHandler(this.AddAddEventAccessorToEvent_Click);
				menu.Items.Add(item);
				item.Enabled = ((obj as Event).AddAccessor == null);

				item = new ToolStripMenuItem("Add remove");
				item.Click += new EventHandler(this.AddRemoveEventAccessorToEvent_Click);
				menu.Items.Add(item);
				item.Enabled = ((obj as Event).RemoveAccessor == null);

			}

			if (obj is Method)
			{
				item = new ToolStripMenuItem("Add Parameter");
				item.Click += new EventHandler(this.AddParameterToMethod_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add LocalVar");
				item.Click += new EventHandler(this.AddLocalVarToMethod_Click);
				menu.Items.Add(item);

			}

			if (obj is Property)
			{
				item = new ToolStripMenuItem("Add get");
				item.Click += new EventHandler(this.AddGetPropertyAccessorToProperty_Click);
				menu.Items.Add(item);
				item.Enabled = ((obj as Property).GetAccessor == null);

				item = new ToolStripMenuItem("Add set");
				item.Click += new EventHandler(this.AddSetPropertyAccessorToProperty_Click);
				menu.Items.Add(item);
				item.Enabled = ((obj as Property).SetAccessor == null);

			}

			if (obj is Type)
			{
				item = new ToolStripMenuItem("Add Method");
				item.Click += new EventHandler(this.AddMethodToType_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add Property");
				item.Click += new EventHandler(this.AddPropertyToType_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add Event");
				item.Click += new EventHandler(this.AddEventToType_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add Constructor");
				item.Click += new EventHandler(this.AddConstructorToType_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add Static Constructor");
				item.Click += new EventHandler(this.AddStaticConstructorToType_Click);
				menu.Items.Add(item);
				item.Enabled = ((obj as Type).StaticConstructor == null);

			}

			if (obj is IStatementContainer)
			{
				item = new ToolStripMenuItem("Add do while loop");
				item.Click += new EventHandler(this.AddDoWhileStatementToIStatementContainer_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add basic statement");
				item.Click += new EventHandler(this.AddExpressionStatementToIStatementContainer_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add foreach loop");
				item.Click += new EventHandler(this.AddForeachStatementToIStatementContainer_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add for loop");
				item.Click += new EventHandler(this.AddForStatementToIStatementContainer_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add if block");
				item.Click += new EventHandler(this.AddIfStatementToIStatementContainer_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add no operation");
				item.Click += new EventHandler(this.AddNopStatementToIStatementContainer_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add while loop");
				item.Click += new EventHandler(this.AddWhileStatementToIStatementContainer_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add statement list");
				item.Click += new EventHandler(this.AddStatementListToIStatementContainer_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add return");
				item.Click += new EventHandler(this.AddReturnStatementToIStatementContainer_Click);
				menu.Items.Add(item);

			}

			if (obj is Namespace)
			{
				item = new ToolStripMenuItem("Add Namespace");
				item.Click += new EventHandler(this.AddNamespaceToNamespace_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add Class");
				item.Click += new EventHandler(this.AddClassToNamespace_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add Interface");
				item.Click += new EventHandler(this.AddInterfaceToNamespace_Click);
				menu.Items.Add(item);

				item = new ToolStripMenuItem("Add Interlinking");
				item.Click += new EventHandler(this.AddInterlinkingToNamespace_Click);
				menu.Items.Add(item);

			}

			if (obj is Class)
			{
				item = new ToolStripMenuItem("Add Field");
				item.Click += new EventHandler(this.AddFieldToClass_Click);
				menu.Items.Add(item);

			}

			if (obj is PropertyRepWrapperBase)
			{
                PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;

                System.Type type = null;

                if (rep.PropertyBase != null)
                {
                    type = rep.PropertyBase.GetType();
                }

				if (rep.PropertyType == typeof(Interlinking))
				{
					item = new ToolStripMenuItem("Class");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToClass_Click);
					if (type != null && type == typeof(Class)) { item.Checked = true; }
					menu.Items.Add(item);

				}
				else if (rep.PropertyType == typeof(Expression))
				{
					ToolStripMenuItem unaryOperationExpressionMenu = new ToolStripMenuItem("UnaryOperationExpression");
					ToolStripMenuItem binaryOperationExpressionMenu = new ToolStripMenuItem("BinaryOperationExpression");

					item = new ToolStripMenuItem("null");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToNullExpression_Click);
					if (type != null && type == typeof(NullExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("this");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToThisExpression_Click);
					if (type != null && type == typeof(ThisExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("value");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToValueExpression_Click);
					if (type != null && type == typeof(ValueExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("true/false");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBooleanLiteralExpression_Click);
					if (type != null && type == typeof(BooleanLiteralExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("\"...\"");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToStringLiteralExpression_Click);
					if (type != null && type == typeof(StringLiteralExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("'a'");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToCharLiteralExpression_Click);
					if (type != null && type == typeof(CharLiteralExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("123");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToIntegerLiteralExpression_Click);
					if (type != null && type == typeof(IntegerLiteralExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("3.14");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToDoubleLiteralExpression_Click);
					if (type != null && type == typeof(DoubleLiteralExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("3.14f");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToSingleLiteralExpression_Click);
					if (type != null && type == typeof(SingleLiteralExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("obj.Method()");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToMethodCallExpression_Click);
					if (type != null && type == typeof(MethodCallExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("obj.Property");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToPropertyAccessExpression_Click);
					if (type != null && type == typeof(PropertyAccessExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("obj.Event(this, e)");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToEventAccessExpression_Click);
					if (type != null && type == typeof(EventAccessExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("obj.Field");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToFieldAccessExpression_Click);
					if (type != null && type == typeof(FieldAccessExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("LocalVar");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToLocalVarAccessExpression_Click);
					if (type != null && type == typeof(LocalVarAccessExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("Parameter");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToParameterAccessExpression_Click);
					if (type != null && type == typeof(ParameterAccessExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("array[index]");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToArrayElementAccessExpression_Click);
					if (type != null && type == typeof(ArrayElementAccessExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("? :");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToTernaryConditionalExpression_Click);
					if (type != null && type == typeof(TernaryConditionalExpression)) { item.Checked = true; }
					menu.Items.Add(item);

					item = unaryOperationExpressionMenu;
					menu.Items.Add(item);

					item = binaryOperationExpressionMenu;
					menu.Items.Add(item);

					item = new ToolStripMenuItem("+=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToAdditionAssignmentExpression_Click);
					if (type != null && type == typeof(AdditionAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("+");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToAdditionExpression_Click);
					if (type != null && type == typeof(AdditionExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToAssignmentExpression_Click);
					if (type != null && type == typeof(AssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("<<=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitshiftLeftAssignmentExpression_Click);
					if (type != null && type == typeof(BitshiftLeftAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("<<");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitshiftLeftExpression_Click);
					if (type != null && type == typeof(BitshiftLeftExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem(">>=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitshiftRightAssignmentExpression_Click);
					if (type != null && type == typeof(BitshiftRightAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem(">>");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitshiftRightExpression_Click);
					if (type != null && type == typeof(BitshiftRightExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("&&=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitwiseAndAssignmentExpression_Click);
					if (type != null && type == typeof(BitwiseAndAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("&&");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitwiseAndExpression_Click);
					if (type != null && type == typeof(BitwiseAndExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("|=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitwiseOrAssignmentExpression_Click);
					if (type != null && type == typeof(BitwiseOrAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("|");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitwiseOrExpression_Click);
					if (type != null && type == typeof(BitwiseOrExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("^=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitwiseXorAssignmentExpression_Click);
					if (type != null && type == typeof(BitwiseXorAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("^");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitwiseXorExpression_Click);
					if (type != null && type == typeof(BitwiseXorExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("/=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToDivisionAssignmentExpression_Click);
					if (type != null && type == typeof(DivisionAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("/");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToDivisionExpression_Click);
					if (type != null && type == typeof(DivisionExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("==");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToEqualExpression_Click);
					if (type != null && type == typeof(EqualExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem(">=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToGreaterOrEqualExpression_Click);
					if (type != null && type == typeof(GreaterOrEqualExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem(">");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToGreaterThanExpression_Click);
					if (type != null && type == typeof(GreaterThanExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("<=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToLessOrEqualExpression_Click);
					if (type != null && type == typeof(LessOrEqualExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("<");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToLessThanExpression_Click);
					if (type != null && type == typeof(LessThanExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("&&&&");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToLogicalAndExpression_Click);
					if (type != null && type == typeof(LogicalAndExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("||");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToLogicalOrExpression_Click);
					if (type != null && type == typeof(LogicalOrExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("%=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToModAssignmentExpression_Click);
					if (type != null && type == typeof(ModAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("%");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToModExpression_Click);
					if (type != null && type == typeof(ModExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("*=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToMultiplicationAssignmentExpression_Click);
					if (type != null && type == typeof(MultiplicationAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("*");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToMultiplicationExpression_Click);
					if (type != null && type == typeof(MultiplicationExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("!=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToNotEqualExpression_Click);
					if (type != null && type == typeof(NotEqualExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("-=");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToSubtractionAssignmentExpression_Click);
					if (type != null && type == typeof(SubtractionAssignmentExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("-");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToSubtractionExpression_Click);
					if (type != null && type == typeof(SubtractionExpression)) { item.Checked = true; }
					binaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("~");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToBitwiseNotExpression_Click);
					if (type != null && type == typeof(BitwiseNotExpression)) { item.Checked = true; }
					unaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("!");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToLogicalNotExpression_Click);
					if (type != null && type == typeof(LogicalNotExpression)) { item.Checked = true; }
					unaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("typeof");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToTypeOfExpression_Click);
					if (type != null && type == typeof(TypeOfExpression)) { item.Checked = true; }
					unaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("++");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToIncrementExpression_Click);
					if (type != null && type == typeof(IncrementExpression)) { item.Checked = true; }
					unaryOperationExpressionMenu.DropDownItems.Add(item);

					item = new ToolStripMenuItem("--");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToDecrementExpression_Click);
					if (type != null && type == typeof(DecrementExpression)) { item.Checked = true; }
					unaryOperationExpressionMenu.DropDownItems.Add(item);

				}
				else if (rep.PropertyType == typeof(Event))
				{
					item = PropertyRepEventMenuHandler();
					menu.Items.Add(item);

				}
				else if (rep.PropertyType == typeof(Method))
				{
					item = PropertyRepMethodMenuHandler();
					menu.Items.Add(item);

				}
				else if (rep.PropertyType == typeof(Property))
				{
					item = PropertyRepPropertyMenuHandler();
					menu.Items.Add(item);

				}
				else if (rep.PropertyType == typeof(LocalVar))
				{
					item = PropertyRepLocalVarMenuHandler();
					menu.Items.Add(item);

				}
				else if (rep.PropertyType == typeof(Field))
				{
					item = PropertyRepFieldMenuHandler();
					menu.Items.Add(item);

				}
				else if (rep.PropertyType == typeof(Parameter))
				{
					item = PropertyRepParameterMenuHandler();
					menu.Items.Add(item);

				}
				else if (rep.PropertyType == typeof(Class))
				{
					item = PropertRepClassMenuHandler();
					menu.Items.Add(item);

				}
				else if (rep.PropertyType == typeof(Statement))
				{
					item = new ToolStripMenuItem("do while loop");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToDoWhileStatement_Click);
					if (type != null && type == typeof(DoWhileStatement)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("basic statement");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToExpressionStatement_Click);
					if (type != null && type == typeof(ExpressionStatement)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("foreach loop");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToForeachStatement_Click);
					if (type != null && type == typeof(ForeachStatement)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("for loop");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToForStatement_Click);
					if (type != null && type == typeof(ForStatement)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("if block");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToIfStatement_Click);
					if (type != null && type == typeof(IfStatement)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("no operation");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToNopStatement_Click);
					if (type != null && type == typeof(NopStatement)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("while loop");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToWhileStatement_Click);
					if (type != null && type == typeof(WhileStatement)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("statement list");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToStatementList_Click);
					if (type != null && type == typeof(StatementList)) { item.Checked = true; }
					menu.Items.Add(item);

					item = new ToolStripMenuItem("return");
					item.Click += new EventHandler(this.SetPropertyRepWrapperBaseToReturnStatement_Click);
					if (type != null && type == typeof(ReturnStatement)) { item.Checked = true; }
					menu.Items.Add(item);

				}
			}

			return menu;
		}

        public void SyncTreeToProject(TreeNode syncNode)
        {
            if (syncNode != null)
            {
                object obj = syncNode.Tag;
                obj = UnwrapObject(obj);

                if (obj is Event)
                {
                    Event parent = obj as Event;
                    TreeNode node2;

                    if (parent.AddAccessor != null)
                    {
                        node2 = GenerateEventAccessorNode(parent.AddAccessor);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }
                    if (parent.RemoveAccessor != null)
                    {
                        node2 = GenerateEventAccessorNode(parent.RemoveAccessor);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }

                    SortNodes(syncNode);
                    syncNode.Expand();
                }

                if (obj is Method)
                {
                    Method parent = obj as Method;
                    TreeNode node2;

                    foreach (Parameter child in parent.Parameters)
                    {
                        node2 = GenerateParameterNode(child);
                        (syncNode.Tag as MethodWrapper).ParametersNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }
                    foreach (LocalVar child in parent.LocalVars)
                    {
                        node2 = GenerateLocalVarNode(child);
                        (syncNode.Tag as MethodWrapper).LocalVarsNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }

                    SortNodes(syncNode);
                    syncNode.Expand();
                }

                if (obj is Property)
                {
                    Property parent = obj as Property;
                    TreeNode node2;

                    if (parent.GetAccessor != null)
                    {
                        node2 = GeneratePropertyAccessorNode(parent.GetAccessor);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }
                    if (parent.SetAccessor != null)
                    {
                        node2 = GeneratePropertyAccessorNode(parent.SetAccessor);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }

                    SortNodes(syncNode);
                    syncNode.Expand();
                }

                if (obj is Type)
                {
                    Type parent = obj as Type;
                    TreeNode node2;

                    foreach (Method child in parent.Methods)
                    {
                        node2 = GenerateMethodNode(child);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }
                    foreach (Property child in parent.Properties)
                    {
                        node2 = GeneratePropertyNode(child);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }
                    foreach (Event child in parent.Events)
                    {
                        node2 = GenerateEventNode(child);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }
                    foreach (Constructor child in parent.Constructors)
                    {
                        node2 = GenerateConstructorNode(child);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }
                    if (parent.StaticConstructor != null)
                    {
                        node2 = GenerateStaticConstructorNode(parent.StaticConstructor);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }

                    SortNodes(syncNode);
                    syncNode.Expand();
                }

                if (obj is IStatementContainer)
                {
                    IStatementContainer parent = obj as IStatementContainer;
                    TreeNode node2;

                    foreach (Statement child in parent.Statements)
                    {
                        if (child is DoWhileStatement)
                        {
                            DoWhileStatement child2 = child as DoWhileStatement;

                            node2 = GenerateDoWhileStatementNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                        else if (child is ExpressionStatement)
                        {
                            ExpressionStatement child2 = child as ExpressionStatement;

                            node2 = GenerateExpressionStatementNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                        else if (child is ForeachStatement)
                        {
                            ForeachStatement child2 = child as ForeachStatement;

                            node2 = GenerateForeachStatementNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                        else if (child is ForStatement)
                        {
                            ForStatement child2 = child as ForStatement;

                            node2 = GenerateForStatementNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                        else if (child is IfStatement)
                        {
                            IfStatement child2 = child as IfStatement;

                            node2 = GenerateIfStatementNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                        else if (child is NopStatement)
                        {
                            NopStatement child2 = child as NopStatement;

                            node2 = GenerateNopStatementNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                        else if (child is WhileStatement)
                        {
                            WhileStatement child2 = child as WhileStatement;

                            node2 = GenerateWhileStatementNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                        else if (child is StatementList)
                        {
                            StatementList child2 = child as StatementList;

                            node2 = GenerateStatementListNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                        else if (child is ReturnStatement)
                        {
                            ReturnStatement child2 = child as ReturnStatement;

                            node2 = GenerateReturnStatementNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                    }

                    SortNodes(syncNode);
                    syncNode.Expand();
                }

                if (obj is Namespace)
                {
                    Namespace parent = obj as Namespace;
                    TreeNode node2;

                    foreach (Namespace child in parent.Namespaces)
                    {
                        node2 = GenerateNamespaceNode(child);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }
                    foreach (Interlinking child in parent.ParentProject.Interlinkings)
                    {
                        node2 = GenerateInterlinkingNode(child);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }
                    foreach (Type child in parent.Types)
                    {
                        if (child is Class)
                        {
                            Class child2 = child as Class;

                            node2 = GenerateClassNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                        else if (child is Interface)
                        {
                            Interface child2 = child as Interface;

                            node2 = GenerateInterfaceNode(child2);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                        }
                    }

                    SortNodes(syncNode);
                    syncNode.Expand();
                }

                if (obj is Class)
                {
                    Class parent = obj as Class;
                    TreeNode node2;

                    foreach (Field child in parent.Fields)
                    {
                        node2 = GenerateFieldNode(child);
                        syncNode.Nodes.Add(node2);
                        SyncTreeToProject(node2);
                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
                    }

                    SortNodes(syncNode);
                    syncNode.Expand();
                }

                if (obj is PropertyRepWrapperBase)
                {
                    PropertyRepWrapperBase parent = obj as PropertyRepWrapperBase;
                    TreeNode node2;

                    if (parent.PropertyBase != null)
                    {
                        object prop = parent.PropertyBase;
                        System.Type type = prop.GetType();

						if (type == typeof(DoWhileStatement))
						{
                            node2 = GenerateDoWhileStatementNode(prop as DoWhileStatement);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ExpressionStatement))
						{
                            node2 = GenerateExpressionStatementNode(prop as ExpressionStatement);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ForeachStatement))
						{
                            node2 = GenerateForeachStatementNode(prop as ForeachStatement);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ForStatement))
						{
                            node2 = GenerateForStatementNode(prop as ForStatement);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(IfStatement))
						{
                            node2 = GenerateIfStatementNode(prop as IfStatement);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(NopStatement))
						{
                            node2 = GenerateNopStatementNode(prop as NopStatement);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(WhileStatement))
						{
                            node2 = GenerateWhileStatementNode(prop as WhileStatement);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(StatementList))
						{
                            node2 = GenerateStatementListNode(prop as StatementList);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ReturnStatement))
						{
                            node2 = GenerateReturnStatementNode(prop as ReturnStatement);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(NullExpression))
						{
                            node2 = GenerateNullExpressionNode(prop as NullExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ThisExpression))
						{
                            node2 = GenerateThisExpressionNode(prop as ThisExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ValueExpression))
						{
                            node2 = GenerateValueExpressionNode(prop as ValueExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BooleanLiteralExpression))
						{
                            node2 = GenerateBooleanLiteralExpressionNode(prop as BooleanLiteralExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(StringLiteralExpression))
						{
                            node2 = GenerateStringLiteralExpressionNode(prop as StringLiteralExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(CharLiteralExpression))
						{
                            node2 = GenerateCharLiteralExpressionNode(prop as CharLiteralExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(IntegerLiteralExpression))
						{
                            node2 = GenerateIntegerLiteralExpressionNode(prop as IntegerLiteralExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(DoubleLiteralExpression))
						{
                            node2 = GenerateDoubleLiteralExpressionNode(prop as DoubleLiteralExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(SingleLiteralExpression))
						{
                            node2 = GenerateSingleLiteralExpressionNode(prop as SingleLiteralExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(MethodCallExpression))
						{
                            node2 = GenerateMethodCallExpressionNode(prop as MethodCallExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(PropertyAccessExpression))
						{
                            node2 = GeneratePropertyAccessExpressionNode(prop as PropertyAccessExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(EventAccessExpression))
						{
                            node2 = GenerateEventAccessExpressionNode(prop as EventAccessExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(FieldAccessExpression))
						{
                            node2 = GenerateFieldAccessExpressionNode(prop as FieldAccessExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(LocalVarAccessExpression))
						{
                            node2 = GenerateLocalVarAccessExpressionNode(prop as LocalVarAccessExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ParameterAccessExpression))
						{
                            node2 = GenerateParameterAccessExpressionNode(prop as ParameterAccessExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ArrayElementAccessExpression))
						{
                            node2 = GenerateArrayElementAccessExpressionNode(prop as ArrayElementAccessExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(TernaryConditionalExpression))
						{
                            node2 = GenerateTernaryConditionalExpressionNode(prop as TernaryConditionalExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(UnaryOperationExpression))
						{
                            node2 = GenerateUnaryOperationExpressionNode(prop as UnaryOperationExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BinaryOperationExpression))
						{
                            node2 = GenerateBinaryOperationExpressionNode(prop as BinaryOperationExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(Class))
						{
                            node2 = GenerateClassNode(prop as Class);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(AdditionAssignmentExpression))
						{
                            node2 = GenerateAdditionAssignmentExpressionNode(prop as AdditionAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(AdditionExpression))
						{
                            node2 = GenerateAdditionExpressionNode(prop as AdditionExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(AssignmentExpression))
						{
                            node2 = GenerateAssignmentExpressionNode(prop as AssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitshiftLeftAssignmentExpression))
						{
                            node2 = GenerateBitshiftLeftAssignmentExpressionNode(prop as BitshiftLeftAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitshiftLeftExpression))
						{
                            node2 = GenerateBitshiftLeftExpressionNode(prop as BitshiftLeftExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitshiftRightAssignmentExpression))
						{
                            node2 = GenerateBitshiftRightAssignmentExpressionNode(prop as BitshiftRightAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitshiftRightExpression))
						{
                            node2 = GenerateBitshiftRightExpressionNode(prop as BitshiftRightExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitwiseAndAssignmentExpression))
						{
                            node2 = GenerateBitwiseAndAssignmentExpressionNode(prop as BitwiseAndAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitwiseAndExpression))
						{
                            node2 = GenerateBitwiseAndExpressionNode(prop as BitwiseAndExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitwiseOrAssignmentExpression))
						{
                            node2 = GenerateBitwiseOrAssignmentExpressionNode(prop as BitwiseOrAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitwiseOrExpression))
						{
                            node2 = GenerateBitwiseOrExpressionNode(prop as BitwiseOrExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitwiseXorAssignmentExpression))
						{
                            node2 = GenerateBitwiseXorAssignmentExpressionNode(prop as BitwiseXorAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitwiseXorExpression))
						{
                            node2 = GenerateBitwiseXorExpressionNode(prop as BitwiseXorExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(DivisionAssignmentExpression))
						{
                            node2 = GenerateDivisionAssignmentExpressionNode(prop as DivisionAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(DivisionExpression))
						{
                            node2 = GenerateDivisionExpressionNode(prop as DivisionExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(EqualExpression))
						{
                            node2 = GenerateEqualExpressionNode(prop as EqualExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(GreaterOrEqualExpression))
						{
                            node2 = GenerateGreaterOrEqualExpressionNode(prop as GreaterOrEqualExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(GreaterThanExpression))
						{
                            node2 = GenerateGreaterThanExpressionNode(prop as GreaterThanExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(LessOrEqualExpression))
						{
                            node2 = GenerateLessOrEqualExpressionNode(prop as LessOrEqualExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(LessThanExpression))
						{
                            node2 = GenerateLessThanExpressionNode(prop as LessThanExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(LogicalAndExpression))
						{
                            node2 = GenerateLogicalAndExpressionNode(prop as LogicalAndExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(LogicalOrExpression))
						{
                            node2 = GenerateLogicalOrExpressionNode(prop as LogicalOrExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ModAssignmentExpression))
						{
                            node2 = GenerateModAssignmentExpressionNode(prop as ModAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(ModExpression))
						{
                            node2 = GenerateModExpressionNode(prop as ModExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(MultiplicationAssignmentExpression))
						{
                            node2 = GenerateMultiplicationAssignmentExpressionNode(prop as MultiplicationAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(MultiplicationExpression))
						{
                            node2 = GenerateMultiplicationExpressionNode(prop as MultiplicationExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(NotEqualExpression))
						{
                            node2 = GenerateNotEqualExpressionNode(prop as NotEqualExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(SubtractionAssignmentExpression))
						{
                            node2 = GenerateSubtractionAssignmentExpressionNode(prop as SubtractionAssignmentExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(SubtractionExpression))
						{
                            node2 = GenerateSubtractionExpressionNode(prop as SubtractionExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(BitwiseNotExpression))
						{
                            node2 = GenerateBitwiseNotExpressionNode(prop as BitwiseNotExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(LogicalNotExpression))
						{
                            node2 = GenerateLogicalNotExpressionNode(prop as LogicalNotExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(TypeOfExpression))
						{
                            node2 = GenerateTypeOfExpressionNode(prop as TypeOfExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(IncrementExpression))
						{
                            node2 = GenerateIncrementExpressionNode(prop as IncrementExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
						else if (type == typeof(DecrementExpression))
						{
                            node2 = GenerateDecrementExpressionNode(prop as DecrementExpression);
                            syncNode.Nodes.Add(node2);
                            SyncTreeToProject(node2);
                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);
						}
                    }

                    SortNodes(syncNode);
                    syncNode.Expand();
                }

            }
            else
            {
                this.treeView1.Nodes.Clear();
                NodeTags.Clear();

                TreeNode    node = GenerateNamespaceNode(this.Project.GlobalNamespace);
                node.Text = "[Global Namespace]";
                treeView1.Nodes.Add(node);

                this.SyncTreeToProject(node);
            }
        }
    }
}


