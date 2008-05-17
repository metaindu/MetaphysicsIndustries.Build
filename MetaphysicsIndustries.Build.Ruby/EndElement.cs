using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class EndElement : ControlElement
    {
        public EndElement()
        {
            TerminalSet.Clear();
        }

        public override void Render(System.Drawing.Graphics g, System.Drawing.Pen pen, System.Drawing.Brush brush, System.Drawing.Font font)
        {
            float w = Width / 3;
            float h = Height / 3;
            g.DrawLine(pen, Left + w, Top + h, Left + w + w, Top + h + h);
            g.DrawLine(pen, Left + w + w, Top + h, Left + w, Top + h + h);

            base.Render(g, pen, brush, font);
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints)
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}
