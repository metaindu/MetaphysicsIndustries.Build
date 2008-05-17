using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class NopStatementSectionItemAdder : ItemAdder<Statement, NopStatement, NopStatementElement>
    {
        public NopStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Nop Statement"; }
        }
    }
}
