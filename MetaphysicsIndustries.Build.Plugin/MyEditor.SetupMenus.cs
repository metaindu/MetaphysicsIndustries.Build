//
// MyEditor.SetupMenus.cs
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
		ContextMenuStrip IStatementContainerMenu;
		ContextMenuStrip TypeMenu;
		ContextMenuStrip EventMenu;
		ToolStripMenuItem AddAddEventAccessorToEventMenuItem;
		ToolStripMenuItem AddRemoveEventAccessorToEventMenuItem;
		ContextMenuStrip NamespaceMenu;
		ContextMenuStrip ClassMenu;
		ToolStripMenuItem AddStaticConstructorToClassMenuItem;
		ToolStripMenuItem AddDestructorToClassMenuItem;
		ContextMenuStrip PropertyMenu;
		ToolStripMenuItem AddGetPropertyAccessorToPropertyMenuItem;
		ToolStripMenuItem AddSetPropertyAccessorToPropertyMenuItem;
		ContextMenuStrip PropertyRepWrapperBaseMenu;

        private void SetupMenus()
        {
            ContextMenuStrip menu;
            ToolStripMenuItem item;

			menu = IStatementContainerMenu = new ContextMenuStrip();

			item = new ToolStripMenuItem("Add do while");
			item.Click += new EventHandler(this.AddDoWhileStatementToIStatementContainer_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add Expression Statement");
			item.Click += new EventHandler(this.AddExpressionStatementToIStatementContainer_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add foreach");
			item.Click += new EventHandler(this.AddForeachStatementToIStatementContainer_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add for");
			item.Click += new EventHandler(this.AddForStatementToIStatementContainer_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add if");
			item.Click += new EventHandler(this.AddIfStatementToIStatementContainer_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add no operation");
			item.Click += new EventHandler(this.AddNopStatementToIStatementContainer_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add while");
			item.Click += new EventHandler(this.AddWhileStatementToIStatementContainer_Click);
			menu.Items.Add(item);

			menu.Items.Add(new ToolStripSeparator());

			item = new ToolStripMenuItem("Delete");
			//item.Click += new EventHandler(this.DeleteWhileStatement_Click);
			menu.Items.Add(item);

			////////

			menu = TypeMenu = new ContextMenuStrip();

			item = new ToolStripMenuItem("Add Method");
			item.Click += new EventHandler(this.AddMethodToType_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add Property");
			item.Click += new EventHandler(this.AddPropertyToType_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add Event");
			item.Click += new EventHandler(this.AddEventToType_Click);
			menu.Items.Add(item);

			menu.Items.Add(new ToolStripSeparator());

			item = new ToolStripMenuItem("Delete");
			//item.Click += new EventHandler(this.DeleteEvent_Click);
			menu.Items.Add(item);

			////////

			menu = EventMenu = new ContextMenuStrip();

			item = new ToolStripMenuItem("Add add");
			item.Click += new EventHandler(this.AddAddEventAccessorToEvent_Click);
			menu.Items.Add(item);
			AddAddEventAccessorToEventMenuItem = item;

			item = new ToolStripMenuItem("Add remove");
			item.Click += new EventHandler(this.AddRemoveEventAccessorToEvent_Click);
			menu.Items.Add(item);
			AddRemoveEventAccessorToEventMenuItem = item;

			menu.Items.Add(new ToolStripSeparator());

			item = new ToolStripMenuItem("Delete");
			//item.Click += new EventHandler(this.DeleteRemoveEventAccessor_Click);
			menu.Items.Add(item);

			////////

			menu = NamespaceMenu = new ContextMenuStrip();

			item = new ToolStripMenuItem("Add Namespace");
			item.Click += new EventHandler(this.AddNamespaceToNamespace_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add Class");
			item.Click += new EventHandler(this.AddClassToNamespace_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add Interface");
			item.Click += new EventHandler(this.AddInterfaceToNamespace_Click);
			menu.Items.Add(item);

			menu.Items.Add(new ToolStripSeparator());

			item = new ToolStripMenuItem("Delete");
			//item.Click += new EventHandler(this.DeleteInterface_Click);
			menu.Items.Add(item);

			////////

			menu = ClassMenu = new ContextMenuStrip();

			item = new ToolStripMenuItem("Add Static Constructor");
			item.Click += new EventHandler(this.AddStaticConstructorToClass_Click);
			menu.Items.Add(item);
			AddStaticConstructorToClassMenuItem = item;

			item = new ToolStripMenuItem("Add Constructor");
			item.Click += new EventHandler(this.AddConstructorToClass_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add Destructor");
			item.Click += new EventHandler(this.AddDestructorToClass_Click);
			menu.Items.Add(item);
			AddDestructorToClassMenuItem = item;

			item = new ToolStripMenuItem("Add Field");
			item.Click += new EventHandler(this.AddFieldToClass_Click);
			menu.Items.Add(item);

			menu.Items.Add(new ToolStripSeparator());

			item = new ToolStripMenuItem("Delete");
			//item.Click += new EventHandler(this.DeleteField_Click);
			menu.Items.Add(item);

			////////

			menu = PropertyMenu = new ContextMenuStrip();

			item = new ToolStripMenuItem("Add get");
			item.Click += new EventHandler(this.AddGetPropertyAccessorToProperty_Click);
			menu.Items.Add(item);
			AddGetPropertyAccessorToPropertyMenuItem = item;

			item = new ToolStripMenuItem("Add set");
			item.Click += new EventHandler(this.AddSetPropertyAccessorToProperty_Click);
			menu.Items.Add(item);
			AddSetPropertyAccessorToPropertyMenuItem = item;

			menu.Items.Add(new ToolStripSeparator());

			item = new ToolStripMenuItem("Delete");
			//item.Click += new EventHandler(this.DeleteSetPropertyAccessor_Click);
			menu.Items.Add(item);

			////////

			menu = PropertyRepWrapperBaseMenu = new ContextMenuStrip();

			item = new ToolStripMenuItem("Add do while loop");
			item.Click += new EventHandler(this.AddDoWhileStatementToPropertyRepWrapperBase_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add basic statement");
			item.Click += new EventHandler(this.AddExpressionStatementToPropertyRepWrapperBase_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add foreach loop");
			item.Click += new EventHandler(this.AddForeachStatementToPropertyRepWrapperBase_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add for loop");
			item.Click += new EventHandler(this.AddForStatementToPropertyRepWrapperBase_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add if block");
			item.Click += new EventHandler(this.AddIfStatementToPropertyRepWrapperBase_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add no operation");
			item.Click += new EventHandler(this.AddNopStatementToPropertyRepWrapperBase_Click);
			menu.Items.Add(item);

			item = new ToolStripMenuItem("Add while loop");
			item.Click += new EventHandler(this.AddWhileStatementToPropertyRepWrapperBase_Click);
			menu.Items.Add(item);

			menu.Items.Add(new ToolStripSeparator());

			item = new ToolStripMenuItem("Delete");
			//item.Click += new EventHandler(this.DeleteWhileStatement_Click);
			menu.Items.Add(item);

			////////


        }

		void UpdateIStatementContainerMenu()
		{
		}

		void UpdateTypeMenu()
		{
		}

		void UpdateEventMenu()
		{
			if ((treeView1.SelectedNode.Tag as EventWrapper).Event.AddAccessor == null)
			{
				AddAddEventAccessorToEventMenuItem.Enabled = true;
			}
			else
			{
				AddAddEventAccessorToEventMenuItem.Enabled = false;
			}
			if ((treeView1.SelectedNode.Tag as EventWrapper).Event.RemoveAccessor == null)
			{
				AddRemoveEventAccessorToEventMenuItem.Enabled = true;
			}
			else
			{
				AddRemoveEventAccessorToEventMenuItem.Enabled = false;
			}
		}

		void UpdateNamespaceMenu()
		{
		}

		void UpdateClassMenu()
		{
			if ((treeView1.SelectedNode.Tag as ClassWrapper).Class.StaticConstructor == null)
			{
				AddStaticConstructorToClassMenuItem.Enabled = true;
			}
			else
			{
				AddStaticConstructorToClassMenuItem.Enabled = false;
			}
			if ((treeView1.SelectedNode.Tag as ClassWrapper).Class.Destructor == null)
			{
				AddDestructorToClassMenuItem.Enabled = true;
			}
			else
			{
				AddDestructorToClassMenuItem.Enabled = false;
			}
		}

		void UpdatePropertyMenu()
		{
			if ((treeView1.SelectedNode.Tag as PropertyWrapper).Property.GetAccessor == null)
			{
				AddGetPropertyAccessorToPropertyMenuItem.Enabled = true;
			}
			else
			{
				AddGetPropertyAccessorToPropertyMenuItem.Enabled = false;
			}
			if ((treeView1.SelectedNode.Tag as PropertyWrapper).Property.SetAccessor == null)
			{
				AddSetPropertyAccessorToPropertyMenuItem.Enabled = true;
			}
			else
			{
				AddSetPropertyAccessorToPropertyMenuItem.Enabled = false;
			}
		}

		void UpdatePropertyRepWrapperBaseMenu()
		{
		}

    }
}



