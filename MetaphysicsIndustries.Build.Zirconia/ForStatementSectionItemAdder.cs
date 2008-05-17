using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ForStatementSectionItemAdder : ItemAdder<Statement, ForStatement, ForStatementElement>
    {
        public ForStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "For Statement"; }
        }
    }
}
