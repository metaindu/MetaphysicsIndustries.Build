using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ContinueStatementSectionItemAdder : ItemAdder<Statement, ContinueStatement, ContinueStatementElement>
    {
        public ContinueStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Continue Statement"; }
        }
    }
}
