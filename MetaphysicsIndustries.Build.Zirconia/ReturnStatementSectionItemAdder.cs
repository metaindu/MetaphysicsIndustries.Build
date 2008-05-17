using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ReturnStatementSectionItemAdder : ItemAdder<Statement, ReturnStatement, ReturnStatementElement>
    {
        public ReturnStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Return Statement"; }
        }
    }
}
