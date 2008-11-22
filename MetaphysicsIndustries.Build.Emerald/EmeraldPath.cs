using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Emerald
{
    public class EmeraldPath : Path
    {
        public EmeraldPath()
        {
            _stateTransitionBox = new StateTransitionBox(this);
        }

        private StateTransitionBox _stateTransitionBox;
        public StateTransitionBox StateTransitionBox
        {
            get { return _stateTransitionBox; }
        }

        public override void Render(Graphics g, Pen pen, Brush brush, Font font, bool renderPathJoints, bool renderArrow)
        {
            if (From != null && To != null)
            {
                PointF ptFrom = From.GetCenterOfBox();
                PointF ptTo = To.GetCenterOfBox();
                PointF ptBox = StateTransitionBox.GetCenterOfBox();
                RectangleF circle = MIMath.CalcCircle(ptFrom, ptTo, ptBox);

                
                    //PointF A = ptFrom;
                    //PointF B = ptTo;
                    //PointF C = ptBox;

                    //float a = MIMath. Dist(B, C);
                    //float b = MIMath.Dist(A, C);
                    //float c = MIMath.Dist(A, B);

                    //float cosAlpha = MIMath.CalcCosAngle(A, B, C);
                    //float cosBeta = MIMath.CalcCosAngle(B, A, C);
                    //float cosGamma = MIMath.CalcCosAngle(C, A, B);

                    //float sigma = 0;
                    //float k = 0;

                    //float s = 0;

                    //float u = 0;
                    //float v = 0;

                    //PointF center = new PointF();

                    //float r = 0;

                    //if (cosAlpha == 0 &&
                    //    cosBeta == 0 &&
                    //    cosGamma == 0)
                    //{
                    //    //degenerate case

                    //    circle = new RectangleF(A.X, A.Y, 0, 0);
                    //}
                    //else
                    //{
                    //    PointF ab = A - new SizeF(B);
                    //    PointF bc = B - new SizeF(C);
                    //    PointF ac = A - new SizeF(C);

                    //    s = CrossProduct(ab, bc);
                    //    s *= 2 * s;

                    //    float alpha = MIMath.DistSquared(bc, new PointF(0, 0)) * DotProduct(ab, ac) / s;
                    //    float beta = MIMath.DistSquared(ac, new PointF(0, 0)) * -DotProduct(ab, bc) / s;
                    //    float gamma = MIMath.DistSquared(ab, new PointF(0, 0)) * DotProduct(ac, bc) / s;

                    //    center =
                    //        new PointF(
                    //            alpha * A.X + beta * B.X + gamma * C.X,
                    //            alpha * A.Y + beta * B.Y + gamma * C.Y);
                        
                    //    r = MIMath.Dist(center, A);

                    //    circle = new RectangleF(center.X - r, center.Y - r, 2 * r, 2 * r);
                    //}

                if (ParentCrystallineControl.ShowDebugInfo)
                {
                    g.DrawLine(pen, ptFrom, ptTo);
                    g.DrawLine(pen, ptFrom, ptBox);
                    g.DrawLine(pen, ptTo, ptBox);
                }

                PointF center = MIMath.CalcCenterOfRectangle(circle);
                if (ParentCrystallineControl.ShowDebugInfo)
                {
                    g.DrawLine(pen, ptFrom, center);
                    g.DrawLine(pen, ptTo, center);
                    g.DrawLine(pen, ptBox, center);
                }

                g.DrawLine(pen, -1000, 0, 1000, 0);
                g.DrawLine(pen, 0, -1000, 0, 1000);

                if (circle.Size == new SizeF(0, 0))
                {
                    //what if the box is outside of the elements?
                    //that could also result in collinear points.

                    if (MIMath.Dist(ptFrom, ptBox) + MIMath.Dist(ptTo, ptBox) < MIMath.Dist(ptFrom, ptTo))
                    {
                        //degenerate case, inside
                        //draw straight line from From to To

                        g.DrawLine(pen, ptFrom, ptTo);
                    }
                    else
                    {
                        //degenerate case, outside
                        //draw straight lines away from From and away from To

                        g.DrawLine(pen, ptFrom, ptTo);
                    }
                }
                else
                {
                    //PointF center = new PointF(circle.X + circle.Width / 2, circle.Y + circle.Height / 2);

                    if (ParentCrystallineControl.ShowDebugInfo)
                    {
                        g.DrawEllipse(pen, circle);
                        g.DrawRectangle(pen, circle.Left, circle.Top, circle.Width, circle.Height);
                    }

                    float thetaFrom = (float)(180 / Math.PI) * (float)Math.Atan2(ptFrom.Y - center.Y, ptFrom.X - center.X);
                    float thetaBox = (float)(180 / Math.PI) * (float)Math.Atan2(ptBox.Y - center.Y, ptBox.X - center.X);
                    float thetaTo = (float)(180 / Math.PI) * (float)Math.Atan2(ptTo.Y - center.Y, ptTo.X - center.X);

                    float thetaFb = (thetaBox - thetaFrom + 360) % 360;
                    float thetaBt = (thetaTo - thetaBox + 360) % 360;

                    float thetaSf = (float)(180 / Math.PI) * (float)(2 * Math.Asin((From.Width / circle.Width) / 2));
                    float thetaSt = (float)(180 / Math.PI) * (float)(2 * Math.Asin((To.Width / circle.Width) / 2));

                    float thetaA = thetaTo - 90;

                    if (thetaFb + thetaBt > 360)
                    {
                        thetaFb -= 360;
                        thetaBt -= 360;
                        thetaSf = -thetaSf;
                        thetaSt = -thetaSt;
                        thetaA += 180;
                    }
                    thetaA -= thetaSt;

                    float thetaTip = thetaTo - thetaSf;
                    float radius = circle.Width / 2;
                    float x = radius * (float)Math.Cos((Math.PI / 180) * thetaTip);
                    float y = radius * (float)Math.Sin((Math.PI / 180) * thetaTip);
                    PointF tip = center + new SizeF(x, y);

                    if (ParentCrystallineControl.ShowDebugInfo)
                    {
                        g.DrawLine(Pens.DarkGreen, center, tip);
                    }
                    
                    g.DrawArc(pen, circle, thetaFrom + thetaSf, thetaFb + thetaBt - thetaSf - thetaSt);

                    if (renderArrow)
                    {
                        PointF pt = tip + 
                            new SizeF(
                                20 * (float)Math.Cos((Math.PI / 180) * thetaA),
                                20 * (float)Math.Sin((Math.PI / 180) * thetaA));

                        if (ParentCrystallineControl.ShowDebugInfo)
                        {
                            g.DrawLine(Pens.DarkGreen, center, pt);
                            g.DrawLine(Pens.Red, tip, pt);
                        }

                        RenderArrow(g, pen, brush, font, pt, tip);
                    }
                }
            }
            else
            {
                base.Render(g, pen, Brushes.Black, font, renderPathJoints, renderArrow);
            }
        }

        protected override void OnFromChanged(EventArgs e)
        {
            PlaceBox();

            base.OnFromChanged(e);
        }
        protected override void OnToChanged(EventArgs e)
        {
            PlaceBox();

            base.OnToChanged(e);
        }

        protected virtual void PlaceBox()
        {
            if (To == null || !(To is EmeraldElement)) { return; }
            if (From == null || !(From is EmeraldElement)) { return; }

            SizeF s = new SizeF(From.GetCenterOfBox() + new SizeF(To.GetCenterOfBox()));
            StateTransitionBox.Location = new PointF(s.Width / 2 - StateTransitionBox.Width / 2, s.Height / 2 - StateTransitionBox.Height / 2);
        }
    }
}
