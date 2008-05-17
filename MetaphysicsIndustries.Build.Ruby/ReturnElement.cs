using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class ReturnElement : FinisherElement
    {
        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            float w = Width / 3;
            float h = Height / 3;
            g.DrawLine(pen, Left + w, Top + h, Right - w, Bottom - h);
            g.DrawLine(pen, Right - w, Top + h, Left + h, Bottom - h);

            base.Render(g, pen, brush, font);
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints)
        {
            return new ReturnStatement();
        }
    }
}
