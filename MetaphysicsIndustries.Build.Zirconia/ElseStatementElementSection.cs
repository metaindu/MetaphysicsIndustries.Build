using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ElseStatementElementSection : StatementElementSectionBase//<IfStatement.ElseBlock>
    {
        public ElseStatementElementSection(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }

        public override string ContentClassName
        {
            get { return "Else Statement"; }
        }
    }
}
