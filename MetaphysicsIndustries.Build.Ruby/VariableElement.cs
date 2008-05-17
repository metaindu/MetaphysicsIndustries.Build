using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Ruby
{
    public abstract class VariableElement : RubyElement
    {
        private Variable _variable;

        public Variable Variable
        {
            get { return _variable; }
            protected set { _variable = value; }
        }

        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            RenderShape(g, pen, Brushes.White, Rect);

            SizeF typeSize = g.MeasureString(Variable.Type.Name, font);
            SizeF nameSize = g.MeasureString(Variable.Name, font);

            g.DrawString(Variable.Type.Name, font, Pens.Cyan.Brush, Location + new SizeF(2, 2));
            g.DrawString(Variable.Name, font, Pens.Blue.Brush, Location + new SizeF(2, typeSize.Height + 4));

            SizeF totalSize = new SizeF(Math.Max(typeSize.Width, nameSize.Width) + 4,
                                        typeSize.Height + nameSize.Height + 6);
            if (Size != totalSize)
            {
                Size = totalSize;

                RectangleF rect = Rect;
                rect.Inflate(2, 2);
                rect = Framework.ParentControl.ClientSpaceFromDocumentSpace(rect);
                Framework.ParentControl.Invalidate(Rectangle.Truncate(rect));
            }
        }

        //protected override void InternalSerialize(MetaphysicsIndustries.Serialization.SerializationContext ser)
        //{
        //    ser.WriteLine(Variable.Name);
        //    ser.WriteLineId(Variable.Type);
        //}

        //protected override void InternalDeserialize(MetaphysicsIndustries.Serialization.DeserializationContext des, MetaphysicsIndustries.Collections.StringEnumerator lines)
        //{
        //    Variable.Name = lines.GetNext();
        //    Variable.Type = (Build.Type)des.GetObjectFromId(lines.GetNext());
        //}

    }
}
