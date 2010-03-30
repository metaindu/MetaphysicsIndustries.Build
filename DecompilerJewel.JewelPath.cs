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
        public class JewelPath : Path
        {

            private Source _fromSource;
            public Source FromSource
            {
                get { return _fromSource; }
                set
                {
                    _fromSource = value;

                    From = value.JewelElement;
                }
            }

            private Receiver _toReceiver;
            public Receiver ToReceiver
            {
                get { return _toReceiver; }
                set
                {
                    _toReceiver = value;

                    To = value.ParentJewelElement;
                }
            }


            public override void Render(Graphics g, Pen pen, Brush brush, Font font, bool renderPathJoints, bool renderArrow)
            {
                if (ToReceiver!=null&&FromSource!=null)
                {
                    int index = ToReceiver.ParentJewelElement.Receivers.IndexOf(ToReceiver);
                    Vector start = From.GetOutboundConnectionPoint(this);
                    Vector end = To.GetInboundConnectionPoint(this);
                    float left = start.X - 10 * (ToReceiver.ParentJewelElement.Receivers.Count - index);
                    float bottom = end.Y - 10 * index - 10;
                    PointF[] pts = new PointF[] { start, new PointF(left,start.Y),new PointF(left,bottom),new PointF(end.X,bottom),end};

                    g.DrawLines(pen, pts);
                    //if (renderPathJoints)
                    //{
                    //    int i;
                    //    for (i = 1; i < pts.Length - 1; i++)
                    //    {
                    //        PathJoint.RenderPathJoint(g, pen, brush, font, pts[i]);
                    //    }
                    //}
                    if (renderArrow)
                    {
                        RenderArrow(g, pen, brush, font, pts[pts.Length - 2], end);
                    }
                }
            }
        }
    }
}
