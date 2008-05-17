using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NopStatementElement : StatementElementBase<NopStatement>
    {
        public NopStatementElement()
            : this(new NopStatement())
        {
        }

        public NopStatementElement(NopStatement projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "Nop Statement"; }
        }
    }
}
