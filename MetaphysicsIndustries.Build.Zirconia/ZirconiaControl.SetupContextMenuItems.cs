
/*****************************************************************************
 *                                                                           *
 *  ZirconiaControl.SetupContextMenuItems.cs                                *
 *  10 January 2008                                                          *
 *  Project: Zirconia                                                        *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A specialized form of the Crystalline control that constructs Build      *
 *    projects.                                                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ZirconiaControl : CrystallineControl
    {
        ToolStripMenuItem _renameItem = new ToolStripMenuItem("Rename");
        ToolStripMenuItem _addNewItem = new ToolStripMenuItem("Add New");
        ToolStripMenuItem _addExistingItem = new ToolStripMenuItem("Add Existing");
        ToolStripMenuItem _removeItem = new ToolStripMenuItem("Remove");
        ToolStripMenuItem _createItem = new ToolStripMenuItem("Create");
        ToolStripMenuItem _deleteItem = new ToolStripMenuItem("Delete");
        ToolStripMenuItem _collisionsItem = new ToolStripMenuItem("Collisions");

        protected override void SetupContextMenuItems()
        {
            ContextMenuStrip menu = ContextMenuStrip;

            _addNewItem.Click += new EventHandler(AddNewItem_Click);
            _renameItem.Click += new EventHandler(RenameItem_Click);
            _addExistingItem.Click += new EventHandler(AddExistingItem_Click);
            _removeItem.Click += new EventHandler(RemoveItem_Click);
            _deleteItem.Click += new EventHandler(DeleteItem_Click2);
            _collisionsItem.Click += new EventHandler(CollisionsItem_Click);

            menu.Items.Add(_renameItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_addNewItem);
            menu.Items.Add(_addExistingItem);
            menu.Items.Add(_removeItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_createItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_deleteItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_collisionsItem);

            SetupMenuItemsForCreate();
        }

        void CollisionsItem_Click(object sender, EventArgs e)
        {
            ElementCollisions = !ElementCollisions;
        }

        void AddNewItem_Click(object sender, EventArgs e)
        {
            if (_currentMenuManager != null && !_currentMenuManager.HasMenuItems)
            {
                _currentMenuManager.DefaultClick(sender, e, this);
            }

            Invalidate();
        }

        void AddExistingItem_Click(object sender, EventArgs e)
        {
            _connecting = (_connectionManager != null);
        }

        void DeleteItem_Click2(object sender, EventArgs e)
        {
            Element[] elems = new Element[SelectionElement.Count];
            SelectionElement.CopyTo(elems, 0);
            SelectionElement.Clear();

            foreach (Element elem in elems)
            {
                if (elem is ZirconiaElementBase)
                {
                    ZirconiaElementBase zeb = (ZirconiaElementBase)elem;

                    //zeb.Dispose();

                    zeb.Connectors.Clear();
                }

                RemoveElement(elem);

                elem.Dispose();
            }

            Invalidate();
        }

        void RemoveItem_Click(object sender, EventArgs e)
        {
            if (_currentMenuManager is ElementSectionBase)
            {
                ElementSectionBase section = (ElementSectionBase)_currentMenuManager;
                SubElementBase sub =
                    section.GetSubElementFromPointInDocumentSpace(
                        section.GetPosition(),
                        LastRightClickInDocument);

                //sub within section

                //disconnect sub
                ((IZirconiaSubElement)sub).ConnectNullElement();

                ////remove sub from section
                //section.SubElements.Remove(sub);

                ////dispose sub? yes
                //sub.Dispose();

                Invalidate();
            }
            else if (_currentMenuManager is IZirconiaSubElement)
            {
                ((IZirconiaSubElement)_currentMenuManager).ConnectNullElement();

                Invalidate();
            }
            else
            {
                throw new InvalidOperationException("Unknown menu manager: " + _currentMenuManager.ToString());
            }
        }

        void RenameItem_Click(object sender, EventArgs e)
        {
            ZirconiaElementBase elem = GetSelectedElementAtLocationInDocumentSpace(LastRightClickInDocument);

            if (elem != null && elem.InfoManagerBase is INameContainer)
            {
                StringValueEditorForm form = new StringValueEditorForm("Rename Element", ((INameContainer)elem.InfoManagerBase).Name);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    ((INameContainer)elem.InfoManagerBase).Name = form.StringValue;
                }

                Invalidate();
            }
        }

        ToolStripMenuItem _createClassItem = new ToolStripMenuItem("Class");
        ToolStripMenuItem _createNamespaceItem = new ToolStripMenuItem("Namespace");
        ToolStripMenuItem _createMethodItem = new ToolStripMenuItem("Method");

        private void SetupMenuItemsForCreate()
        {
            ContextMenuStrip menu = ContextMenuStrip;
            ToolStripMenuItem item;
            ToolStripMenuItem item2;

            item2 = _createItem;

            item = _createNamespaceItem;
            item.Click += new EventHandler(CreateItem_Click<Namespace, NamespaceInfoManager>);
            item2.DropDownItems.Add(item);

            item = _createClassItem;
            item.Click += new EventHandler(CreateItem_Click<Class, ClassInfoManager>);
            item2.DropDownItems.Add(item);

            item = _createMethodItem;
            item.Click += new EventHandler(CreateItem_Click<Method, MethodInfoManager>);
            item2.DropDownItems.Add(item);
        }

        void CreateItem_Click<T, U>(object sender, EventArgs e)
            where T : ProjectElement
            where U : InfoManager<T>, new()
        {
            ZirconiaElement<T> elem = new ZirconiaElement<T>(new U());
            if (elem.InfoManager is INameContainer)
            {
                ((INameContainer)elem.InfoManager).Name = "Unnamed" + elem.InfoManager.ElementName;
            }
            elem.Location = LastRightClickInDocument;
            AddElement(elem);
        }

        //void CreateMethodItem_Click(object sender, EventArgs e)
        //{
        //    MethodElement elem = new MethodElement();
        //    elem.ProjectElement.Name = "UnnamedMethod";
        //    elem.Location = LastRightClickInDocument;
        //    AddElement(elem);
        //}

        //void CreateClassItem_Click(object sender, EventArgs e)
        //{
        //    ClassElement elem = new ClassElement(new Class());
        //    elem.ProjectElement.Name = "UnnamedClass";
        //    elem.Location = LastRightClickInDocument;
        //    AddElement(elem);
        //}

        //void CreateNamespaceItem_Click(object sender, EventArgs e)
        //{
        //    NamespaceElement elem = new NamespaceElement(new Namespace());
        //    elem.ProjectElement.Name = "UnnamedNamespace";
        //    elem.Location = LastRightClickInDocument;
        //    AddElement(elem);
        //}
    }
}

