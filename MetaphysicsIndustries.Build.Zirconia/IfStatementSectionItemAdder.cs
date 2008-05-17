using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class IfStatementSectionItemAdder : ItemAdder<Statement, IfStatement, IfStatementElement>
    {
        public IfStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "If Statement"; }
        }
    }
}
