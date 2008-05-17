using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public abstract class LoopElement : RubyElement
    {
        public LoopElement()
        {
            _codeTerminal = new Terminal(this, "Code");
            TerminalSet.Add(_codeTerminal);
            //Size = new SizeF(25, 25);
        }

        private Terminal _codeTerminal;
        public Terminal CodeTerminal
        {
            get { return _codeTerminal; }
        }

        public override Terminal GetTerminalAtPoint(PointF docSpace)
        {
            PointF locationInElementSpace = docSpace - new SizeF(Location);

            if (locationInElementSpace.X > Width / 2 &&
                locationInElementSpace.Y < locationInElementSpace.X)
            {
                return CodeTerminal;
            }
            else
            {
                return DefaultTerminal;
            }
        }

        public override PointF GetOutboundConnectionPoint(Path p)
        {
            if (CodeTerminal.Path == p)
            {
                return new PointF(Right, Top + Height / 2);
            }
            else
            {
                return base.GetOutboundConnectionPoint(p);
            }
        }

        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            base.Render(g, pen, brush, font);
            
            float x = Left + Width / 2;
            float y = Top + Height / 2;

            g.DrawLine(pen, x, y, Right, Top);
            g.DrawLine(pen, x, y, Right, Bottom);

            g.DrawString(Letter, font, brush, Location);
        }

        protected abstract string Letter
        {
            get;
        }

        protected virtual Statement GenerateStatementForBlock(Dictionary<ConditionalElement, RubyElement> endPoints)
        {
            if (CodeTerminal.Next != null)
            {
                LinkedList<Statement> statements = RubyElement.GenerateStatements(CodeTerminal.Next, null, endPoints);

                if (statements.Last.Value is ContinueStatement && statements.Count > 1)
                {
                    statements.RemoveLast();
                }

                if (statements.Count == 0)
                {
                    return null;
                }
                else if (statements.Count == 1)
                {
                    return statements.First.Value;
                }
                else
                {
                    return new StatementList(statements);
                }
            }
            else
            {
                return null;
            }
        }
    }
}
