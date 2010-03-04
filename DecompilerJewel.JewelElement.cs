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
    public partial class DecompilerJewel : MetaphysicsIndustries.Crystalline.CrystallineControl
    {
        public class JewelElement : Element
        {
            public JewelElement()
            {
                _receivers = new JewelElementReceiverOrderedParentChildrenCollection(this);
                _receivers.CountChanged += Receivers_CountChanged;
                _source = new Source(this);

                CalcSize();
            }

            private JewelElementReceiverOrderedParentChildrenCollection _receivers;
            public JewelElementReceiverOrderedParentChildrenCollection Receivers
            {
                get { return _receivers; }
            }

            private Source _source;
            public Source Source
            {
                get { return _source; }
            }

            protected void Receivers_CountChanged(object sender, EventArgs e)
            {
                CalcSize();
            }

            protected void CalcSize()
            {
                Size = new SizeV(60 + Receivers.Count * 30, 30);
            }

            private static Disassembler _dis = new Disassembler();
            private IlStatement _ilStatement;
            public IlStatement IlStatement
            {
                get { return _ilStatement; }
                set
                {
                    _ilStatement = value;

                    if (value != null)
                    {
                        int num = value.StackItemsPopped;
                        if (num >= 0)
                        {
                            while (Receivers.Count > num)
                            {
                                Receivers.RemoveAt(Receivers.Count - 1);
                            }
                            while (Receivers.Count < num)
                            {
                                Receivers.Add(new Receiver());
                            }
                        }
                    }

                    CalcText();
                }
            }

            private DisassemblyManager _disassemblyManager;
            public DisassemblyManager DisassemblyManager
            {
                get { return _disassemblyManager; }
                set
                {
                    _disassemblyManager = value;
                    CalcText();
                }
            }

            private void CalcText()
            {
                string s;
                if (IlStatement != null && DisassemblyManager != null)
                {
                    StringBuilder sb = new StringBuilder();
                    Disassembler.RenderDisassemblyStatement(DisassemblyManager, sb, IlStatement, false, false);
                    s = sb.ToString();
                }
                else
                {
                    s = "<null>";
                }

                base.Text = s;
            }

            public override string Text
            {
                get { return base.Text; }
                set { }
            }

            protected override void RenderShape(Graphics g, Pen pen, Brush fillBrush, RectangleV rect)
            {
                base.RenderShape(g, pen, fillBrush, rect);

                int i;
                float s = 10;
                for (i = 0; i < Receivers.Count; i++)
                {
                    RectangleF r2 = new RectangleF(X + 75 + i * 30 - s / 2, Y, s, s / 2);

                    g.FillRectangle(fillBrush, r2.X, r2.Y, r2.Width, r2.Height);
                    g.DrawRectangle(pen, r2.X, r2.Y, r2.Width, r2.Height);
                }
            }

            public override Vector GetInboundConnectionPoint(Path path)
            {
                if (path is JewelPath)
                {
                    JewelPath p2 = (JewelPath)path;
                    if (p2.ToReceiver != null && Receivers.Contains(p2.ToReceiver))
                    {
                        int index = Receivers.IndexOf(p2.ToReceiver);
                        return new Vector(Left + 75 + 30 * index, Top);
                    }
                }
                else if (path is BranchPath)
                {
                    return Location;
                }

                return base.GetInboundConnectionPoint(path);
            }

            public override Vector GetOutboundConnectionPoint(Path path)
            {
                if (path is JewelPath)
                {
                    return new Vector(Left, Top + Height / 2);
                }
                else if (path is BranchPath)
                {
                    return new Vector(Left, Bottom);
                }
                else
                {
                    return base.GetOutboundConnectionPoint(path);
                }
            }
        }
    }
}

