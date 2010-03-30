using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Utilities;

namespace MetaphysicsIndustries.Build
{
    public partial class DecompilerJewel : CrystallineControl
    {
        public class BranchPath : Path
        {
            public override void Render(Graphics g, Pen pen, Brush brush, Font font, bool renderPathJoints, bool renderArrow)
            {
                if (From != null && To != null)
                {
                    Vector start = From.GetOutboundConnectionPoint(this);
                    Vector end = To.GetOutboundConnectionPoint(this);
                    float d = (float)(2*Math.Ceiling(5*Math.Log10(Math.Abs(start.Y - end.Y))));
                    int sign = (start.Y > end.Y ? -1 : 1);
                    Vector s1 = new Vector(100 - d, start.Y + d * sign);
                    Vector e1 = new Vector(100 - d, end.Y - d * sign);

                    g.DrawLines(pen, new PointF[] { start, s1, e1, end });

                    //if (renderPathJoints)
                    //{
                    //    PathJoint.RenderPathJoint(g, pen, brush, font, s1);
                    //    PathJoint.RenderPathJoint(g, pen, brush, font, e1);
                    //}
                    if (renderArrow)
                    {
                        RenderArrow(g, pen, brush, font, e1, end);
                    }
                }
            }
        }
    }
}
