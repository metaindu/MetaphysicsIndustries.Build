using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;
using System.Xml.Serialization;

namespace MetaphysicsIndustries.Build.Sapphire
{
    public partial class SapphireControl : CrystallineControl
    {
        private ToolStripMenuItem _addElementItem = new ToolStripMenuItem("Add Element");
        protected ToolStripMenuItem AddElementItem { get { return _addElementItem; } }
        private ToolStripMenuItem _setShapeItem = new ToolStripMenuItem("Shape");
        protected ToolStripMenuItem SetShapeItem { get { return _setShapeItem; } }
        private ToolStripMenuItem _setShapeRectangleItem = new ToolStripMenuItem("Rectangle");
        protected ToolStripMenuItem SetShapeRectangleItem { get { return _setShapeRectangleItem; } }
        private ToolStripMenuItem _setShapeEllipseItem = new ToolStripMenuItem("Ellipse");
        protected ToolStripMenuItem SetShapeEllipseItem { get { return _setShapeEllipseItem; } }
        private ToolStripMenuItem _setShapeDiamondItem = new ToolStripMenuItem("Diamond");
        protected ToolStripMenuItem SetShapeDiamondItem { get { return _setShapeDiamondItem; } }
        private ToolStripMenuItem _connectItem = new ToolStripMenuItem("Connect");
        protected ToolStripMenuItem ConnectItem { get { return _connectItem; } }
        private ToolStripMenuItem _deleteItem = new ToolStripMenuItem("Delete");
    
        protected ToolStripMenuItem DeleteItem { get { return _deleteItem; } }

        private ToolStripMenuItem _serializeItem = new ToolStripMenuItem("Serialize");

        protected override void SetupContextMenuItems()
        {
            AddMenuItemForElement<SapphireElement>(_addElementItem, null);
            AddMenuItem(ConnectItem, null, ConnectItem_Click);
            AddMenuItem(new ToolStripSeparator(), null);
            AddMenuItem(SetShapeItem, null);
            AddMenuItem(SetShapeRectangleItem, SetShapeItem, SetShapeRectangleItem_Click);
            AddMenuItem(SetShapeEllipseItem, SetShapeItem, SetShapeEllipseItem_Click);
            AddMenuItem(SetShapeDiamondItem, SetShapeItem, SetShapeDiamondItem_Click);
            AddMenuItem(new ToolStripSeparator(), null);
            AddMenuItem(DeleteItem, null, DeleteItem_Click);
            AddMenuItem(new ToolStripSeparator(), null);
            AddMenuItem(_serializeItem, null, Serialize_Click);
        }

        protected override void UpdateContextMenuItems()
        {
            SetShapeItem.Enabled = (SelectionElement.Count > 0);
            ConnectItem.Enabled = (SelectionElement.Count == 1);
            DeleteItem.Enabled = (SelectionEntitiesCount > 0);
        }

        protected void SetShapeRectangleItem_Click(object sender, EventArgs e)
        {
            SetShapes(SapphireElementShape.Rectangle);
        }

        protected void SetShapeEllipseItem_Click(object sender, EventArgs e)
        {
            SetShapes(SapphireElementShape.Ellipse);
        }

        protected void SetShapeDiamondItem_Click(object sender, EventArgs e)
        {
            SetShapes(SapphireElementShape.Diamond);
        }

        protected void SetShapes(SapphireElementShape shape)
        {
            foreach (Element e in SelectionElement)
            {
                if (e is SapphireElement)
                {
                    ((SapphireElement)e).Shape = shape;
                }
            }
        }

        protected void ConnectItem_Click(object sender, EventArgs e)
        {
        }

        protected void Serialize_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog(this) == DialogResult.OK)
            {
                SapphireSaveSet saveSet = new SapphireSaveSet();
                foreach (Element elem in Elements)
                {
                    if (elem is SapphireElement)
                    {
                        saveSet.Elements.Add((SapphireElement)elem);
                    }
                }
                foreach (Path path in Paths)
                {
                    if (path is SapphirePath)
                    {
                        saveSet.Paths.Add((SapphirePath)path);
                    }
                }

                XmlSerializer ser = new XmlSerializer(typeof(SapphireSaveSet));
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveFileDialog1.FileName))
                {
                    ser.Serialize(writer, saveSet);
                }
            }
        }


    }
}

