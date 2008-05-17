using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Ruby
{
    public abstract class FinisherElement : RubyElement
    {
        public FinisherElement()
        {
            TerminalSet.Clear();
            //Size = new SizeF(25, 25);
        }

        public override Terminal GetTerminalAtPoint(System.Drawing.PointF docSpace)
        {
            return null;
        }

        protected float CurvSize
        {
            get { return 8; }
        }
	

        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            float curveSize = CurvSize;

            RectangleF rect = new RectangleF();

            rect.Location = Location;
            rect.Size = new SizeF(2 * curveSize, 2 * curveSize);
            g.DrawArc(pen, rect, -180, 90);

            rect.X = Right - 2 * curveSize;
            g.DrawArc(pen, rect, -90, 90);

            rect.Y = Bottom - 2 * curveSize;
            g.DrawArc(pen, rect, 0, 90);

            rect.X = Left;
            g.DrawArc(pen, rect, 90, 90);

            g.DrawLine(pen, Left + curveSize - 1, Top, Right - curveSize + 1, Top);
            g.DrawLine(pen, Right, Top + curveSize - 1, Right, Bottom - curveSize + 1);
            g.DrawLine(pen, Left + curveSize - 1, Bottom, Right - curveSize + 1, Bottom);
            g.DrawLine(pen, Left, Top + curveSize - 1, Left, Bottom - curveSize + 1);
        }
    }
}
