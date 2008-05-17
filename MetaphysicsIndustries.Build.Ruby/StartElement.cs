using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class StartElement : ControlElement
    {
        public override void Render(System.Drawing.Graphics g, System.Drawing.Pen pen, System.Drawing.Brush brush, System.Drawing.Font font)
        {
            g.DrawEllipse(pen, Left + Width / 3, Top + Height / 3, Width / 3, Height / 3);

            base.Render(g, pen, brush, font);
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints)
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}
