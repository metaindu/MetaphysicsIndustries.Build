using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class DoWhileStatementSectionItemAdder : ItemAdder<Statement, DoWhileStatement, DoWhileStatementElement>
    {
        public DoWhileStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Do While Statement"; }
        }
    }
}
