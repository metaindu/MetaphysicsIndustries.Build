using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ExpressionStatementElement : StatementElementBase<ExpressionStatement>
    {
        public ExpressionStatementElement()
            : this(new ExpressionStatement())
        {
        }

        public ExpressionStatementElement(ExpressionStatement projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "Expression Statement"; }
        }
    }
}
