
/*****************************************************************************
 *                                                                           *
 *  EmeraldControl.SetupContextMenuItems.cs                                  *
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
        ToolStripMenuItem _addStateItem = new ToolStripMenuItem("Add State");
        ToolStripMenuItem _renameItem = new ToolStripMenuItem("Rename");
        ToolStripMenuItem _addStateTransition = new ToolStripMenuItem("Add State Transition");
        ToolStripMenuItem _deleteItem = new ToolStripMenuItem("Delete");
        ToolStripMenuItem _showDebugInfoItem = new ToolStripMenuItem("Show Debug Info");

        protected override void SetupContextMenuItems()
        {
            ContextMenuStrip menu = ContextMenuStrip;

            _renameItem.Click += new EventHandler(RenameItem_Click);
            _addStateItem.Click += new EventHandler(AddStateItem_Click);
            _addStateTransition.Click += new EventHandler(AddStateTransition_Click);
            _deleteItem.Click += new EventHandler(DeleteItem_Click2);
            _showDebugInfoItem.Click += new EventHandler(ShowDebugInfoItem_Click2);

            menu.Items.Add(_addStateItem);
            menu.Items.Add(_renameItem);
            menu.Items.Add(_addStateTransition);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_deleteItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_showDebugInfoItem);
        }

        void ShowDebugInfoItem_Click2(object sender, EventArgs e)
        {
            ShowDebugInfo = !ShowDebugInfo;
            Invalidate();
        }

        void AddStateTransition_Click(object sender, EventArgs e)
        {
            if (SelectionElement.Count > 0)
            {
            }
        }

        void AddStateItem_Click(object sender, EventArgs e)
        {
            //need a default naming scheme
            EmeraldElement elem = new EmeraldElement();
            elem.Location = LastRightClickInDocument;
            AddElement(elem);
        }

        void DeleteItem_Click2(object sender, EventArgs e)
        {
            throw new Exception("The method or operation is not implemented.");
        }


        void RenameItem_Click(object sender, EventArgs e)
        {
            //ZirconiaElementBase elem = GetSelectedElementAtLocationInDocumentSpace(LastRightClickInDocument);

            //if (elem != null && elem is INameContainer)
            //{
            //    (new RenameElementForm((INameContainer)elem)).ShowDialog();

            //    Invalidate();
            //}
        }


    }
}

