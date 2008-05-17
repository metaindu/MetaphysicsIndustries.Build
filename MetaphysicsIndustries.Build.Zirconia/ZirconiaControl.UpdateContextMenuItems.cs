
/*****************************************************************************
 *                                                                           *
 *  ZirconiaControl.UpdateContextMenuItems.cs                               *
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
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ZirconiaControl : CrystallineControl
    {
        //protected class AdderConnector : IDisposable
        //{
        //    public AdderConnector(ElementSectionBase section, ItemAdderBase adder, ToolStripMenuItem item, AdderConnectorClick onClick)
        //    {
        //        if (section == null) { throw new ArgumentNullException("section"); }
        //        if (adder == null) { throw new ArgumentNullException("adder"); }
        //        if (item == null) { throw new ArgumentNullException("item"); }
        //        if (onClick == null) { throw new ArgumentNullException("onClick"); }

        //        _adder = adder;
        //        _item = item;
        //        _section = section;
        //        _onClick = onClick;

        //        item.Click += new EventHandler(Item_Click);
        //    }

        //    public virtual void Dispose()
        //    {
        //        _item.Click -= new EventHandler(Item_Click);
        //    }

        //    protected void Item_Click(object sender, EventArgs e)
        //    {
        //        ZirconiaElementBase elem = _adder.CreateElementInSection(_section);
                
        //        _onClick(elem, _section);
        //    }

        //    ElementSectionBase _section;
        //    //ItemAdderBase _adder;
        //    ToolStripMenuItem _item;
        //    AdderConnectorClick _onClick;
        //}

        public delegate void AdderConnectorClick(ZirconiaElementBase element, ElementSectionBase section);
        protected void AdderConnector_Click(ZirconiaElementBase element, ElementSectionBase section)
        {
            PointF location = section.GetPosition();
            location.X += section.ParentZirconiaElementBase.Width + 21;
            location.Y += ElementSectionBase.HeaderHeight + (section.SubElements.Count - 1) * ElementSectionBase.SubElementHeight - 1;
            element.Location = location;
            AddElement(element);
        }

        //Set<AdderConnector> _adderConnectors = new Set<AdderConnector>();

        IMenuManager _currentMenuManager;

        //protected class MenuItemWrapper
        //{
        //    public MenuItemWrapper(MenuItem menuItem, ZirconiaControl control, PointF lastRightClickInDocument)
        //    {
        //        if (control == null) { throw new ArgumentNullException("control"); }
        //        if (menuItem == null) { throw new ArgumentNullException("menuItem"); }

        //        _menuItem = menuItem;
        //        _control = control;
        //        _lastRightClickInDocument = lastRightClickInDocument;
        //    }

        //    MenuItem _menuItem;
        //    ZirconiaControl _control;
        //    PointF _lastRightClickInDocument;

        //    public void Click(object sender, EventArgs e)
        //    {
        //        _menuItem.Click(_control);
        //        _control.Invalidate();
        //    }
        //}

        protected override void UpdateContextMenuItems()
        {
            PointF docSpace = LastRightClickInDocument;

            ZirconiaElementBase elem = GetSelectedElementAtLocationInDocumentSpace(docSpace);
            ElementSectionBase section = null;
            SubElementBase sub = null;

            _addNewItem.DropDownItems.Clear();

            _addExistingItem.Enabled = false;
            _addNewItem.Enabled = false;
            _removeItem.Enabled = false;
            _renameItem.Enabled = false;

            _collisionsItem.Checked = ElementCollisions;

            _deleteItem.Enabled = (SelectionElement.Count > 1 || !SelectionElement.Contains(RootElement));

            if (elem != null)
            {
                IMenuManager man = GetMenuManagerAtLocationInDocumentSpace(elem, docSpace);
                sub = elem.GetSubElementFromPointInDocumentSpace(docSpace);
                section = elem.GetElementSectionFromPointInDocumentSpace(docSpace);
                if (sub == null && section != null)
                {
                    sub = section.GetSubElementFromPointInDocumentSpace(section.GetPosition(), docSpace);
                }

                _currentMenuManager = man;

                if (man != null)
                {
                    if (man is IConnectionManager)
                    {
                        _connectionManager = (IConnectionManager)man;
                    }

                    _addExistingItem.Enabled = man.ExisingItemEnabled;
                    _addExistingItem.Text = man.ExistingItemText;
                    _addNewItem.Enabled = true;
                    _addNewItem.Text = man.ValueItemText;
                    _removeItem.Enabled = man.RemoveItemEnabled;
                    _removeItem.Text = man.RemoveItemText;

                    if (section != null)
                    {
                        if (sub != null && man is ElementSectionBase &&
                            sub.ParentSubElementBaseContainer == section)
                        {
                            _removeItem.Enabled = true;
                        }
                        else
                        {
                            _removeItem.Enabled = false;
                        }
                    }

                    if (man.HasMenuItems)
                    {
                        MenuItem[] items = man.GetMenuItems();

                        foreach (MenuItem item in items)
                        {
                            //MenuItemWrapper wrapper = new MenuItemWrapper(item, this, docSpace);
                            //ToolStripItem item2 = new ToolStripMenuItem(item.Text);
                            //item2.Click += new EventHandler(wrapper.Click);
                            //item2.Checked = item.IsChecked;
                            //_addNewItem.DropDownItems.Add(item2);

                            ToolStripItem item2 = item.CreateItem(this, docSpace);
                            _addNewItem.DropDownItems.Add(item2);
                        }
                    }
                }
            }



            //ItemAdderBase[] itemAdders = null;

            //AdderConnectorClick click = new AdderConnectorClick(AdderConnector_Click);

            //_connectionManager = null;

            //if (elem != null)
            //{
            //    section = elem.GetElementSectionFromPointInDocumentSpace(docSpace);
            //    sub = elem.GetSubElementFromPointInDocumentSpace(docSpace);
            //}

            //ClearAdderConnectors();

            //if (elem != null)
            //{
            //    if (section != null)
            //    {
            //        _connectionManager = section;

            //        itemAdders = new ItemAdderBase[0];//section.GetMenuItems();
            //    }

            //    if (sub != null && _connectionManager == null)
            //    {
            //        if (sub.ParentSubElementBaseContainer is ZirconiaElementBase)
            //        {
            //            if (sub is IZirconiaSubElement)
            //            {
            //                _connectionManager = (IZirconiaSubElement)sub;
            //            }
            //        }
            //    }
            //}





            //_renameItem     
            //_addNewItem     
            //_addExistingItem
            //_removeItem     
            //_createItem     
            //_deleteItem     



            _renameItem.Enabled = (elem != null && elem.InfoManagerBase is INameContainer);



            //_addNewItem.DropDownItems.Clear();
            //_addNewItem.Text = "Add New";
            //_addNewItem.Enabled = false;
            //if (elem != null && section != null)
            //{
            //    if (itemAdders.Length == 1)//section.SingleItemAdder != null)
            //    {
            //        _addNewItem.Enabled = true;
            //        _addNewItem.Text += " " + itemAdders[0].Name;
            //        _adderConnectors.Add(new AdderConnector(section, itemAdders[0], _addNewItem, click));
            //    }
            //    else
            //    {
            //        _addNewItem.Text += " " + section.ContentClassName;

            //        if (itemAdders.Length > 0)//section.ItemAdders.Count > 0)
            //        {
            //            _addNewItem.Enabled = true;

            //            foreach (ItemAdderBase adder in itemAdders)//section.ItemAdders)
            //            {
            //                ToolStripMenuItem item = new ToolStripMenuItem(adder.Name);
            //                _addNewItem.DropDownItems.Add(item);
            //                _adderConnectors.Add(new AdderConnector(section, adder, item, click));
            //            }
            //        }
            //    }
            //}



            //_addExistingItem.Enabled = (elem != null && section != null);
            //_addExistingItem.Text = "Add Existing";
            //if (elem != null && sub != null &&
            //    sub.ParentSubElementBaseContainer is ZirconiaElementBase &&
            //    sub is IZirconiaSubElement)
            //{
            //    _addExistingItem.Enabled = true;
            //    _addExistingItem.Text = "Use Existing";
            //}



            //remove
            //if (elem != null && section != null && sub != null &&
            //        sub.ParentSubElementBaseContainer is ElementSectionBase)
            //{
            //    //inside section
            //    _removeItem.Enabled = true;
            //}
            //else
            //{
            //    _removeItem.Enabled = false;
            //}



            //create



            //_deleteItem.Enabled = false;
        }

        private IMenuManager GetMenuManagerAtLocationInDocumentSpace(ZirconiaElementBase elem, PointF docSpace)
        {
            ElementSectionBase section;
            SubElementBase sub;

            section = elem.GetElementSectionFromPointInDocumentSpace(docSpace);

            if (section != null)
            {
                return section;
            }

            sub = elem.GetSubElementFromPointInDocumentSpace(docSpace);

            return sub;
        }

        //private void ClearAdderConnectors()
        //{
        //    foreach (AdderConnector con in _adderConnectors)
        //    {
        //        con.Dispose();
        //    }
        //    _adderConnectors.Clear();
        //}
    }
}

