using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;
using MetaphysicsIndustries.Build;
using MetaphysicsIndustries.Serialization;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class ConditionalElement : RubyElement
    {
        public ConditionalElement()
        {
            _trueTerminal = new Terminal(this, "True");
            _falseTerminal = new Terminal(this, "False");

            TerminalSet.Add(_trueTerminal);
            TerminalSet.Add(_falseTerminal);
            TerminalSet.Remove(DefaultTerminal);

            Size = new SizeF(75, 50);
        }

        Terminal _trueTerminal;
        public Terminal TrueTerminal
        {
            get { return _trueTerminal; }
        }

        Terminal _falseTerminal;
        public Terminal FalseTerminal
        {
            get { return _falseTerminal; }
        }


        public override void Render(System.Drawing.Graphics g, System.Drawing.Pen pen, System.Drawing.Brush brush, System.Drawing.Font font)
        {
            float x = Left + Width / 2;
            float y = Top + Height / 2;

            g.DrawLine(pen, Left, y, x, Top);
            g.DrawLine(pen, x, Top, Right, y);
            g.DrawLine(pen, Right, y, x, Bottom);
            g.DrawLine(pen, x, Bottom, Left, y);

            g.DrawString("F", font, brush, Location);

            SizeF tSize = g.MeasureString("T", font);

            g.DrawString("T", font, brush, Right - tSize.Width, Top);

            g.DrawString(Description, font, brush, new RectangleF(Left + tSize.Width, Top + tSize.Height, Width - 2 * tSize.Width, Height - tSize.Height));
        }

        public override Terminal GetTerminalAtPoint(PointF docSpace)
        {
            if (Rect.Contains(docSpace))
            {
                //float x = (docSpace.X - Left) / Width;
                //float y = (docSpace.Y - Top) / Height;

                //if (y > x && y > 1 - x)
                //{
                //    return DefaultTerminal;
                //}
                //else if (y > x)
                //{
                //    return FalseTerminal;
                //}
                //else if (y > 1 - x)
                //{
                //    return TrueTerminal;
                //}
                //else
                //{
                //    return null;
                //}

                return ( (docSpace.X > Left + Width / 2) ? _trueTerminal : _falseTerminal);
            }

            return base.GetTerminalAtPoint(docSpace);
        }

        public override PointF GetOutboundConnectionPoint(Path p)
        {
            float y = Top + Height / 2;

            if (_trueTerminal.Path == p)
            {
                return new PointF(Right, y);
            }
            else if (_falseTerminal.Path == p)
            {
                return new PointF(Left, y);
            }
            else if (DefaultTerminal.Path == p)
            {
                return new PointF(Left + Width / 2, Bottom);
            }
            else
            {
                throw new InvalidOperationException("Path not bound to any of this element's terminals");
            }
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints)
        {
            IfStatement ifStatement = new IfStatement();
            RubyElement end = endPoints[this];

            Expression leftVariableAccess = null;

            if (LeftVariable.Variable is LocalVar)
            {
                leftVariableAccess = new LocalVarAccessExpression(LeftVariable.Variable as LocalVar);
            }
            else if (LeftVariable.Variable is Parameter)
            {
                leftVariableAccess = new ParameterAccessExpression(LeftVariable.Variable as Parameter);
            }
            else
            {
                throw new InvalidOperationException();
            }

            if (ConditionType == ConditionType.None)
            {
                ifStatement.Condition = leftVariableAccess;
            }
            else
            {
                BinaryOperationExpression conditionExpr;

                switch (ConditionType)
                {
                    case ConditionType.NotEqual:
                        conditionExpr = new NotEqualExpression();
                        break;

                    case ConditionType.Less:
                        conditionExpr = new LessThanExpression();
                        break;

                    case ConditionType.LessOrEqual:
                        conditionExpr = new LessOrEqualExpression();
                        break;

                    case ConditionType.Greater:
                        conditionExpr = new GreaterThanExpression();
                        break;

                    case ConditionType.GreaterOrEqual:
                        conditionExpr = new GreaterOrEqualExpression();
                        break;

                    default:
                        conditionExpr = new EqualExpression();
                        break;
                }

                conditionExpr.LeftOperand = leftVariableAccess;

                Expression rightExpr = null;

                if (RightIsVariable)
                {
                    if (RightVariable.Variable is LocalVar)
                    {
                        rightExpr = new LocalVarAccessExpression(RightVariable.Variable as LocalVar);
                    }
                    else if (RightVariable.Variable is Parameter)
                    {
                        rightExpr = new ParameterAccessExpression(RightVariable.Variable as Parameter);
                    }
                    else
                    {
                        throw new InvalidOperationException();
                    }
                }
                else
                {
                    rightExpr = new RubyElement.TextExpression(Value);
                }

                conditionExpr.RightOperand = rightExpr;

                ifStatement.Condition = conditionExpr;
            }

            LinkedList<Statement> statements;

            statements = GenerateStatements(TrueTerminal.Next, end, endPoints);
            if (statements.Count == 0)
            {
                ifStatement.Statements.Add(new NopStatement());
            }
            else if (statements.Count == 1)
            {
                ifStatement.Statements.Add(statements.First.Value);
            }
            else
            {
                ifStatement.Statements.AddRange(statements);
            }

            statements = GenerateStatements(FalseTerminal.Next, end, endPoints);
            if (statements.Count == 0)
            {
                //ifStatement.ElseBlock = new NopStatement();
                ifStatement.Else.Statements.Clear();
            }
            else if (statements.Count == 1)
            {
                ifStatement.Else.Statements.Add(statements.First.Value);
            }
            else
            {
                ifStatement.Else.Statements.AddRange(statements);
            }

            return ifStatement;
        }

        private VariableElement _leftVariable;

        public VariableElement LeftVariable
        {
            get { return _leftVariable; }
            set { _leftVariable = value; }
        }

        private VariableElement _rightVariable;

        public VariableElement RightVariable
        {
            get { return _rightVariable; }
            set { _rightVariable = value; }
        }

        private ConditionType _conditionType;

        public ConditionType ConditionType
        {
            get { return _conditionType; }
            set { _conditionType = value; }
        }

        private bool _rightIsVariable;

        public bool RightIsVariable
        {
            get { return _rightIsVariable; }
            set { _rightIsVariable = value; }
        }

        private string _value;

        public string Value
        {
            get { return _value; }
            set { _value = value; }
        }

        //protected override void InternalSerialize(MetaphysicsIndustries.Serialization.SerializationContext ser)
        //{
        //    ser.WriteLineId(LeftVariable);
        //    ser.WriteLine(ConditionType.ToString());
        //    ser.WriteLine(RightIsVariable.ToString());
        //    ser.WriteLineId(RightVariable);
        //    ser.WriteLine(Value);
        //}

        //protected override void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
        //{
        //    LeftVariable = (VariableElement)des.GetObjectFromId(lines.GetNext());
        //    ConditionType = (ConditionType)Enum.Parse(typeof(ConditionType), lines.GetNext());
        //    RightIsVariable = bool.Parse(lines.GetNext());
        //    RightVariable = (VariableElement)des.GetObjectFromId(lines.GetNext());
        //    Value = lines.GetNext();
        //}
    }
}
