using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Emerald
{
    public class StateTransitionBox : Element
    {
        public StateTransitionBox(EmeraldPath parentPath)
        {
            _parentPath = parentPath;
        }

        private EmeraldPath _parentPath;
        public EmeraldPath ParentPath
        {
            get { return _parentPath; }
        }

        protected override void RenderText(Graphics g, Pen pen, Brush brush, Font font)
        {
            base.RenderText(g, pen, brush, font);

            string text = Text;

            if (string.IsNullOrEmpty(text))
            {
                text = "X";
            }

            Size = g.MeasureString(text, font) + new SizeF(4, 4);
        }
    }
}
