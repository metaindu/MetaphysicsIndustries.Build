using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Build;
using System.Drawing;
using MetaphysicsIndustries.Serialization;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class ActionElement : RubyElement
    {
        public ActionElement()
        {
            Size = new SizeF(75, 50);
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints)
        {
            return new ActionStatement(Action, Description);
        }


        private string _action;

        public string Action
        {
            get { return _action; }
            set { _action = value; }
        }

        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            base.Render(g, pen, brush, font);

            g.DrawString(Description, font, brush, Rect);
        }

        //protected override void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
        //{
        //    Action = lines.GetNext();
        //}

        //protected override void InternalSerialize(SerializationContext ser)
        //{
        //    ser.WriteLine(Action);
        //}
    }
}
