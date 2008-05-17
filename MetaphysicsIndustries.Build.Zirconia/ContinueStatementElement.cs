using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ContinueStatementElement : StatementElementBase<ContinueStatement>
    {
        public ContinueStatementElement()
            : this(new ContinueStatement())
        {
        }

        public ContinueStatementElement(ContinueStatement projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "Continue Statement"; }
        }
    }
}
