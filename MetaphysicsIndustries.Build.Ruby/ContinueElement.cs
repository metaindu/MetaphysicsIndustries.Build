using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class ContinueElement : LoopFinisherElement
    {
        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            RectangleF rect = new RectangleF();

            rect.Location = Location + new SizeF(3 * CurvSize / 4, 3 * CurvSize / 4);
            rect.Size = Size - new SizeF(1.5f * CurvSize, 1.5f * CurvSize);

            g.DrawArc(pen, rect, -45, 225);

            float r = rect.Width * 0.1464f;
            PointF arrowTip = new PointF(rect.Right - r, rect.Top + r);

            g.DrawLine(pen, arrowTip.X, arrowTip.Y, arrowTip.X + 2 * r, arrowTip.Y + r);
            g.DrawLine(pen, arrowTip.X, arrowTip.Y, arrowTip.X - r, arrowTip.Y + 2 * r);

            base.Render(g, pen, brush, font);
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement, RubyElement> endPoints)
        {
            return new ContinueStatement();
        }
    }
}
