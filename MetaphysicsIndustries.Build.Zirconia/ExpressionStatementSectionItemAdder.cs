using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ExpressionStatementSectionItemAdder : ItemAdder<Statement, ExpressionStatement, ExpressionStatementElement>
    {
        public ExpressionStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Expression Statement"; }
        }
    }
}
