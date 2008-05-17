using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ForeachStatementElement : LoopStatementElement<ForeachStatement>
    {
        public ForeachStatementElement()
            : this(new ForeachStatement())
        {
        }

        public ForeachStatementElement(ForeachStatement projectElement)
            : base(projectElement)
        {
            //Sections.Add(new StatementElementSection<ForeachStatement>());
        }

        public override string Header
        {
            get { return "Foreach Statement"; }
        }
    }
}
