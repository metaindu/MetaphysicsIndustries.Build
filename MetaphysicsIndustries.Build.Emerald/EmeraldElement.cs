using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Emerald
{
    public class EmeraldElement : Element
    {
        public EmeraldElement()
            : this(string.Empty)
        {
        }

        public EmeraldElement(string name)
        {
            Name = name;

            Size = new SizeF(50, 50);
        }

        //private string _name;
        public string Name
        {
            //get { return _name; }
            //set { _name = value; }
            get { return Text; }
            set { Text = Name; }
        }

        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            g.FillEllipse(Brushes.White, Rect);
            g.DrawEllipse(pen, Rect);

            RectangleF rect = Rect;

            rect.Inflate(-10, -10);

            StringFormat fmt = new StringFormat(StringFormat.GenericDefault);

            fmt.LineAlignment = StringAlignment.Center;
            fmt.Alignment = StringAlignment.Center;

            g.DrawString(Name, font, brush, rect, fmt);
        }
    }
}
