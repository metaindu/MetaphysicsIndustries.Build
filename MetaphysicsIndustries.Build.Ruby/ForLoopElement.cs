using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class ForLoopElement : LoopElement
    {
        protected override string Letter
        {
            get { return "f"; }
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints)
        {
            ForStatement forStatement = new ForStatement();

            Variable var = Variable.Variable;
            Expression accessExpr;

            if (var is LocalVar)
            {
                accessExpr = new LocalVarAccessExpression(var as LocalVar);
            }
            else
            {
                accessExpr = new ParameterAccessExpression(var as Parameter);
            }

            Expression startExpr;
            if (StartIsVariable)
            {
                if (StartVariable.Variable is LocalVar)
                {
                    startExpr = new LocalVarAccessExpression(StartVariable.Variable as LocalVar);
                }
                else
                {
                    startExpr = new ParameterAccessExpression(StartVariable.Variable as Parameter);
                }
            }
            else
            {
                startExpr = new IntegerLiteralExpression(StartValue);
            }

            Expression endExpr;
            if (EndIsVariable)
            {
                if (EndVariable.Variable is LocalVar)
                {
                    endExpr = new LocalVarAccessExpression(EndVariable.Variable as LocalVar);
                }
                else
                {
                    endExpr = new ParameterAccessExpression(EndVariable.Variable as Parameter);
                }
            }
            else
            {
                endExpr = new IntegerLiteralExpression(EndValue);
            }

            Expression stepExpr;
            if (StepIsVariable)
            {
                if (StepVariable.Variable is LocalVar)
                {
                    stepExpr = new LocalVarAccessExpression(StepVariable.Variable as LocalVar);
                }
                else
                {
                    stepExpr = new ParameterAccessExpression(StepVariable.Variable as Parameter);
                }
            }
            else
            {
                stepExpr = new IntegerLiteralExpression(StepValue);
            }

            bool greaterThan = false;
            if (!StartIsVariable && !EndIsVariable && EndValue < StartValue)
            {
                greaterThan = true;
            }

            bool decrement = false;
            if (!StepIsVariable && 
                ((greaterThan && StepValue > 0) ||
                (!greaterThan && StepValue < 0)))
            {
                decrement = true;
            }

            bool largeStep = false;
            if (StepIsVariable || StepValue > 1 || StepValue < -1)
            {
                largeStep = true;
            }

            forStatement.Initialization = new AssignmentExpression(accessExpr, startExpr);

            if (greaterThan)
            {
                forStatement.Condition = new GreaterThanExpression(accessExpr, endExpr);
            }
            else
            {
                forStatement.Condition = new LessThanExpression(accessExpr, endExpr);
            }

            if (decrement)
            {
                //-- and -=
                if (largeStep)
                {
                    forStatement.Iteration = new SubtractionAssignmentExpression(accessExpr, stepExpr);
                }
                else
                {
                    forStatement.Iteration = new DecrementExpression(accessExpr);
                }
            }
            else
            {
                if (largeStep)
                {
                    forStatement.Iteration = new AdditionAssignmentExpression(accessExpr, stepExpr);
                }
                else
                {
                    forStatement.Iteration = new IncrementExpression(accessExpr);
                }
            }

            forStatement.Statements.Add(GenerateStatementForBlock(endPoints));

            return forStatement;
        }

        private VariableElement _variable;

        public VariableElement Variable
        {
            get { return _variable; }
            set { _variable = value; }
        }



        private VariableElement _startVariable;
        public VariableElement StartVariable
        {
            get { return _startVariable; }
            set { _startVariable = value; }
        }
        private int _startValue;
        public int StartValue
        {
            get { return _startValue; }
            set { _startValue = value; }
        }
        private bool _startIsVariable;
        public bool StartIsVariable
        {
            get { return _startIsVariable; }
            set { _startIsVariable = value; }
        }



        private VariableElement _endVariable;
        public VariableElement EndVariable
        {
            get { return _endVariable; }
            set { _endVariable = value; }
        }
        private int _endValue;
        public int EndValue
        {
            get { return _endValue; }
            set { _endValue = value; }
        }
        private bool _endIsVariable;
        public bool EndIsVariable
        {
            get { return _endIsVariable; }
            set { _endIsVariable = value; }
        }



        private VariableElement _stepVariable;
        public VariableElement StepVariable
        {
            get { return _stepVariable; }
            set { _stepVariable = value; }
        }
        private int _stepValue;
        public int StepValue
        {
            get { return _stepValue; }
            set { _stepValue = value; }
        }
        private bool _stepIsVariable;
        public bool StepIsVariable
        {
            get { return _stepIsVariable; }
            set { _stepIsVariable = value; }
        }

        //protected override void InternalSerialize(MetaphysicsIndustries.Serialization.SerializationContext ser)
        //{
        //    ser.WriteLineId(Variable);

        //    ser.WriteLineId(StartVariable);
        //    ser.WriteLine(StartValue);
        //    ser.WriteLine(StartIsVariable.ToString());

        //    ser.WriteLineId(EndVariable);
        //    ser.WriteLine(EndValue);
        //    ser.WriteLine(EndIsVariable.ToString());

        //    ser.WriteLineId(StepVariable);
        //    ser.WriteLine(StepValue);
        //    ser.WriteLine(StepIsVariable.ToString());
        //}

        //protected override void InternalDeserialize(MetaphysicsIndustries.Serialization.DeserializationContext des, MetaphysicsIndustries.Collections.StringEnumerator lines)
        //{
        //    Variable = (VariableElement)des.GetObjectFromId(lines.GetNext());

        //    StartVariable = (VariableElement)des.GetObjectFromId(lines.GetNext());
        //    StartValue = int.Parse(lines.GetNext());
        //    StartIsVariable = bool.Parse(lines.GetNext());

        //    EndVariable = (VariableElement)des.GetObjectFromId(lines.GetNext());
        //    EndValue = int.Parse(lines.GetNext());
        //    EndIsVariable = bool.Parse(lines.GetNext());

        //    StepVariable = (VariableElement)des.GetObjectFromId(lines.GetNext());
        //    StepValue = int.Parse(lines.GetNext());
        //    StepIsVariable = bool.Parse(lines.GetNext());
        //}
    }
}
