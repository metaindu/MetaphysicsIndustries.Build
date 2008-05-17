using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class StringSubElement : SubElement<string>
    {
        //private static StringMenuManager _menuManager = new StringMenuManager();

        public StringSubElement(string name, IValueManager<string> valueManager)
            : base(name, valueManager)
        {
        }

        protected override Brush ChooseBrushForValue()
        {
            return Brushes.Gray;
        }

        protected override void RenderValue(Graphics g, Pen pen, Brush brush, Font font, float left, float top, float width, SizeF size)
        {
            base.RenderValue(g, pen, brush, font, left, top, width, size);
        }

        public override void DefaultClick(object sender, EventArgs e, ZirconiaControl control)
        {
            string value = ValueManager.GetValue();

            StringValueEditorForm form = new StringValueEditorForm(value);
            if (form.ShowDialog(control) == DialogResult.OK)
            {
                ValueManager.ApplyValue(form.StringValue);
            }
        }
    }
}
