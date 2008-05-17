using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Build;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build.Ruby
{
    public abstract class RubyElement : Element//, ISerializable
    {
        public RubyElement()
        {
            _defaultTerminal = new Terminal(this, "Default");
            TerminalSet.Add(_defaultTerminal);

            Size = new SizeF(50, 50);

        }

        private Terminal _defaultTerminal;
        public Terminal DefaultTerminal
        {
            get { return _defaultTerminal; }
        }

        private Set<Terminal> _terminals = new Set<Terminal>();
        public IEnumerable<Terminal> Terminals
        {
            get { return _terminals; }
        }
        public int TerminalCount
        {
            get { return _terminals.Count; }
        }

        protected Set<Terminal> TerminalSet
        {
            get { return _terminals; }
        }

        public virtual Terminal GetTerminalAtPoint(PointF docSpace)
        {
            if (Rect.Contains(docSpace))
            {
                return DefaultTerminal;
            }
            else
            {
                //throw new InvalidOperationException("The point does not lie within the element's rectangle");
                return null;
            }
        }

        public override PointF GetOutboundConnectionPoint(Path p)
        {
            return new PointF(Left + Width / 2, Bottom);
        }

        public override PointF GetInboundConnectionPoint(Path p)
        {
            return new PointF(Left + Width / 2, Top);
        }

        public class ActionStatement : Statement
        {
            public ActionStatement(string action, string description)
            {
                _action = action;
                _description = description;
            }

            private string _action;

            public string Action
            {
                get { return _action; }
                set { _action = value; }
            }

            private string _description;

            public string Description
            {
                get { return _description; }
                set { _description = value; }
            }


            //protected override void InternalDeserialize(MetaphysicsIndustries.Serialization.DeserializationContext des)
            //{
            //    throw new Exception("The method or operation is not implemented.");
            //}

            //protected override void InternalSerialize(MetaphysicsIndustries.Serialization.SerializationContext ser)
            //{
            //    throw new Exception("The method or operation is not implemented.");
            //}
        }

        public class TextExpression : Expression
        {
            public TextExpression()
                : this(string.Empty)
            {
            }

            public TextExpression(string text)
            {
                _text = text;
            }

            private string _text;

            public string Text
            {
                get { return _text; }
                set { _text = value; }
            }


            //protected override void InternalDeserialize(MetaphysicsIndustries.Serialization.DeserializationContext des)
            //{
            //    throw new Exception("The method or operation is not implemented.");
            //}

            //protected override void InternalSerialize(MetaphysicsIndustries.Serialization.SerializationContext ser)
            //{
            //    throw new Exception("The method or operation is not implemented.");
            //}
        }

        public abstract Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints);


        public static LinkedList<Statement> GenerateStatements(RubyElement element, RubyElement endElement, Dictionary<ConditionalElement, RubyElement> endPoints)
        {
            LinkedList<Statement> statements = new LinkedList<Statement>();

            while (element != null && element != endElement && !(element is EndElement))
            {
                statements.AddLast(element.GenerateStatement(endPoints));

                if (element is ConditionalElement)
                {
                    element = endPoints[element as ConditionalElement];
                }
                else
                {
                    element = element.DefaultTerminal.Next;
                }
            }

            return statements;
        }


        private string _description;

        public string Description
        {
            get { return _description; }
            set
            {
                if (_description != value)
                {
                    _description = value;

                    //OnDescriptionChanged(new EventArgs());
                }
            }
        }

        //protected virtual void OnDescriptionChanged(EventArgs e)
        //{

        //}

        #region ISerializable Members

        //public void Deserialize(DeserializationContext des)
        //{
        //    StringEnumerator lines = des.GetLines();

        //    RectangleF rect = new RectangleF();

        //    rect.X = float.Parse(lines.GetNext());
        //    rect.Y = float.Parse(lines.GetNext());
        //    //rect.Width = float.Parse(lines.GetNext());
        //    //rect.Height = float.Parse(lines.GetNext());

        //    Location = rect.Location;

        //    Description = lines.GetNext();

        //    int i;
        //    int j = int.Parse(lines.GetNext());

        //    Dictionary<string, RubyPath> terminalTargetsByName = new Dictionary<string, RubyPath>();
        //    string name;

        //    for (i = 0; i < j; i++)
        //    {
        //        name = lines.GetNext();
        //        terminalTargetsByName[name] = (RubyPath)des.GetObjectFromId(lines.GetNext());
        //    }

        //    foreach (Terminal t in Terminals)
        //    {
        //        t.Path = terminalTargetsByName[t.Name];
        //    }

        //    InternalDeserialize(des, lines);
        //}

        //protected virtual void InternalDeserialize(DeserializationContext des, Collections.StringEnumerator lines)
        //{
        //}

        //public void Serialize(SerializationContext ser)
        //{
        //    RectangleF rect = Rect;

        //    ser.WriteLine(rect.Left.ToString());
        //    ser.WriteLine(rect.Top.ToString());
        //    //ser.WriteLine(rect.Width.ToString());
        //    //ser.WriteLine(rect.Height.ToString());

        //    ser.WriteLine(Description);
        //    ser.WriteLine(TerminalSet.Count);
        //    foreach (Terminal t in Terminals)
        //    {
        //        ser.WriteLine(t.Name);
        //        ser.WriteLineId(t.Path);
        //    }

        //    InternalSerialize(ser);
        //}

        //protected virtual void InternalSerialize(SerializationContext ser)
        //{
        //}

        #endregion
    }
}
