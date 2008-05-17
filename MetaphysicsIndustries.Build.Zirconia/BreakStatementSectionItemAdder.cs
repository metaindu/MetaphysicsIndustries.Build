using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class BreakStatementSectionItemAdder : ItemAdder<Statement, BreakStatement, BreakStatementElement>//, Statement, ZirconiaSubElement<Statement>>
    {
        public BreakStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Break Statement"; }
        }
    }
}
