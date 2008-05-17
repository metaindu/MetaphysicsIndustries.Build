using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class WhileStatementSectionItemAdder : ItemAdder<Statement, WhileStatement, WhileStatementElement>
    {
        public WhileStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "While Statement"; }
        }
    }
}
