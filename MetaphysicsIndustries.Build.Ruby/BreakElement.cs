using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class BreakElement : LoopFinisherElement
    {
        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            SizeF textSize = g.MeasureString("b", font);

            g.DrawString("b", font, brush, Left + (Width - textSize.Width) / 2, Top + (Height - textSize.Height) / 2);

            base.Render(g, pen, brush, font);
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement, RubyElement> endPoints)
        {
            return new BreakStatement();
        }
    }
}
