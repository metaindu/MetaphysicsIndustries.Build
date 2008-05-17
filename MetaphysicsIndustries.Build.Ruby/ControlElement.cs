using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Ruby
{
    public abstract class ControlElement : RubyElement
    {
        public ControlElement()
        {
            //Size = new SizeF(25, 25);
        }

        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            g.DrawEllipse(pen, Rect);
        }
    }
}
