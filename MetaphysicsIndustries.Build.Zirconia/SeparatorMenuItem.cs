using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class SeparatorMenuItem : MenuItem
    {
        public override void Click(ZirconiaControl control)
        {
        }

        public override string Text
        {
            get { return string.Empty; }
        }

        public override System.Windows.Forms.ToolStripItem CreateItem(ZirconiaControl control, PointF locationInDocumentSpace)
        {
            return new ToolStripSeparator();
        }
    }
}
