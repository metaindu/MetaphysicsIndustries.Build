using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class ForeachLoopElement : LoopElement
    {
        protected override string Letter
        {
            get { return "fe"; }
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement, RubyElement> endPoints)
        {
            ForeachStatement stmnt = new ForeachStatement();

            stmnt.Variable = LocalVar.LocalVar;
            if (Collection.Variable is LocalVar)
            {
                stmnt.Collection = new LocalVarAccessExpression(Collection.Variable as LocalVar);
            }
            else
            {
                stmnt.Collection = new ParameterAccessExpression(Collection.Variable as Parameter);
            }

            stmnt.Statements.Add(GenerateStatementForBlock(endPoints));

            return stmnt;
        }

        private LocalVarElement _localVar;
        public LocalVarElement LocalVar
        {
            get { return _localVar; }
            set { _localVar = value; }
        }

        private VariableElement _collection;
        public VariableElement Collection
        {
            get { return _collection; }
            set { _collection = value; }
        }

        //protected override void InternalSerialize(MetaphysicsIndustries.Serialization.SerializationContext ser)
        //{
        //    ser.WriteLineId(LocalVar);
        //    ser.WriteLineId(Collection);
        //}

        //protected override void InternalDeserialize(MetaphysicsIndustries.Serialization.DeserializationContext des, MetaphysicsIndustries.Collections.StringEnumerator lines)
        //{
        //    LocalVar = (LocalVarElement)des.GetObjectFromId(lines.GetNext());
        //    Collection = (VariableElement)des.GetObjectFromId(lines.GetNext());
        //}
    }
}
