using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class FlowchartElement : ZirconiaElement<StatementList>
    {
        public FlowchartElement(InfoManager<StatementList> infoManager)
            : base(infoManager)
        {
            Size = new SizeF(100, 100);
        }

        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            g.FillRectangle(Brushes.White, Rect);
            g.DrawRectangle(pen, Left, Top, Width, Height);

            g.DrawString("Flowchart", font, brush, Left + 5, Top + 5);
        }
    }
}
