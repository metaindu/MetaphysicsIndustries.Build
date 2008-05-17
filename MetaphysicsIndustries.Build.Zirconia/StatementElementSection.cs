using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class StatementElementSection : StatementElementSectionBase
        //where TParent : ProjectElement, IStatementContainer
    {
        public StatementElementSection(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string ContentClassName
        {
            get { return "Statement"; }
        }
    }
}
