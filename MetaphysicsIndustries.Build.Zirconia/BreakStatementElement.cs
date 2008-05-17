using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BreakStatementElement : StatementElementBase<BreakStatement>
    {
        public BreakStatementElement()
            : this(new BreakStatement())
        {
        }

        public BreakStatementElement(BreakStatement projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "Break Statement"; }
        }
    }
}
