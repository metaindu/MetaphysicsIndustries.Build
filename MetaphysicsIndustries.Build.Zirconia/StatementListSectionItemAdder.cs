using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class StatementListSectionItemAdder : ItemAdder<Statement, StatementList, StatementListElement>
    {
        public StatementListSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Statement List"; }
        }
    }
}
