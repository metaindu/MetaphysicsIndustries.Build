using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ForeachStatementInfoManager : LoopStatementInfoManager<ForeachStatement>
    {
        public ForeachStatementInfoManager()
            : base(new ForeachStatement())
        {
        }

        public override string Header
        {
            get { return "Foreach Statement"; }
        }
    }
}
