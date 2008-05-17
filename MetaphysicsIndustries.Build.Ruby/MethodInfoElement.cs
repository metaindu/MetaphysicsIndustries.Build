using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class MethodInfoElement : RubyElement
    {
        public MethodInfoElement()
        {
            Namespace.Types.Add(Class);
            Class.Methods.Add(Method);

            Namespace.Name = "UnnamedNamespace";
            Class.Name = "UnnamedClass";
            Method.Name = "UnnamedMethod";
        }

        public override MetaphysicsIndustries.Build.Statement GenerateStatement(Dictionary<ConditionalElement, RubyElement> endPoints)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        private Namespace _namespace = new Namespace();
        public Namespace Namespace
        {
            get { return _namespace; }
            protected set { _namespace = value; }
        }
        private Class _class = new Class();
        public Class Class
        {
            get { return _class; }
            protected set { _class = value; }
        }
        private Method _method = new Method();
        public Method Method
        {
            get { return _method; }
            protected set { _method = value; }
        }

        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            RenderShape(g, pen, Brushes.White, Rect);

            string title = "Method Info";

            SizeF titleSize = g.MeasureString(title, font);
            SizeF namespaceSize = g.MeasureString(Namespace.Name, font);
            SizeF classSize = g.MeasureString(Class.Name, font);
            SizeF methodSize = g.MeasureString(Method.Name, font);

            float width = Math.Max(namespaceSize.Width, Math.Max(titleSize.Width, Math.Max(classSize.Width, methodSize.Width))) + 4;
            float height = titleSize.Height + namespaceSize.Height + classSize.Height + methodSize.Height + 10;

            SizeF totalSize = new SizeF(width, height);

            Brush brush2 = Pens.Black.Brush;

            g.DrawString(title, font, Pens.Blue.Brush, Left + 2, Top + 2);
            g.DrawString(Namespace.Name, font, brush2, Left + 2, Top + titleSize.Height + 4);
            g.DrawString(Class.Name, font, Pens.Cyan.Brush, Left + 2, Top + titleSize.Height + namespaceSize.Height + 6);
            g.DrawString(Method.Name, font, brush2, Left + 2, Top + titleSize.Height + namespaceSize.Height + classSize.Height + 8);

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
        //    Method.LocalVars.Clear();
        //    Method.Parameters.Clear();
        //    Method.Statements.Clear();

        //    ser.WriteLineId(Namespace);
        //    ser.WriteLineId(Class);
        //    ser.WriteLineId(Method);
        //}

        //protected override void InternalDeserialize(MetaphysicsIndustries.Serialization.DeserializationContext des, MetaphysicsIndustries.Collections.StringEnumerator lines)
        //{
        //    Namespace = (Namespace)des.GetObjectFromId(lines.GetNext());
        //    Class = (Class)des.GetObjectFromId(lines.GetNext());
        //    Method = (Method)des.GetObjectFromId(lines.GetNext());
        //}
    }
}
