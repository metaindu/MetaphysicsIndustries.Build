using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using MetaphysicsIndustries.Serialization;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class WhileLoopElement : LoopElement
    {
        protected override string Letter
        {
            get { return "w"; }
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints)
        {
            WhileStatement whileStatement = new WhileStatement();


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
                whileStatement.Condition = leftVariableAccess;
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

                whileStatement.Condition = conditionExpr;
            }
            
            whileStatement.Statements.Add(GenerateStatementForBlock(endPoints));

            return whileStatement;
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
