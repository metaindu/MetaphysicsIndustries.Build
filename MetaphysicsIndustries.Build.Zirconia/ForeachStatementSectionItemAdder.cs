using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ForeachStatementSectionItemAdder : ItemAdder<Statement, ForeachStatement, ForeachStatementElement>
    {
        public ForeachStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Foreach Statement"; }
        }
    }
}
