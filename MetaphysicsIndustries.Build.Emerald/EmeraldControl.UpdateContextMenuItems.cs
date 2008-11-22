
/*****************************************************************************
 *                                                                           *
 *  EmeraldControl.UpdateContextMenuItems.cs                                 *
 *  4 February 2008                                                          *
 *  Project: Zirconia                                                        *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A specialized form of the Crystalline control that constructs state      *
 *    graphs.                                                                *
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

namespace MetaphysicsIndustries.Build.Emerald
{
    public partial class EmeraldControl : CrystallineControl
    {
        protected override void UpdateContextMenuItems()
        {

            _addStateTransition.Enabled = (SelectionElement.Count == 1);

            //PointF docSpace = LastRightClickInDocument;

            //ZirconiaElementBase elem = GetSelectedElementAtLocationInDocumentSpace(docSpace);
            //ElementSectionBase section = null;
            //SubElementBase sub = null;
            //SectionItemAdderBase[] itemAdders = null;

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

            //        itemAdders = section.GetItemAdders();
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





            ////_renameItem     
            ////_addNewItem     
            ////_addExistingItem
            ////_removeItem     
            ////_createItem     
            ////_deleteItem     



            //_renameItem.Enabled = (elem != null && elem is INameContainer);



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

            //            foreach (SectionItemAdderBase adder in itemAdders)//section.ItemAdders)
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



            ////remove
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



            ////create



            //_deleteItem.Enabled = false;
            _showDebugInfoItem.Checked = ShowDebugInfo;
        }
    }
}

