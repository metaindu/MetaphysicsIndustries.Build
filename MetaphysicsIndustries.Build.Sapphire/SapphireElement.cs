using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Sapphire
{
    [Serializable]
    public class SapphireElement : Element
    {
        private SapphireElementShape _shape = SapphireElementShape.Rectangle;
        public  SapphireElementShape Shape
        {
            get { return _shape; }
            set
            {
                if (_shape != value)
                {
                    OnShapeChanging(new EventArgs());

                    _shape = value;

                    OnShapeChanged(new EventArgs());
                }
            }
        }

        //public event EventHandler ShapeChanging;
        private void OnShapeChanging(EventArgs e)
        {
            if (Framework != null && Framework.ParentControl != null)
            {
                Framework.ParentControl.InvalidateRectFromBox(this);
            }

            //if (ShapeChanging != null)
            //{
            //    ShapeChanging(this, e);
            //}
        }

        //public event EventHandler ShapeChanged;
        private void OnShapeChanged(EventArgs e)
        {
            if (Framework != null && Framework.ParentControl != null)
            {
                Framework.ParentControl.InvalidateRectFromBox(this);
            }

            //if (ShapeChanged != null)
            //{
            //    ShapeChanged(this, e);
            //}
        }

        protected override void RenderShape(Graphics g, Pen pen, Brush fillBrush, RectangleF rect)
        {
            switch (Shape)
            {
                case SapphireElementShape.Ellipse:
                    g.FillEllipse(fillBrush, rect);
                    g.DrawEllipse(pen, rect);
                    break;

                case SapphireElementShape.Diamond:
                    PointF[] pts = new PointF[4];
                    pts[0] = new PointF(rect.Left + rect.Width / 2, rect.Top);
                    pts[1] = new PointF(rect.Right, rect.Top + rect.Height / 2);
                    pts[2] = new PointF(rect.Left + rect.Width / 2, rect.Bottom);
                    pts[3] = new PointF(rect.Left, rect.Top + rect.Height / 2);
                    g.FillPolygon(fillBrush, pts);
                    g.DrawPolygon(pen, pts);
                    break;

                case SapphireElementShape.Rectangle:
                default:
                    base.RenderShape(g, pen, fillBrush, rect);
                    //g.FillRectangle(fillBrush, rect);
                    //g.DrawRectangle(pen, rect);
                    break;
            }
        }

        public override PointF GetInboundConnectionPoint(Path path)
        {
            if (path is SapphirePath && path.From != null && path.To != null)
            {
                PointF source = path.From.GetCenterOfBox();
                PointF dest = path.To.GetCenterOfBox();
                path.PathJoints.Clear();
                path.PathJoints.Add(new PathJoint(source));
                path.PathJoints.Add(new PathJoint(dest));

                return dest;
            }
            else
            {
                return base.GetInboundConnectionPoint(path);
            }
        }

        public override PointF GetOutboundConnectionPoint(Path path)
        {
            if (path is SapphirePath && path.From != null && path.To != null)
            {
                return path.From.GetCenterOfBox();
            }
            else
            {
                return base.GetOutboundConnectionPoint(path);
            }
        }
    }
}
